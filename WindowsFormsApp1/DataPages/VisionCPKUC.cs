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
    /// 视觉CPK（视觉 CPK：视觉检测尺寸的均值、标准差与 CPK 能力分析。页的“视觉CPK”按钮）。
    ///
    /// 页面构成（数据全部来自 tb_vision_cpk_record，缺表自动建）：
    ///   1) 筛选条：日期 / 机台 / 检测项 / 班次 + 查询 / 刷新 / 生成演示数据 / 导出CSV；
    ///   2) KPI 5 卡：样本数、均值 μ、组内标准差 σ、CPK（含等级）、超差件与预估不良率；
    ///   3) 三张自绘图表：
    ///      - 24 小时均值趋势（Xbar）：均值折线 + 规格上下限 + 目标值 + ±3σ 带，用来判断“有没有漂移”；
    ///      - CPK 分级趋势：每小时一根柱，按 ≥1.33 / 1.00~1.33 / &lt;1.00 上色，一眼看出哪几个小时能力掉下去；
    ///      - 分布能力图：按合并均值/σ 画正态曲线，规格内的面积上绿色、超差区域上红色，右侧标注 Cp/Cpk/ppm；
    ///   4) 小时明细表（可点表头排序、口径外灰化、底部合计行）；
    ///   5) 运行日志（分级着色）与状态条（当前口径、数据来源）。
    ///
    /// 统计口径（全项目统一）：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59，班次一律由 hour_index 现算，不信库里的 shift 列；
    ///   - CPK = min(USL-μ, μ-LSL) / (3σ)，Cp = (USL-LSL) / (6σ)；
    ///   - σ 用各小时标准差的合并值（组内变差，自由度 Σ(n_i-1)），不含小时之间的均值漂移——
    ///     这样算出来的才是“过程能力”，而不是把漂移也算成能力不足。
    ///
    /// 代码分成两个文件（和本项目其它页面一致）：
    ///   - VisionCPKUC.Designer.cs：控件声明 / 坐标 / 属性 / 事件绑定，VS 设计器可直接拖；
    ///   - 本文件：初始化、查询、统计、自绘图表、导出、日志。
    /// </summary>
    public partial class VisionCPKUC : SubPageBase
    {
        #region 常量与配色

        /// <summary>一天固定 24 个小时槽</summary>
        private const int HoursPerDay = 24;

        /// <summary>CPK 优秀线（过程能力充足）</summary>
        private const double TargetCpk = 1.33;

        /// <summary>CPK 及格线（能力勉强，需要整改）</summary>
        private const double MinCpk = 1.00;

        /// <summary>日志面板最多保留的行数，防止长时间运行后 RichTextBox 变卡</summary>
        private const int MaxLogLines = 400;

        /// <summary>写 LogHelper 文件日志时用的模块名</summary>
        private const string LogCategory = "VisionCPK";

        // 边框、文字、网格
        private static readonly Color MainText = Color.FromArgb(48, 49, 51);
        private static readonly Color SubText = Color.FromArgb(110, 114, 122);
        private static readonly Color AxisColor = Color.FromArgb(140, 145, 153);
        private static readonly Color GridColor = Color.FromArgb(232, 235, 240);
        private static readonly Color BorderColor = Color.FromArgb(224, 228, 234);

        // 业务色：均值蓝、能力绿、警戒橙、超差红
        private static readonly Color MeanColor = Color.FromArgb(37, 99, 235);
        private static readonly Color BandColor = Color.FromArgb(22, 37, 99, 235);
        private static readonly Color GoodColor = Color.FromArgb(22, 163, 74);
        private static readonly Color WarnColor = Color.FromArgb(217, 119, 6);
        private static readonly Color BadColor = Color.FromArgb(220, 38, 38);
        private static readonly Color SpecColor = Color.FromArgb(220, 38, 38);
        private static readonly Color TargetColor = Color.FromArgb(148, 163, 184);

        // 口径外的“灰化”色：不参与统计，但保留在图上做参照
        private static readonly Color DimMeanColor = Color.FromArgb(186, 196, 210);
        private static readonly Color DimBarColor = Color.FromArgb(228, 232, 238);
        private static readonly Color DimTextColor = Color.FromArgb(178, 184, 192);

        #endregion

        #region 内部类型

        /// <summary>下拉框里的机台项：Id=0 代表「全部机台」</summary>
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

        /// <summary>
        /// 检测项预设：名称 + 目标值 + 公差带 + 单位。
        /// 真实规格应来自工艺卡/配方，这里给一套焊接视觉常用项做默认值，
        /// 库里已有记录时以记录里的 USL/LSL 为准（preset 只用来生成演示数据）。
        /// </summary>
        private sealed class ItemSpec
        {
            public ItemSpec(string name, string unit, double target, double tolerance)
            {
                Name = name;
                Unit = unit;
                Target = target;
                Tolerance = tolerance;
            }

            public string Name { get; private set; }
            public string Unit { get; private set; }
            public double Target { get; private set; }
            public double Tolerance { get; private set; }

            /// <summary>规格上限</summary>
            public double UpperLimit { get { return Target + Tolerance / 2.0; } }

            /// <summary>规格下限</summary>
            public double LowerLimit { get { return Target - Tolerance / 2.0; } }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>一组样本的统计结果（整页口径 / 白班 / 夜班各算一次）</summary>
        private sealed class ScopeStats
        {
            public int Count;
            public int Hours;
            public int OutOfSpec;
            public double Mean;
            public double Sigma;
            public double Cp;
            public double Cpk;
            public double Ppm;

            /// <summary>能力等级：0 优秀 / 1 勉强可用 / 2 不足 / 3 无数据</summary>
            public int Grade
            {
                get
                {
                    if (Count <= 0) return 3;
                    if (Cpk >= TargetCpk) return 0;
                    if (Cpk >= MinCpk) return 1;
                    return 2;
                }
            }

            public string GradeName
            {
                get
                {
                    switch (Grade)
                    {
                        case 0: return "能力充足";
                        case 1: return "勉强可用";
                        case 2: return "能力不足";
                        default: return "无数据";
                    }
                }
            }

            public Color GradeColor
            {
                get
                {
                    switch (Grade)
                    {
                        case 0: return GoodColor;
                        case 1: return WarnColor;
                        case 2: return BadColor;
                        default: return DimTextColor;
                    }
                }
            }
        }

        /// <summary>日志级别，决定日志面板里的颜色</summary>
        private enum LogLevel
        {
            Info,
            Success,
            Warn,
            Error
        }

        /// <summary>图例条目</summary>
        private sealed class LegendEntry
        {
            public LegendEntry(string text, Color color, bool dashed)
            {
                Text = text;
                Color = color;
                Dashed = dashed;
            }

            public string Text { get; private set; }
            public Color Color { get; private set; }
            public bool Dashed { get; private set; }
        }

        #endregion

        #region 字段

        /// <summary>启用状态的机台（下拉框数据源，Id=0 的「全部机台」在填充时插入）</summary>
        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>检测项预设（顺序即下拉框顺序）</summary>
        private static readonly ItemSpec[] ItemSpecs =
        {
            new ItemSpec("焊缝宽度", "mm", 2.00, 0.20),
            new ItemSpec("焊缝余高", "mm", 0.80, 0.30),
            new ItemSpec("焊偏量", "mm", 0.00, 0.24),
            new ItemSpec("气孔直径", "mm", 0.25, 0.30)
        };

        /// <summary>当前查询出来的 24 小时记录（已按小时合并）</summary>
        private List<VisionCpkHourRecord> _rows = new List<VisionCpkHourRecord>();

        /// <summary>明细区当前显示的记录（= _rows 过滤掉空小时并按表头排序后的结果）</summary>
        private List<VisionCpkHourRecord> _view = new List<VisionCpkHourRecord>();

        /// <summary>按小时索引的记录，画图时直接下标取</summary>
        private readonly VisionCpkHourRecord[] _hour = new VisionCpkHourRecord[HoursPerDay];

        /// <summary>当前统计日期</summary>
        private DateTime _date = DateTime.Today;

        /// <summary>班次口径：0 全部，1 白班，2 夜班</summary>
        private int _shiftFilter;

        /// <summary>数据是否来自数据库（状态条显示用）</summary>
        private bool _fromDatabase;

        /// <summary>数据来源补充说明（空表 / 读失败时的提示）</summary>
        private string _dataNote = string.Empty;

        /// <summary>表结构是否已经确认过（确认一次就够）</summary>
        private bool _tableReady;

        /// <summary>当前规格（来自记录；没有记录时用检测项预设）</summary>
        private double _lowerLimit;
        private double _upperLimit;
        private double _targetValue;
        private string _unit = "mm";

        /// <summary>三个口径的统计结果</summary>
        private ScopeStats _stats = new ScopeStats();
        private ScopeStats _dayStats = new ScopeStats();
        private ScopeStats _nightStats = new ScopeStats();

        /// <summary>表头排序：列名 + 是否升序</summary>
        private string _sortColumn = "hour";
        private bool _sortAsc = true;

        /// <summary>构造期/批量赋值时屏蔽 SelectedIndexChanged，避免半初始化状态去查库</summary>
        private bool _suppressEvents;

        // 自绘用的字体（Dispose 里统一释放）
        private Font _axisFont;
        private Font _legendFont;
        private Font _valueFont;
        private Font _tagFont;
        private Font _emptyFont;
        private Font _gridBoldFont;
        private Font _formulaFont;
        private Font _formulaBoldFont;

        // 悬停状态
        private Point _hoverPoint;
        private int _hoverHour = -1;
        private int _hoverCpkHour = -1;
        private bool _hoverDist;

        // 绘制时记下绘图区，供命中测试使用
        private Rectangle _plotXbar;
        private Rectangle _plotCpk;
        private Rectangle _plotDist;
        private float _slotXbar;
        private float _slotCpk;

        #endregion

        #region 构造与生命周期

        public VisionCPKUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 8.5f);
            _legendFont = new Font("微软雅黑", 8.5f);
            _valueFont = new Font("微软雅黑", 8f);
            _tagFont = new Font("微软雅黑", 8f, FontStyle.Bold);
            _emptyFont = new Font("微软雅黑", 9.5f);
            _gridBoldFont = new Font("微软雅黑", 9f, FontStyle.Bold);

            // 日期先赋值，避免构造期触发事件
            _suppressEvents = true;
            dtpDate.Value = _date;

            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = 0;

            // 检测项：用预设项填充（库里已有的检测项也都在这些名字里）
            cboItem.Items.Clear();
            foreach (ItemSpec spec in ItemSpecs)
            {
                cboItem.Items.Add(spec);
            }
            cboItem.SelectedIndex = 0;

            _suppressEvents = false;

            // 自绘面板开双缓冲，否则悬停重绘会闪
            EnableDoubleBuffer(canvasXbar);
            EnableDoubleBuffer(canvasCpk);
            EnableDoubleBuffer(canvasDist);

            // 公式面板用的字体（9pt 常规 + 9pt 加粗），只创建一次，随控件释放
            _formulaFont = new Font("微软雅黑", 9F);
            _formulaBoldFont = new Font("微软雅黑", 9F, FontStyle.Bold);

            rtbFormula.WordWrap = true;
            toolTip1.SetToolTip(rtbFormula,
                "按当前口径把均值、标准差、Cp、Cpk、不良率的公式逐项代入实际数字，可直接对照手算结果与写报告");

            toolTip1.SetToolTip(dtpDate, "统计日期（白班 08:00-19:59，夜班 20:00-07:59，跨天按自然日切分）");
            toolTip1.SetToolTip(cboDevice, "机台筛选：「全部机台」时各机台同小时的样本合并计算（加权均值 + 合并标准差）");
            toolTip1.SetToolTip(cboItem, "视觉检测项：每个检测项有各自的规格上下限，CPK 只在同一检测项内比较");
            toolTip1.SetToolTip(cboShift, "班次口径：只影响 KPI、明细上色与合计；三张图保留 24 小时，口径外的点会灰化");
            toolTip1.SetToolTip(btnDemo, "为所选机台 + 检测项生成当天演示记录（remark = 演示数据），不会动真实测量记录");
            toolTip1.SetToolTip(btnExport, "把小时明细导出成 CSV（含合计行与口径说明，Excel 可直接打开）");
            toolTip1.SetToolTip(btnClearLog, "清空右侧运行日志（不影响文件日志）");
            toolTip1.SetToolTip(canvasXbar, "悬停某小时可看该小时的样本数、均值、σ、Cp/Cpk 与超差件数");
            toolTip1.SetToolTip(canvasCpk, "悬停某根柱可看该小时的 CPK 与能力等级");
            toolTip1.SetToolTip(canvasDist, "正态曲线按当前口径的均值/σ 绘制，绿色为规格内，红色为超差区");
            toolTip1.SetToolTip(gridDetail, "点表头排序：时间 / 班次 / 样本数 / 均值 / 标准差 / 最小 / 最大 / Cp / Cpk / 超差");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装机台下拉、确认表结构（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildGridColumns();
            LoadDevices();
            EnsureTable();

            AppendLog(string.Format("页面初始化完成：{0} 台机台可选，{1} 个检测项，默认统计 {2:yyyy-MM-dd}",
                _devices.Count, ItemSpecs.Length, _date));

            LogHelper.Info("视觉CPK页初始化完成", LogCategory);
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
            if (_tagFont != null) { _tagFont.Dispose(); _tagFont = null; }
            if (_emptyFont != null) { _emptyFont.Dispose(); _emptyFont = null; }
            if (_gridBoldFont != null) { _gridBoldFont.Dispose(); _gridBoldFont = null; }
            if (_formulaFont != null) { _formulaFont.Dispose(); _formulaFont = null; }
            if (_formulaBoldFont != null) { _formulaBoldFont.Dispose(); _formulaBoldFont = null; }
        }

        #endregion

        #region 初始化

        /// <summary>明细列：时间 / 班次 / 样本数 / 均值 / 标准差 / 最小 / 最大 / Cp / Cpk / 超差</summary>
        private void BuildGridColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddColumn("colHour", "时间", 60, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colShift", "班次", 52, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("colCount", "样本数", 58, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colMean", "均值", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colSigma", "标准差σ", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colMin", "最小", 62, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colMax", "最大", 62, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colCp", "Cp", 56, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colCpk", "Cpk", 56, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colOut", "超差", 52, DataGridViewContentAlignment.MiddleRight);
        }

        private void AddColumn(string name, string header, int weight, DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.DefaultCellStyle.Alignment = align;
            column.Resizable = DataGridViewTriState.False;

            gridDetail.Columns.Add(column);
        }

        /// <summary>读启用机台；读不到时下拉框只有「全部机台」，页面仍可用（走内存预设）</summary>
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
                    AppendLog("读取机台列表失败：" + ex.Message, LogLevel.Warn);
                    LogHelper.Error(ex, "视觉CPK：读取机台列表失败", LogCategory);
                }
            }

            _suppressEvents = true;

            cboDevice.Items.Clear();
            cboDevice.Items.Add(new DeviceItem(0, string.Empty, "全部机台"));

            foreach (DeviceItem item in _devices)
            {
                cboDevice.Items.Add(item);
            }

            // 默认第一台真实机台：单机台的能力曲线才是“这台机器”的水平
            cboDevice.SelectedIndex = cboDevice.Items.Count > 1 ? 1 : 0;

            _suppressEvents = false;
        }

        /// <summary>确认 tb_vision_cpk_record 可用；缺表时按实体建表（只建缺失的表，不动已有列）</summary>
        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<VisionCpkHourRecord>();
                _tableReady = true;

                if (created)
                {
                    string table = FreeSQLHelper.GetTableName(typeof(VisionCpkHourRecord));
                    AppendLog("数据库中缺少表 " + table + "，已按实体自动创建", LogLevel.Warn);
                    LogHelper.Warn("视觉CPK：自动创建表 " + table, LogCategory);
                }

                return true;
            }
            catch (Exception ex)
            {
                AppendLog("检查数据表失败，本次使用内存数据：" + ex.Message, LogLevel.Warn);
                LogHelper.Error(ex, "视觉CPK：检查 tb_vision_cpk_record 失败", LogCategory);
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

        /// <summary>日期 / 机台 / 检测项变了就重查（页面显示过才响应，避免构造期空跑）</summary>
        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            if (!IsHandleCreated) return;

            _date = dtpDate.Value.Date;
            QueryData();
        }

        /// <summary>班次切换：只重算汇总和上色，不用重新读库</summary>
        private void OnShiftChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            if (!IsHandleCreated) return;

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

        /// <summary>读数据 → 合并成 24 小时 → 算统计 → 刷新所有区域</summary>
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
                ItemSpec item = cboItem.SelectedItem as ItemSpec ?? ItemSpecs[0];

                string deviceLabel = device == null || device.Id <= 0 ? "全部机台" : device.Name;

                if (EnsureTable())
                {
                    LoadFromDatabase(device, item, date);
                }

                // 数据库没数据（新库 / 当天没生产）→ 用内存预设把页面撑起来
                if (_rows.Count == 0)
                {
                    BuildMemoryPreset(device, item, date);
                }

                ApplyAggregation();
                UpdateKpi();
                BindDetail();
                UpdateSortGlyph();
                InvalidateCharts();
                UpdateStatus();

                // 日志面板比较窄，这里刻意写短，详细信息看状态条与 KPI
                AppendLog(string.Format("查询 {0:MM-dd} {1}/{2}：N={3} CPK {4:0.00}（{5}h）",
                    date, deviceLabel, item.Name, _stats.Count, _stats.Cpk, _stats.Hours), LogLevel.Success);

                LogHelper.Info(string.Format(
                    "视觉CPK查询：{0:yyyy-MM-dd} {1} {2} N={3} 均值={4} sigma={5} CPK={6:0.000}（{7}）",
                    date, deviceLabel, item.Name, _stats.Count,
                    FormatValue(_stats.Mean), FormatValue(_stats.Sigma), _stats.Cpk,
                    _fromDatabase ? "数据库" : "内存预设"), LogCategory);
            }
            catch (Exception ex)
            {
                ClearView("查询失败：" + ex.Message);
                AppendLog("查询失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "视觉CPK查询失败", LogCategory);
            }
            finally
            {
                Cursor = previous;
            }
        }

        /// <summary>从 tb_vision_cpk_record 读当天记录（按机台 + 检测项过滤），再按小时合并</summary>
        private void LoadFromDatabase(DeviceItem device, ItemSpec item, DateTime date)
        {
            try
            {
                string day = date.ToString("yyyy-MM-dd");
                string itemName = item.Name;

                List<VisionCpkHourRecord> list;

                if (device == null || device.Id <= 0)
                {
                    list = FreeSQLHelper.GetList<VisionCpkHourRecord>(
                        r => r.RecordDate == day && r.ItemName == itemName, r => r.HourIndex);
                }
                else
                {
                    string code = device.Code;
                    list = FreeSQLHelper.GetList<VisionCpkHourRecord>(
                        r => r.RecordDate == day && r.DeviceCode == code && r.ItemName == itemName,
                        r => r.HourIndex);
                }

                if (list == null || list.Count == 0)
                {
                    _dataNote = "当天无记录，显示内存演示数据";
                    return;
                }

                _rows.AddRange(MergeToHours(list, date));
                _fromDatabase = true;
                _dataNote = string.Format("数据库 tb_vision_cpk_record（{0} 条）", list.Count);
            }
            catch (Exception ex)
            {
                _dataNote = "数据库读取失败，当前显示内存演示数据";
                AppendLog("读取 tb_vision_cpk_record 失败：" + ex.Message, LogLevel.Warn);
                LogHelper.Error(ex, "视觉CPK：读取 tb_vision_cpk_record 失败", LogCategory);
            }
        }

        /// <summary>
        /// 把原始行按 hour_index 合并成固定 24 行。
        /// 单机台时就是原值搬运；「全部机台」时同小时做加权合并：
        ///   均值 = Σ(n_i·μ_i)/Σn_i，σ = √(Σ(n_i-1)·σ_i² / Σ(n_i-1))（组内合并标准差）。
        /// </summary>
        private static List<VisionCpkHourRecord> MergeToHours(List<VisionCpkHourRecord> source, DateTime date)
        {
            double[] sumN = new double[HoursPerDay];
            double[] sumNX = new double[HoursPerDay];
            double[] sumSS = new double[HoursPerDay];
            int[] counts = new int[HoursPerDay];
            int[] outOfSpec = new int[HoursPerDay];
            double[] mins = new double[HoursPerDay];
            double[] maxs = new double[HoursPerDay];
            string[] items = new string[HoursPerDay];
            string[] units = new string[HoursPerDay];
            double[] targets = new double[HoursPerDay];
            double[] lsls = new double[HoursPerDay];
            double[] usls = new double[HoursPerDay];
            string[] remarks = new string[HoursPerDay];

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                mins[hour] = double.MaxValue;
                maxs[hour] = double.MinValue;
                lsls[hour] = double.NaN;
                usls[hour] = double.NaN;
            }

            foreach (VisionCpkHourRecord row in source)
            {
                if (row == null) continue;
                if (row.HourIndex < 0 || row.HourIndex >= HoursPerDay) continue;

                int hour = row.HourIndex;
                int n = row.SampleCount;

                if (n <= 0) continue;

                double sigma = row.StdDev > 0 ? row.StdDev : 0;

                sumN[hour] += n;
                sumNX[hour] += n * row.MeanValue;
                sumSS[hour] += (n - 1) * sigma * sigma;

                counts[hour] = counts[hour] + 1;
                outOfSpec[hour] += Math.Max(0, row.OutOfSpecCount);

                if (row.MinValue < mins[hour]) mins[hour] = row.MinValue;
                if (row.MaxValue > maxs[hour]) maxs[hour] = row.MaxValue;

                if (string.IsNullOrEmpty(items[hour])) items[hour] = row.ItemName;
                if (string.IsNullOrEmpty(units[hour])) units[hour] = row.Unit;

                targets[hour] = row.TargetValue;
                lsls[hour] = row.LowerLimit;
                usls[hour] = row.UpperLimit;

                if (!string.IsNullOrEmpty(row.Remark)) remarks[hour] = row.Remark;
            }

            List<VisionCpkHourRecord> result = new List<VisionCpkHourRecord>(HoursPerDay);

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord slot = new VisionCpkHourRecord();
                slot.DeviceCode = string.Empty;
                slot.RecordDate = date.ToString("yyyy-MM-dd");
                slot.HourIndex = hour;
                slot.Shift = IsDayShiftHour(hour) ? 0 : 1;
                slot.ItemName = items[hour] ?? string.Empty;
                slot.Unit = units[hour] ?? "mm";
                slot.SampleCount = (int)Math.Round(sumN[hour]);

                if (sumN[hour] > 0)
                {
                    double mean = sumNX[hour] / sumN[hour];
                    int dof = (int)Math.Round(sumN[hour]) - counts[hour];
                    if (dof < 1) dof = 1;

                    double sigma = Math.Sqrt(Math.Max(0, sumSS[hour]) / dof);

                    slot.MeanValue = mean;
                    slot.StdDev = sigma;
                    slot.MinValue = mins[hour] == double.MaxValue ? mean : mins[hour];
                    slot.MaxValue = maxs[hour] == double.MinValue ? mean : maxs[hour];
                    slot.OutOfSpecCount = outOfSpec[hour];
                    slot.TargetValue = targets[hour];
                    slot.LowerLimit = double.IsNaN(lsls[hour]) ? mean : lsls[hour];
                    slot.UpperLimit = double.IsNaN(usls[hour]) ? mean : usls[hour];
                    slot.Cp = Capability(slot.UpperLimit, slot.LowerLimit, mean, sigma, false);
                    slot.Cpk = Capability(slot.UpperLimit, slot.LowerLimit, mean, sigma, true);
                }
                else
                {
                    slot.MinValue = 0;
                    slot.MaxValue = 0;
                    slot.TargetValue = 0;
                    slot.LowerLimit = 0;
                    slot.UpperLimit = 0;
                }

                slot.Remark = remarks[hour];
                slot.CreateTime = date.ToString("yyyy-MM-dd") + " " + hour.ToString("00") + ":59:59";

                result.Add(slot);
            }

            return result;
        }

        /// <summary>内存预设：按小时生成模拟数据（不写库），固定种子保证同一天每次打开一致</summary>
        private void BuildMemoryPreset(DeviceItem device, ItemSpec item, DateTime date)
        {
            _fromDatabase = false;

            List<DeviceItem> targets = new List<DeviceItem>();

            if (device == null || device.Id <= 0)
            {
                targets.AddRange(_devices);
                if (targets.Count == 0) targets.Add(new DeviceItem(0, "WELD-01", "全部机台"));
            }
            else
            {
                targets.Add(device);
            }

            List<VisionCpkHourRecord> raw = new List<VisionCpkHourRecord>();

            foreach (DeviceItem target in targets)
            {
                raw.AddRange(GenerateDay(target.Code, item, date));
            }

            _rows.AddRange(MergeToHours(raw, date));

            if (_dataNote.Length == 0)
            {
                _dataNote = FreeSQLHelper.IsInitialized
                    ? "数据库无记录，当前显示内存演示数据"
                    : "数据库未就绪，当前仅内存显示";
            }
        }

        /// <summary>
        /// 生成某机台某天某检测项的 24 条小时统计（固定种子：同一天每次打开数据一致）。
        /// 生成逻辑刻意做出“白班稳、夜班稍差、午休前后有个漂移”的形态，
        /// 这样 CPK 趋势图和分布图不是一条直线，便于验证页面是否真的在算。
        /// </summary>
        private static List<VisionCpkHourRecord> GenerateDay(string deviceCode, ItemSpec item, DateTime date)
        {
            List<VisionCpkHourRecord> list = new List<VisionCpkHourRecord>(HoursPerDay);

            string code = string.IsNullOrEmpty(deviceCode) ? "WELD-01" : deviceCode;
            string day = date.ToString("yyyy-MM-dd");
            string dayKey = date.ToString("yyyyMMdd");

            double tolerance = item.Tolerance > 0 ? item.Tolerance : 0.2;
            double target = item.Target;

            // 基准 σ：让整天的 Cp ≈ 1.45（能力充足但不夸张），后面再按小时扰动
            double baseSigma = tolerance / 8.7;

            // 当天整体漂移：不是每天都在同一条中心线上
            double dayOffset = (StableHash(code + "|" + item.Name + "|" + day) % 21 - 10) / 10.0 * baseSigma * 0.5;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int seed = StableHash(code + "|CPK|" + item.Name + "|" + dayKey + "|" + hour);

                int sample = 36 + seed % 25;                        // 36~60 件/小时
                bool dayShift = IsDayShiftHour(hour);

                // 夜班 σ 放大 8%（照明/节拍差异），CPK 自然会低一档
                double sigma = baseSigma * (dayShift ? 1.0 : 1.08) * (0.88 + (seed % 25) / 100.0);

                // 均值漂移：一天一个正弦 + 每小时噪声，12 点前后（午休）多偏一点
                double phase = (seed % 100) / 100.0;
                double wave = Math.Sin((hour + phase * 3.0) / 24.0 * Math.PI * 2.0) * baseSigma * 0.55;
                double lunch = (hour == 11 || hour == 12) ? baseSigma * 0.35 : 0.0;
                double noise = ((seed / 7) % 13 - 6) / 6.0 * baseSigma * 0.25;

                double mean = target + dayOffset + wave + lunch + noise;

                double lsl = item.LowerLimit;
                double usl = item.UpperLimit;

                // 超差件数用正态分布下的期望概率反算，和均值/σ 自洽
                double ppm = ExpectedPpm(usl, lsl, mean, sigma);
                int outOfSpec = (int)Math.Round(sample * ppm / 1000000.0);
                if (outOfSpec < 0) outOfSpec = 0;
                if (outOfSpec > sample) outOfSpec = sample;

                VisionCpkHourRecord row = new VisionCpkHourRecord();
                row.DeviceCode = code;
                row.RecordDate = day;
                row.HourIndex = hour;
                row.Shift = dayShift ? 0 : 1;
                row.ItemName = item.Name;
                row.Unit = item.Unit;
                row.SampleCount = sample;
                row.MeanValue = Math.Round(mean, 4);
                row.StdDev = Math.Round(sigma, 4);
                row.MinValue = Math.Round(mean - 2.9 * sigma, 4);
                row.MaxValue = Math.Round(mean + 2.9 * sigma, 4);
                row.TargetValue = target;
                row.UpperLimit = usl;
                row.LowerLimit = lsl;
                row.OutOfSpecCount = outOfSpec;
                row.Cp = Math.Round(Capability(usl, lsl, mean, sigma, false), 3);
                row.Cpk = Math.Round(Capability(usl, lsl, mean, sigma, true), 3);
                row.Remark = null;
                row.CreateTime = day + " " + hour.ToString("00") + ":59:59";

                list.Add(row);
            }

            return list;
        }

        #endregion

        #region 统计口径

        /// <summary>白班小时（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= 8 && hour <= 19;
        }

        /// <summary>当前班次口径下，这个小时是否参与汇总与上色</summary>
        private bool InShiftScope(int hour)
        {
            if (_shiftFilter == 0) return true;
            return _shiftFilter == 1 ? IsDayShiftHour(hour) : !IsDayShiftHour(hour);
        }

        /// <summary>算 Cp / Cpk：σ 为 0 时返回 0，避免除零把界面刷成 Infinity</summary>
        private static double Capability(double usl, double lsl, double mean, double sigma, bool useCpk)
        {
            if (sigma <= 1e-9) return 0;
            if (usl <= lsl) return 0;

            if (!useCpk)
            {
                return (usl - lsl) / (6.0 * sigma);
            }

            double upper = usl - mean;
            double lower = mean - lsl;
            double side = Math.Min(upper, lower);

            return side / (3.0 * sigma);
        }

        /// <summary>按规格限与 μ/σ 估算不良率（ppm）</summary>
        private static double ExpectedPpm(double usl, double lsl, double mean, double sigma)
        {
            if (sigma <= 1e-9) return 0;

            double below = NormalCdf((lsl - mean) / sigma);
            double above = 1.0 - NormalCdf((usl - mean) / sigma);

            double ppm = (below + above) * 1000000.0;

            if (double.IsNaN(ppm) || double.IsInfinity(ppm)) return 0;
            if (ppm < 0) return 0;

            return ppm;
        }

        /// <summary>标准正态分布函数 Φ(z)</summary>
        private static double NormalCdf(double z)
        {
            return 0.5 * (1.0 + Erf(z / Math.Sqrt(2.0)));
        }

        /// <summary>误差函数（Abramowitz &amp; Stegun 7.1.26，绝对误差 &lt; 1.5e-7，够 ppm 级用）</summary>
        private static double Erf(double x)
        {
            double sign = x < 0 ? -1.0 : 1.0;
            x = Math.Abs(x);

            double t = 1.0 / (1.0 + 0.3275911 * x);
            double y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t
                              - 0.284496736) * t + 0.254829592) * t * Math.Exp(-x * x);

            return sign * y;
        }

        /// <summary>把 _rows 铺到 _hour[]，并算整页 / 白班 / 夜班三份统计</summary>
        private void ApplyAggregation()
        {
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hour[hour] = null;
            }

            foreach (VisionCpkHourRecord row in _rows)
            {
                if (row == null) continue;
                if (row.HourIndex < 0 || row.HourIndex >= HoursPerDay) continue;
                _hour[row.HourIndex] = row;
            }

            // 规格：取第一个有样本的小时（同一检测项规格一致）
            _lowerLimit = 0;
            _upperLimit = 0;
            _targetValue = 0;
            _unit = "mm";

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row != null && row.SampleCount > 0 && row.UpperLimit > row.LowerLimit)
                {
                    _lowerLimit = row.LowerLimit;
                    _upperLimit = row.UpperLimit;
                    _targetValue = row.TargetValue;
                    _unit = string.IsNullOrEmpty(row.Unit) ? "mm" : row.Unit;
                    break;
                }
            }

            List<VisionCpkHourRecord> scope = new List<VisionCpkHourRecord>();
            List<VisionCpkHourRecord> day = new List<VisionCpkHourRecord>();
            List<VisionCpkHourRecord> night = new List<VisionCpkHourRecord>();

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0) continue;

                if (IsDayShiftHour(hour)) day.Add(row); else night.Add(row);
                if (InShiftScope(hour)) scope.Add(row);
            }

            _stats = ComputeStats(scope, _lowerLimit, _upperLimit);
            _dayStats = ComputeStats(day, _lowerLimit, _upperLimit);
            _nightStats = ComputeStats(night, _lowerLimit, _upperLimit);

            _view = SortRows(BuildRowList());
        }

        /// <summary>把 _rows 里“有样本”的小时整理成列表（明细与排序的数据源）</summary>
        private List<VisionCpkHourRecord> BuildRowList()
        {
            List<VisionCpkHourRecord> list = new List<VisionCpkHourRecord>(HoursPerDay);

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0) continue;

                list.Add(row);
            }

            return list;
        }

        /// <summary>
        /// 合并统计：样本数相加、均值加权、σ 用组内合并标准差。
        /// 自由度 = Σ(n_i-1)，只有一个小时且 n=1 时退回用该小时 σ。
        /// </summary>
        private static ScopeStats ComputeStats(List<VisionCpkHourRecord> rows, double lsl, double usl)
        {
            ScopeStats stats = new ScopeStats();

            if (rows == null || rows.Count == 0) return stats;

            double sumN = 0;
            double sumNX = 0;
            double sumSS = 0;
            int contributors = 0;

            foreach (VisionCpkHourRecord row in rows)
            {
                if (row == null || row.SampleCount <= 0) continue;

                int n = row.SampleCount;
                double sigma = row.StdDev > 0 ? row.StdDev : 0;

                sumN += n;
                sumNX += n * row.MeanValue;
                sumSS += (n - 1) * sigma * sigma;

                stats.OutOfSpec += Math.Max(0, row.OutOfSpecCount);
                contributors++;
            }

            if (sumN <= 0) return stats;

            stats.Count = (int)Math.Round(sumN);
            stats.Hours = contributors;
            stats.Mean = sumNX / sumN;

            double dof = sumN - contributors;
            if (dof < 1) dof = Math.Max(1, sumN - 1);

            stats.Sigma = Math.Sqrt(Math.Max(0, sumSS) / dof);

            if (stats.Sigma > 1e-9 && usl > lsl)
            {
                stats.Cp = (usl - lsl) / (6.0 * stats.Sigma);
                stats.Cpk = Math.Min(usl - stats.Mean, stats.Mean - lsl) / (3.0 * stats.Sigma);
                stats.Ppm = ExpectedPpm(usl, lsl, stats.Mean, stats.Sigma);
            }

            return stats;
        }

        /// <summary>整页是否有任何样本</summary>
        private bool HasAnyHour()
        {
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row != null && row.SampleCount > 0) return true;
            }

            return false;
        }

        /// <summary>口径内小时均值的范围（画 Xbar 图定纵轴用）</summary>
        private void GetHourMeanRange(out double min, out double max)
        {
            min = double.MaxValue;
            max = double.MinValue;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0) continue;

                if (row.MeanValue < min) min = row.MeanValue;
                if (row.MeanValue > max) max = row.MeanValue;
            }

            if (min == double.MaxValue) { min = _targetValue; max = _targetValue; }
        }

        #endregion

        #region KPI 与状态条

        private void UpdateKpi()
        {
            double lsl = _lowerLimit;
            double usl = _upperLimit;

            lblKpiValue1.Text = _stats.Count > 0 ? _stats.Count.ToString("N0") : "-";
            lblKpiCaption1.Text = string.Format("样本数（{0} 个小时）", _stats.Hours);

            lblKpiValue2.Text = _stats.Count > 0 ? FormatValue(_stats.Mean) : "-";
            lblKpiCaption2.Text = "均值 μ（" + _unit + "）";

            lblKpiValue3.Text = _stats.Count > 0 ? FormatSigma(_stats.Sigma) : "-";
            lblKpiCaption3.Text = "标准差 σ（组内，" + _unit + "）";

            if (_stats.Count > 0 && _stats.Sigma > 0)
            {
                lblKpiValue4.Text = _stats.Cpk.ToString("0.00");
                lblKpiValue4.ForeColor = _stats.GradeColor;
                lblKpiCaption4.Text = string.Format("CPK（目标 ≥{0:0.00}）· {1}", TargetCpk, _stats.GradeName);
            }
            else
            {
                lblKpiValue4.Text = "-";
                lblKpiValue4.ForeColor = DimTextColor;
                lblKpiCaption4.Text = string.Format("CPK（目标 ≥{0:0.00}）", TargetCpk);
            }

            if (_stats.Count > 0)
            {
                lblKpiValue5.Text = _stats.OutOfSpec.ToString("N0") + " / " + FormatPpm(_stats.Ppm);
                lblKpiValue5.ForeColor = _stats.OutOfSpec > 0 ? BadColor : GoodColor;
            }
            else
            {
                lblKpiValue5.Text = "-";
                lblKpiValue5.ForeColor = DimTextColor;
            }

            // 规格带提示放在 KPI2 的 Tooltip 上，避免卡片文字过长
            toolTip1.SetToolTip(lblKpiValue2,
                string.Format("规格 {0} ~ {1} {2}，目标 {3}", FormatValue(lsl), FormatValue(usl), _unit,
                    FormatValue(_targetValue)));

            // KPI 一变，公式面板里的代入值同步刷新
            UpdateFormula();
        }

        private void UpdateStatus()
        {
            DeviceItem device = cboDevice.SelectedItem as DeviceItem;
            ItemSpec item = cboItem.SelectedItem as ItemSpec ?? ItemSpecs[0];

            string deviceName = device == null || device.Id <= 0 ? "全部机台" : device.Name;

            string source = _fromDatabase
                ? "数据来源：数据库 tb_vision_cpk_record"
                : "数据来源：" + (string.IsNullOrEmpty(_dataNote) ? "内存演示数据" : _dataNote);

            // 状态条只放“口径 + 关键结论”，规格与明细放图上和表里，避免一行太长被裁
            lblStatus.Text = string.Format(
                "{0:MM-dd} · {1} · {2} · N={3} · 均值 {4} · CPK {5:0.00}（{6}） · 超差 {7} 件 · {8}",
                _date, deviceName, item.Name,
                _stats.Count, FormatValue(_stats.Mean),
                _stats.Cpk, _stats.GradeName, _stats.OutOfSpec, source);

            lblHint.Text = string.Format("白班 CPK {0} ／ 夜班 CPK {1} · 点表头排序",
                _dayStats.Count > 0 ? _dayStats.Cpk.ToString("0.00") : "-",
                _nightStats.Count > 0 ? _nightStats.Cpk.ToString("0.00") : "-");
        }

        #endregion

        #region 明细表

        /// <summary>绑定明细：24 小时里“有样本”的行 + 底部合计行</summary>
        private void BindDetail()
        {
            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            try
            {
                foreach (VisionCpkHourRecord row in _view)
                {
                    int index = gridDetail.Rows.Add(BuildCells(row));

                    // 口径外（班次不匹配）整行灰化：还看得见，但不参与 KPI/合计
                    if (!InShiftScope(row.HourIndex))
                    {
                        gridDetail.Rows[index].DefaultCellStyle.ForeColor = DimTextColor;
                    }

                    // 本小时 CPK 不及格的，把 Cpk 单元格标红
                    if (row.SampleCount > 1 && row.Cpk < MinCpk)
                    {
                        gridDetail.Rows[index].Cells["colCpk"].Style.ForeColor = BadColor;
                        gridDetail.Rows[index].Cells["colCpk"].Style.Font = _gridBoldFont;
                    }
                    else if (row.SampleCount > 1 && row.Cpk < TargetCpk)
                    {
                        gridDetail.Rows[index].Cells["colCpk"].Style.ForeColor = WarnColor;
                    }

                    if (row.OutOfSpecCount > 0)
                    {
                        gridDetail.Rows[index].Cells["colOut"].Style.ForeColor = BadColor;
                    }
                }

                if (_view.Count > 0)
                {
                    AddTotalRow();
                }
            }
            finally
            {
                gridDetail.ResumeLayout();
            }

            lblDetailTitle.Text = string.Format("小时明细（{0:yyyy-MM-dd} · {1} 行 · N={2} · 点表头排序）",
                _date, _view.Count, _stats.Count);
        }

        private object[] BuildCells(VisionCpkHourRecord row)
        {
            return new object[]
            {
                string.Format("{0:00}:00", row.HourIndex),
                IsDayShiftHour(row.HourIndex) ? "白班" : "夜班",
                row.SampleCount.ToString("N0"),
                FormatValue(row.MeanValue),
                FormatSigma(row.StdDev),
                FormatValue(row.MinValue),
                FormatValue(row.MaxValue),
                row.SampleCount > 1 ? row.Cp.ToString("0.00") : "-",
                row.SampleCount > 1 ? row.Cpk.ToString("0.00") : "-",
                row.OutOfSpecCount.ToString("N0")
            };
        }

        /// <summary>底部合计行：按当前班次口径汇总（不是 24 行简单相加）</summary>
        private void AddTotalRow()
        {
            string shiftName = _shiftFilter == 1 ? "白班" : (_shiftFilter == 2 ? "夜班" : "全部");

            int minHour = -1;
            double minValue = double.MaxValue;
            double maxValue = double.MinValue;
            int outOfSpec = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0 || !InShiftScope(hour)) continue;

                if (minHour < 0) minHour = hour;

                if (row.MinValue < minValue) minValue = row.MinValue;
                if (row.MaxValue > maxValue) maxValue = row.MaxValue;

                outOfSpec += Math.Max(0, row.OutOfSpecCount);
            }

            object[] cells = new object[]
            {
                "合计",
                shiftName,
                _stats.Count.ToString("N0"),
                _stats.Count > 0 ? FormatValue(_stats.Mean) : "-",
                _stats.Count > 0 ? FormatSigma(_stats.Sigma) : "-",
                minHour >= 0 ? FormatValue(minValue) : "-",
                minHour >= 0 ? FormatValue(maxValue) : "-",
                _stats.Count > 0 && _stats.Sigma > 0 ? _stats.Cp.ToString("0.00") : "-",
                _stats.Count > 0 && _stats.Sigma > 0 ? _stats.Cpk.ToString("0.00") : "-",
                outOfSpec.ToString("N0")
            };

            int index = gridDetail.Rows.Add(cells);
            DataGridViewRow total = gridDetail.Rows[index];

            total.DefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            total.DefaultCellStyle.Font = _gridBoldFont;
            total.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 248);

            if (_stats.Count > 0 && _stats.Sigma > 0)
            {
                total.Cells["colCpk"].Style.ForeColor = _stats.GradeColor;
            }
        }

        /// <summary>点表头排序：同一列再点一次反向</summary>
        private void OnDetailHeaderClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0) return;

            string columnName = gridDetail.Columns[e.ColumnIndex].Name;

            if (_sortColumn == columnName)
            {
                _sortAsc = !_sortAsc;
            }
            else
            {
                _sortColumn = columnName;
                _sortAsc = true;
            }

            _view = SortRows(BuildRowList());
            BindDetail();
            UpdateSortGlyph();
        }

        private List<VisionCpkHourRecord> SortRows(List<VisionCpkHourRecord> source)
        {
            List<VisionCpkHourRecord> list = new List<VisionCpkHourRecord>(source);

            list.Sort(CompareRows);

            if (!_sortAsc) list.Reverse();

            return list;
        }

        /// <summary>比较两行：按当前排序列取值，缺值一律排后面</summary>
        private int CompareRows(VisionCpkHourRecord a, VisionCpkHourRecord b)
        {
            switch (_sortColumn)
            {
                case "colShift":
                    return (IsDayShiftHour(a.HourIndex) ? 0 : 1).CompareTo(IsDayShiftHour(b.HourIndex) ? 0 : 1);
                case "colCount":
                    return a.SampleCount.CompareTo(b.SampleCount);
                case "colMean":
                    return a.MeanValue.CompareTo(b.MeanValue);
                case "colSigma":
                    return a.StdDev.CompareTo(b.StdDev);
                case "colMin":
                    return a.MinValue.CompareTo(b.MinValue);
                case "colMax":
                    return a.MaxValue.CompareTo(b.MaxValue);
                case "colCp":
                    return a.Cp.CompareTo(b.Cp);
                case "colCpk":
                    return a.Cpk.CompareTo(b.Cpk);
                case "colOut":
                    return a.OutOfSpecCount.CompareTo(b.OutOfSpecCount);
                default:
                    return a.HourIndex.CompareTo(b.HourIndex);
            }
        }

        /// <summary>表头箭头：当前排序列加 ▲ / ▼，其它列恢复原名</summary>
        private void UpdateSortGlyph()
        {
            string arrow = _sortAsc ? " ▲" : " ▼";

            foreach (DataGridViewColumn column in gridDetail.Columns)
            {
                string text = column.HeaderText.Replace(" ▲", string.Empty).Replace(" ▼", string.Empty);

                column.HeaderText = column.Name == _sortColumn ? text + arrow : text;
            }
        }

        /// <summary>清空所有展示区（查询异常时用，别让旧数据继续冒充新数据）</summary>
        private void ClearView(string message)
        {
            _rows.Clear();
            _view = new List<VisionCpkHourRecord>();
            _stats = new ScopeStats();
            _dayStats = new ScopeStats();
            _nightStats = new ScopeStats();

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hour[hour] = null;
            }

            gridDetail.Rows.Clear();
            UpdateKpi();
            InvalidateCharts();

            lblStatus.Text = message;
        }

        #endregion

        #region 计算公式面板

        /// <summary>
        /// 把均值 / 标准差 / Cp / Cpk / 不良率的公式按当前口径逐项代入实际数字。
        ///
        /// 用 RichTextBox 而不是自绘的原因：公式里有上标（s²）、下标（nᵢ）和多段落，
        /// RichTextBox 的 SelectionCharOffset 能直接做上下标，中文也不会像拼 RTF 那样乱码。
        /// 面板宽度只有 300 字左右，所以代入式只展开前两小时 + 省略号，完整数据看明细表。
        /// </summary>
        private void UpdateFormula()
        {
            if (rtbFormula == null || rtbFormula.IsDisposed) return;

            rtbFormula.SuspendLayout();
            rtbFormula.Clear();

            try
            {
                if (_stats.Count <= 0 || _stats.Sigma <= 0)
                {
                    WriteRun("当前口径下样本不足（N=0 或 σ=0），公式无法代入。", SubText, false, 0);
                    WriteNewLine();
                    WriteRun("可把班次切回「全部班次」，或点「生成演示数据」造一组数据再看。", SubText, false, 0);
                    return;
                }

                // ---- 与 ComputeStats 完全同一口径地再累加一遍，供代入式展示 ----
                double sumN = 0;
                double sumNX = 0;
                double sumSS = 0;
                int dof = 0;
                int hours = 0;

                List<VisionCpkHourRecord> scoped = new List<VisionCpkHourRecord>();

                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    VisionCpkHourRecord row = _hour[hour];

                    if (row == null || row.SampleCount <= 0 || !InShiftScope(hour)) continue;

                    int n = row.SampleCount;
                    double sigma = row.StdDev > 0 ? row.StdDev : 0;

                    sumN += n;
                    sumNX += n * row.MeanValue;
                    sumSS += (n - 1) * sigma * sigma;
                    dof += n - 1;
                    hours++;

                    scoped.Add(row);
                }

                double mean = _stats.Mean;
                double sigmaAll = _stats.Sigma;
                double lsl = _lowerLimit;
                double usl = _upperLimit;

                double upper = usl - mean;              // 到上限的余量
                double lower = mean - lsl;              // 到下限的余量
                double side = Math.Min(upper, lower);   // 真正决定 Cpk 的那一侧

                string shiftName = _shiftFilter == 1 ? "白班" : (_shiftFilter == 2 ? "夜班" : "全部班次");

                // 口径说明行（面板窄，这里只留关键信息，规格见下方公式）
                WriteRun(string.Format("{0} · N={1} · k={2}h · {3}~{4}",
                        shiftName, _stats.Count, hours,
                        FormatValue(lsl), FormatValue(usl)),
                    SubText, false, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- ① 均值 ----------
                WriteCaption("① 均值 μ（按样本数加权）");
                WriteMath("μ = Σ(n_{i}·x̄_{i}) / Σn_{i}", MainText, false);
                WriteNewLine();

                WriteRun("   = (", SubText, false, 0);
                WriteRun(BuildTerms(scoped, true), MeanColor, false, 0);
                WriteRun(") / " + sumN.ToString("0"), SubText, false, 0);
                WriteNewLine();

                WriteRun("   = ", SubText, false, 0);
                WriteRun(FormatValue(mean) + " " + _unit, MeanColor, true, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- ② 标准差 ----------
                WriteCaption("② 标准差 σ（组内合并）");
                WriteMath("σ = √[ Σ(n_{i}−1)·s_{i}^{2} / Σ(n_{i}−1) ]", MainText, false);
                WriteNewLine();

                WriteRun("   = √[ (", SubText, false, 0);
                WriteRun(BuildTerms(scoped, false), MeanColor, false, 0);
                WriteRun(") / " + dof.ToString("0") + " ]", SubText, false, 0);
                WriteNewLine();

                WriteRun("   = ", SubText, false, 0);
                WriteRun(FormatSigma(sigmaAll) + " " + _unit, MeanColor, true, 0);
                WriteNewLine();

                WriteRun("   （只含小时内波动，不含小时之间的漂移）", SubText, false, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- ③ Cp ----------
                WriteCaption("③ Cp（潜在能力，只看宽度）");
                WriteMath("Cp = (USL − LSL) / (6σ)", MainText, false);
                WriteNewLine();

                WriteRun("   = (", SubText, false, 0);
                WriteRun(FormatValue(usl) + " − " + FormatValue(lsl), MeanColor, false, 0);
                WriteRun(") / (6×", SubText, false, 0);
                WriteRun(FormatSigma(sigmaAll), MeanColor, false, 0);
                WriteRun(") = ", SubText, false, 0);
                WriteRun(_stats.Cp.ToString("0.00"), MeanColor, true, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- ④ Cpk ----------
                WriteCaption("④ Cpk（实际能力，看偏心）");
                WriteMath("Cpk = min(USL − μ, μ − LSL) / (3σ)", MainText, false);
                WriteNewLine();

                WriteRun("    = min(", SubText, false, 0);
                WriteRun(FormatValue(upper) + ", " + FormatValue(lower), MeanColor, false, 0);
                WriteRun(") / (3×", SubText, false, 0);
                WriteRun(FormatSigma(sigmaAll), MeanColor, false, 0);
                WriteRun(") = ", SubText, false, 0);
                WriteRun(_stats.Cpk.ToString("0.00"), _stats.GradeColor, true, 0);
                WriteNewLine();

                WriteRun(string.Format("    受{0}约束（{1} 更小），偏心 {2}",
                        upper <= lower ? "上限" : "下限",
                        upper <= lower ? "USL−μ" : "μ−LSL",
                        FormatValue(Math.Abs(mean - _targetValue))),
                    SubText, false, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- ⑤ 不良率 ----------
                WriteCaption("⑤ 预估不良率（正态假设）");
                WriteMath("ppm = [Φ((LSL−μ)/σ) + 1 − Φ((USL−μ)/σ)] × 10^{6}", MainText, false);
                WriteNewLine();

                double zLow = (mean - lsl) / sigmaAll;
                double zUp = (usl - mean) / sigmaAll;

                WriteRun("    = Φ(−" + zLow.ToString("0.00") + ") + 1 − Φ(" + zUp.ToString("0.00") + ")", SubText, false, 0);
                WriteNewLine();

                WriteRun("    = ", SubText, false, 0);
                WriteRun(FormatPpm(_stats.Ppm), _stats.OutOfSpec > 0 ? BadColor : GoodColor, true, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- 判定 ----------
                WriteRun(string.Format("判定：Cpk {0:0.00} → {1}", _stats.Cpk, _stats.GradeName),
                    _stats.GradeColor, true, 0);
                WriteNewLine();
                WriteRun("（≥1.33 能力充足 ／ 1.00~1.33 勉强可用 ／ <1.00 能力不足）", SubText, false, 0);
                WriteNewLine();
                WriteNewLine();

                // ---------- 小时值的来源 ----------
                WriteRun("小时值（明细表每一行）：", SubText, false, 0);
                WriteNewLine();
                WriteMath("x̄_{h} = Σx_{j}/n_{h}   s_{h} = √[Σ(x_{j}−x̄_{h})^{2}/(n_{h}−1)]", SubText, false);
                WriteNewLine();
            }
            finally
            {
                rtbFormula.SelectionStart = 0;
                rtbFormula.SelectionLength = 0;
                rtbFormula.SelectionCharOffset = 0;
                rtbFormula.ResumeLayout();
            }
        }

        /// <summary>代入式里的样本项：均值给 n×x̄，标准差给 (n−1)×s²，最多展开两小时</summary>
        private static string BuildTerms(List<VisionCpkHourRecord> rows, bool forMean)
        {
            if (rows == null || rows.Count == 0) return "…";

            int take = Math.Min(2, rows.Count);

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < take; i++)
            {
                VisionCpkHourRecord row = rows[i];

                if (i > 0) builder.Append(" + ");

                if (forMean)
                {
                    builder.Append(row.SampleCount.ToString("0"))
                           .Append("×")
                           .Append(FormatValue(row.MeanValue));
                }
                else
                {
                    builder.Append(Math.Max(0, row.SampleCount - 1).ToString("0"))
                           .Append("×")
                           .Append(FormatSigma(row.StdDev))
                           .Append("²");
                }
            }

            if (rows.Count > take) builder.Append(" + …");

            return builder.ToString();
        }

        /// <summary>公式面板的小标题（加粗深色 + 换行）</summary>
        private void WriteCaption(string text)
        {
            WriteRun(text, Color.FromArgb(48, 49, 51), true, 0);
            WriteNewLine();
        }

        /// <summary>
        /// 写一行公式，模板里支持 _{x} 下标与 ^{x} 上标：
        /// 例如 "σ = √[ Σ(n_{i}−1)·s_{i}^{2} / Σ(n_{i}−1) ]"。
        /// </summary>
        private void WriteMath(string template, Color color, bool bold)
        {
            if (string.IsNullOrEmpty(template)) return;

            StringBuilder plain = new StringBuilder();
            int index = 0;

            while (index < template.Length)
            {
                char current = template[index];

                if ((current == '_' || current == '^') && index + 1 < template.Length && template[index + 1] == '{')
                {
                    int end = template.IndexOf('}', index + 2);

                    if (end > 0)
                    {
                        if (plain.Length > 0)
                        {
                            WriteRun(plain.ToString(), color, bold, 0);
                            plain.Length = 0;
                        }

                        WriteRun(template.Substring(index + 2, end - index - 2), color, bold,
                            current == '_' ? -3 : 4);

                        index = end + 1;
                        continue;
                    }
                }

                plain.Append(current);
                index++;
            }

            if (plain.Length > 0) WriteRun(plain.ToString(), color, bold, 0);
        }

        /// <summary>往公式面板追加一段带样式的文字（offset：正数上标，负数下标）</summary>
        private void WriteRun(string text, Color color, bool bold, int charOffset)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (rtbFormula == null || rtbFormula.IsDisposed) return;

            rtbFormula.SelectionStart = rtbFormula.TextLength;
            rtbFormula.SelectionLength = 0;
            rtbFormula.SelectionColor = color;
            rtbFormula.SelectionFont = bold ? _formulaBoldFont : _formulaFont;
            rtbFormula.SelectionCharOffset = charOffset;
            rtbFormula.AppendText(text);
        }

        private void WriteNewLine()
        {
            WriteRun(Environment.NewLine, MainText, false, 0);
        }

        #endregion

        #region 图表一：24 小时均值趋势（Xbar）

        private void CanvasXbar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasXbar.ClientRectangle;

            if (bounds.Width < 200 || bounds.Height < 90) return;

            g.Clear(Color.White);

            if (!HasAnyHour())
            {
                DrawEmptyText(g, bounds, "暂无数据，请调整日期 / 检测项后点「查询」");
                return;
            }

            // 纵轴范围要同时装下规格限和 ±3σ，否则规格线会被裁掉
            double minHour;
            double maxHour;
            GetHourMeanRange(out minHour, out maxHour);

            double sigma = _stats.Sigma > 0 ? _stats.Sigma : 0;
            double mean = _stats.Mean;

            double lo = Math.Min(_lowerLimit, Math.Min(minHour, mean - 3 * sigma));
            double hi = Math.Max(_upperLimit, Math.Max(maxHour, mean + 3 * sigma));

            if (hi - lo < 1e-6)
            {
                hi = lo + Math.Max(0.01, Math.Abs(lo) * 0.02);
            }

            double pad = (hi - lo) * 0.06;
            lo -= pad;
            hi += pad;

            int labelWidth = TextRenderer.MeasureText(FormatValue(hi), _axisFont).Width;
            int left = Math.Max(36, labelWidth + 10);

            Rectangle plot = new Rectangle(left, ChartTop, bounds.Width - left - 10, bounds.Height - ChartTop - 20);

            if (plot.Width < 90 || plot.Height < 40) return;

            _plotXbar = plot;
            _slotXbar = plot.Width / (float)HoursPerDay;

            // 1) 横向刻度线 + 左侧数值（3 位小数）
            DrawValueAxis(g, plot, lo, hi, 4, false);

            // 2) ±3σ 统计带：均值上下各 3σ，用来判断“过程是否稳定在同一水平”
            if (sigma > 0)
            {
                float yTop = MapY(mean + 3 * sigma, plot, lo, hi);
                float yBottom = MapY(mean - 3 * sigma, plot, lo, hi);

                using (Brush brush = new SolidBrush(BandColor))
                {
                    g.FillRectangle(brush, plot.Left, yTop, plot.Width, Math.Max(1f, yBottom - yTop));
                }
            }

            // 3) 规格上下限（红虚线）+ 目标值（灰点线）
            using (Pen specPen = new Pen(SpecColor, 1.2f))
            {
                specPen.DashStyle = DashStyle.Dash;
                specPen.DashPattern = new float[] { 5f, 3f };

                if (_upperLimit > _lowerLimit)
                {
                    float yUsl = MapY(_upperLimit, plot, lo, hi);
                    float yLsl = MapY(_lowerLimit, plot, lo, hi);

                    g.DrawLine(specPen, plot.Left, yUsl, plot.Right, yUsl);
                    g.DrawLine(specPen, plot.Left, yLsl, plot.Right, yLsl);
                }
            }

            using (Pen targetPen = new Pen(TargetColor, 1f))
            {
                targetPen.DashStyle = DashStyle.Dot;

                float yTarget = MapY(_targetValue, plot, lo, hi);
                g.DrawLine(targetPen, plot.Left, yTarget, plot.Right, yTarget);
            }

            // 4) 均值折线：口径外的小时用浅灰连线，口径内用主色，避免“灰点连线造假”
            using (Pen pen = new Pen(MeanColor, 1.8f))
            using (Pen dimPen = new Pen(DimMeanColor, 1.4f))
            {
                int previous = -1;

                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    VisionCpkHourRecord row = _hour[hour];

                    if (row == null || row.SampleCount <= 0) continue;

                    if (previous >= 0)
                    {
                        VisionCpkHourRecord prevRow = _hour[previous];

                        float x1 = MapX(previous, plot);
                        float y1 = MapY(prevRow.MeanValue, plot, lo, hi);
                        float x2 = MapX(hour, plot);
                        float y2 = MapY(row.MeanValue, plot, lo, hi);

                        bool vivid = InShiftScope(previous) && InShiftScope(hour);

                        g.DrawLine(vivid ? pen : dimPen, x1, y1, x2, y2);
                    }

                    previous = hour;
                }
            }

            // 5) 均值点：超差红点、口径内蓝点、口径外灰点
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0) continue;

                float x = MapX(hour, plot);
                float y = MapY(row.MeanValue, plot, lo, hi);

                bool outOfSpec = row.MeanValue > _upperLimit || row.MeanValue < _lowerLimit;

                Color color = !InShiftScope(hour)
                    ? DimMeanColor
                    : (outOfSpec ? BadColor : MeanColor);

                float size = outOfSpec && InShiftScope(hour) ? 5f : 4f;

                using (Brush brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, x - size / 2f, y - size / 2f, size, size);
                }

                using (Pen border = new Pen(Color.White, 1f))
                {
                    g.DrawEllipse(border, x - size / 2f, y - size / 2f, size, size);
                }
            }

            // 6) 悬停高亮：竖条
            if (_hoverHour >= 0 && _hoverHour < HoursPerDay && _hour[_hoverHour] != null)
            {
                float x = plot.Left + _slotXbar * _hoverHour;

                using (Brush brush = new SolidBrush(Color.FromArgb(16, 37, 99, 235)))
                {
                    g.FillRectangle(brush, x, plot.Top, _slotXbar, plot.Height);
                }
            }

            // 7) 横轴小时号（每 2 小时一个）
            DrawHourAxis(g, plot);

            // 8) 图例：规格值直接写进图例，图上不再贴“USL 2.100”小框，免得盖住 24 个均值点
            DrawLegend(g, bounds, new LegendEntry[]
            {
                new LegendEntry("均值", MeanColor, false),
                new LegendEntry("±3σ", Color.FromArgb(150, 37, 99, 235), false),
                new LegendEntry("规格 " + FormatValue(_lowerLimit) + "~" + FormatValue(_upperLimit), SpecColor, true),
                new LegendEntry("目标 " + FormatValue(_targetValue), TargetColor, true)
            });

            // 9) 悬停提示（画在最上层，位置收在画布内）
            if (_hoverHour >= 0 && _hoverHour < HoursPerDay)
            {
                VisionCpkHourRecord hover = _hour[_hoverHour];

                if (hover != null)
                {
                    int anchorX = (int)MapX(_hoverHour, plot);
                    int anchorY = (int)MapY(hover.MeanValue, plot, lo, hi);

                    DrawHoverTip(g, bounds, new string[]
                    {
                        string.Format("{0:00}:00-{0:00}:59 · {1}{2}", _hoverHour,
                            IsDayShiftHour(_hoverHour) ? "白班" : "夜班",
                            InShiftScope(_hoverHour) ? string.Empty : "（口径外）"),
                        string.Format("样本 {0} · 均值 {1} · σ {2}", hover.SampleCount,
                            FormatValue(hover.MeanValue), FormatSigma(hover.StdDev)),
                        string.Format("Cp {0:0.00} · Cpk {1:0.00}", hover.Cp, hover.Cpk),
                        string.Format("最小 {0} / 最大 {1} · 超差 {2}",
                            FormatValue(hover.MinValue), FormatValue(hover.MaxValue), hover.OutOfSpecCount)
                    }, new Point(anchorX, anchorY));
                }
            }
        }

        #endregion

        #region 图表二：CPK 分级趋势

        private void CanvasCpk_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasCpk.ClientRectangle;

            if (bounds.Width < 180 || bounds.Height < 90) return;

            g.Clear(Color.White);

            if (!HasAnyHour())
            {
                DrawEmptyText(g, bounds, "暂无数据");
                return;
            }

            // 一小时的样本不足以算 σ 时 CPK 记 0，不算能力
            double maxCpk = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 1) continue;

                if (row.Cpk > maxCpk) maxCpk = row.Cpk;
            }

            double hi = Math.Max(2.0, Math.Ceiling(maxCpk * 1.2 * 2) / 2.0);

            int left = 30;
            Rectangle plot = new Rectangle(left, ChartTop, bounds.Width - left - 34, bounds.Height - ChartTop - 20);

            if (plot.Width < 80 || plot.Height < 40) return;

            _plotCpk = plot;
            _slotCpk = plot.Width / (float)HoursPerDay;

            DrawValueAxis(g, plot, 0, hi, 4, true);

            float barWidth = Math.Max(3f, Math.Min(11f, _slotCpk * 0.58f));


            // 柱子：按能力等级上色，口径外灰化
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 1) continue;

                double value = Math.Max(0, Math.Min(row.Cpk, hi));
                float height = (float)(plot.Height * value / hi);

                if (height < 1f) height = 1f;

                float leftX = plot.Left + _slotCpk * hour + (_slotCpk - barWidth) / 2f;

                Color color = !InShiftScope(hour)
                    ? DimBarColor
                    : GradeColor(row.Cpk);

                using (Brush brush = new SolidBrush(color))
                {
                    FillRoundedBar(g, new RectangleF(leftX, plot.Bottom - height, barWidth, height), 2f, brush);
                }

                // 24 根柱挤在 300 多像素里，柱顶标数值必然叠字，
                // 所以数值只放在悬停提示里，图上靠颜色 + 阈值线判断等级。
            }

            // 阈值线：1.33（优秀线）与 1.00（及格线），右侧标数值
            DrawThreshold(g, plot, hi, TargetCpk, WarnColor, "1.33");
            DrawThreshold(g, plot, hi, MinCpk, BadColor, "1.00");

            // 悬停高亮
            if (_hoverCpkHour >= 0 && _hoverCpkHour < HoursPerDay && _hour[_hoverCpkHour] != null)
            {
                float x = plot.Left + _slotCpk * _hoverCpkHour;

                using (Brush brush = new SolidBrush(Color.FromArgb(18, 37, 99, 235)))
                {
                    g.FillRectangle(brush, x, plot.Top, _slotCpk, plot.Height);
                }
            }

            DrawHourAxis(g, plot);

            // 悬停提示
            if (_hoverCpkHour >= 0 && _hoverCpkHour < HoursPerDay)
            {
                VisionCpkHourRecord hover = _hour[_hoverCpkHour];

                if (hover != null)
                {
                    int anchorX = (int)(plot.Left + _slotCpk * _hoverCpkHour + _slotCpk / 2f);
                    int anchorY = (int)(plot.Bottom - plot.Height * Math.Min(hover.Cpk, hi) / hi);

                    string grade;

                    if (hover.Cpk >= TargetCpk) grade = "能力充足";
                    else if (hover.Cpk >= MinCpk) grade = "勉强可用";
                    else grade = "能力不足";

                    DrawHoverTip(g, bounds, new string[]
                    {
                        string.Format("{0:00}:00 · CPK {1:0.00}（{2}）", _hoverCpkHour, hover.Cpk, grade),
                        string.Format("样本 {0} · 均值 {1} · σ {2}", hover.SampleCount,
                            FormatValue(hover.MeanValue), FormatSigma(hover.StdDev)),
                        string.Format("规格 {0} ~ {1} {2}", FormatValue(_lowerLimit),
                            FormatValue(_upperLimit), _unit)
                    }, new Point(anchorX, anchorY));
                }
            }
        }

        /// <summary>CPK 阈值虚线 + 右侧数值标签</summary>
        private void DrawThreshold(Graphics g, Rectangle plot, double hi, double value, Color color, string label)
        {
            if (value <= 0 || value >= hi) return;

            int y = plot.Bottom - (int)Math.Round(plot.Height * value / hi);

            using (Pen pen = new Pen(Color.FromArgb(180, color), 1f))
            {
                pen.DashStyle = DashStyle.Dash;
                pen.DashPattern = new float[] { 4f, 3f };
                g.DrawLine(pen, plot.Left, y, plot.Right, y);
            }

            TextRenderer.DrawText(g, label, _axisFont,
                new Rectangle(plot.Right + 3, y - 8, 30, 16),
                Color.FromArgb(190, color), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private static Color GradeColor(double cpk)
        {
            if (cpk >= TargetCpk) return GoodColor;
            if (cpk >= MinCpk) return WarnColor;
            return BadColor;
        }

        #endregion

        #region 图表三：分布能力图

        private void CanvasDist_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasDist.ClientRectangle;

            if (bounds.Width < 160 || bounds.Height < 90) return;

            g.Clear(Color.White);

            if (_stats.Count <= 0 || _stats.Sigma <= 0)
            {
                DrawEmptyText(g, bounds, "样本不足，无法画分布");
                return;
            }

            double mean = _stats.Mean;
            double sigma = _stats.Sigma;

            // 横轴范围：把规格限和 ±4σ 都包进来，超差尾巴才看得见
            double lo = Math.Min(_lowerLimit, mean - 4 * sigma);
            double hi = Math.Max(_upperLimit, mean + 4 * sigma);

            if (hi - lo < 1e-6)
            {
                hi = lo + Math.Max(0.01, Math.Abs(lo) * 0.02);
            }

            double pad = (hi - lo) * 0.06;
            lo -= pad;
            hi += pad;

            Rectangle plot = new Rectangle(10, ChartTop, bounds.Width - 20, bounds.Height - ChartTop - 22);

            if (plot.Width < 60 || plot.Height < 30) return;

            _plotDist = plot;

            // 正态曲线：峰值归一化到绘图区 88% 高，形状随 σ 变化
            double peak = 1.0 / (sigma * Math.Sqrt(2 * Math.PI));
            float baseY = plot.Bottom;

            PointF[] curve = BuildNormalCurve(plot, lo, hi, mean, sigma, peak);

            // 规格内区域（绿）/ 规格外区域（红）：按区间分段填色，边界准确
            FillCurveRange(g, plot, curve, lo, hi, _lowerLimit, _upperLimit, Color.FromArgb(48, 22, 163, 74));
            FillCurveRange(g, plot, curve, lo, hi, lo, Math.Min(_lowerLimit, hi), Color.FromArgb(60, 220, 38, 38));
            FillCurveRange(g, plot, curve, lo, hi, Math.Max(_upperLimit, lo), hi, Color.FromArgb(60, 220, 38, 38));

            // 曲线本身
            using (Pen pen = new Pen(Color.FromArgb(21, 128, 61), 1.6f))
            {
                g.DrawLines(pen, curve);
            }

            // 基线
            using (Pen axis = new Pen(BorderColor, 1f))
            {
                g.DrawLine(axis, plot.Left, baseY, plot.Right, baseY);
            }

            // 正态密度公式（曲线的来历）
            DrawFormulaHint(g, bounds, "φ(x) = exp(−(x−μ)²/(2σ²)) / (σ√2π)");

            // 规格上下限 + 均值线
            using (Pen specPen = new Pen(SpecColor, 1.2f))
            {
                specPen.DashStyle = DashStyle.Dash;

                if (_upperLimit > _lowerLimit)
                {
                    float xLsl = MapXValue(_lowerLimit, plot, lo, hi);
                    float xUsl = MapXValue(_upperLimit, plot, lo, hi);

                    g.DrawLine(specPen, xLsl, plot.Top, xLsl, baseY);
                    g.DrawLine(specPen, xUsl, plot.Top, xUsl, baseY);
                }
            }

            using (Pen meanPen = new Pen(MeanColor, 1.4f))
            {
                meanPen.DashStyle = DashStyle.Dash;
                meanPen.DashPattern = new float[] { 3f, 2f };

                float xMean = MapXValue(mean, plot, lo, hi);
                g.DrawLine(meanPen, xMean, plot.Top + 14, xMean, baseY);
            }

            // 底部标尺：只标 LSL 值 / μ / USL 值
            DrawValueLabels(g, plot, lo, hi, mean);

            // 右上角结论：Cp / Cpk / 预估不良，白底框避免压在曲线上看不清
            string[] lines = new string[]
            {
                string.Format("Cp {0:0.00} ／ Cpk {1:0.00}", _stats.Cp, _stats.Cpk),
                string.Format("μ {0}  σ {1}", FormatValue(mean), FormatSigma(sigma)),
                string.Format("预估不良 {0}", FormatPpm(_stats.Ppm))
            };

            DrawSummaryBlock(g, plot, lines);

            // 悬停：显示该位置的尺寸值（换算成实际单位）
            if (_hoverDist && _hoverPoint.X >= plot.Left && _hoverPoint.X <= plot.Right)
            {
                double value = lo + (hi - lo) * (_hoverPoint.X - plot.Left) / (double)plot.Width;

                using (Pen pen = new Pen(Color.FromArgb(160, 100, 116, 139), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    g.DrawLine(pen, _hoverPoint.X, plot.Top, _hoverPoint.X, baseY);
                }

                string text = FormatValue(value) + " " + _unit;

                TextRenderer.DrawText(g, text, _axisFont,
                    new Rectangle(_hoverPoint.X + 6, (int)baseY - 18, 90, 16), SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>按 μ/σ 生成正态曲线坐标点</summary>
        private static PointF[] BuildNormalCurve(Rectangle plot, double lo, double hi, double mean, double sigma, double peak)
        {
            int steps = Math.Max(60, plot.Width);

            PointF[] points = new PointF[steps + 1];

            for (int i = 0; i <= steps; i++)
            {
                double value = lo + (hi - lo) * i / steps;
                double density = Math.Exp(-(value - mean) * (value - mean) / (2 * sigma * sigma)) / (sigma * Math.Sqrt(2 * Math.PI));

                float x = plot.Left + plot.Width * (float)i / steps;
                float y = plot.Bottom - (float)(density / peak * plot.Height * 0.88);

                points[i] = new PointF(x, y);
            }

            return points;
        }

        /// <summary>把曲线与基线之间的某个 x 区间填色（规格内 / 超差区）</summary>
        private static void FillCurveRange(Graphics g, Rectangle plot, PointF[] curve,
            double lo, double hi, double from, double to, Color color)
        {
            if (to <= from) return;

            // 把 [from,to] 换算成曲线的采样下标区间
            int start = (int)Math.Floor((from - lo) / (hi - lo) * (curve.Length - 1));
            int end = (int)Math.Ceiling((to - lo) / (hi - lo) * (curve.Length - 1));

            if (start < 0) start = 0;
            if (end > curve.Length - 1) end = curve.Length - 1;
            if (end <= start) return;

            PointF[] polygon = new PointF[end - start + 3];

            polygon[0] = new PointF(curve[start].X, plot.Bottom);

            for (int i = start; i <= end; i++)
            {
                polygon[i - start + 1] = curve[i];
            }

            polygon[polygon.Length - 1] = new PointF(curve[end].X, plot.Bottom);

            using (Brush brush = new SolidBrush(color))
            {
                g.FillPolygon(brush, polygon);
            }
        }

        /// <summary>分布图底部坐标标注：LSL 值 / μ / USL 值（都带数值，省掉两端重复的极值）</summary>
        private void DrawValueLabels(Graphics g, Rectangle plot, double lo, double hi, double mean)
        {
            int y = plot.Bottom + 3;
            int xMean = (int)MapXValue(mean, plot, lo, hi);

            TextRenderer.DrawText(g, FormatValue(mean), _axisFont,
                new Rectangle(xMean - 40, y, 80, 15), MeanColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (_upperLimit > _lowerLimit)
            {
                int xLsl = (int)MapXValue(_lowerLimit, plot, lo, hi);
                int xUsl = (int)MapXValue(_upperLimit, plot, lo, hi);

                // 规格限贴着左右边界时，标签往里收，避免被裁
                int lslLeft = Math.Max(plot.Left - 4, xLsl - 34);
                int uslLeft = Math.Min(plot.Right - 60, xUsl - 20);

                TextRenderer.DrawText(g, "LSL " + FormatValue(_lowerLimit), _axisFont,
                    new Rectangle(lslLeft, y, 76, 15), SpecColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, "USL " + FormatValue(_upperLimit), _axisFont,
                    new Rectangle(uslLeft, y, 80, 15), SpecColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>分布图右上角的结论框：白底 + 细边，三行</summary>
        private void DrawSummaryBlock(Graphics g, Rectangle plot, string[] lines)
        {
            if (lines == null || lines.Length == 0) return;

            int textWidth = 0;

            foreach (string line in lines)
            {
                int width = TextRenderer.MeasureText(line, _tagFont).Width;
                if (width > textWidth) textWidth = width;
            }

            int boxWidth = Math.Min(textWidth + 12, plot.Width - 4);
            int boxHeight = lines.Length * 15 + 6;

            Rectangle box = new Rectangle(plot.Right - boxWidth - 2, plot.Top + 1, boxWidth, boxHeight);

            using (Brush back = new SolidBrush(Color.FromArgb(238, 255, 255, 255)))
            {
                g.FillRectangle(back, box);
            }

            using (Pen border = new Pen(Color.FromArgb(226, 230, 236)))
            {
                g.DrawRectangle(border, box);
            }

            int textY = box.Top + 3;

            foreach (string line in lines)
            {
                TextRenderer.DrawText(g, line, _tagFont,
                    new Rectangle(box.Left + 6, textY, box.Width - 8, 15),
                    _stats.GradeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                textY += 15;
            }
        }

        #endregion

        #region 通用绘制

        /// <summary>图表顶部留给图例/标注的高度</summary>
        private const int ChartTop = 28;

        /// <summary>数值 → 纵坐标</summary>
        private static float MapY(double value, Rectangle plot, double lo, double hi)
        {
            if (hi - lo < 1e-9) return plot.Bottom;

            double ratio = (value - lo) / (hi - lo);

            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;

            return plot.Bottom - (float)(plot.Height * ratio);
        }

        /// <summary>数值 → 横坐标（分布图用）</summary>
        private static float MapXValue(double value, Rectangle plot, double lo, double hi)
        {
            if (hi - lo < 1e-9) return plot.Left;

            double ratio = (value - lo) / (hi - lo);

            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;

            return plot.Left + (float)(plot.Width * ratio);
        }

        /// <summary>小时中心 → 横坐标</summary>
        private static float MapX(int hour, Rectangle plot)
        {
            return plot.Left + plot.Width * (hour + 0.5f) / HoursPerDay;
        }

        /// <summary>左侧纵向刻度 + 横向虚线网格</summary>
        private void DrawValueAxis(Graphics g, Rectangle plot, double lo, double hi, int divisions, bool shortFormat)
        {
            for (int i = 0; i <= divisions; i++)
            {
                double value = hi - (hi - lo) * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                using (Pen pen = new Pen(GridColor, 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    g.DrawLine(pen, plot.Left, y, plot.Right, y);
                }

                string text = shortFormat ? value.ToString("0.0") : FormatValue(value);

                TextRenderer.DrawText(g, text, _axisFont,
                    new Rectangle(0, y - 9, plot.Left - 5, 18), AxisColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>横轴小时号：每 2 小时标一个</summary>
        private void DrawHourAxis(Graphics g, Rectangle plot)
        {
            for (int hour = 0; hour < HoursPerDay; hour += 2)
            {
                float x = MapX(hour, plot);

                TextRenderer.DrawText(g, hour.ToString("00"), _axisFont,
                    new Rectangle((int)x - 12, plot.Bottom + 3, 24, 15),
                    InShiftScope(hour) ? AxisColor : DimTextColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>图例（右上角，右对齐；太宽时自动收紧间距）</summary>
        private void DrawLegend(Graphics g, Rectangle bounds, LegendEntry[] entries)
        {
            if (entries == null || entries.Length == 0) return;

            int gap = 12;
            int swatch = 14;

            int totalWidth = 0;

            foreach (LegendEntry entry in entries)
            {
                totalWidth += swatch + 4 + TextRenderer.MeasureText(entry.Text, _legendFont).Width + gap;
            }

            totalWidth -= gap;

            // 画布窄的时候（例如只有三分之一宽度）先压缩间距
            if (totalWidth > bounds.Width - 12 && gap > 6)
            {
                gap = 6;
                totalWidth = 0;

                foreach (LegendEntry entry in entries)
                {
                    totalWidth += swatch + 4 + TextRenderer.MeasureText(entry.Text, _legendFont).Width + gap;
                }

                totalWidth -= gap;
            }

            int x = bounds.Right - 6 - totalWidth;

            if (x < 2) x = 2;

            int y = 5;

            foreach (LegendEntry entry in entries)
            {
                int textWidth = TextRenderer.MeasureText(entry.Text, _legendFont).Width;

                if (entry.Dashed)
                {
                    using (Pen pen = new Pen(entry.Color, 1.4f))
                    {
                        pen.DashStyle = DashStyle.Dash;
                        pen.DashPattern = new float[] { 3f, 2f };
                        g.DrawLine(pen, x, y + 7, x + swatch, y + 7);
                    }
                }
                else
                {
                    using (Brush brush = new SolidBrush(entry.Color))
                    {
                        g.FillRectangle(brush, x, y + 3, swatch, 8);
                    }
                }

                TextRenderer.DrawText(g, entry.Text, _legendFont,
                    new Rectangle(x + swatch + 4, y, textWidth + 2, 16), SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                x += swatch + 4 + textWidth + gap;
            }
        }

        /// <summary>空数据提示</summary>
        private void DrawEmptyText(Graphics g, Rectangle bounds, string text)
        {
            TextRenderer.DrawText(g, text, _emptyFont, bounds, DimTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>图表左上角的公式标注（浅灰小字，压在标题行左侧，不占绘图区）</summary>
        private void DrawFormulaHint(Graphics g, Rectangle bounds, string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            int width = Math.Min(Math.Max(60, bounds.Width / 2 + 40), bounds.Width - 8);

            TextRenderer.DrawText(g, text, _axisFont, new Rectangle(4, 3, width, 16),
                Color.FromArgb(158, 112, 116, 124),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        /// <summary>圆角柱（上圆下方），半径太大时自动收缩，避免窄柱画成椭圆</summary>
        private static void FillRoundedBar(Graphics g, RectangleF rect, float radius, Brush brush)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;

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
                path.AddLine(rect.Right, rect.Top + r, rect.Right, rect.Bottom);
                path.AddLine(rect.Right, rect.Bottom, rect.Left, rect.Bottom);
                path.AddLine(rect.Left, rect.Bottom, rect.Left, rect.Top + r);
                path.CloseFigure();

                g.FillPath(brush, path);
            }
        }

        /// <summary>悬停提示框：白底 + 细边 + 阴影，自动避让画布边界</summary>
        private void DrawHoverTip(Graphics g, Rectangle bounds, string[] lines, Point anchor)
        {
            if (lines == null || lines.Length == 0) return;

            int textWidth = 0;

            foreach (string line in lines)
            {
                int width = TextRenderer.MeasureText(line, _valueFont).Width;
                if (width > textWidth) textWidth = width;
            }

            int boxWidth = Math.Min(textWidth + 18, Math.Max(80, bounds.Width - 6));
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
                TextRenderer.DrawText(g, line, _valueFont,
                    new Rectangle(box.Left + 9, textY, box.Width - 14, 16),
                    MainText, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                textY += 16;
            }
        }

        private void InvalidateCharts()
        {
            canvasXbar.Invalidate();
            canvasCpk.Invalidate();
            canvasDist.Invalidate();
        }

        #endregion

        #region 悬停

        private void CanvasXbar_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverPoint = e.Location;

            int hour = -1;

            if (_plotXbar.Width > 0 && _plotXbar.Contains(e.Location) && _slotXbar > 0)
            {
                hour = (int)((e.X - _plotXbar.Left) / _slotXbar);
            }

            if (hour < 0 || hour >= HoursPerDay || _hour[hour] == null) hour = -1;

            if (hour != _hoverHour)
            {
                _hoverHour = hour;
                canvasXbar.Invalidate();
            }
        }

        private void CanvasCpk_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverPoint = e.Location;

            int hour = -1;

            if (_plotCpk.Width > 0 && _plotCpk.Contains(e.Location) && _slotCpk > 0)
            {
                hour = (int)((e.X - _plotCpk.Left) / _slotCpk);
            }

            if (hour < 0 || hour >= HoursPerDay || _hour[hour] == null) hour = -1;

            if (hour != _hoverCpkHour)
            {
                _hoverCpkHour = hour;
                canvasCpk.Invalidate();
            }
        }

        private void CanvasDist_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverPoint = e.Location;

            bool inside = _plotDist.Width > 0 && _plotDist.Contains(e.Location);

            if (inside != _hoverDist)
            {
                _hoverDist = inside;
                canvasDist.Invalidate();
            }
            else if (inside)
            {
                canvasDist.Invalidate();
            }
        }

        private void Canvas_MouseLeave(object sender, EventArgs e)
        {
            bool changed = false;

            if (_hoverHour != -1) { _hoverHour = -1; changed = true; }
            if (_hoverCpkHour != -1) { _hoverCpkHour = -1; changed = true; }
            if (_hoverDist) { _hoverDist = false; changed = true; }

            if (changed) InvalidateCharts();
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：有库写库（先删该机台/检测项当天的旧演示行），无库只做内存预设</summary>
        private void OnDemoClick(object sender, EventArgs e)
        {
            DeviceItem device = cboDevice.SelectedItem as DeviceItem;
            ItemSpec item = cboItem.SelectedItem as ItemSpec ?? ItemSpecs[0];
            DateTime date = dtpDate.Value.Date;

            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;

            try
            {
                List<VisionCpkHourRecord> rows = new List<VisionCpkHourRecord>();

                // 「全部机台」时给每台机台各生成一套，页面上再合并
                List<DeviceItem> targets = new List<DeviceItem>();

                if (device == null || device.Id <= 0)
                {
                    targets.AddRange(_devices);
                    if (targets.Count == 0) targets.Add(new DeviceItem(0, "WELD-01", "全部机台"));
                }
                else
                {
                    targets.Add(device);
                }

                foreach (DeviceItem target in targets)
                {
                    rows.AddRange(GenerateDay(target.Code, item, date));
                }

                bool written = false;

                if (EnsureTable())
                {
                    try
                    {
                        string day = date.ToString("yyyy-MM-dd");

                        // 只清“演示数据”，真实测量记录一条都不动
                        int removed = 0;

                        foreach (DeviceItem target in targets)
                        {
                            string code = target.Code;
                            string itemName = item.Name;

                            removed += FreeSQLHelper.Delete<VisionCpkHourRecord>(
                                r => r.RecordDate == day && r.DeviceCode == code && r.ItemName == itemName
                                     && r.Remark == "演示数据");
                        }

                        foreach (VisionCpkHourRecord row in rows)
                        {
                            row.Remark = "演示数据";
                        }

                        FreeSQLHelper.InsertBatch(rows);
                        written = true;

                        AppendLog(string.Format("演示数据：{0}/{1} {2:MM-dd}，清旧 {3} 条，写入 {4} 条",
                            targets.Count > 1 ? "全部机台" : targets[0].Name, item.Name, date, removed, rows.Count));
                    }
                    catch (Exception ex)
                    {
                        AppendLog("写入演示数据失败，改为只显示内存数据：" + ex.Message, LogLevel.Warn);
                        LogHelper.Error(ex, "视觉CPK：写入演示数据失败", LogCategory);
                    }
                }

                if (!written)
                {
                    _rows.Clear();
                    _rows.AddRange(MergeToHours(rows, date));
                    _fromDatabase = false;
                    _dataNote = "数据库不可用，演示数据只放在内存";

                    ApplyAggregation();
                    UpdateKpi();
                    BindDetail();
                    UpdateSortGlyph();
                    InvalidateCharts();
                    UpdateStatus();

                    AppendLog(string.Format("数据库不可用，演示数据只放在内存：{0} · {1} · 24 条",
                        targets[0].Name, item.Name), LogLevel.Warn);
                }
                else
                {
                    QueryData();

                    AppendLog("演示数据已写入 " + FreeSQLHelper.GetTableName(typeof(VisionCpkHourRecord)) +
                              "（remark = 演示数据）");
                }
            }
            catch (Exception ex)
            {
                AppendLog("生成演示数据失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "视觉CPK：生成演示数据失败", LogCategory);

                MessageBox.Show(this, "生成演示数据失败：\r\n" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = previous;
            }
        }

        /// <summary>导出当前明细（小时行 + 合计 + 口径说明）为 CSV</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_view.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "导出视觉CPK明细";
            dialog.Filter = "CSV 文件(*.csv)|*.csv";
            dialog.FileName = string.Format("视觉CPK_{0}_{1}.csv", _date.ToString("yyyyMMdd"),
                (cboItem.SelectedItem as ItemSpec ?? ItemSpecs[0]).Name);

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                DeviceItem device = cboDevice.SelectedItem as DeviceItem;
                ItemSpec item = cboItem.SelectedItem as ItemSpec ?? ItemSpecs[0];

                File.WriteAllText(dialog.FileName, BuildCsvText(device, item), new UTF8Encoding(true));

                AppendLog("已导出 CSV：" + dialog.FileName, LogLevel.Success);
                LogHelper.Info("视觉CPK导出 CSV：" + dialog.FileName, LogCategory);
            }
            catch (Exception ex)
            {
                AppendLog("导出失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "视觉CPK：导出 CSV 失败", LogCategory);

                MessageBox.Show(this, "导出失败：\r\n" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 生成导出内容（小时行 + 合计行 + 口径说明）。
        /// 单独抽出来是为了便于替换导出方式（比如以后改成 Excel / 直接传 MES）而不动界面逻辑。
        /// </summary>
        private string BuildCsvText(DeviceItem device, ItemSpec item)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("时间,班次,样本数,均值,标准差,最小,最大,Cp,Cpk,超差件,检测项,单位");

            foreach (VisionCpkHourRecord row in _view)
            {
                builder.AppendFormat("{0:00}:00,{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}\r\n",
                    row.HourIndex,
                    IsDayShiftHour(row.HourIndex) ? "白班" : "夜班",
                    row.SampleCount,
                    Csv(row.MeanValue.ToString("0.0000")),
                    Csv(row.StdDev.ToString("0.0000")),
                    Csv(row.MinValue.ToString("0.0000")),
                    Csv(row.MaxValue.ToString("0.0000")),
                    row.SampleCount > 1 ? row.Cp.ToString("0.00") : string.Empty,
                    row.SampleCount > 1 ? row.Cpk.ToString("0.00") : string.Empty,
                    row.OutOfSpecCount,
                    Csv(row.ItemName),
                    Csv(row.Unit));
            }

            builder.AppendLine();
            builder.AppendFormat("合计,{0},{1},{2},{3},{4},{5},{6:0.00},{7:0.00},{8},{9},{10}\r\n",
                Convert.ToString(cboShift.SelectedItem),
                _stats.Count,
                FormatValue(_stats.Mean), FormatSigma(_stats.Sigma),
                _stats.Count > 0 ? FormatValue(GetMinValue()) : string.Empty,
                _stats.Count > 0 ? FormatValue(GetMaxValue()) : string.Empty,
                _stats.Cp, _stats.Cpk, _stats.OutOfSpec,
                Csv(item == null ? string.Empty : item.Name), Csv(_unit));

            builder.AppendLine();
            builder.AppendFormat("统计日期,{0:yyyy-MM-dd}\r\n", _date);
            builder.AppendFormat("机台,{0}\r\n", device == null || device.Id <= 0 ? "全部机台" : device.Name);
            builder.AppendFormat("检测项,{0}\r\n", item == null ? string.Empty : item.Name);
            builder.AppendFormat("规格,{0} ~ {1} {2}\r\n", FormatValue(_lowerLimit), FormatValue(_upperLimit), _unit);
            builder.AppendFormat("目标值,{0}\r\n", FormatValue(_targetValue));
            builder.AppendFormat("样本数,{0}\r\n", _stats.Count);
            builder.AppendFormat("班次口径,{0}\r\n", Convert.ToString(cboShift.SelectedItem));
            builder.AppendFormat("CPK 目标,≥{0:0.00}（{1}）\r\n", TargetCpk, _stats.GradeName);
            builder.AppendFormat("预估不良,{0}\r\n", FormatPpm(_stats.Ppm));
            builder.AppendFormat("数据来源,{0}\r\n", _fromDatabase ? "tb_vision_cpk_record" : _dataNote);
            builder.AppendFormat("导出时间,{0:yyyy-MM-dd HH:mm:ss}\r\n", DateTime.Now);

            return builder.ToString();
        }

        /// <summary>当前口径下的最小测量值</summary>
        private double GetMinValue()
        {
            double min = double.MaxValue;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0 || !InShiftScope(hour)) continue;
                if (row.MinValue < min) min = row.MinValue;
            }

            return min == double.MaxValue ? 0 : min;
        }

        /// <summary>当前口径下的最大测量值</summary>
        private double GetMaxValue()
        {
            double max = double.MinValue;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                VisionCpkHourRecord row = _hour[hour];

                if (row == null || row.SampleCount <= 0 || !InShiftScope(hour)) continue;
                if (row.MaxValue > max) max = row.MaxValue;
            }

            return max == double.MinValue ? 0 : max;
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

        #region 日志与工具

        /// <summary>日志面板追加一行（分级着色 + 自动裁掉最老的行）</summary>
        private void AppendLog(string message)
        {
            AppendLog(message, LogLevel.Info);
        }

        private void AppendLog(string message, LogLevel level)
        {
            if (rtbLog == null || rtbLog.IsDisposed) return;

            Color color;

            switch (level)
            {
                case LogLevel.Success: color = GoodColor; break;
                case LogLevel.Warn: color = WarnColor; break;
                case LogLevel.Error: color = BadColor; break;
                default: color = Color.FromArgb(78, 82, 90); break;
            }

            string line = DateTime.Now.ToString("HH:mm:ss") + "  " + message + Environment.NewLine;

            // 行数超限时一次性砍掉最前面的若干行，避免每行都做一次全文重排
            if (rtbLog.Lines.Length > MaxLogLines)
            {
                rtbLog.Clear();
                AppendLog("（日志超过 " + MaxLogLines + " 行，已清理旧内容）", LogLevel.Warn);
            }

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(line);
            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        /// <summary>数值显示：统一 3 位小数（视觉尺寸基本是 0.001mm 级）</summary>
        private static string FormatValue(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return "-";

            return value.ToString("0.000", CultureInfo.InvariantCulture);
        }

        /// <summary>标准差显示：小于 0.01 时给 4 位小数，否则 3 位</summary>
        private static string FormatSigma(double sigma)
        {
            if (double.IsNaN(sigma) || double.IsInfinity(sigma)) return "-";

            return Math.Abs(sigma) < 0.01
                ? sigma.ToString("0.0000", CultureInfo.InvariantCulture)
                : sigma.ToString("0.000", CultureInfo.InvariantCulture);
        }

        /// <summary>不良率显示：小于 1000ppm 用 ppm，否则用百分比</summary>
        private static string FormatPpm(double ppm)
        {
            if (double.IsNaN(ppm) || ppm <= 0) return "0ppm";
            if (ppm < 1000) return ppm.ToString("0") + "ppm";

            return (ppm / 10000.0).ToString("0.00") + "%";
        }

        /// <summary>Panel 的 DoubleBuffered 是 protected，用反射打开（否则自绘会闪）</summary>
        private static void EnableDoubleBuffer(Control control)
        {
            if (control == null) return;

            try
            {
                PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);

                if (property != null) property.SetValue(control, true, null);
            }
            catch
            {
                // 反射失败只是会闪一下，不影响功能
            }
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
                    for (int i = 0; i < text.Length; i++)
                    {
                        hash ^= text[i];
                        hash *= 16777619;
                    }
                }

                return hash & 0x7FFFFFFF;
            }
        }

        #endregion
    }
}
