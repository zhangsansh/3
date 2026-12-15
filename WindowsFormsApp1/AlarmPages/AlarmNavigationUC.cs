using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using FreeSql;
using Helper;
using Newtonsoft.Json;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.AlarmPages
{
    /// <summary>
    /// 报警导航（报警导航：按设备部位 / 报警码分类跳转到对应处理说明。页的“报警导航”按钮）：
    /// 左边一棵多级树「设备部位 → 分类 → 报警码」，选中报警码后在右边看现象 / 原因 / 处理步骤，
    /// 以及该报警码的历史记录；顶部「查找」按代码、名称、部位、关键字模糊过滤，等级 / 状态可叠加。
    ///
    /// 数据来自两个地方：
    ///   1. tb_alarm_guide（Entity.AlarmGuide）：处理说明知识库，一个报警码一行，第一次打开本页时
    ///      用 AlarmMap.json 里的报警点自动播种，之后长期留在库里，现场改了说明重载即可生效；
    ///   2. tb_alarm（Entity.Alarm）：真实报警记录，本页可按 AlarmMap.json 读 PLC 的 DB 块，
    ///      报警点置位就写一条未恢复记录、复位回填恢复时间与持续秒数，读完立刻能在这里查到。
    ///
    /// 代码分成两个文件：
    ///   - AlarmNavigationUC.Designer.cs：设计代码，只有控件声明 / 位置 / 属性，可直接用 VS 设计器拖动；
    ///   - 本文件：逻辑代码，构造函数、事件处理、数据查询、校验都写在这里。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class AlarmNavigationUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类：Logs\Alarm\yyyyMMdd.log</summary>
        private const string LogCategory = "Alarm";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "报警导航";

        /// <summary>时间格式，与各表 19 位字符串时间列一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>报警映射表文件名（与 OEE 记录页、报警历史页共用同一份）</summary>
        private const string AlarmMapFileName = "AlarmMap.json";

        /// <summary>单次最多读多少字节，防止 JSON 里写错把 DB 读爆</summary>
        private const int MaxReadBytes = 512;

        /// <summary>右侧历史列表最多取多少条（再往前的用「报警历史」页查）</summary>
        private const int HistoryLimit = 200;

        /// <summary>没归到任何部位时的兜底分组名</summary>
        private const string FallbackPart = "未分类";

        /// <summary>等级 / 状态下拉框的「全部」选项</summary>
        private const int AllLevelIndex = 0;
        private const int AllStatusIndex = 0;

        #endregion

        #region 字段

        /// <summary>全部说明条目（含停用，用于判断哪些报警码已经播种过）</summary>
        private List<AlarmGuide> _allGuides = new List<AlarmGuide>();

        /// <summary>启用中的说明条目（树的来源）</summary>
        private List<AlarmGuide> _guides = new List<AlarmGuide>();

        /// <summary>当前选中（含分组节点）的说明条目；选中分组节点时为 null</summary>
        private AlarmGuide _current;

        /// <summary>当前选中的分组节点（部位 / 分类），刷新后用它恢复树的选中位置</summary>
        private NavGroup _currentGroup;

        /// <summary>当前历史列表数据（与 dgvHistory 行一一对应）</summary>
        private List<Alarm> _history = new List<Alarm>();

        /// <summary>当前未恢复的报警：报警码 → 记录（树上标红点、说明里显示状态）</summary>
        private readonly Dictionary<string, Alarm> _openByCode = new Dictionary<string, Alarm>();

        /// <summary>每个报警码最近一条记录（含已恢复 / 已确认），用来显示状态标记</summary>
        private readonly Dictionary<string, Alarm> _lastByCode = new Dictionary<string, Alarm>();

        /// <summary>报警映射表里解析出来的报警定义（PLC 采集与判定用）</summary>
        private List<AlarmDefinition> _definitions = new List<AlarmDefinition>();

        /// <summary>当前已报警的报警代码（true = 已写过未恢复记录，等恢复）；只在 UI 线程读写</summary>
        private readonly Dictionary<string, bool> _reported = new Dictionary<string, bool>();

        /// <summary>持续型报警的首次出现时间，配合 delaySec 防抖</summary>
        private readonly Dictionary<string, DateTime> _pendingSince = new Dictionary<string, DateTime>();

        /// <summary>地址越界 / 类型不支持这类一次性告警，只记一次日志</summary>
        private readonly HashSet<string> _warnedCodes = new HashSet<string>();

        /// <summary>映射表里配置的 readBytes（0 = 按点位自动算）</summary>
        private int _readBytes;

        /// <summary>树里分组节点的字体（部位 / 分类加粗）</summary>
        private readonly Font _groupFont = new Font("微软雅黑", 9.5F, FontStyle.Bold);

        /// <summary>说明文本里小标题的字体</summary>
        private readonly Font _guideBoldFont = new Font("微软雅黑", 9.5F, FontStyle.Bold);

        /// <summary>首次加载是否完成</summary>
        private bool _initialized;

        /// <summary>是否有一轮 PLC 采集正在跑（防重入）</summary>
        private bool _syncing;

        /// <summary>程序内部改控件时置 true，屏蔽联动刷新</summary>
        private bool _updating;

        #endregion

        #region 内部类型

        /// <summary>树里分组节点的 Tag：部位 + 分类（分类为空表示部位节点）</summary>
        private sealed class NavGroup
        {
            public string Part;
            public string Category;
        }

        /// <summary>报警映射表整体结构（对应 AlarmMap.json）</summary>
        private sealed class AlarmMapConfig
        {
            public string comment = "";
            public int statusDb = 101;
            public int readBytes = 0;
            public int pollMs = 1000;
            public List<AlarmPointConfig> alarms = new List<AlarmPointConfig>();
        }

        /// <summary>单个报警点的配置</summary>
        private sealed class AlarmPointConfig
        {
            public string code = "";
            public string name = "";
            public int level = 2;
            public int source = 1;
            public int db = 0;
            public int startByte = 0;
            public int bit = 0;
            public string type = "Bool";
            public double? upper = null;
            public double? lower = null;
            public string unit = "";
            public int delaySec = 0;
            public string description = "";
            public double scale = 1;
            public double offset = 0;
        }

        /// <summary>运行期的报警定义（地址 / 长度已算好）</summary>
        private sealed class AlarmDefinition
        {
            public string Code = "";
            public string Name = "";
            public int Level = 2;
            public int Source = 1;
            public string DataType = "BOOL";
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

            /// <summary>该点在 DB 里占多少字节</summary>
            public int ByteLength
            {
                get
                {
                    switch ((DataType ?? "").Trim().ToUpperInvariant())
                    {
                        case "INT16": return 2;
                        case "INT32":
                        case "FLOAT": return 4;
                        default: return 1;
                    }
                }
            }

            /// <summary>PLC 地址文本：DB101.DBX0.3 / DB101.DBW2 / DB101.DBD4</summary>
            public string AddressText
            {
                get
                {
                    string type = (DataType ?? "").Trim().ToUpperInvariant();
                    if (type == "BOOL") return "DB" + Db + ".DBX" + StartByte + "." + Bit;
                    if (type == "INT16") return "DB" + Db + ".DBW" + StartByte;

                    return "DB" + Db + ".DBD" + StartByte;
                }
            }
        }

        /// <summary>一轮 PLC 采集结果（后台线程产出，UI 线程消费，不含控件引用）</summary>
        private sealed class PlcSnapshot
        {
            public DateTime Time = DateTime.Now;
            public bool Connected;
            public string Error = "";
            public readonly Dictionary<int, byte[]> Blocks = new Dictionary<int, byte[]>();
        }

        #endregion

        #region 构造与生命周期

        public AlarmNavigationUC()
        {
            InitializeComponent();

            // 标题栏文字已经写在 Designer 里，这里再赋一次值，保证用代码改标题时也一致
            labelTitle.Text = "报警导航";

            treeNav.ShowNodeToolTips = true;

            // 页面销毁时把自建字体释放掉（控件句柄重建时不释放，避免复用页面时字体已失效）
            this.Disposed += AlarmNavigationUC_Disposed;
        }

        private void AlarmNavigationUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                if (_groupFont != null) _groupFont.Dispose();
                if (_guideBoldFont != null) _guideBoldFont.Dispose();
            }
            catch
            {
                // 字体已被别处释放：忽略
            }
        }

        /// <summary>首次显示：建表格列、订阅事件、读映射表与说明库（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            InitCombos();
            InitGrid();
            WireEvents();

            ReloadAll(true);

            _initialized = true;
        }

        /// <summary>每次显示：报警状态可能变了，刷新状态标记与当前条目</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!_initialized) return;

            // 说明库可能被现场改过，报警记录也一直在长：整体重读一遍
            ReloadAll(false);
        }

        #endregion

        #region 界面初始化

        /// <summary>两排筛选下拉：等级（全部 / 提示 / 警告 / 故障 / 紧急停机）与状态</summary>
        private void InitCombos()
        {
            _updating = true;
            try
            {
                cboLevel.Items.Clear();
                cboLevel.Items.Add("全部等级");
                cboLevel.Items.Add("提示");
                cboLevel.Items.Add("警告");
                cboLevel.Items.Add("故障");
                cboLevel.Items.Add("紧急停机");
                cboLevel.SelectedIndex = AllLevelIndex;

                cboStatus.Items.Clear();
                cboStatus.Items.Add("全部状态");
                cboStatus.Items.Add("当前未恢复");
                cboStatus.Items.Add("有历史记录");
                cboStatus.Items.Add("从未发生");
                cboStatus.SelectedIndex = AllStatusIndex;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>历史记录表格的列（不在 Designer 里建，改列只动这一处）</summary>
        private void InitGrid()
        {
            dgvHistory.Columns.Clear();
            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(48, 49, 51);
            dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(213, 232, 255);
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(48, 49, 51);
            dgvHistory.GridColor = Color.FromArgb(230, 233, 238);

            AddColumn("cTime", "报警时间", 140);
            AddColumn("cLevel", "等级", 78);
            AddColumn("cStatus", "状态", 72);
            AddColumn("cDuration", "持续", 70);
            AddColumn("cRecover", "恢复时间", 140);
            AddColumn("cUser", "确认人", 90);
            AddColumnFill("cDesc", "说明");
        }

        private void AddColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.Width = width;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvHistory.Columns.Add(column);
        }

        private void AddColumnFill(string name, string header)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.MinimumWidth = 180;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvHistory.Columns.Add(column);
        }

        /// <summary>事件与提示集中订阅，Designer 里不挂事件，避免和设计器互相覆盖</summary>
        private void WireEvents()
        {
            txtFind.TextChanged += TxtFind_TextChanged;
            txtFind.KeyDown += TxtFind_KeyDown;
            cboLevel.SelectedIndexChanged += Filter_Changed;
            cboStatus.SelectedIndexChanged += Filter_Changed;

            btnExpand.Click += BtnExpand_Click;
            btnCollapse.Click += BtnCollapse_Click;
            btnCopy.Click += BtnCopy_Click;
            btnNote.Click += BtnNote_Click;
            btnReadPlc.Click += BtnReadPlc_Click;
            btnReload.Click += BtnReload_Click;

            treeNav.AfterSelect += TreeNav_AfterSelect;
            dgvHistory.CellFormatting += DgvHistory_CellFormatting;
            dgvHistory.CellDoubleClick += DgvHistory_CellDoubleClick;

            toolTip1.SetToolTip(txtFind, "报警码 / 名称 / 部位 / 分类 / 关键字 / 处理步骤，模糊匹配，边输边过滤");
            toolTip1.SetToolTip(cboLevel, "按报警等级过滤导航树");
            toolTip1.SetToolTip(cboStatus, "按发生情况过滤：当前未恢复 / 有历史记录 / 从未发生");
            toolTip1.SetToolTip(treeNav, "设备部位 → 分类 → 报警码，三级查找；右括号里的数字是本级条目数");
            toolTip1.SetToolTip(btnExpand, "展开全部分类");
            toolTip1.SetToolTip(btnCollapse, "折叠到部位一级");
            toolTip1.SetToolTip(btnCopy, "把当前条目的处理说明复制到剪贴板，便于贴到维修单 / 交接班记录");
            toolTip1.SetToolTip(btnNote, "把右侧历史里选中的那条报警标记为已确认，记录确认人与时间");
            toolTip1.SetToolTip(btnReadPlc, "按 AlarmMap.json 读一轮 PLC 状态 DB：报警点置位写一条未恢复记录，复位自动回填恢复时间");
            toolTip1.SetToolTip(btnReload, "重新读 AlarmMap.json 与 tb_alarm_guide（现场改过说明 / 加了报警点后用）");
            toolTip1.SetToolTip(dgvHistory, "该报警码最近 " + HistoryLimit + " 条记录；选中后可点「确认闭环」");
        }

        #endregion

        #region 数据加载

        /// <summary>报警映射表路径：exe 目录下的 AlarmMap.json</summary>
        private static string AlarmMapPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AlarmMapFileName); }
        }

        /// <summary>整体重载：说明表 → 映射表 → 报警状态 → 树 → 当前条目</summary>
        private void ReloadAll(bool first)
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                treeNav.Nodes.Clear();
                TreeNode tip = new TreeNode("数据库未就绪，请先到「系统设置 → 通讯设置」检查数据库");
                tip.ForeColor = Color.FromArgb(192, 0, 0);
                treeNav.Nodes.Add(tip);
                lblPartInfo.Text = "—";
                lblDetailTitle.Text = "数据库未就绪";
                lblDetailTags.Text = "无法读取报警说明与记录";
                txtGuide.Text = "数据库未初始化，报警导航不可用。\r\n请先在主界面完成数据库初始化（tb_alarm_guide / tb_alarm 都存在同一个库）。";
                dgvHistory.Rows.Clear();
                UpdateSummary();
                return;
            }

            LoadAlarmMap();
            EnsureGuideTable();
            LoadGuides();

            RefreshAlarmState();
            BuildTree(!first);
            UpdateSummary();
        }

        /// <summary>读 AlarmMap.json：只有这里成功，PLC 采集才可用</summary>
        private void LoadAlarmMap()
        {
            if (!File.Exists(AlarmMapPath))
            {
                _definitions = new List<AlarmDefinition>();
                LogHelper.Warn("未找到报警映射表 " + AlarmMapFileName + "，本页只显示已有说明与历史", LogCategory);
                return;
            }

            try
            {
                string json = File.ReadAllText(AlarmMapPath, Encoding.UTF8);
                AlarmMapConfig map = JsonConvert.DeserializeObject<AlarmMapConfig>(json);

                if (map == null || map.alarms == null || map.alarms.Count == 0)
                    throw new Exception("内容为空或缺少 alarms 节点");

                int statusDb = map.statusDb > 0 ? map.statusDb : 101;
                _readBytes = map.readBytes > 0 ? Math.Min(map.readBytes, MaxReadBytes) : 0;

                _definitions = BuildDefinitions(map);

                LogHelper.Info(string.Format("报警映射表已加载：{0} 个报警点，状态块 DB{1}",
                    _definitions.Count, statusDb), LogCategory);
            }
            catch (Exception ex)
            {
                _definitions = new List<AlarmDefinition>();
                LogHelper.Error(ex, "读取报警映射表失败", LogCategory);
                SetStatus("读取 " + AlarmMapFileName + " 失败：" + ex.Message, false);
            }
        }

        /// <summary>JSON 配置 → 运行期定义：补默认值、去重、过滤不支持的类型</summary>
        private List<AlarmDefinition> BuildDefinitions(AlarmMapConfig map)
        {
            List<AlarmDefinition> list = new List<AlarmDefinition>();
            HashSet<string> codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            int defaultDb = map.statusDb > 0 ? map.statusDb : 101;

            foreach (AlarmPointConfig cfg in map.alarms)
            {
                if (cfg == null) continue;
                if (string.IsNullOrWhiteSpace(cfg.code) || string.IsNullOrWhiteSpace(cfg.name)) continue;

                AlarmDefinition def = new AlarmDefinition();
                def.Code = cfg.code.Trim();
                def.Name = cfg.name.Trim();

                if (!codes.Add(def.Code))
                {
                    LogHelper.Warn("报警映射表存在重复代码，已忽略：" + def.Code, LogCategory);
                    continue;
                }

                def.Level = cfg.level < 1 ? 1 : (cfg.level > 4 ? 4 : cfg.level);
                def.Source = cfg.source < 1 ? 1 : (cfg.source > 4 ? 4 : cfg.source);
                def.DataType = string.IsNullOrWhiteSpace(cfg.type) ? "BOOL" : cfg.type.Trim().ToUpperInvariant();
                def.Db = cfg.db > 0 ? cfg.db : defaultDb;
                def.StartByte = cfg.startByte < 0 ? 0 : cfg.startByte;
                def.Bit = cfg.bit < 0 ? 0 : (cfg.bit > 7 ? 7 : cfg.bit);
                def.Upper = cfg.upper;
                def.Lower = cfg.lower;
                def.Scale = Math.Abs(cfg.scale) < 1e-9 ? 1 : cfg.scale;
                def.Offset = cfg.offset;
                def.Unit = cfg.unit ?? string.Empty;
                def.DelaySec = cfg.delaySec <= 0 ? 0 : cfg.delaySec;
                def.Description = cfg.description ?? string.Empty;

                string type = def.DataType;
                if (type != "BOOL" && type != "INT16" && type != "INT32" && type != "FLOAT")
                {
                    LogHelper.Warn("报警点类型不支持，已忽略：" + def.Code + " type=" + def.DataType, LogCategory);
                    continue;
                }

                list.Add(def);
            }

            return list;
        }

        /// <summary>确保说明表存在（新库 / 新版本第一次打开本页时补建，不重建已有表）</summary>
        private void EnsureGuideTable()
        {
            try
            {
                if (FreeSQLHelper.EnsureTable<AlarmGuide>())
                    LogHelper.Info("已补建报警说明表 tb_alarm_guide", LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "补建 tb_alarm_guide 失败", LogCategory);
                SetStatus("补建说明表失败：" + ex.Message, false);
            }
        }

        /// <summary>读说明库，并把 AlarmMap.json 里新增的报警码补种进去</summary>
        private void LoadGuides()
        {
            try
            {
                _allGuides = FreeSQLHelper.GetList<AlarmGuide>(null, g => g.SortNo, true)
                             ?? new List<AlarmGuide>();

                int seeded = SeedMissingGuides();

                if (seeded > 0)
                {
                    _allGuides = FreeSQLHelper.GetList<AlarmGuide>(null, g => g.SortNo, true)
                                 ?? new List<AlarmGuide>();
                }

                _guides = _allGuides.Where(g => g != null && g.Enable).ToList();
            }
            catch (Exception ex)
            {
                _allGuides = new List<AlarmGuide>();
                _guides = new List<AlarmGuide>();
                LogHelper.Error(ex, "读取报警说明失败", LogCategory);
                SetStatus("读取报警说明失败：" + ex.Message, false);
            }
        }

        /// <summary>
        /// 把映射表里还没有说明条目的报警码补进 tb_alarm_guide（只补缺，不动已有内容）。
        /// 返回补了几条。
        /// </summary>
        private int SeedMissingGuides()
        {
            if (_definitions.Count == 0) return 0;

            HashSet<string> have = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (AlarmGuide guide in _allGuides)
            {
                if (guide != null && !string.IsNullOrEmpty(guide.AlarmCode)) have.Add(guide.AlarmCode);
            }

            List<AlarmGuide> add = new List<AlarmGuide>();
            int sort = _allGuides.Count * 10;
            string now = DateTime.Now.ToString(TimeFormat);

            foreach (AlarmDefinition def in _definitions)
            {
                if (have.Contains(def.Code)) continue;

                sort += 10;
                AlarmGuide guide = BuildSeedGuide(def);
                guide.SortNo = sort;
                guide.Enable = true;
                guide.CreateTime = now;
                guide.UpdateTime = now;

                add.Add(guide);
            }

            if (add.Count == 0) return 0;

            try
            {
                FreeSQLHelper.InsertBatch(add);
                LogHelper.Info("已按映射表补种报警说明 " + add.Count + " 条", LogCategory);
                return add.Count;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "补种报警说明失败", LogCategory);
                return 0;
            }
        }

        /// <summary>按报警码生成初始处理说明（部位 / 分类 / 现象 / 原因 / 步骤 / 备件 / 安全）</summary>
        private AlarmGuide BuildSeedGuide(AlarmDefinition def)
        {
            AlarmGuide guide = new AlarmGuide();
            guide.AlarmCode = Cut(def.Code, 50);
            guide.AlarmName = Cut(def.Name, 100);
            guide.AlarmLevel = def.Level;
            guide.Source = def.Source;
            guide.PlcAddress = Cut(BuildAddressText(def), 100);
            guide.Symptom = Cut(def.Description, 500);

            switch (def.Code)
            {
                case "ALM001":
                    Fill(guide, "安全防护", "急停回路",
                        "设备立即停转，主界面 / 指示灯显示急停，PLC 的急停位保持 1",
                        "1) 操作台或机台的急停按钮被按下（人为停机或误触）\r\n" +
                        "2) 急停回路断线、按钮触点氧化或底座松动\r\n" +
                        "3) 安全继电器动作后未复位",
                        "1) 现场确认没有人员处于运动部件行程内\r\n" +
                        "2) 找出处于按下状态的急停按钮，顺时针旋转 / 拔出复位\r\n" +
                        "3) 在安全继电器上按 RESET，确认输出指示灯转绿\r\n" +
                        "4) 主界面确认该报警点回到 0，报警自动置为已恢复\r\n" +
                        "5) 低速空跑一个循环，确认无异常再投入生产",
                        "急停按钮（XB2-BS542）、安全继电器",
                        "复位前必须确认人员已撤离；严禁短接急停回路或压住按钮",
                        "急停 停机 断电 estop 安全");

                    guide.PlcAddress = Cut("DB" + def.Db + ".DBX" + def.StartByte + "." + def.Bit + "（位为 1 报警）", 100);
                    break;

                case "ALM002":
                    Fill(guide, "安全防护", "安全门与光栅",
                        "设备停机，安全门 / 光栅指示灯报警，无法启动自动",
                        "1) 安全门未关到位，门锁未压合\r\n" +
                        "2) 光栅被工件、焊渣飞溅或抹布遮挡\r\n" +
                        "3) 光栅对光偏移、镜面污染\r\n" +
                        "4) 门锁开关触点损坏或线松",
                        "1) 检查安全门是否完全闭合、门锁把手是否到位\r\n" +
                        "2) 清理光栅镜面与门框附近的焊渣、飞溅\r\n" +
                        "3) 观察光栅指示灯：红灯常亮多为遮挡，闪红多为对光偏移\r\n" +
                        "4) 用对光片重新校正光栅，确认绿灯常亮\r\n" +
                        "5) 安全继电器复位后试运行",
                        "安全门锁开关、安全光栅",
                        "禁止用异物压住门锁开关、禁止屏蔽光栅运行",
                        "安全门 光栅 门锁 遮挡 对光");
                    break;

                case "ALM003":
                    Fill(guide, "焊接电源", "主回路",
                        "焊接电源报过流，主回路断路器可能跳闸，焊点发黑、飞溅大",
                        "1) 焊接电流设定过高，或调用了错误的焊接程序\r\n" +
                        "2) 二次电缆 / 焊钳短路、绝缘破损搭铁\r\n" +
                        "3) 电极帽磨损严重，接触面积过小\r\n" +
                        "4) 电源内部功率模块（IGBT）故障",
                        "1) 立即停止焊接，断开焊接电源主开关\r\n" +
                        "2) 检查二次电缆有无破皮、搭铁、与工装短接\r\n" +
                        "3) 检查电极帽直径与端面，磨损超标即修磨或更换\r\n" +
                        "4) 核对程序电流 / 时间与工艺卡是否一致\r\n" +
                        "5) 复电后空焊一次看电流曲线，仍过流则联系电源厂家",
                        "电极帽、二次电缆",
                        "断电后等待 5 分钟让电容放电，再拆焊接电缆",
                        "过流 焊接电源 IGBT 短路 搭铁");
                    break;

                case "ALM004":
                    Fill(guide, "冷却水路", "流量",
                        "流量报警，焊枪 / 电源温度上升，常与水温报警一起出现",
                        "1) 冷却水箱液位低，或循环泵未启动\r\n" +
                        "2) 水管打折、进水过滤器堵塞\r\n" +
                        "3) 流量开关卡滞或接线松动\r\n" +
                        "4) 水冷机本身故障",
                        "1) 查看水箱液位，补冷却液（去离子水 + 防冻液按比例）\r\n" +
                        "2) 确认循环泵运行，水压在 0.2~0.4 MPa\r\n" +
                        "3) 拆洗进水过滤器，理顺水管\r\n" +
                        "4) 用万用表短接流量开关信号，验证回路是否通\r\n" +
                        "5) 恢复后观察 5 分钟流量稳定再开焊",
                        "流量开关、过滤器滤芯、水管快插",
                        "冷却液可能高温，拆水管前先泄压并戴手套",
                        "冷却 水温 流量 水路 水冷");
                    break;

                case "ALM005":
                    Fill(guide, "气路", "保护气",
                        "焊接时出现气孔、电弧不稳，保护气报警",
                        "1) 气瓶压力不足或瓶阀未开\r\n" +
                        "2) 减压阀 / 流量计设定过小\r\n" +
                        "3) 气管漏气、接头松脱\r\n" +
                        "4) 电磁阀不动作",
                        "1) 查气瓶总压，低于 1 MPa 应换瓶\r\n" +
                        "2) 调整减压阀，保护气流量按工艺卡（一般 15~20 L/min）\r\n" +
                        "3) 用肥皂水查气管与接头漏点\r\n" +
                        "4) 手动测试电磁阀动作与出气\r\n" +
                        "5) 试焊观察焊缝表面气孔",
                        "电磁阀、气管快插、减压阀",
                        "氩气 / 混合气会造成缺氧，检漏时保持通风",
                        "保护气 气压 气孔 流量 氩气");
                    break;

                case "ALM006":
                    Fill(guide, "送丝机构", "送丝",
                        "送丝不稳、断弧、焊丝打滑，送丝轮处有异响",
                        "1) 送丝轮压力不足或压轮槽磨损\r\n" +
                        "2) 导电嘴孔径过大 / 堵塞\r\n" +
                        "3) 焊丝盘缠绕、导丝管脏堵\r\n" +
                        "4) 送丝电机或编码器故障",
                        "1) 检查焊丝盘是否顺畅、有无交叉缠绕\r\n" +
                        "2) 调整送丝轮压紧力，检查压轮槽是否磨平\r\n" +
                        "3) 更换导电嘴，从枪端反向吹净导丝管\r\n" +
                        "4) 手动送丝，看电流 / 转速反馈是否稳定\r\n" +
                        "5) 试焊观察电流曲线是否平直",
                        "导电嘴、送丝轮、导丝管",
                        "手动送丝时手指远离送丝轮与焊枪出口",
                        "送丝 导电嘴 焊丝 打滑 断弧");
                    break;

                case "ALM007":
                    Fill(guide, "焊枪与工装", "防撞",
                        "机器人急停，焊枪偏移，防撞开关报警",
                        "1) 焊枪 TCP 偏移或程序点位错误\r\n" +
                        "2) 工件定位不准 / 工装未夹紧\r\n" +
                        "3) 防撞开关被撞后未复位\r\n" +
                        "4) 碰撞导致枪颈变形",
                        "1) 手动低速退出焊枪，避免二次碰撞\r\n" +
                        "2) 检查枪颈、枪体有无变形，防撞开关是否脱开\r\n" +
                        "3) 重新校核 TCP，慢速单步验证接近点\r\n" +
                        "4) 检查工装定位销与夹紧气缸\r\n" +
                        "5) 复位防撞开关后空跑轨迹确认",
                        "枪颈、防撞开关",
                        "必须切到手动 / 低速模式并手持示教器，禁止自动模式下进入围栏",
                        "碰撞 防撞 TCP 焊枪 撞枪");
                    break;

                case "ALM008":
                    Fill(guide, "耗材", "焊丝",
                        "送丝停止，焊丝盘空，可能伴随送丝异常报警",
                        "1) 焊丝盘用完未更换\r\n" +
                        "2) 焊丝直径 / 牌号与程序不匹配\r\n" +
                        "3) 焊丝盘卡盘未锁紧",
                        "1) 停机更换同牌号、同直径焊丝盘\r\n" +
                        "2) 重新穿丝，注意不要划伤导丝管\r\n" +
                        "3) 锁紧卡盘并调整刹车张力\r\n" +
                        "4) 手动送丝到枪口，剪平端面\r\n" +
                        "5) 试焊首件确认焊缝成形",
                        "焊丝盘",
                        "焊丝端头锋利，戴手套操作",
                        "焊丝 用完 换丝 耗材");
                    break;

                case "ALM009":
                    Fill(guide, "气路", "机台气源",
                        "气缸动作缓慢、夹紧不到位，机台气压报警",
                        "1) 车间总气源压力低\r\n" +
                        "2) 三联件滤杯积水、调压阀设定低\r\n" +
                        "3) 气管破口漏气\r\n" +
                        "4) 气动阀卡滞",
                        "1) 查看三联件压力表，正常 0.5~0.6 MPa\r\n" +
                        "2) 排空滤杯积水，清洗或更换滤芯\r\n" +
                        "3) 调整调压阀并锁紧\r\n" +
                        "4) 沿管路查漏并处理\r\n" +
                        "5) 手动动作各气缸，确认到位信号",
                        "三联件滤芯、气管、快插接头",
                        "拆气路前先泄压",
                        "气压 气源 三联件 气缸 夹紧");
                    break;

                case "ALM010":
                    Fill(guide, "伺服与滑台", "驱动",
                        "滑台不动或使能失败，伺服驱动器显示报警码",
                        "1) 伺服未使能，或急停未复位\r\n" +
                        "2) 驱动器报警（过载、编码器线松）\r\n" +
                        "3) 限位 / 原点未回\r\n" +
                        "4) 机械卡滞",
                        "1) 读驱动器面板报警码并查手册\r\n" +
                        "2) 检查动力线 / 编码器线插头是否松动\r\n" +
                        "3) 回原点，确认限位信号正常\r\n" +
                        "4) 断电后手动盘车，确认无机械卡滞\r\n" +
                        "5) 复位驱动器并低速试运行",
                        "编码器线、伺服保险",
                        "盘车前必须断电，防止电机被反电动势拖动",
                        "伺服 滑台 使能 编码器 驱动 限位");
                    break;

                case "ALM011":
                    Fill(guide, "工艺与节拍", "节拍监控",
                        "单件耗时超过标准节拍，OEE 下降，产生一条报警记录",
                        "1) 上料 / 下料等待，人工操作慢\r\n" +
                        "2) 焊接程序空行程多\r\n" +
                        "3) 机器人速度倍率被调低\r\n" +
                        "4) 某工位卡料 / 传感器误判",
                        "1) 在 OEE 记录页看该时段节拍曲线，定位超时工位\r\n" +
                        "2) 检查是否有卡料、缺料、定位传感器误信号\r\n" +
                        "3) 确认机器人 / 焊机倍率与程序版本\r\n" +
                        "4) 优化空行程与等待时间\r\n" +
                        "5) 连续 10 件确认节拍回到标准内",
                        "定位传感器",
                        "优化程序必须在手动模式下修改并单步验证",
                        "节拍 超时 OEE 产能 卡料");
                    break;

                case "ALM012":
                    Fill(guide, "控制与通讯", "焊机通讯",
                        "上位机读不到焊接电流 / 焊机状态，界面显示通讯故障",
                        "1) 网线 / 通讯线松脱或破损\r\n" +
                        "2) 焊机 IP / 端口被改\r\n" +
                        "3) 交换机断电\r\n" +
                        "4) 焊机电源未上电",
                        "1) 检查焊机电源与交换机指示灯\r\n" +
                        "2) 重新插拔通讯线，测线序 / 通断\r\n" +
                        "3) 核对焊机 IP、端口与设置页一致\r\n" +
                        "4) ping 焊机地址，确认网络可达\r\n" +
                        "5) 重启通讯后看实时电流是否刷新",
                        "网线（屏蔽双绞）",
                        "带电插拔通讯线前确认焊机处于停止状态",
                        "通讯 断线 焊机 网络 IP ping");
                    break;

                case "ALM101":
                    Fill(guide, "焊接电源", "电流监控",
                        "电流曲线出现尖峰并超过上限，飞溅大、可能烧穿",
                        "1) 电流设定过高，或调用了错误的程序\r\n" +
                        "2) 电极帽磨损，接触电阻变大\r\n" +
                        "3) 工件间隙大、贴合不良\r\n" +
                        "4) 电源反馈 / 分流器漂移",
                        "1) 核对当前程序与工艺卡的电流设定\r\n" +
                        "2) 修磨或更换电极帽，检查电极压力\r\n" +
                        "3) 检查工件贴合与间隙，必要时增加预压\r\n" +
                        "4) 用钳形电流表比对实际值与反馈值\r\n" +
                        "5) 连续 5 件看电流曲线是否回到上限内",
                        "电极帽、电极臂",
                        "调整电极时必须切断焊接电源",
                        "电流 超上限 飞溅 烧穿 电极");

                    guide.PlcAddress = Cut(string.Format("{0}（上限 {1:0.###}{2}，持续 {3} 秒）",
                        def.AddressText, def.Upper.HasValue ? def.Upper.Value : 0, def.Unit, def.DelaySec), 100);
                    break;

                case "ALM102":
                    Fill(guide, "冷却水路", "温度",
                        "水温报警，焊枪 / 电源发烫，可能降功率保护",
                        "1) 水冷机不制冷，或散热风扇堵转\r\n" +
                        "2) 冷却水流量不足（见冷却水流量报警）\r\n" +
                        "3) 环境温度高、水箱通风差\r\n" +
                        "4) 温度传感器漂移",
                        "1) 查看水冷机面板与风扇是否运转\r\n" +
                        "2) 清理冷凝器翅片与水冷机进风口\r\n" +
                        "3) 确认流量正常、水箱液位足够\r\n" +
                        "4) 用手持温度计比对传感器读数\r\n" +
                        "5) 温度回落到 40 ℃ 以下再开焊",
                        "水冷机滤网、温度传感器",
                        "高温冷却液与散热器禁止徒手触碰",
                        "水温 温度 水冷机 过热");

                    guide.PlcAddress = Cut(string.Format("{0}（上限 {1:0.###}{2}，持续 {3} 秒）",
                        def.AddressText, def.Upper.HasValue ? def.Upper.Value : 0, def.Unit, def.DelaySec), 100);
                    break;

                default:
                    Fill(guide, FallbackPart, string.Empty,
                        string.IsNullOrEmpty(def.Description) ? "PLC 报警点置位" : def.Description,
                        "1) 现场确认设备状态与报警现象\r\n" +
                        "2) 对照 PLC 地址检查对应元件与接线",
                        "1) 确认报警点对应的现场元件动作是否正常\r\n" +
                        "2) 检查接线、气路、水路与传感器\r\n" +
                        "3) 在 PLC 侧复位报警点，确认本页记录自动置为已恢复\r\n" +
                        "4) 处理完成后点「确认闭环」留痕",
                        string.Empty,
                        "处理前确认设备处于安全状态",
                        "报警 " + def.Code);
                    break;
            }

            return guide;
        }

        /// <summary>填充说明条目的分类与正文（只在播种时用，之后以库里的内容为准）</summary>
        private static void Fill(AlarmGuide guide, string part, string category,
            string symptom, string cause, string steps, string spare, string safety, string keywords)
        {
            guide.PartName = Cut(part, 50);
            guide.Category = Cut(category, 50);
            guide.Symptom = Cut(symptom, 500);
            guide.Cause = Cut(cause, 1000);
            guide.Steps = Cut(steps, 2000);
            guide.SparePart = Cut(spare, 200);
            guide.SafetyNote = Cut(safety, 500);
            guide.Keywords = Cut(keywords, 200);
        }

        /// <summary>PLC 地址 + 判定条件，写成一句人能看懂的话</summary>
        private static string BuildAddressText(AlarmDefinition def)
        {
            if (def == null) return string.Empty;

            string text = def.AddressText;

            if (def.DataType == "BOOL") return text + "（位为 1 报警）";

            List<string> parts = new List<string>();
            if (def.Upper.HasValue) parts.Add("上限 " + def.Upper.Value.ToString("0.###") + def.Unit);
            if (def.Lower.HasValue) parts.Add("下限 " + def.Lower.Value.ToString("0.###") + def.Unit);
            if (parts.Count > 0) text += "（" + string.Join("，", parts.ToArray()) + "）";

            return text;
        }

        /// <summary>刷新报警状态字典：未恢复的进 _openByCode，每个码的最近一条进 _lastByCode</summary>
        private void RefreshAlarmState()
        {
            _openByCode.Clear();
            _lastByCode.Clear();

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<Alarm> open = FreeSQLHelper.GetList<Alarm>(
                    a => a.Status == (int)AlarmStatus.Unrecovered, a => a.AlarmTime, false);

                if (open != null)
                {
                    foreach (Alarm alarm in open)
                    {
                        if (alarm == null || string.IsNullOrEmpty(alarm.AlarmCode)) continue;
                        _openByCode[alarm.AlarmCode] = alarm;
                    }
                }

                // 取最近一批记录，每个码只留最新那条，够树上的状态标记用
                List<Alarm> recent = FreeSQLHelper.Top<Alarm>(1000, null, a => a.AlarmTime, false);

                if (recent != null)
                {
                    foreach (Alarm alarm in recent)
                    {
                        if (alarm == null || string.IsNullOrEmpty(alarm.AlarmCode)) continue;
                        if (!_lastByCode.ContainsKey(alarm.AlarmCode))
                            _lastByCode[alarm.AlarmCode] = alarm;
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取报警状态失败", LogCategory);
            }
        }

        #endregion

        #region 导航树

        /// <summary>
        /// 重建导航树：部位（一级）→ 分类（二级）→ 报警码（三级）。
        /// 查找 / 等级 / 状态三个条件同时作用于树，命中数量写在各节点后面的括号里。
        /// </summary>
        private void BuildTree(bool keepSelection)
        {
            string keepCode = keepSelection && _current != null ? _current.AlarmCode : null;

            string find = (txtFind.Text ?? string.Empty).Trim();
            int level = SelectedLevel();
            int status = SelectedStatus();

            List<AlarmGuide> hit = new List<AlarmGuide>();
            foreach (AlarmGuide guide in _guides)
            {
                if (guide == null) continue;
                if (level > 0 && guide.AlarmLevel != level) continue;
                if (!MatchStatus(guide.AlarmCode, status)) continue;
                if (!MatchFind(guide, find)) continue;
                hit.Add(guide);
            }

            treeNav.BeginUpdate();
            try
            {
                treeNav.Nodes.Clear();

                List<string> parts = new List<string>();
                foreach (AlarmGuide guide in hit)
                {
                    string part = PartOf(guide);
                    if (!parts.Contains(part)) parts.Add(part);
                }
                parts.Sort(StringComparer.CurrentCulture);

                foreach (string part in parts)
                {
                    List<AlarmGuide> inPart = hit.Where(g => PartOf(g) == part).ToList();
                    TreeNode partNode = new TreeNode(string.Format("{0}（{1}）", part, inPart.Count));
                    partNode.Tag = new NavGroup { Part = part, Category = string.Empty };
                    partNode.NodeFont = _groupFont;
                    partNode.ForeColor = Color.FromArgb(48, 49, 51);

                    List<string> categories = new List<string>();
                    foreach (AlarmGuide guide in inPart)
                    {
                        string category = CategoryOf(guide);
                        if (category.Length > 0 && !categories.Contains(category)) categories.Add(category);
                    }
                    categories.Sort(StringComparer.CurrentCulture);

                    // 没有分类的直接挂在部位下（建一个「未细分」占位，保持三级手感）
                    List<AlarmGuide> direct = inPart.Where(g => CategoryOf(g).Length == 0).ToList();
                    if (!categories.Contains("一般") && direct.Count > 0) categories.Add("一般");
                    categories.Sort(StringComparer.CurrentCulture);

                    foreach (string category in categories)
                    {
                        List<AlarmGuide> inCategory = inPart
                            .Where(g => (CategoryOf(g).Length == 0 ? "一般" : CategoryOf(g)) == category)
                            .ToList();

                        if (inCategory.Count == 0) continue;

                        TreeNode catNode = new TreeNode(string.Format("{0}（{1}）", category, inCategory.Count));
                        catNode.Tag = new NavGroup { Part = part, Category = category };
                        catNode.NodeFont = _groupFont;
                        catNode.ForeColor = Color.FromArgb(78, 89, 104);

                        foreach (AlarmGuide guide in inCategory.OrderBy(g => g.SortNo))
                        {
                            catNode.Nodes.Add(CreateLeaf(guide));
                        }

                        partNode.Nodes.Add(catNode);
                    }

                    treeNav.Nodes.Add(partNode);
                }

                if (treeNav.Nodes.Count == 0)
                {
                    TreeNode empty = new TreeNode(find.Length > 0 ? "没有匹配的报警码，试试清空查找条件" : "还没有报警说明，点「重载映射表」按 AlarmMap.json 生成");
                    empty.ForeColor = Color.FromArgb(144, 147, 153);
                    treeNav.Nodes.Add(empty);
                }
            }
            finally
            {
                treeNav.EndUpdate();
            }

            if (find.Length > 0) treeNav.ExpandAll();
            else ExpandPartsOnly();

            lblPartInfo.Text = string.Format("共 {0} 个报警码 / {1} 个部位", hit.Count,
                treeNav.Nodes.Count);

            if (keepCode != null && SelectByCode(keepCode)) return;

            if (keepSelection && _currentGroup != null && SelectGroup(_currentGroup)) return;

            // 边输边过滤时只在查到两个字以上才自动跳到第一条，避免每敲一个键都去查数据库
            if (find.Length == 1)
            {
                _current = null;
                ShowEmptyDetail();
                return;
            }

            TreeNode firstLeaf = FindFirstLeaf();
            if (firstLeaf != null)
            {
                treeNav.SelectedNode = firstLeaf;
            }
            else
            {
                _current = null;
                ShowEmptyDetail();
            }
        }

        /// <summary>一个叶节点：报警码 + 名称 + 当前状态标记</summary>
        private TreeNode CreateLeaf(AlarmGuide guide)
        {
            string marker;
            Color color;

            StatusOf(guide.AlarmCode, out marker, out color);

            TreeNode node = new TreeNode(string.Format("{0}  {1}   {2}", guide.AlarmCode, guide.AlarmName, marker));
            node.Tag = guide;
            node.ForeColor = color;
            node.ToolTipText = string.Format("{0} · {1} / {2} · {3}",
                guide.AlarmCode, PartOf(guide), CategoryOf(guide).Length == 0 ? "一般" : CategoryOf(guide), LevelText(guide.AlarmLevel));

            return node;
        }

        /// <summary>查找框匹配：代码 / 名称 / 部位 / 分类 / 关键字 / 现象 / 原因 / 步骤</summary>
        private static bool MatchFind(AlarmGuide guide, string find)
        {
            if (string.IsNullOrEmpty(find)) return true;

            return Contains(guide.AlarmCode, find)
                   || Contains(guide.AlarmName, find)
                   || Contains(guide.PartName, find)
                   || Contains(guide.Category, find)
                   || Contains(guide.Keywords, find)
                   || Contains(guide.Symptom, find)
                   || Contains(guide.Cause, find)
                   || Contains(guide.Steps, find);
        }

        private static bool Contains(string source, string find)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.IndexOf(find, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        /// <summary>状态过滤：0 全部 / 1 当前未恢复 / 2 有历史记录 / 3 从未发生</summary>
        private bool MatchStatus(string code, int status)
        {
            if (status <= AllStatusIndex) return true;

            bool open = _openByCode.ContainsKey(code);
            bool ever = _lastByCode.ContainsKey(code);

            if (status == 1) return open;
            if (status == 2) return open || ever;

            return !open && !ever;
        }

        private static string PartOf(AlarmGuide guide)
        {
            return string.IsNullOrWhiteSpace(guide.PartName) ? FallbackPart : guide.PartName.Trim();
        }

        private static string CategoryOf(AlarmGuide guide)
        {
            return string.IsNullOrWhiteSpace(guide.Category) ? string.Empty : guide.Category.Trim();
        }

        /// <summary>展开部位一级，分类二级收起（条目多时看着不乱）</summary>
        private void ExpandPartsOnly()
        {
            foreach (TreeNode node in treeNav.Nodes)
            {
                node.Expand();
                foreach (TreeNode child in node.Nodes) child.Collapse();
            }
        }

        private TreeNode FindFirstLeaf()
        {
            foreach (TreeNode part in treeNav.Nodes)
            {
                foreach (TreeNode cat in part.Nodes)
                {
                    if (cat.Tag is AlarmGuide) return cat;

                    foreach (TreeNode leaf in cat.Nodes)
                    {
                        if (leaf.Tag is AlarmGuide) return leaf;
                    }
                }
            }

            return null;
        }

        /// <summary>按报警码找节点并选中（刷新后保持用户当前看的条目）</summary>
        private bool SelectByCode(string code)
        {
            if (string.IsNullOrEmpty(code)) return false;

            TreeNode node = FindNode(treeNav.Nodes, code);
            if (node == null) return false;

            treeNav.SelectedNode = node;
            node.EnsureVisible();
            return true;
        }

        private static TreeNode FindNode(TreeNodeCollection nodes, string code)
        {
            foreach (TreeNode node in nodes)
            {
                AlarmGuide guide = node.Tag as AlarmGuide;
                if (guide != null && string.Equals(guide.AlarmCode, code, StringComparison.OrdinalIgnoreCase))
                    return node;

                TreeNode found = FindNode(node.Nodes, code);
                if (found != null) return found;
            }

            return null;
        }

        /// <summary>按部位 / 分类恢复分组节点的选中位置（刷新后不跳回第一条）</summary>
        private bool SelectGroup(NavGroup target)
        {
            TreeNode node = FindGroupNode(treeNav.Nodes, target);
            if (node == null) return false;

            treeNav.SelectedNode = node;
            node.EnsureVisible();
            return true;
        }

        private static TreeNode FindGroupNode(TreeNodeCollection nodes, NavGroup target)
        {
            foreach (TreeNode node in nodes)
            {
                NavGroup group = node.Tag as NavGroup;
                if (group != null &&
                    string.Equals(group.Part, target.Part, StringComparison.CurrentCulture) &&
                    string.Equals(group.Category, target.Category, StringComparison.CurrentCulture))
                    return node;

                TreeNode found = FindGroupNode(node.Nodes, target);
                if (found != null) return found;
            }

            return null;
        }

        /// <summary>选中报警码：右侧显示处理说明 + 该码历史记录</summary>
        private void ShowGuide(AlarmGuide guide)
        {
            _current = guide;
            _currentGroup = null;

            if (guide == null)
            {
                ShowEmptyDetail();
                return;
            }

            string marker;
            Color statusColor;
            StatusOf(guide.AlarmCode, out marker, out statusColor);

            lblDetailTitle.Text = string.Format("{0}  {1}", guide.AlarmCode, guide.AlarmName);
            lblDetailTitle.ForeColor = LevelColor(guide.AlarmLevel);

            lblDetailTags.Text = string.Format("部位：{0} / {1}    ·    等级：{2}    ·    来源：{3}    ·    PLC：{4}    ·    当前：{5}",
                PartOf(guide), CategoryOf(guide).Length == 0 ? "一般" : CategoryOf(guide),
                LevelText(guide.AlarmLevel), SourceText(guide.Source),
                string.IsNullOrEmpty(guide.PlcAddress) ? "—" : guide.PlcAddress,
                marker);
            lblDetailTags.ForeColor = statusColor;

            RenderGuideText(guide);
            LoadHistory(guide.AlarmCode);

            UpdateSummary();
        }

        /// <summary>选中分组节点：把该组下的报警码列成一张清单（分类总览）</summary>
        private void ShowGroup(NavGroup group)
        {
            _current = null;
            _currentGroup = group;

            string part = group.Part;
            string category = group.Category;

            List<AlarmGuide> list = _guides
                .Where(g => PartOf(g) == part)
                .Where(g => category.Length == 0 || (CategoryOf(g).Length == 0 ? "一般" : CategoryOf(g)) == category)
                .OrderBy(g => g.SortNo)
                .ToList();

            lblDetailTitle.Text = category.Length == 0 ? "部位：" + part : "分类：" + part + " / " + category;
            lblDetailTitle.ForeColor = Color.FromArgb(48, 49, 51);

            int openCount = 0;
            foreach (AlarmGuide guide in list)
            {
                if (_openByCode.ContainsKey(guide.AlarmCode)) openCount++;
            }

            lblDetailTags.Text = string.Format("共 {0} 个报警码，其中 {1} 个当前未恢复；点下面的报警码看处理说明",
                list.Count, openCount);
            lblDetailTags.ForeColor = Color.FromArgb(96, 98, 102);

            txtGuide.Clear();

            string head = category.Length == 0 ? "【部位】" : "【分类】";
            AppendRun(head, _guideBoldFont, Color.FromArgb(28, 78, 156));
            AppendRun(category.Length == 0 ? part : part + " / " + category, null, Color.FromArgb(48, 49, 51));
            AppendRun("\r\n\r\n", null, Color.Black);

            foreach (AlarmGuide guide in list)
            {
                string marker;
                Color statusColor;
                StatusOf(guide.AlarmCode, out marker, out statusColor);

                AppendRun("· ", _guideBoldFont, LevelColor(guide.AlarmLevel));
                AppendRun(guide.AlarmCode + "  " + guide.AlarmName, null, Color.FromArgb(48, 49, 51));
                AppendRun("    " + LevelText(guide.AlarmLevel) + "    " + marker + "\r\n", null, statusColor);
            }

            if (list.Count == 0)
                AppendRun("该分类下没有报警码。", null, Color.FromArgb(144, 147, 153));

            dgvHistory.Rows.Clear();
            _history = new List<Alarm>();

            lblHistTip.Text = "选一个报警码即可看它最近 " + HistoryLimit + " 条记录";
            UpdateSummary();
        }

        private void ShowEmptyDetail()
        {
            _currentGroup = null;

            lblDetailTitle.Text = "请在左侧选择报警码";
            lblDetailTitle.ForeColor = Color.FromArgb(48, 49, 51);
            lblDetailTags.Text = "设备部位 → 分类 → 报警码，三级查找；也可以直接在上面输入报警码或现象关键字";
            lblDetailTags.ForeColor = Color.FromArgb(96, 98, 102);

            txtGuide.Clear();
            AppendRun("没有选中的报警码。\r\n\r\n", _guideBoldFont, Color.FromArgb(144, 147, 153));
            AppendRun("1) 在左侧树里逐级展开：设备部位 → 分类 → 报警码；\r\n", null, Color.FromArgb(96, 98, 102));
            AppendRun("2) 或在「查找」框输入报警码、报警名称、部位、现象关键字（如“水温”“气压”）；\r\n", null, Color.FromArgb(96, 98, 102));
            AppendRun("3) 报警发生时可以直接点右上「读PLC并生成」，把 PLC 里置位的报警写成记录，再在右侧「历史记录」里确认闭环。\r\n", null, Color.FromArgb(96, 98, 102));

            dgvHistory.Rows.Clear();
            _history = new List<Alarm>();
        }

        #endregion

        #region 说明文本

        /// <summary>把说明条目渲染成带小标题的富文本（现象 / 原因 / 步骤 / 备件 / 安全 / 历史）</summary>
        private void RenderGuideText(AlarmGuide guide)
        {
            txtGuide.Clear();

            Color titleColor = Color.FromArgb(28, 78, 156);
            Color bodyColor = Color.FromArgb(48, 49, 51);
            Color weakColor = Color.FromArgb(120, 124, 130);

            AppendRun("【报警】", _guideBoldFont, titleColor);
            AppendRun(guide.AlarmCode + "  " + guide.AlarmName + "    ", null, bodyColor);
            AppendRun("(" + LevelText(guide.AlarmLevel) + " / " + SourceText(guide.Source) + ")\r\n", null, LevelColor(guide.AlarmLevel));

            AppendRun("【分类】", _guideBoldFont, titleColor);
            AppendRun(PartOf(guide) + " / " + (CategoryOf(guide).Length == 0 ? "一般" : CategoryOf(guide)) + "\r\n", null, bodyColor);

            AppendRun("【PLC】 ", _guideBoldFont, titleColor);
            AppendRun((string.IsNullOrEmpty(guide.PlcAddress) ? "—" : guide.PlcAddress) + "\r\n", null, bodyColor);

            AppendSection("【现象】", guide.Symptom, titleColor, bodyColor, weakColor, false);
            AppendSection("【可能原因】", guide.Cause, titleColor, bodyColor, weakColor, true);
            AppendSection("【处理步骤】", guide.Steps, titleColor, bodyColor, weakColor, true);

            AppendRun("【涉及备件】", _guideBoldFont, titleColor);
            AppendRun((string.IsNullOrEmpty(guide.SparePart) ? "—" : guide.SparePart) + "\r\n", null, bodyColor);

            if (!string.IsNullOrEmpty(guide.SafetyNote))
            {
                AppendRun("【安全注意】", _guideBoldFont, Color.FromArgb(192, 0, 0));
                AppendRun(guide.SafetyNote + "\r\n", null, Color.FromArgb(192, 0, 0));
            }

            AppendRun("\r\n【历史】", _guideBoldFont, titleColor);

            long total = 0;
            long recent = 0;
            string lastText = "从未发生";

            try
            {
                string code = guide.AlarmCode;
                string from7 = DateTime.Now.AddDays(-7).ToString(TimeFormat);

                total = FreeSQLHelper.Count<Alarm>(a => a.AlarmCode == code);
                recent = FreeSQLHelper.Count<Alarm>(a => a.AlarmCode == code
                                                      && a.AlarmTime.CompareTo(from7) >= 0);

                Alarm last = _lastByCode.ContainsKey(code) ? _lastByCode[code] : null;
                if (last != null)
                {
                    lastText = string.Format("最近一次 {0}，{1}" +
                                             (string.IsNullOrEmpty(last.ConfirmUser) ? string.Empty : "（确认人 " + last.ConfirmUser + "）"),
                        last.AlarmTime, StatusText(last.Status));
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "统计报警次数失败：" + guide.AlarmCode, LogCategory);
            }

            AppendRun(string.Format("累计 {0} 次，近 7 天 {1} 次；{2}\r\n", total, recent, lastText), null, bodyColor);
        }

        /// <summary>渲染一段带编号的正文；numbered=true 时按行加 1) 2) 序号</summary>
        private void AppendSection(string header, string value, Color titleColor, Color bodyColor,
            Color weakColor, bool numbered)
        {
            AppendRun(header, _guideBoldFont, titleColor);

            if (string.IsNullOrWhiteSpace(value))
            {
                AppendRun("—\r\n", null, weakColor);
                return;
            }

            AppendRun("\r\n", null, bodyColor);

            string[] lines = value.Replace("\r\n", "\n").Split('\n');
            int index = 0;

            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;

                index++;

                if (numbered)
                {
                    // 已经有 1) / 1、/ ① 这类序号的就不再补一层
                    bool hasNumber = line.Length > 1 &&
                                     (line[0] == '①' || line[0] == '②' || line[0] == '③' || line[0] == '④' ||
                                      line[0] == '⑤' || char.IsDigit(line[0]));
                    if (!hasNumber) AppendRun("  " + index + ") ", null, titleColor);
                    else AppendRun("  ", null, bodyColor);
                }
                else
                {
                    AppendRun("  ", null, bodyColor);
                }

                AppendRun(line + "\r\n", null, bodyColor);
            }

            AppendRun("\r\n", null, bodyColor);
        }

        /// <summary>往 RichTextBox 末尾追加一段带字体 / 颜色的文字</summary>
        private void AppendRun(string text, Font font, Color color)
        {
            if (string.IsNullOrEmpty(text)) return;

            int start = txtGuide.TextLength;
            txtGuide.AppendText(text);
            txtGuide.Select(start, text.Length);

            if (font != null) txtGuide.SelectionFont = font;
            txtGuide.SelectionColor = color;

            txtGuide.Select(txtGuide.TextLength, 0);
        }

        #endregion

        #region 历史记录

        /// <summary>右侧「历史记录」：该报警码最近 200 条</summary>
        private void LoadHistory(string code)
        {
            dgvHistory.SuspendLayout();
            try
            {
                dgvHistory.Rows.Clear();
                _history = new List<Alarm>();

                if (string.IsNullOrEmpty(code)) return;

                List<Alarm> list = FreeSQLHelper.Top<Alarm>(HistoryLimit,
                    a => a.AlarmCode == code, a => a.AlarmTime, false);

                if (list == null) return;

                _history = list;

                foreach (Alarm alarm in list)
                {
                    int index = dgvHistory.Rows.Add(
                        alarm.AlarmTime,
                        LevelText(alarm.AlarmLevel),
                        StatusText(alarm.Status),
                        alarm.DurationSec > 0 ? alarm.DurationSec + " s" : "—",
                        string.IsNullOrEmpty(alarm.RecoverTime) ? "—" : alarm.RecoverTime,
                        string.IsNullOrEmpty(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                        alarm.Description);

                    dgvHistory.Rows[index].Tag = alarm;

                    if (alarm.Status == (int)AlarmStatus.Unrecovered)
                        dgvHistory.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 240);
                    else if (alarm.Status == (int)AlarmStatus.Confirmed)
                        dgvHistory.Rows[index].DefaultCellStyle.ForeColor = Color.FromArgb(130, 134, 140);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取报警历史失败：" + code, LogCategory);
                SetStatus("读取历史失败：" + ex.Message, false);
            }
            finally
            {
                dgvHistory.ResumeLayout();
            }

            lblHistTip.Text = _history.Count == 0
                ? "该报警码还没有记录；报警发生时可点右上「读PLC并生成」生成记录"
                : string.Format("该报警码最近 {0} 条（最多显示 {1} 条）；选中未闭环记录后点「确认闭环」留痕",
                    _history.Count, HistoryLimit);
        }

        /// <summary>状态列上色：未恢复红、已恢复蓝、已确认灰</summary>
        private void DgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHistory.Rows.Count) return;

            Alarm alarm = dgvHistory.Rows[e.RowIndex].Tag as Alarm;
            if (alarm == null) return;

            if (dgvHistory.Columns[e.ColumnIndex].Name == "cLevel")
            {
                e.CellStyle.ForeColor = LevelColor(alarm.AlarmLevel);
            }
            else if (dgvHistory.Columns[e.ColumnIndex].Name == "cStatus")
            {
                e.CellStyle.ForeColor = StatusColor(alarm.Status);
            }
        }

        /// <summary>双击历史行：把这条记录的关键信息复制到剪贴板，方便贴到维修群</summary>
        private void DgvHistory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHistory.Rows.Count) return;

            Alarm alarm = dgvHistory.Rows[e.RowIndex].Tag as Alarm;
            if (alarm == null) return;

            string text = string.Format("{0} {1}  {2} {3}  {4} 持续 {5}s  {6}",
                alarm.AlarmCode, alarm.AlarmName, alarm.AlarmTime, LevelText(alarm.AlarmLevel),
                StatusText(alarm.Status), alarm.DurationSec,
                string.IsNullOrEmpty(alarm.Description) ? string.Empty : alarm.Description);

            try
            {
                Clipboard.SetText(text);
                SetStatus("已复制该条记录到剪贴板", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "复制报警记录失败", LogCategory);
                SetStatus("复制失败：" + ex.Message, false);
            }
        }

        #endregion

        #region 确认与复制

        /// <summary>确认闭环：把历史列表里选中的那条置为已确认，记确认人与时间</summary>
        private void Acknowledge()
        {
            if (dgvHistory.CurrentRow == null)
            {
                Warn("请先在「历史记录」里选中一条报警记录。");
                return;
            }

            Alarm target = dgvHistory.CurrentRow.Tag as Alarm;
            if (target == null)
            {
                Warn("请选中一条有效的报警记录。");
                return;
            }

            if (target.Status == (int)AlarmStatus.Confirmed)
            {
                SetStatus("这条报警已经是已确认状态，无需重复确认。", true);
                return;
            }

            string user = CurrentUserName();
            string now = DateTime.Now.ToString(TimeFormat);

            string method = "按报警导航处理说明执行：" +
                            (_current != null && _current.AlarmCode == target.AlarmCode
                                ? _current.Steps
                                : string.Empty);
            if (string.IsNullOrWhiteSpace(method)) method = "现场处理后确认闭环";

            int rows;
            try
            {
                int id = target.Id;
                rows = FreeSQLHelper.Update<Alarm>(a => a.Id == id, a => new Alarm
                {
                    Status = (int)AlarmStatus.Confirmed,
                    ConfirmUser = Cut(user, 50),
                    ConfirmTime = now,
                    HandleMethod = Cut(method, 500)
                });
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "确认报警失败：" + target.AlarmCode, LogCategory);
                Error("确认失败：" + ex.Message);
                return;
            }

            if (rows <= 0)
            {
                Warn("确认未命中：记录可能已被删除。");
                return;
            }

            target.Status = (int)AlarmStatus.Confirmed;
            target.ConfirmUser = Cut(user, 50);
            target.ConfirmTime = now;
            target.HandleMethod = Cut(method, 500);

            LogHelper.Info(string.Format("确认报警 [{0}] {1}，确认人 {2}", target.AlarmCode, target.AlarmName, user),
                LogCategory);

            WriteOperateLog("确认闭环", string.Format("报警导航确认报警 {0} {1}", target.AlarmCode, target.AlarmName),
                target.Id, true);

            // 已确认就不再算「当前未恢复」，树上标记跟着变
            if (_openByCode.ContainsKey(target.AlarmCode)) _openByCode.Remove(target.AlarmCode);

            RefreshAlarmState();
            BuildTree(true);
            if (_current != null) ShowGuide(_current);
            else LoadHistory(target.AlarmCode);

            SetStatus(string.Format("已确认 {0}（{1}），确认人 {2}", target.AlarmCode, target.AlarmTime, user), true);
        }

        /// <summary>复制当前说明到剪贴板</summary>
        private void CopyGuide()
        {
            string text = txtGuide.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                Warn("当前没有可复制的说明。");
                return;
            }

            try
            {
                Clipboard.SetText(text);
                SetStatus("处理说明已复制到剪贴板", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "复制处理说明失败", LogCategory);
                SetStatus("复制失败：" + ex.Message, false);
            }
        }

        #endregion

        #region PLC 采集与落库

        /// <summary>读一轮 PLC（按钮触发）：采集在后台线程，判定与写库回 UI 线程</summary>
        private void SyncPlcAlarms()
        {
            if (_syncing) return;

            if (!FreeSQLHelper.IsInitialized)
            {
                Error("数据库未就绪，无法生成报警记录。");
                return;
            }

            if (_definitions.Count == 0)
            {
                Warn("没有可用的报警定义：请确认程序目录下的 " + AlarmMapFileName +
                     "（可在「OEE 记录」页点「生成预设」生成模板），然后点「重载映射表」。");
                return;
            }

            _syncing = true;
            SetStatus("正在按映射表读取 PLC 报警点…", true);

            List<AlarmDefinition> defs = _definitions;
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
                    LogHelper.Error(ex, "PLC 报警采集异常", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _syncing = false;
                    ApplySnapshot(snap, defs);
                });
            });
        }

        /// <summary>按映射表需要的 DB 块整体读一遍</summary>
        private static PlcSnapshot ReadSnapshot(List<AlarmDefinition> defs, int readBytes)
        {
            PlcSnapshot snap = new PlcSnapshot();
            snap.Time = DateTime.Now;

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
                byte[] buffer;

                try
                {
                    buffer = S7PlcHelper.ReadDbBytes(item.Key, 0, item.Value);
                }
                catch (Exception ex)
                {
                    snap.Error = string.Format("读取 DB{0} 异常：{1}", item.Key, ex.Message);
                    break;
                }

                if (buffer == null || buffer.Length < item.Value)
                {
                    snap.Error = string.Format("读取 DB{0} 失败（需要 {1} 字节，实际 {2} 字节）",
                        item.Key, item.Value, buffer == null ? 0 : buffer.Length);
                    break;
                }

                snap.Blocks[item.Key] = buffer;
            }

            return snap;
        }

        /// <summary>每个 DB 块要读多少字节</summary>
        private static Dictionary<int, int> GetNeededBlocks(List<AlarmDefinition> defs, int readBytes)
        {
            Dictionary<int, int> blocks = new Dictionary<int, int>();

            foreach (AlarmDefinition def in defs)
            {
                if (def == null) continue;

                int need = def.StartByte + def.ByteLength;
                if (readBytes > need) need = readBytes;
                if (need > MaxReadBytes) need = MaxReadBytes;
                if (need < 1) need = 1;

                int old;
                if (!blocks.TryGetValue(def.Db, out old) || need > old) blocks[def.Db] = need;
            }

            return blocks;
        }

        /// <summary>用一轮快照判定：置位写一条未恢复记录，复位回填恢复时间 / 持续秒数</summary>
        private void ApplySnapshot(PlcSnapshot snap, List<AlarmDefinition> defs)
        {
            if (snap == null || defs == null) return;

            if (!snap.Connected)
            {
                UpdateSummary();
                Warn("PLC 未连接，无法读取报警点。请先在主界面连接 PLC。");
                return;
            }

            if (!string.IsNullOrEmpty(snap.Error))
            {
                UpdateSummary();
                LogHelper.Warn(snap.Error, LogCategory);
                Warn(snap.Error);
                return;
            }

            DateTime now = snap.Time;
            int created = 0;
            int recovered = 0;
            List<string> issues = new List<string>();

            foreach (AlarmDefinition def in defs)
            {
                if (def == null) continue;

                bool active;
                string valueText;

                if (!TryEvaluate(def, snap, out active, out valueText)) continue;

                bool reported;
                _reported.TryGetValue(def.Code, out reported);

                if (active && !reported)
                {
                    DateTime first;
                    if (!_pendingSince.TryGetValue(def.Code, out first))
                    {
                        first = now;
                        _pendingSince[def.Code] = first;
                    }

                    if ((now - first).TotalSeconds < def.DelaySec) continue;

                    _pendingSince.Remove(def.Code);

                    try
                    {
                        if (TriggerAlarm(def, valueText, now))
                        {
                            _reported[def.Code] = true;
                            created++;
                        }
                    }
                    catch (Exception ex)
                    {
                        issues.Add(def.Code + "：" + ex.Message);
                        LogHelper.Error(ex, "报警落库失败：" + def.Code, LogCategory);
                    }
                }
                else if (!active && reported)
                {
                    _reported[def.Code] = false;
                    _pendingSince.Remove(def.Code);

                    try
                    {
                        if (RecoverAlarm(def.Code, now)) recovered++;
                    }
                    catch (Exception ex)
                    {
                        issues.Add(def.Code + "：" + ex.Message);
                        LogHelper.Error(ex, "报警恢复回写失败：" + def.Code, LogCategory);
                    }
                }
                else if (!active)
                {
                    _pendingSince.Remove(def.Code);
                }
            }

            string summary = string.Format("PLC 采集完成：新增 {0} 条，恢复 {1} 条，失败 {2} 条（{3}）",
                created, recovered, issues.Count, now.ToString("HH:mm:ss"));

            RefreshAlarmState();
            BuildTree(true);

            if (_current != null) ShowGuide(_current);

            UpdateSummary();
            SetStatus(summary, issues.Count == 0);

            if (issues.Count > 0)
            {
                LogHelper.Warn(summary + Environment.NewLine + string.Join(Environment.NewLine, issues.ToArray()),
                    LogCategory);
            }

            MessageBox.Show(this,
                summary + (created == 0 && recovered == 0
                    ? Environment.NewLine + Environment.NewLine + "PLC 里没有报警点变化。"
                    : string.Empty) +
                (issues.Count == 0
                    ? string.Empty
                    : Environment.NewLine + Environment.NewLine + "出错报警点：" + Environment.NewLine +
                      string.Join(Environment.NewLine, issues.ToArray())),
                "读 PLC 并生成报警", MessageBoxButtons.OK,
                issues.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        /// <summary>判断一个点位当前是否处于报警状态；返回 false 表示本轮取不到值，跳过</summary>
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
                byte[] tmp = new byte[]
                {
                    buf[def.StartByte + 3], buf[def.StartByte + 2],
                    buf[def.StartByte + 1], buf[def.StartByte]
                };
                value = BitConverter.ToSingle(tmp, 0) * def.Scale + def.Offset;
            }
            else
            {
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

        /// <summary>地址越界：每个点只记一次日志，返回 false 让调用方跳过本轮判定</summary>
        private bool WarnOutOfRange(AlarmDefinition def)
        {
            if (_warnedCodes.Add(def.Code + ":range"))
            {
                LogHelper.Warn("报警点地址超出读取范围，请检查映射表：" + def.Code + " " + def.AddressText, LogCategory);
            }

            return false;
        }

        /// <summary>触发一条报警：库里已有同码未恢复记录就不再写，返回是否新增了一行</summary>
        private bool TriggerAlarm(AlarmDefinition def, string valueText, DateTime now)
        {
            if (def == null) return false;

            string code = def.Code;

            if (FreeSQLHelper.Exists<Alarm>(a => a.AlarmCode == code
                                                && a.Status == (int)AlarmStatus.Unrecovered))
                return false;

            string description = def.Description;
            if (!string.IsNullOrEmpty(valueText)) description = description + "（" + valueText + "）";

            Alarm alarm = new Alarm();
            alarm.AlarmCode = Cut(def.Code, 50);
            alarm.AlarmName = Cut(def.Name, 100);
            alarm.AlarmLevel = def.Level;
            alarm.Source = def.Source;
            alarm.DeviceId = CurrentDeviceId();
            alarm.StationId = 0;
            alarm.AlarmTime = now.ToString(TimeFormat);
            alarm.RecoverTime = string.Empty;
            alarm.DurationSec = 0;
            alarm.Status = (int)AlarmStatus.Unrecovered;
            alarm.ConfirmUser = string.Empty;
            alarm.ConfirmTime = string.Empty;
            alarm.Description = Cut(description, 500);
            alarm.HandleMethod = string.Empty;
            alarm.CreateTime = alarm.AlarmTime;

            FreeSQLHelper.Insert(alarm);

            LogHelper.Warn(string.Format("触发报警 [{0}] {1}，等级 {2}，地址 {3}，{4}",
                alarm.AlarmCode, alarm.AlarmName, LevelText(alarm.AlarmLevel), def.AddressText, description), LogCategory);

            if (alarm.AlarmLevel >= (int)AlarmSeverity.Emergency)
                LogHelper.Error("出现紧急停机级报警：" + alarm.AlarmCode + " " + alarm.AlarmName, LogCategory);

            return true;
        }

        /// <summary>报警恢复：把该码最近一条未恢复记录改成已恢复，回填恢复时间与持续秒数</summary>
        private bool RecoverAlarm(string code, DateTime now)
        {
            if (string.IsNullOrEmpty(code)) return false;

            List<Alarm> list = FreeSQLHelper.Top<Alarm>(1,
                a => a.AlarmCode == code && a.Status == (int)AlarmStatus.Unrecovered,
                a => a.AlarmTime, false);

            if (list == null || list.Count == 0) return false;

            Alarm target = list[0];

            int duration = 0;
            DateTime start;
            if (DateTime.TryParseExact(target.AlarmTime, TimeFormat, null,
                System.Globalization.DateTimeStyles.None, out start))
            {
                duration = (int)Math.Max(0, (now - start).TotalSeconds);
            }

            int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == target.Id, a => new Alarm
            {
                RecoverTime = now.ToString(TimeFormat),
                DurationSec = duration,
                Status = (int)AlarmStatus.Recovered
            });

            if (rows > 0)
            {
                LogHelper.Info(string.Format("报警恢复 [{0}] {1}，持续 {2} 秒",
                    target.AlarmCode, target.AlarmName, duration), LogCategory);
            }
            else
            {
                LogHelper.Warn("报警恢复回写未命中（记录可能已被删除）：" + target.AlarmCode, LogCategory);
            }

            return rows > 0;
        }

        /// <summary>当前设备台账 Id（MainForm 未就绪时为 0）</summary>
        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;

            return host.CurrentDevice.Id;
        }

        #endregion

        #region 事件处理

        private void TxtFind_TextChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            BuildTree(true);
        }

        private void TxtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;

            TreeNode node = FindFirstLeaf();
            if (node != null) treeNav.SelectedNode = node;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_updating) return;

            BuildTree(true);
        }

        private void BtnExpand_Click(object sender, EventArgs e)
        {
            treeNav.ExpandAll();
        }

        private void BtnCollapse_Click(object sender, EventArgs e)
        {
            foreach (TreeNode node in treeNav.Nodes)
            {
                node.Collapse();
            }

            if (treeNav.Nodes.Count > 0) treeNav.Nodes[0].Expand();
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            CopyGuide();
        }

        private void BtnNote_Click(object sender, EventArgs e)
        {
            Acknowledge();
        }

        private void BtnReadPlc_Click(object sender, EventArgs e)
        {
            SyncPlcAlarms();
        }

        /// <summary>重载映射表与说明库（现场改过 AlarmMap.json 或 tb_alarm_guide 后用）</summary>
        private void BtnReload_Click(object sender, EventArgs e)
        {
            ReloadAll(true);
            SetStatus("已重新加载映射表与说明库", true);
            WriteOperateLog("重载映射表", "重载 AlarmMap.json 与 tb_alarm_guide", 0, true);
        }

        private void TreeNav_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;

            AlarmGuide guide = e.Node.Tag as AlarmGuide;
            if (guide != null)
            {
                ShowGuide(guide);
                return;
            }

            NavGroup group = e.Node.Tag as NavGroup;
            if (group != null)
            {
                ShowGroup(group);
                return;
            }

            ShowEmptyDetail();
        }

        #endregion

        #region 辅助

        /// <summary>最近一次历史列表选中的报警（没选返回 null）</summary>
        private static string CurrentUserName()
        {
            try
            {
                string name = Environment.UserName;
                return string.IsNullOrWhiteSpace(name) ? "unknown" : name;
            }
            catch
            {
                return "unknown";
            }
        }

        /// <summary>底部汇总：说明条目 / 未恢复数 / PLC 状态与报警点数量</summary>
        private void UpdateSummary()
        {
            if (lblSummary == null || lblSummary.IsDisposed) return;

            bool connected = S7PlcHelper.IsConnected();

            lblSummary.Text = string.Format("说明 {0} 条 · 未恢复 {1} 条 · {2} · 报警点 {3} 个",
                _guides.Count, _openByCode.Count,
                connected ? "PLC 在线" : "PLC 离线", _definitions.Count);

            lblSummary.ForeColor = _openByCode.Count > 0
                ? Color.FromArgb(192, 0, 0)
                : (connected ? Color.FromArgb(144, 147, 153) : Color.FromArgb(176, 122, 0));
        }

        private int SelectedLevel()
        {
            return cboLevel.SelectedIndex <= AllLevelIndex ? 0 : cboLevel.SelectedIndex;
        }

        private int SelectedStatus()
        {
            return cboStatus.SelectedIndex <= AllStatusIndex ? 0 : cboStatus.SelectedIndex;
        }

        /// <summary>状态标记文字 + 颜色：未恢复红点、已确认对勾、已恢复空圈、没发生过淡字</summary>
        private void StatusOf(string code, out string marker, out Color color)
        {
            if (_openByCode.ContainsKey(code))
            {
                marker = "● 未恢复";
                color = Color.FromArgb(192, 0, 0);
                return;
            }

            Alarm last;
            if (_lastByCode.TryGetValue(code, out last) && last != null)
            {
                if (last.Status == (int)AlarmStatus.Confirmed)
                {
                    marker = "✓ 已确认";
                    color = Color.FromArgb(130, 134, 140);
                }
                else
                {
                    marker = "○ 已恢复";
                    color = Color.FromArgb(28, 78, 156);
                }

                return;
            }

            marker = "· 未发生";
            color = Color.FromArgb(150, 154, 160);
        }

        private static string LevelText(int level)
        {
            try
            {
                return ((AlarmSeverity)level).ToText();
            }
            catch
            {
                return level.ToString();
            }
        }

        private static string SourceText(int source)
        {
            try
            {
                return ((AlarmSource)source).ToText();
            }
            catch
            {
                return source.ToString();
            }
        }

        private static string StatusText(int status)
        {
            try
            {
                return ((AlarmStatus)status).ToText();
            }
            catch
            {
                return status.ToString();
            }
        }

        private static Color LevelColor(int level)
        {
            switch (level)
            {
                case (int)AlarmSeverity.Info: return Color.FromArgb(28, 78, 156);
                case (int)AlarmSeverity.Warning: return Color.FromArgb(176, 122, 0);
                case (int)AlarmSeverity.Fault: return Color.FromArgb(196, 78, 0);
                case (int)AlarmSeverity.Emergency: return Color.FromArgb(192, 0, 0);
                default: return Color.FromArgb(48, 49, 51);
            }
        }

        private static Color StatusColor(int status)
        {
            switch (status)
            {
                case (int)AlarmStatus.Unrecovered: return Color.FromArgb(192, 0, 0);
                case (int)AlarmStatus.Recovered: return Color.FromArgb(28, 78, 156);
                case (int)AlarmStatus.Confirmed: return Color.FromArgb(130, 134, 140);
                default: return Color.FromArgb(48, 49, 51);
            }
        }

        /// <summary>写一条操作日志（tb_operate_log），异常只记文件日志，不影响主流程</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                OperateLog log = new OperateLog();
                log.UserId = 0;
                log.UserName = Cut(CurrentUserName(), 50);
                log.Module = Cut(ModuleName, 50);
                log.Action = Cut(action, 100);
                log.Content = Cut(content, 500);
                log.TargetId = targetId;
                log.Result = result;
                log.IpAddress = string.Empty;
                log.CreateTime = DateTime.Now.ToString(TimeFormat);

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "写操作日志失败", LogCategory);
            }
        }

        /// <summary>后台线程回到 UI 线程执行（控件已销毁就丢掉）</summary>
        private void SafeInvoke(Action action)
        {
            if (action == null) return;

            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "回到 UI 线程失败（报警导航）", LogCategory);
                }

                return;
            }

            action();
        }

        private void SetStatus(string text, bool ok)
        {
            if (lblState == null || lblState.IsDisposed) return;

            lblState.Text = string.IsNullOrEmpty(text) ? "就绪" : text;
            lblState.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        private static string Cut(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (maxLength <= 0 || value.Length <= maxLength) return value;

            return value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "报警导航", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            MessageBox.Show(this, message, "报警导航", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
