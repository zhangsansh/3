using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Entity;
using Helper;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 数据图表页：
    ///   上半部分——按天统计的产量柱状图 + 良率折线图（GDI+ 自绘，项目没有引用 Chart 控件库）；
    ///   下半部分——区间内的焊接记录列表，双击某一行可以看这次焊接的电流/电压曲线。
    ///
    /// 之所以自绘：WinForms 自带的 Chart 在 System.Windows.Forms.DataVisualization 里，
    /// 这个项目的 csproj 没引用该程序集，硬加引用会给部署多带一个 DLL。
    /// 自绘只依赖 System.Drawing，部署零负担。
    /// </summary>
    public class DataChartUC : HomePageBase
    {
        #region 字段

        private readonly ComboBox _cboRange;
        private readonly ComboBox _cboDevice;
        private readonly DataGridView _grid;
        private readonly TrendChartPanel _chart;
        private readonly Label _lblSummary;

        /// <summary>与表格行一一对应的记录（双击取曲线时用）</summary>
        private readonly List<VWeldRecord> _records = new List<VWeldRecord>();

        #endregion

        public DataChartUC()
            : base("数据图表", "产量 / 良率趋势图，双击记录查看焊接电流曲线")
        {
            // ---------- 工具栏 ----------
            _cboRange = AddComboBox("区间", 110);
            _cboRange.Items.AddRange(new object[] { "近 7 天", "近 14 天", "近 30 天" });
            _cboRange.SelectedIndex = 0;

            _cboDevice = AddComboBox("设备", 170);

            AddToolButton("查询", 76, true, (s, e) => Query());
            AddToolButton("导出记录", 88, false, (s, e) => Export());

            // ---------- 主体 ----------
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            // 图表卡片
            Panel chartCard = PageUi.Card();
            chartCard.Dock = DockStyle.Fill;
            chartCard.Margin = new Padding(0, 0, 0, 10);
            chartCard.Padding = new Padding(12, 8, 12, 10);

            Label chartTitle = new Label();
            chartTitle.Text = "日产量与良率趋势（柱=产量，线=良率）";
            chartTitle.Dock = DockStyle.Top;
            chartTitle.Height = 28;
            chartTitle.TextAlign = ContentAlignment.MiddleLeft;
            chartTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            chartTitle.ForeColor = PageUi.TextColor;
            chartTitle.BackColor = Color.Transparent;

            _chart = new TrendChartPanel();
            _chart.Dock = DockStyle.Fill;

            chartCard.Controls.Add(_chart);
            chartCard.Controls.Add(chartTitle);

            // 记录表卡片
            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);
            gridCard.Padding = new Padding(10, 8, 10, 10);

            _grid = PageUi.Grid();
            PageUi.AddColumn(_grid, "time", "开始时间", 110);
            PageUi.AddColumn(_grid, "no", "记录号", 95);
            PageUi.AddColumn(_grid, "product", "产品", 80);
            PageUi.AddColumn(_grid, "current", "电流(A)", 45, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "voltage", "电压(V)", 45, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "speed", "焊速(mm/min)", 70, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "result", "结果", 40, DataGridViewContentAlignment.MiddleCenter);
            _grid.CellDoubleClick += Grid_CellDoubleClick;
            gridCard.Controls.Add(_grid);

            layout.Controls.Add(chartCard, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);
            Body.Controls.Add(layout);

            // ---------- 右上角汇总 ----------
            _lblSummary = new Label();
            _lblSummary.AutoSize = true;
            _lblSummary.Font = new Font("微软雅黑", 9F);
            _lblSummary.ForeColor = PageUi.SubColor;
            _lblSummary.Text = "--";
            _lblSummary.Margin = new Padding(0, 4, 0, 0);
            HeaderRight.Controls.Add(_lblSummary);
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

        private void LoadDeviceList()
        {
            Guard("加载设备列表", () =>
            {
                if (!RequireDb()) return;

                _cboDevice.Items.Clear();
                _cboDevice.Items.Add(new DeviceItem(0, "全部设备"));
                foreach (Device d in FreeSQLHelper.GetList<Device>(null, x => x.Id))
                    _cboDevice.Items.Add(new DeviceItem(d.Id, d.DeviceName));
                _cboDevice.SelectedIndex = 0;
            });
        }

        #endregion

        #region 查询

        private void Query()
        {
            Guard("查询图表数据", () =>
            {
                if (!RequireDb()) return;

                int days = 7;
                if (_cboRange.SelectedIndex == 1) days = 14;
                else if (_cboRange.SelectedIndex == 2) days = 30;

                DeviceItem deviceItem = _cboDevice.SelectedItem as DeviceItem;
                int deviceId = deviceItem == null ? 0 : deviceItem.Id;

                DateTime today = DateTime.Now.Date;
                DateTime from = today.AddDays(-(days - 1));

                List<string> labels = new List<string>();
                List<double> outputs = new List<double>();
                List<double> yields = new List<double>();

                for (int i = 0; i < days; i++)
                {
                    DateTime day = from.AddDays(i);
                    string dayText = day.ToString("yyyy-MM-dd");

                    List<WeldRecord> list = deviceId > 0
                        ? FreeSQLHelper.GetList<WeldRecord>(r => r.StartTime.StartsWith(dayText) && r.DeviceId == deviceId)
                        : FreeSQLHelper.GetList<WeldRecord>(r => r.StartTime.StartsWith(dayText));

                    int total = list.Count;
                    int ok = list.Count(r => r.Result == WeldResult.Ok);

                    labels.Add(day.ToString("MM-dd"));
                    outputs.Add(total);
                    yields.Add(total == 0 ? 0 : ok * 100.0 / total);
                }

                // 图表只画到"今天"，未来的日期不占位
                _chart.SetData(labels.ToArray(), outputs.ToArray(), yields.ToArray());
                _chart.Invalidate();

                // ---------- 记录列表 ----------
                LoadRecords(from, today, deviceId, days);

                double sumOutput = outputs.Sum();
                double avgYield = outputs.Sum() == 0
                    ? 0
                    : yields.Select((y, idx) => y * outputs[idx]).Sum() / outputs.Sum();

                _lblSummary.Text = string.Format("{0} ~ {1}：共 {2} 根，加权良率 {3:0.0}%",
                    from.ToString("MM-dd"), today.ToString("MM-dd"), sumOutput, avgYield);

                SetStatus(string.Format("近 {0} 天共 {1} 根焊次，列表显示最近 {2} 条记录；双击记录可查看电流曲线。",
                    days, sumOutput, _records.Count));
            });
        }

        private void LoadRecords(DateTime from, DateTime to, int deviceId, int days)
        {
            _records.Clear();

            // 按天倒序取，凑够 300 条就停（本地 SQLite，300 条足够看趋势）
            const int maxRows = 300;
            for (int i = days - 1; i >= 0 && _records.Count < maxRows; i--)
            {
                string dayText = from.AddDays(i).ToString("yyyy-MM-dd");
                int remain = maxRows - _records.Count;

                List<VWeldRecord> list = deviceId > 0
                    ? FreeSQLHelper.Top<VWeldRecord>(remain, r => r.StartTime.StartsWith(dayText) && r.DeviceId == deviceId,
                        r => r.StartTime, false)
                    : FreeSQLHelper.Top<VWeldRecord>(remain, r => r.StartTime.StartsWith(dayText),
                        r => r.StartTime, false);

                _records.AddRange(list);
            }

            _grid.SuspendLayout();
            _grid.Rows.Clear();

            foreach (VWeldRecord r in _records)
            {
                int index = _grid.Rows.Add(
                    r.StartTime,
                    r.RecordNo,
                    string.IsNullOrEmpty(r.ProductName) ? "-" : r.ProductName,
                    r.AvgCurrent.ToString("0.0"),
                    r.AvgVoltage.ToString("0.0"),
                    r.AvgWeldSpeed.ToString("0"),
                    r.Result.ToText());

                if (r.Result == WeldResult.Ng)
                    _grid.Rows[index].DefaultCellStyle.ForeColor = PageUi.ErrorColor;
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
                if (PageUi.ExportCsv(_grid, "焊接记录", this))
                    SetStatus("已导出 " + _grid.Rows.Count + " 行记录。");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出焊接记录失败", "System");
                SetStatus("导出失败：" + ex.Message, true);
            }
        }

        #endregion

        #region 曲线查看

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _records.Count) return;

            VWeldRecord record = _records[e.RowIndex];

            Guard("加载焊接曲线", () =>
            {
                if (!RequireDb()) return;

                List<WeldCurve> curves = FreeSQLHelper.GetList<WeldCurve>(
                    c => c.RecordId == record.Id, c => c.SeqNo);

                if (curves.Count == 0)
                {
                    SetStatus("记录 " + record.RecordNo + " 没有采样曲线（可能是模拟数据或采集未开启）。", true);
                    return;
                }

                using (CurveViewForm form = new CurveViewForm(record, curves))
                {
                    form.ShowDialog(this);
                }
            });
        }

        #endregion

        #region 内部类型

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

        /// <summary>
        /// 柱状图 + 折线图（双 Y 轴）自绘控件：
        ///   左轴 = 当日产量（根），右轴 = 良率（0~100%）；
        ///   柱子太密时自动隔几个画一个日期标签，避免文字叠在一起。
        /// </summary>
        private class TrendChartPanel : Panel
        {
            private string[] _labels = new string[0];
            private double[] _output = new double[0];
            private double[] _yield = new double[0];

            public TrendChartPanel()
            {
                DoubleBuffered = true;
                BackColor = Color.White;
                ResizeRedraw = true;
            }

            public void SetData(string[] labels, double[] output, double[] yield)
            {
                _labels = labels ?? new string[0];
                _output = output ?? new double[0];
                _yield = yield ?? new double[0];
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                Rectangle area = new Rectangle(56, 22, Width - 56 - 56, Height - 22 - 40);
                if (area.Width <= 20 || area.Height <= 20) return;

                int count = _labels.Length;
                if (count == 0 || _output.Length != count)
                {
                    using (Font f = new Font("微软雅黑", 10F))
                    using (SolidBrush b = new SolidBrush(PageUi.SubColor))
                    {
                        string text = "暂无数据";
                        SizeF size = g.MeasureString(text, f);
                        g.DrawString(text, f, b, area.Left + (area.Width - size.Width) / 2,
                            area.Top + (area.Height - size.Height) / 2);
                    }
                    return;
                }

                // 左轴上限取整到 5 的倍数，图表刻度才是整数
                double maxOutput = Math.Max(1, _output.Max());
                double axisMax = Math.Ceiling(maxOutput * 1.15 / 5.0) * 5.0;

                using (Font axisFont = new Font("微软雅黑", 8F))
                using (Pen gridPen = new Pen(PageUi.LineColor))
                using (Pen axisPen = new Pen(Color.FromArgb(210, 218, 228)))
                using (SolidBrush textBrush = new SolidBrush(PageUi.SubColor))
                {
                    // 横向网格 + 左右刻度
                    // lines 取 5：左轴上限是 5 的倍数，5 等分后每格都是整数，不会出现 2.5、7.5 这种刻度
                    const int lines = 5;
                    for (int i = 0; i <= lines; i++)
                    {
                        int y = area.Bottom - area.Height * i / lines;
                        g.DrawLine(gridPen, area.Left, y, area.Right, y);

                        double leftValue = axisMax * i / lines;
                        string leftText = leftValue.ToString("0");
                        g.DrawString(leftText, axisFont, textBrush,
                            area.Left - 8 - g.MeasureString(leftText, axisFont).Width, y - 8);

                        string rightText = (100.0 * i / lines).ToString("0") + "%";
                        g.DrawString(rightText, axisFont, textBrush, area.Right + 8, y - 8);
                    }

                    g.DrawLine(axisPen, area.Left, area.Top, area.Left, area.Bottom);
                    g.DrawLine(axisPen, area.Right, area.Top, area.Right, area.Bottom);

                    // 柱子
                    double slot = area.Width / (double)count;
                    double barWidth = Math.Max(4.0, Math.Min(38.0, slot * 0.55));

                    using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(150, PageUi.Accent)))
                    {
                        for (int i = 0; i < count; i++)
                        {
                            double h = area.Height * (_output[i] / axisMax);
                            float x = (float)(area.Left + slot * i + (slot - barWidth) / 2);
                            float y = (float)(area.Bottom - h);
                            RectangleF rect = new RectangleF(x, y, (float)barWidth, (float)h);
                            if (rect.Height > 0) g.FillRectangle(barBrush, rect);
                        }
                    }

                    // 良率折线
                    PointF[] points = new PointF[count];
                    for (int i = 0; i < count; i++)
                    {
                        float x = (float)(area.Left + slot * i + slot / 2);
                        float y = (float)(area.Bottom - area.Height * (_yield[i] / 100.0));
                        points[i] = new PointF(x, y);
                    }

                    if (points.Length >= 2)
                    {
                        using (Pen linePen = new Pen(PageUi.WarnColor, 2F))
                            g.DrawLines(linePen, points);
                    }

                    using (SolidBrush dotBrush = new SolidBrush(PageUi.WarnColor))
                    {
                        foreach (PointF p in points)
                            g.FillEllipse(dotBrush, p.X - 3, p.Y - 3, 6, 6);
                    }

                    // X 轴日期标签：超过 12 个点就隔位显示，免得挤成一团
                    int step = count <= 12 ? 1 : (int)Math.Ceiling(count / 12.0);
                    for (int i = 0; i < count; i += step)
                    {
                        SizeF size = g.MeasureString(_labels[i], axisFont);
                        float x = (float)(area.Left + slot * i + (slot - size.Width) / 2);
                        g.DrawString(_labels[i], axisFont, textBrush, x, area.Bottom + 8);
                    }
                }

                // 图例
                using (Font legendFont = new Font("微软雅黑", 8.5F))
                using (SolidBrush legendBrush = new SolidBrush(PageUi.SubColor))
                using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(150, PageUi.Accent)))
                using (Pen linePen = new Pen(PageUi.WarnColor, 2F))
                {
                    float x = area.Left;
                    float y = 4;
                    g.FillRectangle(barBrush, x, y + 3, 14, 9);
                    g.DrawString("产量（根）", legendFont, legendBrush, x + 18, y);
                    x += 90;
                    g.DrawLine(linePen, x, y + 8, x + 18, y + 8);
                    g.DrawString("良率（%）", legendFont, legendBrush, x + 22, y);
                }
            }
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DataChartUC
            // 
            this.Name = "DataChartUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}