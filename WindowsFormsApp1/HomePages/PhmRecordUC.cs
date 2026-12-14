using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// PHM记录（首页「PHM记录」按钮）：关键部件健康度与预警历史。
    ///
    /// 做什么：
    ///   1）按当前机台把 tb_part 里的关键部件（焊枪、导电嘴、送丝机构、气路水路…）列出来，
    ///      用「已用计数 / 寿命设定」算健康度、剩余寿命和处置建议；
    ///      已用计数优先取 PLC 实时读数（配了 PLC 地址的部件），没有读数时退回库里的 used_count；
    ///   2）按「临近更换（剩余 ≤10%）/ 需更换（剩余 ≤0）」生成 PHM 预警，落到 tb_alarm，
    ///      形成可追溯的预警历史（与报警页共用一张表，来源=设备，代码 PHM-PART-模块Id）；
    ///   3）预警支持「确认」闭环（记录确认人与确认时间），并按时间范围 / 部件过滤、导出 CSV。
    ///
    /// 数据口径：
    ///   健康度 = 剩余 / 寿命 × 100%，限制在 0~100；寿命设定为 0 的部件按「不跟踪」处理；
    ///   表 tb_part 的启用位为 false 的部件显示为「停用」，不参与统计与预警。
    ///
    /// 代码分成两个文件：
    ///   - PHMRecordUC.Designer.cs：标题栏、工具栏、指标卡片、上下分栏表格、状态栏；
    ///   - 本文件：建列、查数据、算健康度、读 PLC、生成/确认预警、导出。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class PHMRecordUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类：Logs\PHM\yyyy-MM-dd.log</summary>
        private const string LogCategory = "PHM";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "PHM记录";

        /// <summary>时间格式，与各表 19 位字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>PHM 预警代码前缀，拼接部件 Id（如 PHM-PART-12）</summary>
        private const string WarnCodePrefix = "PHM-PART-";

        /// <summary>预警历史一次最多查询 / 显示多少条</summary>
        private const int MaxWarnRows = 500;

        /// <summary>DB 地址解析：DB101.DBD4 / DB101.DBW2 / DB101.DBX0.1 / DB101.DBB12</summary>
        private static readonly Regex AddressRegex = new Regex(
            @"^DB(?<db>\d+)\s*\.\s*(?<kind>DBD|DBW|DBX|DBB)\s*(?<byte>\d+)(?:\s*\.\s*(?<bit>[0-7]))?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        #endregion

        #region 字段

        /// <summary>自动刷新定时器</summary>
        private readonly Timer _autoTimer = new Timer();

        /// <summary>是否有一轮 PLC 读取正在跑（防重入）</summary>
        private bool _reading;

        /// <summary>首次加载是否完成</summary>
        private bool _initialized;

        /// <summary>程序内部改下拉框 / 复选框时置 true，屏蔽联动刷新</summary>
        private bool _updating;

        /// <summary>分栏位置是否已经按比例设过一次</summary>
        private bool _splitterReady;

        /// <summary>当前设备的部件台账</summary>
        private List<Part> _parts = new List<Part>();

        /// <summary>算好的健康度行（顺序与「关键部件健康度」表格一致）</summary>
        private List<HealthRow> _health = new List<HealthRow>();

        /// <summary>查回来的预警（tb_alarm），按时间倒序</summary>
        private List<Alarm> _alarms = new List<Alarm>();

        /// <summary>PLC 实时读数：部件 Id → 数值</summary>
        private readonly Dictionary<int, double> _liveNumber = new Dictionary<int, double>();

        /// <summary>PLC 实时读数：部件 Id → 显示文本</summary>
        private readonly Dictionary<int, string> _liveText = new Dictionary<int, string>();

        /// <summary>只看某个部件的预警（双击健康度行设置，空字符串表示不过滤）</summary>
        private string _warnPartFilter = string.Empty;

        /// <summary>最近一次刷新时间</summary>
        private DateTime _lastRefresh = DateTime.MinValue;

        #endregion

        #region 内部类型

        /// <summary>解析出来的 PLC 目标地址</summary>
        private sealed class PlcTarget
        {
            public int Db;
            public int ByteOffset;
            public int BitOffset;

            /// <summary>DBD / DBW / DBX / DBB</summary>
            public string Kind;
        }

        /// <summary>单个部件的健康度计算结果（表格一行）</summary>
        private sealed class HealthRow
        {
            public Part Part;

            /// <summary>已用计数（PLC 读数优先）</summary>
            public int Used;

            /// <summary>寿命设定</summary>
            public int Life;

            /// <summary>剩余寿命</summary>
            public int Remain;

            /// <summary>健康度百分比，-1 表示不跟踪寿命</summary>
            public double Health;

            /// <summary>是否做了寿命跟踪</summary>
            public bool Tracked;

            /// <summary>当前计数显示文本</summary>
            public string LiveText = "—";

            /// <summary>状态文字：正常 / 临近更换 / 需更换 / 不跟踪 / 停用</summary>
            public string StatusText = "正常";

            /// <summary>状态颜色</summary>
            public Color StatusColor = Color.FromArgb(22, 128, 61);

            /// <summary>处置建议</summary>
            public string Advice = string.Empty;

            /// <summary>是否属于异常（临近更换 / 需更换）</summary>
            public bool Abnormal;
        }

        /// <summary>一轮采集里单个部件的读取结果</summary>
        private sealed class PartReadResult
        {
            public Part Part;
            public bool Success;
            public string Text = string.Empty;
            public double Number;
            public string Error = string.Empty;
        }

        #endregion

        #region 构造与生命周期

        public PHMRecordUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：建列、按 DPI 修高度、挂定时器、刷一次数据（只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            ApplyDpiLayout();
            InitGrids();

            if (cboRange.SelectedIndex < 0) cboRange.SelectedIndex = 0;
            if (cboType.SelectedIndex < 0) cboType.SelectedIndex = 0;

            _autoTimer.Interval = AutoIntervalMs();
            _autoTimer.Tick += AutoTimer_Tick;

            this.Disposed += PHMRecordUC_Disposed;

            toolTip1.SetToolTip(btnRefresh, "重新从数据库读取部件台账与预警记录，并重新计算健康度");
            toolTip1.SetToolTip(btnReadPlc,
                "按部件配置的 DB 地址读一轮 PLC 计数（DB103.DBW0 / DBD4 / DBX0.1 / DBB8），用实时计数算健康度");
            toolTip1.SetToolTip(btnGenerateWarn,
                "把「临近更换 / 需更换」的部件写一条 PHM 预警到报警表（tb_alarm），同部件未闭环前不重复写");
            toolTip1.SetToolTip(btnConfirmWarn, "把选中的 PHM 预警标记为已确认，记录确认人与确认时间");
            toolTip1.SetToolTip(btnExport, "把当前健康度与预警历史导出为 CSV（Excel 可直接打开）");
            toolTip1.SetToolTip(chkAbnormalOnly, "只显示「临近更换 / 需更换」的部件，方便日常点检");
            toolTip1.SetToolTip(chkAuto, "按下面设定的周期自动刷新数据并读 PLC 计数");
            toolTip1.SetToolTip(gridHealth, "双击某一行可只看该部件的预警历史");
            toolTip1.SetToolTip(lblHealthTitle, "健康度 = 剩余寿命 / 寿命设定，≤10% 临近更换、≤0 需更换");

            RefreshAll(true);

            _initialized = true;
        }

        /// <summary>每次显示：别的页面可能新增了报警 / 改了部件台账，这里重查一次</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!_initialized) return;

            RefreshAll(false);

            if (chkAuto.Checked) _autoTimer.Start();
        }

        /// <summary>页面切走时停定时器，不让后台空跑</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                if (_initialized && chkAuto.Checked) _autoTimer.Start();
            }
            else
            {
                _autoTimer.Stop();
            }
        }

        private void PHMRecordUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                _autoTimer.Stop();
                _autoTimer.Dispose();
            }
            catch
            {
                // 页面销毁阶段的异常不再处理
            }
        }

        /// <summary>事件集中挂载（Designer 只负责布局）</summary>
        private void WireEvents()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnReadPlc.Click += BtnReadPlc_Click;
            btnGenerateWarn.Click += BtnGenerateWarn_Click;
            btnConfirmWarn.Click += BtnConfirmWarn_Click;
            btnExport.Click += BtnExport_Click;

            cboRange.SelectedIndexChanged += Filter_Changed;
            cboType.SelectedIndexChanged += Filter_Changed;
            chkAbnormalOnly.CheckedChanged += Filter_Changed;

            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numAuto.ValueChanged += NumAuto_ValueChanged;

            gridHealth.CellDoubleClick += GridHealth_CellDoubleClick;
            gridHealth.SelectionChanged += GridHealth_SelectionChanged;
            gridWarn.CellDoubleClick += GridWarn_CellDoubleClick;

            this.Resize += PHMRecordUC_Resize;
        }

        private void PHMRecordUC_Resize(object sender, EventArgs e)
        {
            if (_splitterReady) return;

            ResetSplitter();

            // 尺寸稳定（分栏有足够高度）后才算设好，避免页面刚创建时按错误高度定比例
            if (splitMain != null && !splitMain.IsDisposed &&
                splitMain.Height - splitMain.SplitterWidth >= 200)
                _splitterReady = true;
        }

        #endregion

        #region 界面初始化

        /// <summary>建两张表的列：健康度表 + 预警历史表</summary>
        private void InitGrids()
        {
            int headerHeight = Px(32);
            int rowHeight = Px(30);

            foreach (DataGridView grid in new[] { gridHealth, gridWarn })
            {
                grid.ColumnHeadersHeight = headerHeight;
                grid.RowTemplate.Height = rowHeight;
                grid.Columns.Clear();
                grid.AutoGenerateColumns = false;
                grid.AllowUserToResizeRows = false;
                grid.ReadOnly = true;
                grid.EditMode = DataGridViewEditMode.EditProgrammatically;
            }

            BuildHealthColumns();
            BuildWarnColumns();

            ResetSplitter();
        }

        /// <summary>健康度表列：部件 / 编码 / 类型 / 品牌型号 / 地址 / 当前计数 / 寿命 / 剩余 / 健康度 / 状态 / 上次更换 / 建议</summary>
        private void BuildHealthColumns()
        {
            AddColumn(gridHealth, "cName", "部件名称", Px(140));
            AddColumn(gridHealth, "cCode", "模块编码", Px(84));
            AddColumn(gridHealth, "cType", "类型", Px(70));
            AddColumn(gridHealth, "cBrandModel", "品牌 / 型号", Px(132));
            AddColumn(gridHealth, "cAddress", "PLC 地址", Px(96));
            AddColumn(gridHealth, "cUsed", "当前计数", Px(74));
            AddColumn(gridHealth, "cLife", "寿命设定", Px(74));
            AddColumn(gridHealth, "cRemain", "剩余寿命", Px(74));
            AddColumn(gridHealth, "cHealth", "健康度", Px(70));
            AddColumn(gridHealth, "cStatus", "状态", Px(72));
            AddColumn(gridHealth, "cLastChange", "上次更换", Px(124));
            AddFillColumn(gridHealth, "cAdvice", "处置建议");

            gridHealth.Columns["cUsed"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridHealth.Columns["cLife"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridHealth.Columns["cRemain"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridHealth.Columns["cHealth"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridHealth.Columns["cStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            gridHealth.Columns["cAddress"].ToolTipText = "部件计数所在的 DB 地址；填了地址按 PLC 读数算健康度，留空用库里的已用计数";
            gridHealth.Columns["cUsed"].ToolTipText = "配了 PLC 地址且读到数时显示 PLC 实时计数，否则显示「配件管控」里登记的已用计数";
            gridHealth.Columns["cHealth"].ToolTipText = "健康度 = 剩余寿命 / 寿命设定 × 100%";
            gridHealth.Columns["cStatus"].ToolTipText = "正常 / 临近更换（剩余 ≤10%）/ 需更换（剩余 ≤0）/ 不跟踪 / 停用";
        }

        /// <summary>预警历史列：时间 / 等级 / 代码 / 名称 / 来源 / 状态 / 持续 / 确认人 / 确认时间 / 说明</summary>
        private void BuildWarnColumns()
        {
            AddColumn(gridWarn, "wTime", "预警时间", Px(140));
            AddColumn(gridWarn, "wLevel", "等级", Px(74));
            AddColumn(gridWarn, "wCode", "预警代码", Px(118));
            AddColumn(gridWarn, "wName", "预警名称", Px(170));
            AddColumn(gridWarn, "wSource", "来源", Px(62));
            AddColumn(gridWarn, "wStatus", "状态", Px(72));
            AddColumn(gridWarn, "wDuration", "持续(秒)", Px(78));
            AddColumn(gridWarn, "wConfirmUser", "确认人", Px(86));
            AddColumn(gridWarn, "wConfirmTime", "确认时间", Px(140));
            AddFillColumn(gridWarn, "wDesc", "说明");

            gridWarn.Columns["wLevel"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridWarn.Columns["wStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridWarn.Columns["wDuration"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void AddColumn(DataGridView grid, string name, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.Width = width;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            grid.Columns.Add(column);
        }

        private void AddFillColumn(DataGridView grid, string name, string header)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.MinimumWidth = Px(140);
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            grid.Columns.Add(column);
        }

        /// <summary>
        /// 高 DPI 适配：本页 AutoScaleMode=None，字号按 pt 随系统 DPI 放大，
        /// 而设计器里的像素高度不会自动放大，不补一刀标题 / 状态条会裁掉半行字。
        /// </summary>
        private void ApplyDpiLayout()
        {
            panelHeader.Height = Px(64);
            labelTitle.Height = Px(30);
            panelKpi.Height = Px(92);
            panelStatus.Height = Px(30);
            lblHealthTitle.Height = Px(24);
            lblWarnTitle.Height = Px(24);
            lblHint.Width = Px(320);

            btnRefresh.MinimumSize = new Size(Px(80), Px(30));
            btnReadPlc.MinimumSize = new Size(Px(104), Px(30));
            btnConfirmWarn.MinimumSize = new Size(Px(88), Px(30));
            btnExport.MinimumSize = new Size(Px(88), Px(30));
            btnGenerateWarn.Size = new Size(Px(92), Px(30));

            cboRange.Size = new Size(Px(88), Px(25));
            cboType.Size = new Size(Px(104), Px(25));
            numAuto.Size = new Size(Px(64), Px(23));
        }

        /// <summary>设计像素转实际像素</summary>
        private int Px(int designPixels)
        {
            int dpi = DeviceDpi;
            if (dpi <= 0) dpi = 96;

            return (int)Math.Round(designPixels * dpi / 96.0);
        }

        /// <summary>分栏位置：健康度表占 55%，两块都留出可读高度</summary>
        private void ResetSplitter()
        {
            if (splitMain == null || splitMain.IsDisposed) return;

            try
            {
                int h = splitMain.Height - splitMain.SplitterWidth;
                if (h < 200) return;

                int target = (int)(h * 0.55);
                if (target < 120) target = 120;
                if (target > h - 120) target = h - 120;

                splitMain.SplitterDistance = target;
            }
            catch
            {
                // 尺寸还没稳定时忽略
            }
        }

        #endregion

        #region 数据加载

        /// <summary>刷新整页：部件台账 + 预警记录 + 健康度 + 指标卡片</summary>
        /// <param name="manual">true = 用户点刷新（会清掉「只看某部件」的过滤）</param>
        private void RefreshAll(bool manual)
        {
            if (manual) _warnPartFilter = string.Empty;

            if (!FreeSQLHelper.IsInitialized)
            {
                UpdateHint();
                SetStatus("数据库未就绪：先在主界面完成数据库初始化，再刷新本页。", false);
                return;
            }

            int deviceId = CurrentDeviceId();

            try
            {
                _parts = FreeSQLHelper.GetList<Part>(p => p.DeviceId == deviceId, p => p.Id, true)
                         ?? new List<Part>();
            }
            catch (Exception ex)
            {
                _parts = new List<Part>();
                LogHelper.Error(ex, "查询部件台账失败", LogCategory);
                SetStatus("查询部件台账失败：" + ex.Message, false);
            }

            try
            {
                if (deviceId > 0)
                    _alarms = FreeSQLHelper.Top<Alarm>(MaxWarnRows, a => a.DeviceId == deviceId, a => a.AlarmTime, false)
                              ?? new List<Alarm>();
                else
                    _alarms = FreeSQLHelper.Top<Alarm>(MaxWarnRows, null, a => a.AlarmTime, false)
                              ?? new List<Alarm>();
            }
            catch (Exception ex)
            {
                _alarms = new List<Alarm>();
                LogHelper.Error(ex, "查询预警历史失败", LogCategory);
            }

            RebuildTypeCombo();

            BuildHealthRows();
            ApplyHealthGrid();
            ApplyWarnGrid();
            UpdateKpi();
            UpdatePlcState();

            _lastRefresh = DateTime.Now;
            UpdateHint();

            if (_parts.Count == 0)
                SetStatus("当前机台还没有登记关键部件：请先到「配件管控」录入部件台账。", false);
            else
                SetStatus(string.Format("已刷新：{0} 个部件，{1} 条预警（{2}）",
                    _parts.Count, CountVisibleWarn(), _lastRefresh.ToString("HH:mm:ss")), true);
        }

        /// <summary>按「已用 / 寿命」算出每行的健康度、状态与建议</summary>
        private void BuildHealthRows()
        {
            List<HealthRow> rows = new List<HealthRow>(_parts.Count);

            foreach (Part part in _parts)
            {
                if (part == null) continue;

                HealthRow row = new HealthRow();
                row.Part = part;
                row.Life = part.ServiceLife;
                row.Tracked = part.ServiceLife > 0;
                row.Used = UsedCount(part);
                row.LiveText = LiveTextOf(part);
                row.Remain = row.Tracked ? part.ServiceLife - row.Used : 0;
                row.Health = row.Tracked
                    ? Math.Max(0, Math.Min(100, row.Remain * 100.0 / part.ServiceLife))
                    : -1;

                string unit = string.IsNullOrEmpty(part.Unit) ? string.Empty : " " + part.Unit;

                if (!part.Enable)
                {
                    row.StatusText = "停用";
                    row.StatusColor = Color.FromArgb(144, 147, 153);
                    row.Advice = "模块已停用，不参与健康度统计";
                }
                else if (!row.Tracked)
                {
                    row.StatusText = "不跟踪";
                    row.StatusColor = Color.FromArgb(144, 147, 153);
                    row.Advice = "未设寿命设定，按点检计划维护";
                }
                else if (row.Remain <= 0)
                {
                    row.StatusText = "需更换";
                    row.StatusColor = Color.FromArgb(192, 0, 0);
                    row.Abnormal = true;
                    row.Advice = string.Format("已超出寿命 {0}{1}，立即更换并在「配件管控」清零计数",
                        -row.Remain, unit);
                }
                else if (row.Remain <= part.ServiceLife / 10.0)
                {
                    row.StatusText = "临近更换";
                    row.StatusColor = Color.FromArgb(214, 128, 0);
                    row.Abnormal = true;
                    row.Advice = string.Format("剩余 {0}{1}，请备件并安排停机更换", row.Remain, unit);
                }
                else
                {
                    row.StatusText = "正常";
                    row.StatusColor = Color.FromArgb(22, 128, 61);
                    row.Advice = string.Format("预计还可使用 {0}{1}，按周期点检", row.Remain, unit);
                }

                rows.Add(row);
            }

            _health = rows;
        }

        /// <summary>当前筛选条件下健康度表要显示的行</summary>
        private List<HealthRow> VisibleHealthRows()
        {
            string type = cboType.SelectedItem as string;
            bool onlyAbnormal = chkAbnormalOnly.Checked;

            return _health.Where(r =>
            {
                if (r.Part == null) return false;
                if (onlyAbnormal && !r.Abnormal) return false;
                if (!string.IsNullOrEmpty(type) && type != "全部类型" &&
                    !string.Equals(r.Part.ModuleType, type, StringComparison.Ordinal)) return false;
                return true;
            }).ToList();
        }

        /// <summary>健康度表回填</summary>
        private void ApplyHealthGrid()
        {
            if (gridHealth == null || gridHealth.IsDisposed || gridHealth.Columns.Count == 0) return;

            gridHealth.SuspendLayout();
            try
            {
                gridHealth.Rows.Clear();

                foreach (HealthRow row in VisibleHealthRows())
                {
                    Part part = row.Part;

                    int index = gridHealth.Rows.Add(
                        string.IsNullOrEmpty(part.ModuleName) ? "（未命名）" : part.ModuleName,
                        part.ModuleCode ?? string.Empty,
                        part.ModuleType ?? string.Empty,
                        BuildBrandModel(part),
                        string.IsNullOrEmpty(part.PlcAddress) ? "—" : part.PlcAddress,
                        row.LiveText,
                        row.Tracked ? FormatCount(row.Life) : "—",
                        row.Tracked ? FormatCount(row.Remain) : "—",
                        row.Tracked ? row.Health.ToString("0.0", CultureInfo.CurrentCulture) + "%" : "—",
                        row.StatusText,
                        string.IsNullOrEmpty(part.LastChangeTime) ? "—" : part.LastChangeTime,
                        row.Advice);

                    DataGridViewRow gridRow = gridHealth.Rows[index];
                    gridRow.Tag = row;

                    DataGridViewCell healthCell = gridRow.Cells["cHealth"];
                    healthCell.Style.ForeColor = HealthColor(row.Health);
                    healthCell.Style.Font = new Font(gridHealth.Font, FontStyle.Bold);

                    DataGridViewCell statusCell = gridRow.Cells["cStatus"];
                    statusCell.Style.ForeColor = row.StatusColor;
                    statusCell.Style.Font = new Font(gridHealth.Font, FontStyle.Bold);

                    // 建议列可能被截断，鼠标悬停看全文
                    gridRow.Cells["cAdvice"].ToolTipText = row.Advice;

                    if (row.Remain <= 0 && row.Tracked && part.Enable)
                        gridRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 245);
                }

                // 刷新后不自动选中第一行，否则深色选中底会把状态色盖掉
                gridHealth.ClearSelection();
            }
            finally
            {
                gridHealth.ResumeLayout();
            }
        }

        /// <summary>预警历史表回填（时间范围 / 只看某部件 在这里过滤）</summary>
        private void ApplyWarnGrid()
        {
            if (gridWarn == null || gridWarn.IsDisposed || gridWarn.Columns.Count == 0) return;

            DateTime from = RangeStart();

            gridWarn.SuspendLayout();
            try
            {
                gridWarn.Rows.Clear();

                int count = 0;

                foreach (Alarm alarm in _alarms)
                {
                    if (alarm == null) continue;

                    if (from > DateTime.MinValue)
                    {
                        DateTime t = ParseTime(alarm.AlarmTime);
                        if (t != DateTime.MinValue && t < from) continue;
                    }

                    if (!string.IsNullOrEmpty(_warnPartFilter) &&
                        !ContainsText(alarm.AlarmName, _warnPartFilter) &&
                        !ContainsText(alarm.Description, _warnPartFilter)) continue;

                    int index = gridWarn.Rows.Add(
                        alarm.AlarmTime,
                        LevelText(alarm.AlarmLevel),
                        alarm.AlarmCode,
                        alarm.AlarmName,
                        SourceText(alarm.Source),
                        AlarmStatusText(alarm.Status),
                        alarm.DurationSec,
                        string.IsNullOrEmpty(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                        string.IsNullOrEmpty(alarm.ConfirmTime) ? "—" : alarm.ConfirmTime,
                        alarm.Description);

                    DataGridViewRow row = gridWarn.Rows[index];
                    row.Tag = alarm;
                    ApplyLevelStyle(row, alarm);

                    count++;
                    if (count >= MaxWarnRows) break;
                }

                gridWarn.ClearSelection();
            }
            finally
            {
                gridWarn.ResumeLayout();
            }

            if (!string.IsNullOrEmpty(_warnPartFilter))
                lblWarnTitle.Text = string.Format("预警历史 —— 只看部件「{0}」（点「刷新」恢复全部）", _warnPartFilter);
            else
                lblWarnTitle.Text = "预警历史（双击上方部件可只看该部件）";
        }

        /// <summary>指标卡片：在监控部件 / 平均健康度 / 临近更换 / 需更换 / 筛选内预警</summary>
        private void UpdateKpi()
        {
            List<HealthRow> tracked = _health.Where(r => r.Part != null && r.Part.Enable && r.Tracked).ToList();

            int nearCount = tracked.Count(r => r.Remain > 0 && r.Remain <= r.Part.ServiceLife / 10.0);
            int needCount = tracked.Count(r => r.Remain <= 0);

            double avg = tracked.Count == 0 ? -1 : tracked.Average(r => r.Health);

            lblKpiValue1.Text = tracked.Count.ToString(CultureInfo.CurrentCulture);
            lblKpiValue2.Text = avg < 0 ? "—" : avg.ToString("0.0", CultureInfo.CurrentCulture) + "%";
            lblKpiValue2.ForeColor = HealthColor(avg);
            lblKpiValue3.Text = nearCount.ToString(CultureInfo.CurrentCulture);
            lblKpiValue4.Text = needCount.ToString(CultureInfo.CurrentCulture);
            lblKpiValue5.Text = CountVisibleWarn().ToString(CultureInfo.CurrentCulture);
        }

        /// <summary>底部右侧统计</summary>
        private void UpdateHint()
        {
            int total = _parts.Count;
            int tracked = _parts.Count(p => p != null && p.Enable && p.ServiceLife > 0);
            string range = cboRange.SelectedItem as string ?? "近7天";

            lblHint.Text = string.Format("{0} 个部件 / {1} 个跟踪寿命 / {2} 条预警（{3}）",
                total, tracked, CountVisibleWarn(), range);
        }

        /// <summary>当前筛选条件下可见的预警条数</summary>
        private int CountVisibleWarn()
        {
            DateTime from = RangeStart();
            int count = 0;

            foreach (Alarm alarm in _alarms)
            {
                if (alarm == null) continue;

                if (from > DateTime.MinValue)
                {
                    DateTime t = ParseTime(alarm.AlarmTime);
                    if (t != DateTime.MinValue && t < from) continue;
                }

                if (!string.IsNullOrEmpty(_warnPartFilter) &&
                    !ContainsText(alarm.AlarmName, _warnPartFilter) &&
                    !ContainsText(alarm.Description, _warnPartFilter)) continue;

                count++;
            }

            return count;
        }

        /// <summary>下拉框「类型」：全部类型 + 台账里出现过的类型</summary>
        private void RebuildTypeCombo()
        {
            string current = cboType.SelectedItem as string;

            _updating = true;
            try
            {
                cboType.BeginUpdate();
                cboType.Items.Clear();
                cboType.Items.Add("全部类型");

                foreach (string type in _parts
                    .Where(p => p != null && !string.IsNullOrWhiteSpace(p.ModuleType))
                    .Select(p => p.ModuleType)
                    .Distinct()
                    .OrderBy(t => t, StringComparer.CurrentCulture))
                {
                    cboType.Items.Add(type);
                }

                cboType.EndUpdate();

                int index = current == null ? 0 : cboType.Items.IndexOf(current);
                cboType.SelectedIndex = index < 0 ? 0 : index;
            }
            finally
            {
                _updating = false;
            }
        }

        #endregion

        #region 筛选与交互

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_updating || !_initialized) return;

            ApplyHealthGrid();
            ApplyWarnGrid();
            UpdateKpi();
            UpdateHint();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll(true);
        }

        private void GridHealth_SelectionChanged(object sender, EventArgs e)
        {
            // 选中行时把建议显示在状态条，现场不用横向滚动去找「处置建议」列
            HealthRow row = SelectedHealthRow();
            if (row == null) return;

            SetStatus(string.Format("{0}：{1} · {2}",
                string.IsNullOrEmpty(row.Part.ModuleName) ? "部件" : row.Part.ModuleName,
                row.StatusText, row.Advice), row.StatusColor != Color.FromArgb(192, 0, 0));
        }

        private void GridHealth_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            HealthRow row = SelectedHealthRow();
            if (row == null || row.Part == null) return;

            _warnPartFilter = row.Part.ModuleName ?? string.Empty;

            ApplyWarnGrid();
            UpdateKpi();
            UpdateHint();

            SetStatus(string.Format("已只看部件「{0}」的预警，共 {1} 条；点「刷新」恢复全部。",
                _warnPartFilter, CountVisibleWarn()), true);
        }

        private void GridWarn_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Alarm alarm = SelectedAlarm();
            if (alarm == null) return;

            MessageBox.Show(this,
                string.Format("预警代码：{0}\r\n预警名称：{1}\r\n\r\n等级：{2}\r\n来源：{3}\r\n状态：{4}\r\n触发时间：{5}\r\n确认人：{6}\r\n确认时间：{7}\r\n\r\n说明：{8}\r\n处置方式：{9}",
                    alarm.AlarmCode,
                    alarm.AlarmName,
                    LevelText(alarm.AlarmLevel),
                    SourceText(alarm.Source),
                    AlarmStatusText(alarm.Status),
                    alarm.AlarmTime,
                    string.IsNullOrEmpty(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                    string.IsNullOrEmpty(alarm.ConfirmTime) ? "—" : alarm.ConfirmTime,
                    string.IsNullOrEmpty(alarm.Description) ? "—" : alarm.Description,
                    string.IsNullOrEmpty(alarm.HandleMethod) ? "—" : alarm.HandleMethod),
                "预警详情", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            if (chkAuto.Checked)
            {
                _autoTimer.Interval = AutoIntervalMs();
                _autoTimer.Start();
                SetStatus("自动刷新已开启：" + (int)numAuto.Value + " 秒一次（顺带读 PLC 计数）。", true);
            }
            else
            {
                _autoTimer.Stop();
                SetStatus("自动刷新已停止。", true);
            }
        }

        private void NumAuto_ValueChanged(object sender, EventArgs e)
        {
            _autoTimer.Interval = AutoIntervalMs();
        }

        private int AutoIntervalMs()
        {
            int seconds = (int)numAuto.Value;
            if (seconds < 10) seconds = 10;

            return seconds * 1000;
        }

        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || _reading) return;

            if (S7PlcHelper.IsConnected()) PollParts(false);
            else RefreshAll(false);
        }

        #endregion

        #region PLC 采集

        /// <summary>读一轮 PLC 计数（按钮 / 自动刷新都走这里）</summary>
        private void BtnReadPlc_Click(object sender, EventArgs e)
        {
            PollParts(true);
        }

        /// <summary>读所有「启用 + 配了地址」的部件计数</summary>
        private void PollParts(bool manual)
        {
            if (_reading) return;

            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                if (manual) Warn("PLC 未连接，无法读取计数。请先在主界面连接 PLC。");
                return;
            }

            List<Part> targets = _parts
                .Where(p => p != null && p.Enable && !string.IsNullOrWhiteSpace(p.PlcAddress))
                .ToList();

            if (targets.Count == 0)
            {
                if (manual) SetStatus("当前机台没有「启用且配置了 PLC 地址」的部件，读取跳过。", true);
                return;
            }

            _reading = true;
            SetStatus("正在读取 PLC 计数…", true);

            Task.Run(() =>
            {
                List<PartReadResult> results = new List<PartReadResult>(targets.Count);

                foreach (Part part in targets)
                {
                    PartReadResult result = new PartReadResult();
                    result.Part = part;

                    try
                    {
                        PlcTarget target;
                        if (!TryParseAddress(part.PlcAddress, out target))
                        {
                            result.Error = "地址格式错误";
                        }
                        else
                        {
                            string text;
                            double number;
                            string error;

                            if (TryReadRaw(target, (PlcDataType)part.DataType, out text, out number, out error))
                            {
                                result.Success = true;
                                result.Number = ApplyScale(number, part);
                                result.Text = FormatNumber(result.Number);
                            }
                            else
                            {
                                result.Error = error;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Error = ex.Message;
                    }

                    results.Add(result);
                }

                SafeInvoke(() => ApplyReadResults(results, manual));
            });
        }

        /// <summary>回到 UI 线程刷结果</summary>
        private void ApplyReadResults(List<PartReadResult> results, bool manual)
        {
            _reading = false;

            int ok = 0;
            List<string> errors = new List<string>();

            foreach (PartReadResult result in results)
            {
                if (result.Part == null) continue;

                if (result.Success)
                {
                    ok++;
                    _liveNumber[result.Part.Id] = result.Number;
                    _liveText[result.Part.Id] = result.Text;
                }
                else
                {
                    _liveText[result.Part.Id] = "读取失败";
                    _liveNumber.Remove(result.Part.Id);
                    errors.Add(string.Format("{0}：{1}", result.Part.ModuleName, result.Error));
                }
            }

            // 用新读数重算健康度（不重新查库，避免把 PLC 读数冲掉）
            BuildHealthRows();
            ApplyHealthGrid();
            UpdateKpi();
            UpdateHint();
            UpdatePlcState();

            string summary = string.Format("PLC 读取完成：{0}/{1} 个部件成功（{2}）",
                ok, results.Count, DateTime.Now.ToString("HH:mm:ss"));
            SetStatus(summary, ok == results.Count);

            if (errors.Count > 0)
            {
                LogHelper.Warn(summary + "\r\n" + string.Join("\r\n", errors.ToArray()), LogCategory);
                if (manual)
                    MessageBox.Show(this, "以下部件读取失败：\r\n\r\n" + string.Join("\r\n", errors.ToArray()),
                        "读取结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>按类型从 PLC 读原始值</summary>
        private static bool TryReadRaw(PlcTarget target, PlcDataType dataType, out string text, out double number,
            out string error)
        {
            text = string.Empty;
            number = 0;
            error = string.Empty;

            try
            {
                switch (dataType)
                {
                    case PlcDataType.Bool:
                    {
                        bool value = S7PlcHelper.ReadDbBit(target.Db, target.ByteOffset, (byte)target.BitOffset);
                        number = value ? 1 : 0;
                        text = value ? "1" : "0";
                        return true;
                    }
                    case PlcDataType.Byte:
                    {
                        byte[] bytes = S7PlcHelper.ReadDbBytes(target.Db, target.ByteOffset, 1);
                        if (bytes == null || bytes.Length < 1) { error = "读取为空"; return false; }
                        number = bytes[0];
                        text = bytes[0].ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Word:
                    {
                        byte[] bytes = ReadBigEndian(target, 2, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToUInt16(bytes, 0);
                        text = ((ushort)number).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Int16:
                    {
                        short value = S7PlcHelper.ReadDbInt16(target.Db, target.ByteOffset);
                        number = value;
                        text = value.ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Int32:
                    {
                        byte[] bytes = ReadBigEndian(target, 4, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToInt32(bytes, 0);
                        text = ((int)number).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.DWord:
                    {
                        byte[] bytes = ReadBigEndian(target, 4, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToUInt32(bytes, 0);
                        text = ((uint)number).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Float:
                    {
                        float value = S7PlcHelper.ReadDbReal(target.Db, target.ByteOffset);
                        if (float.IsNaN(value) || float.IsInfinity(value)) { error = "浮点值无效"; return false; }
                        number = value;
                        text = value.ToString("0.###", CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Double:
                    {
                        byte[] bytes = ReadBigEndian(target, 8, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToDouble(bytes, 0);
                        text = number.ToString("0.###", CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.String:
                    {
                        string value = S7PlcHelper.ReadDbString(target.Db, target.ByteOffset);
                        text = value ?? string.Empty;
                        return true;
                    }
                    default:
                        error = "不支持的类型";
                        return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>读 2/4/8 字节并转成小端（S7 是大端）</summary>
        private static byte[] ReadBigEndian(PlcTarget target, int length, out string error)
        {
            error = string.Empty;

            byte[] bytes = S7PlcHelper.ReadDbBytes(target.Db, target.ByteOffset, length);
            if (bytes == null || bytes.Length < length)
            {
                error = "读取长度不足";
                return null;
            }

            byte[] copy = new byte[length];
            Array.Copy(bytes, copy, length);
            Array.Reverse(copy);
            return copy;
        }

        /// <summary>解析 DB 地址：DB101.DBW30 / DB101.DBD4 / DB101.DBX0.1 / DB101.DBB8</summary>
        private static bool TryParseAddress(string text, out PlcTarget target)
        {
            target = null;
            if (string.IsNullOrWhiteSpace(text)) return false;

            Match match = AddressRegex.Match(text.Trim());
            if (!match.Success) return false;

            target = new PlcTarget();
            target.Db = int.Parse(match.Groups["db"].Value, CultureInfo.InvariantCulture);
            target.ByteOffset = int.Parse(match.Groups["byte"].Value, CultureInfo.InvariantCulture);
            target.Kind = match.Groups["kind"].Value.ToUpperInvariant();
            target.BitOffset = match.Groups["bit"].Success
                ? int.Parse(match.Groups["bit"].Value, CultureInfo.InvariantCulture)
                : 0;

            return true;
        }

        /// <summary>工程量换算：显示 = 原始 × 系数 + 偏移</summary>
        private static double ApplyScale(double raw, Part part)
        {
            double scale = part.ScaleFactor;
            if (Math.Abs(scale) < double.Epsilon) scale = 1;

            return raw * scale + part.OffsetValue;
        }

        private void UpdatePlcState()
        {
            if (lblPlcState == null || lblPlcState.IsDisposed) return;

            bool connected = S7PlcHelper.IsConnected();

            lblPlcState.Text = connected ? "PLC：已连接" : "PLC：未连接";
            lblPlcState.ForeColor = connected
                ? Color.FromArgb(22, 128, 61)
                : Color.FromArgb(192, 0, 0);
        }

        #endregion

        #region 预警生成与确认

        /// <summary>把「临近更换 / 需更换」的部件写成 PHM 预警；同部件未确认前不重复写</summary>
        private void BtnGenerateWarn_Click(object sender, EventArgs e)
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                Error("数据库未就绪，无法生成预警。");
                return;
            }

            if (_health.Count == 0) RefreshAll(false);

            List<HealthRow> targets = _health
                .Where(r => r.Part != null && r.Part.Enable && r.Tracked && r.Abnormal)
                .ToList();

            if (targets.Count == 0)
            {
                SetStatus("当前没有「临近更换 / 需更换」的部件，无需生成预警。", true);
                MessageBox.Show(this, "当前没有「临近更换 / 需更换」的部件，无需生成预警。",
                    "PHM 预警", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int deviceId = CurrentDeviceId();
            int created = 0;
            int skipped = 0;
            List<string> failed = new List<string>();

            foreach (HealthRow row in targets)
            {
                Part part = row.Part;
                string code = Cut(WarnCodePrefix + part.Id, 50);

                try
                {
                    // 同一部件已有未确认的 PHM 预警：跳过，避免每次点按钮都堆一条
                    if (FreeSQLHelper.Exists<Alarm>(a => a.AlarmCode == code && a.Status != (int)AlarmStatus.Confirmed))
                    {
                        skipped++;
                        continue;
                    }

                    bool needChange = row.Remain <= 0;
                    DateTime now = DateTime.Now;
                    string unit = string.IsNullOrEmpty(part.Unit) ? string.Empty : part.Unit;

                    Alarm alarm = new Alarm();
                    alarm.AlarmCode = code;
                    alarm.AlarmName = Cut(string.Format("{0}：{1}", needChange ? "部件需更换" : "部件临近更换",
                        part.ModuleName), 100);
                    alarm.AlarmLevel = needChange ? (int)AlarmSeverity.Fault : (int)AlarmSeverity.Warning;
                    alarm.Source = (int)AlarmSource.Device;
                    alarm.DeviceId = deviceId;
                    alarm.StationId = 0;
                    alarm.AlarmTime = now.ToString(TimeFormat);
                    alarm.RecoverTime = string.Empty;
                    alarm.DurationSec = 0;
                    alarm.Status = (int)AlarmStatus.Unrecovered;
                    alarm.ConfirmUser = string.Empty;
                    alarm.ConfirmTime = string.Empty;
                    alarm.Description = Cut(string.Format(
                        "部件 {0}（{1}）已用 {2}/{3}{4}，剩余 {5}{6}，健康度 {7}%，上次更换 {8}",
                        part.ModuleName,
                        string.IsNullOrEmpty(part.ModuleCode) ? "无编码" : part.ModuleCode,
                        row.Used, row.Life, unit, row.Remain, unit,
                        row.Health.ToString("0.0", CultureInfo.CurrentCulture),
                        string.IsNullOrEmpty(part.LastChangeTime) ? "未记录" : part.LastChangeTime), 500);
                    alarm.HandleMethod = "更换部件后在「配件管控」清零计数，再点「确认预警」闭环";
                    alarm.CreateTime = alarm.AlarmTime;

                    FreeSQLHelper.Insert(alarm);
                    created++;

                    LogHelper.Warn(string.Format("生成 PHM 预警 [{0}] {1}", alarm.AlarmCode, alarm.AlarmName), LogCategory);
                }
                catch (Exception ex)
                {
                    failed.Add(part.ModuleName + "：" + ex.Message);
                    LogHelper.Error(ex, "生成 PHM 预警失败：" + code, LogCategory);
                }
            }

            WriteOperateLog("生成预警",
                string.Format("生成 {0} 条，跳过 {1} 条，失败 {2} 条", created, skipped, failed.Count), 0,
                failed.Count == 0);

            RefreshAll(false);
            UpdateHint();

            StringBuilder message = new StringBuilder();
            message.AppendFormat("生成预警完成：新增 {0} 条，跳过 {1} 条（已存在未确认预警）。", created, skipped);

            if (failed.Count > 0)
                message.Append("\r\n\r\n失败：\r\n" + string.Join("\r\n", failed.ToArray()));

            SetStatus(string.Format("生成预警：新增 {0} 条，跳过 {1} 条", created, skipped), failed.Count == 0);
            MessageBox.Show(this, message.ToString(), "PHM 预警", MessageBoxButtons.OK,
                failed.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        /// <summary>确认选中的预警：记录确认人与确认时间</summary>
        private void BtnConfirmWarn_Click(object sender, EventArgs e)
        {
            Alarm target = SelectedAlarm();

            if (target == null)
            {
                SetStatus("请先在下方的预警历史里选中一条预警。", false);
                return;
            }

            if (target.Status == (int)AlarmStatus.Confirmed)
            {
                SetStatus("该条预警已确认：" + target.AlarmCode + " " + target.AlarmName, true);
                return;
            }

            if (!FreeSQLHelper.IsInitialized || target.Id <= 0)
            {
                Error("数据库未就绪，无法确认预警。");
                return;
            }

            // 程序还没有登录用户体系，先用 Windows 登录名作为确认人
            string user = Environment.UserName;
            if (string.IsNullOrWhiteSpace(user)) user = "operator";

            try
            {
                // 只更新确认相关的三列，不动其它字段
                int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == target.Id, a => new Alarm
                {
                    Status = (int)AlarmStatus.Confirmed,
                    ConfirmUser = Cut(user, 50),
                    ConfirmTime = DateTime.Now.ToString(TimeFormat)
                });

                if (rows <= 0)
                {
                    Error("确认失败：预警记录可能已被删除。");
                    return;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "确认 PHM 预警失败：" + target.AlarmCode, LogCategory);
                Error("确认失败：" + ex.Message);
                return;
            }

            WriteOperateLog("确认预警", target.AlarmCode + " " + target.AlarmName, target.Id, true);
            LogHelper.Info(string.Format("确认 PHM 预警 [{0}]，确认人 {1}", target.AlarmCode, user), LogCategory);

            RefreshAll(false);
            SetStatus(string.Format("已确认预警：{0} {1}（{2}）", target.AlarmCode, target.AlarmName, user), true);
        }

        #endregion

        #region 导出

        /// <summary>导出当前健康度与预警历史为 CSV（UTF-8 带 BOM，Excel 直接双击可读中文）</summary>
        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV 文件|*.csv";
            dialog.FileName = string.Format("PHM记录_{0}_{1}.csv",
                DeviceName(CurrentDeviceId()), DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("关键部件健康度");
                sb.AppendLine(string.Join(",", new[]
                {
                    "部件名称", "模块编码", "类型", "品牌", "型号", "PLC地址", "当前计数",
                    "寿命设定", "剩余寿命", "健康度(%)", "状态", "上次更换", "处置建议"
                }));

                foreach (HealthRow row in VisibleHealthRows())
                {
                    Part part = row.Part;
                    sb.AppendLine(string.Join(",", new[]
                    {
                        Csv(part.ModuleName),
                        Csv(part.ModuleCode),
                        Csv(part.ModuleType),
                        Csv(part.Brand),
                        Csv(part.Model),
                        Csv(part.PlcAddress),
                        Csv(row.LiveText),
                        Csv(row.Tracked ? row.Life.ToString(CultureInfo.CurrentCulture) : "—"),
                        Csv(row.Tracked ? row.Remain.ToString(CultureInfo.CurrentCulture) : "—"),
                        Csv(row.Tracked ? row.Health.ToString("0.0", CultureInfo.CurrentCulture) : "—"),
                        Csv(row.StatusText),
                        Csv(part.LastChangeTime),
                        Csv(row.Advice)
                    }));
                }

                sb.AppendLine();
                sb.AppendLine("预警历史");
                sb.AppendLine(string.Join(",", new[]
                {
                    "预警时间", "等级", "预警代码", "预警名称", "来源", "状态", "持续(秒)",
                    "确认人", "确认时间", "说明", "处置方式"
                }));

                DateTime from = RangeStart();

                foreach (DataGridViewRow gridRow in gridWarn.Rows)
                {
                    Alarm alarm = gridRow.Tag as Alarm;
                    if (alarm == null) continue;

                    if (from > DateTime.MinValue)
                    {
                        DateTime t = ParseTime(alarm.AlarmTime);
                        if (t != DateTime.MinValue && t < from) continue;
                    }

                    sb.AppendLine(string.Join(",", new[]
                    {
                        Csv(alarm.AlarmTime),
                        Csv(LevelText(alarm.AlarmLevel)),
                        Csv(alarm.AlarmCode),
                        Csv(alarm.AlarmName),
                        Csv(SourceText(alarm.Source)),
                        Csv(AlarmStatusText(alarm.Status)),
                        Csv(alarm.DurationSec.ToString(CultureInfo.CurrentCulture)),
                        Csv(alarm.ConfirmUser),
                        Csv(alarm.ConfirmTime),
                        Csv(alarm.Description),
                        Csv(alarm.HandleMethod)
                    }));
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                LogHelper.Info("导出 PHM 记录：" + dialog.FileName, LogCategory);
                WriteOperateLog("导出", dialog.FileName, 0, true);

                SetStatus("已导出：" + dialog.FileName, true);
                MessageBox.Show(this, "导出完成：\r\n" + dialog.FileName, "导出 CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出 PHM 记录失败", LogCategory);
                Error("导出失败：" + ex.Message);
            }
        }

        /// <summary>CSV 字段转义：含逗号 / 引号 / 换行时整体加引号</summary>
        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region 取值与显示辅助

        private HealthRow SelectedHealthRow()
        {
            if (gridHealth == null || gridHealth.IsDisposed) return null;

            DataGridViewRow row = gridHealth.CurrentRow;
            return row == null ? null : row.Tag as HealthRow;
        }

        private Alarm SelectedAlarm()
        {
            if (gridWarn == null || gridWarn.IsDisposed) return null;

            DataGridViewRow row = gridWarn.CurrentRow;
            return row == null ? null : row.Tag as Alarm;
        }

        /// <summary>已用计数：有 PLC 读数就用读数，否则用库里的 used_count</summary>
        private int UsedCount(Part part)
        {
            double number;
            if (part != null && _liveNumber.TryGetValue(part.Id, out number))
                return (int)Math.Round(number);

            return part == null ? 0 : part.UsedCount;
        }

        /// <summary>当前计数显示文本：有 PLC 读数用读数，没读过就显示库里的已用计数（口径与健康度一致）</summary>
        private string LiveTextOf(Part part)
        {
            string text;
            if (part != null && _liveText.TryGetValue(part.Id, out text)) return text;

            return part == null ? "—" : FormatCount(part.UsedCount);
        }

        private static string BuildBrandModel(Part part)
        {
            string brand = part.Brand ?? string.Empty;
            string model = part.Model ?? string.Empty;

            if (brand.Length == 0 && model.Length == 0) return "—";
            if (brand.Length == 0) return model;
            if (model.Length == 0) return brand;

            return brand + " / " + model;
        }

        /// <summary>大数压缩显示，避免列宽截断（12.3万）</summary>
        private static string FormatCount(int value)
        {
            if (Math.Abs(value) >= 100000)
                return (value / 10000.0).ToString("0.#", CultureInfo.CurrentCulture) + "万";

            return value.ToString(CultureInfo.CurrentCulture);
        }

        private static string FormatNumber(double value)
        {
            if (Math.Abs(value - Math.Round(value)) < 0.0001)
                return ((long)Math.Round(value)).ToString(CultureInfo.CurrentCulture);

            return value.ToString("0.###", CultureInfo.CurrentCulture);
        }

        /// <summary>健康度配色：≥60 绿、30~60 橙、&lt;30 红；不跟踪用灰色</summary>
        private static Color HealthColor(double health)
        {
            if (health < 0) return Color.FromArgb(144, 147, 153);
            if (health < 30) return Color.FromArgb(192, 0, 0);
            if (health < 60) return Color.FromArgb(214, 128, 0);

            return Color.FromArgb(22, 128, 61);
        }

        /// <summary>按报警等级上色：提示灰、警告橙、故障红、紧急深红加粗</summary>
        private void ApplyLevelStyle(DataGridViewRow row, Alarm alarm)
        {
            Color color = Color.FromArgb(78, 82, 90);

            if (alarm.AlarmLevel >= (int)AlarmSeverity.Emergency)
            {
                color = Color.FromArgb(207, 19, 34);
                row.DefaultCellStyle.Font = new Font(gridWarn.Font, FontStyle.Bold);
            }
            else if (alarm.AlarmLevel == (int)AlarmSeverity.Fault)
            {
                color = Color.FromArgb(192, 0, 0);
            }
            else if (alarm.AlarmLevel == (int)AlarmSeverity.Warning)
            {
                color = Color.FromArgb(214, 128, 0);
            }

            row.Cells["wLevel"].Style.ForeColor = color;

            if (alarm.Status == (int)AlarmStatus.Unrecovered)
            {
                row.Cells["wStatus"].Style.ForeColor = Color.FromArgb(192, 0, 0);
                row.Cells["wStatus"].Style.Font = new Font(gridWarn.Font, FontStyle.Bold);
            }
        }

        private string LevelText(int level)
        {
            try
            {
                return ((AlarmSeverity)level).ToText();
            }
            catch
            {
                return level.ToString(CultureInfo.CurrentCulture);
            }
        }

        private string SourceText(int source)
        {
            try
            {
                return ((AlarmSource)source).ToText();
            }
            catch
            {
                return source.ToString(CultureInfo.CurrentCulture);
            }
        }

        private string AlarmStatusText(int status)
        {
            try
            {
                return ((AlarmStatus)status).ToText();
            }
            catch
            {
                return status.ToString(CultureInfo.CurrentCulture);
            }
        }

        /// <summary>时间筛选起点：近7天 / 近30天 / 近90天 / 全部（全部返回 DateTime.MinValue）</summary>
        private DateTime RangeStart()
        {
            switch (cboRange.SelectedIndex)
            {
                case 1: return DateTime.Now.AddDays(-30);
                case 2: return DateTime.Now.AddDays(-90);
                case 3: return DateTime.MinValue;
                default: return DateTime.Now.AddDays(-7);
            }
        }

        private static DateTime ParseTime(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return DateTime.MinValue;

            DateTime value;
            if (DateTime.TryParseExact(text.Trim(), TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out value)) return value;

            if (DateTime.TryParse(text.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.None, out value)) return value;

            return DateTime.MinValue;
        }

        private static bool ContainsText(string source, string value)
        {
            if (string.IsNullOrEmpty(source)) return false;
            if (string.IsNullOrEmpty(value)) return false;

            return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>当前机台 Id（取主窗体 CurrentDevice，独立打开时按 0 处理）</summary>
        private int CurrentDeviceId()
        {
            try
            {
                MainForm main = this.FindForm() as MainForm;
                if (main != null && main.CurrentDevice != null) return main.CurrentDevice.Id;
            }
            catch
            {
                // 设计器 / 独立测试时忽略
            }

            return 0;
        }

        /// <summary>设备名（取设备台账，取不到显示编号）</summary>
        private string DeviceName(int deviceId)
        {
            if (deviceId <= 0) return "未绑定机台";

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    Device device = FreeSQLHelper.GetById<Device>(deviceId);
                    if (device != null && !string.IsNullOrWhiteSpace(device.DeviceName)) return device.DeviceName;
                }
            }
            catch
            {
                // 查不到就退回编号
            }

            return "设备" + deviceId;
        }

        /// <summary>操作日志留痕</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return;

                OperateLog log = new OperateLog();
                log.Module = ModuleName;
                log.Action = action;
                log.Content = Cut(content, 500);
                log.TargetId = targetId;
                log.Result = result;
                log.CreateTime = DateTime.Now.ToString(TimeFormat);

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写操作日志失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>后台线程回 UI 的安全调用</summary>
        private void SafeInvoke(Action action)
        {
            if (action == null) return;

            try
            {
                if (IsDisposed || Disposing)
                {
                    _reading = false;
                    return;
                }

                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch
            {
                _reading = false;
            }
        }

        private void SetStatus(string text, bool ok)
        {
            if (lblStatus == null || lblStatus.IsDisposed) return;

            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        private static string Cut(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            SetStatus(message, false);
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            SetStatus(message, false);
            MessageBox.Show(this, message, "出错", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
