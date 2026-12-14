using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using Newtonsoft.Json;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 设备报警记录页（首页 →「OEE记录」按钮进入）。
    ///
    /// 界面结构（全部在 OEERecordUC.Designer.cs 里）：
    ///   panelHeader   标题 + 副标题
    ///   flowToolbar   刷新列表 / 确认报警 / 生成预设 / 重载映射表 / 打开映射表 / 打开报警日志
    ///                 + 自动扫描开关 + 扫描周期 + PLC 状态
    ///   splitMain     上 = 当前报警（未恢复）；下 = 报警历史（带时间 / 等级 / 状态筛选）
    ///   panelStatus   汇总条 + 映射表文件名 + 最近刷新时间
    ///
    /// 业务闭环：
    ///   1）按周期读取 PLC 中与机台相关的 DB 块（默认取「通讯设置.PLC.DB块号.读状态」），
    ///      把每个 DB 块一次性读成 byte[]；
    ///   2）按 AlarmMap.json 里的点位定义（Bool / Int16 / Int32 / Float，可带上下限与工程量换算）
    ///      逐条判定，DB 数据异常（位为 1 / 数值超限）即认为该报警点动作；
    ///   3）动作持续 delaySec 秒（防抖）后写一条 tb_alarm，PLC 恢复正常时回填恢复时间与持续时长，
    ///      人工「确认报警」再补确认人 / 确认时间，形成「触发 → 恢复 → 确认」闭环；
    ///   4）PLC 读不到（断线 / 超时 / 地址错）时走虚拟点位 COMM001，且只有在「机台应该在线」
    ///      （主窗体处于运行态）时才记，停机待机不刷通讯报警。
    ///
    /// 数据通路：
    ///   PLC（S7PlcHelper，线程池读取）→ PlcSnapshot → UI 线程 ApplySnapshot → 判定
    ///   → FreeSQLHelper 写 tb_alarm → 刷新表格 / 写 Logs\Alarm 日志。
    ///
    /// 现场改点位不用重新编译：改程序目录的 AlarmMap.json，点「重载映射表」即可。
    /// 没有映射表时点「生成预设」，会按常见焊接机点位生成一份带注释的模板。
    /// </summary>
    public partial class OEERecordUC : SubPageBase
    {
        #region 一、常量与配置类型

        /// <summary>日志分类：Logs\Alarm\yyyyMMdd.log</summary>
        private const string LogCategory = "Alarm";

        /// <summary>报警映射表文件名（放在 exe 所在目录）</summary>
        private const string AlarmMapFileName = "AlarmMap.json";

        /// <summary>「另存为预设」时用的文件名（不覆盖当前生效的映射表）</summary>
        private const string PresetFileName = "AlarmMap.preset.json";

        /// <summary>时间格式（与 tb_alarm 的 19 位字符串一致）</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>历史列表最多显示的行数</summary>
        private const int MaxHistoryRows = 300;

        /// <summary>单次最多读多少字节（防止 JSON 里写错把 DB 读爆）</summary>
        private const int MaxReadBytes = 512;

        /// <summary>PLC 通讯异常报警的代码（虚拟点位，不需要在 JSON 里配）</summary>
        private const string CommAlarmCode = "COMM001";

        /// <summary>报警映射表整体结构（对应 AlarmMap.json）</summary>
        private sealed class AlarmMapConfig
        {
            /// <summary>说明文字，仅给人看</summary>
            public string comment = "";

            /// <summary>机台状态 DB 块号：配置里没写 db 的报警点默认用这个</summary>
            public int statusDb = 101;

            /// <summary>读该 DB 时一次读多少字节（0 表示按点位自动算）</summary>
            public int readBytes = 0;

            /// <summary>报警扫描周期（毫秒），建议 500~2000</summary>
            public int pollMs = 1000;

            /// <summary>报警点集合</summary>
            public List<AlarmPointConfig> alarms = new List<AlarmPointConfig>();
        }

        /// <summary>单个报警点的配置</summary>
        private sealed class AlarmPointConfig
        {
            /// <summary>报警代码（唯一，落库 alarm_code）</summary>
            public string code = "";

            /// <summary>报警名称（落库 alarm_name，界面显示）</summary>
            public string name = "";

            /// <summary>报警等级：1 提示 / 2 警告 / 3 故障 / 4 紧急停机</summary>
            public int level = 2;

            /// <summary>报警来源：1 设备 / 2 工艺 / 3 通讯 / 4 系统</summary>
            public int source = 1;

            /// <summary>DB 块号，&lt;=0 时用 statusDb</summary>
            public int db = 0;

            /// <summary>字节偏移（Bool 为该字节号）</summary>
            public int startByte = 0;

            /// <summary>位偏移 0~7，仅 Bool 有效</summary>
            public int bit = 0;

            /// <summary>数据类型：Bool / Int16 / Int32 / Float</summary>
            public string type = "Bool";

            /// <summary>数值上限（仅数值型；null 表示不判断上限）</summary>
            public double? upper = null;

            /// <summary>数值下限（仅数值型；null 表示不判断下限）</summary>
            public double? lower = null;

            /// <summary>工程量单位，如 A / ℃ / bar</summary>
            public string unit = "";

            /// <summary>持续多少秒才记报警（防抖，0 = 立即记）</summary>
            public int delaySec = 0;

            /// <summary>报警说明（落库 description）</summary>
            public string description = "";

            /// <summary>工程量换算：工程量 = 原始值 × scale + offset</summary>
            public double scale = 1;

            /// <summary>工程量偏移</summary>
            public double offset = 0;
        }

        /// <summary>运行期的报警定义（由 JSON 配置转成，带算好的地址与长度）</summary>
        private sealed class AlarmDefinition
        {
            public string Code = "";
            public string Name = "";
            public int Level = 2;
            public int Source = 1;
            public string DataType = "Bool";
            public int Db;
            public int StartByte;
            public int Bit;
            public double? Upper;
            public double? Lower;
            public double Scale = 1;
            public double Offset;
            public string Unit = "";
            public int DelaySec;
            public string Description = "";

            /// <summary>PLC 通讯异常这类虚拟点位：不读地址，由采集结果直接决定</summary>
            public bool IsComm;

            /// <summary>该点在 DB 里占多少字节</summary>
            public int ByteLength
            {
                get
                {
                    switch ((DataType ?? "").Trim().ToUpperInvariant())
                    {
                        case "BOOL": return 1;
                        case "INT16": return 2;
                        case "INT32":
                        case "FLOAT": return 4;
                        default: return 1;
                    }
                }
            }

            /// <summary>界面展示用的 PLC 地址：DB101.DBX0.3 / DB101.DBW2 / DB101.DBD4</summary>
            public string AddressText
            {
                get
                {
                    if (IsComm) return "—";

                    string t = (DataType ?? "").Trim().ToUpperInvariant();
                    if (t == "BOOL") return "DB" + Db + ".DBX" + StartByte + "." + Bit;
                    if (t == "INT16") return "DB" + Db + ".DBW" + StartByte;
                    return "DB" + Db + ".DBD" + StartByte;
                }
            }
        }

        /// <summary>一次 PLC 采集结果（后台线程产出，UI 线程消费，不包含任何控件引用）</summary>
        private sealed class PlcSnapshot
        {
            public DateTime Time = DateTime.Now;
            public int ElapsedMs;
            public bool Connected;
            public string Error = "";
            public readonly Dictionary<int, byte[]> Blocks = new Dictionary<int, byte[]>();

            /// <summary>通讯正常：已连接且所有需要的 DB 块都读到了</summary>
            public bool Ok
            {
                get { return Connected && string.IsNullOrEmpty(Error); }
            }
        }

        #endregion

        #region 二、字段

        /// <summary>扫描定时器</summary>
        private readonly Timer _pollTimer = new Timer();

        /// <summary>报警定义（UI 线程整体替换，后台读取时只取引用）</summary>
        private List<AlarmDefinition> _definitions = new List<AlarmDefinition>();

        /// <summary>这次映射表的扫描周期（毫秒）</summary>
        private int _pollMs = 1000;

        /// <summary>映射表里配置的「每次读多少字节」（0 = 按点位自动算）</summary>
        private int _readBytes;

        /// <summary>映射表里配置的状态 DB 块号（用于界面上展示状态字）</summary>
        private int _statusDb = 101;

        /// <summary>某个报警代码当前是否已经报过警（true = 已记录，等待恢复）</summary>
        private readonly Dictionary<string, bool> _reported = new Dictionary<string, bool>();

        /// <summary>持续型报警的首次出现时间（配合 delaySec 防抖）</summary>
        private readonly Dictionary<string, DateTime> _pendingSince = new Dictionary<string, DateTime>();

        /// <summary>当前未恢复的报警：报警代码 → 报警实体（含数据库主键，恢复时用它回写）</summary>
        private readonly Dictionary<string, Alarm> _activeAlarms = new Dictionary<string, Alarm>();

        /// <summary>正在后台读 PLC，避免上一轮没回来又发起下一轮</summary>
        private volatile bool _polling;

        /// <summary>PLC 读取失败累计次数（界面展示，便于判断通讯质量）</summary>
        private int _readFailCount;

        /// <summary>最近一次的采集耗时</summary>
        private int _lastElapsedMs;

        /// <summary>地址越界等一次性告警的代码集合，避免每秒刷日志</summary>
        private readonly HashSet<string> _warnedCodes = new HashSet<string>();

        /// <summary>页面是否已完成首次初始化（表格列、绑定、映射表）</summary>
        private bool _initialized;

        /// <summary>「今日报警条数」缓存：状态条每秒都在刷，不能每秒都去 count 一次</summary>
        private long _todayCount;

        /// <summary>上次统计今日条数的时间（超过 10 秒才重查）</summary>
        private DateTime _todayCountAt = DateTime.MinValue;

        #endregion

        #region 三、构造与生命周期

        public OEERecordUC()
        {
            InitializeComponent();

            InitBindings();

            _pollTimer.Tick += PollTimer_Tick;

            // 页面被销毁时确保定时器停掉，避免回调打到已释放的控件上
            Disposed += (s, e) =>
            {
                try { _pollTimer.Stop(); _pollTimer.Dispose(); }
                catch { /* 退出阶段忽略 */ }
            };
        }

        /// <summary>
        /// 统一绑定事件：设计器只负责布局，事件在这里集中挂，
        /// 便于一处看清「哪个按钮做什么」。
        /// </summary>
        private void InitBindings()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnConfirm.Click += BtnConfirm_Click;
            btnGeneratePreset.Click += BtnGeneratePreset_Click;
            btnReloadMap.Click += BtnReloadMap_Click;
            btnOpenMap.Click += BtnOpenMap_Click;
            btnOpenLog.Click += BtnOpenLog_Click;
            btnQuery.Click += (s, e) => RefreshHistory();

            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += (s, e) => ApplyInterval();

            cboRange.SelectedIndexChanged += (s, e) => RefreshHistory();
            cboLevel.SelectedIndexChanged += (s, e) => RefreshHistory();
            cboStatus.SelectedIndexChanged += (s, e) => RefreshHistory();

            gridCurrent.CellDoubleClick += Grid_CellDoubleClick;
            gridHistory.CellDoubleClick += Grid_CellDoubleClick;

            splitMain.SizeChanged += (s, e) => ResetSplitter();

            // 悬浮提示：说明每个按钮对应的文件 / 动作，现场不用猜
            toolTip1.SetToolTip(btnRefresh, "立刻刷新当前报警与历史列表（不影响自动扫描）");
            toolTip1.SetToolTip(btnConfirm, "把选中报警标记为「已确认」，记录确认人与确认时间");
            toolTip1.SetToolTip(btnGeneratePreset, "按常见焊接机点位生成报警映射表预设（" + AlarmMapFileName + "）");
            toolTip1.SetToolTip(btnReloadMap, "重新读取 " + AlarmMapFileName + "，改完点位不用重启程序");
            toolTip1.SetToolTip(btnOpenMap, "用记事本打开报警映射表，便于现场改点位");
            toolTip1.SetToolTip(btnOpenLog, "打开报警日志目录（Logs\\" + LogCategory + "）");
            toolTip1.SetToolTip(numInterval, "报警扫描周期，建议 500~2000ms；太短会增加 PLC 通讯负担");
        }

        /// <summary>首次显示：建表格列、读映射表、恢复未闭环报警、开始扫描</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            ApplyDpiLayout();
            InitGrids();

            if (cboRange.SelectedIndex < 0) cboRange.SelectedIndex = 0;
            if (cboLevel.SelectedIndex < 0) cboLevel.SelectedIndex = 0;
            if (cboStatus.SelectedIndex < 0) cboStatus.SelectedIndex = 0;

            UpdateMapPathLabel();

            ReloadAlarmMap();
            LoadOpenAlarmsFromDb();

            RefreshCurrentGrid();
            RefreshHistory();
            RefreshSummary();
            ResetSplitter();

            _initialized = true;

            ApplyInterval();
            if (chkAuto.Checked) _pollTimer.Start();

            // 立刻跑一次，不用等第一个周期
            PollOnce();
        }

        /// <summary>每次显示：刷新历史与当前报警（别的页面/别的时间可能新增了报警）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!_initialized) return;

            RefreshCurrentGrid();
            RefreshHistory();
            RefreshSummary();

            if (chkAuto.Checked)
            {
                _pollTimer.Start();
                PollOnce();
            }
        }

        /// <summary>页面切走时停扫描：PLC 读取与数据库查询在后台不再空跑</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                if (_initialized && chkAuto.Checked) _pollTimer.Start();
            }
            else
            {
                _pollTimer.Stop();
            }
        }

        #endregion

        #region 四、表格初始化

        /// <summary>
        /// 表格样式与列：样式主体写在设计器里，这里只做两件设计器做不了的事——
        /// ① 按当前 DPI 缩放表头 / 行高（本页 AutoScaleMode=None，字号按 pt 放大，像素高度必须自己乘）；
        /// ② 建列（列多且宽度要按 DPI 算，写在代码里比设计器更好维护）。
        /// </summary>
        private void InitGrids()
        {
            int headerHeight = Px(32);
            int rowHeight = Px(28);

            foreach (DataGridView grid in new[] { gridCurrent, gridHistory })
            {
                grid.ColumnHeadersHeight = headerHeight;
                grid.RowTemplate.Height = rowHeight;
                grid.Columns.Clear();
                grid.AutoGenerateColumns = false;
                grid.AllowUserToResizeRows = false;
                grid.ReadOnly = true;
            }

            BuildCurrentColumns();
            BuildHistoryColumns();
        }

        /// <summary>
        /// 建列：普通列按像素宽度固定（时间、等级这类短文本永远不被截断），
        /// 最后一列「说明」用 Fill 吃掉剩余宽度，窗口变宽时自动变长。
        /// </summary>
        private void BuildCurrentColumns()
        {
            AddColumn(gridCurrent, "cTime", "触发时间", Px(140));
            AddColumn(gridCurrent, "cCode", "报警代码", Px(92));
            AddColumn(gridCurrent, "cName", "报警名称", Px(170));
            AddColumn(gridCurrent, "cLevel", "等级", Px(84));
            AddColumn(gridCurrent, "cSource", "来源", Px(62));
            AddColumn(gridCurrent, "cAddress", "PLC 地址", Px(118));
            AddColumn(gridCurrent, "cDuration", "持续(秒)", Px(88));
            AddFillColumn(gridCurrent, "cDesc", "说明");
        }

        private void BuildHistoryColumns()
        {
            AddColumn(gridHistory, "hTime", "报警时间", Px(140));
            AddColumn(gridHistory, "hRecover", "恢复时间", Px(140));
            AddColumn(gridHistory, "hCode", "报警代码", Px(92));
            AddColumn(gridHistory, "hName", "报警名称", Px(130));
            AddColumn(gridHistory, "hLevel", "等级", Px(84));
            AddColumn(gridHistory, "hSource", "来源", Px(62));
            AddColumn(gridHistory, "hDuration", "持续(秒)", Px(88));
            AddColumn(gridHistory, "hStatus", "状态", Px(70));
            AddColumn(gridHistory, "hConfirmUser", "确认人", Px(86));
            AddColumn(gridHistory, "hConfirmTime", "确认时间", Px(140));
            AddFillColumn(gridHistory, "hDesc", "说明");
        }

        private static void AddColumn(DataGridView grid, string name, string header, int width)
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
            column.MinimumWidth = Px(120);
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            grid.Columns.Add(column);
        }

        /// <summary>
        /// 高 DPI 适配：本页 AutoScaleMode=None，设计器里按像素写死的高度 / 宽度不会自动放大，
        /// 而字号是按 pt 随 DPI 放大的，不在这里补一刀，标题行和状态条的文字就会被裁掉半行。
        /// </summary>
        private void ApplyDpiLayout()
        {
            panelHeader.Height = Px(68);
            labelTitle.Height = Px(30);
            panelStatus.Height = Px(34);
            lblMapPath.Width = Px(270);
            lblLastRefresh.Width = Px(160);
            flowToolbar.Padding = new Padding(0, Px(4), 0, Px(4));
        }

        /// <summary>
        /// 设计像素转实际像素：本页 AutoScaleMode=None，字体按点（pt）随系统 DPI 放大，
        /// 但列宽、行高是按像素写的，不乘这个系数的话 125% / 150% 缩放下文字会被截断。
        /// </summary>
        private int Px(int designPixels)
        {
            int dpi = DeviceDpi;
            if (dpi <= 0) dpi = 96;

            return (int)Math.Round(designPixels * dpi / 96.0);
        }

        /// <summary>分栏位置：当前报警占 52%，并保证两块都留有可读高度</summary>
        private void ResetSplitter()
        {
            if (splitMain == null || splitMain.IsDisposed) return;

            try
            {
                int h = splitMain.Height - splitMain.SplitterWidth;
                if (h < 160) return;

                int target = (int)(h * 0.52);
                if (target < 80) target = 80;
                if (target > h - 80) target = h - 80;

                splitMain.SplitterDistance = target;
            }
            catch
            {
                // 尺寸还没稳定时忽略，下一次 SizeChanged 会重算
            }
        }

        #endregion

        #region 五、报警映射表（AlarmMap.json）

        /// <summary>映射表完整路径：exe 所在目录</summary>
        private static string AlarmMapPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AlarmMapFileName); }
        }

        /// <summary>「另存为预设」的完整路径（同目录，不覆盖当前生效的映射表）</summary>
        private static string PresetFilePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PresetFileName); }
        }

        /// <summary>
        /// 载入映射表：文件不存在就按内置预设生成一份（带说明文字），
        /// 解析失败时回退到内置预设并写错误日志，保证页面永远能跑起来。
        /// </summary>
        /// <param name="showMessage">true = 手动重载，界面上给一条提示</param>
        private void ReloadAlarmMap(bool showMessage = false)
        {
            AlarmMapConfig map = null;
            string error = "";

            try
            {
                if (!File.Exists(AlarmMapPath))
                {
                    map = BuildDefaultMap(LoadStatusDbFromConfig());
                    SaveAlarmMap(map, AlarmMapPath);
                    LogHelper.Info("未找到报警映射表，已生成预设版本：" + AlarmMapPath, LogCategory);
                }
                else
                {
                    string json = File.ReadAllText(AlarmMapPath, Encoding.UTF8);
                    map = JsonConvert.DeserializeObject<AlarmMapConfig>(json);
                    if (map == null || map.alarms == null || map.alarms.Count == 0)
                        throw new Exception("AlarmMap.json 内容为空或 alarms 节点缺失");
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                LogHelper.Error(ex, "报警映射表加载失败，改用内置预设", LogCategory);
                map = BuildDefaultMap(LoadStatusDbFromConfig());
            }

            List<AlarmDefinition> defs = ConvertToDefinitions(map);
            _definitions = defs;
            _statusDb = map.statusDb > 0 ? map.statusDb : 101;
            _pollMs = Math.Max(200, map.pollMs);
            _readBytes = Math.Min(MaxReadBytes, Math.Max(0, map.readBytes));

            // 扫描周期同步到界面（界面还没初始化时只记录字段）
            if (numInterval != null && numInterval.Value != _pollMs)
            {
                decimal v = Math.Min(numInterval.Maximum, Math.Max(numInterval.Minimum, _pollMs));
                numInterval.Value = v;
            }
            ApplyInterval();

            UpdateMapPathLabel();
            RefreshSummary(true);

            if (showMessage)
            {
                if (error.Length == 0)
                    SetSummary("映射表已重载：" + defs.Count(d => !d.IsComm) + " 个报警点（" + AlarmMapFileName + "）");
                else
                    SetSummary("映射表加载失败，已改用内置预设：" + error);
            }
        }

        /// <summary>状态条上的映射表标签：显示文件名，悬浮显示完整路径</summary>
        private void UpdateMapPathLabel()
        {
            if (lblMapPath == null || lblMapPath.IsDisposed) return;

            lblMapPath.Text = "映射表：" + AlarmMapFileName;
            toolTip1.SetToolTip(lblMapPath, AlarmMapPath);
        }

        /// <summary>从「通讯设置.PLC.DB块号.读状态」取机台状态 DB 块号，取不到用 101</summary>
        private static int LoadStatusDbFromConfig()
        {
            try
            {
                RuntimeSettings settings = RuntimeSettings.Load();
                if (settings != null && settings.DbReadStatus > 0) return settings.DbReadStatus;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取通讯设置里的 DB 块号失败，预设按 DB101 生成：" + ex.Message, LogCategory);
            }

            return 101;
        }

        /// <summary>把 JSON 配置转成运行期定义，顺带把 db / 长度 / 地址算好</summary>
        private List<AlarmDefinition> ConvertToDefinitions(AlarmMapConfig map)
        {
            List<AlarmDefinition> list = new List<AlarmDefinition>();
            HashSet<string> codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (map != null && map.alarms != null)
            {
                foreach (AlarmPointConfig cfg in map.alarms)
                {
                    if (cfg == null) continue;
                    if (string.IsNullOrWhiteSpace(cfg.code) || string.IsNullOrWhiteSpace(cfg.name)) continue;

                    AlarmDefinition def = new AlarmDefinition();
                    def.Code = cfg.code.Trim();
                    def.Name = cfg.name.Trim();

                    // 代码重复会让「恢复」找错对象，直接跳过并留日志
                    if (!codes.Add(def.Code))
                    {
                        LogHelper.Warn("报警映射表存在重复代码，已忽略：" + def.Code, LogCategory);
                        continue;
                    }

                    def.Level = cfg.level < 1 ? 1 : (cfg.level > 4 ? 4 : cfg.level);
                    def.Source = cfg.source < 1 ? 1 : (cfg.source > 4 ? 4 : cfg.source);
                    def.DataType = string.IsNullOrWhiteSpace(cfg.type) ? "Bool" : cfg.type.Trim();
                    def.Db = cfg.db > 0 ? cfg.db : (map.statusDb > 0 ? map.statusDb : 101);
                    def.StartByte = cfg.startByte < 0 ? 0 : cfg.startByte;
                    def.Bit = cfg.bit < 0 ? 0 : (cfg.bit > 7 ? 7 : cfg.bit);
                    def.Upper = cfg.upper;
                    def.Lower = cfg.lower;
                    def.Scale = cfg.scale == 0 ? 1 : cfg.scale;
                    def.Offset = cfg.offset;
                    def.Unit = cfg.unit ?? "";
                    def.DelaySec = cfg.delaySec <= 0 ? 0 : cfg.delaySec;
                    def.Description = cfg.description ?? "";

                    list.Add(def);
                }
            }

            // 虚拟点位：PLC 通讯异常（连不上 / 读不到 DB 都算），3 秒防抖避免网络抖一下就记一条
            AlarmDefinition comm = new AlarmDefinition();
            comm.Code = CommAlarmCode;
            comm.Name = "PLC 通讯异常";
            comm.Level = (int)AlarmSeverity.Fault;
            comm.Source = (int)AlarmSource.Communication;
            comm.DataType = "Bool";
            comm.IsComm = true;
            comm.DelaySec = 3;
            comm.Description = "上位机读取 PLC 状态 DB 失败（断线 / 超时 / 地址错误）";
            list.Add(comm);

            return list;
        }

        /// <summary>
        /// 内置预设映射：按常见焊接机 DB 位定义编排，12 个开关量 + 2 个模拟量。
        /// 「生成预设」与「映射表缺失自动生成」都走这里，保证两处口径一致。
        /// </summary>
        private static AlarmMapConfig BuildDefaultMap(int statusDb)
        {
            AlarmMapConfig map = new AlarmMapConfig();
            map.comment = "机台报警映射表：code=报警代码（唯一），name=名称，level=1提示/2警告/3故障/4紧急停机，source=1设备/2工艺/3通讯/4系统，db=DB块号（0=用 statusDb），startByte=字节偏移，bit=位偏移(仅Bool)，type=Bool/Int16/Int32/Float，upper/lower=数值上下限，scale/offset=工程量换算，unit=单位，delaySec=持续秒数才记报警。改完在页面上点「重载映射表」即可生效，不用重启程序。";
            map.statusDb = statusDb > 0 ? statusDb : 101;
            map.readBytes = 64;
            map.pollMs = 1000;

            // ---- 开关量：DBX{startByte}.{bit}，位为 1 即报警 ----
            map.alarms.Add(NewBit("ALM001", "急停按钮按下", 4, 1, 0, 0, "操作台/机台急停被按下，设备应立即停止", 0));
            map.alarms.Add(NewBit("ALM002", "安全门 / 光栅触发", 4, 1, 0, 1, "安全门打开或安全光栅被遮挡", 0));
            map.alarms.Add(NewBit("ALM003", "焊接电源过流", 3, 1, 0, 2, "焊接电源输出电流超过额定值", 1));
            map.alarms.Add(NewBit("ALM004", "冷却水流量低", 2, 1, 0, 3, "冷却水流量低于设定下限，注意焊枪过热", 2));
            map.alarms.Add(NewBit("ALM005", "保护气压力低", 2, 2, 0, 4, "氩气/混合气压力不足，焊缝易产生气孔", 2));
            map.alarms.Add(NewBit("ALM006", "送丝异常", 3, 1, 0, 5, "送丝电机堵转 / 焊丝打滑", 1));
            map.alarms.Add(NewBit("ALM007", "焊枪碰撞 / 防撞开关", 2, 1, 0, 6, "焊枪碰撞开关动作，需人工复位", 0));
            map.alarms.Add(NewBit("ALM008", "焊丝用完", 2, 2, 0, 7, "焊丝盘余量不足，请及时更换", 3));
            map.alarms.Add(NewBit("ALM009", "机台气压不足", 2, 2, 1, 0, "主气路压力低于 0.4MPa", 2));
            map.alarms.Add(NewBit("ALM010", "伺服 / 滑台未就绪", 2, 1, 1, 1, "伺服未使能或回零未完成", 2));
            map.alarms.Add(NewBit("ALM011", "节拍超时", 2, 2, 1, 2, "单件节拍超过工艺上限", 5));
            map.alarms.Add(NewBit("ALM012", "焊机通讯断线", 3, 3, 1, 3, "PLC 与焊机（RS485/Modbus）通讯中断", 2));

            // ---- 模拟量：DBW / DBD，超上下限即报警 ----
            AlarmPointConfig current = new AlarmPointConfig();
            current.code = "ALM101";
            current.name = "焊接电流超上限";
            current.level = 3;
            current.source = 2;
            current.startByte = 2;          // DBW2
            current.type = "Int16";
            current.upper = 420;
            current.scale = 1;
            current.unit = "A";
            current.delaySec = 2;
            current.description = "实测焊接电流超过工艺上限 420A，检查工艺参数或焊机输出";
            map.alarms.Add(current);

            AlarmPointConfig temp = new AlarmPointConfig();
            temp.code = "ALM102";
            temp.name = "冷却水温过高";
            temp.level = 2;
            temp.source = 1;
            temp.startByte = 4;             // DBD4
            temp.type = "Float";
            temp.upper = 60;
            temp.scale = 1;
            temp.unit = "℃";
            temp.delaySec = 3;
            temp.description = "冷却水出水温度超过 60℃，检查水冷机与管路";
            map.alarms.Add(temp);

            return map;
        }

        /// <summary>构造一个开关量报警点（db 留 0，由 statusDb 决定，改 DB 块号时不用逐个改）</summary>
        private static AlarmPointConfig NewBit(string code, string name, int level, int source,
            int startByte, int bit, string description, int delaySec)
        {
            AlarmPointConfig cfg = new AlarmPointConfig();
            cfg.code = code;
            cfg.name = name;
            cfg.level = level;
            cfg.source = source;
            cfg.db = 0;
            cfg.startByte = startByte;
            cfg.bit = bit;
            cfg.type = "Bool";
            cfg.delaySec = delaySec;
            cfg.description = description;
            return cfg;
        }

        /// <summary>写映射表：UTF-8 带 BOM，记事本打开不乱码</summary>
        private static void SaveAlarmMap(AlarmMapConfig map, string path)
        {
            string json = JsonConvert.SerializeObject(map, Formatting.Indented);
            File.WriteAllText(path, json, new UTF8Encoding(true));
        }

        /// <summary>计算每个 DB 需要读多少字节：取该 DB 上所有点位的最大 (偏移 + 长度)</summary>
        private static Dictionary<int, int> GetNeededBlocks(List<AlarmDefinition> defs, int readBytes)
        {
            Dictionary<int, int> blocks = new Dictionary<int, int>();

            foreach (AlarmDefinition def in defs)
            {
                if (def == null || def.IsComm) continue;

                int need = def.StartByte + def.ByteLength;
                if (readBytes > 0 && readBytes > need) need = readBytes;
                if (need > MaxReadBytes) need = MaxReadBytes;

                int old;
                if (!blocks.TryGetValue(def.Db, out old) || need > old) blocks[def.Db] = need;
            }

            return blocks;
        }

        #endregion

        #region 六、PLC 采集（后台线程）

        private void ApplyInterval()
        {
            if (numInterval == null) return;

            int ms = (int)numInterval.Value;
            if (ms < 200) ms = 200;

            if (_pollTimer.Interval != ms) _pollTimer.Interval = ms;
        }

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                ApplyInterval();
                if (Visible) _pollTimer.Start();
                PollOnce();
            }
            else
            {
                _pollTimer.Stop();
                SetSummary("已暂停自动扫描（点「刷新列表」可手动刷新一次）");
            }
        }

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            PollOnce();
        }

        /// <summary>
        /// 发起一轮采集：PLC 读取放到线程池，读完回到 UI 线程做判定，
        /// 上一轮还没回来就跳过本轮（PLC 超时 3 秒时不会堆请求）。
        /// </summary>
        private void PollOnce()
        {
            if (!Visible || IsDisposed || _polling) return;

            List<AlarmDefinition> defs = _definitions;
            if (defs == null || defs.Count == 0) return;

            _polling = true;

            int readBytes = _readBytes;

            Task.Run(() =>
            {
                PlcSnapshot snap;
                try
                {
                    snap = ReadSnapshot(defs, readBytes);
                }
                catch (Exception ex)
                {
                    snap = new PlcSnapshot();
                    snap.Connected = S7PlcHelper.IsConnected();
                    snap.Error = "采集异常：" + ex.Message;
                    LogHelper.Error(ex, "机台报警采集异常", LogCategory);
                }

                try
                {
                    BeginInvoke(new Action(() =>
                    {
                        _polling = false;
                        ApplySnapshot(snap, defs);
                    }));
                }
                catch
                {
                    // 窗体已销毁（退出过程中），丢弃这一轮结果
                    _polling = false;
                }
            });
        }

        /// <summary>后台线程：读需要的 DB 块，任何一块失败都记入 Error</summary>
        private static PlcSnapshot ReadSnapshot(List<AlarmDefinition> defs, int readBytes)
        {
            PlcSnapshot snap = new PlcSnapshot();
            DateTime start = DateTime.Now;

            if (!S7PlcHelper.IsConnected())
            {
                snap.Connected = false;
                snap.Error = "PLC 未连接";
                return snap;
            }

            snap.Connected = true;

            Dictionary<int, int> blocks = GetNeededBlocks(defs, readBytes);
            foreach (KeyValuePair<int, int> item in blocks)
            {
                byte[] buf = S7PlcHelper.ReadDbBytes(item.Key, 0, item.Value);
                if (buf == null || buf.Length < item.Value)
                {
                    snap.Error = "读取 DB" + item.Key + " 失败（期望 " + item.Value
                                 + " 字节，实际 " + (buf == null ? 0 : buf.Length) + " 字节）";
                    break;
                }

                snap.Blocks[item.Key] = buf;
            }

            snap.ElapsedMs = (int)(DateTime.Now - start).TotalMilliseconds;
            return snap;
        }

        #endregion

        #region 七、报警判定与落库

        /// <summary>把一轮采集结果落成报警：上升沿记录、下降沿恢复、通讯异常走虚拟点位</summary>
        private void ApplySnapshot(PlcSnapshot snap, List<AlarmDefinition> defs)
        {
            if (snap == null || defs == null) return;
            if (IsDisposed) return;

            DateTime now = snap.Time;
            _lastElapsedMs = snap.ElapsedMs;

            // 只有「应该在线」的时候，读不到才算通讯故障：
            // 停机待机时 PLC 本来就没连，不能每秒记一条通讯报警。
            bool expectedOnline = IsMachineExpectedOnline();

            if (!snap.Ok && expectedOnline) _readFailCount++;

            bool changed = false;

            foreach (AlarmDefinition def in defs)
            {
                if (def == null) continue;

                bool active;
                string valueText;

                if (def.IsComm)
                {
                    active = expectedOnline && !snap.Ok;
                    valueText = snap.Ok ? "通讯正常" : snap.Error;
                }
                else if (!TryEvaluate(def, snap, out active, out valueText))
                {
                    continue;   // 地址越界 / 块没读到：本轮跳过，不改状态
                }

                bool reported;
                _reported.TryGetValue(def.Code, out reported);

                if (active && !reported)
                {
                    // 防抖：连续满足 delaySec 秒后才真正记一条报警
                    DateTime first;
                    if (!_pendingSince.TryGetValue(def.Code, out first))
                    {
                        first = now;
                        _pendingSince[def.Code] = first;
                    }

                    if ((now - first).TotalSeconds < def.DelaySec) continue;

                    _pendingSince.Remove(def.Code);
                    _reported[def.Code] = true;
                    TriggerAlarm(def, valueText, now);
                    changed = true;
                }
                else if (!active && reported)
                {
                    _reported[def.Code] = false;
                    _pendingSince.Remove(def.Code);
                    RecoverAlarm(def.Code, now);
                    changed = true;
                }
                else if (!active)
                {
                    _pendingSince.Remove(def.Code);
                }
            }

            // 没有触发/恢复时只刷新「持续秒数」，避免每秒重建表格
            if (!changed) UpdateDurations();

            RefreshPlcState(snap, expectedOnline);
            RefreshSummary();
        }

        /// <summary>
        /// 机台是否应该在线：主窗体处于运行态才认为 PLC「应该连上」。
        /// 停机待机时 PLC 断开属于正常状态，不记通讯报警；设计器里单独打开时按在线处理。
        /// </summary>
        private bool IsMachineExpectedOnline()
        {
            MainForm host = FindForm() as MainForm;
            return host == null || host.IsRunning;
        }

        /// <summary>
        /// 判断一个点位当前是否处于报警状态。
        /// 返回 false 表示本轮取不到值（地址越界等），调用方应跳过该点。
        /// </summary>
        private bool TryEvaluate(AlarmDefinition def, PlcSnapshot snap, out bool active, out string valueText)
        {
            active = false;
            valueText = "";

            byte[] buf;
            if (!snap.Blocks.TryGetValue(def.Db, out buf) || buf == null) return false;

            string type = (def.DataType ?? "").Trim().ToUpperInvariant();

            if (type == "BOOL")
            {
                if (def.StartByte < 0 || def.StartByte >= buf.Length) return WarnOutOfRange(def);
                active = (buf[def.StartByte] & (1 << def.Bit)) != 0;
                valueText = active ? "位为 1" : "位为 0";
                return true;
            }

            double value;
            if (type == "INT16")
            {
                if (def.StartByte + 2 > buf.Length) return WarnOutOfRange(def);
                short raw = (short)((buf[def.StartByte] << 8) | buf[def.StartByte + 1]);
                value = raw * def.Scale + def.Offset;
            }
            else if (type == "INT32")
            {
                if (def.StartByte + 4 > buf.Length) return WarnOutOfRange(def);
                int raw = (buf[def.StartByte] << 24) | (buf[def.StartByte + 1] << 16)
                          | (buf[def.StartByte + 2] << 8) | buf[def.StartByte + 3];
                value = raw * def.Scale + def.Offset;
            }
            else if (type == "FLOAT")
            {
                if (def.StartByte + 4 > buf.Length) return WarnOutOfRange(def);
                byte[] tmp = new byte[] { buf[def.StartByte + 3], buf[def.StartByte + 2], buf[def.StartByte + 1], buf[def.StartByte] };
                value = BitConverter.ToSingle(tmp, 0) * def.Scale + def.Offset;
            }
            else
            {
                if (_warnedCodes.Add(def.Code + ":type"))
                    LogHelper.Warn("报警点类型不支持，已忽略：" + def.Code + " type=" + def.DataType, LogCategory);
                return false;
            }

            bool over = def.Upper.HasValue && value > def.Upper.Value;
            bool under = def.Lower.HasValue && value < def.Lower.Value;
            active = over || under;

            valueText = "当前值 " + value.ToString("0.###") + (def.Unit ?? "");
            if (over) valueText += "，超过上限 " + def.Upper.Value.ToString("0.###");
            if (under) valueText += "，低于下限 " + def.Lower.Value.ToString("0.###");

            return true;
        }

        /// <summary>地址越界：每个点只记一次日志，返回值 false 让调用方跳过本轮判定</summary>
        private bool WarnOutOfRange(AlarmDefinition def)
        {
            if (_warnedCodes.Add(def.Code + ":range"))
            {
                LogHelper.Warn("报警点地址超出读取范围，请检查映射表：" + def.Code + " " + def.AddressText, LogCategory);
            }
            return false;
        }

        /// <summary>记录一条新报警：先落库（拿到主键），再进内存活动列表并刷新界面</summary>
        private void TriggerAlarm(AlarmDefinition def, string valueText, DateTime now)
        {
            if (def == null) return;
            if (_activeAlarms.ContainsKey(def.Code)) return;

            string description = def.Description;
            if (!string.IsNullOrEmpty(valueText)) description = description + "（" + valueText + "）";

            Alarm alarm = new Alarm();
            alarm.AlarmCode = Cut(def.Code, 50);
            alarm.AlarmName = Cut(def.Name, 100);
            alarm.AlarmLevel = def.Level;
            alarm.Source = def.Source;
            alarm.DeviceId = CurrentDeviceId;
            alarm.StationId = 0;
            alarm.AlarmTime = now.ToString(TimeFormat);
            alarm.RecoverTime = "";
            alarm.DurationSec = 0;
            alarm.Status = (int)AlarmStatus.Unrecovered;
            alarm.ConfirmUser = "";
            alarm.ConfirmTime = "";
            alarm.Description = Cut(description, 500);
            alarm.HandleMethod = "";
            alarm.CreateTime = alarm.AlarmTime;

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    long id = FreeSQLHelper.InsertAndGetId<Alarm>(alarm);
                    alarm.Id = (int)id;
                }
                else
                {
                    LogHelper.Warn("数据库未就绪，本条报警只在内存中显示：" + alarm.AlarmCode, LogCategory);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "报警落库失败：" + alarm.AlarmCode, LogCategory);
            }

            _activeAlarms[def.Code] = alarm;

            LogHelper.Warn(string.Format("触发报警 [{0}] {1}，等级 {2}，{3}", alarm.AlarmCode, alarm.AlarmName,
                LevelText(alarm.AlarmLevel), description), LogCategory);

            // 补充：紧急停机类在这里可以联动 MainForm.RequestStopProduction()，
            // 当前版本只记录不联动，避免误判造成停产。
            if (alarm.AlarmLevel >= (int)AlarmSeverity.Emergency)
            {
                LogHelper.Error("出现紧急停机级报警：" + alarm.AlarmCode + " " + alarm.AlarmName, LogCategory);
            }

            RefreshCurrentGrid();
            RefreshHistory();
            RefreshSummary(true);
        }

        /// <summary>报警恢复：回填恢复时间与持续秒数，状态改为已恢复（已确认的保持已确认）</summary>
        private void RecoverAlarm(string code, DateTime now)
        {
            Alarm alarm;
            if (!_activeAlarms.TryGetValue(code, out alarm)) return;

            _activeAlarms.Remove(code);

            alarm.RecoverTime = now.ToString(TimeFormat);

            DateTime start = ParseTime(alarm.AlarmTime);
            alarm.DurationSec = start == DateTime.MinValue
                ? 0
                : (int)Math.Max(0, (now - start).TotalSeconds);

            if (alarm.Status != (int)AlarmStatus.Confirmed)
                alarm.Status = (int)AlarmStatus.Recovered;

            try
            {
                if (FreeSQLHelper.IsInitialized && alarm.Id > 0)
                {
                    int rows = FreeSQLHelper.Update<Alarm>(alarm);
                    if (rows <= 0) LogHelper.Warn("报警恢复回写未命中（可能已被删除）：" + alarm.AlarmCode, LogCategory);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "报警恢复回写失败：" + alarm.AlarmCode, LogCategory);
            }

            LogHelper.Info(string.Format("报警恢复 [{0}] {1}，持续 {2} 秒", alarm.AlarmCode, alarm.AlarmName, alarm.DurationSec),
                LogCategory);

            RefreshCurrentGrid();
            RefreshHistory();
            RefreshSummary(true);
        }

        /// <summary>启动时把数据库里「未恢复」的报警读回内存，避免重启后重复记录同一条报警</summary>
        private void LoadOpenAlarmsFromDb()
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<Alarm> openAlarms = FreeSQLHelper.GetList<Alarm>(
                    a => a.Status == (int)AlarmStatus.Unrecovered,
                    a => a.AlarmTime,
                    false);

                _activeAlarms.Clear();
                foreach (Alarm alarm in openAlarms)
                {
                    if (alarm == null || string.IsNullOrEmpty(alarm.AlarmCode)) continue;
                    _activeAlarms[alarm.AlarmCode] = alarm;
                    _reported[alarm.AlarmCode] = true;
                }

                if (openAlarms.Count > 0)
                {
                    LogHelper.Info("启动恢复未闭环报警 " + openAlarms.Count + " 条", LogCategory);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取未恢复报警失败", LogCategory);
            }
        }

        /// <summary>当前设备台账 ID（MainForm 未就绪或没有台账时为 0）</summary>
        private int CurrentDeviceId
        {
            get
            {
                MainForm host = FindForm() as MainForm;
                if (host == null || host.CurrentDevice == null) return 0;
                return host.CurrentDevice.Id;
            }
        }

        #endregion

        #region 八、列表刷新

        /// <summary>刷新「当前报警」表格：按等级降序、时间升序排列</summary>
        private void RefreshCurrentGrid()
        {
            if (gridCurrent == null || gridCurrent.IsDisposed) return;
            if (gridCurrent.Columns.Count == 0) return;

            gridCurrent.SuspendLayout();
            try
            {
                gridCurrent.Rows.Clear();

                List<Alarm> list = _activeAlarms.Values
                    .Where(a => a != null)
                    .OrderByDescending(a => a.AlarmLevel)
                    .ThenBy(a => a.AlarmTime)
                    .ToList();

                foreach (Alarm alarm in list)
                {
                    int index = gridCurrent.Rows.Add(
                        alarm.AlarmTime,
                        alarm.AlarmCode,
                        alarm.AlarmName,
                        LevelText(alarm.AlarmLevel),
                        SourceText(alarm.Source),
                        AddressOf(alarm.AlarmCode),
                        DurationOf(alarm),
                        alarm.Description);

                    DataGridViewRow row = gridCurrent.Rows[index];
                    row.Tag = alarm;
                    ApplyLevelStyle(row, alarm.AlarmLevel);
                }
            }
            finally
            {
                gridCurrent.ResumeLayout();
            }
        }

        /// <summary>只刷新「持续(秒)」列，扫描周期内不重建表格（避免闪烁与选中丢失）</summary>
        private void UpdateDurations()
        {
            if (gridCurrent == null || gridCurrent.IsDisposed || gridCurrent.Rows.Count == 0) return;

            foreach (DataGridViewRow row in gridCurrent.Rows)
            {
                Alarm alarm = row.Tag as Alarm;
                if (alarm == null) continue;

                DataGridViewCell cell = row.Cells["cDuration"];
                if (cell != null) cell.Value = DurationOf(alarm);
            }
        }

        /// <summary>刷新「报警历史」表格：先按时间 / 等级 / 状态筛选，再填表</summary>
        private void RefreshHistory()
        {
            if (gridHistory == null || gridHistory.IsDisposed) return;
            if (gridHistory.Columns.Count == 0) return;

            if (!FreeSQLHelper.IsInitialized)
            {
                gridHistory.Rows.Clear();
                return;
            }

            List<Alarm> alarms;
            try
            {
                alarms = FreeSQLHelper.Top<Alarm>(500, null, a => a.AlarmTime, false);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "查询报警历史失败", LogCategory);
                return;
            }

            DateTime? from = GetRangeStart();
            int levelFilter = GetComboLevel();
            int statusFilter = GetComboStatus();

            gridHistory.SuspendLayout();
            try
            {
                gridHistory.Rows.Clear();

                int count = 0;
                foreach (Alarm alarm in alarms)
                {
                    if (alarm == null) continue;

                    if (from.HasValue)
                    {
                        DateTime t = ParseTime(alarm.AlarmTime);
                        if (t != DateTime.MinValue && t < from.Value) continue;
                    }

                    if (levelFilter > 0 && alarm.AlarmLevel != levelFilter) continue;
                    if (statusFilter >= 0 && alarm.Status != statusFilter) continue;

                    int index = gridHistory.Rows.Add(
                        alarm.AlarmTime,
                        string.IsNullOrEmpty(alarm.RecoverTime) ? "—" : alarm.RecoverTime,
                        alarm.AlarmCode,
                        alarm.AlarmName,
                        LevelText(alarm.AlarmLevel),
                        SourceText(alarm.Source),
                        alarm.DurationSec,
                        StatusText(alarm.Status),
                        string.IsNullOrEmpty(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                        string.IsNullOrEmpty(alarm.ConfirmTime) ? "—" : alarm.ConfirmTime,
                        alarm.Description);

                    DataGridViewRow row = gridHistory.Rows[index];
                    row.Tag = alarm;
                    ApplyLevelStyle(row, alarm.AlarmLevel);

                    count++;
                    if (count >= MaxHistoryRows) break;
                }
            }
            finally
            {
                gridHistory.ResumeLayout();
            }
        }

        /// <summary>底部汇总：当前条数、紧急条数、今日条数、读取失败次数、报警点个数</summary>
        /// <param name="force">true = 强制重查今日条数（刚触发/恢复/确认时要立刻准）</param>
        private void RefreshSummary(bool force = false)
        {
            if (lblSummary == null || lblSummary.IsDisposed) return;

            int active = _activeAlarms.Count;
            int emergency = _activeAlarms.Values.Count(a => a.AlarmLevel >= (int)AlarmSeverity.Emergency);

            // 今日累计：只在启动、跨天、或超过 10 秒时查库，避免每个扫描周期一条 SQL
            DateTime now = DateTime.Now;
            if (force || now.Date != _todayCountAt.Date || (now - _todayCountAt).TotalSeconds >= 10)
            {
                try
                {
                    if (FreeSQLHelper.IsInitialized)
                    {
                        string prefix = now.ToString("yyyy-MM-dd");
                        _todayCount = FreeSQLHelper.Count<Alarm>(a => a.AlarmTime.StartsWith(prefix));
                    }
                }
                catch
                {
                    // 统计失败不影响主流程，沿用上次的值
                }

                _todayCountAt = now;
            }

            long today = _todayCount;

            lblSummary.ForeColor = active > 0
                ? (emergency > 0 ? Color.FromArgb(207, 19, 34) : Color.FromArgb(214, 111, 0))
                : Color.FromArgb(48, 49, 51);

            lblSummary.Text = string.Format(
                "当前未恢复 {0} 条（紧急 {1} 条）  ｜  今日累计 {2} 条  ｜  读取失败 {3} 次  ｜  报警点 {4} 个",
                active, emergency, today, _readFailCount, _definitions == null ? 0 : _definitions.Count(d => !d.IsComm));
        }

        /// <summary>把一条提示写到状态条（不覆盖颜色以外的样式）</summary>
        private void SetSummary(string text)
        {
            if (lblSummary == null || lblSummary.IsDisposed) return;
            lblSummary.Text = text;
        }

        /// <summary>PLC 状态标签：颜色 + 采集耗时</summary>
        private void RefreshPlcState(PlcSnapshot snap, bool expectedOnline)
        {
            if (lblPlcState == null || lblPlcState.IsDisposed) return;

            if (snap == null)
            {
                lblPlcState.Text = "PLC：未采集";
                lblPlcState.ForeColor = Color.FromArgb(144, 147, 153);
                return;
            }

            if (snap.Ok)
            {
                lblPlcState.Text = string.Format("PLC：正常  DB{0}  {1}ms", _statusDb, _lastElapsedMs);
                lblPlcState.ForeColor = Color.FromArgb(0, 150, 90);
            }
            else if (!expectedOnline)
            {
                // 停机待机：断开是正常状态，用灰色区别于故障
                lblPlcState.Text = "PLC：待机（未启动生产）";
                lblPlcState.ForeColor = Color.FromArgb(144, 147, 153);
            }
            else
            {
                lblPlcState.Text = "PLC：异常（" + (snap.Error ?? "") + "）";
                lblPlcState.ForeColor = Color.FromArgb(207, 19, 34);
            }

            if (lblLastRefresh != null && !lblLastRefresh.IsDisposed)
            {
                lblLastRefresh.Text = "刷新 " + snap.Time.ToString("HH:mm:ss");
            }
        }

        /// <summary>按报警等级给整行上色：紧急=红、故障=橙、警告=琥珀、提示=蓝</summary>
        private static void ApplyLevelStyle(DataGridViewRow row, int level)
        {
            if (row == null) return;

            Color fore;
            Color back;

            switch (level)
            {
                case (int)AlarmSeverity.Emergency:
                    fore = Color.FromArgb(207, 19, 34);
                    back = Color.FromArgb(255, 235, 238);
                    break;
                case (int)AlarmSeverity.Fault:
                    fore = Color.FromArgb(214, 86, 0);
                    back = Color.FromArgb(255, 244, 232);
                    break;
                case (int)AlarmSeverity.Warning:
                    fore = Color.FromArgb(173, 120, 0);
                    back = Color.FromArgb(255, 250, 230);
                    break;
                default:
                    fore = Color.FromArgb(30, 96, 190);
                    back = Color.FromArgb(240, 246, 255);
                    break;
            }

            row.DefaultCellStyle.ForeColor = fore;
            row.DefaultCellStyle.BackColor = back;
            row.DefaultCellStyle.SelectionForeColor = fore;
            row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 232, 245);
        }

        #endregion

        #region 九、按钮事件

        /// <summary>刷新列表：只查库，不触发 PLC 采集</summary>
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshCurrentGrid();
            RefreshHistory();
            RefreshSummary(true);

            if (chkAuto.Checked) PollOnce();
        }

        /// <summary>确认报警：记录确认人与确认时间；未恢复的报警仍留在「当前报警」里</summary>
        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            Alarm target = GetSelectedAlarm(gridCurrent) ?? GetSelectedAlarm(gridHistory);

            if (target == null)
            {
                SetSummary("请先在列表里选中一条报警，再点「确认报警」");
                return;
            }

            if (target.Status == (int)AlarmStatus.Confirmed)
            {
                SetSummary("该条报警已确认：" + target.AlarmCode + " " + target.AlarmName);
                return;
            }

            // 目前程序还没有登录用户体系，先用 Windows 登录名作为确认人；
            // 后续接入用户表后，把这里换成当前登录用户名即可。
            string user = Environment.UserName;
            if (string.IsNullOrWhiteSpace(user)) user = "operator";

            target.ConfirmUser = Cut(user, 50);
            target.ConfirmTime = DateTime.Now.ToString(TimeFormat);
            target.Status = (int)AlarmStatus.Confirmed;

            try
            {
                if (FreeSQLHelper.IsInitialized && target.Id > 0)
                {
                    FreeSQLHelper.Update<Alarm>(target);
                }
                else
                {
                    LogHelper.Warn("数据库未就绪，确认信息只保留在内存：" + target.AlarmCode, LogCategory);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "确认报警回写失败：" + target.AlarmCode, LogCategory);
            }

            // 仍在报警中的，同步内存里的对象状态（否则恢复时会写成「已恢复」）
            Alarm activeAlarm;
            if (_activeAlarms.TryGetValue(target.AlarmCode, out activeAlarm))
            {
                activeAlarm.Status = target.Status;
                activeAlarm.ConfirmUser = target.ConfirmUser;
                activeAlarm.ConfirmTime = target.ConfirmTime;
            }

            LogHelper.Info(string.Format("报警确认 [{0}] {1}，确认人 {2}", target.AlarmCode, target.AlarmName, target.ConfirmUser),
                LogCategory);

            RefreshCurrentGrid();
            RefreshHistory();
            RefreshSummary(true);

            SetSummary("已确认：" + target.AlarmCode + " " + target.AlarmName + "（" + target.ConfirmUser + "）");
        }

        /// <summary>
        /// 生成预设：按常见焊接机点位生成报警映射表。
        ///   · 没有映射表：直接生成并加载；
        ///   · 已有映射表：「是」备份后覆盖、「否」另存为 AlarmMap.preset.json、「取消」不动。
        /// 预设的 DB 块号取「通讯设置.PLC.DB块号.读状态」，与现场组态保持一致。
        /// </summary>
        private void BtnGeneratePreset_Click(object sender, EventArgs e)
        {
            int statusDb = LoadStatusDbFromConfig();
            AlarmMapConfig preset = BuildDefaultMap(statusDb);

            int bitCount = preset.alarms.Count(a => string.Equals((a.type ?? "").Trim(), "Bool", StringComparison.OrdinalIgnoreCase));
            string presetInfo = string.Format("预设内容：DB{0}，共 {1} 个报警点（{2} 个开关量 + {3} 个模拟量）",
                statusDb, preset.alarms.Count, bitCount, preset.alarms.Count - bitCount);

            try
            {
                // 情况一：还没有映射表，直接生成
                if (!File.Exists(AlarmMapPath))
                {
                    SaveAlarmMap(preset, AlarmMapPath);
                    LogHelper.Info("生成报警映射表预设：" + AlarmMapPath, LogCategory);

                    ReloadAlarmMap();
                    SetSummary("已生成预设映射表：" + AlarmMapFileName + "（" + preset.alarms.Count + " 个报警点，DB" + statusDb + "）");
                    MessageBox.Show("已生成预设映射表：\r\n" + AlarmMapPath + "\r\n\r\n" + presetInfo
                                    + "\r\n\r\n请按现场 PLC 组态核对点位，改完点「重载映射表」即时生效。",
                        "生成预设", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 情况二：已有映射表，先问怎么处理，避免把现场调好的配置误覆盖
                DialogResult choice = MessageBox.Show(
                    "当前已存在报警映射表：\r\n" + AlarmMapPath + "\r\n\r\n" + presetInfo + "\r\n\r\n"
                    + "「是」：备份原文件后覆盖为预设\r\n"
                    + "「否」：另存为 " + PresetFileName + "（当前映射表不动）\r\n"
                    + "「取消」：不做任何改动",
                    "生成预设", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (choice == DialogResult.Cancel) return;

                if (choice == DialogResult.No)
                {
                    SaveAlarmMap(preset, PresetFilePath);
                    LogHelper.Info("报警映射表预设已另存：" + PresetFilePath, LogCategory);

                    SetSummary("预设已另存为 " + PresetFileName + "（当前映射表未改动）");
                    MessageBox.Show("已另存为：\r\n" + PresetFilePath
                                    + "\r\n\r\n确认点位无误后，把它改名为 " + AlarmMapFileName + " 覆盖原文件，再点「重载映射表」即可。",
                        "生成预设", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 是：先备份再覆盖，备份文件名带时间戳，现场可随时回退
                string backupPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "AlarmMap_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak.json");
                File.Copy(AlarmMapPath, backupPath, true);

                SaveAlarmMap(preset, AlarmMapPath);
                LogHelper.Info("报警映射表已按预设重建，原文件备份：" + backupPath, LogCategory);

                ReloadAlarmMap();
                SetSummary("已按预设重建映射表（原文件已备份：" + Path.GetFileName(backupPath) + "）");
                MessageBox.Show("已按预设重建报警映射表。\r\n\r\n" + presetInfo
                                + "\r\n原文件备份：" + backupPath
                                + "\r\n\r\n请按现场 PLC 组态核对点位，改完点「重载映射表」即时生效。",
                    "生成预设", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "生成报警映射表预设失败", LogCategory);
                MessageBox.Show("生成预设失败：" + ex.Message, "生成预设", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>重载映射表：改完 JSON 不用重启程序</summary>
        private void BtnReloadMap_Click(object sender, EventArgs e)
        {
            ReloadAlarmMap(true);
        }

        /// <summary>用记事本打开映射表：没有就先按预设生成一份，现场不用自己找目录</summary>
        private void BtnOpenMap_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(AlarmMapPath))
                {
                    SaveAlarmMap(BuildDefaultMap(LoadStatusDbFromConfig()), AlarmMapPath);
                    ReloadAlarmMap();
                    LogHelper.Info("打开映射表前自动生成预设：" + AlarmMapPath, LogCategory);
                }

                System.Diagnostics.Process.Start("notepad.exe", "\"" + AlarmMapPath + "\"");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "打开报警映射表失败", LogCategory);
                MessageBox.Show("打开映射表失败：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>打开报警日志目录（Logs\Alarm）</summary>
        private void BtnOpenLog_Click(object sender, EventArgs e)
        {
            try
            {
                string root = string.IsNullOrWhiteSpace(LogHelper.BaseLogRoot)
                    ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, MainForm.LogRoot)
                    : LogHelper.BaseLogRoot;

                string dir = Path.Combine(root, LogCategory);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                System.Diagnostics.Process.Start("explorer.exe", "\"" + dir + "\"");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "打开报警日志目录失败", LogCategory);
                MessageBox.Show("打开目录失败：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>双击某一行看完整报警信息（说明列在表格里往往被截断）</summary>
        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridView grid = sender as DataGridView;
            if (grid == null) return;

            Alarm alarm = grid.Rows[e.RowIndex].Tag as Alarm;
            if (alarm == null) return;

            string text = string.Format(
                "报警代码：{0}\r\n报警名称：{1}\r\n等级：{2}    来源：{3}\r\nPLC 地址：{4}\r\n\r\n"
                + "触发时间：{5}\r\n恢复时间：{6}\r\n持续时长：{7} 秒\r\n状态：{8}\r\n\r\n"
                + "确认人：{9}\r\n确认时间：{10}\r\n\r\n说明：\r\n{11}",
                alarm.AlarmCode,
                alarm.AlarmName,
                LevelText(alarm.AlarmLevel),
                SourceText(alarm.Source),
                AddressOf(alarm.AlarmCode),
                alarm.AlarmTime,
                string.IsNullOrEmpty(alarm.RecoverTime) ? "—" : alarm.RecoverTime,
                DurationOf(alarm),
                StatusText(alarm.Status),
                string.IsNullOrEmpty(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                string.IsNullOrEmpty(alarm.ConfirmTime) ? "—" : alarm.ConfirmTime,
                string.IsNullOrEmpty(alarm.Description) ? "—" : alarm.Description);

            MessageBoxIcon icon = alarm.AlarmLevel >= (int)AlarmSeverity.Emergency
                ? MessageBoxIcon.Error
                : (alarm.AlarmLevel >= (int)AlarmSeverity.Fault ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

            MessageBox.Show(text, "报警详情", MessageBoxButtons.OK, icon);
        }

        private static Alarm GetSelectedAlarm(DataGridView grid)
        {
            if (grid == null || grid.IsDisposed) return null;

            DataGridViewRow row = grid.CurrentRow;
            return row == null ? null : row.Tag as Alarm;
        }

        #endregion

        #region 十、工具方法

        /// <summary>时间范围筛选的起点：今日 / 近7天 / 近30天 / 不限（null）</summary>
        private DateTime? GetRangeStart()
        {
            switch (cboRange.SelectedIndex)
            {
                case 0: return DateTime.Today;
                case 1: return DateTime.Today.AddDays(-6);
                case 2: return DateTime.Today.AddDays(-29);
                default: return null;
            }
        }

        /// <summary>等级下拉 → 等级值（0 = 全部）</summary>
        private int GetComboLevel()
        {
            switch (cboLevel.SelectedIndex)
            {
                case 1: return (int)AlarmSeverity.Emergency;
                case 2: return (int)AlarmSeverity.Fault;
                case 3: return (int)AlarmSeverity.Warning;
                case 4: return (int)AlarmSeverity.Info;
                default: return 0;
            }
        }

        /// <summary>状态下拉 → 状态值（-1 = 全部）</summary>
        private int GetComboStatus()
        {
            switch (cboStatus.SelectedIndex)
            {
                case 1: return (int)AlarmStatus.Unrecovered;
                case 2: return (int)AlarmStatus.Recovered;
                case 3: return (int)AlarmStatus.Confirmed;
                default: return -1;
            }
        }

        /// <summary>某个报警代码对应的 PLC 地址（映射表里查不到就返回 —）</summary>
        private string AddressOf(string alarmCode)
        {
            if (string.IsNullOrEmpty(alarmCode) || _definitions == null) return "—";

            foreach (AlarmDefinition def in _definitions)
            {
                if (def != null && string.Equals(def.Code, alarmCode, StringComparison.OrdinalIgnoreCase))
                    return def.AddressText;
            }

            return "—";
        }

        /// <summary>报警持续秒数：未恢复用当前时间算，已恢复用落库时长</summary>
        private static int DurationOf(Alarm alarm)
        {
            if (alarm == null) return 0;
            if (alarm.Status != (int)AlarmStatus.Unrecovered && alarm.DurationSec > 0) return alarm.DurationSec;

            DateTime start = ParseTime(alarm.AlarmTime);
            if (start == DateTime.MinValue) return alarm.DurationSec;

            return (int)Math.Max(0, (DateTime.Now - start).TotalSeconds);
        }

        private static DateTime ParseTime(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return DateTime.MinValue;

            DateTime value;
            return DateTime.TryParse(text, out value) ? value : DateTime.MinValue;
        }

        private static string LevelText(int level)
        {
            switch (level)
            {
                case (int)AlarmSeverity.Emergency: return "紧急停机";
                case (int)AlarmSeverity.Fault: return "故障";
                case (int)AlarmSeverity.Warning: return "警告";
                case (int)AlarmSeverity.Info: return "提示";
                default: return level.ToString();
            }
        }

        private static string SourceText(int source)
        {
            switch (source)
            {
                case (int)AlarmSource.Device: return "设备";
                case (int)AlarmSource.Process: return "工艺";
                case (int)AlarmSource.Communication: return "通讯";
                case (int)AlarmSource.System: return "系统";
                default: return source.ToString();
            }
        }

        private static string StatusText(int status)
        {
            switch (status)
            {
                case (int)AlarmStatus.Unrecovered: return "未恢复";
                case (int)AlarmStatus.Recovered: return "已恢复";
                case (int)AlarmStatus.Confirmed: return "已确认";
                default: return status.ToString();
            }
        }

        /// <summary>按数据库字段长度截断，避免落库时报超长</summary>
        private static string Cut(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length <= maxLength ? text : text.Substring(0, maxLength);
        }

        #endregion
    }
}
