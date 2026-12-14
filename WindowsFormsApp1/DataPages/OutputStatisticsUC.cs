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
    /// 产能统计（数据统计页的“产能统计”按钮）：
    /// 按日期区间统计每天焊接总数 / 良品 / 不良 / 良率，数据直接来自真实业务表 tb_weld_record。
    ///
    /// 数据口径：
    ///   - 一条 tb_weld_record 记录 = 一次起弧-收弧（一个焊点/一条焊缝）；
    ///   - 良品判定用 result 列，Entity.WeldResult.Ok = 1，Ng = 0；
    ///   - 时间用 start_time（字符串 yyyy-MM-dd HH:mm:ss），日期区间用前 10 位字符串比较，
    ///     小时与班次用第 11~13 位的 HH 解析，避免把字符串丢给 ORM 做日期函数翻译；
    ///   - 白班 08:00-19:59，夜班 20:00-07:59（按自然日切分，与全项目一致）。
    ///
    /// 三张自绘图表各管一件事：
    ///   1）每日产量：良品（蓝）+ 不良（红）堆叠柱，良率折线走右轴（自动缩放，避免 96~99% 被压平）；
    ///   2）24 小时产能分布：白班蓝 / 夜班紫分色柱 + 每小时良率点，非当前班次口径内的小时画灰；
    ///   3）白班 / 夜班对比：两组堆叠柱，柱顶标“总数 件 · 良率%”。
    ///
    /// 数据库：
    ///   - 表就是 tb_weld_record，正常生产时由采集端写入，本页只读；
    ///   - 表不存在时用 FreeSQLHelper.EnsureTable&lt;WeldRecord&gt;() 自动建（只建缺失的表，不补列）；
    ///   - “生成演示数据”写入的记录带 remark = "演示数据"、record_no 前缀 "DEMO"，
    ///     重生成前只删该机台这些演示行，绝不碰真实生产记录；
    ///   - 数据库未就绪时整页降级为内存预设数据（状态条与日志都会注明），页面不会一片空白。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()；
    /// 首次进入页面即自动查询。
    /// </summary>
    public partial class OutputStatisticsUC : SubPageBase
    {
        #region 常量与配色

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\Output）</summary>
        private const string LogCategory = "Output";

        private const int HoursPerDay = 24;
        private const int DayShiftStartHour = 8;
        private const int DayShiftEndHour = 19;

        /// <summary>良率目标（KPI 卡与图上基准都用它）</summary>
        private const double TargetRate = 98.0;

        /// <summary>一次最多统计多少天（再长图表与明细都没法看，自动收窄）</summary>
        private const int MaxRangeDays = 92;

        /// <summary>演示数据最多生成多少天</summary>
        private const int DemoMaxDays = 7;

        /// <summary>演示数据的标记：remark 字段</summary>
        private const string DemoRemark = "演示数据";

        /// <summary>演示数据的标记：record_no 前缀</summary>
        private const string DemoPrefix = "DEMO";

        /// <summary>日志最多保留多少行</summary>
        private const int MaxLogLines = 400;

        // 图表边距（左边距会按刻度文字宽度动态放大）
        private const int ChartTop = 26;
        private const int ChartRight = 46;
        private const int ChartBottom = 22;

        private static readonly Color GoodColor = Color.FromArgb(51, 112, 255);    // 良品 / 白班
        private static readonly Color BadColor = Color.FromArgb(225, 77, 67);      // 不良
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);   // 夜班
        private static readonly Color RateColor = Color.FromArgb(245, 158, 11);    // 良率折线 / 右轴
        private static readonly Color DimColor = Color.FromArgb(226, 229, 235);    // 口径外灰柱
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);
        private static readonly Color TextMain = Color.FromArgb(78, 82, 90);
        private static readonly Color RowAlternate = Color.FromArgb(250, 251, 252);

        /// <summary>小时级产量基准（白班饱满、午休与交接偏低、夜班后半段减产）</summary>
        private static readonly int[] HourBase =
        {
            18, 17, 16, 15, 15, 17, 20, 24,
            26, 26, 25, 20, 14, 22, 26, 26,
            25, 24, 25, 22, 24, 23, 20, 19
        };

        /// <summary>小时级不良率基准（%）：换型、午休、深夜、交接偏高</summary>
        private static readonly double[] HourBadRate =
        {
            4.2, 3.8, 3.5, 3.2, 3.4, 4.0, 4.6, 3.4,
            2.6, 2.4, 2.6, 4.2, 5.4, 3.0, 2.6, 2.8,
            3.0, 3.2, 3.6, 4.4, 2.8, 3.2, 3.8, 4.6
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

        /// <summary>机台下拉项：Id 用于写库（tb_weld_record.device_id），Code/Name 用于展示与演示种子</summary>
        private sealed class DeviceItem
        {
            public DeviceItem(int id, string code, string name)
            {
                Id = id;
                Code = code;
                Name = name;
            }

            public int Id { get; private set; }
            public string Code { get; private set; }
            public string Name { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>一天的产能汇总（白班 / 夜班分开存，方便按班次筛选时重算）</summary>
        private sealed class DayStat
        {
            public DateTime Date;

            public int DayGood;
            public int DayBad;
            public int NightGood;
            public int NightBad;

            public int DayTotal { get { return DayGood + DayBad; } }
            public int NightTotal { get { return NightGood + NightBad; } }

            /// <summary>按当前班次筛选取总数（shiftFilter：0 全部 / 1 白班 / 2 夜班）</summary>
            public int Total(int shiftFilter)
            {
                if (shiftFilter == 1) return DayTotal;
                if (shiftFilter == 2) return NightTotal;
                return DayTotal + NightTotal;
            }

            public int Good(int shiftFilter)
            {
                if (shiftFilter == 1) return DayGood;
                if (shiftFilter == 2) return NightGood;
                return DayGood + NightGood;
            }

            public int Bad(int shiftFilter)
            {
                if (shiftFilter == 1) return DayBad;
                if (shiftFilter == 2) return NightBad;
                return DayBad + NightBad;
            }

            public double Rate(int shiftFilter)
            {
                int total = Total(shiftFilter);
                return total <= 0 ? 0 : Good(shiftFilter) * 100.0 / total;
            }
        }

        /// <summary>图例条目</summary>
        private sealed class LegendEntry
        {
            public LegendEntry(string text, Color color)
            {
                Text = text;
                Color = color;
            }

            public string Text { get; private set; }
            public Color Color { get; private set; }
        }

        #endregion

        #region 字段

        /// <summary>机台下拉数据源</summary>
        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>本次区间的原始记录（数据库读出或内存预生成）</summary>
        private readonly List<WeldRecord> _records = new List<WeldRecord>();

        /// <summary>按日期聚合后的结果（升序，图表横轴就是它）</summary>
        private readonly List<DayStat> _days = new List<DayStat>();

        /// <summary>明细网格的排序视图（不破坏 _days 的顺序）</summary>
        private readonly List<DayStat> _dayView = new List<DayStat>();

        /// <summary>24 小时聚合：良品 / 不良</summary>
        private readonly int[] _hourGood = new int[HoursPerDay];
        private readonly int[] _hourBad = new int[HoursPerDay];

        /// <summary>白班 / 夜班聚合：[0] 白班，[1] 夜班</summary>
        private readonly int[] _shiftGood = new int[2];
        private readonly int[] _shiftBad = new int[2];

        // 字体（页面只建一次，Dispose 时释放）
        private Font _axisFont;
        private Font _legendFont;
        private Font _valueFont;
        private Font _emptyFont;

        // 图表几何缓存（供鼠标悬停命中测试）
        private Rectangle _plotDaily;
        private Rectangle _plotHour;
        private Rectangle _plotShift;
        private float _slotDaily;
        private float _slotHour;
        private int _hoverDay = -1;
        private int _hoverHour = -1;
        private int _hoverShift = -1;

        // 状态
        private DateTime _rangeStart = DateTime.Today.AddDays(-6);
        private DateTime _rangeEnd = DateTime.Today;
        private int _shiftFilter;                 // 0 全部 / 1 白班 / 2 夜班
        private bool _fromDatabase;               // 本次数据是否真的来自数据库
        private string _dataNote = string.Empty;  // 数据来源说明（状态条用）
        private bool _tableReady;                 // tb_weld_record 是否确认可用
        private bool _suppressEvents;             // 程序化改下拉/日期时屏蔽联动查询

        // 明细排序：默认按日期从早到晚（“较前日”读起来才顺），点表头可换成别的列
        private string _sortColumn = "colDate";
        private bool _sortDescending;

        #endregion

        #region 构造与生命周期

        public OutputStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 8.5f);
            _legendFont = new Font("微软雅黑", 8.5f);
            _valueFont = new Font("微软雅黑", 8f);
            _emptyFont = new Font("微软雅黑", 9.5f);

            // 默认统计最近 7 天（先赋值再挂事件，避免构造期触发查询）
            dtpStart.Value = _rangeStart;
            dtpEnd.Value = _rangeEnd;

            _suppressEvents = true;
            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = 0;
            _suppressEvents = false;

            // 事件统一在这里绑定（设计器里不双击生成同名事件，避免挂两次）
            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            btnClearLog.Click += OnClearLogClick;

            dtpStart.ValueChanged += OnFilterChanged;
            dtpEnd.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnFilterChanged;
            cboShift.SelectedIndexChanged += OnShiftFilterChanged;

            // 自绘面板：开双缓冲（Panel 的 DoubleBuffered 是 protected，只能反射）并挂绘制/悬停事件
            EnableDoubleBuffer(canvasDaily);
            EnableDoubleBuffer(canvasHour);
            EnableDoubleBuffer(canvasShift);

            canvasDaily.Paint += CanvasDaily_Paint;
            canvasHour.Paint += CanvasHour_Paint;
            canvasShift.Paint += CanvasShift_Paint;

            canvasDaily.MouseMove += CanvasDaily_MouseMove;
            canvasHour.MouseMove += CanvasHour_MouseMove;
            canvasShift.MouseMove += CanvasShift_MouseMove;

            canvasDaily.MouseLeave += Canvas_MouseLeave;
            canvasHour.MouseLeave += Canvas_MouseLeave;
            canvasShift.MouseLeave += Canvas_MouseLeave;

            toolTip1.SetToolTip(dtpStart, "统计开始日期（白班 08:00-19:59，夜班 20:00-07:59）");
            toolTip1.SetToolTip(dtpEnd, "统计结束日期，含当天；区间最长 " + MaxRangeDays + " 天");
            toolTip1.SetToolTip(cboShift, "班次筛选：只影响 KPI、图表上色与明细汇总，24 小时图保留全部小时");
            toolTip1.SetToolTip(btnDemo, "为所选机台生成演示记录（remark = 演示数据），不会动真实生产记录");
            toolTip1.SetToolTip(btnExport, "把每日明细导出为 CSV（Excel 可直接打开）");
            toolTip1.SetToolTip(btnClearLog, "清空右侧运行日志（不影响文件日志）");
            toolTip1.SetToolTip(canvasDaily, "悬停某天可看当天的总数 / 良品 / 不良 / 良率");
            toolTip1.SetToolTip(canvasHour, "悬停某小时可看该小时的产量与良率");
            toolTip1.SetToolTip(gridDetail, "点表头排序：日期 / 白班 / 夜班 / 总数 / 良品 / 不良 / 良率 / 较前日");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装筛选下拉（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildGridColumns();
            LoadDevices();
            EnsureTable();

            AppendLog(string.Format("页面初始化完成：{0} 台机台筛选，默认区间最近 7 天（{1:MM-dd} ~ {2:MM-dd}）",
                _devices.Count, _rangeStart, _rangeEnd));

            LogHelper.Info("产能统计页初始化完成", PageLogCategory);
        }

        /// <summary>每次进入本页：按当前筛选自动查询一次</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();
            QueryData();
        }

        private void OnPageDisposed(object sender, EventArgs e)
        {
            if (_axisFont != null) { _axisFont.Dispose(); _axisFont = null; }
            if (_legendFont != null) { _legendFont.Dispose(); _legendFont = null; }
            if (_valueFont != null) { _valueFont.Dispose(); _valueFont = null; }
            if (_emptyFont != null) { _emptyFont.Dispose(); _emptyFont = null; }
        }

        #endregion

        #region 初始化

        /// <summary>明细列：日期 / 白班 / 夜班 / 总数 / 良品 / 不良 / 良率 / 较前日</summary>
        private void BuildGridColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddColumn("colDate", "日期", 92, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colDay", "白班(件)", 78, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colNight", "夜班(件)", 78, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colTotal", "总数", 72, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colGood", "良品", 72, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colBad", "不良", 64, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colRate", "良率", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colDelta", "较前日", 72, DataGridViewContentAlignment.MiddleRight);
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

                            _devices.Add(new DeviceItem(device.Id, code, name));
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
                _devices.Add(new DeviceItem(1, "WELD-01", "焊接机-01"));
                _devices.Add(new DeviceItem(2, "WELD-02", "焊接机-02"));
                _devices.Add(new DeviceItem(3, "WELD-03", "焊接机-03"));
            }

            _suppressEvents = true;

            cboDevice.Items.Clear();
            cboDevice.Items.Add(new DeviceItem(0, string.Empty, "全部机台"));
            foreach (DeviceItem item in _devices)
            {
                cboDevice.Items.Add(item);
            }
            cboDevice.SelectedIndex = 0;

            _suppressEvents = false;
        }

        /// <summary>确认 tb_weld_record 可用；缺表时按实体建表（只建缺失的表，不改已有列）</summary>
        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<WeldRecord>();
                _tableReady = true;

                if (created)
                {
                    string table = FreeSQLHelper.GetTableName(typeof(WeldRecord));
                    AppendLog("数据库中缺少表 " + table + "，已按实体自动创建", LogLevel.Warn);
                    LogHelper.Warn("产能统计：自动创建表 " + table, LogCategory);
                }

                return true;
            }
            catch (Exception ex)
            {
                AppendLog("检查数据表失败，本次使用内存数据：" + ex.Message, LogLevel.Warn);
                LogHelper.Error(ex, "产能统计：检查 tb_weld_record 失败", LogCategory);
                return false;
            }
        }

        #endregion

        #region 筛选事件

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryData();
        }

        /// <summary>刷新：区间恢复成最近 7 天再查一次</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            _suppressEvents = true;
            dtpStart.Value = DateTime.Today.AddDays(-6);
            dtpEnd.Value = DateTime.Today;
            cboShift.SelectedIndex = 0;
            _suppressEvents = false;

            _shiftFilter = 0;
            AppendLog("已重置筛选：最近 7 天、全部班次");
            QueryData();
        }

        private void OnClearLogClick(object sender, EventArgs e)
        {
            rtbLog.Clear();
        }

        /// <summary>日期 / 机台变了就自动重查（页面已经显示过才响应，避免构造期空跑）</summary>
        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            if (!IsHandleCreated) return;
            if (cboDevice.SelectedItem == null) return;

            QueryData();
        }

        /// <summary>班次切换：只重算汇总与上色，不用重新读库</summary>
        private void OnShiftFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;

            _shiftFilter = cboShift.SelectedIndex < 0 ? 0 : cboShift.SelectedIndex;

            ApplyAggregation();
            UpdateKpi();
            BindDetail();
            InvalidateCharts();
            UpdateStatus();

            AppendLog("班次口径切换为：" + Convert.ToString(cboShift.SelectedItem));
        }

        #endregion

        #region 查询

        /// <summary>读取数据 → 聚合 → 刷新所有区域</summary>
        private void QueryData()
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show(this, "开始日期不能晚于结束日期。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 区间过长自动收窄（图表横轴放不下，明细也没意义）
            if ((end - start).Days + 1 > MaxRangeDays)
            {
                end = start.AddDays(MaxRangeDays - 1);

                _suppressEvents = true;
                dtpEnd.Value = end;
                _suppressEvents = false;

                AppendLog(string.Format("区间超过 {0} 天，已自动收窄到 {1:yyyy-MM-dd}",
                    MaxRangeDays, end), LogLevel.Warn);
            }

            _rangeStart = start;
            _rangeEnd = end;

            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;

            try
            {
                _records.Clear();
                _fromDatabase = false;
                _dataNote = string.Empty;

                DeviceItem device = cboDevice.SelectedItem as DeviceItem;

                if (EnsureTable())
                {
                    LoadFromDatabase(device);
                }

                // 数据库没给出数据（未初始化 / 表空）→ 走内存预设，保证页面有内容可看
                if (_records.Count == 0)
                {
                    BuildMemoryPreset(device);
                }

                ApplyAggregation();
                UpdateKpi();
                BindDetail();
                InvalidateCharts();
                UpdateStatus();

                long total = 0;
                long good = 0;
                long bad = 0;

                foreach (DayStat day in _days)
                {
                    total += day.Total(_shiftFilter);
                    good += day.Good(_shiftFilter);
                    bad += day.Bad(_shiftFilter);
                }

                double rate = total == 0 ? 0 : good * 100.0 / total;

                AppendLog(string.Format("查询完成：{0:yyyy-MM-dd} ~ {1:yyyy-MM-dd}，{2}，{3} 天有产量 · {4:N0} 件记录 · 良品 {5:N0} · 不良 {6:N0} · 良率 {7:0.00}%",
                    start, end,
                    device == null ? "全部机台" : device.Name,
                    CountDaysWithData(), _records.Count, good, bad, rate), LogLevel.Success);

                LogHelper.Info(string.Format("产能统计查询：{0:yyyy-MM-dd}~{1:yyyy-MM-dd} {2} 共 {3} 条，良率 {4:0.00}%",
                    start, end, device == null ? "全部机台" : device.Code, _records.Count, rate), LogCategory);
            }
            catch (Exception ex)
            {
                ClearView("查询失败：" + ex.Message);
                AppendLog("查询失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "产能统计查询失败", LogCategory);
            }
            finally
            {
                Cursor = previous;
            }
        }

        /// <summary>从 tb_weld_record 读记录：只按机台过滤，日期区间在内存里做字符串前缀比较</summary>
        private void LoadFromDatabase(DeviceItem device)
        {
            try
            {
                List<WeldRecord> list = device == null || device.Id <= 0
                    ? FreeSQLHelper.GetList<WeldRecord>()
                    : FreeSQLHelper.GetList<WeldRecord>(w => w.DeviceId == device.Id);

                if (list == null) return;

                string from = _rangeStart.ToString("yyyy-MM-dd");
                string to = _rangeEnd.AddDays(1).ToString("yyyy-MM-dd");

                foreach (WeldRecord record in list)
                {
                    string day = DayKey(record.StartTime);
                    if (day.Length == 0) day = DayKey(record.CreateTime);
                    if (day.Length == 0) continue;

                    // 定长字符串比较：day >= from && day < to
                    if (string.CompareOrdinal(day, from) < 0) continue;
                    if (string.CompareOrdinal(day, to) >= 0) continue;

                    _records.Add(record);
                }

                if (_records.Count > 0)
                {
                    _fromDatabase = true;
                    _dataNote = string.Format("数据库 tb_weld_record（{0} 条）", _records.Count);
                }
                else
                {
                    _dataNote = "数据库区间内没有记录，当前显示内存演示数据";
                }
            }
            catch (Exception ex)
            {
                _dataNote = "数据库读取失败，当前显示内存演示数据";
                AppendLog("读取 tb_weld_record 失败：" + ex.Message, LogLevel.Warn);
                LogHelper.Error(ex, "产能统计：读取 tb_weld_record 失败", LogCategory);
            }
        }

        /// <summary>内存预设：按小时生成整段区间的模拟记录（不写库）</summary>
        private void BuildMemoryPreset(DeviceItem device)
        {
            _fromDatabase = false;

            List<DeviceItem> targets = new List<DeviceItem>();

            if (device == null || device.Id <= 0)
            {
                targets.AddRange(_devices);
            }
            else
            {
                targets.Add(device);
            }

            DateTime day = _rangeStart;
            while (day <= _rangeEnd)
            {
                foreach (DeviceItem target in targets)
                {
                    _records.AddRange(GenerateDay(target, day));
                }

                day = day.AddDays(1);
            }

            if (_dataNote.Length == 0)
            {
                _dataNote = FreeSQLHelper.IsInitialized
                    ? "数据库无记录，当前显示内存演示数据"
                    : "数据库未就绪，当前仅内存显示";
            }
        }

        /// <summary>生成某机台某一天的模拟记录（固定种子：同一天每次打开数据一致）</summary>
        private static List<WeldRecord> GenerateDay(DeviceItem device, DateTime day)
        {
            List<WeldRecord> list = new List<WeldRecord>();

            int seed = StableHash(device.Code + "|OUTPUT|" + day.ToString("yyyy-MM-dd"));

            // 每天整体波动：周末略低、偶尔来一次大单
            double dayFactor = 0.90 + (seed % 23) / 100.0;
            if (day.DayOfWeek == DayOfWeek.Sunday) dayFactor *= 0.82;
            if (day.DayOfWeek == DayOfWeek.Saturday) dayFactor *= 0.93;

            int sequence = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int hseed = StableHash(device.Code + "|H|" + day.ToString("yyyyMMdd") + "|" + hour);

                double hourFactor = 0.88 + (hseed % 25) / 100.0;
                int count = (int)Math.Round(HourBase[hour] * dayFactor * hourFactor);

                if (count < 0) count = 0;

                double badRate = HourBadRate[hour] * (0.75 + (hseed % 60) / 100.0);

                for (int i = 0; i < count; i++)
                {
                    sequence++;

                    int iseed = StableHash(device.Code + "|R|" + day.ToString("yyyyMMdd") + "|" + hour + "|" + i);
                    bool good = (iseed % 10000) >= badRate * 100;

                    int minute = iseed % 60;
                    int second = (iseed / 60) % 60;
                    DateTime time = day.AddHours(hour).AddMinutes(minute).AddSeconds(second);

                    WeldRecord record = new WeldRecord();
                    record.RecordNo = string.Format("{0}{1}{2:D4}", DemoPrefix, day.ToString("yyyyMMdd"), sequence);
                    record.DeviceId = device.Id;
                    record.StartTime = time.ToString("yyyy-MM-dd HH:mm:ss");
                    record.EndTime = time.AddMilliseconds(1200 + iseed % 2600).ToString("yyyy-MM-dd HH:mm:ss");
                    record.DurationMs = 1200 + iseed % 2600;
                    record.CurvePoints = 60 + iseed % 60;
                    record.Result = good ? WeldResult.Ok : WeldResult.Ng;
                    record.NgCode = good ? null : (iseed % 3 == 0 ? "NG-GAS" : (iseed % 3 == 1 ? "NG-CUR" : "NG-POS"));
                    record.NgDesc = good ? null : (iseed % 3 == 0 ? "保护气流量不足" : (iseed % 3 == 1 ? "焊接电流超差" : "焊缝位置偏移"));
                    record.Remark = DemoRemark;
                    record.CreateTime = time.ToString("yyyy-MM-dd HH:mm:ss");

                    list.Add(record);
                }
            }

            return list;
        }

        #endregion

        #region 聚合与刷新

        /// <summary>把原始记录聚合成日 / 小时 / 班次三层</summary>
        private void ApplyAggregation()
        {
            _days.Clear();
            Array.Clear(_hourGood, 0, _hourGood.Length);
            Array.Clear(_hourBad, 0, _hourBad.Length);
            Array.Clear(_shiftGood, 0, _shiftGood.Length);
            Array.Clear(_shiftBad, 0, _shiftBad.Length);

            // 区间内每天一行（没产量的日子也留着，图上才看得出断档）
            for (DateTime day = _rangeStart; day <= _rangeEnd; day = day.AddDays(1))
            {
                DayStat stat = new DayStat();
                stat.Date = day;
                _days.Add(stat);
            }

            Dictionary<string, DayStat> index = new Dictionary<string, DayStat>();
            foreach (DayStat stat in _days)
            {
                index[stat.Date.ToString("yyyy-MM-dd")] = stat;
            }

            foreach (WeldRecord record in _records)
            {
                DateTime time;
                if (!TryParseTime(record.StartTime, out time))
                {
                    if (!TryParseTime(record.CreateTime, out time)) continue;
                }

                string key = time.ToString("yyyy-MM-dd");

                DayStat stat;
                if (!index.TryGetValue(key, out stat)) continue;

                bool good = record.Result == WeldResult.Ok;
                bool dayShift = IsDayShiftHour(time.Hour);

                if (dayShift)
                {
                    if (good) stat.DayGood++; else stat.DayBad++;
                }
                else
                {
                    if (good) stat.NightGood++; else stat.NightBad++;
                }

                if (good) _hourGood[time.Hour]++; else _hourBad[time.Hour]++;

                int shiftIndex = dayShift ? 0 : 1;
                if (good) _shiftGood[shiftIndex]++; else _shiftBad[shiftIndex]++;
            }
        }

        /// <summary>KPI 五卡：总数 / 良品 / 不良 / 良率 / 日均·峰值</summary>
        private void UpdateKpi()
        {
            long total = 0;
            long good = 0;
            long bad = 0;
            int dayCount = 0;
            int peak = 0;

            foreach (DayStat day in _days)
            {
                int dayTotal = day.Total(_shiftFilter);
                total += dayTotal;
                good += day.Good(_shiftFilter);
                bad += day.Bad(_shiftFilter);

                if (dayTotal > 0)
                {
                    dayCount++;
                    if (dayTotal > peak) peak = dayTotal;
                }
            }

            double rate = total == 0 ? 0 : good * 100.0 / total;
            double average = dayCount == 0 ? 0 : total / (double)dayCount;

            lblKpiValue1.Text = total.ToString("N0");
            lblKpiValue2.Text = good.ToString("N0");
            lblKpiValue3.Text = bad.ToString("N0");
            lblKpiValue4.Text = total == 0 ? "-" : rate.ToString("0.00") + "%";

            lblKpiValue4.ForeColor = total == 0
                ? TextMuted
                : (rate >= TargetRate ? Color.FromArgb(22, 163, 74) : Color.FromArgb(217, 119, 6));

            lblKpiValue5.Text = total == 0
                ? "-"
                : string.Format("{0:N0} / {1:N0}", average, peak);

            lblKpiCaption5.Text = string.Format("日均 / 峰值（{0} 天有产量）", dayCount);
        }

        /// <summary>状态条：区间、机台、总量、良率、数据来源</summary>
        private void UpdateStatus()
        {
            long total = 0;
            long good = 0;
            long bad = 0;

            foreach (DayStat day in _days)
            {
                total += day.Total(_shiftFilter);
                good += day.Good(_shiftFilter);
                bad += day.Bad(_shiftFilter);
            }

            double rate = total == 0 ? 0 : good * 100.0 / total;
            int span = (_rangeEnd - _rangeStart).Days + 1;

            DeviceItem device = cboDevice.SelectedItem as DeviceItem;

            string source = _fromDatabase
                ? string.Format("数据来源：tb_weld_record（{0:N0} 条）", _records.Count)
                : "数据来源：" + (_dataNote.Length > 0 ? _dataNote : "内存预设数据");

            lblStatus.Text = string.Format("{0:MM-dd} ~ {1:MM-dd} · {2} · {3} 天 · 焊接 {4:N0} 件 · 良品 {5:N0} · 不良 {6:N0} · 良率 {7:0.00}% · {8}",
                _rangeStart, _rangeEnd,
                device == null ? "全部机台" : device.Name,
                span, total, good, bad, rate, source);

            lblHint.Text = string.Format("{0} · 良率目标 {1:0}% · 悬停小时图看明细",
                Convert.ToString(cboShift.SelectedItem), TargetRate);
        }

        private void ClearView(string message)
        {
            _records.Clear();
            _days.Clear();
            _dayView.Clear();

            Array.Clear(_hourGood, 0, _hourGood.Length);
            Array.Clear(_hourBad, 0, _hourBad.Length);
            Array.Clear(_shiftGood, 0, _shiftGood.Length);
            Array.Clear(_shiftBad, 0, _shiftBad.Length);

            gridDetail.Rows.Clear();

            lblKpiValue1.Text = "-";
            lblKpiValue2.Text = "-";
            lblKpiValue3.Text = "-";
            lblKpiValue4.Text = "-";
            lblKpiValue5.Text = "-";

            _plotDaily = Rectangle.Empty;
            _plotHour = Rectangle.Empty;
            _plotShift = Rectangle.Empty;
            _hoverDay = -1;
            _hoverHour = -1;
            _hoverShift = -1;

            InvalidateCharts();
            lblStatus.Text = message ?? string.Empty;
        }

        private void InvalidateCharts()
        {
            canvasDaily.Invalidate();
            canvasHour.Invalidate();
            canvasShift.Invalidate();
        }

        private int CountDaysWithData()
        {
            int count = 0;

            foreach (DayStat day in _days)
            {
                if (day.Total(0) > 0) count++;
            }

            return count;
        }

        #endregion

        #region 明细网格

        /// <summary>按当前排序把 _days 拷进视图并填表格，良率低于目标时标红</summary>
        private void BindDetail()
        {
            _dayView.Clear();
            _dayView.AddRange(_days);

            _dayView.Sort(CompareByColumn);

            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            int columnCount = gridDetail.Columns.Count;

            // “较前日”按日期原始顺序算，跟排序无关
            Dictionary<DateTime, int> previousTotal = new Dictionary<DateTime, int>();
            DayStat previous = null;

            foreach (DayStat day in _days)
            {
                if (previous != null)
                {
                    previousTotal[day.Date] = previous.Total(_shiftFilter);
                }

                previous = day;
            }

            int rowIndex = 0;

            foreach (DayStat day in _dayView)
            {
                int total = day.Total(_shiftFilter);
                double rate = day.Rate(_shiftFilter);

                string delta = "—";

                if (previousTotal.ContainsKey(day.Date))
                {
                    int value = total - previousTotal[day.Date];
                    if (value > 0) delta = "+" + value;
                    else if (value < 0) delta = value.ToString();
                }

                int index = gridDetail.Rows.Add(
                    day.Date.ToString("yyyy-MM-dd"),
                    day.DayTotal == 0 ? "-" : day.DayTotal.ToString("N0"),
                    day.NightTotal == 0 ? "-" : day.NightTotal.ToString("N0"),
                    total == 0 ? "-" : total.ToString("N0"),
                    day.Good(_shiftFilter) == 0 ? "-" : day.Good(_shiftFilter).ToString("N0"),
                    day.Bad(_shiftFilter) == 0 ? "-" : day.Bad(_shiftFilter).ToString("N0"),
                    total == 0 ? "-" : rate.ToString("0.00") + "%",
                    delta);

                DataGridViewRow row = gridDetail.Rows[index];

                if (rowIndex % 2 == 1)
                {
                    row.DefaultCellStyle.BackColor = RowAlternate;
                }

                if (total > 0)
                {
                    row.Cells["colRate"].Style.ForeColor = rate >= TargetRate
                        ? Color.FromArgb(22, 163, 74)
                        : Color.FromArgb(217, 119, 6);
                }

                if (delta.StartsWith("+"))
                {
                    row.Cells["colDelta"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else if (delta.StartsWith("-"))
                {
                    row.Cells["colDelta"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                }

                // 防御：万一列数不一致（被外部改过），补齐空单元格
                while (row.Cells.Count < columnCount) row.Cells.Add(new DataGridViewTextBoxCell());

                rowIndex++;
            }

            gridDetail.ResumeLayout();

            int daysWithData = CountDaysWithData();

            lblDetailTitle.Text = string.Format("每日产能明细（{0} 天 · 合计 {1:N0} 件 · 良率 {2:0.00}%，点表头排序）",
                (_rangeEnd - _rangeStart).Days + 1,
                SumTotal(_shiftFilter),
                SumRate(_shiftFilter));

            if (daysWithData == 0)
            {
                lblDetailTitle.Text = "每日产能明细（区间内没有焊接记录，点「生成演示数据」可造一批）";
            }

            UpdateSortGlyph();
        }

        private long SumTotal(int shiftFilter)
        {
            long total = 0;
            foreach (DayStat day in _days) total += day.Total(shiftFilter);
            return total;
        }

        private long SumGood(int shiftFilter)
        {
            long good = 0;
            foreach (DayStat day in _days) good += day.Good(shiftFilter);
            return good;
        }

        private double SumRate(int shiftFilter)
        {
            long total = 0;
            long good = 0;

            foreach (DayStat day in _days)
            {
                total += day.Total(shiftFilter);
                good += day.Good(shiftFilter);
            }

            return total == 0 ? 0 : good * 100.0 / total;
        }

        /// <summary>点表头排序（同一列再点一次换方向）</summary>
        private void OnDetailHeaderClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= gridDetail.Columns.Count) return;

            string column = gridDetail.Columns[e.ColumnIndex].Name;

            if (_sortColumn == column)
            {
                _sortDescending = !_sortDescending;
            }
            else
            {
                _sortColumn = column;
                // 数值列默认从大到小，日期列默认从新到旧
                _sortDescending = true;
            }

            BindDetail();

            AppendLog(string.Format("明细排序：{0} {1}",
                gridDetail.Columns[e.ColumnIndex].HeaderText,
                _sortDescending ? "降序" : "升序"));
        }

        private int CompareByColumn(DayStat a, DayStat b)
        {
            int compare;

            switch (_sortColumn)
            {
                case "colDate":
                    compare = a.Date.CompareTo(b.Date);
                    break;
                case "colDay":
                    compare = a.DayTotal.CompareTo(b.DayTotal);
                    break;
                case "colNight":
                    compare = a.NightTotal.CompareTo(b.NightTotal);
                    break;
                case "colGood":
                    compare = a.Good(_shiftFilter).CompareTo(b.Good(_shiftFilter));
                    break;
                case "colBad":
                    compare = a.Bad(_shiftFilter).CompareTo(b.Bad(_shiftFilter));
                    break;
                case "colRate":
                    compare = a.Rate(_shiftFilter).CompareTo(b.Rate(_shiftFilter));
                    break;
                default:
                    compare = a.Total(_shiftFilter).CompareTo(b.Total(_shiftFilter));
                    break;
            }

            if (compare == 0) compare = a.Date.CompareTo(b.Date);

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

        #endregion

        #region 图表一：每日产量 + 良率折线

        private void CanvasDaily_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasDaily.ClientRectangle;
            if (bounds.Width < 200 || bounds.Height < 110) return;

            g.Clear(Color.White);

            if (_days.Count == 0)
            {
                DrawEmptyText(g, bounds, "暂无数据，请调整筛选条件或点「生成演示数据」");
                return;
            }

            int maxTotal = 0;

            foreach (DayStat day in _days)
            {
                int total = day.Total(_shiftFilter);
                if (total > maxTotal) maxTotal = total;
            }

            int scaleMax = NiceCeiling(maxTotal, 4);

            Rectangle plot = GetPlot(bounds, scaleMax, true);
            if (plot.Width <= 60 || plot.Height <= 40) return;

            _plotDaily = plot;

            if (maxTotal == 0)
            {
                DrawEmptyText(g, bounds, "区间内没有产量数据");
                return;
            }

            DrawValueGrid(g, plot, scaleMax, 4);

            _slotDaily = plot.Width / (float)_days.Count;

            float barWidth = Math.Max(4f, Math.Min(26f, _slotDaily * 0.62f));

            for (int i = 0; i < _days.Count; i++)
            {
                DayStat day = _days[i];
                int good = day.Good(_shiftFilter);
                int bad = day.Bad(_shiftFilter);
                int total = good + bad;

                float center = plot.Left + _slotDaily * (i + 0.5f);
                float left = center - barWidth / 2f;

                if (i == _hoverDay)
                {
                    using (Brush hover = new SolidBrush(Color.FromArgb(18, 51, 112, 255)))
                    {
                        g.FillRectangle(hover, plot.Left + _slotDaily * i, plot.Top, _slotDaily, plot.Height);
                    }
                }

                if (total <= 0) continue;

                int goodHeight = (int)Math.Round(plot.Height * good / (double)scaleMax);
                int badHeight = (int)Math.Round(plot.Height * bad / (double)scaleMax);

                int goodTop = plot.Bottom - goodHeight;

                if (good > 0)
                {
                    using (Brush brush = new SolidBrush(GoodColor))
                    {
                        FillRoundedBar(g, new RectangleF(left, goodTop, barWidth, goodHeight), 3f, brush);
                    }
                }

                if (bad > 0)
                {
                    using (Brush brush = new SolidBrush(BadColor))
                    {
                        FillRoundedBar(g, new RectangleF(left, goodTop - badHeight, barWidth, badHeight), 2f, brush);
                    }
                }
            }

            // 良率折线（右轴）
            double rateMin;
            double rateMax;
            GetRateRange(BuildDayRates(), out rateMin, out rateMax);

            DrawRightAxis(g, plot, rateMin, rateMax, 4);
            DrawRateLine(g, plot, rateMin, rateMax, _slotDaily);

            // 横轴日期标签（标签放不下时自动抽稀：大约每 52px 一个）
            int maxLabels = Math.Max(3, (int)(plot.Width / 52.0));
            int step = Math.Max(1, (int)Math.Ceiling(_days.Count / (double)maxLabels));

            for (int i = 0; i < _days.Count; i += step)
            {
                string text = _days[i].Date.ToString("MM-dd");
                int width = TextRenderer.MeasureText(text, _axisFont).Width;
                float center = plot.Left + _slotDaily * (i + 0.5f);

                TextRenderer.DrawText(g, text, _axisFont,
                    new Rectangle((int)(center - width / 2f), plot.Bottom + 2, width + 2, 16),
                    TextFaint, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry("良品", GoodColor),
                new LegendEntry("不良", BadColor),
                new LegendEntry("良率", RateColor)
            });
        }

        private double[] BuildDayRates()
        {
            double[] rates = new double[_days.Count];

            for (int i = 0; i < _days.Count; i++)
            {
                rates[i] = _days[i].Total(_shiftFilter) > 0 ? _days[i].Rate(_shiftFilter) : 0;
            }

            return rates;
        }

        #endregion

        #region 图表二：24 小时产能分布

        private void CanvasHour_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasHour.ClientRectangle;
            if (bounds.Width < 180 || bounds.Height < 100) return;

            g.Clear(Color.White);

            int maxValue = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int total = _hourGood[hour] + _hourBad[hour];
                if (total > maxValue) maxValue = total;
            }

            if (maxValue == 0)
            {
                DrawEmptyText(g, bounds, "暂无小时数据");
                return;
            }

            int scaleMax = NiceCeiling(maxValue, 4);

            Rectangle plot = GetPlot(bounds, scaleMax, true);
            if (plot.Width <= 60 || plot.Height <= 40) return;

            _plotHour = plot;
            _slotHour = plot.Width / (float)HoursPerDay;

            DrawValueGrid(g, plot, scaleMax, 4);

            float barWidth = Math.Max(3f, Math.Min(14f, _slotHour * 0.58f));

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int good = _hourGood[hour];
                int bad = _hourBad[hour];
                int total = good + bad;

                if (total <= 0) continue;

                bool dayShift = IsDayShiftHour(hour);
                bool inScope = InShiftScope(hour);

                Color goodColor = inScope ? (dayShift ? GoodColor : NightColor) : DimColor;
                Color badColor = inScope ? BadColor : Color.FromArgb(240, 200, 196);

                float left = plot.Left + _slotHour * hour + (_slotHour - barWidth) / 2f;

                int goodHeight = (int)Math.Round(plot.Height * good / (double)scaleMax);
                int badHeight = (int)Math.Round(plot.Height * bad / (double)scaleMax);

                int goodTop = plot.Bottom - goodHeight;

                using (Brush brush = new SolidBrush(goodColor))
                {
                    FillRoundedBar(g, new RectangleF(left, goodTop, barWidth, goodHeight), 2f, brush);
                }

                if (bad > 0)
                {
                    using (Brush brush = new SolidBrush(badColor))
                    {
                        FillRoundedBar(g, new RectangleF(left, goodTop - badHeight, barWidth, badHeight), 2f, brush);
                    }
                }

                if (hour == _hoverHour)
                {
                    using (Pen pen = new Pen(Color.FromArgb(120, 51, 112, 255), 1f))
                    {
                        g.DrawRectangle(pen, (int)left - 1, plot.Top + 1,
                            (int)barWidth + 1, plot.Height - 2);
                    }
                }
            }

            // 每小时良率点（右轴），按班次分段连线
            double rateMin;
            double rateMax;
            GetRateRange(BuildHourRates(), out rateMin, out rateMax);

            DrawRightAxis(g, plot, rateMin, rateMax, 4);

            double span = Math.Max(0.001, rateMax - rateMin);

            using (Pen pen = new Pen(RateColor, 1.4f))
            {
                for (int hour = 1; hour < HoursPerDay; hour++)
                {
                    int previous = hour - 1;

                    if (!HasHourData(previous) || !HasHourData(hour)) continue;
                    if (InShiftScope(previous) != InShiftScope(hour)) continue;
                    if (!InShiftScope(hour)) continue;

                    float x1 = plot.Left + _slotHour * (previous + 0.5f);
                    float x2 = plot.Left + _slotHour * (hour + 0.5f);

                    float y1 = plot.Bottom - (float)(plot.Height * (HourRate(previous) - rateMin) / span);
                    float y2 = plot.Bottom - (float)(plot.Height * (HourRate(hour) - rateMin) / span);

                    g.DrawLine(pen, x1, y1, x2, y2);
                }
            }

            using (Brush dot = new SolidBrush(RateColor))
            {
                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    if (!HasHourData(hour) || !InShiftScope(hour)) continue;

                    float x = plot.Left + _slotHour * (hour + 0.5f);
                    float y = plot.Bottom - (float)(plot.Height * (HourRate(hour) - rateMin) / span);

                    g.FillEllipse(dot, x - 2f, y - 2f, 4f, 4f);
                }
            }

            // 横轴：每 2 小时一个标签
            for (int hour = 0; hour < HoursPerDay; hour += 2)
            {
                TextRenderer.DrawText(g, hour.ToString("00"), _axisFont,
                    new Rectangle((int)(plot.Left + _slotHour * hour) - 6, plot.Bottom + 2, (int)(_slotHour * 2) + 12, 16),
                    TextFaint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry("白班", GoodColor),
                new LegendEntry("夜班", NightColor),
                new LegendEntry("良率", RateColor)
            });
        }

        private double[] BuildHourRates()
        {
            double[] rates = new double[HoursPerDay];

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                rates[hour] = HourRate(hour);
            }

            return rates;
        }

        private double HourRate(int hour)
        {
            int total = _hourGood[hour] + _hourBad[hour];
            return total <= 0 ? 0 : _hourGood[hour] * 100.0 / total;
        }

        private bool HasHourData(int hour)
        {
            return _hourGood[hour] + _hourBad[hour] > 0;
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

            int maxValue = 0;

            for (int shift = 0; shift < 2; shift++)
            {
                int total = _shiftGood[shift] + _shiftBad[shift];
                if (total > maxValue) maxValue = total;
            }

            if (maxValue == 0)
            {
                DrawEmptyText(g, bounds, "暂无班次数据");
                return;
            }

            int scaleMax = NiceCeiling(maxValue, 4);

            // 这张图没有右轴，把右侧留白还给柱体
            Rectangle plot = GetPlot(bounds, scaleMax, false);
            if (plot.Width <= 60 || plot.Height <= 40) return;

            _plotShift = plot;

            DrawValueGrid(g, plot, scaleMax, 4);

            float group = plot.Width / 2f;
            float barWidth = Math.Min(58f, group * 0.44f);

            string[] labels = { "白班", "夜班" };

            for (int shift = 0; shift < 2; shift++)
            {
                int good = _shiftGood[shift];
                int bad = _shiftBad[shift];
                int total = good + bad;

                float x = plot.Left + group * shift + (group - barWidth) / 2f;

                int goodHeight = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * good / (double)scaleMax);
                int badHeight = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * bad / (double)scaleMax);

                int goodTop = plot.Bottom - goodHeight;

                if (shift == _hoverShift)
                {
                    using (Brush hover = new SolidBrush(Color.FromArgb(16, 51, 112, 255)))
                    {
                        g.FillRectangle(hover, plot.Left + group * shift, plot.Top, group, plot.Height);
                    }
                }

                if (good > 0)
                {
                    using (Brush brush = new SolidBrush(GoodColor))
                    {
                        FillRoundedBar(g, new RectangleF(x, goodTop, barWidth, goodHeight), 4f, brush);
                    }
                }

                if (bad > 0)
                {
                    using (Brush brush = new SolidBrush(BadColor))
                    {
                        FillRoundedBar(g, new RectangleF(x, goodTop - badHeight, barWidth, badHeight), 3f, brush);
                    }
                }

                // 柱顶：总数 + 良率
                if (total > 0)
                {
                    string top = string.Format("{0:N0} 件 · {1:0.00}%", total,
                        total <= 0 ? 0 : good * 100.0 / total);

                    TextRenderer.DrawText(g, top, _valueFont,
                        new Rectangle((int)x - 30, goodTop - badHeight - 17, (int)barWidth + 60, 15),
                        TextMain, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                TextRenderer.DrawText(g, labels[shift], _legendFont,
                    new Rectangle((int)(plot.Left + group * shift), plot.Bottom + 2, (int)group, 16),
                    shift == 0 ? GoodColor : NightColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry("良品", GoodColor),
                new LegendEntry("不良", BadColor)
            });
        }

        #endregion

        #region 悬停提示

        private void CanvasDaily_MouseMove(object sender, MouseEventArgs e)
        {
            if (_plotDaily.IsEmpty || _days.Count == 0 || !_plotDaily.Contains(e.Location))
            {
                if (_hoverDay != -1)
                {
                    _hoverDay = -1;
                    canvasDaily.Invalidate();
                }

                toolTip1.Hide(canvasDaily);
                return;
            }

            int index = (int)((e.X - _plotDaily.Left) / Math.Max(1f, _slotDaily));
            if (index < 0) index = 0;
            if (index >= _days.Count) index = _days.Count - 1;

            if (index != _hoverDay)
            {
                _hoverDay = index;
                canvasDaily.Invalidate();

                DayStat day = _days[index];
                toolTip1.Show(string.Format("{0:yyyy-MM-dd}{1}\r\n总数 {2:N0} 件 · 良品 {3:N0} · 不良 {4:N0}\r\n良率 {5:0.00}%",
                    day.Date,
                    IsWeekend(day.Date) ? "（周末）" : string.Empty,
                    day.Total(_shiftFilter), day.Good(_shiftFilter), day.Bad(_shiftFilter),
                    day.Rate(_shiftFilter)),
                    canvasDaily, e.X + 16, e.Y + 12, 6000);
            }
        }

        private void CanvasHour_MouseMove(object sender, MouseEventArgs e)
        {
            if (_plotHour.IsEmpty || !_plotHour.Contains(e.Location))
            {
                if (_hoverHour != -1)
                {
                    _hoverHour = -1;
                    canvasHour.Invalidate();
                }

                toolTip1.Hide(canvasHour);
                return;
            }

            int hour = (int)((e.X - _plotHour.Left) / Math.Max(1f, _slotHour));
            if (hour < 0) hour = 0;
            if (hour > HoursPerDay - 1) hour = HoursPerDay - 1;

            if (hour != _hoverHour)
            {
                _hoverHour = hour;
                canvasHour.Invalidate();

                int good = _hourGood[hour];
                int bad = _hourBad[hour];
                int total = good + bad;

                toolTip1.Show(string.Format("{0:00}:00-{0:00}:59（{1}）\r\n产量 {2:N0} 件 · 良品 {3:N0} · 不良 {4:N0}\r\n良率 {5:0.00}%",
                    hour, IsDayShiftHour(hour) ? "白班" : "夜班",
                    total, good, bad,
                    total <= 0 ? 0 : good * 100.0 / total),
                    canvasHour, e.X + 16, e.Y + 12, 6000);
            }
        }

        private void CanvasShift_MouseMove(object sender, MouseEventArgs e)
        {
            if (_plotShift.IsEmpty || !_plotShift.Contains(e.Location))
            {
                if (_hoverShift != -1)
                {
                    _hoverShift = -1;
                    canvasShift.Invalidate();
                }

                toolTip1.Hide(canvasShift);
                return;
            }

            int shift = e.X < _plotShift.Left + _plotShift.Width / 2 ? 0 : 1;

            if (shift != _hoverShift)
            {
                _hoverShift = shift;
                canvasShift.Invalidate();

                int good = _shiftGood[shift];
                int bad = _shiftBad[shift];
                int total = good + bad;

                toolTip1.Show(string.Format("{0}（{1}）\r\n总数 {2:N0} 件 · 良品 {3:N0} · 不良 {4:N0}\r\n良率 {5:0.00}%",
                    shift == 0 ? "白班" : "夜班",
                    shift == 0 ? "08:00-19:59" : "20:00-07:59",
                    total, good, bad,
                    total <= 0 ? 0 : good * 100.0 / total),
                    canvasShift, e.X + 16, e.Y + 12, 6000);
            }
        }

        private void Canvas_MouseLeave(object sender, EventArgs e)
        {
            Control control = sender as Control;

            if (control == canvasDaily && _hoverDay != -1) { _hoverDay = -1; canvasDaily.Invalidate(); }
            if (control == canvasHour && _hoverHour != -1) { _hoverHour = -1; canvasHour.Invalidate(); }
            if (control == canvasShift && _hoverShift != -1) { _hoverShift = -1; canvasShift.Invalidate(); }

            if (control != null) toolTip1.Hide(control);
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：有库写库（先删该机台旧演示行），无库只做内存预设</summary>
        private void OnDemoClick(object sender, EventArgs e)
        {
            DeviceItem device = cboDevice.SelectedItem as DeviceItem;

            if (device == null)
            {
                MessageBox.Show(this, "请先选择机台。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (device.Id <= 0)
            {
                MessageBox.Show(this, "「全部机台」不好定位演示数据，请先选中具体某一台。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;

            try
            {
                DateTime start = _rangeStart;
                DateTime end = _rangeEnd;

                if ((end - start).Days + 1 > DemoMaxDays)
                {
                    end = start.AddDays(DemoMaxDays - 1);
                }

                List<WeldRecord> demo = new List<WeldRecord>();

                for (DateTime day = start; day <= end; day = day.AddDays(1))
                {
                    demo.AddRange(GenerateDay(device, day));
                }

                bool written = false;

                if (EnsureTable())
                {
                    int deviceId = device.Id;

                    // 只删本机台的演示行（remark = 演示数据），真实记录一条不动
                    int removed = FreeSQLHelper.Delete<WeldRecord>(
                        w => w.DeviceId == deviceId && w.Remark == DemoRemark);

                    int inserted = FreeSQLHelper.InsertBatch(demo);
                    written = true;

                    AppendLog(string.Format("生成演示数据：{0}，{1:MM-dd} ~ {2:MM-dd}，清理旧演示 {3:N0} 条，写入 {4:N0} 条",
                        device.Name, start, end, removed, inserted), LogLevel.Success);
                }
                else
                {
                    AppendLog(string.Format("数据库不可用，演示数据只放在内存：{0}，{1:MM-dd} ~ {2:MM-dd}，{3:N0} 条",
                        device.Name, start, end, demo.Count), LogLevel.Warn);
                }

                QueryData();

                if (written) AppendLog("演示数据已写入 tb_weld_record（record_no 以 DEMO 开头、remark = 演示数据）");
            }
            catch (Exception ex)
            {
                AppendLog("生成演示数据失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "产能统计：生成演示数据失败", LogCategory);

                MessageBox.Show(this, "生成演示数据失败：\r\n" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = previous;
            }
        }

        /// <summary>导出当前明细（含汇总行）为 CSV</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_days.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "导出产能统计";
            dialog.Filter = "CSV 文件(*.csv)|*.csv";
            dialog.FileName = string.Format("产能统计_{0:yyyyMMdd}_{1:yyyyMMdd}.csv", _rangeStart, _rangeEnd);

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                DeviceItem device = cboDevice.SelectedItem as DeviceItem;

                StringBuilder builder = new StringBuilder();
                builder.AppendLine("日期,白班(件),夜班(件),总数,良品,不良,良率(%),较前日");

                DayStat previous = null;

                foreach (DayStat day in _days)
                {
                    int total = day.Total(_shiftFilter);
                    string delta = string.Empty;

                    if (previous != null)
                    {
                        delta = (total - previous.Total(_shiftFilter)).ToString();
                    }

                    builder.AppendFormat("{0:yyyy-MM-dd},{1},{2},{3},{4},{5},{6:0.00},{7}\r\n",
                        day.Date,
                        day.DayTotal, day.NightTotal, total,
                        day.Good(_shiftFilter), day.Bad(_shiftFilter),
                        day.Rate(_shiftFilter), delta);

                    previous = day;
                }

                builder.AppendLine();
                builder.AppendFormat("合计,,,,{0:N0},{1:N0},{2:0.00},\r\n",
                    SumGood(_shiftFilter),
                    SumTotal(_shiftFilter) - SumGood(_shiftFilter),
                    SumRate(_shiftFilter));

                builder.AppendLine();
                builder.AppendFormat("统计区间,{0:yyyy-MM-dd} ~ {1:yyyy-MM-dd}\r\n", _rangeStart, _rangeEnd);
                builder.AppendFormat("机台,{0}\r\n", device == null ? "全部机台" : device.Name);
                builder.AppendFormat("班次,{0}\r\n", Convert.ToString(cboShift.SelectedItem));
                builder.AppendFormat("数据来源,{0}\r\n", _fromDatabase ? "tb_weld_record" : _dataNote);
                builder.AppendFormat("导出时间,{0:yyyy-MM-dd HH:mm:ss}\r\n", DateTime.Now);

                File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                AppendLog("已导出 CSV：" + dialog.FileName, LogLevel.Success);
                LogHelper.Info("产能统计导出 CSV：" + dialog.FileName, LogCategory);
            }
            catch (Exception ex)
            {
                AppendLog("导出失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "产能统计：导出 CSV 失败", LogCategory);

                MessageBox.Show(this, "导出失败：\r\n" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region 通用绘制

        /// <summary>
        /// 绘图区：左边距按最大刻度文字宽度算（“10,000”这种六位数不能被裁掉），
        /// 右侧要画良率轴时留 ChartRight，不画时把空间还给柱体。
        /// </summary>
        private Rectangle GetPlot(Rectangle bounds, int maxValue, bool rightAxis)
        {
            int labelWidth = TextRenderer.MeasureText(maxValue.ToString("N0"), _axisFont ?? Font).Width;
            int left = Math.Max(30, labelWidth + 10);
            int right = rightAxis ? ChartRight : 12;

            return new Rectangle(left, ChartTop,
                bounds.Width - left - right,
                bounds.Height - ChartTop - ChartBottom);
        }

        /// <summary>数值网格 + 左侧刻度</summary>
        private void DrawValueGrid(Graphics g, Rectangle plot, int maxValue, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (maxValue <= 0) maxValue = divisions;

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

            for (int i = 0; i <= divisions; i++)
            {
                int value = maxValue - maxValue * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString("N0"), _axisFont,
                    new Rectangle(0, y - 9, plot.Left - 5, 18),
                    TextMuted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>右轴良率刻度（只画刻度文字，网格复用左轴）</summary>
        private void DrawRightAxis(Graphics g, Rectangle plot, double min, double max, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (max <= min) max = min + divisions;

            // 量程窄（良率很稳）时带一位小数，否则 97.5 会被显示成 98、92.5 成 93，刻度看着不匀
            string format = (max - min) <= 15 ? "0.#" : "0";

            for (int i = 0; i <= divisions; i++)
            {
                double value = max - (max - min) * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString(format) + "%", _axisFont,
                    new Rectangle(plot.Right + 4, y - 9, ChartRight - 6, 18),
                    RateColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>良率折线：只连有数据的相邻点，避免断档处连线造假</summary>
        private void DrawRateLine(Graphics g, Rectangle plot, double min, double max, float slot)
        {
            double span = Math.Max(0.001, max - min);
            int count = _days.Count;

            using (Pen pen = new Pen(RateColor, 1.6f))
            using (Brush dot = new SolidBrush(RateColor))
            {
                for (int i = 1; i < count; i++)
                {
                    if (!HasDayData(i - 1) || !HasDayData(i)) continue;

                    float x1 = plot.Left + slot * (i - 1 + 0.5f);
                    float x2 = plot.Left + slot * (i + 0.5f);

                    float y1 = plot.Bottom - (float)(plot.Height * (DayRate(i - 1) - min) / span);
                    float y2 = plot.Bottom - (float)(plot.Height * (DayRate(i) - min) / span);

                    g.DrawLine(pen, x1, y1, x2, y2);
                }

                for (int i = 0; i < count; i++)
                {
                    if (!HasDayData(i)) continue;

                    float x = plot.Left + slot * (i + 0.5f);
                    float y = plot.Bottom - (float)(plot.Height * (DayRate(i) - min) / span);

                    g.FillEllipse(dot, x - 2.4f, y - 2.4f, 4.8f, 4.8f);
                }
            }
        }

        private bool HasDayData(int index)
        {
            return index >= 0 && index < _days.Count && _days[index].Total(_shiftFilter) > 0;
        }

        private double DayRate(int index)
        {
            return _days[index].Rate(_shiftFilter);
        }

        /// <summary>良率轴量程：上限固定 100%，下限按实际最小值向下取 5% 粒度</summary>
        private void GetRateRange(double[] values, out double min, out double max)
        {
            double lowest = 100;

            if (values != null)
            {
                foreach (double value in values)
                {
                    if (value <= 0 || value > 100) continue;
                    if (value < lowest) lowest = value;
                }
            }

            if (lowest >= 100)
            {
                min = 90;
                max = 100;
                return;
            }

            double floor = Math.Floor((lowest - 2) / 5.0) * 5.0;
            if (floor < 0) floor = 0;

            // 至少 10 个百分点的跨度，避免除零、也避免曲线贴边
            if (100 - floor < 10) floor = 90;

            min = floor;
            max = 100;
        }

        /// <summary>图例（右上角，右对齐）</summary>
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

            int x = bounds.Right - 6 - totalWidth;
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

        private void DrawEmptyText(Graphics g, Rectangle area, string text)
        {
            TextRenderer.DrawText(g, text, _emptyFont ?? Font, area, TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        #endregion

        #region 日志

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

        #region 工具方法

        /// <summary>小时是否属于白班（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= DayShiftStartHour && hour <= DayShiftEndHour;
        }

        /// <summary>当前班次筛选下，这个小时是否参与汇总与上色</summary>
        private bool InShiftScope(int hour)
        {
            if (_shiftFilter == 0) return true;
            return _shiftFilter == 1 ? IsDayShiftHour(hour) : !IsDayShiftHour(hour);
        }

        private static bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
        }

        /// <summary>取 yyyy-MM-dd 前缀（定长字符串，直接比大小即可过滤区间）</summary>
        private static string DayKey(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (value.Length < 10) return string.Empty;

            return value.Substring(0, 10);
        }

        private static bool TryParseTime(string value, out DateTime result)
        {
            result = DateTime.MinValue;

            if (string.IsNullOrEmpty(value)) return false;

            return DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out result);
        }

        /// <summary>把最大值抬到“整刻度”，保证刻度是 1/2/3/5 的整数倍</summary>
        private static int NiceCeiling(int value, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (value <= 0) return divisions;

            double raw = value / (double)divisions;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(Math.Max(1, raw))));

            double step = magnitude * 10;

            int[] factors = { 1, 2, 3, 5, 10 };

            foreach (int factor in factors)
            {
                if (magnitude * factor >= raw)
                {
                    step = magnitude * factor;
                    break;
                }
            }

            return (int)Math.Ceiling(step * divisions);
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
