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
    /// 时间明细页：一根一根地看焊接时间。
    ///
    /// 现场用它回答三个问题：
    ///   1）某一天的某根产品，到底几点几分开始焊、焊了多久（追溯异常停机的时段）；
    ///   2）当天平均节拍是多少，和标准节拍差多少（判断工艺/设备是否拖节拍）；
    ///   3）不合格品集中在哪个时间段、哪台设备（配合 NG 原因列快速定位）。
    ///
    /// 数据来自视图 v_weld_record（已联好产品/配方/工位/设备/操作员名称，不用再 JOIN）。
    /// </summary>
    public class TimeDetailUC : HomePageBase
    {
        #region 字段

        private readonly DateTimePicker _dtpFrom;
        private readonly DateTimePicker _dtpTo;
        private readonly ComboBox _cboResult;
        private readonly DataGridView _grid;

        private readonly Label _lblCount;
        private readonly Label _lblWeldTime;
        private readonly Label _lblAvgCycle;
        private readonly Label _lblOkRate;

        /// <summary>当前查询结果（导出/统计都用它）</summary>
        private readonly List<VWeldRecord> _records = new List<VWeldRecord>();

        #endregion

        public TimeDetailUC()
            : base("时间明细", "逐条焊接时间记录：开始/结束时间、时长、节拍与结果")
        {
            // ---------- 工具栏 ----------
            _dtpFrom = AddDatePicker("开始", DateTime.Now.Date, 130);
            _dtpTo = AddDatePicker("结束", DateTime.Now.Date, 130);

            _cboResult = AddComboBox("结果", 110);
            _cboResult.Items.AddRange(new object[] { "全部", "合格", "不合格" });
            _cboResult.SelectedIndex = 0;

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
                PageUi.KpiCard("记录数（条）", out _lblCount),
                PageUi.KpiCard("累计焊接时长(h)", out _lblWeldTime),
                PageUi.KpiCard("平均单根时长(s)", out _lblAvgCycle),
                PageUi.KpiCard("合格率", out _lblOkRate));

            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);
            gridCard.Padding = new Padding(10, 8, 10, 10);

            _grid = PageUi.Grid();
            PageUi.AddColumn(_grid, "start", "开始时间", 132);
            PageUi.AddColumn(_grid, "end", "结束时间", 132);
            PageUi.AddColumn(_grid, "duration", "时长(s)", 46, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "no", "记录号", 90);
            PageUi.AddColumn(_grid, "product", "产品", 68);
            PageUi.AddColumn(_grid, "recipe", "配方", 62);
            PageUi.AddColumn(_grid, "station", "工位", 58);
            PageUi.AddColumn(_grid, "batch", "批次", 54);
            PageUi.AddColumn(_grid, "serial", "序列号", 58);
            PageUi.AddColumn(_grid, "current", "电流(A)", 44, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "voltage", "电压(V)", 44, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "result", "结果", 38, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(_grid, "ng", "NG原因", 74);
            PageUi.AddColumn(_grid, "operator", "操作员", 52);

            // 时间列是追溯的关键信息，不允许被挤到显示省略号（宽度不足时表格会出现横向滚动条）
            _grid.Columns["start"].MinimumWidth = 132;
            _grid.Columns["end"].MinimumWidth = 132;
            _grid.Columns["operator"].MinimumWidth = 78;
            gridCard.Controls.Add(_grid);

            layout.Controls.Add(kpi, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);
            Body.Controls.Add(layout);
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            Query();
        }

        protected override void OnPageVisible()
        {
            Query();
        }

        #endregion

        #region 查询

        private void Query()
        {
            Guard("查询时间明细", () =>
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
                if (days > 31)
                {
                    SetStatus("明细查询区间最长 31 天，请缩小范围。", true);
                    return;
                }

                WeldResult? resultFilter = null;
                if (_cboResult.SelectedIndex == 1) resultFilter = WeldResult.Ok;
                else if (_cboResult.SelectedIndex == 2) resultFilter = WeldResult.Ng;

                _records.Clear();

                // 每天取最近 500 条，倒序汇总（明细页只看近期，翻历史请缩小日期范围）
                const int perDay = 500;
                for (int i = days - 1; i >= 0; i--)
                {
                    string dayText = from.AddDays(i).ToString("yyyy-MM-dd");

                    List<VWeldRecord> list;
                    if (resultFilter.HasValue)
                    {
                        WeldResult wanted = resultFilter.Value;
                        list = FreeSQLHelper.Top<VWeldRecord>(perDay,
                            r => r.StartTime.StartsWith(dayText) && r.Result == wanted,
                            r => r.StartTime, false);
                    }
                    else
                    {
                        list = FreeSQLHelper.Top<VWeldRecord>(perDay,
                            r => r.StartTime.StartsWith(dayText), r => r.StartTime, false);
                    }

                    _records.AddRange(list);
                }

                FillGrid();
                UpdateKpi();

                SetStatus(string.Format("{0} ~ {1}：{2} 条记录（每天最多取 {3} 条）。",
                    from.ToString("yyyy-MM-dd"), to.ToString("yyyy-MM-dd"), _records.Count, perDay));
            });
        }

        private void FillGrid()
        {
            _grid.SuspendLayout();
            _grid.Rows.Clear();

            foreach (VWeldRecord r in _records)
            {
                int index = _grid.Rows.Add(
                    r.StartTime,
                    string.IsNullOrEmpty(r.EndTime) ? "-" : r.EndTime,
                    (r.DurationMs / 1000.0).ToString("0.0"),
                    r.RecordNo,
                    string.IsNullOrEmpty(r.ProductName) ? "-" : r.ProductName,
                    string.IsNullOrEmpty(r.RecipeCode) ? "-" : r.RecipeCode,
                    string.IsNullOrEmpty(r.StationName) ? "-" : r.StationName,
                    string.IsNullOrEmpty(r.BatchNo) ? "-" : r.BatchNo,
                    string.IsNullOrEmpty(r.SerialNo) ? "-" : r.SerialNo,
                    r.AvgCurrent.ToString("0.0"),
                    r.AvgVoltage.ToString("0.0"),
                    r.Result.ToText(),
                    string.IsNullOrEmpty(r.NgDesc) ? (string.IsNullOrEmpty(r.NgCode) ? "" : r.NgCode) : r.NgDesc,
                    string.IsNullOrEmpty(r.OperatorName) ? "-" : r.OperatorName);

                if (r.Result == WeldResult.Ng)
                    _grid.Rows[index].DefaultCellStyle.ForeColor = PageUi.ErrorColor;
            }

            _grid.ResumeLayout();
        }

        private void UpdateKpi()
        {
            int count = _records.Count;
            int ok = _records.Count(r => r.Result == WeldResult.Ok);
            double totalHours = _records.Sum(r => r.DurationMs) / 3600000.0;
            double avgSeconds = count == 0 ? 0 : _records.Average(r => r.DurationMs / 1000.0);
            double okRate = count == 0 ? 0 : ok * 100.0 / count;

            _lblCount.Text = count.ToString();
            _lblWeldTime.Text = totalHours.ToString("0.00");
            _lblAvgCycle.Text = count == 0 ? "--" : avgSeconds.ToString("0.0");
            _lblOkRate.Text = count == 0 ? "--" : okRate.ToString("0.0") + "%";
            _lblOkRate.ForeColor = count == 0 ? PageUi.TextColor
                : (okRate >= 98 ? PageUi.OkColor : (okRate >= 95 ? PageUi.WarnColor : PageUi.ErrorColor));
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
                if (PageUi.ExportCsv(_grid, "焊接时间明细", this))
                    SetStatus("已导出 " + _grid.Rows.Count + " 条明细。");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出时间明细失败", "System");
                SetStatus("导出失败：" + ex.Message, true);
            }
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // TimeDetailUC
            // 
            this.Name = "TimeDetailUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}