using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.OperationPages
{
    #region 使用说明（本页做什么、怎么接 PLC、怎么改）
    /*
     * 一、页面形态（不用表格）
     *   中间「机构部位」区：一个部位一张卡片（焊枪 X/Z、回转 R、上料/压紧/下料气缸），
     *   卡片上有：部位名称、所属组件、状态灯、实时位置/到位状态、DB 地址，
     *   以及该部位自己的手动按钮：
     *      伺服轴：点动- 点动+ 停止 / 单步- 单步+ 回原点
     *      气  缸：缩回  伸出  停止
     *   点动类按钮是「按住动作、松开即停」，并带 15 秒超时保护（超时自动发停止并记一条失败日志）。
     *
     * 二、右侧互锁区
     *   9 个条件逐条显示（PLC 通讯、状态块可读、手动模式、急停、安全门/光栅、伺服使能、
     *   气压、自动运行、故障停机）。任一条不满足 → 卡片按钮置灰，底部给“禁止手动动作”的具体原因；
     *   点击被拦截的动作会写一条 result=0 的操作日志，便于追溯谁在什么状态下试图动作。
     *
     * 三、PLC 地址约定（与 PLC\DB块地址对照表.md 同一套编号习惯，扩展两块）
     *   DB101（设置页「DB块号.读状态」，默认 101，只读前 4 字节）：
     *     0.0 急停 / 0.1 安全门光栅 / 1.0 气压低 / 1.1 伺服未就绪 / 1.4 运行中 / 1.6 故障停机
     *   DB104 机构状态（只读，一次读 32 字节）：
     *     0.0 手动模式   0.1 伺服使能   0.2 全部回零完成   0.3 气压正常
     *     0.4 安全门关闭 0.5 机构就绪   0.6 面板使能       0.7 急停（冗余）
     *     1.0~1.5  机构 0~5 动作中        2.0~2.5 机构 0~5 回零完成
     *     3.0~3.5  机构 0~5 驱动器报警    4 起：每轴当前位置 Real（DBD4 / DBD8 / … / DBD24）
     *     28.0~28.5 气缸伸出到位          29.0~29.5 气缸缩回到位
     *   DB105 机构手动控制（只写，一次写 16 字节，整块下发避免位冲突）：
     *     0.0~0.5 点动正/伸出   1.0~1.5 点动负/缩回   2.0~2.5 单步正   3.0~3.5 单步负
     *     4.0~4.5 回原点        5.0~5.5 单机构停止    6.0 全部停止  6.1 报警复位
     *     8 起：单步距离 Real（mm）→ DB105.DBD8
     *   两块 DB 都要在 TIA 里设成「非优化访问」，编号改了只改下面两个常量即可。
     *
     * 四、数据链路与落库
     *   1) 采集：Timer(500ms) → Task.Run 读 DB104 + DB101（本页用 _ioLock 串行化读写，
     *      S7.Net 的 Plc 对象不是为并发设计的）→ BeginInvoke 回 UI 刷新卡片与互锁；
     *      读失败自动退避到 2000ms，成功后再回到 500ms，避免现场没组态时刷日志。
     *   2) 报警：按 DB 位判定，置位写 tb_alarm（同码已有未恢复记录则不重复写），
     *      复位自动回填 recover_time / duration_sec / status；连续 3 次读取失败补一条通讯报警。
     *      报警码与 AlarmMap.json 保持一致（ALM001/002/009/010），机构报警用 ALM201~ALM206。
     *   3) 动作留痕：每次点动开始/结束、单步、回原点、停止、复位、互锁拦截都写 tb_operate_log
     *      （module=机构模组操作），并即时插到下方记录列表，不用等下次查询。
     *
     * 五、生命周期
     *   实例由 FormFactory 单例缓存：OnPageLoaded 只做一次（建卡片、建表、补读未恢复报警），
     *   OnPageShown 每次进来刷新；页面切走时停表并主动清一次输出位，避免带着点动信号离开页面。
     */
    #endregion

    /// <summary>
    /// 机构模组操作：按「部位 + 按钮」手动操作机构（点动 / 单步 / 回原点 / 停止），
    /// 互锁不满足时拦截并提示，PLC 状态位变化自动生成 / 恢复 tb_alarm，动作全程写 tb_operate_log。
    ///
    /// 代码分两个文件：
    ///   - MechanismOperationUC.Designer.cs：控件声明与布局（全部基础控件，无自绘容器）；
    ///   - 本文件：卡片生成、互锁判定、PLC 读写、报警与操作日志落库。
    /// </summary>
    public partial class MechanismOperationUC : SubPageBase
    {
        #region 常量

        /// <summary>本地日志分类（Logs\Mechanism\yyyyMMdd.log）</summary>
        private const string LogCategory = "Mechanism";

        /// <summary>操作日志里的业务模块名（tb_operate_log.module）</summary>
        private const string ModuleName = "机构模组操作";

        /// <summary>与项目其它表一致的字符串时间格式</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>机构部位数量（卡片、位定义、控制字节都按这个数循环）</summary>
        private const int ModuleCount = 6;

        /// <summary>机构状态 DB（读）：见文件头注释</summary>
        private const int MechStatusDb = 104;

        /// <summary>机构控制 DB（写）：见文件头注释</summary>
        private const int MechControlDb = 105;

        /// <summary>一次读取的状态字节数：0~31 覆盖标志位、6 个位置、气缸到位</summary>
        private const int StatusReadBytes = 32;

        /// <summary>一次写入的控制字节数：0~7 位区，8~11 单步距离，其余留给 PLC 扩展</summary>
        private const int ControlWriteBytes = 16;

        /// <summary>正常轮询周期</summary>
        private const int PollIntervalMs = 500;

        /// <summary>读取失败后的退避周期（DB 未组态时不要每 0.5 秒刷一条异常日志）</summary>
        private const int PollIntervalFaultMs = 2000;

        /// <summary>脉冲类指令（单步/回原点/停止/复位）的保持时间</summary>
        private const int PulseMs = 200;

        /// <summary>点动最长保持时间（秒）：超过自动发停止，防止按钮卡住/网络断开后一直走</summary>
        private const int MaxJogSeconds = 15;

        /// <summary>记录列表最多保留条数</summary>
        private const int MaxRecordItems = 300;

        /// <summary>
        /// 操作人标识。当前工程未启用登录（AppSession 未编入 csproj），
        /// 手动动作按“操作员”记；接入登录后把这里换成登录用户即可，其余逻辑不用动。
        /// </summary>
        private const string OperatorUser = "operator";

        /// <summary>连续读失败多少次补一条通讯报警（防抖）</summary>
        private const int CommFailAlarmCount = 3;

        // ---------- DB104 状态块偏移 ----------
        private const int StModeFlags = 0;
        private const int StMoving = 1;
        private const int StHomeDone = 2;
        private const int StAxisAlarm = 3;
        private const int StAxisPosition = 4;
        private const int StCylExtend = 28;
        private const int StCylRetract = 29;

        // ---------- DB105 控制块偏移 ----------
        private const int CtlJogPositive = 0;
        private const int CtlJogNegative = 1;
        private const int CtlStepPositive = 2;
        private const int CtlStepNegative = 3;
        private const int CtlHome = 4;
        private const int CtlStop = 5;
        private const int CtlGlobal = 6;
        private const int CtlStepDistance = 8;

        private const byte BitStopAll = 0x01;
        private const byte BitAlarmReset = 0x02;

        #endregion

        #region 配色

        /// <summary>页面统一配色（与报警页、监控页保持一致）</summary>
        private static class Palette
        {
            public static readonly Color Ink = Color.FromArgb(48, 49, 51);
            public static readonly Color Muted = Color.FromArgb(120, 126, 136);
            public static readonly Color Grey = Color.FromArgb(158, 163, 171);
            public static readonly Color Green = Color.FromArgb(22, 163, 74);
            public static readonly Color Red = Color.FromArgb(214, 57, 45);
            public static readonly Color Orange = Color.FromArgb(217, 119, 6);
            public static readonly Color Teal = Color.FromArgb(13, 148, 136);
            public static readonly Color Blue = Color.FromArgb(51, 112, 255);
            public static readonly Color CardAlarm = Color.FromArgb(255, 246, 245);
            public static readonly Color CardMoving = Color.FromArgb(245, 249, 255);
            public static readonly Color CardIdle = Color.White;
        }

        #endregion

        #region 内部类型

        /// <summary>一个机构部位（伺服轴或气缸）的定义 + 最新状态</summary>
        private sealed class MechanismDef
        {
            /// <summary>0~5，同时决定状态位、位置偏移、控制位</summary>
            public int Index;
            public string Name;
            /// <summary>所属组件（用于卡片第二行）</summary>
            public string Part;
            /// <summary>true 伺服轴（有点动/单步/回原点），false 气缸（只有伸出/缩回）</summary>
            public bool IsAxis;
            public string Unit;

            // ---- 实时状态（每轮采集刷新） ----
            public double Position;
            public bool Moving;
            public bool HomeDone;
            public bool Alarm;
            public bool Extended;
            public bool Retracted;

            /// <summary>卡片第三行的地址说明（卡片宽度有限，只给主地址；完整位见按钮提示）</summary>
            public string AddressCaption()
            {
                if (IsAxis)
                    return string.Format("状态 DB{0}.DBD{1} · 控制 DB{2}.DBX0.{3}",
                        MechStatusDb, StAxisPosition + Index * 4, MechControlDb, Index);

                return string.Format("状态 DB{0}.DBX28.{1} · 控制 DB{2}.DBX0.{1}",
                    MechStatusDb, Index, MechControlDb);
            }

            /// <summary>鼠标停在地址行上时的完整位说明</summary>
            public string AddressDetail()
            {
                if (IsAxis)
                {
                    return string.Format(
                        "当前位置：DB{0}.DBD{1}（Real）\r\n"
                        + "动作中：DB{0}.DBX1.{2}　回零完成：DB{0}.DBX2.{2}　报警：DB{0}.DBX3.{2}\r\n"
                        + "点动正：DB{3}.DBX0.{2}　点动负：DB{3}.DBX1.{2}\r\n"
                        + "单步正：DB{3}.DBX2.{2}　单步负：DB{3}.DBX3.{2}\r\n"
                        + "回原点：DB{3}.DBX4.{2}　停止：DB{3}.DBX5.{2}",
                        MechStatusDb, StAxisPosition + Index * 4, Index, MechControlDb);
                }

                return string.Format(
                    "伸出到位：DB{0}.DBX28.{1}　缩回到位：DB{0}.DBX29.{1}\r\n"
                    + "动作中：DB{0}.DBX1.{1}　报警：DB{0}.DBX3.{1}\r\n"
                    + "伸出：DB{2}.DBX0.{1}　缩回：DB{2}.DBX1.{1}　停止：DB{2}.DBX5.{1}",
                    MechStatusDb, Index, MechControlDb);
            }
        }

        /// <summary>
        /// 一张部位卡片：全部用基础控件拼装（Label / Button / Panel），不用表格、不自绘。
        /// </summary>
        private sealed class MechanismCard : Panel
        {
            private static readonly Font NameFont = new Font("微软雅黑", 10F, FontStyle.Bold);
            private static readonly Font SmallFont = new Font("微软雅黑", 8F);
            private static readonly Font StateFont = new Font("微软雅黑", 9F, FontStyle.Bold);
            private static readonly Font DotFont = new Font("微软雅黑", 11F);
            private static readonly Font ValueFont = new Font("微软雅黑", 13F, FontStyle.Bold);
            private static readonly Font ButtonFont = new Font("微软雅黑", 9F, FontStyle.Regular);

            public readonly MechanismDef Def;
            public readonly Label LblName;
            public readonly Label LblPart;
            public readonly Label LblDot;
            public readonly Label LblState;
            public readonly Label LblPosition;
            public readonly Label LblAddress;

            public readonly Button BtnJogNegative;
            public readonly Button BtnJogPositive;
            public readonly Button BtnStop;
            public readonly Button BtnStepNegative;
            public readonly Button BtnStepPositive;
            public readonly Button BtnHome;

            public MechanismCard(MechanismDef def)
            {
                Def = def;

                Size = new Size(268, 162);
                Margin = new Padding(6);
                BackColor = Palette.CardIdle;
                BorderStyle = BorderStyle.FixedSingle;
                Padding = new Padding(0);

                LblName = NewLabel(def.Name, NameFont, Palette.Ink, 10, 8, 178, 22);
                LblPart = NewLabel(def.Part + " · " + (def.IsAxis ? "伺服轴" : "气缸"),
                    SmallFont, Palette.Muted, 10, 28, 180, 16);

                LblDot = NewLabel("●", DotFont, Palette.Grey, 10, 48, 16, 18);
                LblState = NewLabel("等待采集", StateFont, Palette.Grey, 28, 46, 108, 20);
                LblPosition = NewLabel("—", ValueFont, Palette.Ink, 136, 44, 122, 26);
                LblPosition.TextAlign = ContentAlignment.MiddleRight;

                LblAddress = NewLabel(def.AddressCaption(), SmallFont, Palette.Grey, 10, 70, 248, 16);

                if (def.IsAxis)
                {
                    BtnJogNegative = NewButton("点动-", 10, 90, Palette.Teal);
                    BtnJogPositive = NewButton("点动+", 96, 90, Palette.Teal);
                    BtnStop = NewButton("停止", 182, 90, Palette.Red);

                    BtnStepNegative = NewButton("单步-", 10, 122, Palette.Blue);
                    BtnStepPositive = NewButton("单步+", 96, 122, Palette.Blue);
                    BtnHome = NewButton("回原点", 182, 122, Palette.Orange);
                }
                else
                {
                    BtnJogNegative = NewButton("缩回", 10, 90, Palette.Teal);
                    BtnJogPositive = NewButton("伸出", 96, 90, Palette.Teal);
                    BtnStop = NewButton("停止", 182, 90, Palette.Red);

                    Label note = NewLabel("保持式动作：按住伸出 / 缩回，\r\n松开立即停止", SmallFont,
                        Palette.Muted, 10, 120, 248, 34);
                    note.TextAlign = ContentAlignment.MiddleLeft;
                    Controls.Add(note);
                }

                Controls.Add(LblName);
                Controls.Add(LblPart);
                Controls.Add(LblDot);
                Controls.Add(LblState);
                Controls.Add(LblPosition);
                Controls.Add(LblAddress);
                Controls.Add(BtnJogNegative);
                Controls.Add(BtnJogPositive);
                Controls.Add(BtnStop);

                if (def.IsAxis)
                {
                    Controls.Add(BtnStepNegative);
                    Controls.Add(BtnStepPositive);
                    Controls.Add(BtnHome);
                }
            }

            private static Label NewLabel(string text, Font font, Color color, int x, int y, int w, int h)
            {
                Label label = new Label();
                label.AutoEllipsis = true;
                label.Font = font;
                label.ForeColor = color;
                label.Location = new Point(x, y);
                label.Size = new Size(w, h);
                label.Text = text;
                label.TextAlign = ContentAlignment.MiddleLeft;
                return label;
            }

            private static Button NewButton(string text, int x, int y, Color color)
            {
                Button button = new Button();
                button.BackColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 248, 252);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 238, 250);
                button.Font = ButtonFont;
                button.ForeColor = color;
                button.Location = new Point(x, y);
                button.Size = new Size(76, 28);
                button.Text = text;
                button.TabStop = false;
                button.UseVisualStyleBackColor = false;
                return button;
            }
        }

        /// <summary>一条互锁条件（右侧面板一行）</summary>
        private sealed class ConditionRow
        {
            public string Key;
            public string Name;
            public Panel Row;
            public Label LblDot;
            public Label LblName;
            public Label LblState;
            public bool Ok;
            public string Detail;
        }

        /// <summary>一轮采集结果</summary>
        private sealed class PlcState
        {
            public DateTime Time = DateTime.Now;
            public bool Connected;
            public bool ReadOk;
            public string Error = "";
            /// <summary>DB104 机构状态（32 字节）</summary>
            public byte[] Mech;
            /// <summary>DB101 状态（前 4 字节）</summary>
            public byte[] Status;
        }

        /// <summary>报警定义（本页只关心机构与互锁相关位）</summary>
        private sealed class AlarmDef
        {
            public string Code;
            public string Name;
            public int Level;
            public int Source;
            public bool OnMech;
            public int ByteIndex;
            public int BitIndex;
            public int DelaySec;
            public string Address;
            public string Description;

            public AlarmDef(string code, string name, int level, int source, bool onMech,
                int byteIndex, int bitIndex, int delaySec, string address, string description)
            {
                Code = code;
                Name = name;
                Level = level;
                Source = source;
                OnMech = onMech;
                ByteIndex = byteIndex;
                BitIndex = bitIndex;
                DelaySec = delaySec;
                Address = address;
                Description = description;
            }
        }

        /// <summary>记录列表一项（报警或操作留痕）</summary>
        private sealed class RecordItem
        {
            public DateTime Time;
            public string Text;
            public string Detail;
            public Color Color;

            public override string ToString()
            {
                return Time.ToString("MM-dd HH:mm:ss") + "  " + Text;
            }
        }

        #endregion

        #region 字段

        /// <summary>采集定时器（Designer 的 Dispose 里负责停止与释放）</summary>
        private System.Windows.Forms.Timer _pollTimer;

        private RuntimeSettings _settings;

        /// <summary>DB101 号（设置页「通讯设置.PLC.DB块号.读状态」）</summary>
        private int _statusDb = 101;

        /// <summary>是否有一轮采集在跑</summary>
        private bool _polling;

        /// <summary>连续读失败次数（用于通讯报警与轮询退避）</summary>
        private int _failCount;

        /// <summary>最近一次采集结果</summary>
        private PlcState _state = new PlcState();

        /// <summary>最近一次读失败文案（只在变化时打一条日志）</summary>
        private string _lastReadError = "";

        /// <summary>机构定义与卡片</summary>
        private readonly List<MechanismDef> _modules = new List<MechanismDef>();
        private readonly List<MechanismCard> _cards = new List<MechanismCard>();

        /// <summary>互锁条件行</summary>
        private readonly List<ConditionRow> _conditionRows = new List<ConditionRow>();

        /// <summary>全部互锁是否满足</summary>
        private bool _allOk;

        /// <summary>报警定义</summary>
        private readonly List<AlarmDef> _alarmDefs = new List<AlarmDef>();

        /// <summary>已写过未恢复记录的报警码</summary>
        private readonly Dictionary<string, bool> _reported = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        /// <summary>持续型报警首次出现时间（delaySec 防抖）</summary>
        private readonly Dictionary<string, DateTime> _pending = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        // ---------- 控制下发 ----------
        /// <summary>保护点动位与控制镜像的锁（顺序：先 _ctrlLock，再 _ioLock）</summary>
        private readonly object _ctrlLock = new object();

        /// <summary>PLC 读写串行化（S7.Net 的 Plc 不是并发安全的）</summary>
        private readonly object _ioLock = new object();

        private readonly bool[] _jogPositive = new bool[ModuleCount];
        private readonly bool[] _jogNegative = new bool[ModuleCount];
        private readonly DateTime[] _jogStart = new DateTime[ModuleCount];

        /// <summary>单步距离（mm），由 numStepDistance 同步</summary>
        private float _stepMm = 10f;

        /// <summary>控制镜像版本号：后发的指令覆盖先发的，避免异步写乱序</summary>
        private long _writeSeq;
        private long _lastWrittenSeq;

        // ---------- 记录面板 ----------
        private string _lastBlockKey = "";
        private DateTime _lastBlockTime = DateTime.MinValue;

        /// <summary>记录列表自绘用的字体（避免每次重绘都 new Font 造成 GDI 句柄泄漏）</summary>
        private static readonly Font RecordTimeFont = new Font("微软雅黑", 8F);
        private static readonly Font RecordDotFont = new Font("微软雅黑", 9F);

        #endregion

        #region 构造与生命周期

        public MechanismOperationUC()
        {
            InitializeComponent();

            labelTitle.Text = "机构模组操作";

            BuildModules();
            BuildInterlockRows();
            BuildAlarmDefs();
            WireEvents();

            // 单步距离初值以界面为准，避免字段默认值与控件显示不一致
            if (numStepDistance != null) _stepMm = (float)numStepDistance.Value;

            _pollTimer = new System.Windows.Forms.Timer();
            _pollTimer.Interval = PollIntervalMs;
            _pollTimer.Tick += PollTimer_Tick;

            this.Disposed += MechanismOperationUC_Disposed;
        }

        /// <summary>首次显示：读配置、补表、建卡片内容、补读未恢复报警、刷一次记录（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            _settings = TryLoadSettings();
            MainForm host = FindForm() as MainForm;
            if (host != null && host.Settings != null) _settings = host.Settings;

            _statusDb = _settings != null && _settings.DbReadStatus > 0
                ? _settings.DbReadStatus
                : 101;

            EnsureTables();
            LoadReportedFromDb();
            LoadRecords();

            UpdateTopBar();
            UpdateInterlock();
            UpdateCards();

            if (_pollTimer != null && !_pollTimer.Enabled) _pollTimer.Start();
            if (S7PlcHelper.IsConnected()) PollOnce();
        }

        /// <summary>每次显示：恢复轮询并立刻读一轮（页面切回来能看到最新状态）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!IsLoaded) return;

            UpdateTopBar();
            if (_pollTimer != null && !_pollTimer.Enabled) _pollTimer.Start();
            if (S7PlcHelper.IsConnected()) PollOnce();
        }

        /// <summary>
        /// 页面隐藏：停表并清一次输出。
        /// 带着点动信号切走页面是工业现场最危险的情况之一，所以离开时必须主动复位输出位。
        /// </summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible) return;

            try
            {
                if (_pollTimer != null) _pollTimer.Stop();
                StopAllMotion("切换页面，自动清除手动输出", false);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "离开机构操作页时清除输出失败", LogCategory);
            }
        }

        private void MechanismOperationUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                ClearOutputsSilently();
            }
            catch
            {
                // 销毁阶段不再抛异常，避免退出时报错
            }
        }

        /// <summary>
        /// 切换子页面时 FormFactory 只是把本控件从容器里移除 / 再 Dock 回去，
        /// Visible 变化不一定触发，所以父级变化也要接管：离开就停表清输出，回来就恢复采集。
        /// </summary>
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (IsDisposed) return;

            try
            {
                if (Parent == null)
                {
                    if (_pollTimer != null) _pollTimer.Stop();
                    StopAllMotion("页面被切走，自动清除手动输出", false);
                    return;
                }

                if (!IsLoaded) return;

                if (_pollTimer != null && !_pollTimer.Enabled) _pollTimer.Start();
                if (S7PlcHelper.IsConnected()) PollOnce();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "机构操作页父级切换处理失败", LogCategory);
            }
        }

        private RuntimeSettings TryLoadSettings()
        {
            try
            {
                return RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取运行设置失败，按默认值工作：" + ex.Message, LogCategory);
                return new RuntimeSettings();
            }
        }

        /// <summary>事件集中挂载：Designer 里已经挂了刷新/停止/复位与记录自绘，这里只补新增的</summary>
        private void WireEvents()
        {
            if (numStepDistance != null)
                numStepDistance.ValueChanged += NumStepDistance_ValueChanged;

            if (listBoxRecords != null)
                listBoxRecords.DoubleClick += listBoxRecords_DoubleClick;

            if (toolTipMain != null)
            {
                toolTipMain.SetToolTip(buttonRefresh, "立即读一轮 PLC 状态，并重新加载报警 / 操作记录");
                toolTipMain.SetToolTip(buttonStopAll, "清除所有点动位并给 PLC 发一次「全部停止」脉冲（任何状态都可用）");
                toolTipMain.SetToolTip(buttonAlarmReset, "给 PLC 发一次「清除报警」脉冲（DB105.DBX6.1），复位后本页自动回填报警恢复时间");
                toolTipMain.SetToolTip(numStepDistance, "单步动作的距离，随控制块一起下发到 DB105.DBD8");
                toolTipMain.SetToolTip(listBoxRecords, "双击一条记录看完整内容");
            }
        }

        #endregion

        #region 机构与互锁行初始化

        /// <summary>6 个机构部位的定义（改这里就能增删部位，位序按 Index 自动对应 DB）</summary>
        private void BuildModules()
        {
            _modules.Clear();

            _modules.Add(new MechanismDef { Index = 0, Name = "焊枪横移 X 轴", Part = "焊枪组件", IsAxis = true, Unit = " mm" });
            _modules.Add(new MechanismDef { Index = 1, Name = "焊枪升降 Z 轴", Part = "焊枪组件", IsAxis = true, Unit = " mm" });
            _modules.Add(new MechanismDef { Index = 2, Name = "工件旋转 R 轴", Part = "回转工装", IsAxis = true, Unit = " °" });
            _modules.Add(new MechanismDef { Index = 3, Name = "上料气缸", Part = "上料机构", IsAxis = false, Unit = "" });
            _modules.Add(new MechanismDef { Index = 4, Name = "压紧气缸", Part = "工装夹具", IsAxis = false, Unit = "" });
            _modules.Add(new MechanismDef { Index = 5, Name = "下料推料气缸", Part = "下料机构", IsAxis = false, Unit = "" });

            RebuildCards();
        }

        /// <summary>按定义重建卡片（只在首次加载时调用）</summary>
        private void RebuildCards()
        {
            if (flowModules == null) return;

            _cards.Clear();
            while (flowModules.Controls.Count > 0)
            {
                Control old = flowModules.Controls[0];
                flowModules.Controls.RemoveAt(0);
                old.Dispose();
            }

            foreach (MechanismDef def in _modules)
            {
                MechanismCard card = new MechanismCard(def);
                HookCard(card);
                flowModules.Controls.Add(card);
                _cards.Add(card);
            }
        }

        /// <summary>把卡片上的按钮挂到本页处理方法；按钮 Tag 存卡片，消息里就不用再查表</summary>
        private void HookCard(MechanismCard card)
        {
            if (card == null) return;

            card.BtnJogPositive.Tag = card;
            card.BtnJogNegative.Tag = card;
            card.BtnStop.Tag = card;

            card.BtnJogPositive.MouseDown += CardJog_MouseDown;
            card.BtnJogNegative.MouseDown += CardJog_MouseDown;
            card.BtnJogPositive.MouseUp += CardJog_MouseUp;
            card.BtnJogNegative.MouseUp += CardJog_MouseUp;
            card.BtnJogPositive.MouseLeave += CardJog_MouseLeave;
            card.BtnJogNegative.MouseLeave += CardJog_MouseLeave;

            card.BtnStop.Click += CardStop_Click;

            if (card.Def.IsAxis)
            {
                card.BtnStepPositive.Tag = card;
                card.BtnStepNegative.Tag = card;
                card.BtnHome.Tag = card;

                card.BtnStepPositive.Click += CardStep_Click;
                card.BtnStepNegative.Click += CardStep_Click;
                card.BtnHome.Click += CardHome_Click;

                if (toolTipMain != null)
                {
                    toolTipMain.SetToolTip(card.BtnJogPositive, "按住正向点动，松开立即停止（最长 " + MaxJogSeconds + " 秒）");
                    toolTipMain.SetToolTip(card.BtnJogNegative, "按住负向点动，松开立即停止（最长 " + MaxJogSeconds + " 秒）");
                    toolTipMain.SetToolTip(card.BtnStepPositive, "按设定单步距离正向走一步（需已回原点）");
                    toolTipMain.SetToolTip(card.BtnStepNegative, "按设定单步距离负向走一步（需已回原点）");
                    toolTipMain.SetToolTip(card.BtnHome, "执行回原点（机构动作中或报警时禁止）");
                }
            }
            else if (toolTipMain != null)
            {
                toolTipMain.SetToolTip(card.BtnJogPositive, "按住伸出，松开立即停止（最长 " + MaxJogSeconds + " 秒）");
                toolTipMain.SetToolTip(card.BtnJogNegative, "按住缩回，松开立即停止（最长 " + MaxJogSeconds + " 秒）");
            }

            if (toolTipMain != null)
            {
                toolTipMain.SetToolTip(card.BtnStop, "只停止该部位（不受互锁限制）");
                toolTipMain.SetToolTip(card.LblAddress, card.Def.AddressDetail());
            }
        }

        /// <summary>右侧互锁条件行（顺序即检查顺序，界面与日志都用这个顺序）</summary>
        private void BuildInterlockRows()
        {
            if (flowInterlock == null) return;

            _conditionRows.Clear();
            while (flowInterlock.Controls.Count > 0)
            {
                Control old = flowInterlock.Controls[0];
                flowInterlock.Controls.RemoveAt(0);
                old.Dispose();
            }

            AddConditionRow("plc", "PLC 通讯");
            AddConditionRow("status", "状态块可读");
            AddConditionRow("manual", "手动模式");
            AddConditionRow("estop", "急停按钮");
            AddConditionRow("gate", "安全门 / 光栅");
            AddConditionRow("servo", "伺服使能");
            AddConditionRow("air", "主气路气压");
            AddConditionRow("auto", "自动运行");
            AddConditionRow("fault", "故障停机");
        }

        private void AddConditionRow(string key, string name)
        {
            Panel row = new Panel();
            row.BackColor = Color.White;
            row.Margin = new Padding(0, 0, 0, 4);
            row.Size = new Size(270, 34);

            Label dot = new Label();
            dot.Font = new Font("微软雅黑", 11F, FontStyle.Regular);
            dot.ForeColor = Palette.Grey;
            dot.Location = new Point(8, 8);
            dot.Size = new Size(16, 18);
            dot.Text = "●";

            Label caption = new Label();
            caption.Font = new Font("微软雅黑", 9F, FontStyle.Regular);
            caption.ForeColor = Palette.Ink;
            caption.Location = new Point(28, 7);
            caption.Size = new Size(140, 20);
            caption.Text = name;
            caption.TextAlign = ContentAlignment.MiddleLeft;

            Label state = new Label();
            state.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            state.ForeColor = Palette.Grey;
            state.Location = new Point(168, 7);
            state.Size = new Size(94, 20);
            state.Text = "未知";
            state.TextAlign = ContentAlignment.MiddleRight;

            row.Controls.Add(dot);
            row.Controls.Add(caption);
            row.Controls.Add(state);

            flowInterlock.Controls.Add(row);

            ConditionRow item = new ConditionRow();
            item.Key = key;
            item.Name = name;
            item.Row = row;
            item.LblDot = dot;
            item.LblName = caption;
            item.LblState = state;
            item.Ok = false;
            item.Detail = "等待采集";
            _conditionRows.Add(item);
        }

        /// <summary>本页生成 / 恢复的报警定义（机构 + 影响手动的公共互锁位）</summary>
        private void BuildAlarmDefs()
        {
            _alarmDefs.Clear();

            // 与 AlarmMap.json 同一套报警码，报警页 / 历史页看到的是一条线
            _alarmDefs.Add(new AlarmDef("ALM001", "急停按钮按下", (int)AlarmSeverity.Emergency, (int)AlarmSource.Device,
                true, 0, 7, 0, "DB101.DBX0.0 / DB104.DBX0.7", "操作台或机台急停被按下，设备必须立即停止"));
            _alarmDefs.Add(new AlarmDef("ALM002", "安全门 / 光栅触发", (int)AlarmSeverity.Emergency, (int)AlarmSource.Device,
                false, 0, 1, 0, "DB101.DBX0.1", "安全门打开或安全光栅被遮挡"));
            _alarmDefs.Add(new AlarmDef("ALM009", "机台气压不足", (int)AlarmSeverity.Warning, (int)AlarmSource.Process,
                true, 0, 3, 2, "DB101.DBX1.0 / DB104.DBX0.3", "主气路压力低于 0.4MPa，气缸与夹紧不可手动动作"));
            _alarmDefs.Add(new AlarmDef("ALM010", "伺服 / 滑台未就绪", (int)AlarmSeverity.Warning, (int)AlarmSource.Device,
                true, 0, 1, 2, "DB101.DBX1.1 / DB104.DBX0.1", "伺服未使能或驱动器未就绪"));

            for (int i = 0; i < ModuleCount; i++)
            {
                AddAxisAlarmDef(i);
            }
        }

        /// <summary>每个部位的驱动器报警（ALM201~ALM206，对应 DB104.DBX3.0~3.5）</summary>
        private void AddAxisAlarmDef(int index)
        {
            string name = index < _modules.Count ? _modules[index].Name : ("机构" + index);
            _alarmDefs.Add(new AlarmDef(
                string.Format("ALM{0}", 201 + index),
                name + " 驱动器报警",
                (int)AlarmSeverity.Fault,
                (int)AlarmSource.Device,
                true, StAxisAlarm, index, 1,
                string.Format("DB{0}.DBX{1}.{2}", MechStatusDb, StAxisAlarm, index),
                "该机构伺服 / 阀岛报警，需排除后点「报警复位」"));
        }

        #endregion

        #region 采集与状态应用

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            if (!IsLoaded || IsDisposed) return;

            CheckJogWatchdog();
            PollOnce();
        }

        /// <summary>读一轮 PLC：读在后台线程，判定与刷新回 UI 线程</summary>
        private void PollOnce()
        {
            if (_polling || IsDisposed || !IsHandleCreated) return;

            _polling = true;
            int statusDb = _statusDb;

            Task.Run(() =>
            {
                PlcState snap;

                try
                {
                    snap = ReadState(statusDb);
                }
                catch (Exception ex)
                {
                    snap = new PlcState();
                    snap.Connected = S7PlcHelper.IsConnected();
                    snap.Error = "采集异常：" + ex.Message;
                    LogHelper.Error(ex, "机构状态采集异常", LogCategory);
                }

                bool posted = SafeInvoke(() =>
                {
                    _polling = false;
                    ApplyState(snap);
                });

                // 页面已销毁 / 句柄未建好时投递失败，这里必须解锁，否则定时器以后再也不采集
                if (!posted) _polling = false;
            });
        }

        /// <summary>读 DB104 + DB101；两块都读到才算 ReadOk（少一块就无法判定互锁，必须保守处理）</summary>
        private PlcState ReadState(int statusDb)
        {
            PlcState state = new PlcState();
            state.Time = DateTime.Now;
            state.Connected = S7PlcHelper.IsConnected();

            if (!state.Connected)
            {
                state.Error = "PLC 未连接";
                return state;
            }

            // 同一个 Plc 对象上并发读写会串包，本页所有 IO 都走 _ioLock
            lock (_ioLock)
            {
                state.Mech = S7PlcHelper.ReadDbBytes(MechStatusDb, 0, StatusReadBytes);
                state.Status = S7PlcHelper.ReadDbBytes(statusDb, 0, 4);
            }

            if (state.Mech == null)
                state.Error = string.Format("读取机构状态块 DB{0} 失败（确认 PLC 已建立该 DB 且为非优化访问）", MechStatusDb);
            else if (state.Status == null)
                state.Error = string.Format("读取状态块 DB{0} 失败", statusDb);

            state.ReadOk = state.Mech != null && state.Status != null;
            return state;
        }

        /// <summary>把一轮结果落到界面、互锁与报警</summary>
        private void ApplyState(PlcState snapshot)
        {
            if (IsDisposed || snapshot == null) return;

            _state = snapshot;

            if (snapshot.ReadOk)
            {
                if (_failCount > 0)
                    LogHelper.Info("机构状态块恢复读取", LogCategory);
                _failCount = 0;
            }
            else
            {
                _failCount++;

                if (!string.Equals(_lastReadError, snapshot.Error, StringComparison.Ordinal))
                {
                    _lastReadError = snapshot.Error;
                    LogHelper.Warn(snapshot.Error, LogCategory);
                }
            }

            ReadAxisValues(snapshot);

            UpdateTopBar();
            UpdateInterlock();
            UpdateCards();
            SyncAlarms(snapshot);

            // 点动过程中互锁丢失（比如伺服掉使能、急停按下、切到自动），必须立刻停，不能等松开按钮
            if (!_allOk && AnyJogActive())
            {
                StopAllJogs("互锁条件不再满足，已自动停止点动");
            }

            if (_pollTimer != null)
                _pollTimer.Interval = snapshot.ReadOk ? PollIntervalMs : PollIntervalFaultMs;
        }

        /// <summary>把状态字节翻译成各部位的位置 / 动作 / 回零 / 报警 / 到位</summary>
        private void ReadAxisValues(PlcState snapshot)
        {
            foreach (MechanismDef def in _modules)
            {
                if (snapshot == null || !snapshot.ReadOk)
                {
                    def.Moving = false;
                    def.HomeDone = false;
                    def.Alarm = false;
                    def.Extended = false;
                    def.Retracted = false;
                    continue;
                }

                byte[] mech = snapshot.Mech;
                int i = def.Index;

                def.Moving = Bit(mech, StMoving, i);
                def.HomeDone = Bit(mech, StHomeDone, i);
                def.Alarm = Bit(mech, StAxisAlarm, i);

                if (def.IsAxis)
                {
                    def.Position = ReadReal(mech, StAxisPosition + i * 4);
                }
                else
                {
                    def.Extended = Bit(mech, StCylExtend, i);
                    def.Retracted = Bit(mech, StCylRetract, i);
                }
            }
        }

        /// <summary>顶部状态条：PLC / 模式 / 急停 / 伺服 / 气压</summary>
        private void UpdateTopBar()
        {
            bool connected = S7PlcHelper.IsConnected();
            bool readOk = _state != null && _state.ReadOk;

            SetStateLabel(labelPlcState, "PLC", connected ? "已连接" : "未连接",
                connected ? Palette.Green : Palette.Red);

            if (!readOk)
            {
                SetStateLabel(labelWorkMode, "模式", "未知", Palette.Grey);
                SetStateLabel(labelEstopState, "急停", "未知", Palette.Grey);
                SetStateLabel(labelServoState, "伺服", "未知", Palette.Grey);
                SetStateLabel(labelAirState, "气压", "未知", Palette.Grey);
                return;
            }

            bool manual = Bit(_state.Mech, StModeFlags, 0);
            bool estop = Bit(_state.Status, 0, 0) || Bit(_state.Mech, StModeFlags, 7);
            bool servo = Bit(_state.Mech, StModeFlags, 1) && !Bit(_state.Status, 1, 1);
            bool air = Bit(_state.Mech, StModeFlags, 3) && !Bit(_state.Status, 1, 0);

            SetStateLabel(labelWorkMode, "模式", manual ? "手动" : "自动",
                manual ? Palette.Green : Palette.Red);
            SetStateLabel(labelEstopState, "急停", estop ? "按下" : "已释放",
                estop ? Palette.Red : Palette.Green);
            SetStateLabel(labelServoState, "伺服", servo ? "已使能" : "未就绪",
                servo ? Palette.Green : Palette.Red);
            SetStateLabel(labelAirState, "气压", air ? "正常" : "不足",
                air ? Palette.Green : Palette.Red);
        }

        private static void SetStateLabel(Label label, string caption, string text, Color color)
        {
            if (label == null || label.IsDisposed) return;

            label.Text = "● " + caption + "：" + text;
            label.ForeColor = color;
        }

        /// <summary>互锁判定：9 个条件逐条更新，最后给一句结论</summary>
        private void UpdateInterlock()
        {
            if (_conditionRows.Count == 0) return;

            bool connected = S7PlcHelper.IsConnected();
            bool readOk = _state != null && _state.ReadOk;

            bool manual = readOk && Bit(_state.Mech, StModeFlags, 0);
            bool estop = readOk && (Bit(_state.Status, 0, 0) || Bit(_state.Mech, StModeFlags, 7));
            bool gateOpen = readOk && Bit(_state.Status, 0, 1);
            bool servoOk = readOk && Bit(_state.Mech, StModeFlags, 1) && !Bit(_state.Status, 1, 1);
            bool airOk = readOk && Bit(_state.Mech, StModeFlags, 3) && !Bit(_state.Status, 1, 0);
            bool running = readOk && Bit(_state.Status, 1, 4);
            bool faultStop = readOk && Bit(_state.Status, 1, 6);

            SetCondition("plc", connected, connected ? "已连接" : "断线");
            SetCondition("status", readOk, readOk ? "正常" : "读取失败");
            // 没读到数据时一律按“未知/不满足”显示，不能把“没数据”当成“正常”
            SetCondition("manual", readOk && manual, readOk ? (manual ? "手动" : "需切手动") : "状态未知");
            SetCondition("estop", readOk && !estop, readOk ? (estop ? "已按下" : "已释放") : "状态未知");
            SetCondition("gate", readOk && !gateOpen, readOk ? (gateOpen ? "已触发" : "关闭") : "状态未知");
            SetCondition("servo", readOk && servoOk, readOk ? (servoOk ? "已使能" : "未就绪") : "状态未知");
            SetCondition("air", readOk && airOk, readOk ? (airOk ? "正常" : "不足") : "状态未知");
            SetCondition("auto", readOk && !running, readOk ? (running ? "运行中" : "已停止") : "状态未知");
            SetCondition("fault", readOk && !faultStop, readOk ? (faultStop ? "故障停机" : "无") : "状态未知");

            bool allOk = true;
            ConditionRow firstBad = null;

            foreach (ConditionRow row in _conditionRows)
            {
                if (row.Ok) continue;
                allOk = false;
                if (firstBad == null) firstBad = row;
            }

            _allOk = allOk;

            if (_cards.Count > 0) UpdateCards();

            if (labelInterlockTip == null || labelInterlockTip.IsDisposed) return;

            if (allOk)
            {
                labelInterlockTip.Text = "互锁全部满足，允许手动动作。\r\n点动为“按住动作、松开即停”，超时 " + MaxJogSeconds + " 秒自动停止。";
                labelInterlockTip.BackColor = Color.FromArgb(240, 250, 244);
                labelInterlockTip.ForeColor = Palette.Green;
            }
            else
            {
                labelInterlockTip.Text = "禁止手动动作：" + firstBad.Name + "（" + firstBad.Detail + "）";
                labelInterlockTip.BackColor = Color.FromArgb(255, 245, 244);
                labelInterlockTip.ForeColor = Palette.Red;
            }
        }

        private void SetCondition(string key, bool ok, string detail)
        {
            foreach (ConditionRow row in _conditionRows)
            {
                if (!string.Equals(row.Key, key, StringComparison.Ordinal)) continue;

                row.Ok = ok;
                row.Detail = detail;
                row.LblDot.ForeColor = ok ? Palette.Green : Palette.Red;
                row.LblState.Text = ok ? "正常" : detail;
                row.LblState.ForeColor = ok ? Palette.Green : Palette.Red;
                row.Row.BackColor = ok ? Color.White : Color.FromArgb(255, 246, 245);
                return;
            }
        }

        #endregion

        #region 卡片刷新

        /// <summary>按最新状态刷新 6 张卡片（颜色、位置、按钮可用性、拦截原因）</summary>
        private void UpdateCards()
        {
            bool connected = S7PlcHelper.IsConnected();
            bool readOk = _state != null && _state.ReadOk;

            foreach (MechanismCard card in _cards)
            {
                if (card == null || card.IsDisposed) continue;

                MechanismDef def = card.Def;

                // ---------- 状态灯与文字 ----------
                Color dotColor = Palette.Grey;
                string stateText = "等待采集";
                Color stateColor = Palette.Grey;
                Color backColor = Palette.CardIdle;

                if (!connected || !readOk)
                {
                    stateText = connected ? "状态读取失败" : "PLC 未连接";
                }
                else if (def.Alarm)
                {
                    dotColor = Palette.Red;
                    stateText = "驱动器报警";
                    stateColor = Palette.Red;
                    backColor = Palette.CardAlarm;
                }
                else if (def.Moving)
                {
                    dotColor = Palette.Blue;
                    stateText = def.IsAxis ? "动作中…" : "气缸动作中…";
                    stateColor = Palette.Blue;
                    backColor = Palette.CardMoving;
                }
                else if (def.IsAxis)
                {
                    dotColor = def.HomeDone ? Palette.Green : Palette.Orange;
                    stateText = def.HomeDone ? "已回零 · 待机" : "未回零 · 待机";
                    stateColor = def.HomeDone ? Palette.Green : Palette.Orange;
                }
                else
                {
                    if (def.Extended)
                    {
                        dotColor = Palette.Green;
                        stateText = "伸出到位";
                        stateColor = Palette.Green;
                    }
                    else if (def.Retracted)
                    {
                        dotColor = Palette.Teal;
                        stateText = "缩回到位";
                        stateColor = Palette.Teal;
                    }
                    else
                    {
                        stateText = "中间位 / 无信号";
                        stateColor = Palette.Muted;
                    }
                }

                card.LblDot.ForeColor = dotColor;
                card.LblState.Text = stateText;
                card.LblState.ForeColor = stateColor;
                card.BackColor = backColor;

                // ---------- 位置 / 到位 ----------
                if (!readOk)
                {
                    card.LblPosition.Text = "—";
                    card.LblPosition.ForeColor = Palette.Grey;
                }
                else if (def.IsAxis)
                {
                    card.LblPosition.Text = def.Position.ToString("0.00") + def.Unit;
                    card.LblPosition.ForeColor = def.Alarm ? Palette.Red : Palette.Ink;
                }
                else
                {
                    card.LblPosition.Text = def.Extended ? "伸出" : (def.Retracted ? "缩回" : "—");
                    card.LblPosition.ForeColor = def.Extended || def.Retracted ? Palette.Ink : Palette.Grey;
                }

                // ---------- 按钮可用性 ----------
                bool baseOk = connected && readOk;
                bool canMove = baseOk && _allOk && !def.Alarm && !def.Moving;
                bool jogging = IsJogActive(def.Index);

                card.BtnStop.Enabled = baseOk;

                // 正在点动的按钮不能置灰：置灰会收不到 MouseUp，点动信号就会一直保持
                card.BtnJogPositive.Enabled = canMove || jogging;
                card.BtnJogNegative.Enabled = canMove || jogging;

                if (def.IsAxis)
                {
                    card.BtnStepPositive.Enabled = canMove && def.HomeDone;
                    card.BtnStepNegative.Enabled = canMove && def.HomeDone;
                    card.BtnHome.Enabled = canMove;
                }

                // ---------- 第三行：地址 或 当前不能动的原因 ----------
                string hint = BuildCardHint(def, connected, readOk);
                if (string.IsNullOrEmpty(hint))
                {
                    card.LblAddress.Text = def.AddressCaption();
                    card.LblAddress.ForeColor = Palette.Grey;
                }
                else
                {
                    card.LblAddress.Text = "⚠ " + hint;
                    card.LblAddress.ForeColor = Palette.Red;
                }
            }
        }

        /// <summary>卡片第三行提示：把“为什么按钮是灰的”直接写在卡片上，不用再去右侧找</summary>
        private string BuildCardHint(MechanismDef def, bool connected, bool readOk)
        {
            // 断线 / 读取失败、报警、动作中三种情况，状态灯那一行已经说清楚了，这里不再重复
            if (!connected || !readOk) return string.Empty;
            if (def.Alarm || def.Moving) return string.Empty;

            if (!_allOk)
            {
                foreach (ConditionRow row in _conditionRows)
                {
                    if (!row.Ok) return "互锁未满足：" + row.Name;
                }
            }

            if (def.IsAxis && !def.HomeDone) return "未回零：单步不可用，可点动或回原点";
            return string.Empty;
        }

        #endregion

        #region 手动动作（点动 / 单步 / 回原点 / 停止 / 复位）

        private void CardJog_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            Button button = sender as Button;
            MechanismCard card = button == null ? null : button.Tag as MechanismCard;
            if (card == null) return;

            bool positive = ReferenceEquals(button, card.BtnJogPositive);
            StartJog(card.Def, positive);
        }

        private void CardJog_MouseUp(object sender, MouseEventArgs e)
        {
            Button button = sender as Button;
            MechanismCard card = button == null ? null : button.Tag as MechanismCard;
            if (card == null) return;

            StopJog(card.Def, false);
        }

        /// <summary>鼠标移出按钮（按住拖出、窗口失焦）同样视为松开，避免点动信号一直保持</summary>
        private void CardJog_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            MechanismCard card = button == null ? null : button.Tag as MechanismCard;
            if (card == null) return;

            StopJog(card.Def, false);
        }

        private void CardStop_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            MechanismCard card = button == null ? null : button.Tag as MechanismCard;
            if (card == null) return;

            StopJog(card.Def, false);
            SendPulse(CtlStop, (byte)(1 << card.Def.Index));
            WriteOperateLog("单机构停止", card.Def.Name + " 停止指令（DB105.DBX5." + card.Def.Index + "）", true);
            UpdateCards();
        }

        private void CardStep_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            MechanismCard card = button == null ? null : button.Tag as MechanismCard;
            if (card == null || !card.Def.IsAxis) return;

            bool positive = ReferenceEquals(button, card.BtnStepPositive);
            string reason;

            if (!EnsureReady(card.Def, "单步", out reason))
            {
                Block(card.Def, positive ? "单步+" : "单步-", reason);
                return;
            }

            int byteIndex = positive ? CtlStepPositive : CtlStepNegative;
            SendPulse(byteIndex, (byte)(1 << card.Def.Index));

            WriteOperateLog("单步",
                string.Format("{0} {1} 单步 {2:0.0}{3}（DB105.DBX{4}.{5}）",
                    card.Def.Name, positive ? "正向" : "负向", _stepMm, card.Def.Unit, byteIndex, card.Def.Index),
                true);

            UpdateCards();
        }

        private void CardHome_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            MechanismCard card = button == null ? null : button.Tag as MechanismCard;
            if (card == null || !card.Def.IsAxis) return;

            string reason;
            if (!EnsureReady(card.Def, "回原点", out reason))
            {
                Block(card.Def, "回原点", reason);
                return;
            }

            SendPulse(CtlHome, (byte)(1 << card.Def.Index));
            WriteOperateLog("回原点", card.Def.Name + " 回原点指令（DB105.DBX4." + card.Def.Index + "）", true);
            UpdateCards();
        }

        private void NumStepDistance_ValueChanged(object sender, EventArgs e)
        {
            lock (_ctrlLock)
            {
                _stepMm = (float)numStepDistance.Value;
            }
        }

        /// <summary>开始点动（按住式）：先过互锁，再置位控制位并整块下发</summary>
        private void StartJog(MechanismDef def, bool positive)
        {
            if (def == null) return;

            string reason;
            if (!EnsureReady(def, "点动", out reason))
            {
                Block(def, positive ? "点动+" : "点动-", reason);
                return;
            }

            byte[] image;
            long seq;

            lock (_ctrlLock)
            {
                _jogPositive[def.Index] = positive;
                _jogNegative[def.Index] = !positive;
                _jogStart[def.Index] = DateTime.Now;

                image = BuildControlImageLocked();
                seq = ++_writeSeq;
            }

            WriteImageAsync(image, seq);

            WriteOperateLog("点动开始",
                string.Format("{0} {1}（按住式，松开即停）", def.Name,
                    positive ? (def.IsAxis ? "正向" : "伸出") : (def.IsAxis ? "负向" : "缩回")),
                true);

            UpdateCards();
        }

        /// <summary>结束点动：清位下发；watchdog=true 表示是超时自动停止，要按失败留痕</summary>
        private void StopJog(MechanismDef def, bool watchdog)
        {
            if (def == null) return;

            int i = def.Index;
            bool wasActive;
            bool wasPositive;
            DateTime started;

            byte[] image;
            long seq;

            lock (_ctrlLock)
            {
                wasActive = _jogPositive[i] || _jogNegative[i];
                wasPositive = _jogPositive[i];
                started = _jogStart[i];

                _jogPositive[i] = false;
                _jogNegative[i] = false;
                _jogStart[i] = DateTime.MinValue;

                if (!wasActive) return;

                image = BuildControlImageLocked();
                seq = ++_writeSeq;
            }

            WriteImageAsync(image, seq);

            double seconds = started == DateTime.MinValue
                ? 0
                : Math.Max(0, (DateTime.Now - started).TotalSeconds);

            if (watchdog)
            {
                LogHelper.Warn(string.Format("点动超过 {0} 秒，已自动停止：{1}", MaxJogSeconds, def.Name), LogCategory);
                WriteOperateLog("点动超时停止",
                    string.Format("{0} 点动超过 {1} 秒，已自动下发停止", def.Name, MaxJogSeconds), false);
            }
            else
            {
                WriteOperateLog("点动结束",
                    string.Format("{0} {1}，持续 {2:0.0} 秒", def.Name,
                        wasPositive ? (def.IsAxis ? "正向" : "伸出") : (def.IsAxis ? "负向" : "缩回"), seconds),
                    true);
            }

            UpdateCards();
        }

        /// <summary>全部停止：任何状态下都允许，先清点动位，再给 PLC 一个“全部停止”脉冲</summary>
        private void StopAllMotion(string reason, bool writeLog)
        {
            byte[] image;
            long seq;

            lock (_ctrlLock)
            {
                for (int i = 0; i < ModuleCount; i++)
                {
                    _jogPositive[i] = false;
                    _jogNegative[i] = false;
                    _jogStart[i] = DateTime.MinValue;
                }

                image = BuildControlImageLocked();
                seq = ++_writeSeq;
            }

            WriteImageAsync(image, seq);
            SendPulse(CtlGlobal, BitStopAll);

            if (writeLog)
            {
                WriteOperateLog("全部停止", reason, true);
            }

            UpdateCards();
        }

        /// <summary>复位输出（页面销毁时用，不同步 UI、不写日志）</summary>
        private void ClearOutputsSilently()
        {
            byte[] image;
            long seq;

            lock (_ctrlLock)
            {
                for (int i = 0; i < ModuleCount; i++)
                {
                    _jogPositive[i] = false;
                    _jogNegative[i] = false;
                    _jogStart[i] = DateTime.MinValue;
                }

                image = BuildControlImageLocked();
                seq = ++_writeSeq;
            }

            if (!S7PlcHelper.IsConnected()) return;

            lock (_ioLock)
            {
                if (seq < _lastWrittenSeq) return;
                _lastWrittenSeq = seq;
                S7PlcHelper.WriteDbBytes(MechControlDb, 0, image);
            }
        }

        /// <summary>该部位当前是否有点动位保持（用于按钮可用性判断）</summary>
        private bool IsJogActive(int index)
        {
            lock (_ctrlLock)
            {
                return _jogPositive[index] || _jogNegative[index];
            }
        }

        /// <summary>是否还有任何点动位在保持</summary>
        private bool AnyJogActive()
        {
            lock (_ctrlLock)
            {
                for (int i = 0; i < ModuleCount; i++)
                {
                    if (_jogPositive[i] || _jogNegative[i]) return true;
                }

                return false;
            }
        }

        /// <summary>互锁丢失时清掉所有点动位（不额外发停止脉冲，避免每轮采集都打脉冲）</summary>
        private void StopAllJogs(string reason)
        {
            byte[] image;
            long seq;
            bool any = false;

            lock (_ctrlLock)
            {
                for (int i = 0; i < ModuleCount; i++)
                {
                    if (_jogPositive[i] || _jogNegative[i]) any = true;

                    _jogPositive[i] = false;
                    _jogNegative[i] = false;
                    _jogStart[i] = DateTime.MinValue;
                }

                if (!any) return;

                image = BuildControlImageLocked();
                seq = ++_writeSeq;
            }

            WriteImageAsync(image, seq);

            LogHelper.Warn(reason, LogCategory);
            WriteOperateLog("互锁中断停止", reason, false);
            UpdateCards();
        }

        /// <summary>点动超时看门狗（UI 线程定时器里跑，避免后台线程碰控件状态）</summary>
        private void CheckJogWatchdog()
        {
            DateTime now = DateTime.Now;

            foreach (MechanismDef def in _modules)
            {
                DateTime started;

                lock (_ctrlLock)
                {
                    started = _jogStart[def.Index];
                }

                if (started == DateTime.MinValue) continue;
                if ((now - started).TotalSeconds < MaxJogSeconds) continue;

                StopJog(def, true);
            }
        }

        /// <summary>
        /// 动作前的统一校验：PLC、状态块、9 项互锁、本机构报警/动作/回零。
        /// 返回 false 时 reason 是可以直接展示给操作员的原因。
        /// </summary>
        private bool EnsureReady(MechanismDef def, string action, out string reason)
        {
            reason = string.Empty;

            if (!S7PlcHelper.IsConnected())
            {
                reason = "PLC 未连接";
                return false;
            }

            if (_state == null || !_state.ReadOk)
            {
                reason = "状态块读取失败" + (string.IsNullOrEmpty(_state == null ? "" : _state.Error)
                    ? ""
                    : "（" + _state.Error + "）");
                return false;
            }

            foreach (ConditionRow row in _conditionRows)
            {
                if (row.Ok) continue;
                reason = row.Name + "：" + row.Detail;
                return false;
            }

            if (def == null) return true;

            if (def.Alarm)
            {
                reason = "该机构驱动器报警未复位";
                return false;
            }

            if (action != "停止" && def.Moving)
            {
                reason = "机构正在动作";
                return false;
            }

            if (action == "单步" && def.IsAxis && !def.HomeDone)
            {
                reason = "未回原点，单步不可用";
                return false;
            }

            return true;
        }

        /// <summary>拦截动作：更新右侧结论、卡片提示，并写一条 result=0 的操作日志（2 秒内同因只记一次）</summary>
        private void Block(MechanismDef def, string action, string reason)
        {
            string name = def == null ? "-" : def.Name;
            string key = name + "|" + action + "|" + reason;
            DateTime now = DateTime.Now;

            if (labelInterlockTip != null && !labelInterlockTip.IsDisposed)
            {
                labelInterlockTip.Text = "禁止手动动作：" + reason;
                labelInterlockTip.BackColor = Color.FromArgb(255, 245, 244);
                labelInterlockTip.ForeColor = Palette.Red;
            }

            if (key == _lastBlockKey && (now - _lastBlockTime).TotalSeconds < 2) return;

            _lastBlockKey = key;
            _lastBlockTime = now;

            WriteOperateLog(action + "被拦截", name + "：" + reason, false);
            System.Media.SystemSounds.Beep.Play();
            UpdateCards();
        }

        #endregion

        #region 控制镜像与下发

        /// <summary>按当前点动位与单步距离生成 16 字节控制镜像（调用方必须持有 _ctrlLock）</summary>
        private byte[] BuildControlImageLocked()
        {
            byte[] image = new byte[ControlWriteBytes];

            for (int i = 0; i < ModuleCount; i++)
            {
                if (_jogPositive[i]) image[CtlJogPositive] |= (byte)(1 << i);
                if (_jogNegative[i]) image[CtlJogNegative] |= (byte)(1 << i);
            }

            byte[] step = BitConverter.GetBytes(_stepMm);
            if (BitConverter.IsLittleEndian) Array.Reverse(step);
            Array.Copy(step, 0, image, CtlStepDistance, 4);

            return image;
        }

        /// <summary>
        /// 异步下发控制镜像。用版本号保证“后发的指令一定盖住先发的”：
        /// 点动/脉冲在 UI 线程连续点击时会出现多个后台写任务，没有版本号就可能把停止指令写回成点动。
        /// </summary>
        private void WriteImageAsync(byte[] image, long seq)
        {
            if (image == null) return;

            Task.Run(() =>
            {
                try
                {
                    lock (_ioLock)
                    {
                        if (seq < Interlocked.Read(ref _lastWrittenSeq)) return;

                        Interlocked.Exchange(ref _lastWrittenSeq, seq);

                        if (!S7PlcHelper.IsConnected()) return;
                        S7PlcHelper.WriteDbBytes(MechControlDb, 0, image);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "机构控制下发失败", LogCategory);
                }
            });
        }

        /// <summary>脉冲指令：置位 → 保持 200ms → 复位（单步、回原点、停止、复位都走这里）</summary>
        private void SendPulse(int byteIndex, byte mask)
        {
            byte[] onImage;
            long onSeq;

            lock (_ctrlLock)
            {
                onImage = BuildControlImageLocked();
                onImage[byteIndex] |= mask;
                onSeq = ++_writeSeq;
            }

            WriteImageAsync(onImage, onSeq);

            Task.Run(() =>
            {
                try
                {
                    Thread.Sleep(PulseMs);

                    byte[] offImage;
                    long offSeq;

                    lock (_ctrlLock)
                    {
                        offImage = BuildControlImageLocked();
                        offImage[byteIndex] &= (byte)~mask;
                        offSeq = ++_writeSeq;
                    }

                    WriteImageAsync(offImage, offSeq);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "机构脉冲指令复位失败", LogCategory);
                }
            });
        }

        #endregion

        #region 报警落库（按 DB 位生成 / 恢复 tb_alarm）

        /// <summary>报警同步：机构位 + 公共互锁位 + 通讯异常，置位写记录、复位回填恢复时间</summary>
        private void SyncAlarms(PlcState snapshot)
        {
            if (!FreeSQLHelper.IsInitialized) return;

            DateTime now = DateTime.Now;

            foreach (AlarmDef def in _alarmDefs)
            {
                bool active;
                if (!EvaluateAlarm(def, snapshot, out active)) continue;
                ProcessAlarm(def, active, now);
            }

            // 已连上但连续读失败：补一条通讯报警，恢复后自动闭环（避免 DB 未组态时页面一声不响）；
            // 单纯的 PLC 未连接由设备状态链处理，本页不重复报警。
            ProcessCommAlarm(S7PlcHelper.IsConnected() && _failCount >= CommFailAlarmCount, now);
        }

       /// <summary>返回 false 表示本轮数据不足以判定（比如某块没读到），此时保持原状态不动</summary>
        private bool EvaluateAlarm(AlarmDef def, PlcState snapshot, out bool active)
        {
            active = false;
            if (def == null || snapshot == null || !snapshot.ReadOk) return false;

            byte[] mech = snapshot.Mech;
            byte[] status = snapshot.Status;
            if (mech == null || status == null) return false;

            switch (def.Code)
            {
                case "ALM001":
                    active = Bit(status, 0, 0) || Bit(mech, StModeFlags, 7);
                    return true;

                case "ALM009":
                    // 位定义优先，同时兼容“状态块里气压正常位没置位”
                    active = Bit(status, 1, 0) || !Bit(mech, StModeFlags, 3);
                    return true;

                case "ALM010":
                    active = Bit(status, 1, 1) || !Bit(mech, StModeFlags, 1);
                    return true;

                case "ALM002":
                    active = Bit(status, 0, 1);
                    return true;

                default:
                {
                    byte[] buffer = def.OnMech ? mech : status;
                    if (def.ByteIndex < 0 || def.ByteIndex >= buffer.Length) return false;

                    active = Bit(buffer, def.ByteIndex, def.BitIndex);
                    return true;
                }
            }
        }

        /// <summary>单个报警的防抖 + 生成 / 恢复</summary>
        private void ProcessAlarm(AlarmDef def, bool active, DateTime now)
        {
            if (def == null) return;

            string code = def.Code;
            bool reported;
            _reported.TryGetValue(code, out reported);

            if (active)
            {
                if (reported) return;

                DateTime first;
                if (!_pending.TryGetValue(code, out first))
                {
                    first = now;
                    _pending[code] = first;
                }

                if ((now - first).TotalSeconds < def.DelaySec) return;

                _pending.Remove(code);

                try
                {
                    if (TriggerAlarm(def, now)) _reported[code] = true;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "机构报警落库失败：" + code, LogCategory);
                }

                return;
            }

            _pending.Remove(code);

            if (!reported) return;

            try
            {
                if (RecoverAlarm(code, now)) _reported[code] = false;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "机构报警恢复回写失败：" + code, LogCategory);
            }
        }

        /// <summary>通讯报警：状态块连续读失败</summary>
        private void ProcessCommAlarm(bool active, DateTime now)
        {
            const string code = "ALM301";

            bool reported;
            _reported.TryGetValue(code, out reported);

            if (active && !reported)
            {
                DateTime first;
                if (!_pending.TryGetValue(code, out first))
                {
                    first = now;
                    _pending[code] = first;
                }

                if ((now - first).TotalSeconds < 1) return;
                _pending.Remove(code);

                AlarmDef def = new AlarmDef(code, "机构状态块读取失败", (int)AlarmSeverity.Fault,
                    (int)AlarmSource.Communication, true, -1, 0, 1,
                    "DB" + _statusDb + " / DB" + MechStatusDb, "上位机连续读取 PLC 机构状态块失败，请检查网络与 DB 组态");

                try
                {
                    if (TriggerAlarm(def, now)) _reported[code] = true;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "通讯报警落库失败", LogCategory);
                }

                return;
            }

            if (!active && reported)
            {
                _pending.Remove(code);

                try
                {
                    if (RecoverAlarm(code, now)) _reported[code] = false;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "通讯报警恢复回写失败", LogCategory);
                }
            }
        }

        /// <summary>写一条未恢复报警（库里同码已有未恢复记录则跳过，避免多页面重复写）</summary>
        private bool TriggerAlarm(AlarmDef def, DateTime now)
        {
            if (def == null) return false;

            string code = def.Code;

            if (FreeSQLHelper.Exists<Alarm>(a => a.AlarmCode == code
                                                && a.Status == (int)AlarmStatus.Unrecovered))
                return false;

            Alarm alarm = new Alarm();
            alarm.AlarmCode = Cut(code, 50);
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
            alarm.Description = Cut(def.Description + "（" + def.Address + "）", 500);
            alarm.HandleMethod = string.Empty;
            alarm.CreateTime = alarm.AlarmTime;

            FreeSQLHelper.Insert(alarm);

            LogHelper.Warn(string.Format("触发报警 [{0}] {1}，地址 {2}", code, def.Name, def.Address), LogCategory);

            AddRecordLocal(new RecordItem
            {
                Time = now,
                Text = string.Format("报警 [{0}] {1}（{2}）", code, def.Name, LevelText(def.Level)),
                Detail = string.Format("报警码：{0}\r\n名称：{1}\r\n等级：{2}\r\n地址：{3}\r\n说明：{4}\r\n触发时间：{5}",
                    code, def.Name, LevelText(def.Level), def.Address, def.Description, now.ToString(TimeFormat)),
                Color = def.Level >= (int)AlarmSeverity.Fault ? Palette.Red : Palette.Orange
            });

            return true;
        }

        /// <summary>报警恢复：回填恢复时间与持续秒数，状态改为已恢复</summary>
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
            if (DateTime.TryParseExact(target.AlarmTime, TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out start))
            {
                duration = (int)Math.Max(0, (now - start).TotalSeconds);
            }

            int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == target.Id, a => new Alarm
            {
                RecoverTime = now.ToString(TimeFormat),
                DurationSec = duration,
                Status = (int)AlarmStatus.Recovered
            });

            if (rows <= 0)
            {
                LogHelper.Warn("报警恢复回写未命中（记录可能已被删除）：" + code, LogCategory);
                return false;
            }

            LogHelper.Info(string.Format("报警恢复 [{0}] {1}，持续 {2} 秒", code, target.AlarmName, duration), LogCategory);

            AddRecordLocal(new RecordItem
            {
                Time = now,
                Text = string.Format("恢复 [{0}] {1}，持续 {2} 秒", code, target.AlarmName, duration),
                Detail = string.Format("报警码：{0}\r\n名称：{1}\r\n触发：{2}\r\n恢复：{3}\r\n持续：{4} 秒",
                    code, target.AlarmName, target.AlarmTime, now.ToString(TimeFormat), duration),
                Color = Palette.Green
            });

            return true;
        }

        /// <summary>页面打开时，把库里未恢复的报警码先标成“已写过”，避免重复补记录</summary>
        private void LoadReportedFromDb()
        {
            _reported.Clear();
            _pending.Clear();

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<Alarm> open = FreeSQLHelper.GetList<Alarm>(a => a.Status == (int)AlarmStatus.Unrecovered);
                if (open == null) return;

                foreach (Alarm alarm in open)
                {
                    if (alarm == null || string.IsNullOrEmpty(alarm.AlarmCode)) continue;
                    _reported[alarm.AlarmCode] = true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取未恢复报警失败（机构操作页）", LogCategory);
            }
        }

        /// <summary>补建 tb_alarm / tb_operate_log（已存在则不动，绝不重建）</summary>
        private void EnsureTables()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                LogHelper.Warn("数据库未初始化，机构操作页无法落库报警与操作记录", LogCategory);
                return;
            }

            try
            {
                FreeSQLHelper.EnsureTables(typeof(Alarm), typeof(OperateLog));
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "机构操作页补建表失败", LogCategory);
            }
        }

        #endregion

        #region 操作日志与记录列表

        /// <summary>写一条操作留痕（tb_operate_log），并立即插到记录列表顶部</summary>
        private void WriteOperateLog(string action, string content, bool result)
        {
            DateTime now = DateTime.Now;
            string user = OperatorUser;

            AddRecordLocal(new RecordItem
            {
                Time = now,
                Text = string.Format("操作 {0}：{1}（{2}）", action, content, result ? "成功" : "被拦截"),
                Detail = string.Format("模块：{0}\r\n动作：{1}\r\n内容：{2}\r\n结果：{3}\r\n操作人：{4}\r\n时间：{5}",
                    ModuleName, action, content, result ? "成功" : "被拦截 / 失败", user, now.ToString(TimeFormat)),
                Color = result ? Palette.Teal : Palette.Red
            });

            if (!FreeSQLHelper.IsInitialized) return;

            OperateLog log = new OperateLog();
            log.UserId = CurrentUserId();
            log.UserName = Cut(user, 50);
            log.Module = Cut(ModuleName, 50);
            log.Action = Cut(action, 50);
            log.Content = Cut(content, 500);
            log.TargetId = 0;
            log.Result = result;
            log.IpAddress = "";
            log.CreateTime = now.ToString(TimeFormat);

            Task.Run(() =>
            {
                try
                {
                    FreeSQLHelper.Insert(log);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "写入操作日志失败：" + action, LogCategory);
                }
            });
        }

        /// <summary>从 tb_alarm + tb_operate_log 合并出最近记录（报警在前，按时间倒序）</summary>
        private void LoadRecords()
        {
            if (listBoxRecords == null || listBoxRecords.IsDisposed) return;

            List<RecordItem> items = new List<RecordItem>();

            if (!FreeSQLHelper.IsInitialized)
            {
                listBoxRecords.Items.Clear();
                return;
            }

            try
            {
                List<Alarm> alarms = FreeSQLHelper.Top<Alarm>(MaxRecordItems, null, a => a.AlarmTime, false);
                if (alarms != null)
                {
                    foreach (Alarm alarm in alarms)
                    {
                        if (alarm == null) continue;

                        DateTime time = ParseTime(alarm.AlarmTime);
                        string status = alarm.Status == (int)AlarmStatus.Unrecovered
                            ? "未恢复"
                            : (alarm.Status == (int)AlarmStatus.Recovered ? "已恢复" : "已确认");

                        items.Add(new RecordItem
                        {
                            Time = time,
                            Text = string.Format("报警 [{0}] {1}（{2}·{3}）",
                                alarm.AlarmCode, alarm.AlarmName, LevelText(alarm.AlarmLevel), status),
                            Detail = string.Format("报警码：{0}\r\n名称：{1}\r\n等级：{2}\r\n状态：{3}\r\n触发：{4}\r\n恢复：{5}\r\n说明：{6}",
                                alarm.AlarmCode, alarm.AlarmName, LevelText(alarm.AlarmLevel), status,
                                alarm.AlarmTime, string.IsNullOrEmpty(alarm.RecoverTime) ? "—" : alarm.RecoverTime,
                                alarm.Description),
                            Color = alarm.AlarmLevel >= (int)AlarmSeverity.Fault ? Palette.Red : Palette.Orange
                        });
                    }
                }

                List<OperateLog> logs = FreeSQLHelper.Top<OperateLog>(MaxRecordItems,
                    o => o.Module == ModuleName, o => o.CreateTime, false);

                if (logs != null)
                {
                    foreach (OperateLog log in logs)
                    {
                        if (log == null) continue;

                        items.Add(new RecordItem
                        {
                            Time = ParseTime(log.CreateTime),
                            Text = string.Format("操作 {0}：{1}（{2}）",
                                log.Action, log.Content, log.Result ? "成功" : "被拦截"),
                            Detail = string.Format("模块：{0}\r\n动作：{1}\r\n内容：{2}\r\n结果：{3}\r\n操作人：{4}\r\n时间：{5}",
                                log.Module, log.Action, log.Content, log.Result ? "成功" : "被拦截 / 失败",
                                log.UserName, log.CreateTime),
                            Color = log.Result ? Palette.Teal : Palette.Red
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取机构操作记录失败", LogCategory);
            }

            List<RecordItem> ordered = items.OrderByDescending(i => i.Time).Take(MaxRecordItems).ToList();

            listBoxRecords.BeginUpdate();
            try
            {
                listBoxRecords.Items.Clear();
                foreach (RecordItem item in ordered) listBoxRecords.Items.Add(item);
            }
            finally
            {
                listBoxRecords.EndUpdate();
            }
        }

        /// <summary>即时插一条（不等数据库查询），超过上限就丢掉最旧的</summary>
        private void AddRecordLocal(RecordItem item)
        {
            if (item == null || listBoxRecords == null || listBoxRecords.IsDisposed) return;

            try
            {
                listBoxRecords.Items.Insert(0, item);

                while (listBoxRecords.Items.Count > MaxRecordItems)
                    listBoxRecords.Items.RemoveAt(listBoxRecords.Items.Count - 1);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("插入记录列表失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>记录列表自绘：时间 + 圆点 + 文案（报警红/橙，操作青，拦截红）</summary>
        private void listBoxRecords_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= listBoxRecords.Items.Count) return;

            RecordItem item = listBoxRecords.Items[e.Index] as RecordItem;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color back = selected
                ? Color.FromArgb(232, 240, 254)
                : (e.Index % 2 == 0 ? Color.White : Color.FromArgb(250, 251, 252));

            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            if (item == null)
            {
                TextRenderer.DrawText(e.Graphics, Convert.ToString(listBoxRecords.Items[e.Index]),
                    listBoxRecords.Font, e.Bounds, Palette.Ink,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                return;
            }

            int y = e.Bounds.Top + (e.Bounds.Height - 18) / 2;

            TextRenderer.DrawText(e.Graphics, item.Time.ToString("MM-dd HH:mm:ss"),
                RecordTimeFont, new Rectangle(e.Bounds.Left + 6, y, 118, 18),
                Palette.Grey, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(e.Graphics, "●",
                RecordDotFont, new Rectangle(e.Bounds.Left + 126, y, 14, 18),
                item.Color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(e.Graphics, item.Text,
                listBoxRecords.Font, new Rectangle(e.Bounds.Left + 144, y, e.Bounds.Width - 152, 18),
                Palette.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void listBoxRecords_DoubleClick(object sender, EventArgs e)
        {
            RecordItem item = listBoxRecords.SelectedItem as RecordItem;
            if (item == null) return;

            MessageBox.Show(this, item.Detail, "记录详情", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region 按钮事件

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadRecords();
            PollOnce();

            if (!S7PlcHelper.IsConnected())
                LogHelper.Info("刷新机构状态：PLC 未连接，仅刷新记录", LogCategory);
        }

        private void buttonStopAll_Click(object sender, EventArgs e)
        {
            StopAllMotion("操作员点击「全部停止」", true);
        }

        private void buttonAlarmReset_Click(object sender, EventArgs e)
        {
            if (!S7PlcHelper.IsConnected())
            {
                if (labelInterlockTip != null)
                {
                    labelInterlockTip.Text = "PLC 未连接，报警复位指令无法下发。";
                    labelInterlockTip.BackColor = Color.FromArgb(255, 245, 244);
                    labelInterlockTip.ForeColor = Palette.Red;
                }
                return;
            }

            SendPulse(CtlGlobal, BitAlarmReset);
            WriteOperateLog("报警复位", "向 PLC 下发清除报警脉冲（DB105.DBX6.1）", true);
            PollOnce();
        }

        #endregion

        #region 辅助

        /// <summary>取字节里的某一位（越界按 false，宁可显示“无信号”也不抛异常）</summary>
        private static bool Bit(byte[] buffer, int byteIndex, int bitIndex)
        {
            if (buffer == null) return false;
            if (byteIndex < 0 || byteIndex >= buffer.Length) return false;
            if (bitIndex < 0 || bitIndex > 7) return false;

            return (buffer[byteIndex] & (1 << bitIndex)) != 0;
        }

        /// <summary>读 S7 Real（大端 float）</summary>
        private static double ReadReal(byte[] buffer, int offset)
        {
            if (buffer == null || offset < 0 || offset + 4 > buffer.Length) return 0;

            byte[] tmp = new byte[]
            {
                buffer[offset + 3], buffer[offset + 2],
                buffer[offset + 1], buffer[offset]
            };

            float value = BitConverter.ToSingle(tmp, 0);

            // NaN / Infinity 在界面上显示成 0，避免“0.00 mm”以外的怪值
            if (float.IsNaN(value) || float.IsInfinity(value)) return 0;
            return value;
        }

        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;

            return host.CurrentDevice.Id;
        }

        private int CurrentUserId()
        {
            // 工程未启用登录，UserId 记 0；接入登录后返回登录用户 Id
            return 0;
        }

        private static string LevelText(int level)
        {
            switch (level)
            {
                case (int)AlarmSeverity.Emergency: return "紧急停机";
                case (int)AlarmSeverity.Fault: return "故障";
                case (int)AlarmSeverity.Warning: return "警告";
                default: return "提示";
            }
        }

        private static string Cut(string value, int max)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= max ? value : value.Substring(0, max);
        }

        private static DateTime ParseTime(string text)
        {
            DateTime time;
            return DateTime.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out time)
                ? time
                : DateTime.MinValue;
        }

        /// <summary>跨线程回 UI 线程（页面已销毁则丢弃），返回是否已投递</summary>
        private bool SafeInvoke(Action action)
        {
            try
            {
                if (action == null) return false;
                if (IsDisposed || !IsHandleCreated) return false;

                if (InvokeRequired)
                {
                    BeginInvoke(action);
                    return true;
                }

                action();
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("刷新机构状态失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        #endregion
    }
}
