using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using Newtonsoft.Json.Linq;

namespace Helper.Config
{
    /// <summary>
    /// 运行期参数快照：把 SettingsConfig.json 里与设备、通讯、上传相关的配置
    /// 一次性读成强类型字段，供主窗体、通讯层使用。
    ///
    /// 为什么用快照：设置页保存时会把控件内容写进 JSON，主窗体只需要在
    /// 保存完成（SettingsConfigHelper.Saved）后重新 Load 一次，就能拿到
    /// “控件里刚填的值”，避免各处分散着 GetValue("通讯设置.PLC.IP地址")。
    /// </summary>
    public sealed class RuntimeSettings
    {
        // ==================== 系统设置 · 界面 / 日志 ====================
        /// <summary>主窗口标题</summary>
        public string AppTitle = "焊接机上位机系统 V1.0";

        /// <summary>日志根目录（相对程序目录），对应原来的写死值 "Logs"</summary>
        public string LogRootFolder = "Logs";

        /// <summary>日志分类名（同时是 Logs 下的子文件夹名）</summary>
        public string LogCategoryDb = "Database";
        public string LogCategoryPlc = "PLC";
        public string LogCategoryTcp = "TCP";
        public string LogCategoryMqtt = "MQTT";
        public string LogCategoryHttp = "HTTP";
        public string LogCategoryComm = "Communication";
        public string LogCategorySettings = "Settings";
        public string LogCategoryDevice = "Device";
        public string LogCategoryPage = "Page";
        public string LogCategoryProd = "Production";

        /// <summary>设备台账没有 CPU 型号时使用的默认值（S7CpuType 枚举：4=S7-1200）</summary>
        public int DefaultPlcCpuCode = 4;

        // ==================== 通讯设置 · PLC ====================
        public bool PlcEnabled = true;
        public string PlcModel = "Siemens S7-1200";
        public string PlcIp = "";
        public int PlcRack;
        public int PlcSlot = 1;
        public int PlcPort = 102;
        public int PlcReadCycleMs = 50;
        public int PlcWriteCycleMs = 100;
        public int PlcTimeoutMs = 3000;
        public int PlcReconnectSec = 5;

        // ==================== 通讯设置 · PLC · DB 块号 ====================
        public int DbWriteControl = 100;
        public int DbReadStatus = 101;
        public int DbProcessParam = 102;

        /// <summary>部件寿命计数区（DB103）：tb_part.plc_address 里的 DB 号应与它一致</summary>
        public int DbPartLife = 103;

        // ==================== 通讯设置 · 上位于 TCP 监听（可选键，缺省用默认值）====================
        public string ListenIp = "127.0.0.1";
        public int ListenPort = 8889;

        // ==================== 通讯设置 · 上位系统 MES ====================
        public bool MesEnabled;
        public string MesIp = "";
        public int MesPort = 502;
        public int MesSlaveId = 10;
        public int MesPollMs = 1000;
        public int MesHeartbeatSec = 30;

        // ==================== 通讯设置 · 焊机（Modbus RTU / RS485）====================
        public bool WeldEnabled = true;
        public string WeldConnMode = "RS485";
        public string WeldComPort = "COM3";
        public int WeldBaudRate = 115200;
        public int WeldDataBits = 8;
        public int WeldStopBits = 1;
        public string WeldParity = "None";
        public string WeldProtocol = "Modbus RTU";
        public int WeldStation = 1;
        public int WeldTimeoutMs = 1000;
        public int WeldRetry = 3;

        // ==================== 通讯设置 · 扫码枪 ====================
        public bool ScannerEnabled = true;
        public string ScannerComPort = "COM5";
        public int ScannerBaudRate = 9600;
        public int ScannerDataBits = 8;
        public int ScannerStopBits = 1;
        public string ScannerParity = "None";
        public string ScannerTerminator = "CR";
        public int ScannerTimeoutMs = 3000;

        // ==================== 通讯设置 · 上位机 TCP（心跳）====================
        public int TcpHeartbeatSec = 30;

        // ==================== 通讯设置 · 通用 ====================
        public bool CommLog = true;
        public string LogLevel = "Info";
        public int BufferCount = 5000;
        public bool AutoReconnect = true;

