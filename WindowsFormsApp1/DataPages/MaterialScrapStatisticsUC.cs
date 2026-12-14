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
    /// 抛料统计（数据统计页的“抛料统计”按钮）：
    /// 按原因、物料、班次统计抛料数量与占比，24 小时趋势 + 原因占比 + 物料 TOP，明细与运行日志同屏。
    ///
    /// 数据落库（Entity.MaterialScrapHourRecord → tb_material_scrap_record）：
    ///   一条记录 = 某一小时里「某物料因某原因抛了 N 件」，是抛料明细的最小粒度；
    ///   页面按「机台 + 日期」把当天记录取出来，再在内存里做三种聚合：
    ///     按小时 + 班次 → 24 小时抛料柱状图 + 累计占比折线（白班蓝 / 夜班紫，非当前班次画灰）；
    ///     按原因       → 原因占比环形饼图（点切片直接下钻筛选）；
    ///     按物料       → 物料 TOP 横向条形图（点条形直接下钻筛选）。
    ///
    /// 页面构成（控件都在 MaterialScrapStatisticsUC.Designer.cs 里声明）：
    ///   1）筛选条：日期 / 机台 / 班次 / 物料 / 原因 + 查询、刷新、生成演示数据、导出 CSV；
    ///   2）KPI：抛料总数、折合重量、白班/夜班、主要原因、主要物料；
    ///   3）图表：每小时抛料（柱状 + 累计折线双轴）、原因占比（环形饼图）、物料 TOP（横向条形）；
    ///   4）底部：左抛料明细网格（点表头排序、双击行下钻），右运行日志（分色 + 清空）；
    ///   5）状态条：日期、机台、件数 / 重量、数据来源。
    ///
    /// 口径：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59（统计日期按自然日切分）；
    ///   - 占比 = 该维度抛料件数 / 当前筛选下的总件数；
    ///   - 物料 / 原因筛选影响 KPI、明细、饼图、条形图和 24 小时柱状图（保证图和 KPI 对得上）；
    ///     班次只决定“哪些小时上色”，口径外的小时画灰保留位置，避免柱子凭空消失。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()；
    /// 页面加载即自动查询当天数据。
    /// </summary>
    public partial class MaterialScrapStatisticsUC : SubPageBase
    {
        #region 常量与配色

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\Scrap）</summary>
        private const string LogCategory = "Scrap";

        private const int HoursPerDay = 24;
        private const int DayShiftStartHour = 8;
        private const int DayShiftEndHour = 19;

        /// <summary>日志最多保留多少行，超了从头截断，防止长时间运行内存涨</summary>
        private const int MaxLogLines = 400;

        // 图表边距
        private const int ChartLeft = 44;
        private const int ChartRight = 12;
        private const int ChartTop = 22;
        private const int ChartBottom = 20;

        // 小时图右侧给“累计占比”轴留的宽度
        private const int HourRightMargin = 40;

        private static readonly Color DayColor = Color.FromArgb(51, 112, 255);
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);
        private static readonly Color CumColor = Color.FromArgb(245, 158, 11);
        private static readonly Color DimColor = Color.FromArgb(226, 229, 235);
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);
        private static readonly Color WarnColor = Color.FromArgb(200, 60, 60);

        /// <summary>24 小时抛料倾向：早班爬坡、上下午高峰、午休/交接与夜班后段容易掉料</summary>
        private static readonly double[] HourFactors =
        {
            0.35, 0.30, 0.28, 0.30, 0.35, 0.45,
            0.60, 0.80, 1.00, 1.10, 1.15, 1.05,
            0.50, 0.95, 1.10, 1.05, 0.95, 0.75,
            0.65, 0.80, 0.95, 1.00, 0.85, 0.50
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

        /// <summary>物料台帐：单位重量用于把件数折成 kg</summary>
        private sealed class MaterialInfo
        {
            public MaterialInfo(string code, string name, double unitWeightKg)
            {
                Code = code;
                Name = name;
                UnitWeightKg = unitWeightKg;
            }

            public string Code { get; private set; }
            public string Name { get; private set; }

            /// <summary>单件重量（kg）</summary>
            public double UnitWeightKg { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>抛料原因：带固定配色，饼图和图例颜色一致</summary>
        private sealed class CauseInfo
        {
            public CauseInfo(string code, string name, Color color)
            {
                Code = code;
                Name = name;
                Color = color;
            }

            public string Code { get; private set; }
            public string Name { get; private set; }
            public Color Color { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>一组聚合结果（原因 / 物料通用）</summary>
        private sealed class Bucket
        {
            public string Code;
            public string Name;
            public Color Color;
            public int Qty;
            public double Weight;
            public double Percent;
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

        #region 台帐数据

        /// <summary>物料台帐（演示用；接 MES 后可改成从物料主数据读）</summary>
        private static readonly MaterialInfo[] Materials =
        {
            new MaterialInfo("MAT-01", "铜排 30×5", 0.36),
            new MaterialInfo("MAT-02", "铝箔 0.2mm", 0.02),
            new MaterialInfo("MAT-03", "焊丝 Φ1.2", 0.008),
            new MaterialInfo("MAT-04", "端子 T2", 0.012),
            new MaterialInfo("MAT-05", "绝缘纸", 0.005)
        };

        /// <summary>抛料原因台帐</summary>
        private static readonly CauseInfo[] Causes =
        {
            new CauseInfo("SCR-01", "来料不良", Color.FromArgb(225, 77, 67)),
            new CauseInfo("SCR-02", "设备卡料", Color.FromArgb(245, 158, 11)),
            new CauseInfo("SCR-03", "程序调试", Color.FromArgb(51, 112, 255)),
            new CauseInfo("SCR-04", "人为操作", Color.FromArgb(13, 148, 136)),
            new CauseInfo("SCR-05", "换型废料", Color.FromArgb(110, 63, 209))
        };

        /// <summary>各原因的权重（越常见越靠前，预设数据按它分布）</summary>
        private static readonly int[] CauseWeights = { 34, 26, 14, 16, 10 };

        /// <summary>各物料的权重</summary>
        private static readonly int[] MaterialWeights = { 30, 24, 20, 16, 10 };

        #endregion

        #region 字段

        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>当前日期 + 机台的全部抛料记录</summary>
        private readonly List<MaterialScrapHourRecord> _rows = new List<MaterialScrapHourRecord>();

        /// <summary>应用筛选后的记录（KPI / 明细 / 饼图 / 条形图都基于它）</summary>
        private readonly List<MaterialScrapHourRecord> _filtered = new List<MaterialScrapHourRecord>();

        /// <summary>24 小时抛料件数（全部 / 白班 / 夜班）</summary>
        private readonly int[] _hourTotal = new int[HoursPerDay];
        private readonly int[] _hourDay = new int[HoursPerDay];
        private readonly int[] _hourNight = new int[HoursPerDay];

        /// <summary>物料条形图的命中区域（绘制时记下，点击时用来判断点了哪一行）</summary>
        private readonly List<Bucket> _matBuckets = new List<Bucket>();
        private int _matTop;
        private int _matRowHeight;

        /// <summary>饼图的命中区域（圆心 / 内外半径 / 切片顺序），用于点击下钻</summary>
        private PointF _causeCenter;
        private float _causeOuterRadius;
        private float _causeHoleRadius;
        private readonly List<Bucket> _causeSlices = new List<Bucket>();

        /// <summary>明细排序状态（列名 + 是否倒序），点表头切换</summary>
        private string _sortColumn = string.Empty;
        private bool _sortDescending;

        private Font _axisFont;
        private Font _legendFont;
        private Font _emptyFont;
        private Font _centerFont;

        /// <summary>小时柱状图上鼠标所在小时，-1 表示不在柱子上</summary>
        private int _hoverHour = -1;

        private bool _suppressEvents;
        private bool _querying;
        private bool _tableReady;
        private bool _fromDatabase;
        private string _dataNote = string.Empty;

        #endregion

        #region 构造与生命周期

        public MaterialScrapStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 7.5F);
            _legendFont = new Font("微软雅黑", 8F);
            _emptyFont = new Font("微软雅黑", 9F);
            _centerFont = new Font("微软雅黑", 11F, FontStyle.Bold);

            dtpDate.Value = DateTime.Today;

            EnableDoubleBuffer(canvasHour);
            EnableDoubleBuffer(canvasCause);
            EnableDoubleBuffer(canvasMaterial);

            canvasHour.Paint += CanvasHour_Paint;
            canvasHour.MouseMove += CanvasHour_MouseMove;
            canvasHour.MouseLeave += CanvasHour_MouseLeave;

            canvasCause.Paint += CanvasCause_Paint;
            canvasCause.MouseClick += CanvasCause_MouseClick;
            canvasCause.MouseMove += CanvasCause_MouseMove;

            canvasMaterial.Paint += CanvasMaterial_Paint;
            canvasMaterial.MouseClick += CanvasMaterial_MouseClick;

            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            btnClearLog.Click += OnClearLogClick;

            dtpDate.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnFilterChanged;
            cboShift.SelectedIndexChanged += OnShiftFilterChanged;
            cboMaterial.SelectedIndexChanged += OnFilterChanged;
            cboCause.SelectedIndexChanged += OnFilterChanged;

            gridDetail.CellDoubleClick += OnDetailCellDoubleClick;

            toolTip1.SetToolTip(btnDemo, "删除该机台当天的抛料记录，重新生成 24 小时预设并写入数据库");
            toolTip1.SetToolTip(btnExport, "导出抛料明细 + 按小时 / 原因 / 物料三张汇总表");
            toolTip1.SetToolTip(dtpDate, "统计日期（按自然日，白班 08:00-19:59）");
            toolTip1.SetToolTip(btnClearLog, "清空右侧运行日志（不影响文件日志）");
            toolTip1.SetToolTip(canvasCause, "点击扇区：直接按该原因下钻筛选");
            toolTip1.SetToolTip(canvasMaterial, "点击条形：直接按该物料下钻筛选");
            toolTip1.SetToolTip(gridDetail, "点表头排序；双击某行：按该行的物料 + 原因下钻");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装筛选下拉（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildGridColumns();
            LoadDevices();
            LoadFilterCombo();

            AppendLog("页面初始化完成：" + _devices.Count + " 台设备，" + Materials.Length + " 种物料，" + Causes.Length + " 类原因");
            LogHelper.Info("抛料统计页初始化完成", PageLogCategory);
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
            if (_centerFont != null) { _centerFont.Dispose(); _centerFont = null; }
        }

        #endregion

        #region 初始化

        /// <summary>明细列：时间 / 班次 / 物料 / 原因 / 数量 / 重量 / 占比 / 备注</summary>
        private void BuildGridColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddColumn("colTime", "时间", 66, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colShift", "班次", 44, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("colMaterial", "物料", 128, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colCause", "原因", 92, DataGridViewContentAlignment.MiddleLeft);
            AddColumn("colQty", "数量(件)", 62, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colWeight", "重量(kg)", 68, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colPercent", "占比", 54, DataGridViewContentAlignment.MiddleRight);
            AddColumn("colRemark", "备注", 110, DataGridViewContentAlignment.MiddleLeft);
        }

        private void AddColumn(string name, string header, int weight, DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.Programmatic;   // 点表头自己排序，显示排序箭头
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

        /// <summary>班次 / 物料 / 原因下拉：第一项都是“全部”</summary>
        private void LoadFilterCombo()
        {
            _suppressEvents = true;

            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = 0;

            cboMaterial.Items.Clear();
            cboMaterial.Items.Add("全部物料");
            foreach (MaterialInfo material in Materials) cboMaterial.Items.Add(material);
            cboMaterial.SelectedIndex = 0;

            cboCause.Items.Clear();
            cboCause.Items.Add("全部原因");
            foreach (CauseInfo cause in Causes) cboCause.Items.Add(cause);
            cboCause.SelectedIndex = 0;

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

        /// <summary>日期 / 机台 / 物料 / 原因变了就重查（班次单独走轻量刷新）</summary>
        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || !Visible) return;
            QueryData();
        }

        /// <summary>班次只影响聚合口径，不重新取数</summary>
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

        /// <summary>点明细表头：按该列排序（数量 / 重量默认倒序，其余正序），再点一次反向</summary>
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
                _sortDescending = name == "colQty" || name == "colWeight" || name == "colPercent";
            }

            UpdateSortGlyph();
            BindDetail();

            AppendLog(string.Format("明细排序：{0} {1}",
                gridDetail.Columns[e.ColumnIndex].HeaderText,
                _sortDescending ? "降序" : "升序"));
        }

        /// <summary>双击明细行：按该行的物料 + 原因下钻（两个筛选一起生效，只查一次）</summary>
        private void OnDetailCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= gridDetail.Rows.Count) return;

            DataGridViewRow row = gridDetail.Rows[e.RowIndex];

            string materialName = Convert.ToString(row.Cells["colMaterial"].Value);
            string causeName = Convert.ToString(row.Cells["colCause"].Value);

            MaterialInfo material = null;
            foreach (MaterialInfo item in Materials)
            {
                if (item.Name == materialName) { material = item; break; }
            }

            CauseInfo cause = null;
            foreach (CauseInfo item in Causes)
            {
                if (item.Name == causeName) { cause = item; break; }
            }

            if (material == null && cause == null) return;

            _suppressEvents = true;
            if (material != null) cboMaterial.SelectedItem = material;
            if (cause != null) cboCause.SelectedItem = cause;
            _suppressEvents = false;

            QueryData();

            AppendLog(string.Format("下钻：物料 {0} + 原因 {1}",
                material == null ? "全部" : material.Name,
                cause == null ? "全部" : cause.Name));
        }

        #endregion

        #region 数据：建表、查询、预设

        /// <summary>表名（读实体 [Table] 特性，界面里不再写死字符串）</summary>
        private static string TableName
        {
            get { return FreeSQLHelper.GetTableName(typeof(MaterialScrapHourRecord)); }
        }

        /// <summary>表不存在就建（只建缺失，不动已有）</summary>
        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<MaterialScrapHourRecord>();
                _tableReady = true;

                if (created)
                {
                    AppendLog("已自动创建抛料统计表：" + TableName, LogLevel.Success);
                    LogHelper.Info("已创建抛料统计表：" + TableName, LogCategory);
                }
                return true;
            }
            catch (Exception ex)
            {
                AppendLog("创建抛料表失败：" + ex.Message, LogLevel.Error);
                LogHelper.Warn("创建抛料统计表失败：" + ex.Message, LogCategory);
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

                AppendLog(string.Format("查询完成：{0} · {1} · {2} 条记录 · 抛料 {3} 件",
                    SelectedDeviceName, date.ToString("yyyy-MM-dd"), _rows.Count, SumQty(_filtered)),
                    LogLevel.Success);
            }
            catch (Exception ex)
            {
                AppendLog("查询失败：" + ex.Message, LogLevel.Error);
                LogHelper.Error(ex, "抛料统计刷新失败", LogCategory);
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
                    // 只按机台取、日期在内存里筛（日期是定长 yyyy-MM-dd，避免 ORM 的字符串比较翻译问题）
                    List<MaterialScrapHourRecord> list = FreeSQLHelper.GetList<MaterialScrapHourRecord>(
                        r => r.DeviceCode == deviceCode,
                        r => r.Id);

                    if (list != null)
                    {
                        foreach (MaterialScrapHourRecord row in list)
                        {
                            if (row.RecordDate == dateText) _rows.Add(row);
                        }
                    }

                    if (_rows.Count == 0)
                    {
                        List<MaterialScrapHourRecord> preset = BuildPresetRows(date, deviceCode);

                        int affected = FreeSQLHelper.InsertBatch(preset);
                        _rows.AddRange(preset);

                        if (affected > 0)
                        {
                            AppendLog(string.Format("当天无数据，已生成 {0} 条预设抛料记录写入 {1}", affected, TableName),
                                LogLevel.Success);
                            LogHelper.Info(string.Format("抛料统计：{0} {1} 生成预设 {2} 条", deviceCode, dateText, affected), LogCategory);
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
                    AppendLog("读取抛料表失败，改用内存预设：" + ex.Message, LogLevel.Warn);
                    LogHelper.Warn("读取抛料统计表失败：" + ex.Message, LogCategory);
                    _rows.Clear();
                }
            }

            _rows.AddRange(BuildPresetRows(date, deviceCode));
            _dataNote = FreeSQLHelper.IsInitialized ? "数据库表不可用，当前仅内存显示" : "数据库未就绪，当前仅内存显示";
        }

        /// <summary>
        /// 生成某机台某天的抛料预设（种子 = 机台 + 日期，同一天反复进入结果一致）：
        /// 每个小时按 HourFactors 决定抛料次数（0~4 次），每次按权重抽物料与原因，
        /// 件数 1~6，重量 = 件数 × 物料单件重量。夜班整体低一档，换型小时（08、20 点）多“换型废料”。
        /// </summary>
        private List<MaterialScrapHourRecord> BuildPresetRows(DateTime date, string deviceCode)
        {
            List<MaterialScrapHourRecord> rows = new List<MaterialScrapHourRecord>();

            int seed = StableHash(deviceCode + "|SCRAP|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            Random random = new Random(seed);

            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // 当天整体“脏”程度：0.7~1.3，好日子与差日子拉开差距
            double mood = 0.7 + random.NextDouble() * 0.6;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool isDayShift = IsDayShiftHour(hour);
                double shiftFactor = isDayShift ? 1.0 : 0.75;
                double expect = HourFactors[hour] * shiftFactor * mood * 2.4;

                // 四舍五入 + 抖动，得到这个小时的抛料事件次数
                int events = (int)Math.Round(expect + (random.NextDouble() - 0.5) * 1.6);
                if (events < 0) events = 0;
                if (events > 4) events = 4;

                for (int k = 0; k < events; k++)
                {
                    MaterialInfo material = Materials[PickWeighted(random, MaterialWeights)];

                    int causeIndex;

                    // 换型小时（08 点、20 点）优先“换型废料”
                    if ((hour == 8 || hour == 20) && random.NextDouble() < 0.6)
                    {
                        causeIndex = 4;
                    }
                    else
                    {
                        causeIndex = PickWeighted(random, CauseWeights);
                    }

                    CauseInfo cause = Causes[causeIndex];

                    int qty = 1 + random.Next(6);

                    MaterialScrapHourRecord row = new MaterialScrapHourRecord();
                    row.DeviceCode = deviceCode;
                    row.RecordDate = dateText;
                    row.HourIndex = hour;
                    row.Shift = isDayShift ? 0 : 1;
                    row.MaterialCode = material.Code;
                    row.MaterialName = material.Name;
                    row.CauseCode = cause.Code;
                    row.CauseName = cause.Name;
                    row.ScrapQty = qty;
                    row.ScrapWeight = Math.Round(qty * material.UnitWeightKg, 3);
                    row.Remark = string.Empty;
                    row.CreateTime = now;

                    rows.Add(row);
                }
            }

            return rows;
        }

        /// <summary>按权重抽一个下标（权重和不必是 100，内部归一化）</summary>
        private static int PickWeighted(Random random, int[] weights)
        {
            int total = 0;
            foreach (int weight in weights) total += weight;

            int hit = random.Next(total);
            int sum = 0;

            for (int i = 0; i < weights.Length; i++)
            {
                sum += weights[i];
                if (hit < sum) return i;
            }
            return weights.Length - 1;
        }

        #endregion

        #region 聚合

        /// <summary>按当前筛选（班次 / 物料 / 原因）过滤并做小时、原因、物料三种聚合</summary>
        private void ApplyAggregation()
        {
            Array.Clear(_hourTotal, 0, HoursPerDay);
            Array.Clear(_hourDay, 0, HoursPerDay);
            Array.Clear(_hourNight, 0, HoursPerDay);

            _filtered.Clear();

            int shiftFilter = cboShift.SelectedIndex;              // 0 全部 1 白 2 夜
            MaterialInfo materialFilter = cboMaterial.SelectedItem as MaterialInfo;
            CauseInfo causeFilter = cboCause.SelectedItem as CauseInfo;

            foreach (MaterialScrapHourRecord row in _rows)
            {
                // 物料 / 原因筛选影响所有统计口径（包括 24 小时趋势，保证图和 KPI 对得上）
                if (materialFilter != null && row.MaterialCode != materialFilter.Code) continue;
                if (causeFilter != null && row.CauseCode != causeFilter.Code) continue;

                bool isDay = row.IsDayShift();

                if (row.HourIndex >= 0 && row.HourIndex < HoursPerDay)
                {
                    if (isDay) _hourDay[row.HourIndex] += row.ScrapQty;
                    else _hourNight[row.HourIndex] += row.ScrapQty;
                }

                // 班次只决定“哪些小时上色”，口径外的小时仍然画灰，不参与 KPI / 明细
                if (shiftFilter == 1 && !isDay) continue;
                if (shiftFilter == 2 && isDay) continue;

                _filtered.Add(row);
            }

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourTotal[hour] = _hourDay[hour] + _hourNight[hour];
            }
        }

        /// <summary>小时图上真正“上色”的那部分数量（全部班次 = 白+夜；白班/夜班只看本班）</summary>
        private int DisplayQty(int hour)
        {
            switch (cboShift.SelectedIndex)
            {
                case 1: return _hourDay[hour];
                case 2: return _hourNight[hour];
                default: return _hourTotal[hour];
            }
        }

        /// <summary>原因占比（按件数，降序）</summary>
        private List<Bucket> BuildCauseBuckets()
        {
            Dictionary<string, Bucket> map = new Dictionary<string, Bucket>(StringComparer.Ordinal);

            foreach (MaterialScrapHourRecord row in _filtered)
            {
                Bucket bucket;
                if (!map.TryGetValue(row.CauseCode, out bucket))
                {
                    bucket = new Bucket();
                    bucket.Code = row.CauseCode;
                    bucket.Name = string.IsNullOrWhiteSpace(row.CauseName) ? row.CauseCode : row.CauseName;
                    bucket.Color = ColorForCause(row.CauseCode);
                    map[row.CauseCode] = bucket;
                }

                bucket.Qty += row.ScrapQty;
                bucket.Weight += row.ScrapWeight;
            }

            return SortedBuckets(map);
        }

        /// <summary>物料占比（按件数，降序）</summary>
        private List<Bucket> BuildMaterialBuckets()
        {
            Dictionary<string, Bucket> map = new Dictionary<string, Bucket>(StringComparer.Ordinal);

            foreach (MaterialScrapHourRecord row in _filtered)
            {
                Bucket bucket;
                if (!map.TryGetValue(row.MaterialCode, out bucket))
                {
                    bucket = new Bucket();
                    bucket.Code = row.MaterialCode;
                    bucket.Name = string.IsNullOrWhiteSpace(row.MaterialName) ? row.MaterialCode : row.MaterialName;
                    bucket.Color = DayColor;
                    map[row.MaterialCode] = bucket;
                }

                bucket.Qty += row.ScrapQty;
                bucket.Weight += row.ScrapWeight;
            }

            return SortedBuckets(map);
        }

        private static List<Bucket> SortedBuckets(Dictionary<string, Bucket> map)
        {
            List<Bucket> list = new List<Bucket>(map.Values);

            list.Sort(delegate (Bucket a, Bucket b)
            {
                int compare = b.Qty.CompareTo(a.Qty);
                if (compare != 0) return compare;
                return string.CompareOrdinal(a.Code, b.Code);
            });

            int total = 0;
            foreach (Bucket bucket in list) total += bucket.Qty;

            foreach (Bucket bucket in list)
            {
                bucket.Percent = total <= 0 ? 0 : bucket.Qty * 100.0 / total;
            }

            return list;
        }

        private static int SumQty(List<MaterialScrapHourRecord> rows)
        {
            int total = 0;
            foreach (MaterialScrapHourRecord row in rows) total += row.ScrapQty;
            return total;
        }

        private static double SumWeight(List<MaterialScrapHourRecord> rows)
        {
            double total = 0;
            foreach (MaterialScrapHourRecord row in rows) total += row.ScrapWeight;
            return total;
        }

        private static Color ColorForCause(string causeCode)
        {
            foreach (CauseInfo cause in Causes)
            {
                if (cause.Code == causeCode) return cause.Color;
            }
            return Color.FromArgb(150, 154, 160);
        }

        #endregion

        #region 界面刷新

        /// <summary>KPI：总数 / 重量 / 白夜班 / 主要原因 / 主要物料</summary>
        private void UpdateKpi()
        {
            int total = 0;
            int dayQty = 0;
            int nightQty = 0;
            double weight = 0;

            foreach (MaterialScrapHourRecord row in _filtered)
            {
                total += row.ScrapQty;
                weight += row.ScrapWeight;

                if (row.IsDayShift()) dayQty += row.ScrapQty;
                else nightQty += row.ScrapQty;
            }

            List<Bucket> causes = BuildCauseBuckets();
            List<Bucket> materials = BuildMaterialBuckets();

            lblKpiValue1.Text = total.ToString("N0");
            lblKpiValue2.Text = weight.ToString("N2");
            lblKpiValue3.Text = string.Format("{0:N0} / {1:N0}", dayQty, nightQty);

            if (causes.Count > 0 && total > 0)
            {
                lblKpiValue4.Text = string.Format("{0}\n{1} 件 · {2:0.#}%",
                    causes[0].Name, causes[0].Qty, causes[0].Percent);
            }
            else
            {
                lblKpiValue4.Text = "—";
            }

            if (materials.Count > 0 && total > 0)
            {
                lblKpiValue5.Text = string.Format("{0}\n{1} 件 · {2:0.#}%",
                    materials[0].Name, materials[0].Qty, materials[0].Percent);
            }
            else
            {
                lblKpiValue5.Text = "—";
            }

            lblKpiCaption1.Text = string.Format("抛料总数（{0}，件）", Convert.ToString(cboShift.SelectedItem));
        }

        /// <summary>明细网格：逐条列出（小时 · 物料 · 原因），带当日占比，可按列排序</summary>
        private void BindDetail()
        {
            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            int total = SumQty(_filtered);

            List<MaterialScrapHourRecord> rows = new List<MaterialScrapHourRecord>(_filtered);

            if (_sortColumn.Length > 0)
            {
                rows.Sort(CompareByColumn);
            }
            else
            {
                rows.Sort(delegate (MaterialScrapHourRecord a, MaterialScrapHourRecord b)
                {
                    int compare = a.HourIndex.CompareTo(b.HourIndex);
                    if (compare != 0) return compare;
                    compare = string.CompareOrdinal(a.MaterialCode, b.MaterialCode);
                    if (compare != 0) return compare;
                    return string.CompareOrdinal(a.CauseCode, b.CauseCode);
                });
            }

            foreach (MaterialScrapHourRecord row in rows)
            {
                double percent = total <= 0 ? 0 : row.ScrapQty * 100.0 / total;

                int index = gridDetail.Rows.Add(
                    string.Format("{0:00}:00", row.HourIndex),
                    row.IsDayShift() ? "白班" : "夜班",
                    row.MaterialName,
                    row.CauseName,
                    row.ScrapQty.ToString("N0"),
                    row.ScrapWeight.ToString("0.###"),
                    percent.ToString("0.0") + "%",
                    row.Remark);

                DataGridViewRow gridRow = gridDetail.Rows[index];

                gridRow.Cells["colShift"].Style.ForeColor = row.IsDayShift() ? DayColor : NightColor;
                gridRow.Cells["colCause"].Style.ForeColor = ColorForCause(row.CauseCode);

                if (row.ScrapQty >= 5)
                {
                    gridRow.Cells["colQty"].Style.ForeColor = WarnColor;
                }
            }

            lblDetailTitle.Text = string.Format("抛料明细（{0} 条 · 合计 {1} 件 · {2:N2} kg）",
                rows.Count, total, SumWeight(rows));

            gridDetail.ResumeLayout();
        }

        /// <summary>按当前排序列比较两条明细</summary>
        private int CompareByColumn(MaterialScrapHourRecord a, MaterialScrapHourRecord b)
        {
            int compare;

            switch (_sortColumn)
            {
                case "colShift":
                    compare = a.Shift.CompareTo(b.Shift);
                    break;
                case "colMaterial":
                    compare = string.CompareOrdinal(a.MaterialName, b.MaterialName);
                    break;
                case "colCause":
                    compare = string.CompareOrdinal(a.CauseName, b.CauseName);
                    break;
                case "colQty":
                    compare = a.ScrapQty.CompareTo(b.ScrapQty);
                    break;
                case "colWeight":
                    compare = a.ScrapWeight.CompareTo(b.ScrapWeight);
                    break;
                case "colPercent":
                    compare = a.ScrapQty.CompareTo(b.ScrapQty);
                    break;
                case "colRemark":
                    compare = string.CompareOrdinal(a.Remark, b.Remark);
                    break;
                default:
                    compare = a.HourIndex.CompareTo(b.HourIndex);
                    break;
            }

            if (compare == 0) compare = a.HourIndex.CompareTo(b.HourIndex);

            return _sortDescending ? -compare : compare;
        }

        /// <summary>排序箭头：只在当前排序列上显示</summary>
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

        /// <summary>状态条：日期、机台、条数、重量、数据来源</summary>
        private void UpdateStatus(DateTime date)
        {
            int total = SumQty(_filtered);

            string source = _fromDatabase
                ? string.Format("数据来源：{0}（当天 {1} 条）", TableName, _rows.Count)
                : "数据来源：" + (_dataNote.Length > 0 ? _dataNote : "内存预设数据");

            lblStatus.Text = string.Format("{0:yyyy-MM-dd} · {1} · 抛料 {2:N0} 件 / {3:N2} kg · {4}",
                date, SelectedDeviceName, total, SumWeight(_filtered), source);

            lblHint.Text = string.Format("{0} · 点图表/双击明细可下钻", Convert.ToString(cboShift.SelectedItem));
        }

        private void ClearView(string message)
        {
            _rows.Clear();
            _filtered.Clear();
            Array.Clear(_hourTotal, 0, HoursPerDay);
            Array.Clear(_hourDay, 0, HoursPerDay);
            Array.Clear(_hourNight, 0, HoursPerDay);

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
            canvasHour.Invalidate();
            canvasCause.Invalidate();
            canvasMaterial.Invalidate();
        }

        /// <summary>往右下角日志追加一行（默认信息色）</summary>
        private void AppendLog(string message)
        {
            AppendLog(message, LogLevel.Info);
        }

        /// <summary>往右下角日志追加一行，按级别着色；同时写文件日志由调用方决定</summary>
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
                default: color = Color.FromArgb(78, 82, 90); break;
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

        #region 图表：24 小时抛料柱状图 + 累计占比折线

        /// <summary>小时图的坐标区（右侧留出累计占比轴）</summary>
        private Rectangle GetHourPlot(Rectangle bounds)
        {
            return new Rectangle(ChartLeft, ChartTop,
                bounds.Width - ChartLeft - HourRightMargin,
                bounds.Height - ChartTop - ChartBottom);
        }

        private void CanvasHour_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasHour.ClientRectangle;
            if (bounds.Width < 140 || bounds.Height < 80) return;

            g.Clear(Color.White);

            Rectangle plot = GetHourPlot(bounds);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            int maxValue = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                int value = DisplayQty(hour);
                if (value > maxValue) maxValue = value;
            }

            int scaleMax = StepCeiling(maxValue, 4);

            DrawGridAndYAxis(g, plot, 0, scaleMax, 4, "N0");
            DrawRightPercentAxis(g, plot, 4);

            float slot = plot.Width / (float)HoursPerDay;
            float barWidth = Math.Max(3f, Math.Min(20f, slot * 0.60f));

            int shiftFilter = cboShift.SelectedIndex;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool isDay = IsDayShiftHour(hour);
                int value = isDay ? _hourDay[hour] : _hourNight[hour];
                int display = DisplayQty(hour);

                float x = plot.Left + slot * hour + (slot - barWidth) / 2f;

                // 未命中当前班次口径的小时画灰，保留位置但不误导读数
                Color color = DimColor;

                if (shiftFilter == 0) color = isDay ? DayColor : NightColor;
                else if (shiftFilter == 1 && isDay) color = DayColor;
                else if (shiftFilter == 2 && !isDay) color = NightColor;

                if (value > 0)
                {
                    int height = Math.Max(2, (int)Math.Round(plot.Height * value / (double)scaleMax));

                    using (Brush brush = new SolidBrush(color))
                    {
                        FillRoundedBar(g, new RectangleF(x, plot.Bottom - height, barWidth, height), 2.5f, brush);
                    }
                }

                if (hour == _hoverHour)
                {
                    int height = value <= 0 ? 0 : Math.Max(2, (int)Math.Round(plot.Height * value / (double)scaleMax));
                    using (Pen pen = new Pen(Color.FromArgb(120, 130, 145), 1f))
                    {
                        g.DrawRectangle(pen, x - 1, plot.Bottom - height - 1, barWidth + 2, height + 2);
                    }
                }

                // 每隔 2 小时标一个刻度
                if (hour % 2 == 0)
                {
                    TextRenderer.DrawText(g, hour.ToString("00"), _axisFont ?? Font,
                        new Rectangle((int)(plot.Left + slot * hour) - 8, plot.Bottom + 2, 22, 16),
                        TextFaint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }

            // 累计占比折线（右轴 0~100%），让人一眼看到掉料集中在哪几个时段
            DrawCumulativeLine(g, plot, slot);

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(DayColor, "白班"),
                new LegendEntry(NightColor, "夜班"),
                new LegendEntry(CumColor, "累计%")
            });

            if (maxValue <= 0)
            {
                DrawEmptyText(g, plot, "当日无抛料记录，点「生成演示数据」");
            }
        }

        /// <summary>累计占比折线：按小时累计 DisplayQty 占全天的百分比</summary>
        private void DrawCumulativeLine(Graphics g, Rectangle plot, float slot)
        {
            int total = 0;
            for (int hour = 0; hour < HoursPerDay; hour++) total += DisplayQty(hour);

            if (total <= 0) return;

            List<PointF> points = new List<PointF>();
            double cumulative = 0;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                cumulative += DisplayQty(hour);

                float x = plot.Left + slot * hour + slot / 2f;
                float y = plot.Bottom - (float)(plot.Height * (cumulative / total));

                points.Add(new PointF(x, y));
            }

            using (Pen line = new Pen(CumColor, 1.8f))
            using (Brush dot = new SolidBrush(CumColor))
            using (Brush inner = new SolidBrush(Color.White))
            {
                if (points.Count > 1) g.DrawLines(line, points.ToArray());

                foreach (PointF point in points)
                {
                    g.FillEllipse(dot, point.X - 2.6f, point.Y - 2.6f, 5.2f, 5.2f);
                    g.FillEllipse(inner, point.X - 1f, point.Y - 1f, 2f, 2f);
                }
            }
        }

        /// <summary>右轴：累计占比 0~100%（4 等分）</summary>
        private void DrawRightPercentAxis(Graphics g, Rectangle plot, int divisions)
        {
            if (divisions <= 0) divisions = 4;

            for (int i = 0; i <= divisions; i++)
            {
                int value = 100 - 100 * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value + "%", _axisFont ?? Font,
                    new Rectangle(plot.Right + 4, y - 9, HourRightMargin - 6, 18),
                    CumColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        private void CanvasHour_MouseMove(object sender, MouseEventArgs e)
        {
            Rectangle bounds = canvasHour.ClientRectangle;
            Rectangle plot = GetHourPlot(bounds);

            int hour = -1;

            if (plot.Width > 0 && e.X >= plot.Left && e.X <= plot.Right && e.Y >= plot.Top && e.Y <= plot.Bottom)
            {
                hour = (int)((e.X - plot.Left) / (plot.Width / (float)HoursPerDay));
                if (hour < 0) hour = 0;
                if (hour >= HoursPerDay) hour = HoursPerDay - 1;
            }

            if (hour != _hoverHour)
            {
                _hoverHour = hour;
                canvasHour.Invalidate();
            }

            if (hour < 0)
            {
                toolTip1.SetToolTip(canvasHour, string.Empty);
                return;
            }

            toolTip1.SetToolTip(canvasHour, BuildHourTooltip(hour));
        }

        private void CanvasHour_MouseLeave(object sender, EventArgs e)
        {
            _hoverHour = -1;
            canvasHour.Invalidate();
            toolTip1.SetToolTip(canvasHour, string.Empty);
        }

        /// <summary>悬停提示：这个小时的总量、白夜班拆分，以及最主要的两个原因（跟着物料 / 原因筛选走）</summary>
        private string BuildHourTooltip(int hour)
        {
            int day = 0;
            int night = 0;
            Dictionary<string, Bucket> causes = new Dictionary<string, Bucket>(StringComparer.Ordinal);

            MaterialInfo materialFilter = cboMaterial.SelectedItem as MaterialInfo;
            CauseInfo causeFilter = cboCause.SelectedItem as CauseInfo;

            foreach (MaterialScrapHourRecord row in _rows)
            {
                if (row.HourIndex != hour) continue;
                if (materialFilter != null && row.MaterialCode != materialFilter.Code) continue;
                if (causeFilter != null && row.CauseCode != causeFilter.Code) continue;

                if (row.IsDayShift()) day += row.ScrapQty;
                else night += row.ScrapQty;

                Bucket bucket;
                if (!causes.TryGetValue(row.CauseCode, out bucket))
                {
                    bucket = new Bucket();
                    bucket.Code = row.CauseCode;
                    bucket.Name = row.CauseName;
                    causes[row.CauseCode] = bucket;
                }
                bucket.Qty += row.ScrapQty;
            }

            List<Bucket> sorted = SortedBuckets(causes);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine(string.Format("{0:00}:00-{0:00}:59  {1}", hour, IsDayShiftHour(hour) ? "白班" : "夜班"));
            builder.AppendLine(string.Format("抛料 {0} 件（白班 {1} / 夜班 {2}）", day + night, day, night));

            int count = Math.Min(2, sorted.Count);
            for (int i = 0; i < count; i++)
            {
                builder.AppendLine(string.Format("· {0} {1} 件", sorted[i].Name, sorted[i].Qty));
            }

            return builder.ToString().TrimEnd();
        }

        #endregion

        #region 图表：原因占比饼图

        private void CanvasCause_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasCause.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 90) return;

            g.Clear(Color.White);

            List<Bucket> buckets = BuildCauseBuckets();

            int total = 0;
            foreach (Bucket bucket in buckets) total += bucket.Qty;

            // 只画前 5 个原因，其余合成“其他”
            const int MaxSlices = 5;
            List<Bucket> slices = new List<Bucket>();

            if (buckets.Count > MaxSlices)
            {
                int otherQty = 0;
                double otherWeight = 0;

                for (int i = 0; i < buckets.Count; i++)
                {
                    if (i < MaxSlices - 1) slices.Add(buckets[i]);
                    else
                    {
                        otherQty += buckets[i].Qty;
                        otherWeight += buckets[i].Weight;
                    }
                }

                Bucket other = new Bucket();
                other.Code = "OTHER";
                other.Name = "其他";
                other.Color = Color.FromArgb(180, 186, 194);
                other.Qty = otherQty;
                other.Weight = otherWeight;
                other.Percent = total <= 0 ? 0 : otherQty * 100.0 / total;
                slices.Add(other);
            }
            else
            {
                slices.AddRange(buckets);
            }

            // 记录命中区域，供点击下钻
            _causeSlices.Clear();
            _causeSlices.AddRange(slices);

            // 左侧饼图，右侧图例
            int legendWidth = Math.Min(150, bounds.Width / 2 - 6);
            int diameter = Math.Min(bounds.Height - 12, bounds.Width - legendWidth - 12);
            if (diameter < 40) diameter = Math.Min(bounds.Height - 12, bounds.Width - 12);
            if (diameter <= 20) return;

            RectangleF outer = new RectangleF(6, (bounds.Height - diameter) / 2f, diameter, diameter);

            _causeCenter = new PointF(outer.X + outer.Width / 2f, outer.Y + outer.Height / 2f);
            _causeOuterRadius = diameter / 2f;
            _causeHoleRadius = _causeOuterRadius * 0.56f;

            if (total <= 0)
            {
                using (Pen ring = new Pen(DimColor, Math.Max(6f, diameter / 8f)))
                {
                    g.DrawEllipse(ring, outer);
                }
                DrawEmptyText(g, new Rectangle((int)outer.Right, 0, bounds.Width - (int)outer.Right - 4, bounds.Height),
                    "暂无抛料数据");
                return;
            }

            float startAngle = -90f;

            foreach (Bucket slice in slices)
            {
                float sweep = (float)(360.0 * slice.Qty / total);

                using (Brush brush = new SolidBrush(slice.Color))
                {
                    g.FillPie(brush, outer.X, outer.Y, outer.Width, outer.Height, startAngle, sweep);
                }

                startAngle += sweep;
            }

            // 环形空心 + 中心总数
            float holeRatio = 0.56f;
            RectangleF hole = new RectangleF(
                outer.X + outer.Width * (1 - holeRatio) / 2f,
                outer.Y + outer.Height * (1 - holeRatio) / 2f,
                outer.Width * holeRatio, outer.Height * holeRatio);

            using (Brush white = new SolidBrush(Color.White))
            {
                g.FillEllipse(white, hole);
            }

            TextRenderer.DrawText(g, total.ToString("N0"), _centerFont ?? Font,
                new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.18f), (int)hole.Width, 20),
                Color.FromArgb(48, 49, 51), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "件", _axisFont ?? Font,
                new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.58f), (int)hole.Width, 16),
                TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // 图例：单列，按色块对齐
            int legendX = (int)outer.Right + 8;
            int rowHeight = 20;
            int legendTop = Math.Max(4, (bounds.Height - slices.Count * rowHeight) / 2);

            for (int i = 0; i < slices.Count; i++)
            {
                Bucket slice = slices[i];
                int y = legendTop + i * rowHeight;

                using (Brush brush = new SolidBrush(slice.Color))
                {
                    g.FillRectangle(brush, legendX, y + 4, 9, 9);
                }

                string text = string.Format("{0} {1:0.#}%", slice.Name, slice.Percent);

                TextRenderer.DrawText(g, text, _legendFont ?? Font,
                    new Rectangle(legendX + 14, y, bounds.Width - legendX - 16, 18),
                    Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>点饼图扇区：把该原因设成筛选条件（“其他”不处理）</summary>
        private void CanvasCause_MouseClick(object sender, MouseEventArgs e)
        {
            if (_causeSlices.Count == 0 || _causeOuterRadius <= 0) return;

            float dx = e.X - _causeCenter.X;
            float dy = e.Y - _causeCenter.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance < _causeHoleRadius || distance > _causeOuterRadius) return;

            double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI + 90.0;
            if (angle < 0) angle += 360.0;

            int total = 0;
            foreach (Bucket slice in _causeSlices) total += slice.Qty;
            if (total <= 0) return;

            double start = 0;

            foreach (Bucket slice in _causeSlices)
            {
                double sweep = 360.0 * slice.Qty / total;

                if (angle >= start && angle < start + sweep)
                {
                    ApplyCauseFilter(slice);
                    return;
                }

                start += sweep;
            }
        }

        private void CanvasCause_MouseMove(object sender, MouseEventArgs e)
        {
            canvasCause.Cursor = Cursors.Hand;
        }

        /// <summary>按原因下钻：设筛选并重查（“其他”聚合项不做筛选）</summary>
        private void ApplyCauseFilter(Bucket bucket)
        {
            if (bucket == null || bucket.Code == "OTHER") return;

            CauseInfo target = null;
            foreach (CauseInfo cause in Causes)
            {
                if (cause.Code == bucket.Code) { target = cause; break; }
            }

            if (target == null) return;

            if (cboCause.SelectedItem as CauseInfo == target)
            {
                AppendLog("已经是该原因口径：" + target.Name, LogLevel.Warn);
                return;
            }

            _suppressEvents = true;
            cboCause.SelectedItem = target;
            _suppressEvents = false;

            QueryData();
            AppendLog("下钻筛选：原因 = " + target.Name, LogLevel.Success);
        }

        #endregion

        #region 图表：物料 TOP 横向条形图

        private void CanvasMaterial_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasMaterial.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            List<Bucket> buckets = BuildMaterialBuckets();

            const int MaxRows = 6;
            if (buckets.Count > MaxRows) buckets = buckets.GetRange(0, MaxRows);

            _matBuckets.Clear();
            _matBuckets.AddRange(buckets);

            int nameWidth = 74;
            int valueWidth = 62;
            int plotLeft = nameWidth + 6;
            int plotRight = bounds.Width - valueWidth;
            int plotWidth = plotRight - plotLeft;

            if (plotWidth < 40) return;

            int maxQty = 0;
            int totalAll = 0;

            foreach (Bucket bucket in buckets)
            {
                if (bucket.Qty > maxQty) maxQty = bucket.Qty;
                totalAll += bucket.Qty;
            }

            // 表头
            TextRenderer.DrawText(g, "物料", _axisFont ?? Font, new Rectangle(0, 1, nameWidth, 16),
                TextFaint, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "件数 / 占比", _axisFont ?? Font, new Rectangle(plotRight + 4, 1, valueWidth, 16),
                TextFaint, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (maxQty <= 0)
            {
                _matRowHeight = 0;
                DrawEmptyText(g, new Rectangle(0, 18, bounds.Width, bounds.Height - 18), "暂无物料抛料数据");
                return;
            }

            int top = 20;
            int rowHeight = (bounds.Height - top) / Math.Max(1, buckets.Count);
            rowHeight = Math.Max(18, Math.Min(30, rowHeight));

            _matTop = top;
            _matRowHeight = rowHeight;

            for (int i = 0; i < buckets.Count; i++)
            {
                Bucket bucket = buckets[i];
                int centerY = top + i * rowHeight + rowHeight / 2;
                int barHeight = Math.Min(14, rowHeight - 6);

                // 物料名（太长交给 GDI 加省略号）
                TextRenderer.DrawText(g, bucket.Name, _legendFont ?? Font,
                    new Rectangle(0, centerY - 9, nameWidth, 18), Color.FromArgb(78, 82, 90),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                // 轨道
                using (Brush track = new SolidBrush(Color.FromArgb(242, 244, 247)))
                {
                    g.FillRectangle(track, plotLeft, centerY - barHeight / 2, plotWidth, barHeight);
                }

                // 条形（第一名深蓝强调，其余浅蓝）
                int barWidth = Math.Max(3, (int)Math.Round(plotWidth * bucket.Qty / (double)maxQty));

                Color color = i == 0
                    ? Color.FromArgb(51, 112, 255)
                    : Color.FromArgb(120, 158, 255);

                using (Brush brush = new SolidBrush(color))
                {
                    FillRoundedBar(g, new RectangleF(plotLeft, centerY - barHeight / 2f, barWidth, barHeight), 3f, brush);
                }

                // 数值 + 占比
                string text = string.Format("{0:N0} 件 {1:0.#}%", bucket.Qty,
                    totalAll <= 0 ? 0 : bucket.Qty * 100.0 / totalAll);

                TextRenderer.DrawText(g, text, _axisFont ?? Font,
                    new Rectangle(plotRight + 4, centerY - 9, valueWidth + 6, 18),
                    i == 0 ? Color.FromArgb(51, 112, 255) : TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>点物料条形：把该物料设成筛选条件</summary>
        private void CanvasMaterial_MouseClick(object sender, MouseEventArgs e)
        {
            if (_matRowHeight <= 0 || _matBuckets.Count == 0) return;

            int index = (e.Y - _matTop) / _matRowHeight;
            if (index < 0 || index >= _matBuckets.Count) return;

            Bucket bucket = _matBuckets[index];

            MaterialInfo target = null;
            foreach (MaterialInfo material in Materials)
            {
                if (material.Code == bucket.Code) { target = material; break; }
            }

            if (target == null) return;

            if (cboMaterial.SelectedItem as MaterialInfo == target)
            {
                AppendLog("已经是该物料口径：" + target.Name, LogLevel.Warn);
                return;
            }

            _suppressEvents = true;
            cboMaterial.SelectedItem = target;
            _suppressEvents = false;

            QueryData();
            AppendLog("下钻筛选：物料 = " + target.Name, LogLevel.Success);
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
                string.Format("将为「{0}」重新生成 {1} 的抛料预设数据，\r\n该机台当天的原有抛料记录会被删除。继续吗？",
                    SelectedDeviceName, dateText),
                "生成演示数据", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirm != DialogResult.OK) return;

            bool written = false;
            int count = 0;

            if (EnsureTable())
            {
                try
                {
                    FreeSQLHelper.Delete<MaterialScrapHourRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText);

                    List<MaterialScrapHourRecord> preset = BuildPresetRows(date, deviceCode);
                    count = preset.Count;

                    written = FreeSQLHelper.InsertBatch(preset) > 0;

                    AppendLog(string.Format("生成演示数据：{0} {1} · {2} 条 · {3}",
                        SelectedDeviceName, dateText, count, written ? "已写库" : "写库失败"),
                        written ? LogLevel.Success : LogLevel.Warn);

                    LogHelper.Info(string.Format("抛料统计生成演示数据：{0} {1}，{2} 条，{3}",
                        deviceCode, dateText, count, written ? "已写库" : "写库失败"), LogCategory);
                }
                catch (Exception ex)
                {
                    AppendLog("生成演示数据失败：" + ex.Message, LogLevel.Error);
                    LogHelper.Warn("生成抛料演示数据失败：" + ex.Message, LogCategory);
                }
            }

            QueryData();

            MessageBox.Show(this,
                string.Format("已生成 {0} 的抛料预设数据（{1} 条）。{2}", dateText, count,
                    written ? "已写入数据库。" : "数据库不可用，当前仅内存显示。"),
                "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>导出 CSV：明细 + 按小时 / 原因 / 物料三张汇总</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_filtered.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的抛料记录，请先查询或生成演示数据。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = string.Format("抛料统计_{0}_{1:yyyyMMdd}.csv", SelectedDeviceCode, date);
                dialog.Title = "导出抛料统计";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();

                    builder.AppendLine("抛料统计");
                    builder.AppendLine("日期," + date.ToString("yyyy-MM-dd"));
                    builder.AppendLine("机台," + Csv(SelectedDeviceName) + "（" + Csv(SelectedDeviceCode) + "）");
                    builder.AppendLine("班次口径," + Csv(Convert.ToString(cboShift.SelectedItem)));
                    builder.AppendLine("数据来源," + Csv(_fromDatabase ? TableName : "内存预设数据"));
                    builder.AppendLine();

                    builder.AppendLine("抛料明细");
                    builder.AppendLine("时间,班次,物料编码,物料名称,原因编码,原因名称,数量(件),重量(kg),占比(%),备注");

                    int total = SumQty(_filtered);

                    List<MaterialScrapHourRecord> rows = new List<MaterialScrapHourRecord>(_filtered);
                    rows.Sort(CompareByColumn);

                    foreach (MaterialScrapHourRecord row in rows)
                    {
                        builder.AppendLine(string.Join(",", new[]
                        {
                            string.Format("{0:00}:00", row.HourIndex),
                            row.IsDayShift() ? "白班" : "夜班",
                            Csv(row.MaterialCode),
                            Csv(row.MaterialName),
                            Csv(row.CauseCode),
                            Csv(row.CauseName),
                            row.ScrapQty.ToString(),
                            row.ScrapWeight.ToString("0.###"),
                            (total <= 0 ? 0 : row.ScrapQty * 100.0 / total).ToString("0.0"),
                            Csv(row.Remark)
                        }));
                    }

                    // 按小时
                    builder.AppendLine();
                    builder.AppendLine("按小时汇总");
                    builder.AppendLine("时间,班次,抛料数量(件)");
                    for (int hour = 0; hour < HoursPerDay; hour++)
                    {
                        int qty = IsDayShiftHour(hour) ? _hourDay[hour] : _hourNight[hour];
                        builder.AppendLine(string.Join(",", new[]
                        {
                            string.Format("{0:00}:00", hour),
                            IsDayShiftHour(hour) ? "白班" : "夜班",
                            qty.ToString()
                        }));
                    }

                    // 按原因
                    builder.AppendLine();
                    builder.AppendLine("按原因汇总");
                    builder.AppendLine("原因编码,原因名称,数量(件),重量(kg),占比(%)");

                    foreach (Bucket bucket in BuildCauseBuckets())
                    {
                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(bucket.Code), Csv(bucket.Name),
                            bucket.Qty.ToString(), bucket.Weight.ToString("0.###"),
                            bucket.Percent.ToString("0.0")
                        }));
                    }

                    // 按物料
                    builder.AppendLine();
                    builder.AppendLine("按物料汇总");
                    builder.AppendLine("物料编码,物料名称,数量(件),重量(kg),占比(%)");

                    foreach (Bucket bucket in BuildMaterialBuckets())
                    {
                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(bucket.Code), Csv(bucket.Name),
                            bucket.Qty.ToString(), bucket.Weight.ToString("0.###"),
                            bucket.Percent.ToString("0.0")
                        }));
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    AppendLog("已导出 CSV：" + Path.GetFileName(dialog.FileName), LogLevel.Success);
                    LogHelper.Info("抛料统计导出：" + dialog.FileName, LogCategory);

                    MessageBox.Show(this, "已导出到：\r\n" + dialog.FileName, "导出完成",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    AppendLog("导出失败：" + ex.Message, LogLevel.Error);
                    LogHelper.Error(ex, "抛料统计导出失败", LogCategory);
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

        /// <summary>网格 + 左侧 Y 轴刻度</summary>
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
                    Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                x += swatch + 4 + width + gap;
            }
        }

        /// <summary>柱体小圆角（四条边都圆，条形图也能用）</summary>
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

        /// <summary>空数据占位文字</summary>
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

        /// <summary>Y 轴上限（整数）：最大值按 4 段取整到 1/1.2/1.5/2/2.5/3/4/5/6/8/10 的倍数</summary>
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
