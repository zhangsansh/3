using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using FreeSql;
using Helper;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 主窗体：负责各协议的初始化（日志 → 数据库 → 设备台账 → S7 → TCP → HTTPS），
    /// 「开始」按钮负责建立 PLC 连接并把设备置为运行状态。
    /// </summary>
    public partial class MainForm : Form
    {
        #region 常量与字段

        /// <summary>SQLite 数据库文件名，随程序放在 bin 目录</summary>
        private const string DbFileName = "3.db";

        /// <summary>TCP 服务监听 IP，供 MES / 上位系统接入</summary>
        private const string TcpListenIp = "127.0.0.1";

        /// <summary>TCP 服务监听端口，供 MES / 上位系统接入</summary>
        private const int TcpListenPort = 8889;

        /// <summary>状态刷新定时器：刷新在线状态、显示时间，掉线时自动停机</summary>
        private readonly System.Windows.Forms.Timer _statusTimer = new System.Windows.Forms.Timer();

        /// <summary>数据库是否就绪，未就绪时不允许开始生产</summary>
        private bool _dbReady;

        /// <summary>当前设备台账（tb_device 中第一条启用记录）</summary>
        private Device _currentDevice;

        /// <summary>是否已开始生产（PLC 已连接、按钮已切换）</summary>
        private bool _isRunning;

        /// <summary>当前设备台账，供子页面读取</summary>
        public Device CurrentDevice { get { return _currentDevice; } }

        /// <summary>是否处于运行状态</summary>
        public bool IsRunning { get { return _isRunning; } }

        #endregion

        public MainForm()
        {
            InitializeComponent();

            _statusTimer.Interval = 1000;
            _statusTimer.Tick += StatusTimer_Tick;
        }

        #region 窗体生命周期

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Text = "焊接机上位机系统 V1.0";
            InitProtocols();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ShutdownProtocols();
            base.OnFormClosing(e);
        }

        #endregion

        #region 协议初始化

        /// <summary>
        /// 依次初始化：日志 → 数据库 → 设备台账 → S7 → TCP 服务 → HTTPS 客户端。
        /// 每项独立 try/catch，单项失败不影响其它协议，失败原因统一落日志。
        /// </summary>
        private void InitProtocols()
        {
            LogHelper.Info("================ 程序启动 ================");

            InitDatabase();
            InitDevice();
            InitS7();
            InitTcpServer();
            InitHttp();

            RefreshStatusLabels();
        }

        /// <summary>数据库：SQLite + FreeSql，库文件必须随程序存在，不做自动建表</summary>
        private void InitDatabase()
        {
            try
            {
                string dbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbFileName);
                if (!File.Exists(dbFile))
                    throw new FileNotFoundException("数据库文件不存在：" + dbFile);

                FreeSQLHelper.Init("Data Source=" + dbFile, DataType.Sqlite, false, null);
                _dbReady = FreeSQLHelper.IsInitialized;

                LogHelper.Info("数据库初始化完成：" + dbFile);
            }
            catch (Exception ex)
            {
                _dbReady = false;
                LogHelper.Error(ex, "数据库初始化失败");

                MessageBox.Show(
                    "数据库初始化失败，程序无法开始生产。\r\n" + ex.Message,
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
                    LogHelper.Warn("tb_device 中没有启用的设备，请先在设备台账中配置");
                    return;
                }

                LogHelper.Info(string.Format("加载设备：{0}（{1}）{2}:{3}，协议={4}，CPU={5}",
                    _currentDevice.DeviceCode,
                    _currentDevice.DeviceName,
                    _currentDevice.IpAddress,
                    _currentDevice.Port,
                    ((LinkProtocol)_currentDevice.Protocol).ToText(),
                    ((S7CpuType)_currentDevice.CpuType).ToText()));
            }
            catch (Exception ex)
            {
                _currentDevice = null;
                LogHelper.Error(ex, "读取设备台账失败");
            }
        }

        /// <summary>S7：只设置连接参数，真正连接放在「开始」按钮，避免启动时卡界面</summary>
        private void InitS7()
        {
            if (_currentDevice == null) return;

            try
            {
                if (string.IsNullOrWhiteSpace(_currentDevice.IpAddress))
                {
                    LogHelper.Warn("设备未配置 IP 地址，跳过 S7 初始化");
                    return;
                }

                S7PlcHelper.Init(_currentDevice.IpAddress,
                    _currentDevice.RackNo,
                    _currentDevice.SlotNo,
                    _currentDevice.CpuType);

                LogHelper.Info(string.Format("S7 参数初始化完成：{0} Rack={1} Slot={2}",
                    _currentDevice.IpAddress, _currentDevice.RackNo, _currentDevice.SlotNo));
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "S7 参数初始化失败");
            }
        }

        /// <summary>TCP：启动监听服务，供 MES / 扫码枪等外部系统接入</summary>
        private void InitTcpServer()
        {
            try
            {
                TcpSocketHelper.OnClientConnected = client =>
                {
                    LogHelper.Info("TCP 客户端接入：" + SafeRemoteEndPoint(client));
                    RefreshStatusLabels();
                };

                TcpSocketHelper.OnClientDisconnected = client =>
                {
                    LogHelper.Info("TCP 客户端断开：" + SafeRemoteEndPoint(client));
                    RefreshStatusLabels();
                };

                TcpSocketHelper.OnServerReceiveMessage = (client, msg) =>
                {
                    // 回调在接收线程里，只记日志，不碰界面
                    LogHelper.Info("TCP 收到 [" + SafeRemoteEndPoint(client) + "]：" + msg);
                };

                TcpSocketHelper.StartServer(TcpListenIp, TcpListenPort);
                LogHelper.Info("TCP 服务已启动，监听端口 " + TcpListenPort);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "TCP 服务启动失败（端口 " + TcpListenPort + "）");
            }
        }

        /// <summary>HTTPS：HttpClient 是懒加载的静态实例，这里设置超时和公共请求头即可</summary>
        private void InitHttp()
        {
            try
            {
                HttpsHelper.SetTimeout(20);
                HttpsHelper.SetCommonHeader("User-Agent", "WeldHmi/1.0");
                LogHelper.Info("HTTPS 客户端初始化完成，超时 20 秒");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "HTTPS 客户端初始化失败");
            }
        }

        #endregion

        #region 开始 / 停止

        private async void Startbutton_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            if (!_dbReady)
            {
                MessageBox.Show("数据库未就绪，无法开始生产。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentDevice == null)
            {
                MessageBox.Show("未找到启用的设备，请先在设备台账中配置。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_currentDevice.IpAddress))
            {
                MessageBox.Show("设备未配置 IP 地址，无法连接 PLC。", "提示",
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

            Startbutton.Enabled = false;
            Startbutton.Text = "连接中...";
            ShowStatus("正在连接 PLC " + _currentDevice.IpAddress + " ...");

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
                LogHelper.Warn("开始生产失败：PLC 连接失败 " + _currentDevice.IpAddress);

                MessageBox.Show(
                    "PLC 连接失败，请依次检查：\r\n" +
                    "1. 网络是否通畅（可先 ping " + _currentDevice.IpAddress + "）\r\n" +
                    "2. IP、机架号、槽号是否与实物一致\r\n" +
                    "3. PLC 是否允许来自远程对象的 PUT/GET 访问\r\n" +
                    "详细原因见 Logs 目录下的日志。",
                    "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isRunning = true;
            Startbutton.Enabled = false;
            Stopbutton.Enabled = true;

            UpdateDeviceStatus(DeviceStatus.Running);
            WriteOperateLog("开始生产：连接设备 " + _currentDevice.DeviceName +
                            "（" + _currentDevice.IpAddress + "）", true);

            _statusTimer.Start();
            RefreshStatusLabels();
            ShowStatus("已开始生产");
            LogHelper.Info("开始生产：" + _currentDevice.DeviceName);
        }

        private void Stopbutton_Click(object sender, EventArgs e)
        {
            StopProduction("手动停止");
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
                LogHelper.Error(ex, "断开 PLC 失败");
            }

            bool wasRunning = _isRunning;
            _isRunning = false;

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
                LogHelper.Warn("检测到 PLC 连接断开，自动停止生产");
                StopProduction("PLC 连接断开");

                MessageBox.Show("PLC 连接已断开，已自动停止生产。", "通讯中断",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>刷新顶部状态栏：数据库 / 设备 / TCP / PLC，可跨线程调用</summary>
        private void RefreshStatusLabels()
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshStatusLabels));
                return;
            }

            toolStripLabel1.Text = _dbReady ? "数据库：就绪" : "数据库：未就绪";
            toolStripLabel1.ForeColor = _dbReady ? Color.Green : Color.Red;

            if (_currentDevice == null)
            {
                toolStripLabel2.Text = "设备：未配置";
                toolStripLabel2.ForeColor = Color.DarkOrange;
            }
            else
            {
                toolStripLabel2.Text = string.Format("设备：{0} {1}",
                    _currentDevice.DeviceName, _currentDevice.IpAddress);
                toolStripLabel2.ForeColor = Color.Black;
            }

            int clientCount = TcpSocketHelper.GetConnectedClientCount();
            toolStripLabel4.Text = string.Format("TCP：{0} 监听 {1}，客户端 {2}",TcpListenIp ,TcpListenPort, clientCount);
            toolStripLabel4.ForeColor = clientCount > 0 ? Color.Green : Color.Black;

            bool online = S7PlcHelper.IsConnected();
            toolStripLabel5.Text = string.Format("PLC：{0}  {1:HH:mm:ss}",
                online ? "在线" : "离线", DateTime.Now);
            toolStripLabel5.ForeColor = online ? Color.Green : Color.Red;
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
                    LogHelper.Warn("设备状态回写未命中，设备 Id=" + _currentDevice.Id);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "设备状态回写失败");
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
                LogHelper.Error(ex, "写操作日志失败");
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

                LogHelper.Info("程序退出，通讯资源已释放");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "退出清理失败");
            }
        }

        #endregion

        #region 页面导航

        private void HomePagebutton_Click(object sender, EventArgs e)
        {
            //FormFactory.GetOrOpenForm<FormA>();
            // FormFactory.GetOrOpenForm(() => new FormB("测试参数"));
            //FormFactory.ShowControlInContainer<HomePageFrom>(panel1);
            FormFactory.ShowInContainer<HomePageUC>(panel1);
        }

        private void DataPagebutton_Click(object sender, EventArgs e)
        {
            //FormFactory.ShowInContainer<HomePageFrom>(panel1);
            //FormFactory.ShowInContainer<Form2>(panel1);
            FormFactory.ShowInContainer<DataPageUC>(panel1);
        }

        /// <summary>进入资料中心（项目简介 + File 目录文档/图片查看）。</summary>
        private void IntroductionPagebutton_Click(object sender, EventArgs e)
        {
            FormFactory.ShowInContainer<IntroductionPageUC>(panel1);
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