        /// <summary>状态栏 / 界面刷新周期（毫秒），原来写死在 MainForm 的 1000</summary>
        public int StatusRefreshMs = 1000;

        /// <summary>HTTPS 公共请求头里的 User-Agent，原来写死在 MainForm 的 "WeldHmi/1.0"</summary>
        public string UserAgent = DefaultUserAgent;

        /// <summary>PLC 通讯超时的代码兜底值（配置里取不到时用），集中一处便于调整</summary>
        public const int DefaultPlcTimeoutMs = 3000;

        /// <summary>默认 User-Agent（配置里取不到时用）</summary>
        public const string DefaultUserAgent = "WeldHmi/1.0";

        // ==================== 通讯设置 · 数据库 ====================
        /// <summary>是否启用数据库；关闭后程序不连库，所有落库操作跳过</summary>
        public bool DbEnabled = true;

        /// <summary>数据库文件：相对路径按程序目录（exe 所在目录）解析</summary>
        public string DbFile = "3.db";

        /// <summary>启动时是否把实体结构自动同步到库（生产环境建议关闭）</summary>
        public bool DbAutoSync = false;

        /// <summary>连接超时（秒），写进连接串的 Default Timeout</summary>
        public int DbTimeoutSec = 15;

        // ==================== 上传设置 ====================
        public bool UploadEnabled = true;
        public string UploadProtocol = "HTTP";
        public string UploadUrl = "";
        public int UploadTimeoutSec = 15;
        public int UploadRetry = 3;
        public int UploadRetryIntervalSec = 10;
        public int UploadBatchCount = 50;

        // ==================== SFC 模组（SFC / MES 工单与过站接口）====================
        /// <summary>是否启用 SFC 接口；关闭后页面只做本地模拟与查询</summary>
        public bool SfcEnabled = true;

        /// <summary>SFC 服务根地址，例如 http://10.10.20.5:8080/api/sfc（末尾斜杠会自动去掉）</summary>
        public string SfcBaseUrl = "";

        /// <summary>站别代码（报文里的 station）</summary>
        public string SfcStation = "";

        /// <summary>线别代码（报文里的 line）</summary>
        public string SfcLine = "";

        /// <summary>接口 Token（非空时按 Authorization: Bearer 发送）</summary>
        public string SfcToken = "";

        /// <summary>接口超时（秒）</summary>
        public int SfcTimeoutSec = 5;

        /// <summary>失败重试次数</summary>
        public int SfcRetry = 1;

        /// <summary>是否默认走本地模拟应答（现场没有 MES 时调试用）</summary>
        public bool SfcMockMode = false;

        // ==================== Trace 模组（追溯码绑定 / 上传 / 查询）====================
        /// <summary>是否启用追溯上传接口；关闭后只做本地绑定与本地追溯</summary>
        public bool TraceEnabled = true;

        /// <summary>追溯服务根地址，例如 http://10.10.20.5:8080/api/trace（末尾斜杠会自动去掉）</summary>
        public string TraceBaseUrl = "";

        /// <summary>站别代码（报文里的 station）</summary>
        public string TraceStation = "";

        /// <summary>线别代码（报文里的 line）</summary>
        public string TraceLine = "";

        /// <summary>接口 Token（非空时按 Authorization: Bearer 发送）</summary>
        public string TraceToken = "";

        /// <summary>接口超时（秒）</summary>
        public int TraceTimeoutSec = 5;

        /// <summary>失败重试次数</summary>
        public int TraceRetry = 1;

        /// <summary>是否默认走本地模拟应答</summary>
        public bool TraceMockMode = false;

        /// <summary>绑定成功后是否自动上传一次</summary>
        public bool TraceAutoUpload = false;

        /// <summary>是否允许页面轮询 PLC 追溯交互区（DB107）</summary>
        public bool TracePlcEnabled = false;

        /// <summary>PLC 追溯交互 DB 块号（读写字符串与请求位）</summary>
        public int TraceDbBlock = 107;

