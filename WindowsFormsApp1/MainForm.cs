using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using FreeSql;
using Helper;
using Helper.Config;
using WindowsFormsApp1.Production;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 主窗体：负责各协议的初始化（日志 → 数据库 → 设备台账 → S7 → TCP → HTTPS），
    /// 「开始」按钮负责建立 PLC 连接并把设备置为运行状态。
    /// </summary>
    public partial class MainForm : Form
    {
        #region 常量与字段

        /// <summary>状态刷新定时器：刷新在线状态、显示时间，掉线时自动停机</summary>
        private readonly System.Windows.Forms.Timer _statusTimer = new System.Windows.Forms.Timer();

        /// <summary>运行期参数快照：全部来自 SettingsConfig.json（即设置页各控件保存的值）</summary>
        private RuntimeSettings _settings = new RuntimeSettings();

        /// <summary>实际使用的 PLC 连接参数：设置页优先，设备台账兜底</summary>
        private string _plcIp = string.Empty;
        private int _plcRack;
        private int _plcSlot = 1;
        private int _plcCpu;

        /// <summary>实际使用的 TCP 监听参数</summary>
        private string _listenIp = "127.0.0.1";
        private int _listenPort = 8889;

        /// <summary>数据库是否就绪，未就绪时不允许开始生产</summary>
        private bool _dbReady;

        /// <summary>本次实际连上的数据库文件（绝对路径），用于识别设置变更</summary>
        private string _dbFileInUse = string.Empty;

        /// <summary>当前设备台账（tb_device 中第一条启用记录）</summary>
        private Device _currentDevice;

        /// <summary>是否已开始生产（PLC 已连接、按钮已切换）</summary>
        private bool _isRunning;

        /// <summary>当前设备台账，供子页面读取</summary>
        public Device CurrentDevice { get { return _currentDevice; } }

        /// <summary>是否处于运行状态</summary>
        public bool IsRunning { get { return _isRunning; } }

        /// <summary>当前生效的运行参数（只读快照），供子页面读取</summary>
        public RuntimeSettings Settings { get { return _settings; } }

        #endregion

        #region 窗口单例引用（统一由 FormFactory 创建与缓存）

        /*
         * 所有页面都不再 new，也不在主窗体里各自存一份私有字段，
         * 而是统一从 FormFactory.GetInstance<T>() 取「进程级单例」：
         *   - 同一类型全程序只有一个实例，主窗体、子页面、弹窗取到的都是同一个对象；
         *   - 静态属性只做转发，不持有状态，实例的生命周期完全由 FormFactory 管理；
         *   - MainForm 关闭时调用 FormFactory.CloseAll() 统一释放，下次取会自动重建。
         */

        /// <summary>主页面单例</summary>
        public static HomePageUC HomePage
        {
            get { return FormFactory.GetInstance<HomePageUC>(); }
        }

        /// <summary>数据页面单例</summary>
        public static DataPageUC DataPage
        {
            get { return FormFactory.GetInstance<DataPageUC>(); }
        }

        /// <summary>监控页面单例</summary>
        public static MonitionPageUC MonitorPage
        {
            get { return FormFactory.GetInstance<MonitionPageUC>(); }
        }

        /// <summary>手动操作页面单例</summary>
        public static OpenrationPageUC OperationPage
        {
            get { return FormFactory.GetInstance<OpenrationPageUC>(); }
        }

        /// <summary>系统设置页面单例</summary>
        public static SettingPageUC SettingPage
        {
            get { return FormFactory.GetInstance<SettingPageUC>(); }
        }

        /// <summary>报警页面单例</summary>
        public static AlarmPageUC AlarmPage
        {
            get { return FormFactory.GetInstance<AlarmPageUC>(); }
        }

        /// <summary>用户登录页面单例</summary>
        public static UserPageUC UserPage
        {
            get { return FormFactory.GetInstance<UserPageUC>(); }
        }

        /// <summary>资料中心页面单例</summary>
        public static IntroductionPageUC IntroductionPage
        {
            get { return FormFactory.GetInstance<IntroductionPageUC>(); }
        }

        /// <summary>页面单例是否已全部初始化完成</summary>
        private bool _pagesReady;

        #endregion

        public MainForm()
        {
            InitializeComponent();

            // 状态栏只保留设计器里的原始标签控件，这里先用空文本盖掉设计器占位文字
            toolStripLabel1.Text = "数据库：--";
            toolStripLabel2.Text = "设备：--";
            toolStripLabel3.Text = "PLC：--";
            toolStripLabel4.Text = "TCP：--";
            toolStripLabel5.Text = string.Empty;
            toolStripLabel6.Text = string.Empty;
            toolStripLabel7.Text = string.Empty;
            toolStripLabel8.Text = string.Empty;

            _statusTimer.Interval = 1000;
            _statusTimer.Tick += StatusTimer_Tick;

            // 设置页点“保存”落盘后会触发 Saved，这里立刻刷新参数，不用重启程序
            SettingsConfigHelper.Saved += OnSettingsSaved;

            // 设计器里没挂 Click 的 4 个导航按钮，这里统一补上，
            // 保证 8 个页面都能进入，且全部走同一套导航方法
            MonitoringPagebutton.Click += MonitoringPagebutton_Click;
            Operationbutton.Click += Operationbutton_Click;
            Alarmbutton.Click += Alarmbutton_Click;
            UserPagebutton.Click += UserPagebutton_Click;
        }

        #region 窗体生命周期

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Text = "焊接机上位机系统 V1.0";

            // 先把 8 个页面单例全部创建好，再初始化协议、再显示默认页：
            // 单例只构造一次，后续点按钮直接取同一个对象，不再重复 new
            InitializePages();

            InitProtocols();

            // 启动默认显示主页面
            ShowPage(HomePage);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SettingsConfigHelper.Saved -= OnSettingsSaved;

            ShutdownProtocols();

            // 释放工厂缓存里的所有内嵌页面（含未被 panel1 承载的），
            // 避免窗体关闭后仍有控件实例存活
            FormFactory.CloseAll();

            base.OnFormClosing(e);
        }

        #endregion

        #region 协议初始化

        /// <summary>
        /// 统一初始化全部窗口单例：全部走 FormFactory.GetInstance&lt;T&gt;()，
        /// 每个类型在进程内只创建一个实例，创建后由 FormFactory 缓存。
        /// 其中 SettingPageUC 的构造函数会把 7 个分节建好并从 SettingsConfig.json 读值，
        /// 放在这里预建，用户点“系统设置”时就不会再卡一次。
        /// </summary>
        private void InitializePages()
        {
            try
            {
                // 逐个触发单例创建；属性 getter 内部就是 FormFactory.GetInstance<T>()
                HomePageUC home = HomePage;
                DataPageUC data = DataPage;
                MonitionPageUC monitor = MonitorPage;
                OpenrationPageUC operation = OperationPage;
                SettingPageUC setting = SettingPage;
                AlarmPageUC alarm = AlarmPage;
                UserPageUC user = UserPage;
                IntroductionPageUC introduction = IntroductionPage;

                _pagesReady = home != null && data != null && monitor != null &&
                              operation != null && setting != null && alarm != null &&
                              user != null && introduction != null;

                LogHelper.Info("8 个页面单例已初始化（FormFactory 进程级缓存），配置：" +
                               SettingsConfigHelper.FilePath, "Page");
            }
            catch (Exception ex)
            {
                _pagesReady = false;
                // 初始化失败不影响协议启动，点按钮时还会从单例入口再取一次
                LogHelper.Error(ex, "页面单例初始化失败", "Page");
            }
        }

        /// <summary>
        /// 把指定页面单例显示到 panel1。传的是 MainForm 的静态单例属性，
        /// 由 FormFactory 负责清理容器、Dock 填充与置前。
        /// </summary>
        private void ShowPage(Control page)
        {
            if (IsDisposed || panel1 == null || panel1.IsDisposed) return;

            if (page == null)
            {
                LogHelper.Warn("页面实例未初始化（_pagesReady=" + _pagesReady + "），忽略本次切换", "Page");
                return;
            }

            FormFactory.ShowInstanceInContainer(panel1, page);
        }

        /// <summary>
        /// 依次初始化：日志 → 数据库 → 设备台账 → S7 → TCP 服务 → HTTPS 客户端。
        /// 每项独立 try/catch，单项失败不影响其它协议，失败原因统一落日志。
        /// </summary>
        private void InitProtocols()
        {
            LogHelper.Info("================ 程序启动 ================");

            // 先读设置：后面的 S7 / TCP / HTTPS 参数都取这里的值
            ApplySettings(RuntimeSettings.Load());

            InitDatabase();
            InitDevice();
            InitS7();
            InitTcpServer();
            InitHttp();

            RefreshStatusLabels();
        }

        /// <summary>
        /// 把设置快照落到实际使用的字段上。
        /// PLC 参数取「设置页」的值；设置页没填时回退到设备台账，避免旧版本配置直接连不上。
        /// </summary>
        private void ApplySettings(RuntimeSettings settings)
        {
            if (settings == null) settings = new RuntimeSettings();
            _settings = settings;

            if (settings.AddedKeys != null && settings.AddedKeys.Length > 0)
                LogHelper.Warn("配置文件缺少 " + settings.AddedKeys.Length + " 项，已按默认值补写：" +
                               string.Join("、", settings.AddedKeys), "Settings");

            string ip = settings.PlcIp;
            int rack = settings.PlcRack;
            int slot = settings.PlcSlot;

            if (string.IsNullOrWhiteSpace(ip) && _currentDevice != null)
            {
                ip = _currentDevice.IpAddress;
                rack = _currentDevice.RackNo;
                slot = _currentDevice.SlotNo;
                LogHelper.Warn("设置页未配置 PLC IP，回退使用设备台账参数：" + ip, "PLC");
            }

            _plcIp = ip == null ? string.Empty : ip.Trim();
            _plcRack = rack;
            _plcSlot = slot;
            if (_currentDevice != null) _plcCpu = _currentDevice.CpuType;

            _listenIp = settings.ListenIp;
            _listenPort = settings.ListenPort;

            LogHelper.Info("运行参数：" + settings.Describe(), "Settings");
        }

        /// <summary>
        /// 数据库：SQLite + FreeSql。文件路径、连接超时、是否自动建表全部取自
        /// 「系统设置 → 通讯设置 → 数据库」，相对路径按 exe 所在目录解析。
        /// </summary>
        private void InitDatabase()
        {
            try
            {
                if (!_settings.DbEnabled)
                {
                    _dbReady = false;
                    _dbFileInUse = string.Empty;
                    LogHelper.Warn("设置页已停用数据库，跳过初始化", "Database");
                    return;
                }

                string dbFile = _settings.ResolveDbFile();
                if (!File.Exists(dbFile))
                    throw new FileNotFoundException("数据库文件不存在：" + dbFile);

                // 连接串与设置页「测试连接」用同一个拼串方法，保证测什么就连什么
                FreeSQLHelper.Init(_settings.BuildDbConnectionString(), DataType.Sqlite,
                    _settings.DbAutoSync, null);

                _dbReady = FreeSQLHelper.IsInitialized;
                _dbFileInUse = dbFile;

                LogHelper.Info("数据库初始化完成：" + dbFile +
                               "（超时 " + _settings.DbTimeoutSec + " 秒，" +
                               (_settings.DbAutoSync ? "自动建表" : "不自动建表") + "）", "Database");
            }
            catch (Exception ex)
            {
                _dbReady = false;
                LogHelper.Error(ex, "数据库初始化失败");

                MessageBox.Show(
                    "数据库初始化失败，程序无法开始生产。\r\n" + ex.Message +
                    "\r\n\r\n请到「系统设置 → 通讯设置 → 数据库」检查文件路径与超时设置。",
                    "初始化", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>设备台账：取第一条启用的设备，通讯参数以台账为准</summary>
        private void InitDevice()
        {
            if (!_dbReady) return;

            try
            {
                _currentDevice = FreeSQLHelper
                    .GetList<Device>(d => d.Enable, d => d.Id)
                    .FirstOrDefault();

                if (_currentDevice == null)
                {
                    LogHelper.Warn("tb_device 中没有启用的设备，请先在设备台账中配置", "Device");
                    return;
                }

                LogHelper.Info(string.Format("加载设备：{0}（{1}）{2}:{3}，协议={4}，CPU={5}",
                    _currentDevice.DeviceCode,
                    _currentDevice.DeviceName,
                    _currentDevice.IpAddress,
                    _currentDevice.Port,
                    ((LinkProtocol)_currentDevice.Protocol).ToText(),
                    ((S7CpuType)_currentDevice.CpuType).ToText()), "Device");
            }
            catch (Exception ex)
            {
                _currentDevice = null;
                LogHelper.Error(ex, "读取设备台账失败", "Device");
            }
        }

        /// <summary>S7：只设置连接参数，真正连接放在「开始」按钮，避免启动时卡界面</summary>
        private void InitS7()
        {
            try
            {
                if (!_settings.PlcEnabled)
                {
                    LogHelper.Warn("设置页已停用 PLC 通讯，跳过 S7 初始化", "PLC");
                    return;
                }

                if (string.IsNullOrWhiteSpace(_plcIp))
                {
                    LogHelper.Warn("PLC 未配置 IP 地址（设置页与设备台账均为空），跳过 S7 初始化", "PLC");
                    return;
                }

                S7PlcHelper.Init(_plcIp, _plcRack, _plcSlot, _plcCpu);

                LogHelper.Info(string.Format("S7 参数初始化完成：{0} Rack={1} Slot={2} 超时={3}ms 重连={4}s",
                    _plcIp, _plcRack, _plcSlot, _settings.PlcTimeoutMs, _settings.PlcReconnectSec), "PLC");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "S7 参数初始化失败", "PLC");
            }
        }

        /// <summary>
        /// TCP：启动监听，交给 TcpCommandServer 处理命令（PING/COUNT?/BIND#条码/WELD#OK/START/STOP…）。
        /// 命令 → 反馈 → 生产计数 → 绑码 → MES 上传 这条完整链路在 TcpCommandServer 与
        /// ProductionCenter 里实现，主窗体只负责把服务拉起来。
        /// </summary>
        private void InitTcpServer()
        {
            try
            {
                TcpCommandServer.Start(_listenIp, _listenPort);
                ProductionCenter.LoadCurrentTask();   // 启动即接上「生产中」的工单，页面直接有数据
                LogHelper.Info("TCP 命令服务已启动，监听 " + _listenIp + ":" + _listenPort, "Communication");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "TCP 服务启动失败（端口 " + _listenPort + "）", "Communication");
            }
        }

        /// <summary>HTTPS：HttpClient 是懒加载的静态实例，这里设置超时和公共请求头即可</summary>
        private void InitHttp()
        {
            try
            {
                HttpsHelper.SetTimeout(_settings.UploadTimeoutSec);
                HttpsHelper.SetCommonHeader("User-Agent", "WeldHmi/1.0");
                LogHelper.Info("HTTPS 客户端初始化完成，超时 " + _settings.UploadTimeoutSec + " 秒，上传地址 " +
                    (_settings.UploadEnabled ? _settings.UploadUrl : "未启用"), "Communication");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "HTTPS 客户端初始化失败", "Communication");
            }
        }

        #endregion

        #region 开始 / 停止

        private async void Startbutton_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            if (!_dbReady)
            {
                MessageBox.Show(
                    _settings.DbEnabled
                        ? "数据库未就绪，无法开始生产。\r\n请到「系统设置 → 通讯设置 → 数据库」用「测试连接」检查后重启程序。"
                        : "设置页已停用数据库，无法开始生产。",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentDevice == null)
            {
                MessageBox.Show("未找到启用的设备，请先在设备台账中配置。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_plcIp))
            {
                MessageBox.Show("PLC 未配置 IP 地址，请到「系统设置 → 通讯设置」中填写后保存。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((LinkProtocol)_currentDevice.Protocol != LinkProtocol.S7)
            {
                MessageBox.Show(
                    "当前设备通讯协议为 " + ((LinkProtocol)_currentDevice.Protocol).ToText() +
                    "，本版本仅实现 S7 连接。",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 连接前重新取一次设置，保证用的是设置页最新保存的参数
            ApplySettings(RuntimeSettings.Load());
            S7PlcHelper.Init(_plcIp, _plcRack, _plcSlot, _plcCpu);

            Startbutton.Enabled = false;
            Startbutton.Text = "连接中...";
            ShowStatus("正在连接 PLC " + _plcIp + " ...");

            bool connected;
            try
            {
                // 连接是阻塞操作（默认几秒），不能放 UI 线程
                connected = await Task.Run(() => S7PlcHelper.Connect());
            }
            catch (Exception ex)
            {
                connected = false;
                LogHelper.Error(ex, "PLC 连接异常");
            }

            Startbutton.Text = "开始";

            if (!connected)
            {
                Startbutton.Enabled = true;
                RefreshStatusLabels();
                LogHelper.Warn("开始生产失败：PLC 连接失败 " + _plcIp, "PLC");

                MessageBox.Show(
                    "PLC 连接失败，请依次检查：\r\n" +
                    "1. 网络是否通畅（可先 ping " + _plcIp + "）\r\n" +
                    "2. IP、机架号、槽号是否与实物一致（当前 " + _plcIp +
                    " Rack=" + _plcRack + " Slot=" + _plcSlot + "）\r\n" +
                    "3. PLC 是否允许来自远程对象的 PUT/GET 访问\r\n" +
                    "详细原因见 Logs 目录下的日志。",
                    "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isRunning = true;
            ProductionCenter.SyncState(true);   // 让「生产监控」页的状态卡同步成运行中
            Startbutton.Enabled = false;
            Stopbutton.Enabled = true;

            UpdateDeviceStatus(DeviceStatus.Running);
            WriteOperateLog("开始生产：连接设备 " + _currentDevice.DeviceName +
                            "（" + _plcIp + "）", true);

            _statusTimer.Start();
            RefreshStatusLabels();
            ShowStatus("已开始生产");
            LogHelper.Info("开始生产：" + _currentDevice.DeviceName);
        }

        private void Stopbutton_Click(object sender, EventArgs e)
        {
            StopProduction("手动停止");
            Startbutton.Text = "开始";

        }

        /// <summary>停止生产：断开 PLC、停掉定时器、设备状态回写离线</summary>
        private void StopProduction(string reason)
        {
            _statusTimer.Stop();

            try
            {
                if (S7PlcHelper.IsConnected())
                    S7PlcHelper.Disconnect();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "断开 PLC 失败", "PLC");
            }

            bool wasRunning = _isRunning;
            _isRunning = false;
            ProductionCenter.SyncState(false);

            UpdateDeviceStatus(DeviceStatus.Offline);

            if (wasRunning)
                WriteOperateLog("停止生产：" + reason, true);

            Startbutton.Enabled = true;
            Stopbutton.Text = "停止";
            RefreshStatusLabels();
            ShowStatus("已停止：" + reason);
            LogHelper.Info("停止生产：" + reason);
        }

        #endregion

        #region 状态刷新

        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            bool online = S7PlcHelper.IsConnected();

            RefreshStatusLabels();

            // 运行中掉线：自动停机，避免界面还显示"运行中"却没有任何数据
            if (_isRunning && !online)
            {
                LogHelper.Warn("检测到 PLC 连接断开，自动停止生产", "PLC");
                StopProduction("PLC 连接断开");

                MessageBox.Show("PLC 连接已断开，已自动停止生产。", "通讯中断",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 刷新顶部状态栏文字：只显示连接信息（IP、端口），不做配色、字号等额外渲染，
        /// 可跨线程调用。
        /// </summary>
        private void RefreshStatusLabels()
        {
            if (IsDisposed || toolStrip1 == null) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshStatusLabels));
                return;
            }

            // 数据库
            toolStripLabel1.Text = _dbReady ? "数据库：就绪" : "数据库：未就绪";

            // 设备：名称 + 台账里的 IP:端口
            toolStripLabel2.Text = _currentDevice == null
                ? "设备：未配置"
                : string.Format("设备：{0}  {1}:{2}",
                    _currentDevice.DeviceName, _currentDevice.IpAddress, _currentDevice.Port);

            // PLC：IP（S7 走机架/槽号，没有端口）
            toolStripLabel3.Text = "PLC：" + (string.IsNullOrEmpty(_plcIp) ? "未配置" : _plcIp);

            // TCP 监听：IP:端口
            toolStripLabel4.Text = string.Format("TCP：{0}:{1}", _listenIp, _listenPort);

            // 两个通讯口的在线情况
            toolStripLabel5.Text = string.Format("PLC {0} ｜ 客户端 {1}",
                S7PlcHelper.IsConnected() ? "在线" : "离线",
                TcpSocketHelper.GetConnectedClientCount());

            // 其余标签不使用，留空避免出现设计器占位文字
            toolStripLabel6.Text = string.Empty;
            toolStripLabel7.Text = string.Empty;
            toolStripLabel8.Text = string.Empty;
        }

        /// <summary>
        /// 设置页保存后自动刷新：重新读配置、比对差异，能热更新的立即生效，
        /// 必须重连才生效的给出提示（运行中不硬断，避免打断生产）。
        /// </summary>
        private void OnSettingsSaved(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, EventArgs>(OnSettingsSaved), sender, e);
                return;
            }

            try
            {
                string oldPlc = _plcIp + "|" + _plcRack + "|" + _plcSlot;
                string oldListen = _listenIp + "|" + _listenPort;

                RuntimeSettings fresh = RuntimeSettings.Load();
                ApplySettings(fresh);

                string newPlc = _plcIp + "|" + _plcRack + "|" + _plcSlot;
                string newListen = _listenIp + "|" + _listenPort;

                // 1) PLC 连接参数：未运行时立即按新参数重建，运行中只提示
                if (oldPlc != newPlc)
                {
                    if (_isRunning)
                    {
                        LogHelper.Warn("PLC 连接参数已修改（" + newPlc.Replace("|", " Rack=") +
                            "），需停止后重新开始生产才会生效", "PLC");
                        ShowStatus("PLC 参数已更新，停止并重新开始生产后生效");
                    }
                    else
                    {
                        S7PlcHelper.Init(_plcIp, _plcRack, _plcSlot, _plcCpu);
                        LogHelper.Info("PLC 参数已按新设置重建：" + newPlc.Replace("|", " Rack="), "PLC");
                        ShowStatus("PLC 参数已更新");
                    }
                }

                // 2) TCP 监听参数：变了就重启监听，客户端会断开重连
                if (oldListen != newListen)
                {
                    RestartTcpServer();
                    ShowStatus("TCP 监听已切换到 " + _listenIp + ":" + _listenPort);
                }

                // 3) HTTPS 超时：随时可改
                HttpsHelper.SetTimeout(fresh.UploadTimeoutSec);

                // 4) 数据库：连接在启动时建立，运行期不热切换，改了只提示重启
                string oldDb = _dbReady ? _dbFileInUse : "停用";
                string newDb = fresh.DbEnabled ? fresh.ResolveDbFile() : "停用";
                if (!string.Equals(oldDb, newDb, StringComparison.OrdinalIgnoreCase))
                {
                    LogHelper.Warn("数据库设置已修改（" + newDb + "），需重启程序后生效", "Database");
                    ShowStatus("数据库设置已修改，重启程序后生效");
                }

                // 5) 参数合法性检查，只记日志不阻断（设置页已经保存成功）
                string error = fresh.Validate();
                if (!string.IsNullOrEmpty(error))
                {
                    LogHelper.Warn("保存后的设置存在待修正项：" + error, "Settings");
                    ShowStatus("设置已保存，但有参数需要检查：" + error);
                }
                else
                {
                    ShowStatus("设置已更新");
                }

                LogHelper.Info("配置已刷新：" + fresh.Describe(), "Settings");
                RefreshStatusLabels();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "刷新设置失败", "Settings");
            }
        }

        /// <summary>按当前 _listenIp/_listenPort 重启 TCP 监听。</summary>
        private void RestartTcpServer()
        {
            try
            {
                TcpSocketHelper.StopServer();
                LogHelper.Info("TCP 监听已停止，准备按新参数重启", "Communication");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "停止 TCP 监听失败", "Communication");
            }

            InitTcpServer();
        }

        /// <summary>状态提示写到窗体标题，避免和状态栏的实时信息抢位置</summary>
        private void ShowStatus(string message)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(ShowStatus), message);
                return;
            }

            Text = "焊接机上位机系统 V1.0 - " + message;
        }

        #endregion

        #region 数据库回写

        /// <summary>设备状态回写（只改 status 一列，不动别的字段）</summary>
        private void UpdateDeviceStatus(DeviceStatus status)
        {
            if (!_dbReady || _currentDevice == null) return;

            try
            {
                int rows = FreeSQLHelper.UpdateField<Device, int>(
                    d => d.Id == _currentDevice.Id, d => d.Status, (int)status);

                if (rows == 0)
                    LogHelper.Warn("设备状态回写未命中，设备 Id=" + _currentDevice.Id,"Database");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "设备状态回写失败","Database");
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
                    UserName = "system",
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
                LogHelper.Error(ex, "写操作日志失败", "Database");
            }
        }

        #endregion

        #region 退出清理

        /// <summary>释放通讯资源：定时器 → PLC → 设备状态 → TCP → HttpClient</summary>
        private void ShutdownProtocols()
        {
            try
            {
                _statusTimer.Stop();
                _statusTimer.Dispose();

                if (S7PlcHelper.IsConnected())
                    S7PlcHelper.Disconnect();

                UpdateDeviceStatus(DeviceStatus.Offline);

                TcpSocketHelper.StopServer();
                HttpsHelper.DisposeClient();

                LogHelper.Info("程序退出，通讯资源已释放", "Communication");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "退出清理失败", "Communication");
            }
        }

        #endregion

        #region 页面导航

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

            // 每次进入设置页前按文件重新读一次，防止外部改过 json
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

        /// <summary>进入资料中心（项目简介 + File 目录文档/图片查看）。</summary>
        private void IntroductionPagebutton_Click(object sender, EventArgs e)
        {
            ShowPage(IntroductionPage);
        }

        #endregion

        #region 辅助

        private static string SafeRemoteEndPoint(System.Net.Sockets.TcpClient client)
        {
            try { return client.Client.RemoteEndPoint.ToString(); }
            catch { return "unknown"; }
        }

        #endregion

       
    }
}