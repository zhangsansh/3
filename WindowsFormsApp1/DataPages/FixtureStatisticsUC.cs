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
    /// 治具统计（数据统计页的“治具统计”按钮）：
    /// 治具使用次数、寿命余量与维修记录，按小时显示，白班 / 夜班分色对比。
    ///
    /// 数据落库（两张表，进页面自动补齐缺失的表）：
    ///   1）Entity.FixtureHourRecord → tb_fixture_hour_record：
    ///      一台设备的每套治具一天 24 行，记本小时使用次数、寿命上限、
    ///      截止本小时的累计使用次数、是否维修与停机分钟；
    ///   2）Entity.FixtureRepairRecord → tb_fixture_repair_record：
    ///      一次维修一行，记时间、类型、停机分钟、费用与备注。
    ///   「机台 + 日期」没有数据时生成一套预设数据写进两张表，之后页面读的就是库里的记录，
    ///   所以演示、联调、以后接真实采集都走同一套查询。
    ///
    /// 页面构成（控件都在 FixtureStatisticsUC.Designer.cs 里声明）：
    ///   1）筛选条：统计日期 / 机台 / 治具 / 班次 + 查询、刷新、生成演示数据、导出 CSV；
    ///   2）KPI：当日使用次数、累计消耗 / 寿命上限、寿命余量、维修次数 / 停机、预计可用天数；
    ///   3）图表：每小时使用次数（柱状图）、每小时使用次数与寿命余量（双轴折线图）、
    ///      各治具使用占比（饼图）；
    ///   4）明细：左侧 24 小时明细 + 右侧维修记录；
    ///   5）状态条：统计口径与数据来源。
    ///
    /// 口径：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59（统计日期按自然日切分）；
    ///   - 寿命余量 = (寿命上限 - 累计使用) / 寿命上限，页面现算，不落库，
    ///     这样以后调整寿命上限不用回写历史；
    ///   - 班次筛选只改 KPI / 明细 / 饼图口径，柱状图与折线图保留 24 小时对比，
    ///     非当前班次的柱子与数据点画成灰色。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class FixtureStatisticsUC : SubPageBase
    {
        #region 常量

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\Fixture）</summary>
        private const string LogCategory = "Fixture";

        /// <summary>一天 24 个小时</summary>
        private const int HoursPerDay = 24;

        /// <summary>白班起始小时（含）</summary>
        private const int DayShiftStartHour = 8;

        /// <summary>白班结束小时（含）</summary>
        private const int DayShiftEndHour = 19;

        /// <summary>班次筛选：全部</summary>
        private const int ShiftAll = 0;

        /// <summary>班次筛选：白班</summary>
        private const int ShiftDay = 1;

        /// <summary>班次筛选：夜班</summary>
        private const int ShiftNight = 2;

        /// <summary>寿命余量低于该百分比视为“待更换”</summary>
        private const double LifeWarnPercent = 10.0;

        // 图表边距（绘制与鼠标命中判定共用）
        private const int ChartLeft = 46;
        private const int ChartRight = 12;
        private const int ChartTop = 26;
        private const int ChartBottom = 22;

        // 配色
        private static readonly Color DayColor = Color.FromArgb(51, 112, 255);
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);
        private static readonly Color DimColor = Color.FromArgb(226, 229, 235);
        private static readonly Color UseColor = Color.FromArgb(51, 112, 255);
        private static readonly Color LifeColor = Color.FromArgb(245, 158, 11);
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);

        /// <summary>饼图配色（按治具编码排序后依次取色，保证同一治具每天颜色一致）</summary>
        private static readonly Color[] Palette =
        {
            Color.FromArgb(51, 112, 255),
            Color.FromArgb(13, 148, 136),
            Color.FromArgb(245, 158, 11),
            Color.FromArgb(139, 92, 246),
            Color.FromArgb(236, 72, 153),
            Color.FromArgb(132, 204, 22)
        };

        /// <summary>24 小时节拍系数：早班爬坡、上下午高峰、午休与交接班掉量、夜班偏低</summary>
        private static readonly double[] HourFactors =
        {
            0.35, 0.30, 0.28, 0.30, 0.32, 0.40,
            0.55, 0.70, 0.95, 1.05, 1.08, 1.02,
            0.55, 0.98, 1.06, 1.04, 0.96, 0.80,
            0.68, 0.75, 0.88, 0.92, 0.84, 0.55
        };

        #endregion

        #region 内部类型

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

        /// <summary>治具下拉项</summary>
        private sealed class FixtureItem
        {
            public FixtureItem(string code, string name)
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

        /// <summary>治具台帐（预设用）：编码、名称、寿命上限、峰值小时使用次数</summary>
        private sealed class FixtureCatalogItem
        {
            public string Code;
            public string Name;
            public int LifeLimit;
            public int BaseUse;
        }

        /// <summary>预设治具台帐：每台设备默认这几套治具</summary>
        private static readonly FixtureCatalogItem[] FixtureCatalog =
        {
            new FixtureCatalogItem { Code = "FIX-01", Name = "定位治具", LifeLimit = 50000, BaseUse = 96 },
            new FixtureCatalogItem { Code = "FIX-02", Name = "焊接夹具", LifeLimit = 60000, BaseUse = 78 },
            new FixtureCatalogItem { Code = "FIX-03", Name = "检测治具", LifeLimit = 40000, BaseUse = 62 },
            new FixtureCatalogItem { Code = "FIX-04", Name = "上料治具", LifeLimit = 45000, BaseUse = 70 }
        };

        /// <summary>预设维修类型（随机挑一个）</summary>
        private static readonly string[] RepairTypes =
        {
            "更换定位销", "更换电极帽", "清洁保养", "更换弹簧", "修复导向槽"
        };

        /// <summary>一次预设生成的结果：小时记录 + 维修记录</summary>
        private sealed class PresetResult
        {
            public List<FixtureHourRecord> Rows = new List<FixtureHourRecord>();
            public List<FixtureRepairRecord> Repairs = new List<FixtureRepairRecord>();
        }

        /// <summary>饼图切片</summary>
        private sealed class ShareSlice
        {
            public string Code;
            public string Name;
            public Color Color;
            public double Value;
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

        /// <summary>机台列表（优先 tb_device，库不可用时用演示机台）</summary>
        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>当前机台 + 当天的全部治具小时记录（含所有治具）</summary>
        private readonly List<FixtureHourRecord> _rows = new List<FixtureHourRecord>();

        /// <summary>当前机台 + 当天的维修记录</summary>
        private readonly List<FixtureRepairRecord> _repairs = new List<FixtureRepairRecord>();

        /// <summary>24 小时曲线（只统计选中治具，始终按全天，供图表对比）</summary>
        private readonly int[] _hourUse = new int[HoursPerDay];
        private readonly int[] _hourCumulative = new int[HoursPerDay];
        private readonly double[] _hourRemainPercent = new double[HoursPerDay];
        private readonly bool[] _hourIsDayShift = new bool[HoursPerDay];

        /// <summary>饼图切片缓存</summary>
        private readonly List<ShareSlice> _shareSlices = new List<ShareSlice>();

        /// <summary>图表字体缓存</summary>
        private Font _axisFont;
        private Font _legendFont;
        private Font _emptyFont;
        private Font _centerFont;

        /// <summary>柱状图上鼠标所在小时，-1 表示不在柱子上</summary>
        private int _hoverHour = -1;

        /// <summary>程序内部改下拉框时置 true，屏蔽联动查询</summary>
        private bool _suppressEvents;

        /// <summary>查询重入保护</summary>
        private bool _querying;

        /// <summary>两张表是否已确认存在（库晚就绪时下次再试）</summary>
        private bool _tableReady;

        /// <summary>当天数据是否确实落在数据库里</summary>
        private bool _fromDatabase;

        /// <summary>状态条补充说明（写入失败等）</summary>
        private string _dataNote = string.Empty;

        #endregion

        #region 构造与生命周期

        public FixtureStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 7.5F);
            _legendFont = new Font("微软雅黑", 8F);
            _emptyFont = new Font("微软雅黑", 9F);
            _centerFont = new Font("微软雅黑", 11F, FontStyle.Bold);

            dtpDate.Value = DateTime.Today;

            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = ShiftAll;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourIsDayShift[hour] = IsDayShiftHour(hour);
            }

            EnableDoubleBuffer(canvasUse);
            EnableDoubleBuffer(canvasLife);
            EnableDoubleBuffer(canvasShare);

            canvasUse.Paint += CanvasUse_Paint;
            canvasLife.Paint += CanvasLife_Paint;
            canvasShare.Paint += CanvasShare_Paint;
            canvasUse.MouseMove += CanvasUse_MouseMove;
            canvasUse.MouseLeave += CanvasUse_MouseLeave;

            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            dtpDate.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnFilterChanged;
            cboFixture.SelectedIndexChanged += OnFilterChanged;
            cboShift.SelectedIndexChanged += OnFilterChanged;

            toolTip1.SetToolTip(btnDemo, "删除这台设备当天的治具记录与维修记录，重新生成 24 小时预设数据并写入数据库");
            toolTip1.SetToolTip(btnExport, "导出当前口径的小时明细与维修记录");
            toolTip1.SetToolTip(cboShift, "白班 08:00-19:59 / 夜班 20:00-07:59；只影响 KPI、明细与饼图口径，趋势图保留 24 小时对比");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装机台（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildDetailColumns();
            BuildRepairColumns();
            LoadDevices();

            LogHelper.Info("治具统计页初始化完成：" + _devices.Count + " 台设备", PageLogCategory);
        }

        /// <summary>每次进入本页：初始化查询（库可能比页面晚就绪，这里再试一次建表）</summary>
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
            if (_centerFont != null) { _centerFont.Dispose(); _centerFont = null; }
        }

        #endregion

        #region 初始化：表格列、机台

        /// <summary>小时明细列：时间段 / 班次 / 使用次数 / 累计消耗 / 寿命余量 / 状态 / 备注</summary>
        private void BuildDetailColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddColumn(gridDetail, "colHour", "时间段", 95, DataGridViewContentAlignment.MiddleLeft);
            AddColumn(gridDetail, "colShift", "班次", 55, DataGridViewContentAlignment.MiddleCenter);
            AddColumn(gridDetail, "colUse", "使用次数", 70, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDetail, "colCum", "累计消耗", 80, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDetail, "colRemain", "寿命余量", 78, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDetail, "colState", "状态", 70, DataGridViewContentAlignment.MiddleCenter);
            AddColumn(gridDetail, "colRemark", "备注", 150, DataGridViewContentAlignment.MiddleLeft);
        }

        /// <summary>维修记录列：时间 / 治具 / 类型 / 停机 / 费用</summary>
        private void BuildRepairColumns()
        {
            gridRepair.AutoGenerateColumns = false;
            gridRepair.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridRepair.Columns.Clear();

            AddColumn(gridRepair, "colRepairTime", "时间", 100, DataGridViewContentAlignment.MiddleLeft);
            AddColumn(gridRepair, "colRepairFixture", "治具", 78, DataGridViewContentAlignment.MiddleLeft);
            AddColumn(gridRepair, "colRepairType", "维修类型", 100, DataGridViewContentAlignment.MiddleLeft);
            AddColumn(gridRepair, "colRepairDown", "停机分", 66, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridRepair, "colRepairCost", "费用元", 66, DataGridViewContentAlignment.MiddleRight);

            gridRepair.Columns["colRepairDown"].HeaderCell.ToolTipText = "停机分钟";
            gridRepair.Columns["colRepairCost"].HeaderCell.ToolTipText = "维修费用（元）";
        }

        private static void AddColumn(DataGridView grid, string name, string header, int weight,
            DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.DefaultCellStyle.Alignment = align;
            grid.Columns.Add(column);
        }

        /// <summary>机台下拉：优先 tb_device 启用设备，库不可用 / 没有记录时用演示机台</summary>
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
            foreach (DeviceItem item in _devices)
            {
                cboDevice.Items.Add(item);
            }
            cboDevice.SelectedIndex = 0;
            _suppressEvents = false;
        }

        /// <summary>治具下拉：取当天数据里出现过的治具；没有就用预设台帐</summary>
        private void RebuildFixtureCombo()
        {
            string selectedCode = SelectedFixtureCode;

            List<FixtureItem> items = new List<FixtureItem>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (FixtureHourRecord row in _rows)
            {
                if (string.IsNullOrEmpty(row.FixtureCode) || !seen.Add(row.FixtureCode)) continue;
                items.Add(new FixtureItem(row.FixtureCode,
                    string.IsNullOrWhiteSpace(row.FixtureName) ? row.FixtureCode : row.FixtureName));
            }

            items.Sort(delegate (FixtureItem a, FixtureItem b)
            {
                return string.Compare(a.Code, b.Code, StringComparison.OrdinalIgnoreCase);
            });

            if (items.Count == 0)
            {
                foreach (FixtureCatalogItem catalog in FixtureCatalog)
                {
                    items.Add(new FixtureItem(catalog.Code, catalog.Name));
                }
            }

            int keepIndex = 0;
            if (!string.IsNullOrEmpty(selectedCode))
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (string.Equals(items[i].Code, selectedCode, StringComparison.OrdinalIgnoreCase))
                    {
                        keepIndex = i;
                        break;
                    }
                }
            }

            _suppressEvents = true;
            cboFixture.Items.Clear();
            foreach (FixtureItem item in items)
            {
                cboFixture.Items.Add(item);
            }
            cboFixture.SelectedIndex = keepIndex;
            _suppressEvents = false;
        }

        #endregion

        #region 事件

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryData();
        }

        /// <summary>刷新：按当前条件重查（不清数据、不重建预设）</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            QueryData();
            lblStatus.Text = "已刷新 · " + lblStatus.Text;
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || !Visible) return;
            QueryData();
        }

        #endregion

        #region 数据：建表、查询、生成预设

        /// <summary>小时表名（读实体上的 [Table] 特性，避免界面里再写一份字符串）</summary>
        private static string HourTableName
        {
            get { return FreeSQLHelper.GetTableName(typeof(FixtureHourRecord)); }
        }

        /// <summary>维修表名</summary>
        private static string RepairTableName
        {
            get { return FreeSQLHelper.GetTableName(typeof(FixtureRepairRecord)); }
        }

        /// <summary>两张表不存在就建（只建缺失的表，已存在不动）</summary>
        private bool EnsureTables()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool createdHours = FreeSQLHelper.EnsureTable<FixtureHourRecord>();
                bool createdRepairs = FreeSQLHelper.EnsureTable<FixtureRepairRecord>();
                _tableReady = true;

                if (createdHours) LogHelper.Info("已创建治具小时统计表：" + HourTableName, LogCategory);
                if (createdRepairs) LogHelper.Info("已创建治具维修记录表：" + RepairTableName, LogCategory);

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("创建治具统计表失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>一次完整刷新：取数 → 聚合 → KPI / 表格 / 图表 / 状态条</summary>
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
                RebuildFixtureCombo();
                BuildAggregates();
                UpdateKpi(date);
                BindDetail();
                BindRepairs();
                InvalidateCharts();
                UpdateStatus(date);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "治具统计刷新失败", LogCategory);
                lblStatus.Text = "统计失败：" + ex.Message;
            }
            finally
            {
                _querying = false;
            }
        }

        /// <summary>
        /// 取当天数据：库里有时直接用；没有时生成预设并写库；
        /// 库未就绪 / 写库失败时退化为内存数据，界面上照常显示（状态条会注明）。
        /// </summary>
        private void LoadData(DateTime date)
        {
            _rows.Clear();
            _repairs.Clear();
            _fromDatabase = false;
            _dataNote = string.Empty;

            string deviceCode = SelectedDeviceCode;
            string deviceName = SelectedDeviceName;
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (EnsureTables())
            {
                try
                {
                    List<FixtureHourRecord> hourList = FreeSQLHelper.GetList<FixtureHourRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText,
                        r => r.HourIndex);

                    if (hourList != null && hourList.Count > 0)
                    {
                        _rows.AddRange(hourList);

                        List<FixtureRepairRecord> repairList = FreeSQLHelper.GetList<FixtureRepairRecord>(
                            r => r.DeviceCode == deviceCode && r.RecordDate == dateText,
                            r => r.RepairTime);

                        if (repairList != null) _repairs.AddRange(repairList);

                        _fromDatabase = true;
                        return;
                    }

                    PresetResult preset = BuildPreset(date, deviceCode, deviceName);

                    int affectedHours = FreeSQLHelper.InsertBatch(preset.Rows);
                    int affectedRepairs = FreeSQLHelper.InsertBatch(preset.Repairs);

                    _rows.AddRange(preset.Rows);
                    _repairs.AddRange(preset.Repairs);

                    _fromDatabase = affectedHours > 0;

                    if (affectedHours > 0)
                    {
                        LogHelper.Info(string.Format("治具统计：{0} {1} 无数据，已生成 {2} 条小时记录、{3} 条维修记录写入数据库",
                            deviceCode, dateText, affectedHours, affectedRepairs), LogCategory);
                    }
                    else
                    {
                        _dataNote = "预设数据写入失败，当前仅内存显示";
                        LogHelper.Warn("治具统计预设数据写入失败：" + deviceCode + " " + dateText, LogCategory);
                    }
                    return;
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取治具统计表失败，改用内存预设：" + ex.Message, LogCategory);
                }
            }

            PresetResult memory = BuildPreset(date, deviceCode, deviceName);
            _rows.AddRange(memory.Rows);
            _repairs.AddRange(memory.Repairs);

            _dataNote = FreeSQLHelper.IsInitialized
                ? "数据库表不可用，当前仅内存显示"
                : "数据库未就绪，当前仅内存显示";
        }

        /// <summary>
        /// 生成某机台某天的预设数据（种子 = 机台 + 日期 + 治具，同一天反复进入结果一致）：
        /// 每套治具 24 行小时记录 + 0~2 条维修记录；寿命累计随小时单调递增，
        /// 维修的那一小时使用次数按停机时长打折，和现场“停一下就少做几件”的直觉一致。
        /// </summary>
        private PresetResult BuildPreset(DateTime date, string deviceCode, string deviceName)
        {
            PresetResult result = new PresetResult();
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            foreach (FixtureCatalogItem fixture in FixtureCatalog)
            {
                int seed = StableHash(deviceCode + "|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "|" + fixture.Code);
                Random random = new Random(seed);

                // 当天开始前已经用掉的比例（55%~88%），决定寿命余量的起点
                double startPercent = 0.55 + random.NextDouble() * 0.33;
                int startUsed = (int)Math.Round(fixture.LifeLimit * startPercent);

                // 当天维修：约 30% 的治具一天修一次，少量修两次
                Dictionary<int, FixtureRepairRecord> repairByHour = new Dictionary<int, FixtureRepairRecord>();
                double repairRoll = random.NextDouble();

                if (repairRoll < 0.30)
                {
                    int repairHour = 8 + random.Next(10);                 // 白班时段
                    repairByHour[repairHour] = CreateRepair(date, deviceCode, fixture, repairHour, random, now, dateText);
                }
                else if (repairRoll < 0.42)
                {
                    int firstHour = 9 + random.Next(8);
                    int secondHour = 20 + random.Next(3);
                    repairByHour[firstHour] = CreateRepair(date, deviceCode, fixture, firstHour, random, now, dateText);
                    repairByHour[secondHour] = CreateRepair(date, deviceCode, fixture, secondHour, random, now, dateText);
                }

                int cumulative = 0;

                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    double factor = HourFactors[hour];
                    double jitter = 0.90 + random.NextDouble() * 0.20;

                    int useCount = (int)Math.Round(fixture.BaseUse * factor * jitter);
                    if (useCount < 0) useCount = 0;

                    int repairMinutes = 0;
                    bool isRepairHour = repairByHour.ContainsKey(hour);

                    if (isRepairHour)
                    {
                        FixtureRepairRecord repair = repairByHour[hour];
                        repairMinutes = repair.DowntimeMinutes;

                        // 停机占用了一部分小时产能，按比例扣掉这一小时的使用次数
                        double available = Math.Max(0.0, (60.0 - repairMinutes) / 60.0);
                        useCount = (int)Math.Round(useCount * available);
                    }

                    cumulative += useCount;

                    int usedTotal = startUsed + cumulative;
                    if (usedTotal > fixture.LifeLimit) usedTotal = fixture.LifeLimit;

                    double remainPercent = fixture.LifeLimit <= 0
                        ? 0
                        : (fixture.LifeLimit - usedTotal) * 100.0 / fixture.LifeLimit;

                    string remark = string.Empty;
                    if (isRepairHour) remark = "维修停机 " + repairMinutes + " 分";
                    if (remainPercent <= LifeWarnPercent && !isRepairHour) remark = "寿命不足 10%，请备件";

                    FixtureHourRecord row = new FixtureHourRecord();
                    row.DeviceCode = deviceCode;
                    row.FixtureCode = fixture.Code;
                    row.FixtureName = fixture.Name;
                    row.RecordDate = dateText;
                    row.HourIndex = hour;
                    row.Shift = IsDayShiftHour(hour) ? 0 : 1;
                    row.UseCount = useCount;
                    row.LifeLimit = fixture.LifeLimit;
                    row.LifeUsedTotal = usedTotal;
                    row.IsRepairHour = isRepairHour;
                    row.RepairMinutes = repairMinutes;
                    row.Remark = remark;
                    row.CreateTime = now;

                    result.Rows.Add(row);
                }

                foreach (KeyValuePair<int, FixtureRepairRecord> pair in repairByHour)
                {
                    result.Repairs.Add(pair.Value);
                }
            }

            result.Repairs.Sort(delegate (FixtureRepairRecord a, FixtureRepairRecord b)
            {
                return string.Compare(a.RepairTime, b.RepairTime, StringComparison.Ordinal);
            });

            return result;
        }

        /// <summary>按小时生成一条维修记录（时间、类型、停机、费用、备注）</summary>
        private static FixtureRepairRecord CreateRepair(DateTime date, string deviceCode, FixtureCatalogItem fixture,
            int hour, Random random, string now, string dateText)
        {
            string type = RepairTypes[random.Next(RepairTypes.Length)];

            FixtureRepairRecord repair = new FixtureRepairRecord();
            repair.DeviceCode = deviceCode;
            repair.FixtureCode = fixture.Code;
            repair.FixtureName = fixture.Name;
            repair.RecordDate = dateText;
            repair.RepairTime = date.AddHours(hour).AddMinutes(5 + random.Next(40))
                .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            repair.RepairType = type;
            repair.DowntimeMinutes = 10 + random.Next(9) * 5;      // 10~50 分钟，5 分钟一档
            repair.Cost = Math.Round(120 + random.NextDouble() * 680, 2);
            repair.Remark = "当班巡检发现" + type;
            repair.CreateTime = now;

            return repair;
        }

        /// <summary>
        /// 聚合：曲线只取选中治具的 24 小时；饼图取当天所有治具的使用次数占比（按班次口径）。
        /// 寿命余量现算：(寿命上限 - 累计使用) / 寿命上限。
        /// </summary>
        private void BuildAggregates()
        {
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourUse[hour] = 0;
                _hourCumulative[hour] = 0;
                _hourRemainPercent[hour] = 0;
            }

            _shareSlices.Clear();

            string fixtureCode = SelectedFixtureCode;
            int shift = SelectedShift;

            // 图表：选中治具的小时曲线
            if (!string.IsNullOrEmpty(fixtureCode))
            {
                foreach (FixtureHourRecord row in _rows)
                {
                    if (row.HourIndex < 0 || row.HourIndex >= HoursPerDay) continue;
                    if (!string.Equals(row.FixtureCode, fixtureCode, StringComparison.OrdinalIgnoreCase)) continue;

                    int hour = row.HourIndex;
                    _hourUse[hour] += row.UseCount;
                    _hourCumulative[hour] = row.LifeUsedTotal;

                    int limit = row.LifeLimit <= 0 ? 1 : row.LifeLimit;
                    double remain = (limit - row.LifeUsedTotal) * 100.0 / limit;
                    if (remain < 0) remain = 0;
                    _hourRemainPercent[hour] = remain;
                }
            }

            // 饼图：当天各治具使用次数占比（班次口径），按编码排序保证配色稳定
            Dictionary<string, ShareSlice> map = new Dictionary<string, ShareSlice>(StringComparer.OrdinalIgnoreCase);

            foreach (FixtureHourRecord row in _rows)
            {
                if (string.IsNullOrEmpty(row.FixtureCode)) continue;
                if (!ShiftAllows(shift, row.IsDayShift())) continue;

                ShareSlice slice;
                if (!map.TryGetValue(row.FixtureCode, out slice))
                {
                    slice = new ShareSlice();
                    slice.Code = row.FixtureCode;
                    slice.Name = string.IsNullOrWhiteSpace(row.FixtureName) ? row.FixtureCode : row.FixtureName;
                    slice.Value = 0;
                    map[row.FixtureCode] = slice;
                }

                slice.Value += row.UseCount;
            }

            List<ShareSlice> slices = new List<ShareSlice>(map.Values);
            slices.Sort(delegate (ShareSlice a, ShareSlice b)
            {
                return string.Compare(a.Code, b.Code, StringComparison.OrdinalIgnoreCase);
            });

            for (int i = 0; i < slices.Count; i++)
            {
                slices[i].Color = Palette[i % Palette.Length];
                _shareSlices.Add(slices[i]);
            }
        }

        #endregion

        #region 界面刷新

        /// <summary>KPI：使用次数 / 累计消耗 / 寿命余量 / 维修 / 预计可用天数</summary>
        private void UpdateKpi(DateTime date)
        {
            string fixtureCode = SelectedFixtureCode;
            int shift = SelectedShift;

            int totalUse = 0;
            int dayUseAllShifts = 0;
            int lastUsedTotal = 0;
            int lifeLimit = 0;
            int repairCount = 0;
            int repairMinutes = 0;

            foreach (FixtureHourRecord row in _rows)
            {
                if (!string.Equals(row.FixtureCode, fixtureCode, StringComparison.OrdinalIgnoreCase)) continue;

                // 累计与上限取当天最后一小时的快照
                if (row.LifeUsedTotal >= lastUsedTotal)
                {
                    lastUsedTotal = row.LifeUsedTotal;
                }
                if (row.LifeLimit > 0) lifeLimit = row.LifeLimit;

                dayUseAllShifts += row.UseCount;

                if (ShiftAllows(shift, row.IsDayShift()))
                {
                    totalUse += row.UseCount;

                    if (row.IsRepairHour)
                    {
                        repairCount++;
                        repairMinutes += row.RepairMinutes;
                    }
                }
            }

            double remainPercent = lifeLimit <= 0 ? 0 : Math.Max(0, (lifeLimit - lastUsedTotal) * 100.0 / lifeLimit);
            int remainCount = Math.Max(0, lifeLimit - lastUsedTotal);

            double daysLeft = dayUseAllShifts <= 0 ? 0 : remainCount / (double)dayUseAllShifts;

            lblKpiValue1.Text = totalUse.ToString("N0");
            lblKpiValue2.Text = string.Format("{0:N2} / {1:N2} 万次", lastUsedTotal / 10000.0, lifeLimit / 10000.0);
            lblKpiValue3.Text = string.Format("{0:N1}% · {1:N2} 万次", remainPercent, remainCount / 10000.0);
            lblKpiValue4.Text = string.Format("{0} 次 / {1:N0} 分", repairCount, repairMinutes);
            lblKpiValue5.Text = daysLeft <= 0 ? "—" : daysLeft.ToString("N0") + " 天";

            lblKpiValue3.ForeColor = remainPercent <= LifeWarnPercent
                ? Color.FromArgb(200, 60, 60)
                : Color.FromArgb(22, 128, 61);

            lblKpiCaption1.Text = string.Format("当日使用次数（{0}，次）", ShortDate(date));
            lblKpiCaption3.Text = string.Format("寿命余量（{0}）", SelectedFixtureName);
        }

        /// <summary>小时明细：当前班次口径逐小时一行</summary>
        private void BindDetail()
        {
            string fixtureCode = SelectedFixtureCode;
            int shift = SelectedShift;

            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool isDayShift = _hourIsDayShift[hour];
                if (!ShiftAllows(shift, isDayShift)) continue;

                FixtureHourRecord row = FindRow(fixtureCode, hour);
                if (row == null) continue;

                int limit = row.LifeLimit <= 0 ? 1 : row.LifeLimit;
                double remain = Math.Max(0, (limit - row.LifeUsedTotal) * 100.0 / limit);

                int index = gridDetail.Rows.Add(
                    string.Format("{0:00}:00-{0:00}:59", hour),
                    isDayShift ? "白班" : "夜班",
                    row.UseCount.ToString("N0"),
                    row.LifeUsedTotal.ToString("N0"),
                    remain.ToString("0.0") + "%",
                    row.IsRepairHour ? "维修停机" : "正常",
                    string.IsNullOrEmpty(row.Remark) ? "—" : row.Remark);

                DataGridViewRow gridRow = gridDetail.Rows[index];

                gridRow.Cells["colRemain"].Style.ForeColor = remain <= LifeWarnPercent
                    ? Color.FromArgb(200, 60, 60)
                    : Color.FromArgb(22, 128, 61);

                if (row.IsRepairHour)
                {
                    gridRow.Cells["colState"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                    gridRow.Cells["colRemark"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                }
                else if (string.IsNullOrEmpty(row.Remark))
                {
                    gridRow.Cells["colRemark"].Style.ForeColor = TextMuted;
                }
            }

            gridDetail.ResumeLayout();
        }

        /// <summary>维修记录：当前机台当天、按班次口径过滤</summary>
        private void BindRepairs()
        {
            int shift = SelectedShift;

            gridRepair.SuspendLayout();
            gridRepair.Rows.Clear();

            foreach (FixtureRepairRecord repair in _repairs)
            {
                int hour = ParseHour(repair.RepairTime);
                if (hour < 0) hour = 0;

                if (!ShiftAllows(shift, IsDayShiftHour(hour))) continue;

                int index = gridRepair.Rows.Add(
                    ShortTime(repair.RepairTime),
                    string.IsNullOrWhiteSpace(repair.FixtureName) ? repair.FixtureCode : repair.FixtureName,
                    string.IsNullOrWhiteSpace(repair.RepairType) ? "—" : repair.RepairType,
                    repair.DowntimeMinutes.ToString("N0"),
                    repair.Cost.ToString("N0"));

                DataGridViewRow gridRow = gridRepair.Rows[index];
                if (repair.DowntimeMinutes >= 30)
                {
                    gridRow.Cells["colRepairDown"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                }

                if (!string.IsNullOrWhiteSpace(repair.Remark))
                {
                    gridRow.Cells["colRepairType"].ToolTipText = repair.Remark;
                }
            }

            if (gridRepair.Rows.Count == 0)
            {
                lblRepairTitle.Text = "维修记录（当天无维修）";
            }
            else
            {
                lblRepairTitle.Text = string.Format("维修记录（{0} 条）", gridRepair.Rows.Count);
            }

            gridRepair.ResumeLayout();
        }

        /// <summary>状态条：口径 + 数据来源</summary>
        private void UpdateStatus(DateTime date)
        {
            string fixtureCode = SelectedFixtureCode;
            int shift = SelectedShift;

            int use = 0;
            int lastUsed = 0;
            int limit = 1;
            int repairs = 0;

            foreach (FixtureHourRecord row in _rows)
            {
                if (!string.Equals(row.FixtureCode, fixtureCode, StringComparison.OrdinalIgnoreCase)) continue;

                if (row.LifeUsedTotal >= lastUsed) lastUsed = row.LifeUsedTotal;
                if (row.LifeLimit > 0) limit = row.LifeLimit;

                if (!ShiftAllows(shift, row.IsDayShift())) continue;

                use += row.UseCount;
                if (row.IsRepairHour) repairs++;
            }

            double remain = Math.Max(0, (limit - lastUsed) * 100.0 / limit);

            string source = _fromDatabase
                ? string.Format("数据来源：{0} + {1}（{2} 条 / {3} 条）",
                    HourTableName, RepairTableName, _rows.Count, _repairs.Count)
                : "数据来源：" + (_dataNote.Length > 0 ? _dataNote : "内存预设数据");

            lblStatus.Text = string.Format("{0:yyyy-MM-dd} · {1} · {2} · {3} · 使用 {4:N0} 次 · 余量 {5:N1}% · 维修 {6} 次 · {7}",
                date, SelectedDeviceName, SelectedFixtureName, SelectedShiftText, use, remain, repairs, source);

            lblHint.Text = SelectedShift == ShiftAll
                ? "白班 08:00-19:59 ／ 夜班 20:00-07:59"
                : (SelectedShift == ShiftDay ? "仅统计白班 08:00-19:59" : "仅统计夜班 20:00-07:59");
        }

        private void ClearView(string message)
        {
            _rows.Clear();
            _repairs.Clear();
            _shareSlices.Clear();
            gridDetail.Rows.Clear();
            gridRepair.Rows.Clear();

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourUse[hour] = 0;
                _hourCumulative[hour] = 0;
                _hourRemainPercent[hour] = 0;
            }

            lblKpiValue1.Text = "-";
            lblKpiValue2.Text = "-";
            lblKpiValue3.Text = "-";
            lblKpiValue4.Text = "-";
            lblKpiValue5.Text = "-";
            lblRepairTitle.Text = "维修记录";

            InvalidateCharts();

            lblStatus.Text = message ?? string.Empty;
        }

        private void InvalidateCharts()
        {
            canvasUse.Invalidate();
            canvasLife.Invalidate();
            canvasShare.Invalidate();
        }

        #endregion

        #region 图表绘制

        /// <summary>柱状图：每小时使用次数，白班蓝 / 夜班紫，非当前班次画灰</summary>
        private void CanvasUse_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasUse.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            Rectangle plot = GetPlotArea(bounds);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            int maxValue = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourUse[hour] > maxValue) maxValue = _hourUse[hour];
            }

            int scaleMax = StepCeiling(maxValue, 4);

            DrawGridAndYAxis(g, plot, scaleMax, 4, "N0");
            DrawXAxisHours(g, plot);

            float slot = plot.Width / (float)HoursPerDay;
            float barWidth = Math.Max(3f, slot * 0.62f);
            int shift = SelectedShift;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool inShift = ShiftAllows(shift, _hourIsDayShift[hour]);
                Color color = _hourIsDayShift[hour] ? DayColor : NightColor;
                if (!inShift) color = DimColor;

                int height = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * _hourUse[hour] / (double)scaleMax);
                if (height < 0) height = 0;

                float x = plot.Left + slot * hour + (slot - barWidth) / 2f;
                RectangleF bar = new RectangleF(x, plot.Bottom - height, barWidth, height);

                if (height > 0)
                {
                    using (Brush brush = new SolidBrush(color))
                    {
                        FillRoundedBar(g, bar, Math.Min(3f, barWidth / 2f), brush);
                    }
                }

                if (hour == _hoverHour && height > 0)
                {
                    using (Pen pen = new Pen(Color.FromArgb(60, 65, 75), 1f))
                    {
                        g.DrawRectangle(pen, bar.X, bar.Y, bar.Width, bar.Height);
                    }
                }
            }

            if (shift == ShiftAll)
            {
                DrawLegend(g, bounds, new[]
                {
                    new LegendEntry(DayColor, "白班"),
                    new LegendEntry(NightColor, "夜班")
                });
            }
            else
            {
                DrawLegend(g, bounds, new[]
                {
                    new LegendEntry(DayColor, "白班"),
                    new LegendEntry(NightColor, "夜班"),
                    new LegendEntry(DimColor, "非当前班次")
                });
            }

            if (maxValue <= 0)
            {
                DrawEmptyText(g, plot, "暂无使用数据，点「生成演示数据」");
            }
        }

        /// <summary>折线图：每小时使用次数（左轴，次）/ 寿命余量（右轴，%）</summary>
        private void CanvasLife_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasLife.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            // 顶部多留 14px：图例在右上角，右轴最高刻度不能和它挤在一起
            Rectangle plot = GetPlotArea(bounds, 34, ChartTop + 14);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            int maxUse = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourUse[hour] > maxUse) maxUse = _hourUse[hour];
            }

            int useScale = StepCeiling(maxUse, 4);

            DrawGridAndYAxis(g, plot, useScale, 4, "N0");
            DrawXAxisHours(g, plot);

            // 右轴：寿命余量 0~100%
            for (int i = 0; i <= 4; i++)
            {
                int value = 100 - 100 * i / 4;
                int y = plot.Top + plot.Height * i / 4;

                TextRenderer.DrawText(g, value.ToString("N0"), _axisFont ?? Font,
                    new Rectangle(plot.Right + 3, y - 9, 30, 18), LifeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            int shift = SelectedShift;

            DrawUseLine(g, plot, useScale, shift);
            DrawRemainLine(g, plot, shift);

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(UseColor, "使用次数"),
                new LegendEntry(LifeColor, "寿命余量 %")
            });

            if (maxUse <= 0)
            {
                DrawEmptyText(g, plot, "暂无使用数据");
            }
        }

        /// <summary>使用次数折线（实线 + 圆点），班次之间断开</summary>
        private void DrawUseLine(Graphics g, Rectangle plot, int scaleMax, int shift)
        {
            if (scaleMax <= 0) return;

            List<PointF> outside = new List<PointF>();
            List<List<PointF>> segments = BuildSegments(plot, _hourUse, scaleMax, shift, outside);
            DrawSegments(g, segments, outside, UseColor, DashStyle.Solid, false);
        }

        /// <summary>寿命余量折线（虚线 + 方点，右轴 0~100%）</summary>
        private void DrawRemainLine(Graphics g, Rectangle plot, int shift)
        {
            List<PointF> outside = new List<PointF>();
            List<List<PointF>> segments = BuildSegments(plot, _hourRemainPercent, 100.0, shift, outside);
            DrawSegments(g, segments, outside, LifeColor, DashStyle.Dash, true);
        }

        /// <summary>
        /// 把 24 个小时点按“连续且属于当前班次”切成若干段：班次之间断开，
        /// 否则夜班筛选时 07 点和 20 点会被一条直线连起来，看着像有数据。
        /// 不在当前口径里的点收进 outside，画成灰色小点。
        /// </summary>
        private List<List<PointF>> BuildSegments(Rectangle plot, int[] values, double scaleMax, int shift,
            List<PointF> outside)
        {
            float slot = plot.Width / (float)HoursPerDay;
            List<List<PointF>> segments = new List<List<PointF>>();
            List<PointF> current = null;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                float x = plot.Left + slot * hour + slot / 2f;
                float y = plot.Bottom - plot.Height * (float)(values[hour] / scaleMax);

                if (!ShiftAllows(shift, _hourIsDayShift[hour]))
                {
                    if (outside != null) outside.Add(new PointF(x, y));
                    current = null;
                    continue;
                }

                if (current == null)
                {
                    current = new List<PointF>();
                    segments.Add(current);
                }
                current.Add(new PointF(x, y));
            }

            return segments;
        }

        /// <summary>寿命余量用 double 数组的重载</summary>
        private List<List<PointF>> BuildSegments(Rectangle plot, double[] values, double scaleMax, int shift,
            List<PointF> outside)
        {
            float slot = plot.Width / (float)HoursPerDay;
            List<List<PointF>> segments = new List<List<PointF>>();
            List<PointF> current = null;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                float x = plot.Left + slot * hour + slot / 2f;
                float y = plot.Bottom - plot.Height * (float)(values[hour] / scaleMax);

                if (!ShiftAllows(shift, _hourIsDayShift[hour]))
                {
                    if (outside != null) outside.Add(new PointF(x, y));
                    current = null;
                    continue;
                }

                if (current == null)
                {
                    current = new List<PointF>();
                    segments.Add(current);
                }
                current.Add(new PointF(x, y));
            }

            return segments;
        }

        /// <summary>画折线段、数据点，以及口径外的灰色点</summary>
        private void DrawSegments(Graphics g, List<List<PointF>> segments, List<PointF> outside,
            Color color, DashStyle dash, bool squareMarker)
        {
            if (outside != null && outside.Count > 0)
            {
                using (Brush dim = new SolidBrush(DimColor))
                {
                    foreach (PointF point in outside)
                    {
                        if (squareMarker)
                            g.FillRectangle(dim, point.X - 2f, point.Y - 2f, 4f, 4f);
                        else
                            g.FillEllipse(dim, point.X - 2.2f, point.Y - 2.2f, 4.4f, 4.4f);
                    }
                }
            }

            if (segments == null || segments.Count == 0) return;

            using (Pen line = new Pen(color, squareMarker ? 1.6f : 1.8f))
            using (Brush dot = new SolidBrush(color))
            using (Brush inner = new SolidBrush(Color.White))
            {
                line.DashStyle = dash;

                foreach (List<PointF> segment in segments)
                {
                    if (segment.Count > 1)
                    {
                        g.DrawLines(line, segment.ToArray());
                    }

                    foreach (PointF point in segment)
                    {
                        if (squareMarker)
                        {
                            g.FillRectangle(dot, point.X - 2.5f, point.Y - 2.5f, 5f, 5f);
                        }
                        else
                        {
                            g.FillEllipse(dot, point.X - 3f, point.Y - 3f, 6f, 6f);
                            g.FillEllipse(inner, point.X - 1.2f, point.Y - 1.2f, 2.4f, 2.4f);
                        }
                    }
                }
            }
        }

        /// <summary>饼图：各治具使用次数占比，中心显示合计次数</summary>
        private void CanvasShare_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasShare.ClientRectangle;
            if (bounds.Width < 100 || bounds.Height < 90) return;

            g.Clear(Color.White);

            List<ShareSlice> slices = _shareSlices;
            double total = 0;
            foreach (ShareSlice slice in slices)
            {
                total += slice.Value;
            }

            int legendRows = 2;
            int legendHeight = legendRows * 22 + 6;
            int diameter = Math.Min(bounds.Width - 20, bounds.Height - legendHeight - 6);
            if (diameter < 60) diameter = Math.Min(bounds.Width - 12, bounds.Height - legendHeight);
            if (diameter <= 20) return;

            RectangleF outer = new RectangleF(
                (bounds.Width - diameter) / 2f,
                (bounds.Height - legendHeight - diameter) / 2f + 2f,
                diameter, diameter);

            if (total <= 0.0001)
            {
                using (Pen ring = new Pen(DimColor, Math.Max(6f, diameter / 8f)))
                {
                    g.DrawEllipse(ring, outer);
                }
                DrawEmptyText(g, bounds, "暂无使用数据");
                return;
            }

            float startAngle = -90f;
            using (Brush white = new SolidBrush(Color.White))
            {
                foreach (ShareSlice slice in slices)
                {
                    if (slice.Value <= 0) continue;

                    float sweep = (float)(360.0 * slice.Value / total);

                    using (Brush brush = new SolidBrush(slice.Color))
                    {
                        if (sweep >= 359.99f)
                            g.FillEllipse(brush, outer);
                        else
                            g.FillPie(brush, outer.X, outer.Y, outer.Width, outer.Height, startAngle, sweep);
                    }
                    startAngle += sweep;
                }

                float holeRatio = 0.58f;
                RectangleF hole = new RectangleF(
                    outer.X + outer.Width * (1 - holeRatio) / 2f,
                    outer.Y + outer.Height * (1 - holeRatio) / 2f,
                    outer.Width * holeRatio, outer.Height * holeRatio);
                g.FillEllipse(white, hole);

                TextRenderer.DrawText(g, total.ToString("N0"), _centerFont ?? Font,
                    new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.16f), (int)hole.Width, 20),
                    Color.FromArgb(48, 49, 51), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "次", _axisFont ?? Font,
                    new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.56f), (int)hole.Width, 16),
                    TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // 图例：2 行 × 2 列（当天治具一般 4 套）
            int legendTop = bounds.Height - legendHeight + 2;
            int columnWidth = bounds.Width / 2;
            int shown = Math.Min(slices.Count, legendRows * 2);

            for (int i = 0; i < shown; i++)
            {
                ShareSlice slice = slices[i];
                int column = i % 2;
                int row = i / 2;
                int x = 8 + column * columnWidth;
                int y = legendTop + row * 22;

                using (Brush brush = new SolidBrush(slice.Color))
                {
                    g.FillRectangle(brush, x, y + 5, 10, 10);
                }

                double percent = total <= 0 ? 0 : slice.Value * 100.0 / total;
                string text = string.Format("{0} {1:0.#}%", slice.Name, percent);

                TextRenderer.DrawText(g, text, _legendFont ?? Font,
                    new Rectangle(x + 15, y, columnWidth - 20, 20),
                    Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：删掉当天记录后重建两张表（库不可用时只重建内存）</summary>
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

            bool written = false;

            if (EnsureTables())
            {
                try
                {
                    FreeSQLHelper.Delete<FixtureHourRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText);
                    FreeSQLHelper.Delete<FixtureRepairRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText);

                    PresetResult preset = BuildPreset(date, deviceCode, SelectedDeviceName);

                    int hours = FreeSQLHelper.InsertBatch(preset.Rows);
                    int repairs = FreeSQLHelper.InsertBatch(preset.Repairs);

                    written = hours > 0;

                    LogHelper.Info(string.Format("治具统计生成演示数据：{0} {1}，小时 {2} 条 / 维修 {3} 条，{4}",
                        deviceCode, dateText, hours, repairs, written ? "已写库" : "写库失败"), LogCategory);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("生成治具演示数据失败：" + ex.Message, LogCategory);
                }
            }

            QueryData();

            MessageBox.Show(this,
                string.Format("已生成 {0:yyyy-MM-dd} 的治具预设数据：{1}（{2} 套治具 × 24 小时 + 维修记录）。{3}",
                    date, SelectedDeviceName, FixtureCatalog.Length,
                    written ? "已写入数据库。" : "数据库不可用，当前仅内存显示。"),
                "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>导出 CSV：小时明细 + 维修记录</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据，请先查询或生成演示数据。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = string.Format("治具统计_{0}_{1}_{2:yyyyMMdd}.csv",
                    SelectedDeviceCode, SelectedFixtureCode, date);
                dialog.Title = "导出治具统计";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();

                    builder.AppendLine("治具统计");
                    builder.AppendLine("统计日期," + date.ToString("yyyy-MM-dd"));
                    builder.AppendLine("机台," + Csv(SelectedDeviceName) + "（" + Csv(SelectedDeviceCode) + "）");
                    builder.AppendLine("治具," + Csv(SelectedFixtureName) + "（" + Csv(SelectedFixtureCode) + "）");
                    builder.AppendLine("班次," + Csv(SelectedShiftText));
                    builder.AppendLine("数据来源," + Csv(_fromDatabase ? HourTableName + " + " + RepairTableName : "内存预设数据"));
                    builder.AppendLine();

                    builder.AppendLine("时间段,班次,使用次数,累计消耗(次),寿命余量(%),状态,备注");

                    string fixtureCode = SelectedFixtureCode;
                    int shift = SelectedShift;

                    int sumUse = 0;

                    for (int hour = 0; hour < HoursPerDay; hour++)
                    {
                        if (!ShiftAllows(shift, _hourIsDayShift[hour])) continue;

                        FixtureHourRecord row = FindRow(fixtureCode, hour);
                        if (row == null) continue;

                        int limit = row.LifeLimit <= 0 ? 1 : row.LifeLimit;
                        double remain = Math.Max(0, (limit - row.LifeUsedTotal) * 100.0 / limit);

                        sumUse += row.UseCount;

                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(string.Format("{0:00}:00-{0:00}:59", hour)),
                            _hourIsDayShift[hour] ? "白班" : "夜班",
                            row.UseCount.ToString(),
                            row.LifeUsedTotal.ToString(),
                            remain.ToString("0.0"),
                            row.IsRepairHour ? "维修停机" : "正常",
                            Csv(string.IsNullOrEmpty(row.Remark) ? "—" : row.Remark)
                        }));
                    }

                    builder.AppendLine();
                    builder.AppendLine("合计使用次数," + sumUse.ToString());

                    builder.AppendLine();
                    builder.AppendLine("维修时间,治具,维修类型,停机(分),费用(元),备注");

                    foreach (FixtureRepairRecord repair in _repairs)
                    {
                        int hour = ParseHour(repair.RepairTime);
                        if (hour < 0) hour = 0;
                        if (!ShiftAllows(shift, IsDayShiftHour(hour))) continue;

                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(repair.RepairTime),
                            Csv(string.IsNullOrWhiteSpace(repair.FixtureName) ? repair.FixtureCode : repair.FixtureName),
                            Csv(repair.RepairType),
                            repair.DowntimeMinutes.ToString(),
                            repair.Cost.ToString("0.00"),
                            Csv(repair.Remark)
                        }));
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    LogHelper.Info("治具统计导出：" + dialog.FileName, LogCategory);

                    MessageBox.Show(this, "已导出到：\r\n" + dialog.FileName, "导出完成",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "治具统计导出失败", LogCategory);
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

        #region 鼠标交互

        /// <summary>鼠标在柱状图上移动：高亮所在小时并提示明细</summary>
        private void CanvasUse_MouseMove(object sender, MouseEventArgs e)
        {
            Rectangle plot = GetPlotArea(canvasUse.ClientRectangle);
            if (plot.Width <= 0 || e.X < plot.Left || e.X > plot.Right || e.Y < plot.Top || e.Y > plot.Bottom)
            {
                SetHoverHour(-1);
                return;
            }

            int hour = (int)((e.X - plot.Left) / (plot.Width / (float)HoursPerDay));
            if (hour < 0) hour = 0;
            if (hour >= HoursPerDay) hour = HoursPerDay - 1;

            SetHoverHour(hour);

            FixtureHourRecord row = FindRow(SelectedFixtureCode, hour);

            toolTip1.SetToolTip(canvasUse, string.Format(
                "{0:00}:00-{0:00}:59  {1}\n使用 {2:N0} 次 · 累计 {3:N0} 次 · 余量 {4:N1}%\n{5}",
                hour, _hourIsDayShift[hour] ? "白班" : "夜班",
                _hourUse[hour], _hourCumulative[hour], _hourRemainPercent[hour],
                row == null || string.IsNullOrEmpty(row.Remark) ? "状态正常" : row.Remark));
        }

        private void CanvasUse_MouseLeave(object sender, EventArgs e)
        {
            SetHoverHour(-1);
            toolTip1.SetToolTip(canvasUse, string.Empty);
        }

        private FixtureHourRecord FindRow(string fixtureCode, int hour)
        {
            foreach (FixtureHourRecord row in _rows)
            {
                if (row.HourIndex != hour) continue;
                if (!string.Equals(row.FixtureCode, fixtureCode, StringComparison.OrdinalIgnoreCase)) continue;
                return row;
            }
            return null;
        }

        private void SetHoverHour(int hour)
        {
            if (_hoverHour == hour) return;
            _hoverHour = hour;
            canvasUse.Invalidate();
        }

        #endregion

        #region 绘制工具

        /// <summary>坐标区（扣除轴与标题占位）</summary>
        private Rectangle GetPlotArea(Rectangle bounds)
        {
            return GetPlotArea(bounds, ChartRight, ChartTop);
        }

        /// <summary>坐标区，右侧留白（双轴图给右轴留宽度）</summary>
        private Rectangle GetPlotArea(Rectangle bounds, int rightMargin)
        {
            return GetPlotArea(bounds, rightMargin, ChartTop);
        }

        /// <summary>坐标区，右侧留白与顶部留白都可单独指定</summary>
        private Rectangle GetPlotArea(Rectangle bounds, int rightMargin, int topMargin)
        {
            return new Rectangle(
                ChartLeft, topMargin,
                bounds.Width - ChartLeft - rightMargin,
                bounds.Height - topMargin - ChartBottom);
        }

        /// <summary>网格 + 左边 Y 轴刻度</summary>
        private void DrawGridAndYAxis(Graphics g, Rectangle plot, int scaleMax, int divisions, string format)
        {
            if (scaleMax <= 0) scaleMax = divisions;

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
                int value = scaleMax - scaleMax * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString(format), _axisFont ?? Font,
                    new Rectangle(0, y - 9, ChartLeft - 6, 18), TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>X 轴：每 3 小时一个刻度，末尾补 23</summary>
        private void DrawXAxisHours(Graphics g, Rectangle plot)
        {
            float slot = plot.Width / (float)HoursPerDay;

            for (int hour = 0; hour < HoursPerDay; hour += 3)
            {
                float center = plot.Left + slot * hour + slot / 2f;
                TextRenderer.DrawText(g, hour.ToString("00"), _axisFont ?? Font,
                    new Rectangle((int)center - 14, plot.Bottom + 3, 28, 16), TextFaint,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            TextRenderer.DrawText(g, "23", _axisFont ?? Font,
                new Rectangle(plot.Right - 24, plot.Bottom + 3, 24, 16), TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>右上角图例</summary>
        private void DrawLegend(Graphics g, Rectangle bounds, LegendEntry[] entries)
        {
            if (entries == null || entries.Length == 0) return;

            Font font = _legendFont ?? Font;
            int gap = 14;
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
                TextRenderer.DrawText(g, entry.Text, font, new Rectangle(x + swatch + 4, y, width + 2, 18),
                    Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                x += swatch + 4 + width + gap;
            }
        }

        /// <summary>柱体顶部小圆角</summary>
        private static void FillRoundedBar(Graphics g, RectangleF rect, float radius, Brush brush)
        {
            if (rect.Height <= 0.5f || brush == null) return;

            float r = Math.Min(radius, Math.Min(rect.Width / 2f, rect.Height));
            if (r <= 0.5f)
            {
                g.FillRectangle(brush, rect);
                return;
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.Left, rect.Top, r * 2, r * 2, 180, 90);
                path.AddArc(rect.Right - r * 2, rect.Top, r * 2, r * 2, 270, 90);
                path.AddLine(rect.Right, rect.Top + r, rect.Right, rect.Bottom);
                path.AddLine(rect.Right, rect.Bottom, rect.Left, rect.Bottom);
                path.AddLine(rect.Left, rect.Bottom, rect.Left, rect.Top + r);
                path.CloseFigure();

                g.FillPath(brush, path);
            }
        }

        /// <summary>空数据占位文字</summary>
        private void DrawEmptyText(Graphics g, Rectangle area, string text)
        {
            TextRenderer.DrawText(g, text, _emptyFont ?? Font, area, TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        #endregion

        #region 工具方法

        /// <summary>当前机台编码</summary>
        private string SelectedDeviceCode
        {
            get
            {
                DeviceItem item = cboDevice.SelectedItem as DeviceItem;
                return item == null ? string.Empty : item.Code;
            }
        }

        /// <summary>当前机台名称</summary>
        private string SelectedDeviceName
        {
            get
            {
                DeviceItem item = cboDevice.SelectedItem as DeviceItem;
                return item == null ? string.Empty : item.Name;
            }
        }

        /// <summary>当前治具编码</summary>
        private string SelectedFixtureCode
        {
            get
            {
                FixtureItem item = cboFixture.SelectedItem as FixtureItem;
                return item == null ? string.Empty : item.Code;
            }
        }

        /// <summary>当前治具名称</summary>
        private string SelectedFixtureName
        {
            get
            {
                FixtureItem item = cboFixture.SelectedItem as FixtureItem;
                return item == null ? string.Empty : item.Name;
            }
        }

        /// <summary>当前班次筛选值</summary>
        private int SelectedShift
        {
            get { return cboShift.SelectedIndex < 0 ? ShiftAll : cboShift.SelectedIndex; }
        }

        private string SelectedShiftText
        {
            get
            {
                if (SelectedShift == ShiftDay) return "白班";
                if (SelectedShift == ShiftNight) return "夜班";
                return "白班 + 夜班";
            }
        }

        /// <summary>小时是否属于白班（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= DayShiftStartHour && hour <= DayShiftEndHour;
        }

        /// <summary>班次筛选是否包含该小时的班次</summary>
        private static bool ShiftAllows(int shift, bool isDayShift)
        {
            if (shift == ShiftAll) return true;
            return shift == ShiftDay ? isDayShift : !isDayShift;
        }

        /// <summary>从 yyyy-MM-dd HH:mm:ss 里取小时，取不到返回 -1</summary>
        private static int ParseHour(string time)
        {
            if (string.IsNullOrEmpty(time) || time.Length < 13) return -1;

            int hour;
            if (int.TryParse(time.Substring(11, 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out hour))
            {
                return hour >= 0 && hour < HoursPerDay ? hour : -1;
            }
            return -1;
        }

        /// <summary>yyyy-MM-dd HH:mm:ss → MM-dd HH:mm</summary>
        private static string ShortTime(string time)
        {
            if (string.IsNullOrEmpty(time) || time.Length < 16) return time ?? string.Empty;
            return time.Substring(5, 11);
        }

        /// <summary>Y 轴上限（整数）：把最大值按 4 段取整到 1/2/5/10 的倍数</summary>
        private static int StepCeiling(int value, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (value <= 0) return divisions;

            int step = (int)Math.Ceiling(value / (double)divisions);
            return NiceStep(step) * divisions;
        }

        private static int NiceStep(int value)
        {
            if (value <= 1) return 1;

            int magnitude = (int)Math.Pow(10, Math.Floor(Math.Log10(value)));
            // 2.5 用不了（整数轴），补一个 3，避免 28 被抬到 50 这种过松的刻度
            int[] factors = { 1, 2, 3, 5, 10 };

            foreach (int factor in factors)
            {
                if (value <= factor * magnitude) return factor * magnitude;
            }
            return 10 * magnitude;
        }

        private static string ShortDate(DateTime date)
        {
            return date.ToString("MM-dd");
        }

        /// <summary>
        /// 稳定哈希（FNV-1a）。不要用 string.GetHashCode：
        /// 它每个进程的随机种子不同，会导致同一天两次启动生成的演示数据不一样。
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
