using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.DataPages
{
    /// <summary>
    /// OEE 图表（数据统计页的“OEE图表”按钮）：
    /// 时间开动率 A、性能开动率 P、良品率 Q 与综合 OEE 的一日走势。
    ///
    /// 数据落库（Entity.OeeHourRecord → tb_oee_hour_record）：
    ///   一条记录 = 某机台某一小时的计划时间、运行时间、停机时间、节拍、产量、良品数，
    ///   三个分项都由原始字段重算（不用表里冗余的比率列，避免存储快照和原始数据不一致）：
    ///       A = 运行分钟 / 计划分钟；
    ///       P = 节拍秒 × 总产量 / (运行分钟 × 60)；
    ///       Q = 良品数 / 总产量；
    ///       OEE = A × P × Q。
    ///
    /// 三张图各管一件事：
    ///   1）每小时 OEE（柱）+ A / P / Q（三条折线，同一 0~100% 轴）+ 85% 目标虚线 → 看走势与偏离；
    ///   2）OEE 损失瀑布：计划 100% → 停机损失 → 可用 → 速度损失 → 性能 → 质量损失 → OEE，
    ///      直接看出今天丢在哪一段（停机多、开不快、还是不良多）；
    ///   3）白班 / 夜班对比：A·P·Q·OEE 四组柱，两边各一根，比较两个班的差距。
    ///
    /// 页面构成（控件都在 OEEChartUC.Designer.cs 里声明）：
    ///   筛选条（日期 / 机台 / 班次 + 查询、刷新、生成演示数据、导出 CSV）；
    ///   KPI 5 卡（OEE、A、P、Q、产量/良品）；
    ///   三张自绘图表；底部左「小时明细」（点表头排序）+ 右「运行日志」（分色 + 清空）；状态条。
    ///
    /// 口径：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59（按自然日切分）；
    ///   - 日汇总按“分钟加权”：A = Σ运行 / Σ计划，P = Σ理想时间 / Σ运行，Q = Σ良品 / Σ产量，
    ///     不是把 24 个小时的比率简单平均（那样小产量小时会虚高）；
    ///   - 班次筛选只影响“上色与参与汇总的小时”，24 小时图保留全部小时位置，口径外画灰。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()；
    /// 页面加载即自动查询当天数据。
    /// </summary>
    public partial class OEEChartUC : SubPageBase
    {
        #region 常量与配色

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\OEE）</summary>
        private const string LogCategory = "OEE";

        private const int HoursPerDay = 24;
        private const int DayShiftStartHour = 8;
        private const int DayShiftEndHour = 19;

        /// <summary>OEE 目标线（%）</summary>
        private const double TargetOee = 85.0;

        /// <summary>日志最多保留多少行</summary>
        private const int MaxLogLines = 400;

        // 图表边距
        private const int ChartLeft = 36;
        private const int ChartRight = 10;
        private const int ChartTop = 20;
        private const int ChartBottom = 20;

        private static readonly Color DayColor = Color.FromArgb(51, 112, 255);     // A / 白班
        private static readonly Color PerfColor = Color.FromArgb(13, 148, 136);    // P
        private static readonly Color QualityColor = Color.FromArgb(245, 158, 11); // Q
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);   // 夜班
        private static readonly Color OeeGood = Color.FromArgb(22, 163, 74);
        private static readonly Color OeeWarn = Color.FromArgb(245, 158, 11);
        private static readonly Color OeeBad = Color.FromArgb(225, 77, 67);
        private static readonly Color LossColor = Color.FromArgb(240, 132, 124);
        private static readonly Color DimColor = Color.FromArgb(226, 229, 235);
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);
        private static readonly Color TextMain = Color.FromArgb(78, 82, 90);

        /// <summary>小时级“停机倾向”：换型/交接/午休/夜班前段容易停</summary>
        private static readonly double[] DowntimeBase =
        {
            4.5, 5.0, 5.5, 6.5, 7.5, 9.0,
            8.0, 4.5, 12.0, 3.0, 3.0, 4.0,
            15.0, 3.5, 3.0, 4.5, 6.0, 9.0,
            11.0, 4.0, 13.0, 4.0, 5.0, 6.0
        };

        /// <summary>小时级“开快程度”基准（1.0 = 按标准节拍跑）</summary>
        private static readonly double[] SpeedBase =
        {
            0.94, 0.95, 0.95, 0.93, 0.92, 0.91,
            0.90, 0.94, 0.86, 0.96, 0.96, 0.95,
            0.88, 0.96, 0.96, 0.95, 0.94, 0.92,
            0.90, 0.95, 0.87, 0.95, 0.94, 0.93
        };

        #endregion

        #region 内部类型

        /// <summary>日志级别（决定日志面板里的文字颜色）</summary>
        private enum LogLevel
        {
            Info,
            Success,
            Warn,
            Error
        }

        /// <summary>机台下拉项</summary>
        private sealed class DeviceItem
        {
            public DeviceItem(string code, string name)
            {
                Code = code;
                Name = name;
            }

            public string Code { get; private set; }
            public string Name { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>一小时的 OEE 分项（0~1），由原始字段算出来</summary>
        private struct OeeMetrics
        {
            public double A;
            public double P;
            public double Q;
            public double Oee;
            public int Total;
            public int Good;
        }

        /// <summary>区间汇总（同样按分钟加权）</summary>
        private struct OeeSummary
        {
            public double A;
            public double P;
            public double Q;
            public double Oee;
            public int Total;
            public int Good;
            public double PlanMinutes;
            public double RunMinutes;
            public double DownMinutes;
        }

        /// <summary>图例一项</summary>
        private struct LegendEntry
        {
            public LegendEntry(Color color, string text)
            {
                Color = color;
                Text = text;
            }

            public Color Color;
            public string Text;
        }

        #endregion

        #region 字段

        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>当前日期 + 机台的全部小时记录</summary>
        private readonly List<OeeHourRecord> _rows = new List<OeeHourRecord>();

        /// <summary>应用班次筛选后的记录（KPI / 明细 / 瀑布图基于它）</summary>
        private readonly List<OeeHourRecord> _filtered = new List<OeeHourRecord>();

        /// <summary>24 小时分项（全部小时都算，班次筛选只决定看不看）</summary>
        private readonly double[] _hourA = new double[HoursPerDay];
        private readonly double[] _hourP = new double[HoursPerDay];
        private readonly double[] _hourQ = new double[HoursPerDay];
        private readonly double[] _hourOee = new double[HoursPerDay];
        private readonly bool[] _hourHasData = new bool[HoursPerDay];

        private string _sortColumn = string.Empty;
        private bool _sortDescending;

        private Font _axisFont;
        private Font _legendFont;
        private Font _emptyFont;
        private Font _valueFont;

        /// <summary>趋势图上鼠标所在小时，-1 表示不在图内</summary>
        private int _hoverHour = -1;

        private bool _suppressEvents;
        private bool _querying;
        private bool _tableReady;
        private bool _fromDatabase;
        private string _dataNote = string.Empty;

        #endregion

        #region 构造与生命周期

        public OEEChartUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 7.5F);
            _legendFont = new Font("微软雅黑", 8F);
            _emptyFont = new Font("微软雅黑", 9F);
            _valueFont = new Font("微软雅黑", 7.5F, FontStyle.Bold);

            dtpDate.Value = DateTime.Today;

            EnableDoubleBuffer(canvasTrend);
            EnableDoubleBuffer(canvasLoss);
            EnableDoubleBuffer(canvasShift);

            canvasTrend.Paint += CanvasTrend_Paint;
            canvasTrend.MouseMove += CanvasTrend_MouseMove;
            canvasTrend.MouseLeave += CanvasTrend_MouseLeave;

            canvasLoss.Paint += CanvasLoss_Paint;
            canvasShift.Paint += CanvasShift_Paint;

            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            btnClearLog.Click += OnClearLogClick;

            dtpDate.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnFilterChanged;
            cboShift.SelectedIndexChanged += OnShiftFilterChanged;

            toolTip1.SetToolTip(btnDemo, "删除该机台当天的 OEE 记录，重新生成 24 小时预设并写入数据库");
            toolTip1.SetToolTip(btnExport, "导出小时明细 + 分项汇总 + 损失分解");
            toolTip1.SetToolTip(dtpDate, "统计日期（按自然日，白班 08:00-19:59）");
            toolTip1.SetToolTip(btnClearLog, "清空右侧运行日志（不影响文件日志）");
            toolTip1.SetToolTip(canvasTrend, "悬停某小时可看该小时的 A / P / Q / OEE 与产量");
            toolTip1.SetToolTip(gridDetail, "点表头排序：可按停机、产量、良品率、A、P、OEE 排");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装筛选下拉（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildGridColumns();
            LoadDevices();
            LoadFilterCombo();

            AppendLog("页面初始化完成：" + _devices.Count + " 台设备，目标 OEE " + TargetOee.ToString("0") + "%");
            LogHelper.Info("OEE 图表页初始化完成", PageLogCategory);
        }

        /// <summary>每次进入本页：自动查询当天数据（页面加载即出数）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();
            QueryData();
        }

        private void OnPageDisposed(object sender, EventArgs e)
        {
            if (_axisFont != null) { _axisFont.Dispose(); _axisFont = null; }
            if (_legendFont != null) { _legendFont.Dispose(); _legendFont = null; }
            if (_emptyFont != null) { _emptyFont.Dispose(); _emptyFont = null; }
            if (_valueFont != null) { _valueFont.Dispose(); _valueFont = null; }
        }

        #endregion

        #region 初始化

        /// <summary>明细列：时间 / 班次 / 停机 / 运行 / 产量 / 良品 / 良品率 / A / P / OEE</summary>
        private void BuildGridColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddColumn("colTime", "时间", 58, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colShift", "班次", 44, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("colStop", "停机(min)", 66, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colRun", "运行(min)", 66, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colTotal", "产量", 56, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colGood", "良品", 56, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colQ", "良品率", 62, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colA", "时间开动率", 76, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colP", "性能开动率", 76, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colOee", "OEE", 60, DataGridViewContentAlignment.MiddleRight);
        }

        private void AddColumn(string name, string header, int weight, DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.Programmatic;
            column.DefaultCellStyle.Alignment = align;
            gridDetail.Columns.Add(column);
        }

        /// <summary>机台下拉：优先 tb_device 启用设备，库不可用 / 没记录时用演示机台</summary>
        private void LoadDevices()
        {
            _devices.Clear();

            if (FreeSQLHelper.IsInitialized)
            {
                try
                {
                    List<Device> list = FreeSQLHelper.GetList<Device>(d => d.Enable, d => d.Id);
                    if (list != null)
                    {
                        foreach (Device device in list)
                        {
                            string code = string.IsNullOrWhiteSpace(device.DeviceCode)
                                ? "DEV-" + device.Id
                                : device.DeviceCode.Trim();
                            string name = string.IsNullOrWhiteSpace(device.DeviceName)
                                ? code
                                : device.DeviceName.Trim();
                            _devices.Add(new DeviceItem(code, name));
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取设备台账失败，改用演示机台：" + ex.Message, LogCategory);
                }
            }

            if (_devices.Count == 0)
            {
                _devices.Add(new DeviceItem("WELD-01", "焊接机-01"));
                _devices.Add(new DeviceItem("WELD-02", "焊接机-02"));
                _devices.Add(new DeviceItem("WELD-03", "焊接机-03"));
            }

            _suppressEvents = true;
            cboDevice.Items.Clear();
            foreach (DeviceItem item in _devices) cboDevice.Items.Add(item);
            cboDevice.SelectedIndex = 0;
            _suppressEvents = false;
        }

        private void LoadFilterCombo()
        {
            _suppressEvents = true;

            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = 0;

            _suppressEvents = false;
        }

        #endregion

        #region 事件

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryData();
        }

        private void OnRefreshClick(object sender, EventArgs e)
        {
            QueryData();
            AppendLog("手动刷新：" + dtpDate.Value.ToString("yyyy-MM-dd") + " · " + SelectedDeviceName);
        }

        private void OnClearLogClick(object sender, EventArgs e)
        {
            rtbLog.Clear();
            AppendLog("日志已清空", LogLevel.Warn);
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || !Visible) return;
            QueryData();
        }

        /// <summary>班次只影响聚合口径与上色，不重新取数</summary>
        private void OnShiftFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || !Visible) return;

            ApplyAggregation();
            UpdateKpi();
            BindDetail();
            InvalidateCharts();
            UpdateStatus(dtpDate.Value.Date);

            AppendLog("班次口径切换为：" + Convert.ToString(cboShift.SelectedItem));
        }

        /// <summary>点明细表头：按该列排序（比率类默认升序=最差在前，产量类默认降序）</summary>
        private void OnDetailHeaderClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= gridDetail.Columns.Count) return;

            string name = gridDetail.Columns[e.ColumnIndex].Name;

            if (_sortColumn == name)
            {
                _sortDescending = !_sortDescending;
            }
            else
            {
                _sortColumn = name;
                // 停机 / 产量：先看大的；比率类：先看差的
                _sortDescending = name == "colStop" || name == "colRun" || name == "colTotal" || name == "colGood";
            }

            UpdateSortGlyph();
            BindDetail();

            AppendLog(string.Format("明细排序：{0} {1}",
                gridDetail.Columns[e.ColumnIndex].HeaderText,
                _sortDescending ? "降序" : "升序"));
        }

        #endregion

        #region 数据：建表、查询、预设

        private static string TableName
        {
            get { return FreeSQLHelper.GetTableName(typeof(OeeHourRecord)); }
        }

        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<OeeHourRecord>();
                _tableReady = true;

                if (created)
                {
                    AppendLog("已自动创建 OEE 表：" + TableName, LogLevel.Success);
                    LogHelper.Info("已创建 OEE 表：" + TableName, LogCategory);
                }
                return true;
            }
            catch (Exception ex)
            {
                AppendLog("创建 OEE 表失败：" + ex.Message, LogLevel.Error);
                LogHelper.Warn("创建 OEE 表失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>一次完整刷新：取数 → 聚合 → KPI / 明细 / 图表 / 状态条</summary>
        private void QueryData()
        {
            if (_querying || IsDisposed) return;

            _querying = true;
            try
            {
                if (cboDevice.SelectedItem == null)
                {
                    ClearView("请先在「系统设置 → 设备台账」中配置机台");
                    return;
                }

                DateTime date = dtpDate.Value.Date;

                LoadData(date);
                ApplyAggregation();
                UpdateKpi();
                BindDetail();
                InvalidateCharts();
                UpdateStatus(date);

                OeeSummary summary = Summarize(_filtered);

                AppendLog(string.Format("查询完成：{0} · {1} · {2} 条记录 · OEE {3:0.0}%",
                    SelectedDeviceName, date.ToString("yyyy-MM-dd"), _rows.Count, summary.Oee * 100),
                    LogLevel.Success);
            }
            catch (Exception ex)
            {
                AppendLog("查询失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "OEE 图表刷新失败", LogCategory);
                lblStatus.Text = "统计失败：" + ex.Message;
            }
            finally
            {
                _querying = false;
            }
        }

        /// <summary>
        /// 取当天数据：库里有就用；整天没有就生成预设并写库；
        /// 库未就绪 / 写库失败时退化为内存数据（状态条与日志都会注明）。
        /// </summary>
        private void LoadData(DateTime date)
        {
            _rows.Clear();
            _fromDatabase = false;
            _dataNote = string.Empty;

            string deviceCode = SelectedDeviceCode;
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (EnsureTable())
            {
                try
                {
                    List<OeeHourRecord> list = FreeSQLHelper.GetList<OeeHourRecord>(
                        r => r.DeviceCode == deviceCode,
                        r => r.Id);

                    if (list != null)
                    {
                        foreach (OeeHourRecord row in list)
                        {
                            if (row.RecordDate == dateText) _rows.Add(row);
                        }
                    }

                    if (_rows.Count == 0)
                    {
                        List<OeeHourRecord> preset = BuildPresetRows(date, deviceCode);

                        int affected = FreeSQLHelper.InsertBatch(preset);
                        _rows.AddRange(preset);

                        if (affected > 0)
                        {
                            AppendLog(string.Format("当天无数据，已生成 {0} 条预设 OEE 记录写入 {1}", affected, TableName),
                                LogLevel.Success);
                            LogHelper.Info(string.Format("OEE 图表：{0} {1} 生成预设 {2} 条", deviceCode, dateText, affected), LogCategory);
                        }
                        else
                        {
                            _dataNote = "预设数据写入失败，当前仅内存显示";
                            AppendLog(_dataNote, LogLevel.Warn);
                        }
                    }

                    _fromDatabase = _rows.Count > 0 && _dataNote.Length == 0;
                    return;
                }
                catch (Exception ex)
                {
                    AppendLog("读取 OEE 表失败，改用内存预设：" + ex.Message, LogLevel.Warn);
                    LogHelper.Warn("读取 OEE 表失败：" + ex.Message, LogCategory);
                    _rows.Clear();
                }
            }

            _rows.AddRange(BuildPresetRows(date, deviceCode));
            _dataNote = FreeSQLHelper.IsInitialized ? "数据库表不可用，当前仅内存显示" : "数据库未就绪，当前仅内存显示";
        }

        /// <summary>
        /// 生成某机台某天的 OEE 预设（种子 = 机台 + 日期，同一天反复进入结果一致）：
        /// 计划 60 分钟；停机按 DowntimeBase 起伏，随机挑 2 个小时插入一次大停机（20~35 分钟）；
        /// 节拍 10~14 秒（焊接节拍），实际速度按 SpeedBase 打折；
        /// 良品率 96.5%~99.8%，随机 1~2 个小时出现质量波动（92% 左右）。
        /// 所有比率都按 A = 运行/计划、P = 节拍×产量/(运行×60)、Q = 良品/产量 反算并落库。
        /// </summary>
        private List<OeeHourRecord> BuildPresetRows(DateTime date, string deviceCode)
        {
            List<OeeHourRecord> rows = new List<OeeHourRecord>();

            int seed = StableHash(deviceCode + "|OEE|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            Random random = new Random(seed);

            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // 设备节拍：焊机 10~14 秒/件
            double cycle = 10.0 + random.Next(0, 41) / 10.0;

            // 当天两次大停机（故障 / 换型）
            int bigStop1 = 6 + random.Next(16);
            int bigStop2 = 6 + random.Next(16);
            if (bigStop2 == bigStop1) bigStop2 = (bigStop1 + 7) % HoursPerDay;

            // 当天 1~2 个小时质量波动
            int badQualityHour = random.Next(HoursPerDay);

            // 当天整体状态：0.92~1.06
            double mood = 0.92 + random.NextDouble() * 0.14;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool isDayShift = IsDayShiftHour(hour);

                double plan = 60.0;
                double downtime = DowntimeBase[hour] * (0.6 + random.NextDouble() * 0.9) * (isDayShift ? 1.0 : 1.15);

                if (hour == bigStop1 || hour == bigStop2)
                {
                    downtime += 20 + random.Next(16);
                }

                if (downtime > plan - 8) downtime = plan - 8;
                if (downtime < 0) downtime = 0;

                double run = plan - downtime;

                // 实际速度 = 基准 × 状态，封顶 1（跑不过标准节拍）
                double speed = SpeedBase[hour] * mood * (0.97 + random.NextDouble() * 0.06);
                if (speed > 1.0) speed = 1.0;
                if (speed < 0.55) speed = 0.55;

                int maxOutput = (int)Math.Floor(run * 60.0 / cycle);
                int total = (int)Math.Floor(maxOutput * speed);
                if (total < 0) total = 0;

                double qualityRate = 0.965 + random.NextDouble() * 0.033;
                if (hour == badQualityHour) qualityRate = 0.905 + random.NextDouble() * 0.03;

                int good = (int)Math.Floor(total * qualityRate);
                if (good > total) good = total;
                if (good < 0) good = 0;

                double a = plan > 0 ? run / plan : 0;
                double idealMinutes = cycle * total / 60.0;
                double p = run > 0 ? idealMinutes / run : 0;
                double q = total > 0 ? (double)good / total : 0;

                if (a > 1) a = 1;
                if (p > 1) p = 1;
                if (q > 1) q = 1;

                OeeHourRecord row = new OeeHourRecord();
                row.DeviceCode = deviceCode;
                row.RecordDate = dateText;
                row.HourIndex = hour;
                row.Shift = isDayShift ? 0 : 1;
                row.PlanMinutes = Math.Round(plan, 1);
                row.RunMinutes = Math.Round(run, 1);
                row.DowntimeMinutes = Math.Round(downtime, 1);
                row.IdealCycleSeconds = Math.Round(cycle, 1);
                row.TotalCount = total;
                row.GoodCount = good;
                row.Availability = Math.Round(a, 4);
                row.Performance = Math.Round(p, 4);
                row.Quality = Math.Round(q, 4);
                row.Oee = Math.Round(a * p * q, 4);

                if (hour == bigStop1 || hour == bigStop2)
                {
                    row.Remark = downtime > 28 ? "设备故障停机（等备件）" : "换型 / 调机停机";
                }
                else if (hour == 12 || hour == 18)
                {
                    row.Remark = "午休 / 交接班停机";
                }
                else if (hour == badQualityHour)
                {
                    row.Remark = "质量波动，不良偏高";
                }
                else if (downtime > 10)
                {
                    row.Remark = "等待物料 / 参数调整";
                }
                else
                {
                    row.Remark = string.Empty;
                }

                row.CreateTime = now;

                rows.Add(row);
            }

            return rows;
        }

        #endregion

        #region 聚合与计算

        /// <summary>一小时的 A / P / Q / OEE：统一按原始字段重算，不读表里的冗余比率列</summary>
        private static OeeMetrics Compute(OeeHourRecord row)
        {
            OeeMetrics metrics = new OeeMetrics();

            if (row == null) return metrics;

            double plan = row.PlanMinutes;
            double run = row.RunMinutes;
            int total = row.TotalCount;
            int good = row.GoodCount;

            metrics.Total = total;
            metrics.Good = good;

            metrics.A = plan > 0 ? Clamp01(run / plan) : 0;

            double idealMinutes = row.IdealCycleSeconds * total / 60.0;
            metrics.P = run > 0 ? Clamp01(idealMinutes / run) : 0;

            metrics.Q = total > 0 ? Clamp01((double)good / total) : 0;

            metrics.Oee = metrics.A * metrics.P * metrics.Q;

            return metrics;
        }

        /// <summary>区间汇总：按分钟加权，不是比率的简单平均</summary>
        private static OeeSummary Summarize(List<OeeHourRecord> rows)
        {
            OeeSummary summary = new OeeSummary();

            if (rows == null) return summary;

            double plan = 0;
            double run = 0;
            double down = 0;
            double ideal = 0;
            int total = 0;
            int good = 0;

            foreach (OeeHourRecord row in rows)
            {
                plan += row.PlanMinutes;
                run += row.RunMinutes;
                down += row.DowntimeMinutes;
                ideal += row.IdealCycleSeconds * row.TotalCount / 60.0;
                total += row.TotalCount;
                good += row.GoodCount;
            }

            summary.PlanMinutes = plan;
            summary.RunMinutes = run;
            summary.DownMinutes = down;
            summary.Total = total;
            summary.Good = good;

            summary.A = plan > 0 ? Clamp01(run / plan) : 0;
            summary.P = run > 0 ? Clamp01(ideal / run) : 0;
            summary.Q = total > 0 ? Clamp01((double)good / total) : 0;
            summary.Oee = summary.A * summary.P * summary.Q;

            return summary;
        }

        /// <summary>只看某个班次（0 白 / 1 夜）的汇总，用于白夜班对比图</summary>
        private OeeSummary SummarizeShift(int shift)
        {
            List<OeeHourRecord> rows = new List<OeeHourRecord>();

            foreach (OeeHourRecord row in _rows)
            {
                if (row.Shift == shift) rows.Add(row);
            }

            return Summarize(rows);
        }

        /// <summary>按班次筛选出参与统计的小时，并把 24 小时分项算好</summary>
        private void ApplyAggregation()
        {
            Array.Clear(_hourA, 0, HoursPerDay);
            Array.Clear(_hourP, 0, HoursPerDay);
            Array.Clear(_hourQ, 0, HoursPerDay);
            Array.Clear(_hourOee, 0, HoursPerDay);
            Array.Clear(_hourHasData, 0, HoursPerDay);

            _filtered.Clear();

            int shiftFilter = cboShift.SelectedIndex;   // 0 全部 1 白 2 夜

            foreach (OeeHourRecord row in _rows)
            {
                OeeMetrics metrics = Compute(row);

                if (row.HourIndex >= 0 && row.HourIndex < HoursPerDay)
                {
                    _hourA[row.HourIndex] = metrics.A;
                    _hourP[row.HourIndex] = metrics.P;
                    _hourQ[row.HourIndex] = metrics.Q;
                    _hourOee[row.HourIndex] = metrics.Oee;
                    _hourHasData[row.HourIndex] = true;
                }

                if (shiftFilter == 1 && row.Shift != 0) continue;
                if (shiftFilter == 2 && row.Shift != 1) continue;

                _filtered.Add(row);
            }
        }

        /// <summary>该小时是否属于当前班次口径（决定上色还是画灰）</summary>
        private bool InShiftScope(int hour)
        {
            switch (cboShift.SelectedIndex)
            {
                case 1: return IsDayShiftHour(hour);
                case 2: return !IsDayShiftHour(hour);
                default: return true;
            }
        }

        private static double Clamp01(double value)
        {
            if (value < 0) return 0;
            if (value > 1) return 1;
            return value;
        }

        #endregion

        #region 界面刷新

        /// <summary>KPI：OEE / A / P / Q / 产量</summary>
        private void UpdateKpi()
        {
            OeeSummary summary = Summarize(_filtered);

            bool hasData = _filtered.Count > 0;

            lblKpiValue1.Text = hasData ? (summary.Oee * 100).ToString("0.0") + "%" : "-";
            lblKpiValue2.Text = hasData ? (summary.A * 100).ToString("0.0") + "%" : "-";
            lblKpiValue3.Text = hasData ? (summary.P * 100).ToString("0.0") + "%" : "-";
            lblKpiValue4.Text = hasData ? (summary.Q * 100).ToString("0.0") + "%" : "-";
            lblKpiValue5.Text = hasData
                ? string.Format("{0:N0} / {1:N0}", summary.Total, summary.Good)
                : "-";

            // OEE 卡片按阈值变色
            if (hasData)
            {
                if (summary.Oee * 100 >= TargetOee) lblKpiValue1.ForeColor = OeeGood;
                else if (summary.Oee * 100 >= 65) lblKpiValue1.ForeColor = OeeWarn;
                else lblKpiValue1.ForeColor = OeeBad;
            }

            lblKpiCaption1.Text = string.Format("综合 OEE（目标 {0:0}%，{1}）",
                TargetOee, Convert.ToString(cboShift.SelectedItem));

            // 副标题补上机台当天的大致水平，切页时不用再点开
            if (hasData)
            {
                lblKpiCaption5.Text = string.Format("产量 / 良品（分钟加权，{0:0} 小时）", _filtered.Count);
            }
            else
            {
                lblKpiCaption5.Text = "产量 / 良品（件）";
            }
        }

        /// <summary>明细网格：逐小时列出原始量 + 三个分项</summary>
        private void BindDetail()
        {
            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            List<OeeHourRecord> rows = new List<OeeHourRecord>(_filtered);

            if (_sortColumn.Length > 0)
            {
                rows.Sort(CompareByColumn);
            }
            else
            {
                rows.Sort(delegate (OeeHourRecord a, OeeHourRecord b)
                {
                    return a.HourIndex.CompareTo(b.HourIndex);
                });
            }

            foreach (OeeHourRecord row in rows)
            {
                OeeMetrics metrics = Compute(row);

                int index = gridDetail.Rows.Add(
                    string.Format("{0:00}:00", row.HourIndex),
                    row.IsDayShift() ? "白班" : "夜班",
                    row.DowntimeMinutes.ToString("0.#"),
                    row.RunMinutes.ToString("0.#"),
                    row.TotalCount.ToString("N0"),
                    row.GoodCount.ToString("N0"),
                    (metrics.Q * 100).ToString("0.0") + "%",
                    (metrics.A * 100).ToString("0.0") + "%",
                    (metrics.P * 100).ToString("0.0") + "%",
                    (metrics.Oee * 100).ToString("0.0") + "%");

                DataGridViewRow gridRow = gridDetail.Rows[index];

                gridRow.Cells["colShift"].Style.ForeColor = row.IsDayShift() ? DayColor : NightColor;
                gridRow.Cells["colA"].Style.ForeColor = DayColor;
                gridRow.Cells["colP"].Style.ForeColor = PerfColor;
                gridRow.Cells["colQ"].Style.ForeColor = QualityColor;

                // OEE 低的小时整行提醒
                double oee = metrics.Oee * 100;
                gridRow.Cells["colOee"].Style.ForeColor = oee >= TargetOee ? OeeGood : (oee >= 65 ? OeeWarn : OeeBad);
                if (oee < 65)
                {
                    gridRow.Cells["colOee"].Style.Font = new Font(gridDetail.Font, FontStyle.Bold);
                }
            }

            OeeSummary summary = Summarize(rows);

            lblDetailTitle.Text = string.Format("OEE 小时明细（{0} 条 · 停机 {1:0} min · OEE {2:0.0}%）",
                rows.Count, summary.DownMinutes, summary.Oee * 100);

            gridDetail.ResumeLayout();
        }

        private int CompareByColumn(OeeHourRecord a, OeeHourRecord b)
        {
            int compare;

            switch (_sortColumn)
            {
                case "colShift":
                    compare = a.Shift.CompareTo(b.Shift);
                    break;
                case "colStop":
                    compare = a.DowntimeMinutes.CompareTo(b.DowntimeMinutes);
                    break;
                case "colRun":
                    compare = a.RunMinutes.CompareTo(b.RunMinutes);
                    break;
                case "colTotal":
                    compare = a.TotalCount.CompareTo(b.TotalCount);
                    break;
                case "colGood":
                    compare = a.GoodCount.CompareTo(b.GoodCount);
                    break;
                case "colQ":
                    compare = Compute(a).Q.CompareTo(Compute(b).Q);
                    break;
                case "colA":
                    compare = Compute(a).A.CompareTo(Compute(b).A);
                    break;
                case "colP":
                    compare = Compute(a).P.CompareTo(Compute(b).P);
                    break;
                case "colOee":
                    compare = Compute(a).Oee.CompareTo(Compute(b).Oee);
                    break;
                default:
                    compare = a.HourIndex.CompareTo(b.HourIndex);
                    break;
            }

            if (compare == 0) compare = a.HourIndex.CompareTo(b.HourIndex);

            return _sortDescending ? -compare : compare;
        }

        private void UpdateSortGlyph()
        {
            foreach (DataGridViewColumn column in gridDetail.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            if (_sortColumn.Length == 0) return;

            if (gridDetail.Columns.Contains(_sortColumn))
            {
                gridDetail.Columns[_sortColumn].HeaderCell.SortGlyphDirection =
                    _sortDescending ? SortOrder.Descending : SortOrder.Ascending;
            }
        }

        /// <summary>状态条：日期、机台、OEE、停机、数据来源</summary>
        private void UpdateStatus(DateTime date)
        {
            OeeSummary summary = Summarize(_filtered);

            string source = _fromDatabase
                ? string.Format("数据来源：{0}（当天 {1} 条）", TableName, _rows.Count)
                : "数据来源：" + (_dataNote.Length > 0 ? _dataNote : "内存预设数据");

            lblStatus.Text = string.Format("{0:yyyy-MM-dd} · {1} · OEE {2:0.0}% ／ A {3:0.0}% · P {4:0.0}% · Q {5:0.0}% · 停机 {6:0} min · {7}",
                date, SelectedDeviceName,
                summary.Oee * 100, summary.A * 100, summary.P * 100, summary.Q * 100,
                summary.DownMinutes, source);

            lblHint.Text = string.Format("{0} · 目标 OEE {1:0}% · 悬停趋势图看小时明细",
                Convert.ToString(cboShift.SelectedItem), TargetOee);
        }

        private void ClearView(string message)
        {
            _rows.Clear();
            _filtered.Clear();

            Array.Clear(_hourA, 0, HoursPerDay);
            Array.Clear(_hourP, 0, HoursPerDay);
            Array.Clear(_hourQ, 0, HoursPerDay);
            Array.Clear(_hourOee, 0, HoursPerDay);
            Array.Clear(_hourHasData, 0, HoursPerDay);

            gridDetail.Rows.Clear();

            lblKpiValue1.Text = "-";
            lblKpiValue2.Text = "-";
            lblKpiValue3.Text = "-";
            lblKpiValue4.Text = "-";
            lblKpiValue5.Text = "-";

            InvalidateCharts();
            lblStatus.Text = message ?? string.Empty;
        }

        private void InvalidateCharts()
        {
            canvasTrend.Invalidate();
            canvasLoss.Invalidate();
            canvasShift.Invalidate();
        }

        private void AppendLog(string message)
        {
            AppendLog(message, LogLevel.Info);
        }

        private void AppendLog(string message, LogLevel level)
        {
            if (rtbLog == null || rtbLog.IsDisposed) return;

            if (rtbLog.Lines.Length > MaxLogLines)
            {
                rtbLog.Clear();
                WriteLogLine("……（更早的日志已截断，只保留最近 " + MaxLogLines + " 行）", TextFaint);
            }

            Color color;
            switch (level)
            {
                case LogLevel.Success: color = Color.FromArgb(22, 128, 61); break;
                case LogLevel.Warn: color = Color.FromArgb(200, 120, 0); break;
                case LogLevel.Error: color = Color.FromArgb(200, 60, 60); break;
                default: color = TextMain; break;
            }

            WriteLogLine(string.Format("{0}  {1}", DateTime.Now.ToString("HH:mm:ss"), message), color);
        }

        private void WriteLogLine(string text, Color color)
        {
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(text + Environment.NewLine);
            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.ScrollToCaret();
        }

        #endregion

        #region 图表一：24 小时 OEE 柱 + A / P / Q 折线

        private Rectangle GetPlot(Rectangle bounds)
        {
            return new Rectangle(ChartLeft, ChartTop,
                bounds.Width - ChartLeft - ChartRight,
                bounds.Height - ChartTop - ChartBottom);
        }

        private void CanvasTrend_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasTrend.ClientRectangle;
            if (bounds.Width < 160 || bounds.Height < 90) return;

            g.Clear(Color.White);

            Rectangle plot = GetPlot(bounds);
            if (plot.Width <= 40 || plot.Height <= 30) return;

            // 0~100% 四等分
            DrawPercentGrid(g, plot, 0, 100, 4);

            float slot = plot.Width / (float)HoursPerDay;
            float barWidth = Math.Max(3f, Math.Min(18f, slot * 0.58f));

            // OEE 柱
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (!_hourHasData[hour]) continue;

                double oee = _hourOee[hour] * 100;
                if (oee <= 0.2) continue;

                Color color;

                if (!InShiftScope(hour))
                {
                    color = DimColor;
                }
                else if (oee >= TargetOee)
                {
                    color = OeeGood;
                }
                else if (oee >= 65)
                {
                    color = OeeWarn;
                }
                else
                {
                    color = OeeBad;
                }

                int height = Math.Max(2, (int)Math.Round(plot.Height * oee / 100.0));
                float x = plot.Left + slot * hour + (slot - barWidth) / 2f;

                using (Brush brush = new SolidBrush(color))
                {
                    FillRoundedBar(g, new RectangleF(x, plot.Bottom - height, barWidth, height), 2.5f, brush);
                }

                if (hour == _hoverHour)
                {
                    using (Pen pen = new Pen(Color.FromArgb(110, 120, 135), 1f))
                    {
                        g.DrawRectangle(pen, x - 1, plot.Bottom - height - 1, barWidth + 2, height + 2);
                    }
                }
            }

            // A / P / Q 折线
            DrawRateLine(g, plot, slot, _hourA, _hourHasData, DayColor);
            DrawRateLine(g, plot, slot, _hourP, _hourHasData, PerfColor);
            DrawRateLine(g, plot, slot, _hourQ, _hourHasData, QualityColor);

            // 目标线
            DrawTargetLine(g, plot, TargetOee);

            // X 轴：每 2 小时
            for (int hour = 0; hour < HoursPerDay; hour += 2)
            {
                TextRenderer.DrawText(g, hour.ToString("00"), _axisFont ?? Font,
                    new Rectangle((int)(plot.Left + slot * hour) - 8, plot.Bottom + 2, 22, 16),
                    TextFaint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(OeeGood, "OEE"),
                new LegendEntry(DayColor, "A"),
                new LegendEntry(PerfColor, "P"),
                new LegendEntry(QualityColor, "Q")
            });

            if (_filtered.Count == 0)
            {
                DrawEmptyText(g, plot, "当日无 OEE 记录，点「生成演示数据」");
            }
        }

        /// <summary>一条 0~100% 的折线（数据缺失的小时跳过，不硬连成假线）</summary>
        private void DrawRateLine(Graphics g, Rectangle plot, float slot, double[] values, bool[] hasData, Color color)
        {
            List<PointF> points = new List<PointF>();

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (!hasData[hour]) continue;

                float x = plot.Left + slot * hour + slot / 2f;
                float y = plot.Bottom - (float)(plot.Height * Clamp01(values[hour]) );

                points.Add(new PointF(x, y));
            }

            if (points.Count == 0) return;

            using (Pen pen = new Pen(color, 1.6f))
            using (Brush brush = new SolidBrush(color))
            using (Brush inner = new SolidBrush(Color.White))
            {
                if (points.Count > 1) g.DrawLines(pen, points.ToArray());

                foreach (PointF point in points)
                {
                    g.FillEllipse(brush, point.X - 2.4f, point.Y - 2.4f, 4.8f, 4.8f);
                    g.FillEllipse(inner, point.X - 0.9f, point.Y - 0.9f, 1.8f, 1.8f);
                }
            }
        }

        private void CanvasTrend_MouseMove(object sender, MouseEventArgs e)
        {
            Rectangle plot = GetPlot(canvasTrend.ClientRectangle);

            int hour = -1;

            if (plot.Width > 0 && e.X >= plot.Left && e.X <= plot.Right && e.Y >= plot.Top && e.Y <= plot.Bottom)
            {
                hour = (int)((e.X - plot.Left) / (plot.Width / (float)HoursPerDay));
                if (hour < 0) hour = 0;
                if (hour >= HoursPerDay) hour = HoursPerDay - 1;
                if (!_hourHasData[hour]) hour = -1;
            }

            if (hour != _hoverHour)
            {
                _hoverHour = hour;
                canvasTrend.Invalidate();
            }

            toolTip1.SetToolTip(canvasTrend, hour < 0 ? string.Empty : BuildHourTooltip(hour));
        }

        private void CanvasTrend_MouseLeave(object sender, EventArgs e)
        {
            _hoverHour = -1;
            canvasTrend.Invalidate();
            toolTip1.SetToolTip(canvasTrend, string.Empty);
        }

        /// <summary>悬停提示：该小时的 A / P / Q / OEE、产量与停机说明</summary>
        private string BuildHourTooltip(int hour)
        {
            OeeHourRecord target = null;

            foreach (OeeHourRecord row in _rows)
            {
                if (row.HourIndex == hour) { target = row; break; }
            }

            if (target == null) return string.Empty;

            OeeMetrics metrics = Compute(target);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine(string.Format("{0:00}:00-{0:00}:59  {1}", hour, target.IsDayShift() ? "白班" : "夜班"));
            builder.AppendLine(string.Format("OEE {0:0.0}%  (A {1:0.0}% · P {2:0.0}% · Q {3:0.0}%)",
                metrics.Oee * 100, metrics.A * 100, metrics.P * 100, metrics.Q * 100));
            builder.AppendLine(string.Format("产量 {0} 件 / 良品 {1} 件 · 停机 {2:0.#} min",
                metrics.Total, metrics.Good, target.DowntimeMinutes));

            if (!string.IsNullOrWhiteSpace(target.Remark))
            {
                builder.AppendLine("说明：" + target.Remark);
            }

            return builder.ToString().TrimEnd();
        }

        #endregion

        #region 图表二：OEE 损失瀑布

        private void CanvasLoss_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasLoss.ClientRectangle;
            if (bounds.Width < 140 || bounds.Height < 100) return;

            g.Clear(Color.White);

            OeeSummary summary = Summarize(_filtered);

            Rectangle plot = new Rectangle(30, 22, bounds.Width - 38, bounds.Height - 44);
            if (plot.Width <= 60 || plot.Height <= 40) return;

            DrawPercentGrid(g, plot, 0, 100, 4);

            // 七个台阶：计划 100 → 停机损失 → 可用 → 速度损失 → 性能 → 质量损失 → OEE
            double planPct = 100;
            double aPct = summary.A * 100;
            double apPct = summary.A * summary.P * 100;
            double oeePct = summary.Oee * 100;

            double[] tops = { planPct, planPct, aPct, aPct, apPct, apPct, oeePct };
            double[] bottoms = { 0, aPct, 0, apPct, 0, oeePct, 0 };
            Color[] colors =
            {
                Color.FromArgb(63, 71, 83),
                LossColor,
                DayColor,
                Color.FromArgb(250, 199, 117),
                PerfColor,
                LossColor,
                OeeColorByValue(oeePct)
            };
            string[] labels = { "计划", "停机", "可用", "速度", "性能", "质量", "OEE" };
            bool[] isLoss = { false, true, false, true, false, true, false };

            float slot = plot.Width / 7f;
            float barWidth = Math.Max(10f, Math.Min(26f, slot * 0.62f));

            for (int i = 0; i < 7; i++)
            {
                double top = tops[i];
                double bottom = bottoms[i];

                if (top < 0) top = 0;
                if (top > 100) top = 100;
                if (bottom < 0) bottom = 0;
                if (bottom > top) bottom = top;

                float yTop = plot.Bottom - (float)(plot.Height * top / 100.0);
                float yBottom = plot.Bottom - (float)(plot.Height * bottom / 100.0);

                float height = yBottom - yTop;
                if (height < 1f) height = 1f;

                float x = plot.Left + slot * i + (slot - barWidth) / 2f;

                using (Brush brush = new SolidBrush(colors[i]))
                {
                    FillRoundedBar(g, new RectangleF(x, yTop, barWidth, height), 3f, brush);
                }

                // 数值：损失段显示“-x.x%”，其它显示实际值
                string valueText;

                if (isLoss[i])
                {
                    valueText = "-" + (top - bottom).ToString("0.0") + "%";
                }
                else
                {
                    valueText = top.ToString("0.0") + "%";
                }

                TextRenderer.DrawText(g, valueText, _valueFont ?? Font,
                    new Rectangle((int)(plot.Left + slot * i) - 4, (int)yTop - 16, (int)slot + 8, 14),
                    isLoss[i] ? LossColor : TextMain,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // X 轴标签
                TextRenderer.DrawText(g, labels[i], _axisFont ?? Font,
                    new Rectangle((int)(plot.Left + slot * i) - 4, plot.Bottom + 2, (int)slot + 8, 16),
                    TextFaint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // 台阶之间的虚线连接，让“减法”关系看得更清楚
            using (Pen dashed = new Pen(Color.FromArgb(196, 202, 210), 1f))
            {
                dashed.DashStyle = DashStyle.Dash;

                for (int i = 0; i < 6; i++)
                {
                    double level = (isLoss[i] ? bottoms[i] : tops[i]);

                    // 损失段从“上一个值”往下走，所以连接线画在上一个台阶的底部
                    if (isLoss[i]) level = tops[i];

                    float y = plot.Bottom - (float)(plot.Height * level / 100.0);
                    float x1 = plot.Left + slot * i + barWidth + (slot - barWidth) / 2f;
                    float x2 = plot.Left + slot * (i + 1) + (slot - barWidth) / 2f;

                    g.DrawLine(dashed, x1, y, x2, y);
                }
            }

            if (_filtered.Count == 0)
            {
                DrawEmptyText(g, plot, "暂无数据");
            }
        }

        #endregion

        #region 图表三：白班 / 夜班对比

        private void CanvasShift_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasShift.ClientRectangle;
            if (bounds.Width < 160 || bounds.Height < 100) return;

            g.Clear(Color.White);

            Rectangle plot = new Rectangle(30, 22, bounds.Width - 38, bounds.Height - 44);
            if (plot.Width <= 60 || plot.Height <= 40) return;

            DrawPercentGrid(g, plot, 0, 100, 4);

            OeeSummary day = SummarizeShift(0);
            OeeSummary night = SummarizeShift(1);

            bool dayHas = HasAnyShiftRow(0);
            bool nightHas = HasAnyShiftRow(1);

            double[] dayValues = { day.A * 100, day.P * 100, day.Q * 100, day.Oee * 100 };
            double[] nightValues = { night.A * 100, night.P * 100, night.Q * 100, night.Oee * 100 };
            string[] labels = { "A", "P", "Q", "OEE" };

            float group = plot.Width / 4f;
            float barWidth = Math.Max(5f, Math.Min(15f, group * 0.30f));

            for (int i = 0; i < 4; i++)
            {
                float center = plot.Left + group * i + group / 2f;

                DrawBarWithValue(g, plot, center - barWidth - 1, barWidth, dayValues[i], DayColor, dayHas);
                DrawBarWithValue(g, plot, center + 1, barWidth, nightValues[i], NightColor, nightHas);

                TextRenderer.DrawText(g, labels[i], _axisFont ?? Font,
                    new Rectangle((int)(plot.Left + group * i) - 6, plot.Bottom + 2, (int)group + 12, 16),
                    TextMain, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // 目标线
            DrawTargetLine(g, plot, TargetOee);

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(DayColor, "白班"),
                new LegendEntry(NightColor, "夜班")
            });

            if (!dayHas && !nightHas)
            {
                DrawEmptyText(g, plot, "暂无班次数据");
            }
        }

        private bool HasAnyShiftRow(int shift)
        {
            foreach (OeeHourRecord row in _rows)
            {
                if (row.Shift == shift) return true;
            }
            return false;
        }

        /// <summary>对比图里的一根柱 + 顶部数值（没数据的班次不画）</summary>
        private void DrawBarWithValue(Graphics g, Rectangle plot, float x, float width, double value,
            Color color, bool visible)
        {
            if (!visible) return;
            if (value < 0) value = 0;
            if (value > 100) value = 100;

            int height = Math.Max(2, (int)Math.Round(plot.Height * value / 100.0));

            using (Brush brush = new SolidBrush(color))
            {
                FillRoundedBar(g, new RectangleF(x, plot.Bottom - height, width, height), 2.5f, brush);
            }

            TextRenderer.DrawText(g, value.ToString("0"), _axisFont ?? Font,
                new Rectangle((int)x - 6, plot.Bottom - height - 15, (int)width + 12, 14),
                color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：删掉当天记录后重建并写库（库不可用时只重建内存）</summary>
        private void OnDemoClick(object sender, EventArgs e)
        {
            if (cboDevice.SelectedItem == null)
            {
                MessageBox.Show(this, "请先选择机台。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string deviceCode = SelectedDeviceCode;

            DialogResult confirm = MessageBox.Show(this,
                string.Format("将为「{0}」重新生成 {1} 的 OEE 预设数据，\r\n该机台当天的原有 OEE 记录会被删除。继续吗？",
                    SelectedDeviceName, dateText),
                "生成演示数据", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirm != DialogResult.OK) return;

            bool written = false;
            int count = 0;

            if (EnsureTable())
            {
                try
                {
                    FreeSQLHelper.Delete<OeeHourRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText);

                    List<OeeHourRecord> preset = BuildPresetRows(date, deviceCode);
                    count = preset.Count;

                    written = FreeSQLHelper.InsertBatch(preset) > 0;

                    AppendLog(string.Format("生成演示数据：{0} {1} · {2} 条 · {3}",
                        SelectedDeviceName, dateText, count, written ? "已写库" : "写库失败"),
                        written ? LogLevel.Success : LogLevel.Warn);

                    LogHelper.Info(string.Format("OEE 图表生成演示数据：{0} {1}，{2} 条，{3}",
                        deviceCode, dateText, count, written ? "已写库" : "写库失败"), LogCategory);
                }
                catch (Exception ex)
                {
                    AppendLog("生成演示数据失败：" + ex.Message, LogLevel.Error);
                    LogHelper.Warn("生成 OEE 演示数据失败：" + ex.Message, LogCategory);
                }
            }

            QueryData();

            MessageBox.Show(this,
                string.Format("已生成 {0} 的 OEE 预设数据（{1} 条）。{2}", dateText, count,
                    written ? "已写入数据库。" : "数据库不可用，当前仅内存显示。"),
                "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>导出 CSV：小时明细 + 分项汇总 + 损失分解 + 班次对比</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_filtered.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的 OEE 记录，请先查询或生成演示数据。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = string.Format("OEE图表_{0}_{1:yyyyMMdd}.csv", SelectedDeviceCode, date);
                dialog.Title = "导出 OEE 图表数据";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();

                    OeeSummary summary = Summarize(_filtered);

                    builder.AppendLine("OEE 图表");
                    builder.AppendLine("日期," + date.ToString("yyyy-MM-dd"));
                    builder.AppendLine("机台," + Csv(SelectedDeviceName) + "（" + Csv(SelectedDeviceCode) + "）");
                    builder.AppendLine("班次口径," + Csv(Convert.ToString(cboShift.SelectedItem)));
                    builder.AppendLine("目标OEE(%)," + TargetOee.ToString("0"));
                    builder.AppendLine("数据来源," + Csv(_fromDatabase ? TableName : "内存预设数据"));
                    builder.AppendLine();

                    builder.AppendLine("小时明细");
                    builder.AppendLine("时间,班次,计划(min),运行(min),停机(min),节拍(s),产量,良品,良品率(%),时间开动率(%),性能开动率(%),OEE(%),说明");

                    List<OeeHourRecord> rows = new List<OeeHourRecord>(_filtered);
                    rows.Sort(CompareByColumn);

                    foreach (OeeHourRecord row in rows)
                    {
                        OeeMetrics metrics = Compute(row);

                        builder.AppendLine(string.Join(",", new[]
                        {
                            string.Format("{0:00}:00", row.HourIndex),
                            row.IsDayShift() ? "白班" : "夜班",
                            row.PlanMinutes.ToString("0.#"),
                            row.RunMinutes.ToString("0.#"),
                            row.DowntimeMinutes.ToString("0.#"),
                            row.IdealCycleSeconds.ToString("0.#"),
                            row.TotalCount.ToString(),
                            row.GoodCount.ToString(),
                            (metrics.Q * 100).ToString("0.0"),
                            (metrics.A * 100).ToString("0.0"),
                            (metrics.P * 100).ToString("0.0"),
                            (metrics.Oee * 100).ToString("0.0"),
                            Csv(row.Remark)
                        }));
                    }

                    builder.AppendLine();
                    builder.AppendLine("分项汇总（分钟加权）");
                    builder.AppendLine("项目,数值");
                    builder.AppendLine("计划时间(min)," + summary.PlanMinutes.ToString("0.#"));
                    builder.AppendLine("运行时间(min)," + summary.RunMinutes.ToString("0.#"));
                    builder.AppendLine("停机时间(min)," + summary.DownMinutes.ToString("0.#"));
                    builder.AppendLine("产量(件)," + summary.Total);
                    builder.AppendLine("良品(件)," + summary.Good);
                    builder.AppendLine("时间开动率A(%)," + (summary.A * 100).ToString("0.0"));
                    builder.AppendLine("性能开动率P(%)," + (summary.P * 100).ToString("0.0"));
                    builder.AppendLine("良品率Q(%)," + (summary.Q * 100).ToString("0.0"));
                    builder.AppendLine("综合OEE(%)," + (summary.Oee * 100).ToString("0.0"));

                    builder.AppendLine();
                    builder.AppendLine("损失分解(%)");
                    builder.AppendLine("项目,占比");
                    builder.AppendLine("停机损失," + ((1 - summary.A) * 100).ToString("0.0"));
                    builder.AppendLine("速度损失," + (summary.A * (1 - summary.P) * 100).ToString("0.0"));
                    builder.AppendLine("质量损失," + (summary.A * summary.P * (1 - summary.Q) * 100).ToString("0.0"));
                    builder.AppendLine("有效OEE," + (summary.Oee * 100).ToString("0.0"));

                    builder.AppendLine();
                    builder.AppendLine("班次对比(%)");
                    builder.AppendLine("班次,时间开动率A,性能开动率P,良品率Q,综合OEE");

                    foreach (int shift in new[] { 0, 1 })
                    {
                        if (!HasAnyShiftRow(shift)) continue;

                        OeeSummary s = SummarizeShift(shift);

                        builder.AppendLine(string.Join(",", new[]
                        {
                            shift == 0 ? "白班" : "夜班",
                            (s.A * 100).ToString("0.0"),
                            (s.P * 100).ToString("0.0"),
                            (s.Q * 100).ToString("0.0"),
                            (s.Oee * 100).ToString("0.0")
                        }));
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    AppendLog("已导出 CSV：" + Path.GetFileName(dialog.FileName), LogLevel.Success);
                    LogHelper.Info("OEE 图表导出：" + dialog.FileName, LogCategory);

                    MessageBox.Show(this, "已导出到：\r\n" + dialog.FileName, "导出完成",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    AppendLog("导出失败：" + ex.Message, LogLevel.Error);
                    LogHelper.Error(ex, "OEE 图表导出失败", LogCategory);
                    MessageBox.Show(this, "导出失败：" + ex.Message, "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region 绘制工具

        /// <summary>百分比网格 + 左侧 Y 轴刻度</summary>
        private void DrawPercentGrid(Graphics g, Rectangle plot, double min, double max, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (max <= min) max = min + divisions;

            using (Pen border = new Pen(AxisColor))
            using (Pen grid = new Pen(GridColor))
            {
                g.DrawRectangle(border, plot);

                for (int i = 1; i < divisions; i++)
                {
                    int y = plot.Top + plot.Height * i / divisions;
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                }
            }

            double span = max - min;

            for (int i = 0; i <= divisions; i++)
            {
                double value = max - span * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString("0") + "%", _axisFont ?? Font,
                    new Rectangle(0, y - 9, plot.Left - 4, 18), TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>85% 目标虚线 + 右侧小标签（标签垫白底，压到柱子上也能看清）</summary>
        private void DrawTargetLine(Graphics g, Rectangle plot, double percent)
        {
            if (percent <= 0 || percent >= 100) return;

            int y = plot.Bottom - (int)Math.Round(plot.Height * percent / 100.0);

            using (Pen pen = new Pen(Color.FromArgb(160, 170, 182), 1f))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawLine(pen, plot.Left, y, plot.Right, y);
            }

            string text = "目标" + percent.ToString("0") + "%";
            Font font = _axisFont ?? Font;
            Size size = TextRenderer.MeasureText(text, font);

            Rectangle label = new Rectangle(plot.Right - size.Width - 4, y - size.Height, size.Width + 2, size.Height);

            using (Brush back = new SolidBrush(Color.White))
            {
                g.FillRectangle(back, label);
            }

            TextRenderer.DrawText(g, text, font, label, TextFaint,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private void DrawLegend(Graphics g, Rectangle bounds, LegendEntry[] entries)
        {
            if (entries == null || entries.Length == 0) return;

            Font font = _legendFont ?? Font;
            int gap = 12;
            int swatch = 9;

            int totalWidth = 0;
            foreach (LegendEntry entry in entries)
            {
                totalWidth += TextRenderer.MeasureText(entry.Text, font).Width + swatch + 4 + gap;
            }
            totalWidth -= gap;

            int x = bounds.Right - 8 - totalWidth;
            int y = 3;

            foreach (LegendEntry entry in entries)
            {
                using (Brush brush = new SolidBrush(entry.Color))
                {
                    g.FillRectangle(brush, x, y + 4, swatch, swatch);
                }

                int width = TextRenderer.MeasureText(entry.Text, font).Width;
                TextRenderer.DrawText(g, entry.Text, font, new Rectangle(x + swatch + 4, y, width + 2, 18),
                    TextMain, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                x += swatch + 4 + width + gap;
            }
        }

        /// <summary>柱体小圆角</summary>
        private static void FillRoundedBar(Graphics g, RectangleF rect, float radius, Brush brush)
        {
            if (rect.Height <= 0.5f || rect.Width <= 0.5f || brush == null) return;

            float r = Math.Min(radius, Math.Min(rect.Width / 2f, rect.Height / 2f));
            if (r <= 0.5f)
            {
                g.FillRectangle(brush, rect);
                return;
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.Left, rect.Top, r * 2, r * 2, 180, 90);
                path.AddArc(rect.Right - r * 2, rect.Top, r * 2, r * 2, 270, 90);
                path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(rect.Left, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();

                g.FillPath(brush, path);
            }
        }

        private static Color OeeColorByValue(double percent)
        {
            if (percent >= TargetOee) return OeeGood;
            if (percent >= 65) return OeeWarn;
            return OeeBad;
        }

        private void DrawEmptyText(Graphics g, Rectangle area, string text)
        {
            TextRenderer.DrawText(g, text, _emptyFont ?? Font, area, TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        #endregion

        #region 工具方法

        private string SelectedDeviceCode
        {
            get
            {
                DeviceItem item = cboDevice.SelectedItem as DeviceItem;
                return item == null ? string.Empty : item.Code;
            }
        }

        private string SelectedDeviceName
        {
            get
            {
                DeviceItem item = cboDevice.SelectedItem as DeviceItem;
                return item == null ? string.Empty : item.Name;
            }
        }

        /// <summary>小时是否属于白班（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= DayShiftStartHour && hour <= DayShiftEndHour;
        }

        /// <summary>
        /// 稳定哈希（FNV-1a）。不要用 string.GetHashCode：
        /// 它每个进程的随机种子不同，会导致同一天两次启动生成的预设数据不一样。
        /// </summary>
        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = (int)2166136261;
                if (text != null)
                {
                    foreach (char c in text)
                    {
                        hash ^= c;
                        hash *= 16777619;
                    }
                }
                return hash & 0x7FFFFFFF;
            }
        }

        /// <summary>Panel 的 DoubleBuffered 是 protected，用反射打开（否则自绘会闪）</summary>
        private static void EnableDoubleBuffer(Control control)
        {
            if (control == null) return;

            try
            {
                PropertyInfo property = typeof(Control).GetProperty(
                    "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

                if (property != null) property.SetValue(control, true, null);
            }
            catch
            {
                // 反射失败只影响流畅度，不影响功能
            }
        }

        #endregion
    }
}
