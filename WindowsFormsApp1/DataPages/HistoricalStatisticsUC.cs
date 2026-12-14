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
    /// 历史统计（数据统计页的“历史统计”按钮）：
    /// 跨日期区间的汇总对比（产量、良率、OEE），按日趋势 + 单日逐小时明细，白班 / 夜班分色。
    ///
    /// 数据落库（Entity.HistoricalStatHourRecord → tb_stat_hour_record）：
    ///   一台设备一天 24 行，一行就是“这一小时”的产量、良品数、OEE、运行/停机分钟。
    ///   页面按「机台 + 日期区间」整段取出来：
    ///     按天聚合成日汇总（产量 / 良率 / OEE）→ 柱状图、折线图、按日汇总表；
    ///     按小时保留原始粒度 → 右侧“选中某天的逐小时”明细（白班 / 夜班分色）。
    ///   表不存在自动建表；区间里某天缺数据就生成预设并写库，之后读的都是库里的记录。
    ///
    /// 页面构成（控件都在 HistoricalStatisticsUC.Designer.cs 里声明）：
    ///   1）筛选条：统计区间（起 / 止）+ 机台 + 查询、刷新、生成演示数据、导出 CSV；
    ///   2）KPI：区间总产量、日均产量、区间良率、区间 OEE、最好/最差日良率；
    ///   3）图表：每日产量（白班 + 夜班堆叠柱）、良率与 OEE 趋势（双折线）、白夜班产量占比（饼图）；
    ///   4）明细：左侧按日汇总（点一行 → 右侧显示该日 24 小时），右侧逐小时；
    ///   5）状态条：区间、天数、数据来源。
    ///
    /// 口径：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59（统计日期按自然日切分）；
    ///   - 日良率 = 当日良品 / 当日产量；日 OEE 按当日各小时产量加权（产量为 0 的小时不参与）；
    ///   - 区间良率 = 区间良品合计 / 区间产量合计；区间 OEE 同样按产量加权。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()；
    /// 页面打开即自动查询（默认最近 7 天）。
    /// </summary>
    public partial class HistoricalStatisticsUC : SubPageBase
    {
        #region 常量

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\History）</summary>
        private const string LogCategory = "History";

        /// <summary>一天 24 个小时</summary>
        private const int HoursPerDay = 24;

        /// <summary>白班起始小时（含）</summary>
        private const int DayShiftStartHour = 8;

        /// <summary>白班结束小时（含）</summary>
        private const int DayShiftEndHour = 19;

        /// <summary>区间最多天数（避免一次拉太多预设数据把界面拖慢）</summary>
        private const int MaxRangeDays = 62;

        /// <summary>默认看最近几天</summary>
        private const int DefaultRangeDays = 7;

        // 图表边距（绘制与鼠标命中判定共用）
        private const int ChartLeft = 48;
        private const int ChartRight = 12;
        private const int ChartTop = 26;
        private const int ChartBottom = 22;

        // 配色
        private static readonly Color DayColor = Color.FromArgb(51, 112, 255);
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);
        private static readonly Color YieldColor = Color.FromArgb(22, 163, 74);
        private static readonly Color OeeColor = Color.FromArgb(245, 158, 11);
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);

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

        /// <summary>一天的汇总（由当天的 24 小时记录聚合出来）</summary>
        private sealed class DayStat
        {
            public DateTime Date;
            public string DateText;
            public int DayOutput;
            public int NightOutput;
            public int Output;
            public int Good;
            public int Ng;
            public double Yield;
            public double Oee;
            public int RunMinutes;
            public int StopMinutes;
            public bool HasData;

            public int DayNightTotal
            {
                get { return DayOutput + NightOutput; }
            }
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

        /// <summary>区间内的全部小时记录（所有日期、所有班次）</summary>
        private readonly List<HistoricalStatHourRecord> _rows = new List<HistoricalStatHourRecord>();

        /// <summary>按天汇总（区间内每一天一条，没有数据的也留一条占位）</summary>
        private readonly List<DayStat> _days = new List<DayStat>();

        /// <summary>当前选中查看逐小时明细的日期（yyyy-MM-dd）</summary>
        private string _selectedDate = string.Empty;

        /// <summary>图表字体缓存</summary>
        private Font _axisFont;
        private Font _legendFont;
        private Font _emptyFont;
        private Font _centerFont;

        /// <summary>表格加粗字体（标记选中日期用）</summary>
        private Font _boldGridFont;

        /// <summary>柱状图上鼠标所在的日期序号，-1 表示不在柱子上</summary>
        private int _hoverDay = -1;

        /// <summary>程序内部改控件时置 true，屏蔽联动查询</summary>
        private bool _suppressEvents;
        /// <summary>查询重入保护</summary>
        private bool _querying;

        /// <summary>表是否已确认存在（库晚就绪时下次再试）</summary>
        private bool _tableReady;

        /// <summary>区间数据是否确实落在数据库里</summary>
        private bool _fromDatabase;

        /// <summary>状态条补充说明（写入失败等）</summary>
        private string _dataNote = string.Empty;

        #endregion

        #region 构造与生命周期

        public HistoricalStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 7.5F);
            _legendFont = new Font("微软雅黑", 8F);
            _emptyFont = new Font("微软雅黑", 9F);
            _centerFont = new Font("微软雅黑", 11F, FontStyle.Bold);

            // 默认最近 7 天（含今天）
            dtpFrom.Value = DateTime.Today.AddDays(-(DefaultRangeDays - 1));
            dtpTo.Value = DateTime.Today;

            EnableDoubleBuffer(canvasOutput);
            EnableDoubleBuffer(canvasRate);
            EnableDoubleBuffer(canvasShift);

            canvasOutput.Paint += CanvasOutput_Paint;
            canvasRate.Paint += CanvasRate_Paint;
            canvasShift.Paint += CanvasShift_Paint;
            canvasOutput.MouseMove += CanvasOutput_MouseMove;
            canvasOutput.MouseLeave += CanvasOutput_MouseLeave;
            canvasOutput.MouseClick += CanvasOutput_MouseClick;

            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            dtpFrom.ValueChanged += OnFilterChanged;
            dtpTo.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnFilterChanged;
            gridDaily.CurrentCellChanged += OnDailyCurrentCellChanged;
            gridDaily.CellClick += OnDailyCellClick;

            toolTip1.SetToolTip(btnDemo, "删除该机台区间内的记录，重新生成每日 24 小时预设数据并写入数据库");
            toolTip1.SetToolTip(btnExport, "导出按日汇总 + 选中日期的逐小时明细");
            toolTip1.SetToolTip(gridDaily, "点一行：右侧显示这一天的逐小时数据；图上对应的柱子也会高亮");
            toolTip1.SetToolTip(dtpFrom, "统计区间起始日期，最长 " + MaxRangeDays + " 天");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装机台（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildDailyColumns();
            BuildHourlyColumns();
            LoadDevices();

            LogHelper.Info("历史统计页初始化完成：" + _devices.Count + " 台设备", PageLogCategory);
        }

        /// <summary>每次进入本页：自动查询（库可能比页面晚就绪，这里也再试一次建表）</summary>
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
            if (_boldGridFont != null) { _boldGridFont.Dispose(); _boldGridFont = null; }
        }

        #endregion

        #region 初始化：表格列、机台

        /// <summary>按日汇总列：日期 / 白班 / 夜班 / 合计 / 不良 / 良率 / OEE / 运行 / 停机</summary>
        private void BuildDailyColumns()
        {
            gridDaily.AutoGenerateColumns = false;
            gridDaily.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDaily.Columns.Clear();

            AddColumn(gridDaily, "colDate", "日期", 92, DataGridViewContentAlignment.MiddleLeft);
            AddColumn(gridDaily, "colDayOut", "白班(件)", 78, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colNightOut", "夜班(件)", 78, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colTotal", "合计(件)", 82, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colNg", "不良(件)", 70, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colYield", "良率", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colOee", "OEE", 62, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colRun", "运行(分)", 74, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridDaily, "colStop", "停机(分)", 74, DataGridViewContentAlignment.MiddleRight);
        }

        /// <summary>逐小时列：时间 / 班次 / 产量 / 良率 / OEE / 停机（右栏只有 380 宽，列要克制）</summary>
        private void BuildHourlyColumns()
        {
            gridHourly.AutoGenerateColumns = false;
            gridHourly.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHourly.Columns.Clear();

            AddColumn(gridHourly, "colHourTime", "时间", 82, DataGridViewContentAlignment.MiddleLeft);
            AddColumn(gridHourly, "colHourShift", "班次", 40, DataGridViewContentAlignment.MiddleCenter);
            AddColumn(gridHourly, "colHourOut", "产量", 44, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridHourly, "colHourYield", "良率", 50, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridHourly, "colHourOee", "OEE", 60, DataGridViewContentAlignment.MiddleRight);
            AddColumn(gridHourly, "colHourStop", "停机", 44, DataGridViewContentAlignment.MiddleRight);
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

        /// <summary>按日汇总换了当前行：右侧换成这一天的逐小时</summary>
        private void OnDailyCurrentCellChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || gridDaily.CurrentCell == null) return;
            SelectDay(gridDaily.CurrentCell.RowIndex);
        }

        /// <summary>点单元格（含点子行）也切到那一天，别只认键盘 / CurrentCell</summary>
        private void OnDailyCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressEvents || e.RowIndex < 0) return;
            SelectDay(e.RowIndex);
        }

        /// <summary>把右侧明细切到第 rowIndex 行对应的日期</summary>
        private void SelectDay(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= gridDaily.Rows.Count) return;

            string date = Convert.ToString(gridDaily.Rows[rowIndex].Cells["colDate"].Value);
            if (string.IsNullOrEmpty(date) || date == _selectedDate) return;

            _selectedDate = date;
            BindHourly();
            MarkSelectedDay();
            InvalidateCharts();
        }

        /// <summary>选中那天的日期单元格加粗：即使焦点不在表格上也能一眼看出在看哪天</summary>
        private void MarkSelectedDay()
        {
            for (int i = 0; i < gridDaily.Rows.Count; i++)
            {
                DataGridViewCell cell = gridDaily.Rows[i].Cells["colDate"];
                bool selected = Convert.ToString(cell.Value) == _selectedDate;

                cell.Style.Font = selected ? BoldGridFont : gridDaily.Font;
            }
        }

        /// <summary>表格加粗字体（延迟创建，只建一次）</summary>
        private Font BoldGridFont
        {
            get
            {
                if (_boldGridFont == null) _boldGridFont = new Font(gridDaily.Font, FontStyle.Bold);
                return _boldGridFont;
            }
        }

        #endregion

        #region 数据：建表、查询、生成预设

        /// <summary>表名（读实体上的 [Table] 特性，避免界面里再写一份字符串）</summary>
        private static string TableName
        {
            get { return FreeSQLHelper.GetTableName(typeof(HistoricalStatHourRecord)); }
        }

        /// <summary>表不存在就建（只建缺失的表，已存在不动）</summary>
        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<HistoricalStatHourRecord>();
                _tableReady = true;

                if (created) LogHelper.Info("已创建历史统计表：" + TableName, LogCategory);
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("创建历史统计表失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>一次完整刷新：取数 → 按天聚合 → KPI / 表格 / 图表 / 状态条</summary>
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

                DateTime from;
                DateTime to;
                NormalizeRange(out from, out to);

                LoadData(from, to);
                BuildDailyStats(from, to);
                UpdateKpi();
                BindDaily();
                BindHourly();
                InvalidateCharts();
                UpdateStatus(from, to);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "历史统计刷新失败", LogCategory);
                lblStatus.Text = "统计失败：" + ex.Message;
            }
            finally
            {
                _querying = false;
            }
        }

        /// <summary>区间校验：起止反了就交换，超过上限就截断起始日</summary>
        private void NormalizeRange(out DateTime from, out DateTime to)
        {
            from = dtpFrom.Value.Date;
            to = dtpTo.Value.Date;

            if (from > to)
            {
                DateTime temp = from;
                from = to;
                to = temp;
            }

            if ((to - from).TotalDays + 1 > MaxRangeDays)
            {
                from = to.AddDays(-(MaxRangeDays - 1));
            }
        }

        /// <summary>
        /// 取区间数据：库里有就用；某天缺数据就补预设并写库；
        /// 库未就绪 / 写库失败时退化为内存数据，界面照常显示（状态条会注明）。
        /// </summary>
        private void LoadData(DateTime from, DateTime to)
        {
            _rows.Clear();
            _fromDatabase = false;
            _dataNote = string.Empty;

            string deviceCode = SelectedDeviceCode;
            string deviceName = SelectedDeviceName;

            if (EnsureTable())
            {
                try
                {
                    // 只按机台取，日期在内存里筛：
                    // 日期是 yyyy-MM-dd 定长字符串，字典序即时间序，Sqlite 上也没有方言差异。
                    // 演示 / 单机部署的量级（一天 24 行）完全够；量大了再改成 SQL 里 between。
                    List<HistoricalStatHourRecord> list = FreeSQLHelper.GetList<HistoricalStatHourRecord>(
                        r => r.DeviceCode == deviceCode,
                        r => r.RecordDate);

                    if (list != null)
                    {
                        foreach (HistoricalStatHourRecord row in list)
                        {
                            DateTime date;
                            if (!TryParseDate(row.RecordDate, out date)) continue;
                            if (date < from || date > to) continue;
                            _rows.Add(row);
                        }
                    }

                    // 补齐区间里完全没有数据的天
                    HashSet<string> haveDays = new HashSet<string>(StringComparer.Ordinal);
                    foreach (HistoricalStatHourRecord row in _rows)
                    {
                        if (!string.IsNullOrEmpty(row.RecordDate)) haveDays.Add(row.RecordDate);
                    }

                    List<HistoricalStatHourRecord> missing = new List<HistoricalStatHourRecord>();

                    for (DateTime date = from; date <= to; date = date.AddDays(1))
                    {
                        string dateText = FormatDate(date);
                        if (haveDays.Contains(dateText)) continue;

                        List<HistoricalStatHourRecord> preset = BuildPresetRows(date, deviceCode, deviceName);
                        missing.AddRange(preset);
                    }

                    if (missing.Count > 0)
                    {
                        int affected = FreeSQLHelper.InsertBatch(missing);
                        _rows.AddRange(missing);

                        if (affected > 0)
                        {
                            LogHelper.Info(string.Format("历史统计：{0} {1:yyyy-MM-dd}~{2:yyyy-MM-dd} 补齐 {3} 条预设记录写入 {4}",
                                deviceCode, from, to, affected, TableName), LogCategory);
                        }
                        else
                        {
                            _dataNote = "预设数据写入失败，当前仅内存显示";
                            LogHelper.Warn("历史统计预设数据写入失败：" + deviceCode, LogCategory);
                        }
                    }

                    _fromDatabase = _rows.Count > 0 && _dataNote.Length == 0;
                    return;
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取历史统计表失败，改用内存预设：" + ex.Message, LogCategory);
                    _rows.Clear();
                }
            }

            for (DateTime date = from; date <= to; date = date.AddDays(1))
            {
                _rows.AddRange(BuildPresetRows(date, deviceCode, deviceName));
            }

            _dataNote = FreeSQLHelper.IsInitialized
                ? "数据库表不可用，当前仅内存显示"
                : "数据库未就绪，当前仅内存显示";
        }

        /// <summary>
        /// 生成某机台某天的 24 小时预设数据（种子 = 机台 + 日期，同一天反复进入结果一致）：
        /// 产量跟着 24 小时节拍走，夜班整体低一档；良率 95.5%~99.5%；
        /// OEE 白班略高于夜班，停机集中在偶尔的换型 / 故障小时。
        /// </summary>
        private List<HistoricalStatHourRecord> BuildPresetRows(DateTime date, string deviceCode, string deviceName)
        {
            List<HistoricalStatHourRecord> rows = new List<HistoricalStatHourRecord>(HoursPerDay);

            int seed = StableHash(deviceCode + "|H|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            Random random = new Random(seed);

            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string dateText = FormatDate(date);

            // 当天的整体水平：好日子 / 差日子拉开差距，趋势图才有看头
            double dayMood = 0.94 + random.NextDouble() * 0.10;      // 0.94~1.04
            double yieldBase = 0.958 + random.NextDouble() * 0.032;   // 95.8%~99.0%

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool isDayShift = IsDayShiftHour(hour);
                double shiftFactor = isDayShift ? 1.0 : 0.82;
                double jitter = 0.90 + random.NextDouble() * 0.20;

                int output = (int)Math.Round(62 * HourFactors[hour] * shiftFactor * dayMood * jitter);
                if (output < 0) output = 0;

                double yield = yieldBase + (random.NextDouble() - 0.5) * 0.012;
                if (yield > 0.999) yield = 0.999;
                if (yield < 0.90) yield = 0.90;

                int good = (int)Math.Round(output * yield);
                if (good > output) good = output;

                double oee = (isDayShift ? 78.0 : 71.0) + (random.NextDouble() - 0.5) * 12.0;
                if (oee > 96) oee = 96;
                if (oee < 45) oee = 45;

                int stopMinutes = 0;

                // 约 8% 的小时有一次停机（换型 / 故障 / 待料）
                if (random.NextDouble() < 0.08)
                {
                    stopMinutes = 5 + random.Next(8) * 5;              // 5~40 分钟
                    double available = Math.Max(0.0, (60.0 - stopMinutes) / 60.0);
                    output = (int)Math.Round(output * available);
                    good = (int)Math.Round(good * available);
                    oee = Math.Max(30, oee * available);
                }

                HistoricalStatHourRecord row = new HistoricalStatHourRecord();
                row.DeviceCode = deviceCode;
                row.RecordDate = dateText;
                row.HourIndex = hour;
                row.Shift = isDayShift ? 0 : 1;
                row.OutputQty = output;
                row.GoodQty = good;
                row.OeePercent = Math.Round(oee, 1);
                row.RunMinutes = 60 - stopMinutes;
                row.StopMinutes = stopMinutes;
                row.CreateTime = now;

                rows.Add(row);
            }

            return rows;
        }

        /// <summary>按天聚合：区间内每天都有一条（没数据的留 0，图上能看出断档）</summary>
        private void BuildDailyStats(DateTime from, DateTime to)
        {
            _days.Clear();

            Dictionary<string, DayStat> map = new Dictionary<string, DayStat>(StringComparer.Ordinal);

            for (DateTime date = from; date <= to; date = date.AddDays(1))
            {
                DayStat stat = new DayStat();
                stat.Date = date;
                stat.DateText = FormatDate(date);
                stat.HasData = false;

                _days.Add(stat);
                map[stat.DateText] = stat;
            }

            // OEE 按产量加权，先累加分子分母
            Dictionary<string, double> oeeWeighted = new Dictionary<string, double>(StringComparer.Ordinal);
            Dictionary<string, double> oeeQty = new Dictionary<string, double>(StringComparer.Ordinal);

            foreach (HistoricalStatHourRecord row in _rows)
            {
                DayStat stat;
                if (string.IsNullOrEmpty(row.RecordDate) || !map.TryGetValue(row.RecordDate, out stat)) continue;

                stat.HasData = true;
                stat.Output += row.OutputQty;
                stat.Good += row.GoodQty;
                stat.RunMinutes += row.RunMinutes;
                stat.StopMinutes += row.StopMinutes;

                if (row.IsDayShift())
                    stat.DayOutput += row.OutputQty;
                else
                    stat.NightOutput += row.OutputQty;

                double weighted;
                oeeWeighted.TryGetValue(row.RecordDate, out weighted);
                oeeWeighted[row.RecordDate] = weighted + row.OeePercent * Math.Max(1, row.OutputQty);

                double qty;
                oeeQty.TryGetValue(row.RecordDate, out qty);
                oeeQty[row.RecordDate] = qty + Math.Max(1, row.OutputQty);
            }

            foreach (DayStat stat in _days)
            {
                stat.Ng = stat.Output - stat.Good;
                stat.Yield = stat.Output <= 0 ? 0 : stat.Good * 100.0 / stat.Output;

                double weighted;
                double qty;

                if (oeeQty.TryGetValue(stat.DateText, out qty) && qty > 0
                    && oeeWeighted.TryGetValue(stat.DateText, out weighted))
                {
                    stat.Oee = weighted / qty;
                }
                else
                {
                    stat.Oee = 0;
                }
            }

            // 默认选中：最后一个有数据的天
            if (string.IsNullOrEmpty(_selectedDate))
            {
                for (int i = _days.Count - 1; i >= 0; i--)
                {
                    if (_days[i].HasData)
                    {
                        _selectedDate = _days[i].DateText;
                        break;
                    }
                }
            }
            else
            {
                DayStat found;
                if (!map.TryGetValue(_selectedDate, out found)) _selectedDate = string.Empty;
            }

            if (string.IsNullOrEmpty(_selectedDate) && _days.Count > 0)
            {
                _selectedDate = _days[_days.Count - 1].DateText;
            }
        }

        #endregion

        #region 界面刷新

        /// <summary>KPI：总产量 / 日均 / 良率 / OEE / 最好最差日</summary>
        private void UpdateKpi()
        {
            double output = 0;
            double good = 0;
            double oeeWeighted = 0;
            double oeeQty = 0;
            int activeDays = 0;

            DayStat best = null;
            DayStat worst = null;

            foreach (DayStat day in _days)
            {
                output += day.Output;
                good += day.Good;

                if (day.Output > 0)
                {
                    oeeWeighted += day.Oee * day.Output;
                    oeeQty += day.Output;
                }

                if (!day.HasData) continue;
                activeDays++;

                if (best == null || day.Yield > best.Yield) best = day;
                if (worst == null || day.Yield < worst.Yield) worst = day;
            }

            double avg = activeDays <= 0 ? 0 : output / activeDays;
            double yield = output <= 0 ? 0 : good * 100.0 / output;
            double oee = oeeQty <= 0 ? 0 : oeeWeighted / oeeQty;

            lblKpiValue1.Text = output.ToString("N0");
            lblKpiValue2.Text = avg.ToString("N0");
            lblKpiValue3.Text = output <= 0 ? "—" : yield.ToString("N2") + "%";
            lblKpiValue4.Text = oeeQty <= 0 ? "—" : oee.ToString("N1") + "%";

            if (best == null)
            {
                lblKpiValue5.Text = "—";
            }
            else
            {
                lblKpiValue5.Text = string.Format("最好 {0} {1:0.0}%\n最差 {2} {3:0.0}%",
                    best.Date.ToString("MM-dd"), best.Yield,
                    worst.Date.ToString("MM-dd"), worst.Yield);
            }

            lblKpiCaption1.Text = string.Format("区间总产量（{0} 天，件）", activeDays);
        }

        /// <summary>按日汇总表</summary>
        private void BindDaily()
        {
            _suppressEvents = true;
            try
            {
                gridDaily.SuspendLayout();
                gridDaily.Rows.Clear();

                int selectIndex = -1;
                double maxOutput = 0;

                foreach (DayStat day in _days)
                {
                    if (day.Output > maxOutput) maxOutput = day.Output;
                }

                for (int i = 0; i < _days.Count; i++)
                {
                    DayStat day = _days[i];

                    int index = gridDaily.Rows.Add(
                        day.DateText,
                        day.DayOutput.ToString("N0"),
                        day.NightOutput.ToString("N0"),
                        day.Output.ToString("N0"),
                        day.Ng.ToString("N0"),
                        day.Output <= 0 ? "—" : day.Yield.ToString("0.00") + "%",
                        day.Output <= 0 ? "—" : day.Oee.ToString("0.0") + "%",
                        day.RunMinutes.ToString("N0"),
                        day.StopMinutes.ToString("N0"));

                    DataGridViewRow gridRow = gridDaily.Rows[index];

                    if (!day.HasData)
                    {
                        gridRow.DefaultCellStyle.ForeColor = TextFaint;
                    }
                    else
                    {
                        if (day.Yield < 96)
                        {
                            gridRow.Cells["colYield"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                        }
                        if (day.StopMinutes >= 30)
                        {
                            gridRow.Cells["colStop"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                        }

                        // 产量最高的那天加一条左侧标记（用单元格颜色区分）
                        if (maxOutput > 0 && day.Output >= maxOutput)
                        {
                            gridRow.Cells["colTotal"].Style.ForeColor = Color.FromArgb(51, 112, 255);
                            gridRow.Cells["colTotal"].Style.Font =
                                new Font(gridDaily.Font, FontStyle.Bold);
                        }
                    }

                    if (day.DateText == _selectedDate) selectIndex = index;
                }

                if (selectIndex >= 0)
                {
                    gridDaily.CurrentCell = gridDaily.Rows[selectIndex].Cells[0];
                    gridDaily.Rows[selectIndex].Selected = true;
                }

                MarkSelectedDay();

                gridDaily.ResumeLayout();
            }
            finally
            {
                _suppressEvents = false;
            }
        }

        /// <summary>右侧逐小时明细：只画选中日期的 24 行</summary>
        private void BindHourly()
        {
            gridHourly.SuspendLayout();
            gridHourly.Rows.Clear();

            if (string.IsNullOrEmpty(_selectedDate))
            {
                lblHourlyTitle.Text = "小时明细";
                gridHourly.ResumeLayout();
                return;
            }

            List<HistoricalStatHourRecord> rows = new List<HistoricalStatHourRecord>();
            foreach (HistoricalStatHourRecord row in _rows)
            {
                if (row.RecordDate == _selectedDate) rows.Add(row);
            }

            rows.Sort(delegate (HistoricalStatHourRecord a, HistoricalStatHourRecord b)
            {
                return a.HourIndex.CompareTo(b.HourIndex);
            });

            foreach (HistoricalStatHourRecord row in rows)
            {
                double yield = row.OutputQty <= 0 ? 0 : row.GoodQty * 100.0 / row.OutputQty;

                int index = gridHourly.Rows.Add(
                    string.Format("{0:00}:00", row.HourIndex),
                    row.IsDayShift() ? "白班" : "夜班",
                    row.OutputQty.ToString("N0"),
                    row.OutputQty <= 0 ? "—" : yield.ToString("0.0") + "%",
                    row.OeePercent.ToString("0.0") + "%",
                    row.StopMinutes.ToString("N0"));

                DataGridViewRow gridRow = gridHourly.Rows[index];

                if (row.IsDayShift())
                {
                    gridRow.Cells["colHourShift"].Style.ForeColor = DayColor;
                }
                else
                {
                    gridRow.Cells["colHourShift"].Style.ForeColor = NightColor;
                }

                if (row.StopMinutes > 0)
                {
                    gridRow.Cells["colHourStop"].Style.ForeColor = Color.FromArgb(200, 60, 60);
                }
            }

            lblHourlyTitle.Text = string.Format("小时明细（{0}）", _selectedDate);

            gridHourly.ResumeLayout();
        }

        /// <summary>状态条：区间 + 口径 + 数据来源</summary>
        private void UpdateStatus(DateTime from, DateTime to)
        {
            double output = 0;
            double good = 0;
            double oeeWeighted = 0;
            double oeeQty = 0;
            int activeDays = 0;

            foreach (DayStat day in _days)
            {
                output += day.Output;
                good += day.Good;

                if (day.Output > 0)
                {
                    oeeWeighted += day.Oee * day.Output;
                    oeeQty += day.Output;
                }

                if (day.HasData) activeDays++;
            }

            double yield = output <= 0 ? 0 : good * 100.0 / output;
            double oee = oeeQty <= 0 ? 0 : oeeWeighted / oeeQty;

            string source = _fromDatabase
                ? string.Format("数据来源：{0}（{1} 条）", TableName, _rows.Count)
                : "数据来源：" + (_dataNote.Length > 0 ? _dataNote : "内存预设数据");

            lblStatus.Text = string.Format("{0:yyyy-MM-dd} ~ {1:yyyy-MM-dd} · {2} · {3}/{4} 天有数据 · 产量 {5:N0} 件 · 良率 {6:N2}% · OEE {7:N1}% · {8}",
                from, to, SelectedDeviceName, activeDays, _days.Count, output, yield, oee, source);

            lblHint.Text = string.Format("共 {0} 天 · 白班 08:00-19:59 ／ 夜班 20:00-07:59", _days.Count);
        }

        private void ClearView(string message)
        {
            _rows.Clear();
            _days.Clear();
            _selectedDate = string.Empty;

            _suppressEvents = true;
            gridDaily.Rows.Clear();
            _suppressEvents = false;
            gridHourly.Rows.Clear();

            lblKpiValue1.Text = "-";
            lblKpiValue2.Text = "-";
            lblKpiValue3.Text = "-";
            lblKpiValue4.Text = "-";
            lblKpiValue5.Text = "-";
            lblHourlyTitle.Text = "小时明细";

            InvalidateCharts();

            lblStatus.Text = message ?? string.Empty;
        }

        private void InvalidateCharts()
        {
            canvasOutput.Invalidate();
            canvasRate.Invalidate();
            canvasShift.Invalidate();
        }

        #endregion

        #region 图表绘制

        /// <summary>堆叠柱状图：每日产量 = 白班 + 夜班</summary>
        private void CanvasOutput_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasOutput.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            Rectangle plot = GetPlotArea(bounds);
            if (plot.Width <= 20 || plot.Height <= 20 || _days.Count == 0) return;

            int maxValue = 0;
            foreach (DayStat day in _days)
            {
                if (day.DayNightTotal > maxValue) maxValue = day.DayNightTotal;
            }

            int scaleMax = StepCeiling(maxValue, 4);

            DrawGridAndYAxis(g, plot, 0, scaleMax, 4, "N0");

            float slot = plot.Width / (float)_days.Count;
            float barWidth = Math.Max(2f, Math.Min(26f, slot * 0.62f));

            int labelStep = Math.Max(1, (int)Math.Ceiling(_days.Count / 9.0));
            int lastLabelX = int.MinValue;

            for (int i = 0; i < _days.Count; i++)
            {
                DayStat day = _days[i];

                int dayHeight = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * day.DayOutput / (double)scaleMax);
                int nightHeight = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * day.NightOutput / (double)scaleMax);

                float x = plot.Left + slot * i + (slot - barWidth) / 2f;

                if (dayHeight > 0)
                {
                    using (Brush brush = new SolidBrush(DayColor))
                    {
                        FillRoundedBar(g, new RectangleF(x, plot.Bottom - dayHeight, barWidth, dayHeight), 2.5f, brush);
                    }
                }

                if (nightHeight > 0)
                {
                    using (Brush brush = new SolidBrush(NightColor))
                    {
                        g.FillRectangle(brush, x, plot.Bottom - dayHeight - nightHeight, barWidth, nightHeight);
                    }
                }

                // 选中日的柱子加深描边
                if (!string.IsNullOrEmpty(_selectedDate) && day.DateText == _selectedDate && day.DayNightTotal > 0)
                {
                    using (Pen pen = new Pen(Color.FromArgb(48, 49, 51), 1.2f))
                    {
                        g.DrawRectangle(pen, x, plot.Bottom - dayHeight - nightHeight, barWidth, dayHeight + nightHeight);
                    }
                }

                if (i == _hoverDay)
                {
                    using (Pen pen = new Pen(Color.FromArgb(120, 130, 145), 1f))
                    {
                        g.DrawRectangle(pen, x - 1, plot.Bottom - dayHeight - nightHeight - 1,
                            barWidth + 2, dayHeight + nightHeight + 2);
                    }
                }

                if (i % labelStep == 0 || i == _days.Count - 1)
                {
                    int labelX = (int)(plot.Left + slot * i) - 16;

                    // 最后一个标签可能和上一个挤在一起（"12-14" 与 "12-15" 连成一片），离太近就不画
                    if (labelX - lastLabelX >= 34)
                    {
                        TextRenderer.DrawText(g, day.Date.ToString("MM-dd"), _axisFont ?? Font,
                            new Rectangle(labelX, plot.Bottom + 3, (int)Math.Max(slot + 30, 34), 16), TextFaint,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                        lastLabelX = labelX;
                    }
                }
            }

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(DayColor, "白班"),
                new LegendEntry(NightColor, "夜班")
            });

            if (maxValue <= 0)
            {
                DrawEmptyText(g, plot, "暂无产量数据，点「生成演示数据」");
            }
        }

        /// <summary>折线图：每日良率 / OEE（同一坐标轴，纵轴按数据范围自适应）</summary>
        private void CanvasRate_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasRate.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            // 右侧留 44 给 OEE 的右轴刻度
            Rectangle plot = GetPlotArea(bounds, 44, ChartTop);
            if (plot.Width <= 20 || plot.Height <= 20 || _days.Count == 0) return;

            double yieldMin = 100;
            double yieldMax = 0;
            double oeeMin = 100;
            double oeeMax = 0;

            foreach (DayStat day in _days)
            {
                if (day.Output <= 0) continue;

                if (day.Yield < yieldMin) yieldMin = day.Yield;
                if (day.Yield > yieldMax) yieldMax = day.Yield;
                if (day.Oee < oeeMin) oeeMin = day.Oee;
                if (day.Oee > oeeMax) oeeMax = day.Oee;
            }

            if (yieldMax <= 0 && oeeMax <= 0)
            {
                DrawGridAndYAxis(g, plot, 90, 100, 4, "0");
                DrawEmptyText(g, plot, "暂无良率数据");
                return;
            }

            // 良率与 OEE 量级相差太大（96% vs 74%），同轴会把良率压成一条直线：
            // 左轴给良率（跨度至少 10 个点），右轴给 OEE（跨度至少 20 个点），两条线都看得清起伏。
            double yAxisMin = Math.Max(0, Math.Floor((yieldMin - 1.5) / 5.0) * 5.0);
            double yAxisMax = Math.Min(100, Math.Ceiling((yieldMax + 1.5) / 5.0) * 5.0);
            if (yAxisMax - yAxisMin < 10)
            {
                yAxisMax = Math.Min(100, yAxisMin + 10);
                if (yAxisMax - yAxisMin < 10) yAxisMin = Math.Max(0, yAxisMax - 10);
            }

            double oAxisMin = Math.Max(0, Math.Floor((oeeMin - 4) / 10.0) * 10.0);
            double oAxisMax = Math.Min(100, Math.Ceiling((oeeMax + 4) / 10.0) * 10.0);
            if (oAxisMax - oAxisMin < 20)
            {
                oAxisMax = Math.Min(100, oAxisMin + 20);
                if (oAxisMax - oAxisMin < 20) oAxisMin = Math.Max(0, oAxisMax - 20);
            }

            DrawGridAndYAxis(g, plot, yAxisMin, yAxisMax, 4, "0.#");
            DrawRightAxis(g, plot, oAxisMin, oAxisMax, 4, "0.#");

            float slot = plot.Width / (float)_days.Count;
            int labelStep = Math.Max(1, (int)Math.Ceiling(_days.Count / 9.0));
            int lastLabelX = int.MinValue;

            for (int i = 0; i < _days.Count; i++)
            {
                if (i % labelStep != 0 && i != _days.Count - 1) continue;

                int labelX = (int)(plot.Left + slot * i) - 16;
                if (labelX - lastLabelX < 34) continue;

                TextRenderer.DrawText(g, _days[i].Date.ToString("MM-dd"), _axisFont ?? Font,
                    new Rectangle(labelX, plot.Bottom + 3,
                        (int)Math.Max(slot + 30, 34), 16), TextFaint,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                lastLabelX = labelX;
            }

            // 先画 OEE（右轴），再画良率（左轴），良率在上层
            DrawRateLine(g, plot, slot, oAxisMin, oAxisMax, false);
            DrawRateLine(g, plot, slot, yAxisMin, yAxisMax, true);

            // 图例让出右边的 OEE 刻度位，不要压住轴的顶端数字
            Rectangle legendArea = new Rectangle(bounds.X, bounds.Y, bounds.Width - 44, bounds.Height);

            DrawLegend(g, legendArea, new[]
            {
                new LegendEntry(YieldColor, "良率%·左"),
                new LegendEntry(OeeColor, "OEE%·右")
            });
        }

        /// <summary>右侧纵轴刻度（双轴图的第二根轴，颜色跟着对应的线走）</summary>
        private void DrawRightAxis(Graphics g, Rectangle plot, double min, double max, int divisions, string format)
        {
            if (max <= min) max = min + divisions;
            if (divisions <= 0) divisions = 4;

            double span = max - min;

            for (int i = 0; i <= divisions; i++)
            {
                double value = max - span * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString(format), _axisFont ?? Font,
                    new Rectangle(plot.Right + 5, y - 9, 38, 18), Color.FromArgb(190, 120, 20),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>良率 / OEE 折线（isYield=true 画良率，否则画 OEE）；没有数据的天断开</summary>
        private void DrawRateLine(Graphics g, Rectangle plot, float slot, double axisMin, double axisMax, bool isYield)
        {
            double span = axisMax - axisMin;
            if (span <= 0) return;

            Color color = isYield ? YieldColor : OeeColor;

            List<PointF> current = new List<PointF>();
            List<List<PointF>> segments = new List<List<PointF>>();

            for (int i = 0; i < _days.Count; i++)
            {
                DayStat day = _days[i];

                if (day.Output <= 0)
                {
                    if (current.Count > 0)
                    {
                        segments.Add(current);
                        current = new List<PointF>();
                    }
                    continue;
                }

                double value = isYield ? day.Yield : day.Oee;
                float x = plot.Left + slot * i + slot / 2f;
                float y = plot.Bottom - (float)(plot.Height * (value - axisMin) / span);

                current.Add(new PointF(x, y));

                if (i == _hoverDay)
                {
                    using (Pen halo = new Pen(Color.FromArgb(90, color), 5f))
                    {
                        g.DrawEllipse(halo, x - 4f, y - 4f, 8f, 8f);
                    }
                }
            }

            if (current.Count > 0) segments.Add(current);

            using (Pen line = new Pen(color, 1.9f))
            using (Brush dot = new SolidBrush(color))
            using (Brush inner = new SolidBrush(Color.White))
            {
                foreach (List<PointF> segment in segments)
                {
                    if (segment.Count > 1) g.DrawLines(line, segment.ToArray());

                    foreach (PointF point in segment)
                    {
                        g.FillEllipse(dot, point.X - 3f, point.Y - 3f, 6f, 6f);
                        g.FillEllipse(inner, point.X - 1.2f, point.Y - 1.2f, 2.4f, 2.4f);
                    }
                }
            }
        }

        /// <summary>饼图：区间内白班 / 夜班产量占比</summary>
        private void CanvasShift_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasShift.ClientRectangle;
            if (bounds.Width < 100 || bounds.Height < 90) return;

            g.Clear(Color.White);

            double dayOutput = 0;
            double nightOutput = 0;

            foreach (DayStat day in _days)
            {
                dayOutput += day.DayOutput;
                nightOutput += day.NightOutput;
            }

            double total = dayOutput + nightOutput;

            int legendHeight = 2 * 22 + 6;
            int diameter = Math.Min(bounds.Width - 20, bounds.Height - legendHeight - 6);
            if (diameter < 60) diameter = Math.Min(bounds.Width - 12, bounds.Height - legendHeight);
            if (diameter <= 20) return;

            RectangleF outer = new RectangleF(
                (bounds.Width - diameter) / 2f,
                (bounds.Height - legendHeight - diameter) / 2f + 2f,
                diameter, diameter);

            if (total <= 0.0001)
            {
                using (Pen ring = new Pen(DimColorStatic, Math.Max(6f, diameter / 8f)))
                {
                    g.DrawEllipse(ring, outer);
                }
                DrawEmptyText(g, bounds, "暂无产量数据");
                return;
            }

            float daySweep = (float)(360.0 * dayOutput / total);

            using (Brush white = new SolidBrush(Color.White))
            {
                using (Brush dayBrush = new SolidBrush(DayColor))
                {
                    g.FillPie(dayBrush, outer.X, outer.Y, outer.Width, outer.Height, -90f, daySweep);
                }

                using (Brush nightBrush = new SolidBrush(NightColor))
                {
                    g.FillPie(nightBrush, outer.X, outer.Y, outer.Width, outer.Height, -90f + daySweep, 360f - daySweep);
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
                TextRenderer.DrawText(g, "件", _axisFont ?? Font,
                    new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.56f), (int)hole.Width, 16),
                    TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // 图例：两行单列
            int legendTop = bounds.Height - legendHeight + 2;
            string[] names = { "白班", "夜班" };
            double[] values = { dayOutput, nightOutput };
            Color[] colors = { DayColor, NightColor };

            for (int i = 0; i < 2; i++)
            {
                int y = legendTop + i * 22;

                using (Brush brush = new SolidBrush(colors[i]))
                {
                    g.FillRectangle(brush, 10, y + 5, 10, 10);
                }

                double percent = values[i] * 100.0 / total;
                string text = string.Format("{0} {1:N0} 件（{2:0.#}%）", names[i], values[i], percent);

                TextRenderer.DrawText(g, text, _legendFont ?? Font,
                    new Rectangle(26, y, bounds.Width - 32, 20),
                    Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        private static readonly Color DimColorStatic = Color.FromArgb(226, 229, 235);

        #endregion

        #region 鼠标交互

        /// <summary>鼠标在产量图上移动：提示该日汇总</summary>
        private void CanvasOutput_MouseMove(object sender, MouseEventArgs e)
        {
            int index = HitTestDay(canvasOutput.ClientRectangle, e.X, e.Y);
            if (index < 0)
            {
                SetHoverDay(-1);
                return;
            }

            SetHoverDay(index);

            DayStat day = _days[index];

            toolTip1.SetToolTip(canvasOutput, string.Format(
                "{0:yyyy-MM-dd}\n白班 {1:N0} 件 · 夜班 {2:N0} 件 · 合计 {3:N0} 件\n良率 {4:0.00}% · OEE {5:0.0}% · 停机 {6:N0} 分",
                day.Date, day.DayOutput, day.NightOutput, day.Output,
                day.Yield, day.Oee, day.StopMinutes));
        }

        private void CanvasOutput_MouseLeave(object sender, EventArgs e)
        {
            SetHoverDay(-1);
            toolTip1.SetToolTip(canvasOutput, string.Empty);
        }

        /// <summary>点柱子：把按日汇总选到这一天，右侧同步显示逐小时</summary>
        private void CanvasOutput_MouseClick(object sender, MouseEventArgs e)
        {
            int index = HitTestDay(canvasOutput.ClientRectangle, e.X, e.Y);
            if (index < 0) return;

            string date = _days[index].DateText;

            for (int i = 0; i < gridDaily.Rows.Count; i++)
            {
                if (Convert.ToString(gridDaily.Rows[i].Cells["colDate"].Value) == date)
                {
                    gridDaily.CurrentCell = gridDaily.Rows[i].Cells[0];
                    gridDaily.Rows[i].Selected = true;
                    break;
                }
            }
        }

        /// <summary>命中的日期序号：横向落在某天柱子范围内就算命中</summary>
        private int HitTestDay(Rectangle bounds, int x, int y)
        {
            Rectangle plot = GetPlotArea(bounds);
            if (plot.Width <= 0 || _days.Count == 0) return -1;
            if (x < plot.Left || x > plot.Right || y < plot.Top || y > plot.Bottom) return -1;

            int index = (int)((x - plot.Left) / (plot.Width / (float)_days.Count));
            if (index < 0) index = 0;
            if (index >= _days.Count) index = _days.Count - 1;

            return index;
        }

        private void SetHoverDay(int index)
        {
            if (_hoverDay == index) return;
            _hoverDay = index;
            canvasOutput.Invalidate();
            canvasRate.Invalidate();
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：删掉区间内记录后重建并写库（库不可用时只重建内存）</summary>
        private void OnDemoClick(object sender, EventArgs e)
        {
            if (cboDevice.SelectedItem == null)
            {
                MessageBox.Show(this, "请先选择机台。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime from;
            DateTime to;
            NormalizeRange(out from, out to);

            string deviceCode = SelectedDeviceCode;

            int days = (int)(to - from).TotalDays + 1;

            DialogResult confirm = MessageBox.Show(this,
                string.Format("将为「{0}」重新生成 {1:yyyy-MM-dd} ~ {2:yyyy-MM-dd}（{3} 天 × 24 小时）的预设数据，\r\n该区间内这台设备的原有统计记录会被删除。继续吗？",
                    SelectedDeviceName, from, to, days),
                "生成演示数据", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirm != DialogResult.OK) return;

            bool written = false;

            if (EnsureTable())
            {
                try
                {
                    // 逐天删，避免把整个设备的其它区间记录一起删掉
                    for (DateTime date = from; date <= to; date = date.AddDays(1))
                    {
                        string dateText = FormatDate(date);
                        FreeSQLHelper.Delete<HistoricalStatHourRecord>(
                            r => r.DeviceCode == deviceCode && r.RecordDate == dateText);
                    }

                    List<HistoricalStatHourRecord> preset = new List<HistoricalStatHourRecord>();
                    for (DateTime date = from; date <= to; date = date.AddDays(1))
                    {
                        preset.AddRange(BuildPresetRows(date, deviceCode, SelectedDeviceName));
                    }

                    written = FreeSQLHelper.InsertBatch(preset) > 0;

                    LogHelper.Info(string.Format("历史统计生成演示数据：{0} {1:yyyy-MM-dd}~{2:yyyy-MM-dd}，{3} 条，{4}",
                        deviceCode, from, to, preset.Count, written ? "已写库" : "写库失败"), LogCategory);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("生成历史演示数据失败：" + ex.Message, LogCategory);
                }
            }

            _selectedDate = string.Empty;
            QueryData();

            MessageBox.Show(this,
                string.Format("已生成 {0:yyyy-MM-dd} ~ {1:yyyy-MM-dd} 的历史预设数据（{2} 天）。{3}",
                    from, to, days,
                    written ? "已写入数据库。" : "数据库不可用，当前仅内存显示。"),
                "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>导出 CSV：按日汇总 + 选中日期的逐小时明细</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_days.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据，请先查询或生成演示数据。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime from;
            DateTime to;
            NormalizeRange(out from, out to);

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = string.Format("历史统计_{0}_{1:yyyyMMdd}-{2:yyyyMMdd}.csv",
                    SelectedDeviceCode, from, to);
                dialog.Title = "导出历史统计";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();

                    builder.AppendLine("历史统计");
                    builder.AppendLine("统计区间," + from.ToString("yyyy-MM-dd") + " ~ " + to.ToString("yyyy-MM-dd"));
                    builder.AppendLine("机台," + Csv(SelectedDeviceName) + "（" + Csv(SelectedDeviceCode) + "）");
                    builder.AppendLine("数据来源," + Csv(_fromDatabase ? TableName : "内存预设数据"));
                    builder.AppendLine();

                    builder.AppendLine("日期,白班(件),夜班(件),合计(件),良品(件),不良(件),良率(%),OEE(%),运行(分),停机(分)");

                    double sumOutput = 0;
                    double sumGood = 0;
                    double oeeWeighted = 0;
                    double oeeQty = 0;

                    foreach (DayStat day in _days)
                    {
                        sumOutput += day.Output;
                        sumGood += day.Good;

                        if (day.Output > 0)
                        {
                            oeeWeighted += day.Oee * day.Output;
                            oeeQty += day.Output;
                        }

                        builder.AppendLine(string.Join(",", new[]
                        {
                            day.DateText,
                            day.DayOutput.ToString(),
                            day.NightOutput.ToString(),
                            day.Output.ToString(),
                            day.Good.ToString(),
                            day.Ng.ToString(),
                            day.Output <= 0 ? "" : day.Yield.ToString("0.00"),
                            day.Output <= 0 ? "" : day.Oee.ToString("0.0"),
                            day.RunMinutes.ToString(),
                            day.StopMinutes.ToString()
                        }));
                    }

                    builder.AppendLine();
                    builder.AppendLine(string.Format("区间合计,产量 {0},良品 {1},良率 {2:0.00}%,OEE {3:0.0}%",
                        sumOutput, sumGood,
                        sumOutput <= 0 ? 0 : sumGood * 100.0 / sumOutput,
                        oeeQty <= 0 ? 0 : oeeWeighted / oeeQty));

                    if (!string.IsNullOrEmpty(_selectedDate))
                    {
                        builder.AppendLine();
                        builder.AppendLine(_selectedDate + " 小时明细");
                        builder.AppendLine("时间段,班次,产量(件),良品(件),良率(%),OEE(%),停机(分)");

                        List<HistoricalStatHourRecord> rows = new List<HistoricalStatHourRecord>();
                        foreach (HistoricalStatHourRecord row in _rows)
                        {
                            if (row.RecordDate == _selectedDate) rows.Add(row);
                        }

                        rows.Sort(delegate (HistoricalStatHourRecord a, HistoricalStatHourRecord b)
                        {
                            return a.HourIndex.CompareTo(b.HourIndex);
                        });

                        foreach (HistoricalStatHourRecord row in rows)
                        {
                            double yield = row.OutputQty <= 0 ? 0 : row.GoodQty * 100.0 / row.OutputQty;

                            builder.AppendLine(string.Join(",", new[]
                            {
                                Csv(string.Format("{0:00}:00-{0:00}:59", row.HourIndex)),
                                row.IsDayShift() ? "白班" : "夜班",
                                row.OutputQty.ToString(),
                                row.GoodQty.ToString(),
                                row.OutputQty <= 0 ? "" : yield.ToString("0.0"),
                                row.OeePercent.ToString("0.0"),
                                row.StopMinutes.ToString()
                            }));
                        }
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    LogHelper.Info("历史统计导出：" + dialog.FileName, LogCategory);

                    MessageBox.Show(this, "已导出到：\r\n" + dialog.FileName, "导出完成",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "历史统计导出失败", LogCategory);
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

        /// <summary>坐标区（扣除轴与标题占位）</summary>
        private Rectangle GetPlotArea(Rectangle bounds)
        {
            return GetPlotArea(bounds, ChartRight, ChartTop);
        }

        /// <summary>坐标区（可单独指定右边距 / 上边距，双轴图右边要留刻度位）</summary>
        private static Rectangle GetPlotArea(Rectangle bounds, int rightMargin, int topMargin)
        {
            return new Rectangle(
                ChartLeft, topMargin,
                bounds.Width - ChartLeft - Math.Max(0, rightMargin),
                bounds.Height - topMargin - ChartBottom);
        }

        /// <summary>网格 + 左边 Y 轴刻度（支持自定义数值范围）</summary>
        private void DrawGridAndYAxis(Graphics g, Rectangle plot, double min, double max, int divisions, string format)
        {
            if (max <= min) max = min + divisions;
            if (divisions <= 0) divisions = 4;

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

                TextRenderer.DrawText(g, value.ToString(format), _axisFont ?? Font,
                    new Rectangle(0, y - 9, ChartLeft - 6, 18), TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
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

        /// <summary>小时是否属于白班（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= DayShiftStartHour && hour <= DayShiftEndHour;
        }

        /// <summary>yyyy-MM-dd</summary>
        private static string FormatDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        /// <summary>把 yyyy-MM-dd 解析成日期（失败返回 false）</summary>
        private static bool TryParseDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date);
        }

        /// <summary>Y 轴上限（整数）：把最大值按 4 段取整到 1/2/3/5/10 的倍数</summary>
        private static int StepCeiling(int value, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (value <= 0) return divisions;

            int step = (int)Math.Ceiling(value / (double)divisions);
            return NiceStep(step) * divisions;
        }

        /// <summary>
        /// 把步长往上取成“好看”的数：1 / 1.2 / 1.5 / 2 / 2.5 / 3 / 4 / 5 / 6 / 8 / 10 × 10^n。
        /// 因子取细一些（例如 245 → 250），否则 980 会被抬到 1200，柱子会显得很矮。
        /// </summary>
        private static int NiceStep(int value)
        {
            if (value <= 1) return 1;

            int magnitude = (int)Math.Pow(10, Math.Floor(Math.Log10(value)));
            double[] factors = { 1, 1.2, 1.5, 2, 2.5, 3, 4, 5, 6, 8, 10 };

            foreach (double factor in factors)
            {
                int step = (int)Math.Round(factor * magnitude);
                if (value <= step) return step;
            }
            return 10 * magnitude;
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