        // ==================== 云智判 ====================
        public bool CloudEnabled = true;
        public string CloudUrl = "";
        public string CloudModel = "";
        public string CloudModelVersion = "";
        public int CloudTimeoutSec = 10;
        public int CloudRetry = 2;

        /// <summary>数据来源配置文件路径，写日志时用。</summary>
        public string SourcePath = "";

        /// <summary>本次读取时配置文件里缺失、已被自动补上的键路径。</summary>
        public string[] AddedKeys = new string[0];

        /// <summary>从 SettingsConfig.json 读一份快照；文件缺失或字段异常时用默认值兜底。</summary>
        public static RuntimeSettings Load()
        {
            RuntimeSettings s = new RuntimeSettings();

            s.SourcePath = SettingsConfigHelper.FilePath;

            // ---------------- 系统设置（窗口标题、日志目录与分类名）----------------
            s.AppTitle = Text("系统设置.窗口标题", s.AppTitle);
            s.LogRootFolder = Text("系统设置.日志.根目录", s.LogRootFolder);
            s.LogCategoryDb = Text("系统设置.日志.分类.数据库", s.LogCategoryDb);
            s.LogCategoryPlc = Text("系统设置.日志.分类.PLC", s.LogCategoryPlc);
            s.LogCategoryTcp = Text("系统设置.日志.分类.TCP", s.LogCategoryTcp);
            s.LogCategoryMqtt = Text("系统设置.日志.分类.MQTT", s.LogCategoryMqtt);
            s.LogCategoryHttp = Text("系统设置.日志.分类.HTTP", s.LogCategoryHttp);
            s.LogCategoryComm = Text("系统设置.日志.分类.通讯", s.LogCategoryComm);
            s.LogCategorySettings = Text("系统设置.日志.分类.设置", s.LogCategorySettings);
            s.LogCategoryDevice = Text("系统设置.日志.分类.设备", s.LogCategoryDevice);
            s.LogCategoryPage = Text("系统设置.日志.分类.页面", s.LogCategoryPage);
            s.LogCategoryProd = Text("系统设置.日志.分类.生产", s.LogCategoryProd);
            s.DefaultPlcCpuCode = Int("系统设置.PLC默认CPU型号", 4, 1, 6);

            s.PlcEnabled = Bool("通讯设置.PLC.启用", s.PlcEnabled);
            s.PlcModel = Text("通讯设置.PLC.型号", s.PlcModel);
            s.PlcIp = Text("通讯设置.PLC.IP地址", "");
            s.PlcRack = Int("通讯设置.PLC.机架号", 0, 0, 7);
            s.PlcSlot = Int("通讯设置.PLC.槽号", 1, 0, 31);
            s.PlcPort = Int("通讯设置.PLC.端口", 102, 1, 65535);
            s.PlcReadCycleMs = Int("通讯设置.PLC.读取周期毫秒", 50, 10, 60000);
            s.PlcWriteCycleMs = Int("通讯设置.PLC.写入周期毫秒", 100, 10, 60000);
            s.PlcTimeoutMs = Int("通讯设置.PLC.超时毫秒", 3000, 100, 60000);
            s.PlcReconnectSec = Int("通讯设置.PLC.重连间隔秒", 5, 1, 600);

            s.DbWriteControl = Int("通讯设置.PLC.DB块号.写控制", 100, 1, 65535);
            s.DbReadStatus = Int("通讯设置.PLC.DB块号.读状态", 101, 1, 65535);
            s.DbProcessParam = Int("通讯设置.PLC.DB块号.工艺参数", 102, 1, 65535);
            s.DbPartLife = Int("通讯设置.PLC.DB块号.部件寿命", 103, 1, 65535);

            // 监听地址/端口：配置里有就用配置，没有就沿用程序默认
            s.ListenIp = Text("通讯设置.上位机TCP.监听IP", s.ListenIp);
            s.ListenPort = Int("通讯设置.上位机TCP.监听端口", s.ListenPort, 1, 65535);

            s.MesEnabled = Bool("通讯设置.上位系统MES.启用", false);
            s.MesIp = Text("通讯设置.上位系统MES.IP地址", "");
            s.MesPort = Int("通讯设置.上位系统MES.端口", 502, 1, 65535);
            s.MesSlaveId = Int("通讯设置.上位系统MES.从站号", 10, 1, 247);
            s.MesPollMs = Int("通讯设置.上位系统MES.轮询间隔毫秒", 1000, 50, 600000);
            s.MesHeartbeatSec = Int("通讯设置.上位系统MES.心跳间隔秒", 30, 1, 3600);

            s.WeldEnabled = Bool("通讯设置.焊机.启用", true);
            s.WeldConnMode = Text("通讯设置.焊机.连接方式", "RS485");
            s.WeldComPort = Text("通讯设置.焊机.串口号", "COM3");
            s.WeldBaudRate = Int("通讯设置.焊机.波特率", 115200, 1200, 921600);
            s.WeldDataBits = Int("通讯设置.焊机.数据位", 8, 5, 8);
            s.WeldStopBits = Int("通讯设置.焊机.停止位", 1, 1, 2);
            s.WeldParity = Text("通讯设置.焊机.校验位", "None");
            s.WeldProtocol = Text("通讯设置.焊机.协议", "Modbus RTU");
            s.WeldStation = Int("通讯设置.焊机.站号", 1, 1, 247);
            s.WeldTimeoutMs = Int("通讯设置.焊机.超时毫秒", 1000, 50, 60000);
            s.WeldRetry = Int("通讯设置.焊机.通讯重试次数", 3, 0, 10);

            s.ScannerEnabled = Bool("通讯设置.扫码枪.启用", true);
            s.ScannerComPort = Text("通讯设置.扫码枪.串口号", "COM5");
            s.ScannerBaudRate = Int("通讯设置.扫码枪.波特率", 9600, 1200, 921600);
            s.ScannerDataBits = Int("通讯设置.扫码枪.数据位", 8, 5, 8);
            s.ScannerStopBits = Int("通讯设置.扫码枪.停止位", 1, 1, 2);
            s.ScannerParity = Text("通讯设置.扫码枪.校验位", "None");
            s.ScannerTerminator = Text("通讯设置.扫码枪.结束符", "CR");
            s.ScannerTimeoutMs = Int("通讯设置.扫码枪.超时毫秒", 3000, 50, 60000);

            s.TcpHeartbeatSec = Int("通讯设置.上位机TCP.心跳间隔秒", 30, 1, 3600);

            s.CommLog = Bool("通讯设置.通用.通讯日志", true);
            s.LogLevel = Text("通讯设置.通用.日志级别", "Info");
            s.BufferCount = Int("通讯设置.通用.断线缓存条数", 5000, 0, 1000000);
            s.AutoReconnect = Bool("通讯设置.通用.自动重连", true);
            s.StatusRefreshMs = Int("通讯设置.通用.状态刷新间隔毫秒", 1000, 100, 60000);
            s.UserAgent = Text("通讯设置.通用.UserAgent", DefaultUserAgent);

            s.DbEnabled = Bool("通讯设置.数据库.启用", true);
            s.DbFile = Text("通讯设置.数据库.文件", "3.db");
            s.DbAutoSync = Bool("通讯设置.数据库.自动建表", false);
            s.DbTimeoutSec = Int("通讯设置.数据库.连接超时秒", 15, 1, 600);

            s.UploadEnabled = Bool("上传设置.启用", true);
            s.UploadProtocol = Text("上传设置.协议", "HTTP");
            s.UploadUrl = Text("上传设置.服务器地址", "");
            s.UploadTimeoutSec = Int("上传设置.超时秒", 15, 1, 600);
            s.UploadRetry = Int("上传设置.重试次数", 3, 0, 10);
            s.UploadRetryIntervalSec = Int("上传设置.重试间隔秒", 10, 1, 600);
            s.UploadBatchCount = Int("上传设置.批量上传条数", 50, 1, 1000);

            s.SfcEnabled = Bool("SFC模组.启用", true);
            s.SfcBaseUrl = Text("SFC模组.服务地址", "");
            s.SfcStation = Text("SFC模组.站别", "");
            s.SfcLine = Text("SFC模组.线别", "");
            s.SfcToken = Text("SFC模组.Token", "");
            s.SfcTimeoutSec = Int("SFC模组.超时秒", 5, 1, 600);
            s.SfcRetry = Int("SFC模组.重试次数", 1, 0, 10);
            s.SfcMockMode = Bool("SFC模组.本地模拟", false);

            s.TraceEnabled = Bool("Trace模组.启用", true);
            s.TraceBaseUrl = Text("Trace模组.服务地址", "");
            s.TraceStation = Text("Trace模组.站别", "");
            s.TraceLine = Text("Trace模组.线别", "");
            s.TraceToken = Text("Trace模组.Token", "");
            s.TraceTimeoutSec = Int("Trace模组.超时秒", 5, 1, 600);
            s.TraceRetry = Int("Trace模组.重试次数", 1, 0, 10);
            s.TraceMockMode = Bool("Trace模组.本地模拟", false);
            s.TraceAutoUpload = Bool("Trace模组.绑定后自动上传", false);
            s.TracePlcEnabled = Bool("Trace模组.读PLC", false);
            s.TraceDbBlock = Int("Trace模组.DB块号", 107, 1, 65535);

            s.CloudEnabled = Bool("云智判.启用", true);            s.CloudUrl = Text("云智判.服务地址", "");
            s.CloudModel = Text("云智判.模型名称", "");
            s.CloudModelVersion = Text("云智判.模型版本", "");
            s.CloudTimeoutSec = Int("云智判.超时秒", 10, 1, 600);
            s.CloudRetry = Int("云智判.失败重试次数", 2, 0, 10);

            // 上面任何一项在文件里没有时，EnsureValue 已经写进内存，这里一次性落盘补齐
            s.AddedKeys = SettingsConfigHelper.GetMissingValues();
            SettingsConfigHelper.FlushMissing();

            return s;
        }

