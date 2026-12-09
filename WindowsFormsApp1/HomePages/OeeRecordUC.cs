using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entity;
using Helper;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// OEE 记录页：按天统计设备综合效率（OEE）。
    ///
    /// 计算口径（这是工业现场最常用的三分项乘积法，口径不统一时数据没法对比）：
    ///   时间开动率（可用率） = 实际焊接时长 / 计划工时
    ///   性能开动率           = 理论焊接时长 / 实际焊接时长，其中 理论时长 = 焊次 × 单根焊接节拍
    ///   良品率               = 合格焊次 / 总焊次
    ///   OEE                  = 时间开动率 × 性能开动率 × 良品率
    ///
    /// 计划工时与节拍不是写死在代码里，而是取 SettingsConfig.json 的
    /// 【时间设置 - 节拍设定】（整班计划工时小时 / 单根焊接节拍秒），
    /// 现场改班制、换产品节拍后不用重新编译程序。
    /// </summary>
    public class OeeRecordUC : HomePageBase
    {
        #region 字段

        private readonly DateTimePicker _dtpFrom;
        private readonly DateTimePicker _dtpTo;
        private readonly ComboBox _cboDevice;
        private readonly DataGridView _grid;

        private readonly Label _lblAvailability;
        private readonly Label _lblPerformance;
        private readonly Label _lblQuality;
        private readonly Label _lblOee;

        /// <summary>当前查询结果，导出时直接用它，避免再从表格里反解析</summary>
        private readonly List<OeeRow> _rows = new List<OeeRow>();

        #endregion

        public OeeRecordUC()
            : base("OEE记录", "按天统计时间开动率 / 性能开动率 / 良品率 / OEE")
        {
            // ---------- 工具栏 ----------
            _dtpFrom = AddDatePicker("开始", DateTime.Now.Date.AddDays(-6), 130);
            _dtpTo = AddDatePicker("结束", DateTime.Now.Date, 130);
            _cboDevice = AddComboBox("设备", 180);
            AddToolButton("查询", 76, true, (s, e) => Query());
            AddToolButton("导出CSV", 88, false, (s, e) => Export());

            // ---------- 主体 ----------
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("时间开动率（可用率）", out _lblAvailability),
                PageUi.KpiCard("性能开动率", out _lblPerformance),
                PageUi.KpiCard("良品率", out _lblQuality),
                PageUi.KpiCard("OEE", out _lblOee));

            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);
            gridCard.Padding = new Padding(10, 8, 10, 10);

            _grid = PageUi.Grid();
            PageUi.AddColumn(_grid, "day", "日期", 80);
            PageUi.AddColumn(_grid, "total", "焊次", 40, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "ok", "合格", 40, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "ng", "不合格", 45, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "weld", "焊接时长(h)", 65, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "plan", "计划工时(h)", 65, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "a", "可用率", 50, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "p", "性能", 50, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "q", "良品率", 50, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "oee", "OEE", 50, DataGridViewContentAlignment.MiddleRight);
            gridCard.Controls.Add(_grid);

            layout.Controls.Add(kpi, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);
            Body.Controls.Add(layout);
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            LoadDeviceList();
            Query();
        }

        protected override void OnPageVisible()
        {
            Query();
        }

        /// <summary>设备下拉：第一项"全部设备"，其余来自 tb_device</summary>
        private void LoadDeviceList()
        {
            Guard("加载设备列表", () =>
            {
                if (!RequireDb()) return;

                int selected = SelectedDeviceId();

                List<DeviceItem> items = new List<DeviceItem>();
                items.Add(new DeviceItem(0, "全部设备"));
                foreach (Device d in FreeSQLHelper.GetList<Device>(null, x => x.Id))
                    items.Add(new DeviceItem(d.Id, d.DeviceName));

                _cboDevice.Items.Clear();
                foreach (DeviceItem item in items) _cboDevice.Items.Add(item);
                _cboDevice.SelectedIndex = 0;

                // 尽量保持用户原来的选择
                if (selected > 0)
                {
                    for (int i = 0; i < _cboDevice.Items.Count; i++)
                    {
                        DeviceItem item = _cboDevice.Items[i] as DeviceItem;
                        if (item != null && item.Id == selected)
                        {
                            _cboDevice.SelectedIndex = i;
                            break;
                        }
                    }
                }
            });
        }

        private int SelectedDeviceId()
        {
            DeviceItem item = _cboDevice.SelectedItem as DeviceItem;
            return item == null ? 0 : item.Id;
        }

        #endregion

        #region 查询与统计

        private void Query()
        {
            Guard("查询OEE", () =>
            {
                if (!RequireDb()) return;

                DateTime from = _dtpFrom.Value.Date;
                DateTime to = _dtpTo.Value.Date;
                if (to < from)
                {
                    SetStatus("结束日期不能早于开始日期。", true);
                    return;
                }

                int days = (int)(to - from).TotalDays + 1;
                if (days > 92)
                {
                    SetStatus("查询区间最长 92 天，请缩小范围。", true);
                    return;
                }

                // 计划工时、节拍来自配置文件（读失败用 8 小时 / 45 秒兜底）
                double planHoursPerDay = PageUi.GetConfigDouble("时间设置.节拍设定.整班计划工时小时", 8.0);
                double tactSeconds = PageUi.GetConfigDouble("时间设置.节拍设定.单根焊接节拍秒", 45.0);

                int deviceId = SelectedDeviceId();

                _rows.Clear();

                for (DateTime day = from; day <= to; day = day.AddDays(1))
                {
                    string dayText = day.ToString("yyyy-MM-dd");

                    // 按天逐日查询：start_time 是字符串列，StartsWith 走 LIKE 'yyyy-MM-dd%'，
                    // 可以利用索引（FreeSql 会翻译成 LIKE），比字符串比较跨天更可靠
                    List<WeldRecord> list = deviceId > 0
                        ? FreeSQLHelper_GetRecords(dayText, deviceId)
                        : FreeSQLHelper.GetList<WeldRecord>(r => r.StartTime.StartsWith(dayText));

                    OeeRow row = new OeeRow();
                    row.Day = dayText;
                    row.Total = list.Count;
                    row.Ok = list.Count(r => r.Result == WeldResult.Ok);
                    row.Ng = row.Total - row.Ok;
                    row.WeldHours = list.Sum(r => r.DurationMs) / 3600000.0;
                    row.PlanHours = planHoursPerDay;

                    row.Availability = row.PlanHours <= 0 ? 0 : Math.Min(1.0, row.WeldHours / row.PlanHours) * 100.0;
                    double theoryHours = row.Total * tactSeconds / 3600.0;
                    row.Performance = row.WeldHours <= 0 ? 0 : Math.Min(1.0, theoryHours / row.WeldHours) * 100.0;
                    row.Quality = row.Total == 0 ? 0 : row.Ok * 100.0 / row.Total;
                    row.Oee = row.Availability * row.Performance * row.Quality / 10000.0;

                    _rows.Add(row);
                }

                FillGrid();

                // 区间汇总：分子分母分别累加，不能把每天的百分比简单平均（天数不同会失真）
                double sumWeld = _rows.Sum(r => r.WeldHours);
                double sumPlan = _rows.Sum(r => r.PlanHours);
                int sumTotal = _rows.Sum(r => r.Total);
                int sumOk = _rows.Sum(r => r.Ok);

                double availability = sumPlan <= 0 ? 0 : Math.Min(1.0, sumWeld / sumPlan) * 100.0;
                double performance = sumWeld <= 0 ? 0 : Math.Min(1.0, sumTotal * tactSeconds / 3600.0 / sumWeld) * 100.0;
                double quality = sumTotal == 0 ? 0 : sumOk * 100.0 / sumTotal;
                double oee = availability * performance * quality / 10000.0;

                _lblAvailability.Text = sumPlan <= 0 ? "--" : availability.ToString("0.0") + "%";
                _lblPerformance.Text = sumWeld <= 0 ? "--" : performance.ToString("0.0") + "%";
                _lblQuality.Text = sumTotal == 0 ? "--" : quality.ToString("0.0") + "%";
                _lblOee.Text = sumTotal == 0 ? "--" : oee.ToString("0.0") + "%";

                if (sumTotal == 0)
                {
                    // 区间内一根都没焊：显示 -- 而不是 0%，避免被误读成"设备利用率 0"
                    _lblOee.ForeColor = PageUi.SubColor;
                }
                else
                {
                    _lblOee.ForeColor = oee >= 85 ? PageUi.OkColor : (oee >= 65 ? PageUi.WarnColor : PageUi.ErrorColor);
                }

                SetStatus(string.Format(
                    "{0} ~ {1}（{2} 天）：焊次 {3}，合格 {4}，累计焊接 {5:0.00} h / 计划 {6:0.00} h；节拍 {7:0.#} s，单日计划工时 {8:0.#} h。",
                    from.ToString("yyyy-MM-dd"), to.ToString("yyyy-MM-dd"), days,
                    sumTotal, sumOk, sumWeld, sumPlan, tactSeconds, planHoursPerDay));
            });
        }

        /// <summary>带设备筛选的当天记录查询（单独抽出来是因为表达式里同时用到闭包变量，可读性好一点）</summary>
        private static List<WeldRecord> FreeSQLHelper_GetRecords(string dayText, int deviceId)
        {
            return FreeSQLHelper.GetList<WeldRecord>(r => r.StartTime.StartsWith(dayText) && r.DeviceId == deviceId);
        }

        private void FillGrid()
        {
            _grid.SuspendLayout();
            _grid.Rows.Clear();

            foreach (OeeRow row in _rows)
            {
                int index = _grid.Rows.Add(
                    row.Day,
                    row.Total,
                    row.Ok,
                    row.Ng,
                    row.WeldHours.ToString("0.00"),
                    row.PlanHours.ToString("0.0"),
                    row.Availability.ToString("0.0") + "%",
                    row.Performance.ToString("0.0") + "%",
                    row.Quality.ToString("0.0") + "%",
                    row.Oee.ToString("0.0") + "%");

                // OEE 低于 65% 标红，低于 85% 标橙，方便快速定位薄弱日
                if (row.Oee < 65) _grid.Rows[index].Cells["oee"].Style.ForeColor = PageUi.ErrorColor;
                else if (row.Oee < 85) _grid.Rows[index].Cells["oee"].Style.ForeColor = PageUi.WarnColor;
                else _grid.Rows[index].Cells["oee"].Style.ForeColor = PageUi.OkColor;
            }

            _grid.ResumeLayout();
        }

        private void Export()
        {
            if (_grid.Rows.Count == 0)
            {
                SetStatus("当前没有可导出的数据，请先查询。", true);
                return;
            }
            try
            {
                if (PageUi.ExportCsv(_grid, "OEE记录", this))
                    SetStatus("已导出 " + _grid.Rows.Count + " 行到 CSV 文件。");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出OEE失败", "System");
                SetStatus("导出失败：" + ex.Message, true);
            }
        }

        #endregion

        #region 内部类型

        /// <summary>设备下拉项：显示名称，携带 Id</summary>
        private class DeviceItem
        {
            public int Id { get; private set; }
            public string Name { get; private set; }

            public DeviceItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>一天的 OEE 明细</summary>
        private class OeeRow
        {
            public string Day;
            public int Total;
            public int Ok;
            public int Ng;
            public double WeldHours;
            public double PlanHours;
            public double Availability;
            public double Performance;
            public double Quality;
            public double Oee;
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // OeeRecordUC
            // 
            this.Name = "OeeRecordUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}