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
    /// 时间统计（数据统计页的“时间统计”按钮）：
    /// 运行 / 待机 / 故障时长占比与趋势，数据来自实体 <see cref="TimeStatHourRecord"/> 对应的 tb_time_stat_record。
    ///
    /// 数据口径（全项目统一，和实体注释保持一致）：
    ///   - 一条记录 = 某机台某一小时的运行 / 待机 / 故障分钟；
    ///   - 三个时长之和等于计划分钟（planned_minutes，通常 60）；
    ///   - 白班 08:00-19:59，夜班 20:00-07:59，按自然日切分；
    ///     班次一律用 hour_index 现算（不信库里的 shift 列，防止采集端写错导致图表串色）；
    ///   - 运行率 = 运行分钟 / 计划分钟，目标 85%。
    ///
    /// 三张自绘图表各管一件事（全部 GDI+ 手绘，不引入第三方图表控件）：
    ///   1）24 小时时间构成：运行（绿）/ 待机（橙）/ 故障（红）堆叠柱 + 运行率折线（右轴 0~100%）+ 85% 目标线，
    ///      一眼能看出“哪几个小时在空转、哪几个小时在修机”；
    ///   2）时长占比环形图：当前口径（全部 / 白班 / 夜班）的时长结构，圆心显示运行率，右侧图例带分钟与百分比；
    ///   3）白班 / 夜班对比：100% 堆叠横条（条内写分钟），右侧写运行率，看夜班是不是明显拖后腿。
    ///
    /// 数据库：
    ///   - 表就是 tb_time_stat_record，正常生产时由采集端滚成小时行写入，本页只读；
    ///   - 表不存在时用 FreeSQLHelper.EnsureTable&lt;TimeStatHourRecord&gt;() 自动建（只建缺失的表，不动已有表结构）；
    ///   - 「生成演示数据」写入的行带 remark = "演示数据"，重生成前只删本机台当天的演示行，真实记录一条不碰；
    ///   - 数据库未就绪 / 当天没记录时整页降级为内存预设数据（状态条与日志都会注明），页面不会一片空白。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()；
    /// 首次进入页面即自动查询一次，符合“在加载此页面的时候加载对应数据”的要求。
    /// </summary>
    public partial class TimeStatisticsUC : SubPageBase
    {
        #region 常量与配色

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\Time）</summary>
        private const string LogCategory = "Time";

        private const int HoursPerDay = 24;
        private const int DayShiftStartHour = 8;
        private const int DayShiftEndHour = 19;

        /// <summary>运行率目标（KPI 卡、目标线、明细着色都用它）</summary>
        private const double TargetRate = 85.0;

        /// <summary>日志最多保留多少行（RichTextBox 行太多会明显变卡）</summary>
        private const int MaxLogLines = 400;

        /// <summary>演示数据的标记：remark 字段</summary>
        private const string DemoRemark = "演示数据";

        // 图表边距（左边距会按刻度文字宽度动态放大）
        private const int ChartTop = 28;
        private const int ChartRight = 50;
        private const int ChartBottom = 22;

        // 堆叠次序：0 运行 / 1 待机 / 2 故障（数组第二维都用这三个下标）
        private const int IdxRun = 0;
        private const int IdxStandby = 1;
        private const int IdxFault = 2;

        private static readonly Color RunColor = Color.FromArgb(22, 163, 74);       // 运行（绿）
        private static readonly Color StandbyColor = Color.FromArgb(217, 119, 6);   // 待机（橙）
        private static readonly Color FaultColor = Color.FromArgb(225, 77, 67);     // 故障（红）
        private static readonly Color RateColor = Color.FromArgb(51, 112, 255);     // 运行率折线 / 右轴

        // 口径外的灰化配色：保留形状但明显比主色淡，切换班次时“其它班次”一眼可辨
        private static readonly Color DimRunColor = Color.FromArgb(203, 222, 209);
        private static readonly Color DimStandbyColor = Color.FromArgb(240, 226, 202);
        private static readonly Color DimFaultColor = Color.FromArgb(242, 208, 204);

        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);
        private static readonly Color TextMain = Color.FromArgb(78, 82, 90);
        private static readonly Color SuccessColor = Color.FromArgb(22, 128, 61);
        private static readonly Color WarnColor = Color.FromArgb(200, 120, 0);
        private static readonly Color ErrorColor = Color.FromArgb(200, 60, 60);

        /// <summary>各小时运行率基准：白班饱满、午休后回落、深夜与交接班偏低</summary>
        private static readonly double[] HourRunBase =
        {
            0.72, 0.70, 0.68, 0.66, 0.68, 0.74, 0.80, 0.82,   // 00-07 夜班后半段
            0.86, 0.88, 0.88, 0.74, 0.60, 0.82, 0.88, 0.88,   // 08-15 白班
            0.87, 0.86, 0.87, 0.80, 0.82, 0.81, 0.78, 0.74    // 16-23 白班尾段 + 夜班前段
        };

        /// <summary>停机中“故障”的占比：换型、午休、交接班、深夜偏高</summary>
        private static readonly double[] HourFaultBase =
        {
            0.14, 0.12, 0.12, 0.16, 0.14, 0.12, 0.12, 0.24,
            0.12, 0.10, 0.10, 0.32, 0.46, 0.12, 0.10, 0.10,
            0.10, 0.12, 0.14, 0.24, 0.12, 0.12, 0.16, 0.18
        };

        /// <summary>演示数据的主要故障号（长度都在 50 字符以内，符合实体列宽）</summary>
        private static readonly string[] FaultCodes =
        {
            "ALM-102 伺服过载",
            "ALM-205 气缸不到位",
            "ALM-311 保护气流量低",
            "ALM-408 焊枪过热",
            "ALM-517 送丝异常"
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

        /// <summary>机台下拉项：Id = 0 表示“全部机台”，Code 用于匹配 tb_time_stat_record.device_code</summary>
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

        /// <summary>当天 24 小时的行（数据库读出后按小时合并，或内存预设直接生成）</summary>
        private readonly List<TimeStatHourRecord> _rows = new List<TimeStatHourRecord>();

        /// <summary>明细网格的排序视图（不破坏 _rows 的小时顺序）</summary>
        private readonly List<TimeStatHourRecord> _view = new List<TimeStatHourRecord>();

        /// <summary>按小时聚合（多机台“全部”时是各机台求和）</summary>
        private readonly int[] _hourRun = new int[HoursPerDay];
        private readonly int[] _hourStandby = new int[HoursPerDay];
        private readonly int[] _hourFault = new int[HoursPerDay];
        private readonly int[] _hourPlanned = new int[HoursPerDay];
        private readonly int[] _hourStandbyCount = new int[HoursPerDay];
        private readonly int[] _hourFaultCount = new int[HoursPerDay];
        private readonly string[] _hourFaultCode = new string[HoursPerDay];

        // 班次聚合：[班次, 0 运行 / 1 待机 / 2 故障]，班次 0 白班、1 夜班
        private readonly int[,] _shiftMinutes = new int[2, 3];
        private readonly int[] _shiftPlanned = new int[2];
        private readonly int[] _shiftFaultCount = new int[2];
        private readonly int[] _shiftStandbyCount = new int[2];

        // 字体（页面只建一次，Dispose 时释放，避免每次 Paint 都 new Font）
        private Font _axisFont;
        private Font _legendFont;
        private Font _valueFont;
        private Font _barFont;
        private Font _bigFont;
        private Font _emptyFont;
        private Font _gridBoldFont;

        // 图表几何缓存（供鼠标悬停命中测试）
        private Rectangle _plotHour;
        private float _slotHour;
        private Rectangle[] _shiftRows = new Rectangle[2];
        private Rectangle _pieSquare;
        private int _pieSize;
        private int _pieThickness;
        private Point _hoverPoint;
        private int _hoverHour = -1;
        private int _hoverShift = -1;
        private int _hoverSlice = -1;

        // 状态
        private DateTime _date = DateTime.Today;
        private int _shiftFilter;                  // 0 全部 / 1 白班 / 2 夜班
        private bool _fromDatabase;                // 本次数据是否真的来自数据库
        private string _dataNote = string.Empty;   // 数据来源说明（状态条用）
        private bool _tableReady;                  // tb_time_stat_record 是否确认可用
        private bool _suppressEvents;              // 程序化改下拉/日期时屏蔽联动查询

        // 明细排序：默认按小时从 00 点到 23 点，点表头可换成别的列
        private string _sortColumn = "colHour";
        private bool _sortDescending;

        #endregion

        #region 构造与生命周期

        public TimeStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 8.5f);
            _legendFont = new Font("微软雅黑", 8.5f);
            _valueFont = new Font("微软雅黑", 8f);
            _barFont = new Font("微软雅黑", 8f, FontStyle.Bold);
            _bigFont = new Font("微软雅黑", 13f, FontStyle.Bold);
            _emptyFont = new Font("微软雅黑", 9.5f);
            _gridBoldFont = new Font("微软雅黑", 9f, FontStyle.Bold);

            // 默认看今天（先赋值再挂事件，避免构造期触发查询）
            dtpDate.Value = _date;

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

            dtpDate.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnFilterChanged;
            cboShift.SelectedIndexChanged += OnShiftFilterChanged;

            // 自绘面板：开双缓冲（Panel 的 DoubleBuffered 是 protected，只能反射）并挂绘制/悬停事件
            EnableDoubleBuffer(canvasHour);
            EnableDoubleBuffer(canvasPie);
            EnableDoubleBuffer(canvasShift);

            canvasHour.Paint += CanvasHour_Paint;
            canvasPie.Paint += CanvasPie_Paint;
            canvasShift.Paint += CanvasShift_Paint;

            canvasHour.MouseMove += CanvasHour_MouseMove;
            canvasPie.MouseMove += CanvasPie_MouseMove;
            canvasShift.MouseMove += CanvasShift_MouseMove;

            canvasHour.MouseLeave += Canvas_MouseLeave;
            canvasPie.MouseLeave += Canvas_MouseLeave;
            canvasShift.MouseLeave += Canvas_MouseLeave;

            toolTip1.SetToolTip(dtpDate, "统计日期（白班 08:00-19:59，夜班 20:00-07:59，跨天按自然日切分）");
            toolTip1.SetToolTip(cboDevice, "机台筛选：「全部机台」时各机台同小时时长相加，运行率为设备综合运行率");
            toolTip1.SetToolTip(cboShift, "班次口径：只影响 KPI、环形图、明细着色与汇总；24 小时图保留全部小时");
            toolTip1.SetToolTip(btnDemo, "为所选机台生成当天的演示记录（remark = 演示数据），不会动真实生产记录");
            toolTip1.SetToolTip(btnExport, "把 24 小时明细导出为 CSV（Excel 可直接打开）");
            toolTip1.SetToolTip(btnClearLog, "清空右侧运行日志（不影响文件日志）");
            toolTip1.SetToolTip(canvasHour, "悬停某小时可看运行 / 待机 / 故障分钟、运行率与故障次数");
            toolTip1.SetToolTip(canvasPie, "悬停某段可看该段时长与占比");
            toolTip1.SetToolTip(canvasShift, "悬停某一班可看该班运行率与总计划分钟");
            toolTip1.SetToolTip(gridDetail, "点表头排序：时间 / 班次 / 计划 / 运行 / 待机 / 故障 / 运行率 / 次数 / 主要故障");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装筛选下拉、确认表结构（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildGridColumns();
            LoadDevices();
            EnsureTable();

            AppendLog(string.Format("页面初始化完成：{0} 台机台可选，默认统计 {1:yyyy-MM-dd}",
                _devices.Count, _date));

            LogHelper.Info("时间统计页初始化完成", PageLogCategory);
        }

        /// <summary>每次进入本页：按当前筛选自动查询一次（“加载此页面时加载对应数据”）</summary>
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
            if (_barFont != null) { _barFont.Dispose(); _barFont = null; }
            if (_bigFont != null) { _bigFont.Dispose(); _bigFont = null; }
            if (_emptyFont != null) { _emptyFont.Dispose(); _emptyFont = null; }
            if (_gridBoldFont != null) { _gridBoldFont.Dispose(); _gridBoldFont = null; }
        }

        #endregion

        #region 初始化

        /// <summary>明细列：时间 / 班次 / 计划 / 运行 / 待机 / 故障 / 运行率 / 次数 / 主要故障</summary>
        private void BuildGridColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddColumn("colHour", "时间", 66, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colShift", "班次", 56, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("colPlan", "计划(min)", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colRun", "运行(min)", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colStandby", "待机(min)", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colFault", "故障(min)", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colRate", "运行率", 62, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colCount", "故障/待机(次)", 88, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("colCode", "主要故障", 150, DataGridViewContentAlignment.MiddleLeft);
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

            // 默认选中第一台真实机台：单机台的时长/运行率读起来最直观，
            // 想看整体再切「全部机台」（此时各机台同一小时的时长相加）
            cboDevice.SelectedIndex = cboDevice.Items.Count > 1 ? 1 : 0;

            _suppressEvents = false;
        }

        /// <summary>确认 tb_time_stat_record 可用；缺表时按实体建表（只建缺失的表，不改已有列）</summary>
        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<TimeStatHourRecord>();
                _tableReady = true;

                if (created)
                {
                    string table = FreeSQLHelper.GetTableName(typeof(TimeStatHourRecord));
                    AppendLog("数据库中缺少表 " + table + "，已按实体自动创建", LogLevel.Warn);
                    LogHelper.Warn("时间统计：自动创建表 " + table, LogCategory);
                }

                return true;
            }
            catch (Exception ex)
            {
                AppendLog("检查数据表失败，本次使用内存数据：" + ex.Message, LogLevel.Warn);
                LogHelper.Error(ex, "时间统计：检查 tb_time_stat_record 失败", LogCategory);
                return false;
            }
        }

        #endregion

        #region 筛选事件

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryData();
        }

        /// <summary>刷新：日期回到今天、班次回到全部，再查一次</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            _suppressEvents = true;
            dtpDate.Value = DateTime.Today;
            cboShift.SelectedIndex = 0;
            _suppressEvents = false;

            _shiftFilter = 0;
            AppendLog("已重置筛选：今天、全部班次");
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
            UpdateSortGlyph();
            InvalidateCharts();
            UpdateStatus();

            AppendLog("班次口径切换为：" + Convert.ToString(cboShift.SelectedItem));
        }

        #endregion

        #region 查询

        /// <summary>读数据 → 聚合 → 刷新所有区域</summary>
        private void QueryData()
        {
            DateTime date = dtpDate.Value.Date;
            _date = date;

            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;

            try
            {
                _rows.Clear();
                _fromDatabase = false;
                _dataNote = string.Empty;

                DeviceItem device = cboDevice.SelectedItem as DeviceItem;
                string label = device == null || device.Id <= 0 ? "全部机台" : device.Name;

                if (EnsureTable())
                {
                    LoadFromDatabase(device, date, label);
                }

                // 数据库没给出数据（未初始化 / 表空）→ 走内存预设，保证页面有内容可看
                if (_rows.Count == 0)
                {
                    BuildMemoryPreset(device, date, label);
                }

                ApplyAggregation();
                UpdateKpi();
                BindDetail();
                UpdateSortGlyph();
                InvalidateCharts();
                UpdateStatus();

                AppendLog(string.Format(
                    "查询完成：{0:yyyy-MM-dd} · {1} · 运行 {2} · 待机 {3} · 故障 {4} · 运行率 {5:0.0}% · {6} 个有效小时",
                    date, label,
                    FormatDuration(RunMinutes()), FormatDuration(StandbyMinutes()), FormatDuration(FaultMinutes()),
                    RateTotal() * 100, CountHoursWithData()), LogLevel.Success);

                LogHelper.Info(string.Format(
                    "时间统计查询：{0:yyyy-MM-dd} {1} 运行 {2}min 待机 {3}min 故障 {4}min 运行率 {5:0.0}%（{6}）",
                    date, label, RunMinutes(), StandbyMinutes(), FaultMinutes(), RateTotal() * 100,
                    _fromDatabase ? "数据库" : "内存预设"), LogCategory);
            }
            catch (Exception ex)
            {
                ClearView("查询失败：" + ex.Message);
                AppendLog("查询失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "时间统计查询失败", LogCategory);
            }
            finally
            {
                Cursor = previous;
            }
        }

        /// <summary>从 tb_time_stat_record 读当天记录：先按日期（+机台）过滤，再按小时合并成 24 行</summary>
        private void LoadFromDatabase(DeviceItem device, DateTime date, string label)
        {
            try
            {
                string day = date.ToString("yyyy-MM-dd");

                List<TimeStatHourRecord> list;

                if (device == null || device.Id <= 0)
                {
                    list = FreeSQLHelper.GetList<TimeStatHourRecord>(
                        r => r.RecordDate == day, r => r.HourIndex);
                }
                else
                {
                    string code = device.Code;
                    list = FreeSQLHelper.GetList<TimeStatHourRecord>(
                        r => r.RecordDate == day && r.DeviceCode == code, r => r.HourIndex);
                }

                if (list == null || list.Count == 0)
                {
                    _dataNote = "当天无记录，显示内存演示数据";
                    return;
                }

                _rows.AddRange(MergeToHours(list, label, day));
                _fromDatabase = true;
                _dataNote = string.Format("数据库 tb_time_stat_record（{0} 条）", list.Count);
            }
            catch (Exception ex)
            {
                _dataNote = "数据库读取失败，当前显示内存演示数据";
                AppendLog("读取 tb_time_stat_record 失败：" + ex.Message, LogLevel.Warn);
                LogHelper.Error(ex, "时间统计：读取 tb_time_stat_record 失败", LogCategory);
            }
        }

        /// <summary>
        /// 把原始行按 hour_index 合并成固定 24 行：
        /// 单机台时就是原值搬运；「全部机台」时同小时的分钟数与次数相加，
        /// 计划分钟也相加，运行率自然变成“设备综合运行率”。
        /// </summary>
        private static List<TimeStatHourRecord> MergeToHours(List<TimeStatHourRecord> source, string label, string day)
        {
            TimeStatHourRecord[] slots = new TimeStatHourRecord[HoursPerDay];

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                TimeStatHourRecord slot = new TimeStatHourRecord();
                slot.DeviceCode = label;
                slot.RecordDate = day;
                slot.HourIndex = hour;
                slot.Shift = IsDayShiftHour(hour) ? 0 : 1;
                slots[hour] = slot;
            }

            foreach (TimeStatHourRecord item in source)
            {
                if (item == null) continue;
                if (item.HourIndex < 0 || item.HourIndex >= HoursPerDay) continue;

                TimeStatHourRecord slot = slots[item.HourIndex];

                slot.PlannedMinutes += SafeMinutes(item.PlannedMinutes);
                slot.RunMinutes += SafeMinutes(item.RunMinutes);
                slot.StandbyMinutes += SafeMinutes(item.StandbyMinutes);
                slot.FaultMinutes += SafeMinutes(item.FaultMinutes);
                slot.StandbyCount += item.StandbyCount < 0 ? 0 : item.StandbyCount;
                slot.FaultCount += item.FaultCount < 0 ? 0 : item.FaultCount;

                // 主要故障：取这一小时故障分钟最多的那条
                if (!string.IsNullOrEmpty(item.FaultCode))
                {
                    if (string.IsNullOrEmpty(slot.FaultCode) ||
                        SafeMinutes(item.FaultMinutes) >= SafeMinutes(slot.FaultMinutes))
                    {
                        slot.FaultCode = item.FaultCode;
                    }
                }
            }

            return new List<TimeStatHourRecord>(slots);
        }

        /// <summary>内存预设：按小时生成当天的模拟数据（不写库），固定种子保证同一天每次打开一致</summary>
        private void BuildMemoryPreset(DeviceItem device, DateTime date, string label)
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

            List<TimeStatHourRecord> raw = new List<TimeStatHourRecord>();

            foreach (DeviceItem target in targets)
            {
                raw.AddRange(GenerateDay(target.Code, date));
            }

            _rows.AddRange(MergeToHours(raw, label, date.ToString("yyyy-MM-dd")));

            if (_dataNote.Length == 0)
            {
                _dataNote = FreeSQLHelper.IsInitialized
                    ? "数据库无记录，当前显示内存演示数据"
                    : "数据库未就绪，当前仅内存显示";
            }
        }

        /// <summary>生成某机台某一天的 24 条小时记录（固定种子：同一天每次打开数据一致）</summary>
        private static List<TimeStatHourRecord> GenerateDay(string deviceCode, DateTime date)
        {
            List<TimeStatHourRecord> list = new List<TimeStatHourRecord>(HoursPerDay);

            string code = string.IsNullOrEmpty(deviceCode) ? "WELD-01" : deviceCode;
            string day = date.ToString("yyyy-MM-dd");
            string dayKey = date.ToString("yyyyMMdd");

            // 每天整体波动：周末略低一点，避免每天都是同一张图
            double dayFactor = 0.94 + (StableHash(code + "|TIME|" + day) % 13) / 100.0;
            if (date.DayOfWeek == DayOfWeek.Sunday) dayFactor *= 0.90;
            if (date.DayOfWeek == DayOfWeek.Saturday) dayFactor *= 0.96;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int seed = StableHash(code + "|H|" + dayKey + "|" + hour);

                int planned = 60;

                double runBase = HourRunBase[hour] * dayFactor * (0.94 + (seed % 13) / 100.0);
                if (runBase > 0.97) runBase = 0.97;

                int run = (int)Math.Round(planned * runBase);
                if (run < 0) run = 0;
                if (run > planned) run = planned;

                int rest = planned - run;

                // 停机时间里再按“故障占比”拆成故障 / 待机，保证三者之和 = 计划分钟
                double faultBase = HourFaultBase[hour] * (0.70 + (seed % 70) / 100.0);
                int fault = (int)Math.Round(rest * faultBase);
                if (fault < 0) fault = 0;
                if (fault > rest) fault = rest;

                int standby = rest - fault;

                TimeStatHourRecord row = new TimeStatHourRecord();
                row.DeviceCode = code;
                row.RecordDate = day;
                row.HourIndex = hour;
                row.Shift = IsDayShiftHour(hour) ? 0 : 1;
                row.PlannedMinutes = planned;
                row.RunMinutes = run;
                row.StandbyMinutes = standby;
                row.FaultMinutes = fault;
                row.StandbyCount = standby > 0 ? 1 + seed % 2 : 0;
                row.FaultCount = fault > 0 ? 1 : 0;
                row.FaultCode = fault > 0 ? FaultCodes[seed % FaultCodes.Length] : null;
                row.Remark = null;
                row.CreateTime = date.AddHours(hour).AddMinutes(59).AddSeconds(59).ToString("yyyy-MM-dd HH:mm:ss");

                list.Add(row);
            }

            return list;
        }

        #endregion

        #region 聚合与刷新

        /// <summary>把 24 行聚合成小时数组 + 白/夜班数组（班次用 hour_index 现算）</summary>
        private void ApplyAggregation()
        {
            Array.Clear(_hourRun, 0, HoursPerDay);
            Array.Clear(_hourStandby, 0, HoursPerDay);
            Array.Clear(_hourFault, 0, HoursPerDay);
            Array.Clear(_hourPlanned, 0, HoursPerDay);
            Array.Clear(_hourStandbyCount, 0, HoursPerDay);
            Array.Clear(_hourFaultCount, 0, HoursPerDay);
            Array.Clear(_shiftMinutes, 0, _shiftMinutes.Length);
            Array.Clear(_shiftPlanned, 0, 2);
            Array.Clear(_shiftFaultCount, 0, 2);
            Array.Clear(_shiftStandbyCount, 0, 2);

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourFaultCode[hour] = null;
            }

            foreach (TimeStatHourRecord row in _rows)
            {
                if (row == null) continue;
                if (row.HourIndex < 0 || row.HourIndex >= HoursPerDay) continue;

                int hour = row.HourIndex;

                _hourRun[hour] += SafeMinutes(row.RunMinutes);
                _hourStandby[hour] += SafeMinutes(row.StandbyMinutes);
                _hourFault[hour] += SafeMinutes(row.FaultMinutes);
                _hourPlanned[hour] += SafeMinutes(row.PlannedMinutes);
                _hourStandbyCount[hour] += row.StandbyCount < 0 ? 0 : row.StandbyCount;
                _hourFaultCount[hour] += row.FaultCount < 0 ? 0 : row.FaultCount;

                if (!string.IsNullOrEmpty(row.FaultCode) && string.IsNullOrEmpty(_hourFaultCode[hour]))
                {
                    _hourFaultCode[hour] = row.FaultCode;
                }
            }

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                // 计划分钟缺失时用实际三者之和兜底，避免运行率算出 200%
                if (_hourPlanned[hour] <= 0)
                {
                    _hourPlanned[hour] = _hourRun[hour] + _hourStandby[hour] + _hourFault[hour];
                }

                int shift = IsDayShiftHour(hour) ? 0 : 1;

                _shiftMinutes[shift, IdxRun] += _hourRun[hour];
                _shiftMinutes[shift, IdxStandby] += _hourStandby[hour];
                _shiftMinutes[shift, IdxFault] += _hourFault[hour];
                _shiftPlanned[shift] += _hourPlanned[hour];
                _shiftFaultCount[shift] += _hourFaultCount[hour];
                _shiftStandbyCount[shift] += _hourStandbyCount[hour];
            }
        }

        /// <summary>KPI 卡：运行 / 待机 / 故障 / 运行率 / 次数</summary>
        private void UpdateKpi()
        {
            string scope = _shiftFilter == 0 ? "全部" : (_shiftFilter == 1 ? "白班" : "夜班");

            lblKpiCaption1.Text = "运行时长（" + scope + "）";
            lblKpiCaption2.Text = "待机时长（" + scope + "）";
            lblKpiCaption3.Text = "故障时长（" + scope + "）";
            lblKpiCaption4.Text = "运行率（目标 " + TargetRate.ToString("0") + "%）";
            lblKpiCaption5.Text = "故障次数 / 待机次数";

            lblKpiValue1.Text = FormatDuration(RunMinutes());
            lblKpiValue2.Text = FormatDuration(StandbyMinutes());
            lblKpiValue3.Text = FormatDuration(FaultMinutes());

            double rate = RateTotal();
            lblKpiValue4.Text = string.Format("{0:0.0}%", rate * 100);
            lblKpiValue4.ForeColor = RateColorFor(rate);

            lblKpiValue5.Text = string.Format("{0} / {1}", FaultCount(), StandbyCount());
        }

        /// <summary>明细绑定：按 _sortColumn 排序后逐行写入（不用 DataSource，方便单独着色）</summary>
        private void BindDetail()
        {
            if (gridDetail.Columns.Count == 0) BuildGridColumns();

            gridDetail.Rows.Clear();
            _view.Clear();

            foreach (TimeStatHourRecord row in _rows)
            {
                if (row == null) continue;
                _view.Add(row);
            }

            _view.Sort(new Comparison<TimeStatHourRecord>(CompareByColumn));

            foreach (TimeStatHourRecord row in _view)
            {
                double rate = HourRate(row.HourIndex);
                bool inScope = InShiftScope(row.HourIndex);

                int index = gridDetail.Rows.Add(
                    string.Format("{0:00}:00", row.HourIndex),
                    IsDayShiftHour(row.HourIndex) ? "白班" : "夜班",
                    SafeMinutes(row.PlannedMinutes),
                    SafeMinutes(row.RunMinutes),
                    SafeMinutes(row.StandbyMinutes),
                    SafeMinutes(row.FaultMinutes),
                    string.Format("{0:0.0}%", rate * 100),
                    string.Format("{0} / {1}", row.FaultCount, row.StandbyCount),
                    row.FaultCode ?? string.Empty);

                DataGridViewRow gridRow = gridDetail.Rows[index];

                // 口径外的小时整行灰掉，和图表上的灰柱对应
                if (!inScope)
                {
                    gridRow.DefaultCellStyle.ForeColor = TextFaint;
                }

                DataGridViewCell rateCell = gridRow.Cells["colRate"];
                rateCell.Style.ForeColor = inScope ? RateColorFor(rate) : TextFaint;

                DataGridViewCell faultCell = gridRow.Cells["colFault"];
                if (row.FaultMinutes > 0)
                {
                    faultCell.Style.ForeColor = inScope ? FaultColor : DimFaultColor;
                }
            }

            // 合计行：固定压在明细最下面，用浅底 + 粗体区分（不参与排序，每次绑定重建）
            int totalIndex = gridDetail.Rows.Add(
                "合计",
                _shiftFilter == 0 ? "全部" : (_shiftFilter == 1 ? "白班" : "夜班"),
                PlannedMinutes(),
                RunMinutes(),
                StandbyMinutes(),
                FaultMinutes(),
                string.Format("{0:0.0}%", RateTotal() * 100),
                string.Format("{0} / {1}", FaultCount(), StandbyCount()),
                string.Empty);

            DataGridViewRow totalRow = gridDetail.Rows[totalIndex];
            totalRow.DefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            totalRow.DefaultCellStyle.ForeColor = TextMain;

            if (_gridBoldFont != null) totalRow.DefaultCellStyle.Font = _gridBoldFont;

            totalRow.Cells["colRate"].Style.ForeColor = RateColorFor(RateTotal());

            lblDetailTitle.Text = string.Format("小时明细（{0:yyyy-MM-dd} · {1} 条 · 运行 {2} · 运行率 {3:0.0}%，点表头排序）",
                _date, CountHoursWithData(), FormatDuration(RunMinutes()), RateTotal() * 100);
        }

        /// <summary>状态条：当前筛选 + 时长 + 运行率 + 数据来源</summary>
        private void UpdateStatus()
        {
            DeviceItem device = cboDevice.SelectedItem as DeviceItem;
            string label = device == null || device.Id <= 0 ? "全部机台" : device.Name;

            lblStatus.Text = string.Format(
                "{0:yyyy-MM-dd} · {1} · 运行 {2} · 待机 {3} · 故障 {4} · 运行率 {5:0.0}% · 数据来源：{6}",
                _date, label,
                FormatDuration(RunMinutes()), FormatDuration(StandbyMinutes()), FormatDuration(FaultMinutes()),
                RateTotal() * 100,
                _fromDatabase ? "数据库 tb_time_stat_record" : _dataNote);

            lblHint.Text = string.Format("{0} · 运行率目标 {1:0}% · 悬停小时图看明细",
                Convert.ToString(cboShift.SelectedItem), TargetRate);
        }

        /// <summary>查询失败时把界面清空，避免留着上一次的数据误导人</summary>
        private void ClearView(string message)
        {
            _rows.Clear();
            _view.Clear();

            Array.Clear(_hourRun, 0, HoursPerDay);
            Array.Clear(_hourStandby, 0, HoursPerDay);
            Array.Clear(_hourFault, 0, HoursPerDay);
            Array.Clear(_hourPlanned, 0, HoursPerDay);
            Array.Clear(_hourStandbyCount, 0, HoursPerDay);
            Array.Clear(_hourFaultCount, 0, HoursPerDay);
            Array.Clear(_shiftMinutes, 0, _shiftMinutes.Length);
            Array.Clear(_shiftPlanned, 0, 2);

            gridDetail.Rows.Clear();

            lblKpiValue1.Text = "-";
            lblKpiValue2.Text = "-";
            lblKpiValue3.Text = "-";
            lblKpiValue4.Text = "-";
            lblKpiValue5.Text = "-";
            lblKpiValue4.ForeColor = TextMuted;

            lblDetailTitle.Text = "小时明细（点表头排序）";
            lblStatus.Text = message;

            InvalidateCharts();
        }

        private void InvalidateCharts()
        {
            canvasHour.Invalidate();
            canvasPie.Invalidate();
            canvasShift.Invalidate();
        }

        private int CountHoursWithData()
        {
            int count = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourPlanned[hour] > 0) count++;
            }

            return count;
        }

        #endregion

        #region 明细排序

        private void OnDetailHeaderClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= gridDetail.Columns.Count) return;

            string name = gridDetail.Columns[e.ColumnIndex].Name;

            if (name == _sortColumn)
            {
                _sortDescending = !_sortDescending;
            }
            else
            {
                _sortColumn = name;
                _sortDescending = false;
            }

            BindDetail();
            UpdateSortGlyph();
        }

        private int CompareByColumn(TimeStatHourRecord a, TimeStatHourRecord b)
        {
            int result;

            switch (_sortColumn)
            {
                case "colShift":
                    result = a.Shift.CompareTo(b.Shift);
                    if (result == 0) result = a.HourIndex.CompareTo(b.HourIndex);
                    break;
                case "colPlan":
                    result = SafeMinutes(a.PlannedMinutes).CompareTo(SafeMinutes(b.PlannedMinutes));
                    break;
                case "colRun":
                    result = SafeMinutes(a.RunMinutes).CompareTo(SafeMinutes(b.RunMinutes));
                    break;
                case "colStandby":
                    result = SafeMinutes(a.StandbyMinutes).CompareTo(SafeMinutes(b.StandbyMinutes));
                    break;
                case "colFault":
                    result = SafeMinutes(a.FaultMinutes).CompareTo(SafeMinutes(b.FaultMinutes));
                    break;
                case "colRate":
                    result = HourRate(a.HourIndex).CompareTo(HourRate(b.HourIndex));
                    break;
                case "colCount":
                    result = a.FaultCount.CompareTo(b.FaultCount);
                    if (result == 0) result = a.StandbyCount.CompareTo(b.StandbyCount);
                    break;
                case "colCode":
                    result = string.CompareOrdinal(a.FaultCode ?? string.Empty, b.FaultCode ?? string.Empty);
                    break;
                default:
                    result = a.HourIndex.CompareTo(b.HourIndex);
                    break;
            }

            return _sortDescending ? -result : result;
        }

        private void UpdateSortGlyph()
        {
            foreach (DataGridViewColumn column in gridDetail.Columns)
            {
                if (column.Name == _sortColumn)
                {
                    column.HeaderCell.SortGlyphDirection = _sortDescending
                        ? SortOrder.Descending
                        : SortOrder.Ascending;
                }
                else
                {
                    column.HeaderCell.SortGlyphDirection = SortOrder.None;
                }
            }
        }

        #endregion

        #region 图表一：24 小时时间构成

        private void CanvasHour_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasHour.ClientRectangle;
            if (bounds.Width < 220 || bounds.Height < 110) return;

            g.Clear(Color.White);

            if (_rows.Count == 0)
            {
                DrawEmptyText(g, bounds, "暂无数据，请调整日期或机台后点「查询」");
                return;
            }

            int maxTotal = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int total = _hourRun[hour] + _hourStandby[hour] + _hourFault[hour];
                if (total > maxTotal) maxTotal = total;
            }

            if (maxTotal <= 0)
            {
                DrawEmptyText(g, bounds, "当天没有时长数据");
                return;
            }

            // 纵轴直接取“单小时最大总时长”：每小时的堆叠柱刚好顶到计划线，
            // 这样 85% 目标虚线才会切在“运行段”上沿，读图时能一眼比出高下。
            int scaleMax = Math.Max(4, maxTotal);

            Rectangle plot = GetPlot(bounds, scaleMax, "min");
            if (plot.Width <= 80 || plot.Height <= 40) return;

            _plotHour = plot;
            _slotHour = plot.Width / (float)HoursPerDay;

            DrawValueGrid(g, plot, scaleMax, 4, "min");
            DrawRateAxis(g, plot, 4);

            float barWidth = Math.Max(3f, Math.Min(14f, _slotHour * 0.60f));

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int run = _hourRun[hour];
                int standby = _hourStandby[hour];
                int fault = _hourFault[hour];
                int total = run + standby + fault;

                if (hour == _hoverHour)
                {
                    using (Brush hover = new SolidBrush(Color.FromArgb(16, 51, 112, 255)))
                    {
                        g.FillRectangle(hover, plot.Left + _slotHour * hour, plot.Top, _slotHour, plot.Height);
                    }
                }

                if (total <= 0) continue;

                bool inScope = InShiftScope(hour);

                Color runColor = inScope ? RunColor : DimRunColor;
                Color standbyColor = inScope ? StandbyColor : DimStandbyColor;
                Color faultColor = inScope ? FaultColor : DimFaultColor;

                float left = plot.Left + _slotHour * hour + (_slotHour - barWidth) / 2f;

                int runHeight = (int)Math.Round(plot.Height * run / (double)scaleMax);
                int standbyHeight = (int)Math.Round(plot.Height * standby / (double)scaleMax);
                int faultHeight = (int)Math.Round(plot.Height * fault / (double)scaleMax);

                int y = plot.Bottom - runHeight;

                if (runHeight > 0)
                {
                    using (Brush brush = new SolidBrush(runColor))
                    {
                        FillRoundedBar(g, new RectangleF(left, y, barWidth, runHeight), 2f, brush);
                    }
                }

                y -= standbyHeight;

                if (standbyHeight > 0)
                {
                    using (Brush brush = new SolidBrush(standbyColor))
                    {
                        FillRoundedBar(g, new RectangleF(left, y, barWidth, standbyHeight), 1.5f, brush);
                    }
                }

                y -= faultHeight;

                if (faultHeight > 0)
                {
                    using (Brush brush = new SolidBrush(faultColor))
                    {
                        FillRoundedBar(g, new RectangleF(left, y, barWidth, faultHeight), 1.5f, brush);
                    }
                }
            }

            // 运行率折线（右轴 0~100%），只连口径内的相邻小时，避免灰段间连线造假
            using (Pen pen = new Pen(RateColor, 1.6f))
            using (Brush dot = new SolidBrush(RateColor))
            {
                for (int hour = 1; hour < HoursPerDay; hour++)
                {
                    int previous = hour - 1;

                    if (!InShiftScope(previous) || !InShiftScope(hour)) continue;
                    if (!HasHourData(previous) || !HasHourData(hour)) continue;

                    float x1 = plot.Left + _slotHour * (previous + 0.5f);
                    float x2 = plot.Left + _slotHour * (hour + 0.5f);

                    float y1 = plot.Bottom - (float)(plot.Height * HourRate(previous));
                    float y2 = plot.Bottom - (float)(plot.Height * HourRate(hour));

                    g.DrawLine(pen, x1, y1, x2, y2);
                }

                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    if (!InShiftScope(hour) || !HasHourData(hour)) continue;

                    float x = plot.Left + _slotHour * (hour + 0.5f);
                    float y = plot.Bottom - (float)(plot.Height * HourRate(hour));

                    g.FillEllipse(dot, x - 2.2f, y - 2.2f, 4.4f, 4.4f);
                }
            }

            // 目标线画在柱子和折线之上，否则 85% 这条线会被高柱完全盖住
            DrawTargetLine(g, plot, TargetRate / 100.0, scaleMax);

            // 横轴：每 2 小时一个标签（00 / 02 / … / 22）
            for (int hour = 0; hour < HoursPerDay; hour += 2)
            {
                TextRenderer.DrawText(g, hour.ToString("00"), _axisFont,
                    new Rectangle((int)(plot.Left + _slotHour * hour) - 8, plot.Bottom + 2,
                        (int)(_slotHour * 2) + 16, 16),
                    TextFaint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry("运行", RunColor),
                new LegendEntry("待机", StandbyColor),
                new LegendEntry("故障", FaultColor),
                new LegendEntry("运行率", RateColor)
            });

            if (_hoverHour >= 0)
            {
                DrawHourTip(g, bounds, _hoverHour);
            }
        }

        /// <summary>小时悬停信息：分钟构成 + 运行率 + 次数 + 主要故障</summary>
        private void DrawHourTip(Graphics g, Rectangle bounds, int hour)
        {
            int run = _hourRun[hour];
            int standby = _hourStandby[hour];
            int fault = _hourFault[hour];

            string faultText = _hourFaultCode[hour];

            string[] lines = new string[]
            {
                string.Format("{0:00}:00-{0:00}:59 · {1}", hour, IsDayShiftHour(hour) ? "白班" : "夜班"),
                string.Format("运行 {0}min · 待机 {1}min · 故障 {2}min", run, standby, fault),
                string.Format("运行率 {0:0.0}% · 计划 {1}min", HourRate(hour) * 100, _hourPlanned[hour]),
                string.Format("故障 {0} 次 / 待机 {1} 次", _hourFaultCount[hour], _hourStandbyCount[hour]),
                string.IsNullOrEmpty(faultText) ? "无故障记录" : faultText
            };

            // 提示框只允许落在绘图区内：右侧运行率刻度、横轴小时号都不能被盖住
            Rectangle limit = _plotHour.Width > 0
                ? new Rectangle(bounds.Left, bounds.Top,
                    Math.Max(80, _plotHour.Right - bounds.Left - 2), bounds.Height)
                : bounds;

            DrawHoverTip(g, limit, lines, _hoverPoint);
        }

        private bool HasHourData(int hour)
        {
            return hour >= 0 && hour < HoursPerDay && _hourPlanned[hour] > 0;
        }

        /// <summary>某小时运行率（0~1），计划分钟为 0 时算 0</summary>
        private double HourRate(int hour)
        {
            if (hour < 0 || hour >= HoursPerDay) return 0;
            if (_hourPlanned[hour] <= 0) return 0;

            double value = _hourRun[hour] / (double)_hourPlanned[hour];
            if (value < 0) return 0;
            if (value > 1) return 1;

            return value;
        }

        #endregion

        #region 图表二：时长占比环形图

        private void CanvasPie_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasPie.ClientRectangle;
            if (bounds.Width < 180 || bounds.Height < 120) return;

            g.Clear(Color.White);

            int run = RunMinutes();
            int standby = StandbyMinutes();
            int fault = FaultMinutes();
            int total = run + standby + fault;

            if (total <= 0)
            {
                DrawEmptyText(g, bounds, "暂无时长数据");
                return;
            }

            int legendWidth = 112;
            int areaWidth = bounds.Width - legendWidth;
            int size = Math.Min(areaWidth, bounds.Height) - 14;

            if (size < 70)
            {
                // 面板太窄时先保证圆环，图例省略（KPI 卡上还有同样口径的数字）
                legendWidth = 0;
                areaWidth = bounds.Width;
                size = Math.Min(areaWidth, bounds.Height) - 10;
            }

            if (size < 60) return;

            int cx = areaWidth / 2;
            int cy = bounds.Height / 2;

            _pieSize = size;
            _pieSquare = new Rectangle(cx - size / 2, cy - size / 2, size, size);
            _pieThickness = Math.Max(10, (int)Math.Round(size * 0.22));

            int[] values = { run, standby, fault };
            Color[] colors = { RunColor, StandbyColor, FaultColor };

            Rectangle arcBox = new Rectangle(
                _pieSquare.Left + _pieThickness / 2,
                _pieSquare.Top + _pieThickness / 2,
                _pieSquare.Width - _pieThickness,
                _pieSquare.Height - _pieThickness);

            float gap = 1.2f;
            float start = -90f;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] <= 0) continue;

                float sweep = 360f * values[i] / total;
                float drawSweep = sweep - gap;
                if (drawSweep <= 0.5f) drawSweep = sweep;

                bool hover = i == _hoverSlice;
                int width = hover ? _pieThickness + 5 : _pieThickness;

                using (Pen pen = new Pen(colors[i], width))
                {
                    pen.StartCap = LineCap.Flat;
                    pen.EndCap = LineCap.Flat;
                    g.DrawArc(pen, arcBox, start + gap / 2f, drawSweep);
                }

                start += sweep;
            }

            // 圆心：运行率（悬停某段时改成该段的占比，避免“看着变了又不说明”）
            string mainText;
            string subText;

            if (_hoverSlice >= 0 && _hoverSlice < values.Length)
            {
                mainText = string.Format("{0:0.0}%", values[_hoverSlice] * 100.0 / total);
                subText = _hoverSlice == IdxRun ? "运行占比" : (_hoverSlice == IdxStandby ? "待机占比" : "故障占比");
            }
            else
            {
                mainText = string.Format("{0:0.0}%", RateTotal() * 100);
                subText = "运行率";
            }

            Font bigFont = _bigFont ?? Font;

            TextRenderer.DrawText(g, mainText, bigFont,
                new Rectangle(_pieSquare.Left, cy - 20, _pieSquare.Width, 24),
                TextMain, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(g, subText, _axisFont,
                new Rectangle(_pieSquare.Left, cy + 4, _pieSquare.Width, 16),
                TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (legendWidth <= 0) return;

            int legendX = areaWidth + 6;
            int legendY = 12;

            string[] names = { "运行", "待机", "故障" };

            for (int i = 0; i < values.Length; i++)
            {
                Color color = colors[i];
                bool active = _hoverSlice < 0 || _hoverSlice == i;

                using (Brush swatch = new SolidBrush(active ? color : Color.FromArgb(150, color)))
                {
                    g.FillRectangle(swatch, legendX, legendY + 3, 9, 9);
                }

                TextRenderer.DrawText(g, names[i], _axisFont,
                    new Rectangle(legendX + 13, legendY, legendWidth - 16, 16),
                    active ? TextMain : TextFaint, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g,
                    string.Format("{0} min · {1:0.0}%", values[i], values[i] * 100.0 / total),
                    _valueFont,
                    new Rectangle(legendX + 13, legendY + 15, legendWidth - 16, 15),
                    TextMuted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                legendY += 34;
            }

            if (_hoverSlice >= 0 && _hoverSlice < values.Length)
            {
                TextRenderer.DrawText(g, string.Format("共 {0} min", total), _valueFont,
                    new Rectangle(legendX, legendY + 2, legendWidth - 6, 16),
                    TextFaint, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        #endregion

        #region 图表三：白班 / 夜班对比

        private void CanvasShift_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasShift.ClientRectangle;
            if (bounds.Width < 240 || bounds.Height < 120) return;

            g.Clear(Color.White);

            int grandTotal = _shiftMinutes[0, IdxRun] + _shiftMinutes[0, IdxStandby] + _shiftMinutes[0, IdxFault]
                           + _shiftMinutes[1, IdxRun] + _shiftMinutes[1, IdxStandby] + _shiftMinutes[1, IdxFault];

            if (grandTotal <= 0)
            {
                DrawEmptyText(g, bounds, "暂无白班 / 夜班数据");
                return;
            }

            int labelWidth = 44;
            int rateWidth = 60;
            int barLeft = labelWidth + 6;
            int barRight = bounds.Width - rateWidth - 8;

            if (barRight - barLeft < 80) return;

            int top = 24;
            int bottom = bounds.Height - 22;
            int rowHeight = (bottom - top) / 2;

            if (rowHeight < 40) return;

            int barHeight = 22;

            for (int shift = 0; shift < 2; shift++)
            {
                Rectangle rowBounds = new Rectangle(0, top + shift * rowHeight, bounds.Width, rowHeight);
                _shiftRows[shift] = rowBounds;

                int barY = rowBounds.Top + (rowHeight - barHeight) / 2 - 8;

                bool inScope = _shiftFilter == 0 ||
                               (_shiftFilter == 1 && shift == 0) ||
                               (_shiftFilter == 2 && shift == 1);

                if (shift == _hoverShift)
                {
                    using (Brush hover = new SolidBrush(Color.FromArgb(246, 248, 252)))
                    {
                        g.FillRectangle(hover, rowBounds);
                    }
                }

                // 班次名（和横条垂直居中）
                TextRenderer.DrawText(g, shift == 0 ? "白班" : "夜班", _axisFont,
                    new Rectangle(0, barY, labelWidth, barHeight),
                    inScope ? TextMain : TextFaint,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

                int total = _shiftMinutes[shift, IdxRun] + _shiftMinutes[shift, IdxStandby] + _shiftMinutes[shift, IdxFault];

                if (total <= 0)
                {
                    using (Brush empty = new SolidBrush(Color.FromArgb(240, 242, 246)))
                    using (Pen border = new Pen(AxisColor))
                    {
                        Rectangle bar = new Rectangle(barLeft, barY, barRight - barLeft, barHeight);
                        g.FillRectangle(empty, bar);
                        g.DrawRectangle(border, bar);
                    }

                    TextRenderer.DrawText(g, "无数据", _valueFont,
                        new Rectangle(barLeft, barY, barRight - barLeft, barHeight),
                        TextFaint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    continue;
                }

                int[] values = { _shiftMinutes[shift, IdxRun], _shiftMinutes[shift, IdxStandby], _shiftMinutes[shift, IdxFault] };

                Color[] colors = inScope
                    ? new[] { RunColor, StandbyColor, FaultColor }
                    : new[] { DimRunColor, DimStandbyColor, DimFaultColor };

                float x = barLeft;
                float width = barRight - barLeft;

                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] <= 0) continue;

                    float segment = width * values[i] / total;

                    if (segment <= 0.5f)
                    {
                        x += segment;
                        continue;
                    }

                    using (Brush brush = new SolidBrush(colors[i]))
                    {
                        FillRoundedBar(g, new RectangleF(x + 0.5f, barY, Math.Max(1f, segment - 1f), barHeight), 3f, brush);
                    }

                    // 段内写分钟数：太窄就不写，避免糊在一起
                    if (segment >= 38)
                    {
                        TextRenderer.DrawText(g, values[i].ToString(), _barFont,
                            new Rectangle((int)x, barY, (int)segment, barHeight),
                            Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }

                    x += segment;
                }

                // 右侧运行率
                double rate = _shiftPlanned[shift] > 0
                    ? _shiftMinutes[shift, IdxRun] / (double)_shiftPlanned[shift]
                    : 0;

                if (rate < 0) rate = 0;
                if (rate > 1) rate = 1;

                TextRenderer.DrawText(g, string.Format("{0:0.0}%", rate * 100), _barFont,
                    new Rectangle(barRight + 8, barY, rateWidth - 8, barHeight),
                    inScope ? RateColorFor(rate) : TextFaint,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                // 横条下方：该班计划总分钟
                TextRenderer.DrawText(g, string.Format("共 {0} min", _shiftPlanned[shift]), _valueFont,
                    new Rectangle(barLeft + 1, barY + barHeight + 1, 160, 15),
                    TextFaint, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry("运行", RunColor),
                new LegendEntry("待机", StandbyColor),
                new LegendEntry("故障", FaultColor)
            });

            TextRenderer.DrawText(g, "条内数字为分钟，右侧为运行率（运行 ÷ 计划）", _valueFont,
                new Rectangle(2, bounds.Height - 19, bounds.Width - 4, 16),
                TextFaint, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (_hoverShift >= 0 && _hoverShift < 2)
            {
                int shift = _hoverShift;
                int total = _shiftMinutes[shift, IdxRun] + _shiftMinutes[shift, IdxStandby] + _shiftMinutes[shift, IdxFault];
                double rate = _shiftPlanned[shift] > 0
                    ? _shiftMinutes[shift, IdxRun] / (double)_shiftPlanned[shift]
                    : 0;

                string[] lines = new string[]
                {
                    string.Format("{0} · 计划 {1}min", shift == 0 ? "白班 08:00-19:59" : "夜班 20:00-07:59", _shiftPlanned[shift]),
                    string.Format("运行 {0}min · 待机 {1}min · 故障 {2}min",
                        _shiftMinutes[shift, IdxRun], _shiftMinutes[shift, IdxStandby], _shiftMinutes[shift, IdxFault]),
                    string.Format("运行率 {0:0.0}% · 故障 {1} 次 / 待机 {2} 次",
                        rate * 100, _shiftFaultCount[shift], _shiftStandbyCount[shift]),
                    string.Format("占比：运行 {0:0.0}% · 待机 {1:0.0}% · 故障 {2:0.0}%",
                        total <= 0 ? 0 : _shiftMinutes[shift, IdxRun] * 100.0 / total,
                        total <= 0 ? 0 : _shiftMinutes[shift, IdxStandby] * 100.0 / total,
                        total <= 0 ? 0 : _shiftMinutes[shift, IdxFault] * 100.0 / total)
                };

                // 右侧要给“运行率 xx%”留位，提示框不要压到它
                Rectangle limit = new Rectangle(bounds.Left, bounds.Top,
                    Math.Max(80, bounds.Width - 66), bounds.Height);

                DrawHoverTip(g, limit, lines, _hoverPoint);
            }
        }

        #endregion

        #region 悬停

        private void CanvasHour_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverPoint = e.Location;

            int hour = -1;

            if (_plotHour.Width > 0 && _plotHour.Contains(e.Location) && _slotHour > 0)
            {
                hour = (int)((e.X - _plotHour.Left) / _slotHour);
            }

            if (hour < 0 || hour >= HoursPerDay) hour = -1;

            if (hour != _hoverHour)
            {
                _hoverHour = hour;
                canvasHour.Invalidate();
            }
        }

        private void CanvasShift_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverPoint = e.Location;

            int shift = -1;

            for (int i = 0; i < _shiftRows.Length; i++)
            {
                if (_shiftRows[i].Height > 0 && _shiftRows[i].Contains(e.Location))
                {
                    shift = i;
                    break;
                }
            }

            if (shift != _hoverShift)
            {
                _hoverShift = shift;
                canvasShift.Invalidate();
            }
        }

        private void CanvasPie_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverPoint = e.Location;

            int slice = -1;

            if (_pieSize > 0)
            {
                int cx = _pieSquare.Left + _pieSquare.Width / 2;
                int cy = _pieSquare.Top + _pieSquare.Height / 2;

                double dx = e.X - cx;
                double dy = e.Y - cy;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                double outer = _pieSize / 2.0 + 3;
                double inner = outer - _pieThickness - 6;

                if (distance <= outer && distance >= inner)
                {
                    int[] values = { RunMinutes(), StandbyMinutes(), FaultMinutes() };
                    int total = values[IdxRun] + values[IdxStandby] + values[IdxFault];

                    if (total > 0)
                    {
                        // 起点在 12 点方向（-90°），和绘制顺序保持一致
                        double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                        double fromStart = (angle + 90 + 360) % 360;

                        double accumulated = 0;

                        for (int i = 0; i < values.Length; i++)
                        {
                            double sweep = 360.0 * values[i] / total;

                            if (fromStart >= accumulated && fromStart < accumulated + sweep)
                            {
                                if (values[i] > 0) slice = i;
                                break;
                            }

                            accumulated += sweep;
                        }
                    }
                }
            }

            if (slice != _hoverSlice)
            {
                _hoverSlice = slice;
                canvasPie.Invalidate();
            }
        }

        private void Canvas_MouseLeave(object sender, EventArgs e)
        {
            bool changed = false;

            if (_hoverHour != -1) { _hoverHour = -1; changed = true; }
            if (_hoverShift != -1) { _hoverShift = -1; changed = true; }
            if (_hoverSlice != -1) { _hoverSlice = -1; changed = true; }

            if (changed) InvalidateCharts();
        }

        /// <summary>跟随鼠标的信息卡（白底细边框 + 淡阴影，靠近右/下边界时自动回折）</summary>
        private void DrawHoverTip(Graphics g, Rectangle bounds, string[] lines, Point anchor)
        {
            if (lines == null || lines.Length == 0) return;

            Font font = _valueFont ?? Font;

            int textWidth = 0;
            foreach (string line in lines)
            {
                int width = TextRenderer.MeasureText(line, font).Width;
                if (width > textWidth) textWidth = width;
            }

            int boxWidth = Math.Min(textWidth + 18, Math.Max(60, bounds.Width - 6));
            int boxHeight = lines.Length * 16 + 10;

            int x = anchor.X + 14;
            if (x + boxWidth > bounds.Right - 2) x = bounds.Right - 2 - boxWidth;
            if (x < 2) x = 2;

            int y = anchor.Y - boxHeight - 12;
            if (y < 2) y = anchor.Y + 18;
            if (y + boxHeight > bounds.Bottom - 2) y = bounds.Bottom - 2 - boxHeight;
            if (y < 2) y = 2;

            Rectangle box = new Rectangle(x, y, boxWidth, boxHeight);

            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
            {
                g.FillRectangle(shadow, new Rectangle(box.X + 1, box.Y + 2, box.Width, box.Height));
            }

            using (SolidBrush back = new SolidBrush(Color.FromArgb(253, 254, 255)))
            {
                g.FillRectangle(back, box);
            }

            using (Pen border = new Pen(Color.FromArgb(212, 216, 222)))
            {
                g.DrawRectangle(border, box);
            }

            int textY = box.Top + 5;

            foreach (string line in lines)
            {
                TextRenderer.DrawText(g, line, font,
                    new Rectangle(box.Left + 9, textY, box.Width - 14, 16),
                    TextMain, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                textY += 16;
            }
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：有库写库（先删该机台当天的旧演示行），无库只做内存预设</summary>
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
                DateTime date = dtpDate.Value.Date;
                string day = date.ToString("yyyy-MM-dd");
                string code = device.Code;

                List<TimeStatHourRecord> demo = GenerateDay(code, date);

                foreach (TimeStatHourRecord row in demo)
                {
                    row.Remark = DemoRemark;
                }

                bool written = false;

                if (EnsureTable())
                {
                    // 只统计真实记录（remark 为空或不是演示标记），提醒用户会叠加
                    long real = FreeSQLHelper.Count<TimeStatHourRecord>(
                        r => r.RecordDate == day && r.DeviceCode == code &&
                             (r.Remark == null || r.Remark != DemoRemark));

                    if (real > 0)
                    {
                        DialogResult answer = MessageBox.Show(this,
                            string.Format("该机台 {0:yyyy-MM-dd} 已有 {1} 条正式记录，再写入演示数据会和正式数据叠加。\r\n\r\n仍要继续吗？",
                                date, real),
                            "生成演示数据", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (answer != DialogResult.Yes) return;
                    }

                    int removed = FreeSQLHelper.Delete<TimeStatHourRecord>(
                        r => r.RecordDate == day && r.DeviceCode == code && r.Remark == DemoRemark);

                    int inserted = FreeSQLHelper.InsertBatch(demo);
                    written = true;

                    AppendLog(string.Format("生成演示数据：{0} · {1:yyyy-MM-dd}，清理旧演示 {2} 条，写入 {3} 条",
                        device.Name, date, removed, inserted), LogLevel.Success);
                }
                else
                {
                    AppendLog(string.Format("数据库不可用，演示数据只放在内存：{0} · {1:yyyy-MM-dd} · 24 条",
                        device.Name, date), LogLevel.Warn);
                }

                QueryData();

                if (written)
                {
                    AppendLog("演示数据已写入 " + FreeSQLHelper.GetTableName(typeof(TimeStatHourRecord)) +
                              "（remark = 演示数据）");
                }
            }
            catch (Exception ex)
            {
                AppendLog("生成演示数据失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "时间统计：生成演示数据失败", LogCategory);

                MessageBox.Show(this, "生成演示数据失败：\r\n" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = previous;
            }
        }

        /// <summary>导出当前明细（24 小时 + 合计 + 口径说明）为 CSV</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "导出时间统计";
            dialog.Filter = "CSV 文件(*.csv)|*.csv";
            dialog.FileName = string.Format("时间统计_{0:yyyyMMdd}.csv", _date);

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                DeviceItem device = cboDevice.SelectedItem as DeviceItem;

                StringBuilder builder = new StringBuilder();
                builder.AppendLine("时间,班次,计划(min),运行(min),待机(min),故障(min),运行率(%),故障次数,待机次数,主要故障,备注");

                foreach (TimeStatHourRecord row in _view)
                {
                    builder.AppendFormat("{0:00}:00,{1},{2},{3},{4},{5},{6:0.0},{7},{8},{9},{10}\r\n",
                        row.HourIndex,
                        IsDayShiftHour(row.HourIndex) ? "白班" : "夜班",
                        SafeMinutes(row.PlannedMinutes),
                        SafeMinutes(row.RunMinutes),
                        SafeMinutes(row.StandbyMinutes),
                        SafeMinutes(row.FaultMinutes),
                        HourRate(row.HourIndex) * 100,
                        row.FaultCount, row.StandbyCount,
                        Csv(row.FaultCode), Csv(row.Remark));
                }

                builder.AppendLine();
                builder.AppendFormat("合计（{0}）,,,,{1},{2},{3},{4:0.0},{5},{6},,\r\n",
                    Convert.ToString(cboShift.SelectedItem),
                    RunMinutes(), StandbyMinutes(), FaultMinutes(), RateTotal() * 100,
                    FaultCount(), StandbyCount());

                builder.AppendLine();
                builder.AppendFormat("统计日期,{0:yyyy-MM-dd}\r\n", _date);
                builder.AppendFormat("机台,{0}\r\n", device == null || device.Id <= 0 ? "全部机台" : device.Name);
                builder.AppendFormat("班次口径,{0}\r\n", Convert.ToString(cboShift.SelectedItem));
                builder.AppendFormat("运行率目标,{0}%\r\n", TargetRate.ToString("0"));
                builder.AppendFormat("数据来源,{0}\r\n", _fromDatabase ? "tb_time_stat_record" : _dataNote);
                builder.AppendFormat("导出时间,{0:yyyy-MM-dd HH:mm:ss}\r\n", DateTime.Now);

                File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                AppendLog("已导出 CSV：" + dialog.FileName, LogLevel.Success);
                LogHelper.Info("时间统计导出 CSV：" + dialog.FileName, LogCategory);
            }
            catch (Exception ex)
            {
                AppendLog("导出失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "时间统计：导出 CSV 失败", LogCategory);

                MessageBox.Show(this, "导出失败：\r\n" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>CSV 字段转义：逗号、引号、换行都包一层双引号</summary>
        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            if (value.IndexOf(',') < 0 && value.IndexOf('"') < 0 &&
                value.IndexOf('\r') < 0 && value.IndexOf('\n') < 0)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region 通用绘制

        /// <summary>绘图区：左边距按刻度文字宽度算（"80min" 这种不能被裁掉），右侧给运行率轴留位</summary>
        private Rectangle GetPlot(Rectangle bounds, int maxValue, string unit)
        {
            int labelWidth = TextRenderer.MeasureText(maxValue.ToString("N0") + unit, _axisFont ?? Font).Width;
            int left = Math.Max(30, labelWidth + 10);

            return new Rectangle(left, ChartTop,
                bounds.Width - left - ChartRight,
                bounds.Height - ChartTop - ChartBottom);
        }

        /// <summary>数值网格 + 左侧刻度（分钟）</summary>
        private void DrawValueGrid(Graphics g, Rectangle plot, int maxValue, int divisions, string unit)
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

                TextRenderer.DrawText(g, value.ToString("N0") + unit, _axisFont,
                    new Rectangle(0, y - 9, plot.Left - 5, 18),
                    TextMuted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>右轴运行率刻度（0~100%，只画文字，网格复用左轴）</summary>
        private void DrawRateAxis(Graphics g, Rectangle plot, int divisions)
        {
            if (divisions <= 0) divisions = 4;

            for (int i = 0; i <= divisions; i++)
            {
                int percent = 100 - 100 * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, percent.ToString() + "%", _axisFont,
                    new Rectangle(plot.Right + 4, y - 9, ChartRight - 6, 18),
                    RateColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>运行率目标线（虚线 + 带底色的文字，保证压在柱子上也看得清）</summary>
        private void DrawTargetLine(Graphics g, Rectangle plot, double target, int scaleMax)
        {
            if (target <= 0 || target >= 1) return;

            int y = plot.Bottom - (int)Math.Round(plot.Height * target);

            // 85% 这条线正好落在“运行段/待机段”的交界处，纯色虚线会被橙色待机段吃掉，
            // 所以先用白色粗虚线打底，再叠一条深橙色细虚线，压在柱子也看得清。
            using (Pen halo = new Pen(Color.FromArgb(212, 255, 255, 255), 3f))
            using (Pen pen = new Pen(Color.FromArgb(232, 146, 64, 14), 1.4f))
            {
                halo.DashStyle = DashStyle.Dash;
                halo.DashPattern = new float[] { 3f, 2f };
                pen.DashStyle = DashStyle.Dash;
                pen.DashPattern = new float[] { 3f, 2f };

                g.DrawLine(halo, plot.Left, y, plot.Right, y);
                g.DrawLine(pen, plot.Left, y, plot.Right, y);
            }

            // 纵轴满量程就是“每小时计划分钟”，所以 85% 这条线同时也等于“本小时最少要跑到 51min”，
            // 把它写进文字里，看柱子的高度就能直接读成分钟数
            string text = string.Format("目标 {0:0}% · {1}min", TargetRate, Math.Round(target * scaleMax));
            int width = TextRenderer.MeasureText(text, _axisFont).Width;

            // 文字放绘图区上方的留白里（图例靠右，左边这块是空的），压不到柱子上
            TextRenderer.DrawText(g, text, _axisFont,
                new Rectangle(plot.Left + 2, 4, width + 6, 16),
                Color.FromArgb(200, 120, 0), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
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

            int x = bounds.Right - 8 - totalWidth;
            int y = 4;

            foreach (LegendEntry entry in entries)
            {
                using (Brush brush = new SolidBrush(entry.Color))
                {
                    g.FillRectangle(brush, x, y + 4, swatch, swatch);
                }

                int width = TextRenderer.MeasureText(entry.Text, font).Width;

                TextRenderer.DrawText(g, entry.Text, font,
                    new Rectangle(x + swatch + 4, y, width + 2, 18),
                    TextMain, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                x += swatch + 4 + width + gap;
            }
        }

        /// <summary>柱体/条体小圆角</summary>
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
                case LogLevel.Success: color = SuccessColor; break;
                case LogLevel.Warn: color = WarnColor; break;
                case LogLevel.Error: color = ErrorColor; break;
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

        #region 计算与工具方法

        /// <summary>当前班次口径下的运行分钟</summary>
        private int RunMinutes()
        {
            int sum = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (InShiftScope(hour)) sum += _hourRun[hour];
            }

            return sum;
        }

        /// <summary>当前班次口径下的待机分钟</summary>
        private int StandbyMinutes()
        {
            int sum = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (InShiftScope(hour)) sum += _hourStandby[hour];
            }

            return sum;
        }

        /// <summary>当前班次口径下的故障分钟</summary>
        private int FaultMinutes()
        {
            int sum = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (InShiftScope(hour)) sum += _hourFault[hour];
            }

            return sum;
        }

        /// <summary>当前班次口径下的计划分钟</summary>
        private int PlannedMinutes()
        {
            int sum = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (InShiftScope(hour)) sum += _hourPlanned[hour];
            }

            return sum;
        }

        private int FaultCount()
        {
            int sum = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (InShiftScope(hour)) sum += _hourFaultCount[hour];
            }

            return sum;
        }

        private int StandbyCount()
        {
            int sum = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (InShiftScope(hour)) sum += _hourStandbyCount[hour];
            }

            return sum;
        }

        /// <summary>当前口径总体运行率（0~1）</summary>
        private double RateTotal()
        {
            int planned = PlannedMinutes();
            if (planned <= 0) return 0;

            double value = RunMinutes() / (double)planned;
            if (value < 0) return 0;
            if (value > 1) return 1;

            return value;
        }

        /// <summary>运行率配色：达标绿、接近橙、偏低红</summary>
        private static Color RateColorFor(double rate)
        {
            if (rate >= TargetRate / 100.0) return Color.FromArgb(22, 163, 74);
            if (rate >= 0.70) return Color.FromArgb(217, 119, 6);
            return Color.FromArgb(225, 77, 67);
        }

        /// <summary>分钟数转 "18h 7m" 这种口语格式（KPI 卡与状态条用）</summary>
        private static string FormatDuration(int minutes)
        {
            if (minutes <= 0) return "0m";

            int hours = minutes / 60;
            int rest = minutes % 60;

            if (hours == 0) return rest + "m";
            if (rest == 0) return hours + "h";

            return hours + "h " + rest + "m";
        }

        /// <summary>分钟数防负（脏数据写进库里时不能让图表翻过来）</summary>
        private static int SafeMinutes(int value)
        {
            return value < 0 ? 0 : value;
        }

        /// <summary>小时是否属于白班（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= DayShiftStartHour && hour <= DayShiftEndHour;
        }

        /// <summary>当前班次口径下，这个小时是否参与汇总与上色</summary>
        private bool InShiftScope(int hour)
        {
            if (_shiftFilter == 0) return true;
            return _shiftFilter == 1 ? IsDayShiftHour(hour) : !IsDayShiftHour(hour);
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