        /// <summary>
        /// 把「数据库.文件」解析成绝对路径：相对路径按程序目录解析，
        /// 绝对路径原样返回，空值时回退到默认库文件名 3.db。
        /// </summary>
        public string ResolveDbFile()
        {
            string file = string.IsNullOrWhiteSpace(DbFile) ? "3.db" : DbFile.Trim();

            try
            {
                file = Environment.ExpandEnvironmentVariables(file);
                return Path.IsPathRooted(file)
                    ? Path.GetFullPath(file)
                    : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file));
            }
            catch
            {
                // 路径里有非法字符时原样返回，交给连接层抛明确异常
                return file;
            }
        }

        /// <summary>
        /// 按当前设置拼 SQLite 连接串。设置页的「测试连接」和 MainForm 初始化
        /// 共用这一个方法，保证测的就是实际会用的连接。
        /// </summary>
        public string BuildDbConnectionString()
        {
            return "Data Source=" + ResolveDbFile() + ";Default Timeout=" + DbTimeoutSec;
        }

        /// <summary>
        /// 校验参数合法性；返回空串表示通过，否则返回可直接提示给用户的原因。
        /// 用于「开始生产」前和「设置保存后」的兜底检查。
        /// </summary>
        public string Validate()
        {
            List<string> errors = new List<string>();

            if (PlcEnabled)
            {
                if (string.IsNullOrEmpty(PlcIp))
                    errors.Add("PLC 未填写 IP 地址");
                else if (!IsValidHost(PlcIp))
                    errors.Add("PLC IP 地址格式不正确：" + PlcIp);
            }

            if (PlcPort < 1 || PlcPort > 65535) errors.Add("PLC 端口超出范围：" + PlcPort);
            if (ListenPort < 1 || ListenPort > 65535) errors.Add("TCP 监听端口超出范围：" + ListenPort);
            if (!IsValidHost(ListenIp)) errors.Add("TCP 监听 IP 格式不正确：" + ListenIp);

            if (UploadEnabled)
            {
                if (string.IsNullOrEmpty(UploadUrl))
                    errors.Add("上传服务器地址为空");
                else if (!Uri.IsWellFormedUriString(UploadUrl, UriKind.Absolute))
                    errors.Add("上传服务器地址格式不正确：" + UploadUrl);
            }

            if (CloudEnabled && !string.IsNullOrEmpty(CloudUrl) &&
                !Uri.IsWellFormedUriString(CloudUrl, UriKind.Absolute))
                errors.Add("云智判服务地址格式不正确：" + CloudUrl);

            if (MesEnabled && string.IsNullOrEmpty(MesIp))
                errors.Add("已启用上位系统 MES，但未填写 IP 地址");

            if (DbEnabled && string.IsNullOrWhiteSpace(DbFile))
                errors.Add("已启用数据库，但未填写数据库文件");

            return string.Join("；", errors.ToArray());
        }

        /// <summary>一行摘要，写启动日志时用。</summary>
        public string Describe()
        {
            return string.Format(
                "PLC={0} {1} Rack={2} Slot={3} Port={4} 读周期={5}ms 写周期={6}ms；" +
                "TCP 监听 {7}:{8} 心跳 {9}s；MES={10} {11}:{12} 从站 {13}；" +
                "焊机={14} {15} {16}({17},{18},{19},{20}) 站号 {21}；扫码枪={22} {23}({24})；" +
                "数据库={25}；上传 {26}（超时 {27}s）；云智判 {28}",
                PlcEnabled ? "启用" : "停用", PlcIp, PlcRack, PlcSlot, PlcPort, PlcReadCycleMs, PlcWriteCycleMs,
                ListenIp, ListenPort, TcpHeartbeatSec,
                MesEnabled ? "启用" : "停用", MesIp, MesPort, MesSlaveId,
                WeldEnabled ? "启用" : "停用", WeldConnMode, WeldComPort, WeldBaudRate, WeldDataBits, WeldStopBits, WeldParity, WeldStation,
                ScannerEnabled ? "启用" : "停用", ScannerComPort, ScannerBaudRate,
                DbEnabled ? ResolveDbFile() : "停用",
                UploadEnabled ? UploadUrl : "停用", UploadTimeoutSec,
                CloudEnabled ? CloudModel : "停用");
        }

        #region 取值工具

        /// <summary>
        /// 判断主机名/IP 是否合法。
        /// 注意：.NET 的 IPAddress.TryParse 会把 "192.168.0" 解析成 192.168.0.0，
        /// 而 Uri.CheckHostName 又会把半截 IP 当合法域名放过，所以这里对“纯数字+点”
        /// 的输入要求必须是标准四段 IPv4。
        /// </summary>
        private static bool IsValidHost(string host)
        {
            if (string.IsNullOrWhiteSpace(host)) return false;

            host = host.Trim();

            bool digitsAndDots = true;
            for (int i = 0; i < host.Length && digitsAndDots; i++)
            {
                if (!char.IsDigit(host[i]) && host[i] != '.') digitsAndDots = false;
            }

            if (digitsAndDots)
            {
                string[] octets = host.Split('.');
                if (octets.Length != 4) return false;

                for (int i = 0; i < octets.Length; i++)
                {
                    if (octets[i].Length == 0 || octets[i].Length > 3) return false;

                    int value;
                    if (!int.TryParse(octets[i], out value) || value < 0 || value > 255) return false;
                }

                return true;
            }

            return Uri.CheckHostName(host) == UriHostNameType.Dns;
        }

        private static string Text(string path, string fallback)
        {
            JToken token = SettingsConfigHelper.EnsureValue(path, fallback);
            if (token == null || token.Type == JTokenType.Null) return fallback;

            string text = token.ToString().Trim();
            return text.Length == 0 ? fallback : text;
        }

        private static int Int(string path, int fallback, int min, int max)
        {
            JToken token = SettingsConfigHelper.EnsureValue(path, fallback);
            int value = fallback;

            if (token != null && token.Type != JTokenType.Null)
                int.TryParse(token.ToString(), out value);

            if (value < min) value = min;
            if (value > max) value = max;
            return value;
        }

        private static bool Bool(string path, bool fallback)
        {
            JToken token = SettingsConfigHelper.EnsureValue(path, fallback);
            if (token == null || token.Type == JTokenType.Null) return fallback;

            if (token.Type == JTokenType.Boolean) return token.Value<bool>();

            bool value;
            return bool.TryParse(token.ToString(), out value) ? value : fallback;
        }

        #endregion
    }
}