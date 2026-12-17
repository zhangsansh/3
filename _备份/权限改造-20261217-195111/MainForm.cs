using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using FreeSql;
using Helper;
using Helper.Config;
using Newtonsoft.Json;
using WindowsFormsApp1.AlarmPages;
using WindowsFormsApp1.DataPages;
using WindowsFormsApp1.Framework;
using WindowsFormsApp1.HomePages;
using WindowsFormsApp1.IntroductionPages;
using WindowsFormsApp1.MonitoringPages;
using WindowsFormsApp1.OperationPages;
using WindowsFormsApp1.UserPages;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 主窗体 = 程序的“装配层 + 调度层”。它自己不画业务界面，只做五件事：
    ///   1）启动时按固定顺序装配日志、数据库、设备台账、S7、TCP、HTTPS、MQTT；
    ///   2）把顶部按钮翻译成页面切换，把“开始 / 停止”翻译成生产状态机；
    ///   3）用状态定时器把各协议状态汇总到 toolStrip1，运行中 PLC 掉线立即停机；
    ///   4）设置页保存后做热更新（能热更的立即生效，需重连的只提示）；
    ///   5）对外提供带日志的通讯方法（MqttPublish / TcpBroadcast / HttpPostJson）给子页面用。
    ///
    /// 一、启动顺序（InitProtocols，顺序不可随意调换）
    ///     InitLogging → InitDatabase → InitDevice → ApplySettings
    ///     → InitS7 → StartTcpServer → InitTcpEvents → InitHttp → InitMqtt
    ///     · 先有日志，后面每一步的异常才有地方落盘；
    ///     · 先有数据库，才能读设备台账；
    ///     · 先有设备台账，ApplySettings 才能在“设置页没填 PLC IP”时回退台账参数。
    ///     每一步独立 try/catch：单项失败只影响该项；数据库例外——它不成功就不允许开始生产。
    ///
    /// 二、线程模型
    ///     · 界面控件只在 UI 线程改：所有跨线程刷新统一走 RunOnUi（内部 Invoke / BeginInvoke）；
    ///     · 阻塞操作（PLC 连接、MQTT 连接）放 Task.Run，避免卡住界面；
    ///     · 协议回调（TCP 收包、MQTT 消息）只写日志，不直接碰控件。
    ///
    /// 三、生产状态机（顶部「开始 / 中断 / 停止」三键，详见 region 10）
    ///     已停止(_isRunning=false, _isPaused=false, _connecting=false)
    ///        →【开始】→ 连接中(_connecting=true)
    ///        → 连接成功 → 运行中(_isRunning=true, _isPaused=false)
    ///        → 连接失败 → 回已停止（用户取消则静默回退，不弹框）
    ///     运行中 →【中断】→ 已中断(_isPaused=true)：PLC 保持连接，页面采集 / 报警不停
    ///           →【继续】→ 运行中
    ///     停止态 / 运行中 / 已中断 →【停止】→ 已停止（断开 PLC，设备状态回写离线）
    ///     连接中 →【停止】= 取消本次连接（_startCancelled=true，连接返回后静默回退）
    ///     运行中 / 已中断 PLC 掉线由状态定时器发现 → StopProduction 自动停机。
    ///
    /// 四、日志
    ///     根目录 = exe 目录下的 Logs（目录名可配：系统设置.日志.根目录），按连接分文件夹，
    ///     文件名由 LogHelper 按日期生成（yyyyMMdd.log）。分类名全部来自配置，不在代码里写死。
    ///
    /// 五、代码目录（按 region 从上到下）
    ///     1 配置与常量 / 2 运行期字段 / 3 对外只读属性 / 4 页面单例与清单
    ///     5 构造与生命周期 / 6 页面初始化与切换 / 7 协议装配 / 8 MQTT
    ///     9 对外通讯接口 / 10 生产启停 / 11 状态刷新与状态栏 / 12 设置热更新
    ///     13 数据库回写 / 14 退出清理 / 15 顶部导航 / 18 权限控制
    ///     17 供页面调用的控制接口 / 16 通用工具
    ///
    /// 六、权限（详见 region 18）
    ///     程序打开、没人登录时按“普通员工（操作员 1 级）”运行；登录后按账号角色等级放开。
    ///     判定只在 PermissionManager 里做，本窗体负责把结果翻译成界面状态与提示。
    /// </summary>
    public partial class MainForm : Form
    {
        #region 1. 配置与常量（值全部来自 SettingsConfig.json）

        /*
         * 这里的初始值一律在“声明处直接读配置文件”：
         *     private static readonly RuntimeSettings Config = LoadConfig();
         * 因此 MainForm 里不再出现任何 IP、端口、串口、日志目录、分类名的字面量。
         * 配置文件缺键时，RuntimeSettings.Load() 会按默认值补写回文件
         * （SettingsConfigHelper.EnsureValue + FlushMissing），不需要手工维护 JSON。
         */

        /// <summary>开机读到的配置快照；静态字段初始化与静态方法都用它</summary>
        private static readonly RuntimeSettings Config = LoadConfig();

        /// <summary>操作日志 / 设备状态回写时的操作人占位名（未登录时用，见 PermissionManager.OperatorName）</summary>
        private const string SystemUser = PermissionManager.AnonymousOperator;

        /// <summary>通用事件日志的分类兜底名，用于“日志系统还没起来就出错”的极端情况</summary>
        private const string BootstrapLogCategory = "System";

        /// <summary>S7 协议固定使用的端口，仅用于校核配置并给出提示</summary>
        private const int S7FixedPort = 102;

        /// <summary>日志里单条报文的截断长度，避免一包数据把日志刷爆</summary>
        private const int LogPayloadLimit = 1000;

        // ---------- 通讯日志分类（同时是 Logs 下的子文件夹名，读 系统设置.日志.分类.*）----------

        /// <summary>数据库日志：Logs\Database</summary>
        public static string LogDb = Config.LogCategoryDb;

        /// <summary>PLC 日志：Logs\PLC</summary>
        public static string LogPlc = Config.LogCategoryPlc;

        /// <summary>TCP 日志：Logs\TCP</summary>
        public static string LogTcp = Config.LogCategoryTcp;

        /// <summary>MQTT 日志：Logs\MQTT</summary>
        public static string LogMqtt = Config.LogCategoryMqtt;

        /// <summary>HTTPS 日志：Logs\HTTP</summary>
        public static string LogHttp = Config.LogCategoryHttp;

        /// <summary>通用通讯日志：Logs\Communication</summary>
        public static string LogComm = Config.LogCategoryComm;

        // ---------- 业务日志分类 ----------

        /// <summary>设置相关：Logs\Settings</summary>
        public static string LogSettings = Config.LogCategorySettings;

        /// <summary>设备台账相关：Logs\Device</summary>
        public static string LogDevice = Config.LogCategoryDevice;

        /// <summary>页面相关：Logs\Page</summary>
        public static string LogPage = Config.LogCategoryPage;

        /// <summary>生产启停：Logs\Production</summary>
        public static string LogProd = Config.LogCategoryProd;

        /// <summary>日志根目录名（相对 exe 目录）</summary>
        public static string LogRoot = Config.LogRootFolder;

        /// <summary>窗口标题；状态提示统一追加在后面（见 ShowStatus）</summary>
        private static string _appTitle = Config.AppTitle;

        /// <summary>读配置；文件损坏 / 被占用等异常时退回内置默认值，保证窗体一定能打开</summary>
        private static RuntimeSettings LoadConfig()
        {
            try
            {
                return RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取 SettingsConfig.json 失败，使用内置默认值", BootstrapLogCategory);
                return new RuntimeSettings();
            }
        }

        /// <summary>
        /// 运行期读配置：与 LoadConfig 同样安全，但把异常写进设置日志。
        /// 用于 OnLoad、开始前校验、设置保存后刷新等“随时可能重新读”的场景。
        /// </summary>
        private RuntimeSettings LoadSettingsSafe()
        {
            try
            {
                return RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "重新读取 SettingsConfig.json 失败，沿用当前参数", LogSettings);
                return _settings ?? Config;
            }
        }

        #endregion

        #region 2. 运行期字段

        // ---------- 2.1 基础设施 ----------

        /// <summary>状态刷新定时器：按配置间隔（默认 1 秒）刷新状态栏并检测 PLC 掉线</summary>
        private readonly Timer _statusTimer = new Timer();

        /// <summary>运行期参数快照：初值取配置，设置页保存后重新 Load 覆盖</summary>
        private RuntimeSettings _settings = Config;

        /// <summary>是否已执行退出清理，避免重复释放</summary>
        private bool _shutdown;

        // ---------- 2.2 PLC 连接参数（初值取配置，设置页为空时回退设备台账）----------

        /// <summary>实际使用的 PLC IP</summary>
        private string _plcIp = Config.PlcIp;

        /// <summary>机架号（通讯设置.PLC.机架号）</summary>
        private int _plcRack = Config.PlcRack;

        /// <summary>槽号（通讯设置.PLC.槽号）</summary>
        private int _plcSlot = Config.PlcSlot;

        /// <summary>CPU 型号（S7CpuType 整型值，取设备台账，无设备时取配置默认值）</summary>
        private int _plcCpu = Config.DefaultPlcCpuCode;

        // ---------- 2.3 上位机 TCP 监听 ----------

        /// <summary>监听 IP（通讯设置.上位机TCP.监听IP）</summary>
        private string _listenIp = Config.ListenIp;

        /// <summary>监听端口（通讯设置.上位机TCP.监听端口）</summary>
        private int _listenPort = Config.ListenPort;

        /// <summary>监听到底有没有起来（启动失败时状态栏标红）</summary>
        private bool _tcpReady;

        /// <summary>TCP 回调是否已挂接，避免重复订阅导致同一事件写两条日志</summary>
        private bool _tcpCallbacksBound;

        // ---------- 2.4 MQTT ----------

        /// <summary>MQTT 客户端；未启用或初始化失败时为 null，对外发布统一走 MqttPublish</summary>
        private MqttHelper _mqtt;

        /// <summary>本次生效的 MQTT 配置（状态栏判断“是否启用”时用）</summary>
        private MqttConfig _mqttConfig;

        /// <summary>MQTT 参数签名：设置保存后比对它决定要不要重连</summary>
        private string _mqttSignature = string.Empty;

        /// <summary>MQTT 是否被手动断开（此时状态显示“已断开”，点「重连 MQTT」恢复）</summary>
        private bool _mqttStopped;

        // ---------- 2.5 数据库 ----------

        /// <summary>数据库是否就绪；未就绪不允许开始生产</summary>
        private bool _dbReady;

        /// <summary>本次实际连上的数据库文件（绝对路径），用于识别设置变更</summary>
        private string _dbFileInUse = string.Empty;

        /// <summary>当前设备台账（tb_device 中第一条启用记录）</summary>
        private Device _currentDevice;

        // ---------- 2.6 生产状态 ----------

        /// <summary>是否已进入运行态（PLC 已连上）。暂停期间仍为 true，表示“设备在线、生产暂停”</summary>
        private bool _isRunning;

        /// <summary>是否处于“已中断”（暂停生产）：只在 _isRunning=true 时有效，PLC 连接与页面采集都保持</summary>
        private bool _isPaused;

        /// <summary>是否正在连接 PLC（此时“开始”禁用、“停止”用于取消、“中断”禁用）</summary>
        private bool _connecting;

        /// <summary>连接过程中用户点了“停止”，连接返回后据此静默回退</summary>
        private bool _startCancelled;

        #endregion

        #region 3. 对外只读属性（供子页面 / 业务代码读取）

        /// <summary>当前设备台账，可能为 null</summary>
        public Device CurrentDevice { get { return _currentDevice; } }

        /// <summary>
        /// 是否处于运行状态（含“已中断”）。页面用它判断“设备是否在运行”，
        /// 暂停时仍为 true —— 采集、曲线、报警要继续，只有生产动作停下。
        /// </summary>
        public bool IsRunning { get { return _isRunning; } }

        /// <summary>是否处于“已中断”状态（暂停生产但 PLC 保持连接）</summary>
        public bool IsPaused { get { return _isRunning && _isPaused; } }

        /// <summary>当前生效的运行参数快照（只读）</summary>
        public RuntimeSettings Settings { get { return _settings; } }

        /// <summary>PLC 通讯超时（毫秒），非法值回退到统一默认值</summary>
        private int PlcTimeoutMs
        {
            get { return _settings.PlcTimeoutMs > 0 ? _settings.PlcTimeoutMs : RuntimeSettings.DefaultPlcTimeoutMs; }
        }

        /// <summary>PLC 端口（S7 协议固定 102，仅用于日志核对）</summary>
        public int PlcPort { get { return _settings.PlcPort; } }

        /// <summary>PLC 读取周期（毫秒）</summary>
        public int PlcReadCycleMs { get { return _settings.PlcReadCycleMs; } }

        /// <summary>PLC 写入周期（毫秒）</summary>
        public int PlcWriteCycleMs { get { return _settings.PlcWriteCycleMs; } }

        /// <summary>DB 块号：写控制</summary>
        public int DbWriteControl { get { return _settings.DbWriteControl; } }

        /// <summary>DB 块号：读状态</summary>
        public int DbReadStatus { get { return _settings.DbReadStatus; } }

        /// <summary>DB 块号：工艺参数</summary>
        public int DbProcessParam { get { return _settings.DbProcessParam; } }

        /// <summary>上位系统 MES 地址（未启用时也可能有值，仅供参考）</summary>
        public string MesIp { get { return _settings.MesIp; } }

        /// <summary>上位系统 MES 端口</summary>
        public int MesPort { get { return _settings.MesPort; } }

        /// <summary>焊机串口（Modbus RTU）</summary>
        public string WeldComPort { get { return _settings.WeldComPort; } }

        /// <summary>扫码枪串口</summary>
        public string ScannerComPort { get { return _settings.ScannerComPort; } }

        /// <summary>TCP 心跳间隔（秒）</summary>
        public int TcpHeartbeatSec { get { return _settings.TcpHeartbeatSec; } }

        /// <summary>MQTT 当前是否在线（未启用或初始化失败时为 false）</summary>
        public bool MqttOnline
        {
            get
            {
                MqttHelper mqtt = _mqtt;
                return mqtt != null && mqtt.IsConnected;
            }
        }

        #endregion

        #region 4. 页面单例与页面清单（统一由 FormFactory 创建与缓存）

        /*
         * 所有页面都不 new，也不在主窗体里各存一份私有字段，而是统一从 FormFactory 取“进程级单例”：
         *   · 同一类型全程序只有一个实例，主窗体、子页面、弹窗取到的都是同一个对象；
         *   · 生命周期由 FormFactory 管理，主窗体关闭时 CloseAll 统一释放，下次取自动重建。
         *
         * 为什么还要 TopPageTypes / SubPageTypes 两张表：
         *   项目共 8 个一级页面 + 31 个二级子页面，若逐个写静态属性 + 逐个 new，代码会散且容易绕过工厂；
         *   把类型集中登记后，启动时按表遍历即可全部建好；新增页面只要在表里加一行。
         */

        /// <summary>主页面单例（初始页面）</summary>
        public static HomePageUC HomePage { get { return FormFactory.GetInstance<HomePageUC>(); } }

        /// <summary>数据页面单例</summary>
        public static DataPageUC DataPage { get { return FormFactory.GetInstance<DataPageUC>(); } }

        /// <summary>监控页面单例</summary>
        public static MonitionPageUC MonitorPage { get { return FormFactory.GetInstance<MonitionPageUC>(); } }

        /// <summary>手动操作页面单例</summary>
        public static OpenrationPageUC OperationPage { get { return FormFactory.GetInstance<OpenrationPageUC>(); } }

        /// <summary>系统设置页面单例</summary>
        public static SettingPageUC SettingPage { get { return FormFactory.GetInstance<SettingPageUC>(); } }

        /// <summary>报警页面单例</summary>
        public static AlarmPageUC AlarmPage { get { return FormFactory.GetInstance<AlarmPageUC>(); } }

        /// <summary>用户页面单例</summary>
        public static UserPageUC UserPage { get { return FormFactory.GetInstance<UserPageUC>(); } }

        /// <summary>资料中心页面单例</summary>
        public static IntroductionPageUC IntroductionPage { get { return FormFactory.GetInstance<IntroductionPageUC>(); } }

        /// <summary>一级页面：主窗体顶部按钮对应的大页面（顺序 = 启动时的初始化顺序）</summary>
        public static readonly Type[] TopPageTypes =
        {
            typeof(HomePageUC),          // 首页
            typeof(MonitionPageUC),      // 实时监控
            typeof(OpenrationPageUC),    // 手动操作
            typeof(DataPageUC),          // 数据统计
            typeof(AlarmPageUC),         // 报警
            typeof(UserPageUC),          // 用户
            typeof(IntroductionPageUC),  // 资料中心
            typeof(SettingPageUC)        // 系统设置（构造函数会读 SettingsConfig.json，放最后）
        };

        /// <summary>
        /// 二级页面：各一级页面左侧按钮对应的子页面，共 31 个。
        /// 分组顺序与界面按钮顺序一致，方便对照界面排查。
        /// </summary>
        public static readonly Type[] SubPageTypes =
        {
            // 首页（HomePageUC）
            typeof(HomeMainUC), typeof(VKMainUC), typeof(OEERecordUC), typeof(DataChartUC),
            typeof(PartsControlUC), typeof(ParamControlUC), typeof(TimeDetailUC), typeof(PHMRecordUC),

            // 实时监控（MonitionPageUC）
            typeof(InputMonitoringUC), typeof(OutputMonitoringUC),

            // 手动操作（OpenrationPageUC）
            typeof(MechanismOperationUC), typeof(TraceUC), typeof(SFCModuleUC),
            typeof(PressureCurveUC), typeof(WeldingMachineUC),

            // 数据统计（DataPageUC）
            typeof(OutputStatisticsUC), typeof(MaterialScrapStatisticsUC), typeof(TimeStatisticsUC),
            typeof(OEEChartUC), typeof(FixtureStatisticsUC), typeof(CylinderStatisticsUC),
            typeof(HistoricalStatisticsUC), typeof(VisionCPKUC), typeof(EnergySavingStatisticsUC),

            // 报警（AlarmPageUC）
            typeof(CurrentAlarmUC), typeof(AlarmHistoryUC), typeof(Top10AlarmsUC),
            typeof(OperationLogUC), typeof(AlarmNavigationUC),

            // 用户（UserPageUC）
            typeof(FingerprintEnrollmentUC), typeof(UserInformationUC)
        };

        /// <summary>页面全集：一级 + 二级，启动初始化与退出清理都按它遍历</summary>
        public static IEnumerable<Type> AllPageTypes
        {
            get { return TopPageTypes.Concat(SubPageTypes); }
        }

        /// <summary>
        /// 按类型取页面单例：没有就创建，已有就复用（进程级缓存）。
        /// 子页面、一级页面、主窗体三方取同一类型拿到的是同一个对象。
        /// </summary>
        public static Control GetPage(Type pageType)
        {
            return pageType == null ? null : FormFactory.GetInstance(pageType);
        }

        /// <summary>泛型版，等价于 FormFactory.GetInstance&lt;T&gt;()</summary>
        public static T GetPage<T>() where T : Control, new()
        {
            return FormFactory.GetInstance<T>();
        }

        /// <summary>
        /// 把指定类型的页面显示到任意容器（供页面之间跳转、或二次开发嵌入新页面）。
        /// 内部先清空容器再 Dock，重复调用不会叠加出多份。
        /// </summary>
        public static Control ShowPageIn(Control container, Type pageType)
        {
            return FormFactory.ShowInContainer(container, pageType);
        }

        #endregion

        #region 5. 构造与窗体生命周期

        public MainForm()
        {
            InitializeComponent();

            // 窗体外观：可按边框拖拽改变大小、可最大化 / 最小化（设计器里没显式设置，这里写死更直观）
            ApplyWindowChrome();

            // 拖动边框、最大化、还原都会走这里，重新摆放页头按钮和页面承载区
            Resize += MainForm_Resize;

            // 运行期按钮状态统一由 UpdateStartButtons 管理，这里先摆到“停止”态
            // （开始可用 / 中断禁用 / 停止禁用，与 UpdateStartButtons 的状态表一致）
            _isRunning = false;
            _isPaused = false;
            _connecting = false;
            UpdateStartButtons();

            // 「中断」按钮在 Designer 里没有绑定事件，统一在构造函数里绑，
            // 与导航按钮同一套 BindClick（先退订再订阅，避免重复挂接）
            BindClick(Pausebutton, Pausebutton_Click);

            // 状态定时器：只在窗体存在期间运行，退出时在 OnFormClosing 停止
            _statusTimer.Interval = Config.StatusRefreshMs;
            _statusTimer.Tick += StatusTimer_Tick;

            // 设置页保存落盘后会触发 Saved，这里立刻做热更新，不用重启程序
            SettingsConfigHelper.Saved += OnSettingsSaved;

            // 权限：启动即落到“默认普通员工（操作员）”，并在状态栏挂一个权限标签；
            // 之后登录 / 退出登录由用户页改 PermissionManager，这里被动刷新界面
            PermissionManager.Reset();
            PermissionManager.Changed += OnPermissionChanged;
            EnsurePermissionLabel();

            // 导航按钮在这里统一绑定：BindClick 先退订再订阅，避免 Designer 与本文件各绑一次
            BindClick(HomePagebutton, HomePagebutton_Click);
            BindClick(DataPagebutton, DataPagebutton_Click);
            BindClick(MonitoringPagebutton, MonitoringPagebutton_Click);
            BindClick(Operationbutton, Operationbutton_Click);
            BindClick(SettingPagebutton, SettingPagebutton_Click);
            BindClick(Alarmbutton, Alarmbutton_Click);
            BindClick(UserPagebutton, UserPagebutton_Click);
            BindClick(IntroductionPagebutton, IntroductionPagebutton_Click);
        }

        /// <summary>绑定按钮点击：先退订再订阅，保证同一个处理方法只挂一次</summary>
        private static void BindClick(Button button, EventHandler handler)
        {
            if (button == null || handler == null) return;

            button.Click -= handler;
            button.Click += handler;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // 重新读一次配置（设置页可能在上次退出前改过），并把标题 / 日志分类落到静态字段
            _settings = LoadSettingsSafe();
            ApplyBaseSettings(_settings);

            Text = _appTitle;

            // 先把页面单例建好，再装配协议，最后显示默认的主页面
            InitializePages();

            // 权限先对齐界面：导航按钮 / 三键可用性按“默认普通员工”摆好，再显示首页
            ApplyPermissions();

            InitProtocols();
            ShowPage(HomePage);

            // 窗口尺寸收敛到屏幕内，并按当前大小排一次版（拖拽边框后会再次触发排版）
            FitToWorkingArea();

            // 状态栏持续刷新（客户端上下线、MQTT 状态都靠它显示），运行中掉线也靠它发现
            _statusTimer.Start();
        }

        #region 窗体外观与自适应布局

        // 页头按钮区的排版常量（数值沿用设计器；运行期再乘 UI 缩放系数）
        private const int HeaderLeft = 20;          // 第一个按钮距左边
        private const int HeaderTop = 78;           // 页头按钮的 Y
        private const int HeaderHeight = 114;       // 页头按钮高度
        private const int HeaderGap = 12;           // 按钮之间的间距
        private const int CtrlButtonWidth = 120;    // 开始 / 暂停 / 停止 的固定宽度
        private const int NavButtonMinWidth = 78;   // 导航按钮允许压缩到的最小宽度
        private const int PageMargin = 18;          // panel1 距窗体左右边距
        private const int PageBottomMargin = 12;    // panel1 距窗体底部边距
        private const int PageTopGap = 20;          // 页头按钮与 panel1 之间的空隙

        /// <summary>
        /// 界面缩放系数：设计器的坐标是 96 DPI 逻辑像素，高 DPI / 大字体下控件会被整体放大。
        /// 这里用 toolStrip1 的实际高度反推（设计高度 38），保证手工排版与设计器缩放一致。
        /// </summary>
        private float UiScale
        {
            get
            {
                if (toolStrip1 == null || toolStrip1.Height <= 0) return 1f;

                float scale = toolStrip1.Height / 38f;
                return scale <= 0f ? 1f : scale;
            }
        }

        /// <summary>把设计像素换算成当前缩放下的实际像素</summary>
        private int Ui(int designPixels)
        {
            return (int)Math.Round(designPixels * UiScale);
        }

        /// <summary>
        /// 窗体外观：允许鼠标拖拽边框改变大小（Sizable + 最大化/最小化按钮），
        /// 并把最小尺寸从“设计尺寸”放开到一个正常桌面能放下的值。
        /// </summary>
        private void ApplyWindowChrome()
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            // 设计器里 panel1 是 2100×1200 的固定尺寸，原来把 MinimumSize 锁到了这个尺寸，
            // 结果窗口比 1080p 屏幕还大、也拖不小。现在按“页头 11 个按钮排成一行刚好放下”
            // 来算最小宽度：8 个导航按钮（按最小宽度）+ 3 个控制按钮 + 所有间距。
            int minWidth = HeaderLeft * 2
                           + 8 * NavButtonMinWidth
                           + 10 * HeaderGap
                           + 3 * CtrlButtonWidth;   // 100% 缩放下约 1144
            MinimumSize = new System.Drawing.Size(Ui(minWidth) + 16, Ui(700));
        }

        /// <summary>窗口尺寸变化时重新排版（拖拽边框、最大化、还原都会触发）</summary>
        private void MainForm_Resize(object sender, EventArgs e)
        {
            LayoutResponsive();
        }

        /// <summary>
        /// 按当前客户区大小摆放「页头按钮 + 页面承载区 panel1」。
        /// 导航按钮的宽度按剩余空间均分（屏幕窄时自动变窄），
        /// 开始 / 暂停 / 停止 固定宽度贴右边，panel1 铺满下方剩余区域。
        /// </summary>
        private void LayoutResponsive()
        {
            if (panel1 == null || panel1.IsDisposed) return;
            if (WindowState == FormWindowState.Minimized) return;

            int clientW = ClientSize.Width;
            int clientH = ClientSize.Height;

            Button[] navButtons =
            {
                HomePagebutton, DataPagebutton, MonitoringPagebutton, Operationbutton,
                SettingPagebutton, Alarmbutton, UserPagebutton, IntroductionPagebutton
            };
            Button[] ctrlButtons = { Startbutton, Pausebutton, Stopbutton };

            int left = Ui(HeaderLeft);
            int top = Ui(HeaderTop);
            int height = Ui(HeaderHeight);
            int gap = Ui(HeaderGap);
            int ctrlWidth = Ui(CtrlButtonWidth);
            int navMinWidth = Ui(NavButtonMinWidth);

            // 1) 导航按钮：左右边距固定，中间区域均分
            int ctrlBlockWidth = ctrlButtons.Length * ctrlWidth + (ctrlButtons.Length - 1) * gap;
            int navWidth = (clientW - left * 2 - ctrlBlockWidth - gap * 2
                            - gap * (navButtons.Length - 1)) / navButtons.Length;
            if (navWidth < navMinWidth) navWidth = navMinWidth;

            int x = left;
            foreach (Button btn in navButtons)
            {
                if (btn == null) continue;
                btn.Location = new System.Drawing.Point(x, top);
                btn.Size = new System.Drawing.Size(navWidth, height);
                x += navWidth + gap;
            }

            // 2) 开始 / 暂停 / 停止：贴右边，空间实在不够时紧跟在导航按钮后面（不重叠）
            int ctrlX = Math.Max(x + gap, clientW - left - ctrlBlockWidth);
            foreach (Button btn in ctrlButtons)
            {
                if (btn == null) continue;
                btn.Location = new System.Drawing.Point(ctrlX, top);
                btn.Size = new System.Drawing.Size(ctrlWidth, height);
                ctrlX += ctrlWidth + gap;
            }

            // 3) 页面承载区：下方铺满，页面（Dock=Fill）跟着一起缩放
            int pageTop = top + height + Ui(PageTopGap);
            int pageMargin = Ui(PageMargin);
            panel1.AutoSize = false;          // 关闭 AutoSize，否则会把窗口顶回去
            panel1.Location = new System.Drawing.Point(pageMargin, pageTop);
            panel1.Size = new System.Drawing.Size(
                Math.Max(320, clientW - pageMargin * 2),
                Math.Max(200, clientH - pageTop - Ui(PageBottomMargin)));
        }

        /// <summary>
        /// 初始尺寸收敛到当前屏幕的可用区域：设计尺寸 2136×1460 会超出 1080p 屏，
        /// 超出部分下拉也看不到，这里先缩到屏幕内，再按缩放后的尺寸排版一次。
        /// </summary>
        private void FitToWorkingArea()
        {
            System.Drawing.Rectangle wa = Screen.FromControl(this).WorkingArea;

            int w = Math.Min(Width, wa.Width);
            int h = Math.Min(Height, wa.Height);
            if (w != Width || h != Height)
            {
                Size = new System.Drawing.Size(w, h);
            }

            LayoutResponsive();
        }

        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 先摘事件，避免退出过程中设置页或定时器再回调进来
            SettingsConfigHelper.Saved -= OnSettingsSaved;
            PermissionManager.Changed -= OnPermissionChanged;
            _statusTimer.Tick -= StatusTimer_Tick;
            _statusTimer.Stop();

            ShutdownProtocols();

            // 释放工厂缓存里的所有内嵌页面（含未被 panel1 承载的）
            FormFactory.CloseAll();

            base.OnFormClosing(e);
        }

        #endregion

        #region 6. 页面初始化与切换

        /// <summary>
        /// 统一初始化全部窗口单例：一级页面 8 个 + 二级子页面 31 个，每个类型进程内只创建一个实例。
        /// 预建的目的：
        ///   1）用户第一次点按钮时不用再等构造函数跑（设置页要读 json、页面要建表格列）；
        ///   2）启动阶段就能把“某个页面构造异常”记进日志，而不是等用户点到才崩；
        ///   3）页面互相引用的都是同一份实例，不存在“A 页数据与 B 页不一致”。
        /// </summary>
        private void InitializePages()
        {
            try
            {
                int topCreated = InitializePageSet(TopPageTypes, "一级页面");
                int subCreated = InitializePageSet(SubPageTypes, "二级子页面");

                LogHelper.Info(string.Format(
                    "页面初始化完成：一级 {0} 个（本次新建 {1}），二级 {2} 个（本次新建 {3}），" +
                    "全部由 FormFactory 进程级缓存托管，配置：{4}",
                    TopPageTypes.Length, topCreated, SubPageTypes.Length, subCreated,
                    SettingsConfigHelper.FilePath), LogPage);
            }
            catch (Exception ex)
            {
                // 初始化失败不影响协议启动，点按钮时还会从单例入口再取一次
                LogHelper.Error(ex, "页面单例初始化失败", LogPage);
            }
        }

        /// <summary>
        /// 按类型表逐个取单例（不存在则由工厂创建）。单个页面构造失败只跳过它自己，
        /// 不连累后面的页面，也不让主窗体打不开。
        /// </summary>
        /// <param name="pageTypes">页面类型表</param>
        /// <param name="label">日志分组名</param>
        /// <returns>本次真正新建的页面数量</returns>
        private static int InitializePageSet(Type[] pageTypes, string label)
        {
            if (pageTypes == null) return 0;

            int created = 0;

            foreach (Type pageType in pageTypes)
            {
                if (pageType == null) continue;

                try
                {
                    // 已被其它页面构造时带起来的，不再重复取
                    if (FormFactory.IsInstanceCreated(pageType)) continue;

                    if (FormFactory.GetInstance(pageType) != null) created++;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, label + "初始化失败：" + pageType.Name, LogPage);
                }
            }

            return created;
        }

        /// <summary>
        /// 把指定页面显示到 panel1。已经在 panel1 里的页面直接置前，不再清空重加，避免切换闪烁。
        /// </summary>
        private void ShowPage(Control page)
        {
            if (IsDisposed || panel1 == null || panel1.IsDisposed) return;

            if (page == null || page.IsDisposed)
            {
                LogHelper.Warn("页面实例未初始化，忽略本次切换", LogPage);
                return;
            }

            // 权限门：一级页面也过一遍（FormFactory 里已经有一道，这里保证“无权页面绝不占据 panel1”）
            if (!PermissionManager.CanOpenPage(page.GetType()))
            {
                PermissionKey? need = PermissionManager.PagePermission(page.GetType());
                LogHelper.Warn("权限不足，拒绝切换到页面：" + page.GetType().Name +
                               (need.HasValue ? "（需要 " + PermissionManager.PermissionText(need.Value) + "）" : string.Empty),
                               LogPage);

                // 已经在承载区里的无权页面（例如刚退出登录）先退回首页，再提示
                Control home = HomePage;
                if (page != home && home != null && !home.IsDisposed)
                {
                    FormFactory.ShowInstanceInContainer(panel1, home);
                }

                PermissionManager.NotifyDenied(page.GetType());
                return;
            }

            if (page.Parent == panel1)
            {
                page.BringToFront();
                return;
            }

            FormFactory.ShowInstanceInContainer(panel1, page);
        }

        /// <summary>泛型导航：没建过就由 FormFactory 创建，建过就切回来</summary>
        public void NavigateTo<T>() where T : Control, new()
        {
            ShowPage(FormFactory.GetInstance<T>());
        }

        /// <summary>
        /// 把子页面显示到指定容器（一般是父页面的 splitContainer1.Panel2）。
        /// 同一类型的子页面始终是同一实例，反复调用只是切换显示。
        /// </summary>
        public void NavigateToSubPage<T>(Control container) where T : Control, new()
        {
            FormFactory.ShowInContainer(container, typeof(T));
        }

        #endregion

        #region 7. 协议装配

        /// <summary>
        /// 按固定顺序装配各协议，每一步独立 try/catch，单项失败不影响其它协议。
        /// 顺序：日志 → 数据库 → 设备台账 → 应用设置 → S7 → TCP → TCP 回调 → HTTPS → MQTT。
        /// </summary>
        private void InitProtocols()
        {
            // 设置已在 OnLoad 读过；这里兜底一次（例如设置页保存后单独重建协议栈的场景）
            if (_settings == null) _settings = LoadSettingsSafe();

            // 标题、日志根目录、10 个日志分类名都来自配置，必须先落到字段上再开日志
            ApplyBaseSettings(_settings);

            // 第一步就把日志目录和各协议的日志分类定下来，后面所有初始化异常都能落到对应文件夹
            InitLogging();

            LogHelper.Info("================ 程序启动 ================", LogComm);

            RuntimeSettings settings = _settings;

            InitDatabase();           // 1. 数据库（FreeSqlHelper）
            InitDevice();             // 2. 设备台账（ApplySettings 的回退依赖它）
            ApplySettings(settings);  // 3. 把设置落到字段
            InitS7();                 // 4. S7 连接参数（S7PlcHelper）
            StartTcpServer();         // 5. TCP 监听（TcpSocketHelper）
            InitTcpEvents();          // 6. TCP 客户端 / 收包回调（写 Logs\TCP）
            InitHttp();               // 7. HTTPS（HttpsHelper）
            InitMqtt();               // 8. MQTT（MqttHelper）

            RefreshStatusLabels();
        }

        /// <summary>
        /// 把「系统设置」分节里跟界面、日志有关的值落到静态字段：
        /// 窗口标题、日志根目录、10 个日志分类名。现场改名不用重新编译。
        /// </summary>
        private static void ApplyBaseSettings(RuntimeSettings s)
        {
            if (s == null) return;

            if (!string.IsNullOrWhiteSpace(s.AppTitle)) _appTitle = s.AppTitle.Trim();
            if (!string.IsNullOrWhiteSpace(s.LogRootFolder)) LogRoot = s.LogRootFolder.Trim();

            LogDb = Pick(s.LogCategoryDb, "Database");
            LogPlc = Pick(s.LogCategoryPlc, "PLC");
            LogTcp = Pick(s.LogCategoryTcp, "TCP");
            LogMqtt = Pick(s.LogCategoryMqtt, "MQTT");
            LogHttp = Pick(s.LogCategoryHttp, "HTTP");
            LogComm = Pick(s.LogCategoryComm, "Communication");
            LogSettings = Pick(s.LogCategorySettings, "Settings");
            LogDevice = Pick(s.LogCategoryDevice, "Device");
            LogPage = Pick(s.LogCategoryPage, "Page");
            LogProd = Pick(s.LogCategoryProd, "Production");
        }

        /// <summary>
        /// 日志初始化：Logs 根目录设在 exe 目录下（即项目输出目录），各协议各占一个子文件夹，
        /// 文件名由 LogHelper 按日期生成（yyyyMMdd.log）。
        /// </summary>
        private void InitLogging()
        {
            try
            {
                LogHelper.BaseLogRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogRoot);

                // 各协议内部的异常也落到自己的文件夹，不混进默认的 System
                S7PlcHelper.LogCategory = LogPlc;
                TcpSocketHelper.LogCategory = LogTcp;
                HttpsHelper.LogCategory = LogHttp;

                LogHelper.Info("日志根目录：" + LogHelper.BaseLogRoot +
                               "（按连接分文件夹，文件名按日期 yyyyMMdd 命名）", LogComm);
            }
            catch (Exception ex)
            {
                // 日志目录不可写时仍要保证程序能启动
                LogHelper.Error(ex, "日志目录初始化失败", LogComm);
            }
        }

        /// <summary>
        /// 把设置快照落到实际使用的字段上。
        /// PLC 参数取设置页的值；设置页没填时回退设备台账，避免旧配置直接连不上。
        /// 调用前必须已执行 InitDevice()，否则回退拿不到设备。
        /// </summary>
        private void ApplySettings(RuntimeSettings settings)
        {
            if (settings == null) settings = new RuntimeSettings();
            _settings = settings;

            if (settings.AddedKeys != null && settings.AddedKeys.Length > 0)
            {
                LogHelper.Warn("配置文件缺少 " + settings.AddedKeys.Length + " 项，已按默认值补写：" +
                               string.Join("、", settings.AddedKeys), LogSettings);
            }

            // PLC 参数：设置页为空才回退台账，避免覆盖用户明确填写的值
            string ip = settings.PlcIp;
            int rack = settings.PlcRack;
            int slot = settings.PlcSlot;

            if (string.IsNullOrWhiteSpace(ip) && _currentDevice != null)
            {
                ip = _currentDevice.IpAddress;
                rack = _currentDevice.RackNo;
                slot = _currentDevice.SlotNo;
                LogHelper.Warn("设置页未配置 PLC IP，回退使用设备台账参数：" + ip, LogPlc);
            }

            _plcIp = ip == null ? string.Empty : ip.Trim();
            _plcRack = rack;
            _plcSlot = slot;

            // CPU 型号来自设备台账；没有设备时保留配置里的默认型号
            _plcCpu = _currentDevice == null ? settings.DefaultPlcCpuCode : _currentDevice.CpuType;

            // 上位机 TCP 监听地址
            _listenIp = settings.ListenIp;
            _listenPort = settings.ListenPort;

            // 状态栏刷新周期跟着配置文件走（配置了非法值就沿用当前间隔）
            if (_statusTimer != null && settings.StatusRefreshMs > 0)
                _statusTimer.Interval = settings.StatusRefreshMs;

            // S7 是固定 102 端口的协议：配置填了别的值只提醒，不偷偷改
            if (settings.PlcEnabled && settings.PlcPort != S7FixedPort)
            {
                LogHelper.Warn("配置文件里的 PLC 端口是 " + settings.PlcPort +
                               "，S7 协议固定使用 102，请确认真实需求（当前仍按 102 连接）", LogPlc);
            }

            LogHelper.Info("运行参数：" + settings.Describe(), LogSettings);

            // 再按分节打印一份“从配置文件读到的通讯参数”，方便现场对着配置文件排错
            LogCommSettings(settings);
        }

        /// <summary>
        /// 把配置里各协议的关键参数逐项写进启动日志。
        /// 这些值全部来自 SettingsConfig.json（缺键已在 Load 时按默认值补写），代码里没有硬编码。
        /// </summary>
        private void LogCommSettings(RuntimeSettings s)
        {
            if (s == null) return;

            LogHelper.Info(string.Format(
                "PLC：启用={0} 型号={1} IP={2} 机架={3} 槽={4} 端口={5} 读周期={6}ms 写周期={7}ms 超时={8}ms 重连={9}s DB(写控制/读状态/工艺)={10}/{11}/{12}",
                s.PlcEnabled, s.PlcModel, s.PlcIp, s.PlcRack, s.PlcSlot, s.PlcPort,
                s.PlcReadCycleMs, s.PlcWriteCycleMs, s.PlcTimeoutMs, s.PlcReconnectSec,
                s.DbWriteControl, s.DbReadStatus, s.DbProcessParam), LogPlc);

            LogHelper.Info(string.Format("上位机TCP：监听={0}:{1} 心跳={2}s",
                s.ListenIp, s.ListenPort, s.TcpHeartbeatSec), LogTcp);

            LogHelper.Info(string.Format(
                "焊机：启用={0} 方式={1} 串口={2} 波特率={3} 数据位={4} 停止位={5} 校验={6} 协议={7} 站号={8} 超时={9}ms 重试={10}",
                s.WeldEnabled, s.WeldConnMode, s.WeldComPort, s.WeldBaudRate, s.WeldDataBits, s.WeldStopBits,
                s.WeldParity, s.WeldProtocol, s.WeldStation, s.WeldTimeoutMs, s.WeldRetry), LogComm);

            LogHelper.Info(string.Format("扫码枪：启用={0} 串口={1} 波特率={2} 结束符={3} 超时={4}ms",
                s.ScannerEnabled, s.ScannerComPort, s.ScannerBaudRate, s.ScannerTerminator, s.ScannerTimeoutMs), LogComm);

            LogHelper.Info(string.Format("上位系统MES：启用={0} 协议={1} {2}:{3} 从站={4} 轮询={5}ms 心跳={6}s",
                s.MesEnabled, "Modbus TCP", s.MesIp, s.MesPort, s.MesSlaveId,
                s.MesPollMs, s.MesHeartbeatSec), LogComm);

            LogHelper.Info(string.Format("通用：通讯日志={0} 日志级别={1} 断线缓存={2} 自动重连={3} 状态刷新={4}ms UserAgent={5}",
                s.CommLog, s.LogLevel, s.BufferCount, s.AutoReconnect, s.StatusRefreshMs, s.UserAgent), LogComm);
        }

        /// <summary>
        /// 表结构自检：把系统用到的表逐个检查，缺哪张补哪张。
        /// 只建缺失的表，不重建已有表——SQLite 重建表要“删旧表”，
        /// 库里有视图（v_weld_record）引用时会直接报错中断，还会把数据丢在 _FreeSqlTmp_ 里。
        /// </summary>
        private void EnsureDatabaseTables()
        {
            if (!FreeSQLHelper.IsInitialized) return;

            Type[] tables =
            {
                typeof(Device), typeof(Line), typeof(Station), typeof(User), typeof(Role),
                typeof(LoginLog), typeof(OperateLog), typeof(SysConfig),
                typeof(Product), typeof(Recipe), typeof(RecipeParam),
                typeof(WeldTask), typeof(WeldRecord), typeof(WeldCurve), typeof(Alarm),
                typeof(AlarmGuide), typeof(PlcPoint), typeof(Part),
                typeof(PressureCurve), typeof(PressureCurvePoint), typeof(SfcMessage),
                typeof(TraceCode), typeof(TraceLog)
            };

            int created = 0;
            var failed = new List<string>();

            foreach (Type type in tables)
            {
                try
                {
                    if (FreeSQLHelper.EnsureTable(type)) created++;
                }
                catch (Exception ex)
                {
                    failed.Add(FreeSQLHelper.GetTableName(type) + "：" + ex.Message);
                }
            }

            if (created > 0)
                LogHelper.Info("表结构自检：补齐 " + created + " 张缺失的表", LogDb);

            if (failed.Count > 0)
                LogHelper.Warn("表结构自检：以下表未建成，相关页面可能查询失败\r\n  " +
                               string.Join("\r\n  ", failed.ToArray()), LogDb);
        }

        /// <summary>
        /// 数据库：SQLite + FreeSql。文件路径、连接超时、是否自动建表全部取自
        /// “系统设置 → 通讯设置 → 数据库”，相对路径按 exe 所在目录解析。
        /// 失败即视为不可开始生产，直接提示用户去设置页改。
        /// </summary>
        private void InitDatabase()
        {
            try
            {
                if (!_settings.DbEnabled)
                {
                    _dbReady = false;
                    _dbFileInUse = string.Empty;
                    LogHelper.Warn("设置页已停用数据库，跳过初始化", LogDb);
                    return;
                }

                string dbFile = _settings.ResolveDbFile();
                if (!File.Exists(dbFile))
                    throw new FileNotFoundException("数据库文件不存在：" + dbFile);

                // SQL 日志：仅“通讯日志”打开且日志级别为 Debug 时记录，避免生产环境日志暴涨
                bool logSql = _settings.CommLog &&
                              string.Equals(_settings.LogLevel, "Debug", StringComparison.OrdinalIgnoreCase);

                // 连接串与设置页“测试连接”用同一个拼串方法，保证测什么就连什么
                FreeSQLHelper.Init(_settings.BuildDbConnectionString(), DataType.Sqlite,
                    _settings.DbAutoSync,
                    logSql ? (Action<string>)(sql => LogHelper.Info("[SQL] " + sql, LogDb)) : null);

                _dbReady = FreeSQLHelper.IsInitialized;
                _dbFileInUse = dbFile;

                // 表结构自检：新库/新版本上线时只补建缺失的表，已有表一律不动
                EnsureDatabaseTables();

                LogHelper.Info("数据库初始化完成：" + dbFile +
                               "（超时 " + _settings.DbTimeoutSec + " 秒，" +
                               (_settings.DbAutoSync ? "自动建表" : "不自动建表") +
                               (logSql ? "，SQL 日志开启" : "，SQL 日志关闭") + "）", LogDb);
            }
            catch (Exception ex)
            {
                _dbReady = false;
                _dbFileInUse = string.Empty;
                LogHelper.Error(ex, "数据库初始化失败", LogDb);

                MessageBox.Show(
                    "数据库初始化失败，程序无法开始生产。\r\n" + ex.Message +
                    "\r\n\r\n请到「系统设置 → 通讯设置 → 数据库」检查文件路径与超时设置。",
                    "初始化", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>设备台账：取第一条启用的设备，通讯参数以台账为准</summary>
        private void InitDevice()
        {
            _currentDevice = null;

            if (!_dbReady) return;

            try
            {
                _currentDevice = (FreeSQLHelper.GetList<Device>(d => d.Enable, d => d.Id) ??
                                  Enumerable.Empty<Device>())
                    .FirstOrDefault();

                if (_currentDevice == null)
                {
                    LogHelper.Warn("tb_device 中没有启用的设备，请先在设备台账中配置", LogDevice);
                    return;
                }

                LogHelper.Info(string.Format("加载设备：{0}（{1}）{2}:{3}，协议={4}，CPU={5}",
                    _currentDevice.DeviceCode,
                    _currentDevice.DeviceName,
                    _currentDevice.IpAddress,
                    _currentDevice.Port,
                    ((LinkProtocol)_currentDevice.Protocol).ToText(),
                    ((S7CpuType)_currentDevice.CpuType).ToText()), LogDevice);
            }
            catch (Exception ex)
            {
                _currentDevice = null;
                LogHelper.Error(ex, "读取设备台账失败", LogDevice);
            }
        }

        /// <summary>
        /// S7：只设置连接参数（含读写超时），真正连接放在「开始」按钮，避免启动时卡界面。
        /// 各页面读写 PLC 时只看 S7PlcHelper.IsConnected()，连接从一开始就由这里统一管起来。
        /// </summary>
        private void InitS7()
        {
            try
            {
                if (!_settings.PlcEnabled)
                {
                    LogHelper.Warn("设置页已停用 PLC 通讯，跳过 S7 初始化", LogPlc);
                    return;
                }

                if (string.IsNullOrWhiteSpace(_plcIp))
                {
                    // 清掉旧的连接参数，保证页面读到的“未连接”是真实状态，而不是沿用上一次的 IP
                    S7PlcHelper.Configure(string.Empty, 0, 0, _plcCpu, PlcTimeoutMs);
                    LogHelper.Warn("PLC 未配置 IP 地址（设置页与设备台账均为空），跳过 S7 初始化", LogPlc);
                    return;
                }

                ApplyPlcEndpoint();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "S7 参数初始化失败", LogPlc);
            }
        }

        /// <summary>
        /// 把当前生效的 PLC 连接参数（IP / 端口 / 机架 / 槽号 / CPU 型号 / 超时）交给 S7PlcHelper。
        /// 启动、开始生产前、设置保存后三处都走这里，避免各写一份导致参数（尤其超时与端口）不一致。
        /// </summary>
        private void ApplyPlcEndpoint()
        {
            S7PlcHelper.Configure(_plcIp, _plcRack, _plcSlot, _plcCpu, PlcTimeoutMs, _settings.PlcPort);

            LogHelper.Info(string.Format("S7 参数已生效：{0}:{1} Rack={2} Slot={3} CPU={4} 超时={5}ms 重连={6}s",
                _plcIp, _settings.PlcPort, _plcRack, _plcSlot, ((S7CpuType)_plcCpu).ToText(), PlcTimeoutMs,
                _settings.PlcReconnectSec), LogPlc);
        }

        /// <summary>
        /// TCP 监听：先停旧监听再按当前设置启动（StopServer 幂等，未启动时什么也不做）。
        /// 启动失败只记日志，不影响主界面和其它协议（常见原因是端口被占用）。
        /// </summary>
        private void StartTcpServer()
        {
            _tcpReady = false;

            try
            {
                TcpSocketHelper.StopServer();

                IPAddress address;
                if (!IPAddress.TryParse(_listenIp, out address))
                    throw new FormatException("监听 IP 格式不正确：" + _listenIp);

                TcpSocketHelper.StartServer(address.ToString(), _listenPort);
                _tcpReady = true;

                LogHelper.Info(string.Format("TCP 监听已启动：{0}:{1}", _listenIp, _listenPort), LogTcp);
            }
            catch (Exception ex)
            {
                _tcpReady = false;
                LogHelper.Error(ex, string.Format("TCP 监听启动失败（{0}:{1}）", _listenIp, _listenPort), LogTcp);
            }
        }

        /// <summary>HTTPS：HttpClient 是懒加载静态实例，这里只设超时与公共请求头</summary>
        private void InitHttp()
        {
            try
            {
                HttpsHelper.SetTimeout(_settings.UploadTimeoutSec);

                // User-Agent 也取自配置（通讯设置.通用.UserAgent），不写死在代码里
                HttpsHelper.SetCommonHeader("User-Agent",
                    string.IsNullOrWhiteSpace(_settings.UserAgent)
                        ? RuntimeSettings.DefaultUserAgent
                        : _settings.UserAgent);

                LogHelper.Info("HTTPS 客户端初始化完成，超时 " + _settings.UploadTimeoutSec + " 秒，上传地址 " +
                               (_settings.UploadEnabled ? _settings.UploadUrl : "未启用"), LogHttp);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "HTTPS 客户端初始化失败", LogHttp);
            }
        }

        /// <summary>
        /// 挂接 TCP 服务端回调：客户端上下线与收到的报文都记到 Logs\TCP。
        /// 回调由 TcpSocketHelper 的工作线程触发，这里只写日志、不改界面（界面由定时器刷新）。
        /// </summary>
        private void InitTcpEvents()
        {
            if (_tcpCallbacksBound) return;

            TcpSocketHelper.OnClientConnected = client =>
            {
                LogHelper.Info("TCP 客户端接入：" + DescribeTcpClient(client) +
                               "，当前在线 " + TcpSocketHelper.GetConnectedClientCount() + " 个", LogTcp);
            };

            TcpSocketHelper.OnServerReceiveMessage = (client, message) =>
            {
                // 收包日志可能很密，受“通讯日志”开关控制
                if (!_settings.CommLog) return;

                LogHelper.Info("TCP 收到 [" + DescribeTcpClient(client) + "] " +
                               Shorten(message, LogPayloadLimit), LogTcp);
            };

            TcpSocketHelper.OnClientDisconnected = client =>
            {
                LogHelper.Warn("TCP 客户端断开：" + DescribeTcpClient(client) +
                               "，当前在线 " + TcpSocketHelper.GetConnectedClientCount() + " 个", LogTcp);
            };

            _tcpCallbacksBound = true;
            LogHelper.Info("TCP 回调已挂接（接入 / 断开 / 收包均写入 Logs\\" + LogTcp + "）", LogTcp);
        }

        #endregion

        #region 8. MQTT 客户端

        /// <summary>
        /// MQTT 初始化：从「通讯设置.MQTT」读参数（缺键由 MqttConfig.Load 自动补建），
        /// 建好客户端后挂事件、后台连接，不阻塞界面启动。
        /// 参数签名未变则沿用现有连接，避免无关设置保存也触发重连。
        /// </summary>
        /// <param name="config">已读好的配置；null 时内部重新读取</param>
        private void InitMqtt(MqttConfig config = null)
        {
            try
            {
                if (config == null) config = MqttConfig.Load();
                _mqttConfig = config;

                if (config.AddedKeys != null && config.AddedKeys.Length > 0)
                {
                    LogHelper.Info("MQTT 配置缺少 " + config.AddedKeys.Length + " 项，已按默认值补写：" +
                                   string.Join("、", config.AddedKeys), LogMqtt);
                }

                string error = config.Validate();
                if (!string.IsNullOrEmpty(error))
                    LogHelper.Warn("MQTT 参数待修正：" + error + "（仍按当前值尝试连接）", LogMqtt);

                // 连接签名一致且客户端还在，说明参数没变，直接复用
                string signature = BuildMqttSignature(config);
                if (_mqtt != null && signature == _mqttSignature)
                {
                    RefreshStatusLabels();
                    return;
                }

                // 参数变了：先摘引用再释放，避免旧连接和事件残留在界面上
                DisposeMqtt();
                _mqttSignature = signature;

                if (!config.Enabled)
                {
                    LogHelper.Warn("设置已停用 MQTT 通讯，跳过初始化", LogMqtt);
                    RefreshStatusLabels();
                    return;
                }

                MqttHelper mqtt = new MqttHelper(config, true);
                mqtt.Connected += Mqtt_Connected;
                mqtt.Disconnected += Mqtt_Disconnected;
                mqtt.Error += Mqtt_Error;
                mqtt.MessageReceived += Mqtt_MessageReceived;

                _mqtt = mqtt;
                _mqttStopped = false;   // 新建连接即视为“已恢复”

                LogHelper.Info("MQTT 参数就绪：" + config.Describe(), LogMqtt);

                // 订阅主题（通讯设置.MQTT.订阅主题）由 MqttHelper 连接成功后自动完成，
                // 这里不重复 SubscribeAll，避免同一主题订阅两次。
                ConnectMqttInBackground(mqtt, config);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "MQTT 初始化失败", LogMqtt);
            }
        }

        /// <summary>
        /// 后台发起 MQTT 连接。失败原因与后续每次重连都由 MqttHelper 自己写日志（一行一条），
        /// 这里只负责发起首次连接，并在客户端已被替换时安静退出。
        /// </summary>
        private void ConnectMqttInBackground(MqttHelper mqtt, MqttConfig config)
        {
            if (mqtt == null) return;

            Task.Run(() =>
            {
                try
                {
                    if (!ReferenceEquals(_mqtt, mqtt)) return;   // 期间被重新初始化过

                    if (!mqtt.Connect() && ReferenceEquals(_mqtt, mqtt))
                    {
                        LogHelper.Info("MQTT 首次连接未建立，后台每 " + config.ReconnectSeconds +
                                       " 秒自动重试（Broker 未启动时会持续显示离线）", LogMqtt);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "MQTT 连接线程异常", LogMqtt);
                }
            });
        }

        /// <summary>释放当前 MQTT 客户端（先摘引用再释放，避免事件线程拿到半死对象）</summary>
        private void DisposeMqtt()
        {
            MqttHelper old = _mqtt;
            _mqtt = null;
            if (old == null) return;

            try
            {
                old.Dispose();       // 释放日志由 MqttHelper.Dispose 负责，这里不重复写
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "释放 MQTT 客户端失败", LogMqtt);
            }
        }

        /// <summary>用参数拼一个签名，设置页保存后比对它决定是否需要重连</summary>
        private static string BuildMqttSignature(MqttConfig config)
        {
            if (config == null) return string.Empty;

            string topics = config.SubscribeTopics == null
                ? string.Empty
                : string.Join(",", config.SubscribeTopics);

            return string.Join("|",
                config.Enabled, config.Server, config.Port, config.ClientId,
                config.Username, config.Password, config.KeepAliveSeconds,
                config.CleanSession, config.UseTls, config.SubscribeQos, topics);
        }

        /// <summary>只处理当前客户端的事件，旧客户端释放过程中的残留事件直接忽略</summary>
        private bool IsCurrentMqtt(object sender)
        {
            return sender != null && ReferenceEquals(sender, _mqtt);
        }

        private void Mqtt_Connected(object sender, EventArgs e)
        {
            if (!IsCurrentMqtt(sender)) return;

            MqttConfig config = _mqttConfig;
            LogHelper.Info("MQTT 已连接：" +
                           (config == null
                               ? "参数未知"
                               : config.Server + ":" + config.Port + " ClientId=" + config.ClientId),
                           LogMqtt);

            RefreshStatusLabels();
            ShowStatus("MQTT 已连接");
        }

        private void Mqtt_Disconnected(object sender, EventArgs e)
        {
            if (!IsCurrentMqtt(sender)) return;

            MqttConfig config = _mqttConfig;

            // 具体断开原因由 MqttHelper 写入同一文件夹，这里只记一条状态，便于扫日志定位
            LogHelper.Warn("MQTT 状态：离线" +
                           (config != null && config.AutoReconnect
                               ? "（自动重连已开启，间隔 " + config.ReconnectSeconds + " 秒）"
                               : "（自动重连未开启）"), LogMqtt);

            RefreshStatusLabels();
        }

        private void Mqtt_Error(object sender, MqttErrorEventArgs e)
        {
            if (!IsCurrentMqtt(sender) || e == null) return;

            // 连接失败属于可恢复场景（服务端没启动、网络未恢复都会这样，之后会自动重连），
            // 只记一行原因，不刷整段堆栈；其它操作失败保留堆栈，便于定位代码问题。
            if (string.Equals(e.Operation, "连接", StringComparison.Ordinal))
            {
                LogHelper.Warn("MQTT 连接失败：" +
                               (e.Exception == null ? "未知原因" : e.Exception.Message), LogMqtt);
                return;
            }

            LogHelper.Error(e.Exception, "MQTT " + e.Operation + " 失败", LogMqtt);
        }

        private void Mqtt_MessageReceived(object sender, MqttMessageEventArgs e)
        {
            if (!IsCurrentMqtt(sender) || e == null || !_settings.CommLog) return;

            LogHelper.Info(string.Format("MQTT 收到 [{0}] {1}（QoS={2}{3}）",
                e.Topic,
                Shorten(e.Payload, LogPayloadLimit),
                e.QualityOfServiceLevel,
                e.Retain ? "，保留消息" : string.Empty), LogMqtt);
        }

        #endregion

        #region 9. 对外通讯接口（带日志，供子页面调用）

        /// <summary>
        /// 发布 MQTT 消息（同步调用，内部由 MqttHelper 线程池投递），收发都记到 Logs\MQTT。
        /// 未连接时按配置进离线缓存并返回 false。
        /// </summary>
        public bool MqttPublish(string topic, string payload,
            MqttQosLevel qos = MqttQosLevel.AtLeastOnce, bool retain = false)
        {
            MqttHelper mqtt = _mqtt;

            if (mqtt == null)
            {
                LogHelper.Warn("MQTT 未初始化，消息未发送：" + topic, LogMqtt);
                return false;
            }

            bool ok = mqtt.Publish(topic, payload, qos, retain);

            if (ok)
            {
                LogHelper.Info(string.Format("MQTT 发布 [{0}] {1}（QoS={2}{3}）",
                    topic, Shorten(payload, LogPayloadLimit), qos, retain ? "，保留" : string.Empty), LogMqtt);
            }
            else
            {
                LogHelper.Warn("MQTT 发布未送达（可能已进离线缓存），主题：" + topic +
                               "，待发 " + mqtt.PendingCount + " 条", LogMqtt);
            }

            return ok;
        }

        /// <summary>广播给全部 TCP 客户端，并记录到 Logs\TCP</summary>
        public void TcpBroadcast(string message)
        {
            if (!_tcpReady)
            {
                LogHelper.Warn("TCP 监听未启动，广播取消：" + Shorten(message, 200), LogTcp);
                return;
            }

            try
            {
                TcpSocketHelper.Broadcast(message);
                LogHelper.Info("TCP 广播（在线 " + TcpSocketHelper.GetConnectedClientCount() +
                               " 个）：" + Shorten(message, LogPayloadLimit), LogTcp);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "TCP 广播失败", LogTcp);
            }
        }

        /// <summary>
        /// HTTPS POST JSON（对象自动序列化），地址、耗时、状态码与失败原因都记到 Logs\HTTP。
        /// tag 用于日志里区分业务（如“焊接记录上传”）。
        /// </summary>
        public HttpResult HttpPostJson(string url, object data, string tag = "上传")
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                LogHelper.Warn(tag + "：HTTPS 地址为空，请求取消", LogHttp);
                return new HttpResult { Success = false, Error = "地址为空" };
            }

            string json;
            try
            {
                // string 视为已序列化好的报文，其余对象统一走 JSON 序列化
                json = data is string ? (string)data : JsonConvert.SerializeObject(data);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, tag + "：请求体序列化失败", LogHttp);
                return new HttpResult { Success = false, Error = "序列化失败：" + ex.Message };
            }

            HttpResult result = HttpsHelper.PostJsonEx(url, json, _settings.UploadTimeoutSec);

            if (result.Success)
            {
                LogHelper.Info(string.Format("{0} 成功：POST {1}，状态码 {2}，耗时 {3}ms，响应 {4}",
                    tag, url, result.StatusCode, result.ElapsedMs, Shorten(result.Body, 500)), LogHttp);
            }
            else
            {
                LogHelper.Warn(string.Format("{0} 失败：POST {1}，状态码 {2}，耗时 {3}ms，原因 {4}",
                    tag, url, result.StatusCode, result.ElapsedMs, result.Error), LogHttp);
            }

            return result;
        }

        #endregion

        #region 10. 生产启停（开始 / 中断 / 停止 三键）

        #region 10.0 三键状态机（唯一以 _isRunning / _isPaused / _connecting 为准的地方）

        /*
         * 三键与状态的对应关系（Enabled / Text 全部由 UpdateStartButtons 一处算出，
         * 页面、状态栏、首页按钮只读 IsRunning / IsPaused，不各自维护一套判断）：
         *
         *   状态      开始                中断              停止
         *   已停止    可用「开始」        禁用              禁用
         *   连接中    禁用「连接中…」     禁用              可用「取消」= 取消本次连接
         *   运行中    禁用                可用「中断」      可用「停止」
         *   已中断    禁用                可用「继续」      可用「停止」
         *
         * 状态迁移只发生在本 region 的三个 Click 处理方法里：
         *   开始：已停止 → 连接中 → 运行中（失败 / 取消 → 回到已停止）
         *   中断：运行中 ↔ 已中断（PLC 连接始终不断，页面采集与报警继续）
         *   停止：连接中 = 取消；运行中 / 已中断 = 停机并断开 PLC
         */

        /// <summary>
        /// 按当前运行态刷新「开始 / 中断 / 停止」三个按钮的可用性与文字。
        /// 任何状态变化（进入连接、连接成功、连接失败、中断、继续、停止）都必须调用一次。
        /// </summary>
        private void UpdateStartButtons()
        {
            if (Startbutton == null || Stopbutton == null) return;

            bool running = _isRunning;
            bool paused = running && _isPaused;
            bool connecting = _connecting;

            // 注意：这里不再把“权限不足”做成置灰。
            // 置灰的按钮点不动、也不弹提示，现场只会觉得“按钮坏了”；
            // 所以三键始终按运行态启用，权限在 Click 入口用 EnsurePermission 拦一次并说明原因。

            // ① 开始：只有“已停止”可用。连接中 / 运行中 / 已中断一律禁用，
            //    已中断的恢复走「中断」按钮，避免两个入口都能恢复生产
            Startbutton.Enabled = !connecting && !running;
            Startbutton.Text = connecting ? "连接中..." : "开始";

            // ② 中断：运行中可用，文字随暂停态切换（中断 / 继续），一个按钮两个方向
            if (Pausebutton != null)
            {
                Pausebutton.Enabled = running && !connecting;
                Pausebutton.Text = paused ? "继续" : "中断";
            }

            // ③ 停止：连接中可用（取消连接）、运行中 / 已中断可用（停机）。
            //    连接中改叫“取消”，让现场明确这一步不会真的启动设备
            Stopbutton.Enabled = connecting || running;
            Stopbutton.Text = connecting ? "取消" : "停止";
        }

        #endregion

        #region 10.1 开始生产（PLC 连接入口）

        /// <summary>
        /// 开始生产：校验前置条件 → 后台连接 PLC（连接期间可取消）→ 成功后进入运行态。
        /// async void 只用于事件处理器；内部异常全部自行消化，不抛回消息循环。
        /// </summary>
        private async void Startbutton_Click(object sender, EventArgs e)
        {
            if (_shutdown || _isRunning || _connecting) return;

            // 权限：启停入口统一在这里拦一次（按钮已置灰，页面调用 RequestStartProduction 也要走这里）
            if (!EnsurePermission(PermissionKey.ProductionControl)) return;

            if (!CheckStartPreconditions()) return;

            // ---- 进入“连接中” ----
            _connecting = true;
            _startCancelled = false;
            UpdateStartButtons();
            ShowStatus("正在连接 PLC " + _plcIp + " ...");

            // ---- 后台连接（阻塞操作，不能放 UI 线程）----
            bool connected;
            try
            {
                connected = await Task.Run(() => S7PlcHelper.Connect());
            }
            catch (Exception ex)
            {
                connected = false;
                LogHelper.Error(ex, "PLC 连接异常", LogPlc);
            }
            finally
            {
                _connecting = false;
            }

            // 连接期间窗体可能已关闭，后续不再碰界面
            if (IsDisposed || _shutdown) return;

            // ---- 连接失败：区分“用户取消”和“真的连不上” ----
            if (!connected)
            {
                HandleConnectFailure();
                return;
            }

            // ---- 连接成功但用户中途点了停止：立刻断开，不进入运行态 ----
            if (_startCancelled)
            {
                DisconnectAfterCancel();
                return;
            }

            // ---- 进入运行态 ----
            EnterRunningState();
        }

        /// <summary>
        /// 开始前的本地校验：数据库、设备台账、协议类型、PLC 参数。
        /// 通过时顺便按最新配置重建 S7 参数，保证连的是设置页当前值。
        /// </summary>
        private bool CheckStartPreconditions()
        {
            if (!_dbReady)
            {
                return BlockStart(_settings.DbEnabled
                    ? "数据库未就绪，无法开始生产。\r\n请到「系统设置 → 通讯设置 → 数据库」用「测试连接」检查后重启程序。"
                    : "设置页已停用数据库，无法开始生产。");
            }

            if (_currentDevice == null)
            {
                return BlockStart("未找到启用的设备，请先在设备台账中配置。");
            }

            if ((LinkProtocol)_currentDevice.Protocol != LinkProtocol.S7)
            {
                return BlockStart("当前设备通讯协议为 " + ((LinkProtocol)_currentDevice.Protocol).ToText() +
                                  "，本版本仅实现 S7 连接。");
            }

            // 连接前重新取一次设置，保证用的是设置页最新保存的参数
            ApplySettings(LoadSettingsSafe());

            if (!_settings.PlcEnabled)
            {
                return BlockStart("设置页已停用 PLC 通讯，无法开始生产。");
            }

            if (string.IsNullOrWhiteSpace(_plcIp))
            {
                return BlockStart("PLC 未配置 IP 地址，请到「系统设置 → 通讯设置」中填写后保存。");
            }

            // 每次开始生产前都按最新参数重建一次（含超时），页面随后读到的就是这套连接
            ApplyPlcEndpoint();
            return true;
        }

        /// <summary>PLC 连接失败后的收尾：用户取消则静默，真失败则给出排查指引</summary>
        private void HandleConnectFailure()
        {
            UpdateStartButtons();
            RefreshStatusLabels();

            // 用户主动取消导致的失败，不弹错误框打扰
            if (_startCancelled)
            {
                ShowStatus("已取消连接");
                LogHelper.Info("连接过程中已取消（连接未建立）", LogPlc);
                return;
            }

            LogHelper.Warn("开始生产失败：PLC 连接失败 " + _plcIp + "，原因：" + S7PlcHelper.LastError, LogPlc);

            MessageBox.Show(
                "PLC 连接失败，请依次检查：\r\n" +
                "1. 网络是否通畅（可先 ping " + _plcIp + "）\r\n" +
                "2. IP、机架号、槽号是否与实物一致（当前 " + _plcIp +
                " Rack=" + _plcRack + " Slot=" + _plcSlot + "）\r\n" +
                "3. PLC 是否允许来自远程对象的 PUT/GET 访问\r\n\r\n" +
                "PLC 返回：" + (string.IsNullOrEmpty(S7PlcHelper.LastError) ? "（无详细信息）" : S7PlcHelper.LastError) + "\r\n" +
                "详细记录见 Logs 目录下的 PLC 日志。",
                "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>连接成功、但用户在连接期间点了“停止”：断开并回退到停止态</summary>
        private void DisconnectAfterCancel()
        {
            try
            {
                S7PlcHelper.Disconnect();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "取消连接时断开 PLC 失败", LogPlc);
            }

            UpdateStartButtons();
            RefreshStatusLabels();
            ShowStatus("已取消连接");
            LogHelper.Info("连接过程中已取消，PLC 已断开", LogPlc);
        }

        /// <summary>进入运行态：补启 TCP（启动时可能端口被占用没起来）、回写设备状态、写启停日志</summary>
        private void EnterRunningState()
        {
            // 启动时 TCP 没起来（端口占用等），这里顺手再试一次
            if (!_tcpReady) StartTcpServer();

            // 进入运行态一定不是暂停态：上一次停机没收干净也不会串到这个状态
            _isRunning = true;
            _isPaused = false;
            UpdateStartButtons();

            UpdateDeviceStatus(DeviceStatus.Running);
            WriteOperateLog("开始生产：连接设备 " + _currentDevice.DeviceName +
                            "（" + _plcIp + "）", true);

            RefreshStatusLabels();
            ShowStatus("已开始生产");
            LogHelper.Info("开始生产：" + _currentDevice.DeviceName + "（" + _plcIp + "）", LogProd);
        }

        #endregion

        #region 10.2 中断 / 继续（暂停生产，PLC 保持连接）

        /*
         * 中断 = 暂停生产，不是停机：
         *   · PLC 连接保持，不 Disconnect —— 页面上的曲线、输入输出监控、报警采集继续跑；
         *   · 设备状态回写 Online（在线但未生产），MES / 看板能区分“运行中”和“已中断”；
         *   · 不做任何 PLC 写操作，避免在暂停瞬间改变现场输出；
         *   · 恢复时先确认 PLC 仍在线，离线就走正常停机流程，不把界面留在“假运行”里。
         */

        /// <summary>
        /// 中断 / 继续：运行中 ↔ 已中断。
        /// 连接中或已停止时点它只给提示，不改变状态（按钮此时本来就是禁用的，这里做二次保护）。
        /// </summary>
        private void Pausebutton_Click(object sender, EventArgs e)
        {
            if (_shutdown) return;

            // 权限：中断 / 继续同样属于生产控制（停止是安全动作，不在此列）
            if (!EnsurePermission(PermissionKey.ProductionControl)) return;

            if (_connecting)
            {
                ShowStatus("正在连接 PLC，无法中断");
                return;
            }

            if (!_isRunning)
            {
                ShowStatus("当前未运行，无需中断");
                return;
            }

            if (_isPaused) ResumeProduction();
            else PauseProduction();
        }

        /// <summary>中断生产：只置暂停标志、回写设备状态，不动 PLC 连接</summary>
        private void PauseProduction()
        {
            if (!_isRunning || _isPaused) return;

            _isPaused = true;

            // 在线但未生产：页面与 MES 都能从状态字段看出“设备还在，生产暂停”
            UpdateDeviceStatus(DeviceStatus.Online);

            UpdateStartButtons();
            RefreshStatusLabels();
            ShowStatus("已中断生产（PLC 保持连接，采集与报警继续）");

            WriteOperateLog("中断生产：PLC 保持连接，采集与报警继续", true);
            LogHelper.Info("中断生产：PLC 保持连接 " + _plcIp, LogProd);
        }

        /// <summary>继续生产：清暂停标志、设备状态回到运行中；PLC 已掉线则直接停机</summary>
        private void ResumeProduction()
        {
            if (!_isRunning || !_isPaused) return;

            // 暂停期间 PLC 可能已经掉线（掉线检测会先停机，这里再兜一层）
            if (!S7PlcHelper.IsConnected())
            {
                StopProduction("继续生产前检测到 PLC 未连接");
                MessageBox.Show("PLC 连接已断开，无法继续生产，已自动停止。", "通讯中断",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isPaused = false;

            UpdateDeviceStatus(DeviceStatus.Running);

            UpdateStartButtons();
            RefreshStatusLabels();
            ShowStatus("已继续生产");

            WriteOperateLog("继续生产：恢复运行", true);
            LogHelper.Info("继续生产：PLC " + _plcIp, LogProd);
        }

        #endregion

        #region 10.3 停止生产（PLC 断开出口）

        /// <summary>
        /// 停止按钮：连接中 = 取消本次连接（按钮文字同步显示“取消”）；
        /// 运行中 / 已中断 = 正常停机，两条路径都不会留下半连接状态。
        /// </summary>
        private void Stopbutton_Click(object sender, EventArgs e)
        {
            // 连接中点“停止”等于取消本次连接
            if (_connecting)
            {
                _startCancelled = true;
                ShowStatus("正在取消连接...");
                return;
            }

            StopProduction("手动停止");
        }

        /// <summary>
        /// 停止生产（三键里唯一的断开出口，也是掉线自动停机的唯一入口）：
        /// 清运行态与暂停态 → 断开 PLC → 设备状态回写离线 → 按钮复位 → 提示与日志。
        /// </summary>
        private void StopProduction(string reason)
        {
            bool wasRunning = _isRunning;
            bool wasPaused = _isPaused;

            _isRunning = false;
            _isPaused = false;

            try
            {
                if (S7PlcHelper.IsConnected())
                    S7PlcHelper.Disconnect();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "断开 PLC 失败", LogPlc);
            }

            UpdateDeviceStatus(DeviceStatus.Offline);

            if (wasRunning)
                WriteOperateLog("停止生产：" + reason + (wasPaused ? "（由中断态停止）" : string.Empty), true);

            UpdateStartButtons();
            RefreshStatusLabels();
            ShowStatus("已停止：" + reason);

            if (wasRunning)
                LogHelper.Info("停止生产：" + reason + (wasPaused ? "（由中断态停止）" : string.Empty), LogProd);
        }

        #endregion

        #endregion

        #region 11. 状态刷新（状态定时器 + 顶部状态栏）

        /// <summary>
        /// 状态定时器：始终刷新状态栏；运行中 / 已中断都检测 PLC 掉线，掉线立即停机并提示。
        /// 掉线判定只看 S7PlcHelper.IsConnected()：任何一次读写异常导致 socket 断开后，
        /// 该方法立刻返回 false，不需要额外探活报文。
        /// </summary>
        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            if (IsDisposed || _shutdown) return;

            RefreshStatusLabels();

            // 连接中不做掉线判定：此时连接失败由开始流程（HandleConnectFailure）自己处理
            if (!_isRunning || _connecting || S7PlcHelper.IsConnected()) return;

            // 停机前先把原因取出来，停机过程会断开连接、清掉部分现场信息
            string detail = S7PlcHelper.LastError;
            LogHelper.Warn("检测到 PLC 连接断开，自动停止生产。" + S7PlcHelper.Describe(), LogPlc);

            StopProduction(_isPaused ? "PLC 连接断开（中断态）" : "PLC 连接断开");

            MessageBox.Show("PLC 连接已断开，已自动停止生产。\r\n\r\n" +
                            (string.IsNullOrEmpty(detail) ? "未记录到具体原因。" : "最后一次通讯错误：" + detail),
                "通讯中断", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- 指示档位：决定文字颜色 ----------

        /// <summary>
        /// 状态档位：Ok=绿（在线可用）、Bad=红（离线异常）、Warn=黄（未配置/连接中）、Off=灰（未启用）。
        /// 公开出来是为了让首页「通讯助手」等页面复用同一套判定，不必各自写一遍颜色逻辑。
        /// </summary>
        public enum StatusLevel
        {
            Off,
            Ok,
            Warn,
            Bad
        }

        private static readonly System.Drawing.Color StatusOk = System.Drawing.Color.FromArgb(0, 150, 60);
        private static readonly System.Drawing.Color StatusBad = System.Drawing.Color.FromArgb(210, 30, 30);
        private static readonly System.Drawing.Color StatusWarn = System.Drawing.Color.FromArgb(190, 130, 0);
        private static readonly System.Drawing.Color StatusOff = System.Drawing.Color.FromArgb(120, 120, 120);

        /// <summary>档位 → 颜色</summary>
        public static System.Drawing.Color ColorOf(StatusLevel level)
        {
            switch (level)
            {
                case StatusLevel.Ok: return StatusOk;
                case StatusLevel.Warn: return StatusWarn;
                case StatusLevel.Bad: return StatusBad;
                default: return StatusOff;
            }
        }

        /// <summary>
        /// 一行协议/设备状态：状态栏与首页「通讯助手」共用同一份数据，避免两处判定写歪。
        /// </summary>
        public sealed class ProtocolStatusRow
        {
            /// <summary>项目名：运行状态 / 数据库 / 设备 / PLC / TCP / MQTT / 上传 / 焊机 / 扫码枪 / MES</summary>
            public string Name { get; set; }

            /// <summary>状态栏文字（已含 ● 符号与关键地址），如 “● PLC 192.168.0.10 在线”</summary>
            public string BarText { get; set; }

            /// <summary>状态短语：运行中 / 在线 / 离线 / 未启用 / 未配置 / 已停止…</summary>
            public string State { get; set; }

            /// <summary>地址或参数摘要：IP:端口、COM3 115200、数据库文件路径等</summary>
            public string Address { get; set; }

            /// <summary>档位（决定颜色）</summary>
            public StatusLevel Level { get; set; }

            /// <summary>悬停与“详情”面板用的完整说明</summary>
            public string Detail { get; set; }
        }

        /// <summary>
        /// 采集当前各协议与设备的状态（只读字段，不碰控件，任意线程可调用）。
        /// 状态栏 ApplyStatusLabels 与首页通讯助手都消费这一份数据。
        /// </summary>
        public IList<ProtocolStatusRow> GetProtocolStatusRows()
        {
            return BuildProtocolRows();
        }

        /// <summary>状态行构建：顺序固定为 运行状态、数据库、设备、PLC、TCP、MQTT、上传、焊机、扫码枪、MES</summary>
        private List<ProtocolStatusRow> BuildProtocolRows()
        {
            RuntimeSettings cfg = _settings ?? Config;
            List<ProtocolStatusRow> rows = new List<ProtocolStatusRow>(10);

            // 1) 运行状态（运行中 / 已中断 / 连接中 / 已停止 / 退出中，与三键状态机一一对应）
            if (_isRunning && _isPaused)
            {
                rows.Add(Row("运行状态", "● 已中断", "已中断", string.Empty, StatusLevel.Warn,
                    "已中断生产：PLC 保持连接，页面采集与报警继续，点「继续」恢复生产"));
            }
            else if (_isRunning)
            {
                rows.Add(Row("运行状态", "● 运行中", "运行中", string.Empty, StatusLevel.Ok,
                    "整机运行中：焊接流程与数据采集正常执行"));
            }
            else if (_connecting)
            {
                rows.Add(Row("运行状态", "● 连接中…", "连接中", string.Empty, StatusLevel.Warn,
                    "正在连接设备/PLC，请稍候"));
            }
            else if (_shutdown)
            {
                rows.Add(Row("运行状态", "● 已停止", "已停止", string.Empty, StatusLevel.Off,
                    "程序正在退出，通讯资源已释放"));
            }
            else
            {
                rows.Add(Row("运行状态", "● 已停止", "已停止", string.Empty, StatusLevel.Off,
                    "整机已停止，点击「开始」按钮启动"));
            }

            // 2) 数据库
            if (_dbReady)
            {
                rows.Add(Row("数据库", "● 数据库 就绪", "就绪", _dbFileInUse ?? string.Empty, StatusLevel.Ok,
                    "SQLite 数据库文件：" + (_dbFileInUse ?? string.Empty)));
            }
            else
            {
                rows.Add(Row("数据库", "● 数据库 未就绪", "未就绪", string.Empty, StatusLevel.Bad,
                    "数据库不可用：检查 SettingsConfig.json 的「通讯设置.数据库」，并确认 .db 文件未被其他程序独占"));
            }

            // 3) 设备台账
            if (_currentDevice == null)
            {
                rows.Add(Row("设备", "● 设备 未配置", "未配置", string.Empty, StatusLevel.Warn,
                    "尚未从设备台账加载到当前设备，请到设置页选择设备"));
            }
            else
            {
                rows.Add(Row("设备",
                    string.Format("● {0} {1}:{2}", _currentDevice.DeviceName, _currentDevice.IpAddress, _currentDevice.Port),
                    "已加载",
                    string.Format("{0}  {1}:{2}", _currentDevice.DeviceName, _currentDevice.IpAddress, _currentDevice.Port),
                    StatusLevel.Ok,
                    string.Format("当前设备：{0}（编号 {1}，协议代码 {2}），地址 {3}:{4}",
                        _currentDevice.DeviceName, _currentDevice.DeviceCode, _currentDevice.Protocol,
                        _currentDevice.IpAddress, _currentDevice.Port)));
            }

            // 4) PLC（S7）
            if (!cfg.PlcEnabled)
            {
                rows.Add(Row("PLC", "○ PLC 停用", "已停用", _plcIp ?? string.Empty, StatusLevel.Off,
                    "配置里「通讯设置.PLC.启用」为 false"));
            }
            else if (string.IsNullOrWhiteSpace(_plcIp))
            {
                rows.Add(Row("PLC", "● PLC 未配置", "未配置", string.Empty, StatusLevel.Warn,
                    "缺少「通讯设置.PLC.IP地址」"));
            }
            else
            {
                bool plcConnected = S7PlcHelper.IsConnected();
                int failures = S7PlcHelper.ConsecutiveFailures;

                // 在线但连续读写出错时标黄：连接还在，数据可能不可信，现场需要排查
                StatusLevel plcLevel = !plcConnected
                    ? StatusLevel.Bad
                    : (failures > 0 ? StatusLevel.Warn : StatusLevel.Ok);

                string plcBar = !plcConnected
                    ? string.Format("● PLC {0} 离线", _plcIp)
                    : (failures > 0
                        ? string.Format("● PLC {0} 在线（{1} 次连续失败）", _plcIp, failures)
                        : string.Format("● PLC {0} 在线", _plcIp));

                rows.Add(Row("PLC", plcBar,
                    !plcConnected ? "离线" : (failures > 0 ? "在线·通讯异常" : "在线"),
                    string.Format("{0}  Rack={1} Slot={2}", _plcIp, _plcRack, _plcSlot),
                    plcLevel,
                    string.Format("S7 连接：{0}:{1}，机架 {2} / 槽号 {3}，CPU 型号代码 {4}，超时 {5}ms\r\n{6}",
                        _plcIp, cfg.PlcPort, _plcRack, _plcSlot, _plcCpu, PlcTimeoutMs, S7PlcHelper.Describe())));
            }

            // 5) 上位机 TCP 监听
            int clients = TcpSocketHelper.GetConnectedClientCount();
            if (_tcpReady)
            {
                rows.Add(Row("TCP",
                    string.Format("● TCP {0} · {1}客户端", _listenPort, clients),
                    string.Format("监听中（{0} 客户端）", clients),
                    string.Format("{0}:{1}", _listenIp, _listenPort),
                    StatusLevel.Ok,
                    string.Format("上位机 TCP 服务端已启动，监听 {0}:{1}，当前已连接客户端 {2} 个（心跳 {3} 秒）",
                        _listenIp, _listenPort, clients, cfg.TcpHeartbeatSec)));
            }
            else
            {
                rows.Add(Row("TCP",
                    string.Format("● TCP {0} 未启动", _listenPort),
                    "未启动",
                    string.Format("{0}:{1}", _listenIp, _listenPort),
                    StatusLevel.Bad,
                    string.Format("上位机 TCP 服务端未启动（{0}:{1}）：端口可能被占用，「通讯设置.上位机TCP」参数可能有误",
                        _listenIp, _listenPort)));
            }

            // 6) MQTT
            if (_mqttConfig == null || !_mqttConfig.Enabled)
            {
                rows.Add(Row("MQTT", "○ MQTT 未启用", "未启用", string.Empty, StatusLevel.Off,
                    "配置里「通讯设置.MQTT.启用」为 false"));
            }
            else if (_mqttStopped)
            {
                rows.Add(Row("MQTT", "○ MQTT 已断开", "已断开（手动）",
                    _mqttConfig.Server + ":" + _mqttConfig.Port, StatusLevel.Off,
                    "已手动断开 MQTT 连接，点「重连 MQTT」可恢复：" + _mqttConfig.Describe()));
            }
            else if (MqttOnline)
            {
                rows.Add(Row("MQTT", "● MQTT 在线", "在线",
                    _mqttConfig.Server + ":" + _mqttConfig.Port, StatusLevel.Ok, _mqttConfig.Describe()));
            }
            else
            {
                rows.Add(Row("MQTT", "● MQTT 离线", "离线",
                    _mqttConfig.Server + ":" + _mqttConfig.Port, StatusLevel.Bad,
                    _mqttConfig.Describe() + "（连接失败会按重连间隔自动重试）"));
            }

            // 7) HTTPS 上传（无长连接，只表示是否启用）
            if (cfg.UploadEnabled)
            {
                rows.Add(Row("上传",
                    "○ 上传 " + (string.IsNullOrWhiteSpace(cfg.UploadProtocol) ? "HTTP" : cfg.UploadProtocol),
                    "已启用",
                    string.IsNullOrWhiteSpace(cfg.UploadUrl) ? "（地址未配置）" : cfg.UploadUrl,
                    StatusLevel.Off,
                    string.IsNullOrWhiteSpace(cfg.UploadUrl)
                        ? "上传已启用，但地址未配置（通讯设置.上传设置.地址）"
                        : "上传地址：" + cfg.UploadUrl));
            }
            else
            {
                rows.Add(Row("上传", "○ 上传 关", "未启用", string.Empty, StatusLevel.Off,
                    "配置里「上传设置.启用」为 false，焊接记录不后台上传"));
            }

            // 8) 焊机串口（Modbus RTU，驱动尚未接入）
            if (cfg.WeldEnabled)
            {
                rows.Add(Row("焊机", string.Format("○ 焊机 {0} {1}", cfg.WeldComPort, cfg.WeldBaudRate),
                    "已配置（驱动待接入）",
                    string.Format("{0} {1},{2},{3},{4}", cfg.WeldComPort, cfg.WeldBaudRate,
                        cfg.WeldDataBits, cfg.WeldStopBits, cfg.WeldParity),
                    StatusLevel.Off,
                    string.Format("焊机通讯：{0}，{1} {2},{3},{4},{5}，站号 {6}，超时 {7}ms，重试 {8} 次（协议驱动尚未接入）",
                        cfg.WeldConnMode, cfg.WeldComPort, cfg.WeldBaudRate, cfg.WeldDataBits,
                        cfg.WeldStopBits, cfg.WeldParity, cfg.WeldStation, cfg.WeldTimeoutMs, cfg.WeldRetry)));
            }
            else
            {
                rows.Add(Row("焊机", "○ 焊机 关", "未启用", string.Empty, StatusLevel.Off,
                    "配置里「通讯设置.焊机.启用」为 false"));
            }

            // 9) 扫码枪串口
            if (cfg.ScannerEnabled)
            {
                rows.Add(Row("扫码枪", string.Format("○ 扫码枪 {0} {1}", cfg.ScannerComPort, cfg.ScannerBaudRate),
                    "已配置（驱动待接入）",
                    string.Format("{0} {1}", cfg.ScannerComPort, cfg.ScannerBaudRate),
                    StatusLevel.Off,
                    string.Format("扫码枪：{0} {1},{2},{3},{4}，结束符 {5}，超时 {6}ms（驱动尚未接入）",
                        cfg.ScannerComPort, cfg.ScannerBaudRate, cfg.ScannerDataBits,
                        cfg.ScannerStopBits, cfg.ScannerParity, cfg.ScannerTerminator, cfg.ScannerTimeoutMs)));
            }
            else
            {
                rows.Add(Row("扫码枪", "○ 扫码枪 关", "未启用", string.Empty, StatusLevel.Off,
                    "配置里「通讯设置.扫码枪.启用」为 false"));
            }

            // 10) 上位系统 MES（Modbus TCP 从站，驱动尚未接入）
            if (cfg.MesEnabled)
            {
                rows.Add(Row("MES", string.Format("○ MES {0}:{1}", cfg.MesIp, cfg.MesPort),
                    "已配置（驱动待接入）",
                    string.Format("{0}:{1}", cfg.MesIp, cfg.MesPort),
                    StatusLevel.Off,
                    string.Format("MES：{0}:{1}，从站号 {2}，轮询 {3}ms，心跳 {4}s（驱动尚未接入）",
                        cfg.MesIp, cfg.MesPort, cfg.MesSlaveId, cfg.MesPollMs, cfg.MesHeartbeatSec)));
            }
            else
            {
                rows.Add(Row("MES", "○ MES 关", "未启用", string.Empty, StatusLevel.Off,
                    "配置里「通讯设置.上位系统MES.启用」为 false"));
            }

            return rows;
        }

        /// <summary>构造一行状态的小工具，省得每处都写 6 个赋值</summary>
        private static ProtocolStatusRow Row(string name, string barText, string state, string address,
            StatusLevel level, string detail)
        {
            return new ProtocolStatusRow
            {
                Name = name,
                BarText = barText,
                State = state,
                Address = address,
                Level = level,
                Detail = detail
            };
        }

        /// <summary>
        /// 统一设置一个状态标签：文字 + 颜色 + 悬停提示。
        /// 标签为 null 时直接忽略，避免设计器还没生成控件时报空引用。
        /// </summary>
        private static void SetStatus(ToolStripLabel item, string text, StatusLevel level, string tip)
        {
            if (item == null) return;

            item.Text = text;
            item.ForeColor = ColorOf(level);
            if (!string.IsNullOrEmpty(tip)) item.ToolTipText = tip;
        }

        /// <summary>
        /// 刷新顶部 toolStrip1：运行状态 + 各通讯协议连接状态 + 连接设备状态。
        /// 由状态定时器按配置间隔调用；协议连上/断开、设置保存后也会主动调用。可跨线程调用。
        ///
        /// 标签对应关系：1 运行状态 / 2 数据库 / 3 设备 / 4 PLC / 5 TCP / 6 MQTT
        ///               7 上传 / 8 焊机 / 9 扫码枪 / 10 MES / 11 本次刷新时间
        /// </summary>
        private void RefreshStatusLabels()
        {
            if (IsDisposed || Disposing || !IsHandleCreated || toolStrip1 == null) return;

            RunOnUi(ApplyStatusLabels);
        }

        /// <summary>状态栏实际赋值（只允许在 UI 线程执行，由 RefreshStatusLabels 保证）</summary>
        private void ApplyStatusLabels()
        {
            if (toolStrip1 == null || toolStrip1.IsDisposed) return;

            RuntimeSettings cfg = _settings ?? Config;

            // 状态文字统一由 BuildProtocolRows 生成，保证状态栏与首页通讯助手永远一致
            List<ProtocolStatusRow> rows = BuildProtocolRows();

            ToolStripLabel[] labels =
            {
                toolStripLabel1, toolStripLabel2, toolStripLabel3, toolStripLabel4, toolStripLabel5,
                toolStripLabel6, toolStripLabel7, toolStripLabel8, toolStripLabel9, toolStripLabel10
            };

            for (int i = 0; i < labels.Length && i < rows.Count; i++)
            {
                SetStatus(labels[i], rows[i].BarText, rows[i].Level, rows[i].Detail);
            }

            // 本次刷新时间，一眼看出状态定时器还在跑
            SetStatus(toolStripLabel11, DateTime.Now.ToString("HH:mm:ss"), StatusLevel.Off,
                "状态定时器每 " + cfg.StatusRefreshMs + " 毫秒刷新一次");

            // 文字长度会变，通知工具条重新排版，避免标签互相压住
            toolStrip1.PerformLayout();
        }

        #endregion

        #region 12. 设置保存后的热更新

        /// <summary>连接参数快照：用于比对“保存前后是否变了”，变了才重建连接</summary>
        private struct PlcEndpoint
        {
            public string Ip;
            public int Rack;
            public int Slot;

            public bool Same(PlcEndpoint other)
            {
                return string.Equals(Ip, other.Ip, StringComparison.OrdinalIgnoreCase)
                       && Rack == other.Rack
                       && Slot == other.Slot;
            }

            public override string ToString()
            {
                return string.Format("{0} Rack={1} Slot={2}", Ip, Rack, Slot);
            }
        }

        /// <summary>TCP 监听参数快照</summary>
        private struct ListenEndpoint
        {
            public string Ip;
            public int Port;

            public bool Same(ListenEndpoint other)
            {
                return string.Equals(Ip, other.Ip, StringComparison.OrdinalIgnoreCase)
                       && Port == other.Port;
            }

            public override string ToString()
            {
                return Ip + ":" + Port;
            }
        }

        /// <summary>
        /// 设置页保存后的热更新：重新读配置，逐项比对差异。
        /// 能热更的立即生效（HTTPS 超时、TCP 监听、MQTT 重连、PLC 参数重建）；
        /// 必须重启或重新开始生产才生效的只提示，不打断正在进行的生产。
        /// </summary>
        private void OnSettingsSaved(object sender, EventArgs e)
        {
            if (_shutdown || IsDisposed || !IsHandleCreated) return;

            RunOnUi(ApplySavedSettings);
        }

        /// <summary>热更新的实际逻辑（UI 线程执行）</summary>
        private void ApplySavedSettings()
        {
            try
            {
                // 先记旧值，读完新配置后逐项比对
                PlcEndpoint oldPlc = new PlcEndpoint { Ip = _plcIp, Rack = _plcRack, Slot = _plcSlot };
                ListenEndpoint oldListen = new ListenEndpoint { Ip = _listenIp, Port = _listenPort };
                string oldDb = _dbReady ? _dbFileInUse : "停用";

                RuntimeSettings fresh = LoadSettingsSafe();
                ApplySettings(fresh);

                PlcEndpoint newPlc = new PlcEndpoint { Ip = _plcIp, Rack = _plcRack, Slot = _plcSlot };
                ListenEndpoint newListen = new ListenEndpoint { Ip = _listenIp, Port = _listenPort };
                string newDb = fresh.DbEnabled ? fresh.ResolveDbFile() : "停用";

                List<string> notes = new List<string>();

                // 1) PLC 连接参数：未运行时立即按新参数重建，运行中只提示
                if (!oldPlc.Same(newPlc))
                {
                    if (_isRunning)
                    {
                        LogHelper.Warn("PLC 连接参数已修改（" + newPlc +
                                       "），需停止后重新开始生产才会生效", LogPlc);
                        notes.Add("PLC 参数需重新开始生产后生效");
                    }
                    else
                    {
                        // 未运行时立即按新参数重建（含超时），页面下一次读就是新 PLC
                        ApplyPlcEndpoint();
                        LogHelper.Info("PLC 参数已按新设置重建：" + newPlc, LogPlc);
                        notes.Add("PLC 参数已更新");
                    }
                }

                // 2) TCP 监听参数：变了就按新参数重启监听（已连接客户端会断开重连）
                if (!oldListen.Same(newListen))
                {
                    StartTcpServer();
                    notes.Add(_tcpReady
                        ? "TCP 监听已切换到 " + newListen
                        : "TCP 监听启动失败，请检查端口是否被占用");
                }

                // 3) HTTPS 超时：随时可改
                HttpsHelper.SetTimeout(fresh.UploadTimeoutSec);

                // 4) 数据库：连接在启动时建立，运行期不热切换，改了只提示重启
                if (!string.Equals(oldDb, newDb, StringComparison.OrdinalIgnoreCase))
                {
                    LogHelper.Warn("数据库设置已修改（" + newDb + "），需重启程序后生效", LogDb);
                    notes.Add("数据库设置需重启程序后生效");
                }

                // 5) MQTT：参数（地址 / 端口 / 客户端ID / 订阅主题等）变了才重连
                MqttConfig freshMqtt = MqttConfig.Load();
                if (BuildMqttSignature(freshMqtt) != _mqttSignature)
                {
                    InitMqtt(freshMqtt);
                    notes.Add(freshMqtt.Enabled ? "MQTT 已按新参数重连" : "MQTT 已停用");
                }

                // 6) 参数合法性检查：只记日志不阻断（设置页已经保存成功）
                string error = fresh.Validate();
                if (!string.IsNullOrEmpty(error))
                {
                    LogHelper.Warn("保存后的设置存在待修正项：" + error, LogSettings);
                    notes.Add("有参数需要检查：" + error);
                }

                ShowStatus(notes.Count == 0 ? "设置已更新" : string.Join("；", notes));
                LogHelper.Info("配置已刷新：" + fresh.Describe(), LogSettings);
                RefreshStatusLabels();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "刷新设置失败", LogSettings);
            }
        }

        /// <summary>状态提示写到窗体标题，避免和状态栏的实时信息抢位置。可跨线程调用。</summary>
        private void ShowStatus(string message)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;

            RunOnUi(() => Text = _appTitle + " - " + message);
        }

        #endregion

        #region 13. 数据库回写

        /// <summary>设备状态回写（只改 status 一列，不动别的字段）</summary>
        private void UpdateDeviceStatus(DeviceStatus status)
        {
            if (!_dbReady || _currentDevice == null) return;

            try
            {
                int rows = FreeSQLHelper.UpdateField<Device, int>(
                    d => d.Id == _currentDevice.Id, d => d.Status, (int)status);

                if (rows == 0)
                    LogHelper.Warn("设备状态回写未命中，设备 Id=" + _currentDevice.Id, LogDb);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "设备状态回写失败", LogDb);
            }
        }

        /// <summary>写操作日志（启停留痕），失败只记日志不打断生产</summary>
        private void WriteOperateLog(string content, bool result)
        {
            if (!_dbReady) return;

            try
            {
                FreeSQLHelper.Insert(new OperateLog
                {
                    UserName = PermissionManager.OperatorName,
                    Module = "生产监控",
                    Action = "启停",
                    Content = content,
                    Result = result,
                    IpAddress = _currentDevice == null ? null : _currentDevice.IpAddress,
                    CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "写操作日志失败", LogDb);
            }
        }

        #endregion

        #region 14. 退出清理

        /// <summary>
        /// 释放通讯资源，顺序：定时器 → PLC → 设备状态 → MQTT → TCP 回调 / 监听 → HttpClient。
        /// 只执行一次，中途失败也记日志并继续向下清理。
        /// </summary>
        private void ShutdownProtocols()
        {
            if (_shutdown) return;
            _shutdown = true;

            try
            {
                _statusTimer.Stop();

                try
                {
                    if (S7PlcHelper.IsConnected())
                        LogHelper.Info("退出前断开 PLC：" + S7PlcHelper.Describe(), LogPlc);

                    // Disconnect 负责关 socket，Reset 再清掉连接参数与统计，保证退出前不留后台连接
                    S7PlcHelper.Disconnect();
                    S7PlcHelper.Reset();
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "退出时断开 PLC 失败", LogPlc);
                }

                UpdateDeviceStatus(DeviceStatus.Offline);

                DisposeMqtt();

                // 先摘回调再停服务，避免 StopServer 触发的断开事件又写一条日志
                TcpSocketHelper.OnClientConnected = null;
                TcpSocketHelper.OnServerReceiveMessage = null;
                TcpSocketHelper.OnClientDisconnected = null;
                _tcpCallbacksBound = false;

                TcpSocketHelper.StopServer();
                _tcpReady = false;
                LogHelper.Info("TCP 监听已停止", LogTcp);

                HttpsHelper.DisposeClient();

                LogHelper.Info("程序退出，通讯资源已释放", LogComm);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "退出清理失败", LogComm);
            }
        }

        #endregion

        #region 15. 顶部导航按钮

        private void HomePagebutton_Click(object sender, EventArgs e)
        {
            ShowPage(HomePage);
        }

        private void DataPagebutton_Click(object sender, EventArgs e)
        {
            ShowPage(DataPage);
        }

        private void MonitoringPagebutton_Click(object sender, EventArgs e)
        {
            ShowPage(MonitorPage);
        }

        private void Operationbutton_Click(object sender, EventArgs e)
        {
            ShowPage(OperationPage);
        }

        private void SettingPagebutton_Click(object sender, EventArgs e)
        {
            SettingPageUC page = SettingPage;

            // 每次进入设置页前按文件重新读一次，防止外部改过 json 造成界面与文件不一致
            if (page != null && !page.IsDisposed)
                page.RefreshFromFile();

            ShowPage(page);
        }

        private void Alarmbutton_Click(object sender, EventArgs e)
        {
            ShowPage(AlarmPage);
        }

        private void UserPagebutton_Click(object sender, EventArgs e)
        {
            ShowPage(UserPage);
        }

        /// <summary>进入资料中心（项目简介 + File 目录文档 / 图片查看）</summary>
        private void IntroductionPagebutton_Click(object sender, EventArgs e)
        {
            ShowPage(IntroductionPage);
        }

        #endregion

        #region 18. 权限控制（未登录 = 普通员工；登录后按角色等级放开）

        /*
         * 一、权限从哪来
         *     用户在「用户登录页面 → 用户信息 → 用户注册 / 编辑资料」时选角色，
         *     角色落在 tb_role（role_code / role_level 1~4），账号落在 tb_user.role_id。
         *     也就是说：角色 = 权限等级，选角色就是“分配权限”。
         *
         * 二、权限在哪生效
         *     判定全部收在 PermissionManager（唯一的规则表），本 region 只负责把判定结果翻译成界面：
         *       · 顶部导航：手动操作（≥2 级）/ 系统设置（≥3 级）点下去先校验，不够就提示需要什么权限；
         *       · 生产三键：开始 / 中断需要“生产启停”权限，停止永远可用（安全动作不受限）；
         *       · 页面切换：ShowPage 与 FormFactory 两道门，无权页面绝不进 panel1；
         *       · 状态栏：右侧常驻“权限：xxx”，现场一眼看出当前是什么身份在操作；
         *       · 操作日志：操作人写当前登录账号（未登录写 system），谁开的机可追溯。
         *
         * 三、默认值（用户要求）
         *     程序打开、没人登录时 = 操作员（普通员工）：
         *       可看首页 / 监控 / 数据 / 报警 / 用户 / 资料，可开始 / 中断 / 停止、可确认报警；
         *       手动操作与系统设置需要登录更高权限的账号，用户管理的增删改需要超级管理员。
         *
         * 四、刷新时机
         *     登录成功、退出登录、账号被停用强制下线 —— 都只改 PermissionManager 并触发 Changed，
         *     本 region 的 OnPermissionChanged 收到后调一次 ApplyPermissions 就够，不需要各处手工刷新。
         */

        #region 18.0 权限标签（状态栏右侧）

        /// <summary>状态栏右侧的“权限：xxx”标签（运行时挂到 toolStrip1，不改进 Designer）</summary>
        private ToolStripLabel _permissionLabel;

        /// <summary>把权限标签挂到顶部状态栏最右侧（只挂一次）</summary>
        private void EnsurePermissionLabel()
        {
            if (toolStrip1 == null || toolStrip1.IsDisposed) return;
            if (_permissionLabel != null && _permissionLabel.Owner == toolStrip1) return;

            _permissionLabel = new ToolStripLabel
            {
                Alignment = ToolStripItemAlignment.Right,
                Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Text = "权限：操作员（未登录·默认）"
            };

            toolStrip1.Items.Add(_permissionLabel);
            toolStrip1.PerformLayout();
        }

        /// <summary>权限标签刷新：文字 + 颜色（未登录灰、登录后按等级着色）+ 悬停说明</summary>
        private void RefreshPermissionLabel()
        {
            if (_permissionLabel == null) return;

            _permissionLabel.Text = PermissionManager.Describe();

            if (!PermissionManager.IsLoggedIn)
                _permissionLabel.ForeColor = ColorOf(StatusLevel.Off);
            else if (PermissionManager.AtLeast(RoleGrade.DeviceAdmin))
                _permissionLabel.ForeColor = ColorOf(StatusLevel.Ok);
            else
                _permissionLabel.ForeColor = ColorOf(StatusLevel.Warn);

            _permissionLabel.ToolTipText = PermissionManager.IsLoggedIn
                ? "当前功能由登录账号的角色等级决定；退出登录后回落为普通员工（操作员）权限"
                : "未登录 = 普通员工（操作员）权限：可看数据、可启停、可确认报警；手动操作需工艺工程师，系统设置需设备管理员，用户管理需超级管理员";
        }

        #endregion

        #region 18.1 权限 → 界面状态

        /// <summary>
        /// 把当前权限落到界面：
        ///   ① 顶部导航按钮可用性；② 生产三键可用性；③ 状态栏权限标签；④ 当前页面是否还有权停留。
        /// 登录 / 退出 / 启动三处调用，其余地方不要各自改按钮 Enabled。
        /// </summary>
        private void ApplyPermissions()
        {
            if (IsDisposed || Disposing) return;

            /*
             * ① 导航按钮的可用性这里刻意不改：
             *    WinForms 里 Enabled=false 的按钮点不动，也不会弹提示，现场只会觉得“按钮坏了”。
             *    所以导航按钮始终可点，真正的拦阻放在 ShowPage 与 FormFactory 两道门上，
             *    点下去会明确告诉用户“需要什么权限、当前是什么权限”。
             */

            // ② 三键：由状态机统一算一次（权限在 Click 入口拦，见 UpdateStartButtons 的说明）
            UpdateStartButtons();

            // ③ 状态栏权限标签
            EnsurePermissionLabel();
            RefreshPermissionLabel();

            // ④ 已经停在无权页面（典型场景：进入手动操作页后退出登录）→ 退回首页
            Type shown = ShownTopPageType();
            if (shown != null && !PermissionManager.CanOpenPage(shown))
            {
                LogHelper.Info("权限变化：当前页面 " + shown.Name + " 已无权访问，自动退回首页", LogPage);
                ShowPage(HomePage);
            }
        }

        /// <summary>panel1 里当前承载的一级页面类型（没页面时返回 null）</summary>
        private Type ShownTopPageType()
        {
            if (panel1 == null || panel1.IsDisposed) return null;

            foreach (Control child in panel1.Controls)
            {
                if (child != null && !child.IsDisposed) return child.GetType();
            }

            return null;
        }

        /// <summary>权限变化回调（可能来自任意线程，统一切回 UI 线程）</summary>
        private void OnPermissionChanged(object sender, EventArgs e)
        {
            RunOnUi(delegate
            {
                ApplyPermissions();
                LogHelper.Info("权限已更新：" + PermissionManager.Describe(), LogPage);
            });
        }

        /// <summary>
        /// 业务动作前的权限校验：通过返回 true；不通过弹一次提示并返回 false。
        /// 供三键与「17. 供页面调用的控制接口」共用，保证按钮置灰之外还有第二道保护。
        /// </summary>
        private bool EnsurePermission(PermissionKey key)
        {
            if (PermissionManager.Can(key)) return true;

            MessageBox.Show(PermissionManager.DenyText(key), "权限不足",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        #endregion

        #endregion

        #region 17. 供页面调用的控制接口（首页“通讯助手”等）

        /*
         * 页面不直接依赖私有字段，也不自己复制一套状态判定：
         *   · 状态查询走 GetProtocolStatusRows()，与顶部状态栏同源；
         *   · 生产启停走 RequestStartProduction / RequestStopProduction，等价于点顶部按钮；
         *   · 协议启停走 RestartTcpListening / StopTcpListening / ReconnectMqtt / DisconnectMqtt。
         * 所有方法内部都做了状态保护，重复调用不会产生第二个监听或第二条连接。
         */

        /// <summary>TCP 监听当前是否在运行</summary>
        public bool TcpListening { get { return _tcpReady; } }

        /// <summary>MQTT 是否被手动断开</summary>
        public bool MqttStopped { get { return _mqttStopped; } }

        /// <summary>
        /// 等价于点击顶部「开始」：已中断时等价于「继续」，其余情况等价于「开始」。
        /// 内部已做重入保护，运行中 / 连接中调用会被忽略。
        /// </summary>
        public void RequestStartProduction()
        {
            // 权限：页面上的等价按钮也要过同一道门
            if (!EnsurePermission(PermissionKey.ProductionControl)) return;

            // 中断态说明设备已经在运行，页面上的“开始生产”就是恢复生产，不是重新连接
            if (_isPaused)
            {
                ResumeProduction();
                return;
            }

            Startbutton_Click(this, EventArgs.Empty);
        }

        /// <summary>等价于点击顶部「中断」：运行中 ←→ 已中断</summary>
        public void RequestPauseProduction()
        {
            if (!EnsurePermission(PermissionKey.ProductionControl)) return;

            Pausebutton_Click(this, EventArgs.Empty);
        }

        /// <summary>等价于点击顶部「停止」：连接中则取消连接，运行中 / 已中断则停止生产</summary>
        public void RequestStopProduction()
        {
            Stopbutton_Click(this, EventArgs.Empty);
        }

        /// <summary>重启 TCP 监听（先停后起），返回最终是否监听成功</summary>
        public bool RestartTcpListening()
        {
            if (_shutdown) return false;

            StartTcpServer();
            RefreshStatusLabels();
            return _tcpReady;
        }

        /// <summary>停止 TCP 监听（屏蔽上位机接入），不影响 MQTT / PLC</summary>
        public bool StopTcpListening()
        {
            if (_shutdown) return false;

            try
            {
                TcpSocketHelper.StopServer();
                LogHelper.Warn("已手动停止 TCP 监听（客户端将全部断开）", LogTcp);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "手动停止 TCP 监听失败", LogTcp);
            }

            _tcpReady = false;
            RefreshStatusLabels();
            return true;
        }

        /// <summary>按配置重新连接 MQTT（清掉签名强制重建连接）</summary>
        public void ReconnectMqtt()
        {
            if (_shutdown) return;

            _mqttStopped = false;
            _mqttSignature = string.Empty;   // 清签名 → InitMqtt 一定重建连接
            InitMqtt(MqttConfig.Load());
            RefreshStatusLabels();
        }

        /// <summary>手动断开 MQTT（配置仍为启用，状态显示“已断开”，可随时重连）</summary>
        public void DisconnectMqtt()
        {
            if (_shutdown) return;

            _mqttStopped = true;
            DisposeMqtt();
            LogHelper.Warn("已手动断开 MQTT 连接", LogMqtt);
            RefreshStatusLabels();
        }

        #endregion
        #region 16. 通用工具

        /// <summary>
        /// 把一段操作切回 UI 线程执行：已在 UI 线程则直接执行，否则 BeginInvoke。
        /// 窗体销毁中或句柄未创建时静默忽略，避免退出阶段抛 InvalidOperationException。
        /// </summary>
        private void RunOnUi(Action action)
        {
            if (action == null || IsDisposed || Disposing || !IsHandleCreated) return;

            if (!InvokeRequired)
            {
                action();
                return;
            }

            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
                // 窗体正在销毁，忽略即可
            }
        }

        /// <summary>开始前的拦截提示：弹一个警告框并返回 false，便于写 return BlockStart(...)</summary>
        private static bool BlockStart(string message)
        {
            MessageBox.Show(message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>配置里分类名为空时用兜底名，避免所有日志挤进根目录</summary>
        private static string Pick(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        /// <summary>取 TCP 客户端地址，取不到时返回占位文字，避免回调线程抛异常</summary>
        private static string DescribeTcpClient(TcpClient client)
        {
            try
            {
                return client != null && client.Client != null && client.Client.RemoteEndPoint != null
                    ? client.Client.RemoteEndPoint.ToString()
                    : "未知客户端";
            }
            catch
            {
                return "未知客户端";
            }
        }

        /// <summary>日志里截断超长报文，避免一条报文把日志刷爆</summary>
        private static string Shorten(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (maxLength <= 0 || text.Length <= maxLength) return text;

            return text.Substring(0, maxLength) + "...（共 " + text.Length + " 字符）";
        }

        #endregion
    }
}
