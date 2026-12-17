using S7.Net;
using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Helper
{
    #region DB 区点位地址（文本地址解析结果）

    /// <summary>
    /// DB 区点位的取值类型：决定读几个字节、怎么解码。
    /// Word/DWord 只是“位宽”，具体按有符号还是无符号看这里。
    /// </summary>
    public enum PlcValueKind
    {
        /// <summary>位（1 bit，DBX）</summary>
        Bool,
        /// <summary>字节（1 byte，DBB）</summary>
        Byte,
        /// <summary>短整型（2 byte，DBW，有符号）</summary>
        Int16,
        /// <summary>字（2 byte，DBW，无符号）</summary>
        UInt16,
        /// <summary>双整型（4 byte，DBD，有符号）</summary>
        Int32,
        /// <summary>浮点数（4 byte，DBD）</summary>
        Real,
        /// <summary>S7 String（2 字节头 + 字符，DBB）</summary>
        String
    }

    /// <summary>
    /// DB 区点位地址。
    /// 支持的文本形式（页面 / 数据库里保存的就是这种写法）：
    ///     DB104.DBX0.0    位     → Kind=Bool，ByteOffset=0，BitOffset=0
    ///     DB104.DBB8      字节   → Kind=Byte
    ///     DB104.DBW2      字     → Kind=Int16 / UInt16
    ///     DB104.DBD4      双字   → Kind=Real / Int32
    ///     DB104.DBB10.20  S7 字符串（起始 10，最大长度 20）→ Kind=String，Length=20
    /// 解析出来的是“纯数据”，不含连接信息，可以安全地跨线程传递与缓存。
    /// </summary>
    public struct PlcDbAddress
    {
        /// <summary>DB 块号（1~65535）</summary>
        public int DbNumber;

        /// <summary>字节偏移（0 起）</summary>
        public int ByteOffset;

        /// <summary>位偏移 0~7，仅 Bool 使用</summary>
        public int BitOffset;

        /// <summary>S7 String 的最大长度（不含 2 字节头），仅 String 使用</summary>
        public int Length;

        /// <summary>取值类型</summary>
        public PlcValueKind Kind;

        /// <summary>该点位占用的字节数（String 含 2 字节头）</summary>
        public int ByteLength
        {
            get
            {
                switch (Kind)
                {
                    case PlcValueKind.Bool:
                    case PlcValueKind.Byte:
                        return 1;
                    case PlcValueKind.Int16:
                    case PlcValueKind.UInt16:
                        return 2;
                    case PlcValueKind.Int32:
                    case PlcValueKind.Real:
                        return 4;
                    case PlcValueKind.String:
                        return (Length <= 0 ? 0 : Length) + 2;
                    default:
                        return 1;
                }
            }
        }

        /// <summary>是否为位地址</summary>
        public bool IsBit
        {
            get { return Kind == PlcValueKind.Bool; }
        }

        /// <summary>还原成标准文本地址，用于日志、界面展示与回写数据库</summary>
        public override string ToString()
        {
            switch (Kind)
            {
                case PlcValueKind.Bool:
                    return string.Format("DB{0}.DBX{1}.{2}", DbNumber, ByteOffset, BitOffset);
                case PlcValueKind.Byte:
                    return string.Format("DB{0}.DBB{1}", DbNumber, ByteOffset);
                case PlcValueKind.Int16:
                case PlcValueKind.UInt16:
                    return string.Format("DB{0}.DBW{1}", DbNumber, ByteOffset);
                case PlcValueKind.Int32:
                case PlcValueKind.Real:
                    return string.Format("DB{0}.DBD{1}", DbNumber, ByteOffset);
                case PlcValueKind.String:
                    return string.Format("DB{0}.DBB{1}.{2}", DbNumber, ByteOffset, Length);
                default:
                    return string.Format("DB{0}.DBB{1}", DbNumber, ByteOffset);
            }
        }
    }

    #endregion

    /// <summary>
    /// 西门子 S7 通讯统一入口（S7.Net 的薄封装，全项目共用这一个实例）。
    ///
    /// 设计约定（各页面按这套约定调用，不要自己 new Plc）：
    /// 1. 连接由 MainForm 统管：启动 / 开始生产时 Configure + Connect，停机 / 退出时 Disconnect + Reset；
    ///    页面只判断 <see cref="IsConnected"/> 再读写，不负责连接与重连。
    /// 2. 读写方法全部“不抛异常”：失败时返回 null / 0 / false / ""，具体原因写进 <see cref="LastError"/>；
    ///    需要区分“读到 0”和“读失败”的页面用 Try 版本。
    /// 3. 所有读写经同一把锁串行化——S7.Net 的 Plc 实例不是线程安全的，而本项目多个页面各自用定时器
    ///    在后台线程轮询，不加锁会出现“报文错位 / 偶发读取失败”。
    /// 4. 连接参数、超时都来自配置（通讯设置.PLC），这里不写死任何 IP / 端口。
    /// 5. 失败日志按“同类错误 5 秒一条”节流，页面高频轮询不会把 Logs\PLC 刷爆。
    /// </summary>
    public static class S7PlcHelper
    {
        #region 0. 使用示例

        /*
         * 一、连接（只在 MainForm 里调用）
         *      S7PlcHelper.Configure("192.168.0.10", 0, 1, 4, 3000);   // IP, 机架, 槽号, CPU 型号代码, 超时
         *      bool ok = S7PlcHelper.Connect();
         *      ...
         *      S7PlcHelper.Disconnect();
         *      S7PlcHelper.Reset();                                     // 退出前彻底释放
         *
         * 二、页面按点位读（沿用项目里各页面现有写法，失败返回 0 / false / "" / null）
         *      byte[] head = S7PlcHelper.ReadDbBytes(104, 0, 32);       // 一次读一段，自己切片
         *      bool   b    = S7PlcHelper.ReadDbBit(104, 28, 1);
         *      short  i    = S7PlcHelper.ReadDbInt16(104, 8);
         *      float  r    = S7PlcHelper.ReadDbReal(104, 4);
         *      string s    = S7PlcHelper.ReadDbString(107, 4);
         *
         * 三、需要区分“值是 0”和“读失败”时用 Try 版
         *      float v;
         *      if (S7PlcHelper.TryReadDbReal(106, 0, out v)) { 正常显示 v; }
         *      else { 显示 S7PlcHelper.LastError; }
         *
         * 四、按文本地址读写（点位表 / 部件台账 / 工艺参数里的 "DB102.DBD60"）
         *      PlcDbAddress addr;
         *      if (S7PlcHelper.TryParseDbAddress("DB102.DBB10.20", out addr))
         *          S7PlcHelper.WriteAddress(addr, "ABC");
         *
         * 五、状态栏 / 日志诊断
         *      S7PlcHelper.Describe();
         *      // PLC 192.168.0.10 Rack=0 Slot=1 已连接；连续失败 0；最后成功 12:00:01；无异常
         */

        #endregion

        #region 1. 字段与常量

        /// <summary>
        /// 日志分类（Logs 下的子文件夹名），默认 "PLC"。
        /// MainForm 启动时按配置（系统设置.日志.分类.PLC）统一设置，各页面不用重复指定。
        /// </summary>
        public static string LogCategory = "PLC";

        /// <summary>单次读写最多等待“通道空闲”的毫秒数：超过就判定通道忙并立即返回，避免界面卡死</summary>
        private const int ChannelWaitMs = 1500;

        /// <summary>同类失败日志的最小间隔（毫秒），避免高频轮询刷屏</summary>
        private const int FailureLogIntervalMs = 5000;

        /// <summary>单次读写允许的最大字节数（远超现场实际用量，只用于拦住明显写错的长度）</summary>
        private const int MaxBlockLength = 2000;

        /// <summary>连接对象；未配置 / 已断开 / 出错时统一为 null，保证 IsConnected 判断永远准确</summary>
        private static Plc _plc;

        /// <summary>读写串行锁：S7.Net 的 Plc 不是线程安全的，多页面定时器并发访问必须排队</summary>
        private static readonly object IoGate = new object();

        // ---------- 1.1 连接参数（由 Configure 写入）----------

        /// <summary>是否已配置过连接参数（Configure 成功即为 true）</summary>
        private static bool _configured;

        /// <summary>PLC IP</summary>
        private static string _ip = string.Empty;

        /// <summary>机架号（S7-1200/1500 一般是 0）</summary>
        private static short _rack;

        /// <summary>槽号（S7-1200/1500 一般是 1）</summary>
        private static short _slot = 1;

        /// <summary>S7.Net 的 CPU 枚举</summary>
        private static CpuType _cpu = CpuType.S71200;

        /// <summary>CPU 型号代码（tb_device.cpu_type：1=S7200 … 6=S7200Smart），仅用于日志与展示</summary>
        private static int _cpuCode = 4;

        /// <summary>读写超时（毫秒），来自 通讯设置.PLC.超时毫秒</summary>
        private static int _timeoutMs = 3000;

        /// <summary>连接端口，来自 通讯设置.PLC.端口（默认 102，非 102 只对仿真/端口映射有意义）</summary>
        private static int _port = 102;

        // ---------- 1.2 运行统计（供状态栏 / 页面诊断卡片读取）----------

        /// <summary>最近一次失败原因</summary>
        private static string _lastError = string.Empty;

        /// <summary>最近一次失败时间</summary>
        private static DateTime _lastErrorAt = DateTime.MinValue;

        /// <summary>最近一次成功读写时间</summary>
        private static DateTime _lastSuccessAt = DateTime.MinValue;

        /// <summary>连续失败次数：成功一次即清零，用来判断“连接还在但通讯质量差”</summary>
        private static int _consecutiveFailures;

        /// <summary>累计读取次数</summary>
        private static long _readCount;

        /// <summary>累计写入次数</summary>
        private static long _writeCount;

        /// <summary>累计失败次数</summary>
        private static long _failureCount;

        // ---------- 1.3 失败日志节流 ----------

        /// <summary>节流键（“操作 + 错误信息”），相同的键在间隔内只记一条</summary>
        private static string _throttleKey = string.Empty;

        /// <summary>上次写这类失败日志的时间</summary>
        private static DateTime _throttleAt = DateTime.MinValue;

        /// <summary>被节流掉的条数，下一条同一类错误日志里带上</summary>
        private static int _throttleSuppressed;

        /// <summary>节流状态自身也要互斥，否则多个后台线程会同时判定“可以写日志”</summary>
        private static readonly object LogGate = new object();

        #endregion

        #region 2. 连接参数（Configure / Init）

        /// <summary>是否已配置连接参数</summary>
        public static bool IsConfigured
        {
            get { return _configured; }
        }

        /// <summary>当前 PLC IP</summary>
        public static string Ip
        {
            get { return _ip; }
        }

        /// <summary>当前机架号</summary>
        public static int Rack
        {
            get { return _rack; }
        }

        /// <summary>当前槽号</summary>
        public static int Slot
        {
            get { return _slot; }
        }

        /// <summary>当前读写超时（毫秒）</summary>
        public static int TimeoutMs
        {
            get { return _timeoutMs; }
        }

        /// <summary>
        /// 当前连接端口。真实 PLC 固定 102；
        /// 只有接仿真器（PLCSIM / NetToPLCSim / Snap7 Server）或做了端口映射时才可能是别的值。
        /// </summary>
        public static int Port
        {
            get { return _port; }
        }

        /// <summary>
        /// 配置连接参数（不连接）。MainForm 在启动、开始生产前、设置保存后各调用一次。
        /// 参数与当前一致时不打断已有连接；参数变了且当前已连接时会先断开，由调用方决定是否重连。
        /// </summary>
        /// <param name="ip">PLC IP</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">槽号</param>
        /// <param name="cpuTypeCode">CPU 型号代码（1=S7200 … 4=S71200 5=S71500 6=S7200Smart）</param>
        /// <param name="timeoutMs">读写超时（毫秒），小于 100 按 3000 处理</param>
        /// <param name="port">端口，真实 PLC 固定 102；仿真器 / 端口映射可填其它值</param>
        public static void Configure(string ip, int rack, int slot, int cpuTypeCode, int timeoutMs, int port = 102)
        {
            short rackNo = (short)Math.Max(0, Math.Min(rack, short.MaxValue));
            short slotNo = (short)Math.Max(0, Math.Min(slot, short.MaxValue));
            CpuType cpu = ToCpuType(cpuTypeCode);
            int timeout = timeoutMs >= 100 ? timeoutMs : 3000;
            int portNo = (port >= 1 && port <= 65535) ? port : 102;

            if (string.IsNullOrWhiteSpace(ip))
            {
                // 没配 IP 视为“不启用 PLC”：清掉旧连接，IsConnected 恒为 false，页面显示“未连接”是正确状态
                bool hadConnection = _plc != null;
                _configured = false;
                _ip = string.Empty;

                if (hadConnection) Disconnect();
                LogHelper.Warn("PLC IP 为空，S7 未配置，所有 PLC 读写将直接返回失败", LogCategory);
                return;
            }

            string newIp = ip.Trim();
            bool same = _configured
                        && string.Equals(_ip, newIp, StringComparison.OrdinalIgnoreCase)
                        && _rack == rackNo
                        && _slot == slotNo
                        && _cpu == cpu
                        && _timeoutMs == timeout
                        && _port == portNo;

            _ip = newIp;
            _rack = rackNo;
            _slot = slotNo;
            _cpu = cpu;
            _cpuCode = cpuTypeCode;
            _timeoutMs = timeout;
            _port = portNo;
            _configured = true;

            if (same) return;

            // 参数变了：旧连接已经指向错误的目标，必须断开，避免页面继续读到一个“过期连接”
            if (_plc != null)
            {
                LogHelper.Warn("PLC 连接参数已变化，断开旧连接等待重新连接：" + Describe(), LogCategory);
                Disconnect();
            }
        }

        /// <summary>配置连接参数（CpuType 重载），超时沿用当前值</summary>
        public static void Configure(string ip, short rack, short slot, CpuType cpuType, int timeoutMs = 3000, int port = 102)
        {
            Configure(ip, rack, slot, ToCpuCode(cpuType), timeoutMs, port);
        }

        /// <summary>初始化 PLC 参数（旧签名，等价于 Configure，超时沿用当前值）</summary>
        public static void Init(string ip, short rack = 0, short slot = 1, CpuType cpuType = CpuType.S71200)
        {
            Configure(ip, rack, slot, cpuType, _timeoutMs);
        }

        /// <summary>按数据库 CPU 型号编码初始化（旧签名，等价于 Configure）</summary>
        public static void Init(string ip, int rack, int slot, int cpuTypeCode)
        {
            Configure(ip, rack, slot, cpuTypeCode, _timeoutMs);
        }

        /// <summary>型号代码 → S7.Net 枚举；未知值按 S7-1200 处理，避免未知编码直接连不上</summary>
        private static CpuType ToCpuType(int cpuTypeCode)
        {
            switch (cpuTypeCode)
            {
                case 1: return CpuType.S7200;
                case 2: return CpuType.S7300;
                case 3: return CpuType.S7400;
                case 4: return CpuType.S71200;
                case 5: return CpuType.S71500;
                case 6: return CpuType.S7200Smart;
                default: return CpuType.S71200;
            }
        }

        /// <summary>枚举 → 型号代码（用于查看当前配置，日志展示用）</summary>
        private static int ToCpuCode(CpuType cpuType)
        {
            switch (cpuType)
            {
                case CpuType.S7200: return 1;
                case CpuType.S7300: return 2;
                case CpuType.S7400: return 3;
                case CpuType.S71200: return 4;
                case CpuType.S71500: return 5;
                case CpuType.S7200Smart: return 6;
                default: return 4;
            }
        }

        #endregion

        #region 3. 连接管理（Connect / Disconnect / Reset）

        /// <summary>
        /// 连接 PLC。阻塞调用（内部按超时等待），界面线程请放到 Task.Run 里执行。
        /// 失败不抛异常，原因见 <see cref="LastError"/>。
        /// </summary>
        /// <returns>true 连接成功</returns>
        public static bool Connect()
        {
            if (!_configured)
            {
                RegisterFailure("未配置 PLC 参数（IP 为空）", "连接", false);
                return false;
            }

            // 连接本身就慢，给它两倍通道等待时间，避免正好和页面的读请求撞上
            if (!Monitor.TryEnter(IoGate, ChannelWaitMs * 2))
            {
                RegisterFailure("PLC 通道忙，连接请求未执行", "连接", true);
                return false;
            }

            try
            {
                // 先彻底释放旧对象，避免重复 Init/Connect 造成 socket 泄漏
                CloseInternal();

                // S7.Net 0.20 的 Port 只读，非 102 端口必须用带 port 的构造函数
                Plc plc = _port == 102
                    ? new Plc(_cpu, _ip, _rack, _slot)
                    : new Plc(_cpu, _ip, _port, _rack, _slot);

                plc.ReadTimeout = _timeoutMs;
                plc.WriteTimeout = _timeoutMs;

                plc.Open();

                if (!plc.IsConnected)
                {
                    SafeClose(plc);
                    RegisterFailure(string.Format(
                        "端口 {0} 上不是可用的 S7 服务：IP / 端口 / 机架 / 槽号错误，或 PLC 未允许 PUT/GET 访问",
                        _port), "连接 " + _ip + ":" + _port, true);
                    return false;
                }

                _plc = plc;
                RegisterSuccess();

                LogHelper.Info(string.Format("PLC 已连接：{0}:{1} Rack={2} Slot={3} CPU={4} 超时={5}ms",
                    _ip, _port, _rack, _slot, CpuToText(_cpuCode), _timeoutMs), LogCategory);
                return true;
            }
            catch (Exception ex)
            {
                CloseInternal();
                RegisterFailure(ErrorMessage(ex), "连接 " + _ip, true);
                return false;
            }
            finally
            {
                Monitor.Exit(IoGate);
            }
        }

        /// <summary>断开连接：释放 socket，IsConnected 立即变为 false（页面定时器下一轮就会显示“未连接”）</summary>
        public static void Disconnect()
        {
            bool wasConnected = _plc != null;

            if (!Monitor.TryEnter(IoGate, ChannelWaitMs))
            {
                // 有读写卡在通道里：直接置空，后续读写立刻失败，不再等这条连接
                CloseInternal();
            }
            else
            {
                try
                {
                    CloseInternal();
                }
                finally
                {
                    Monitor.Exit(IoGate);
                }
            }

            if (wasConnected)
                LogHelper.Info("PLC 已断开", LogCategory);
        }

        /// <summary>
        /// 彻底复位：断开连接并把连接参数、统计一并清空。
        /// 只在程序退出时调用，之后需要重新 Configure 才能再连。
        /// </summary>
        public static void Reset()
        {
            Disconnect();

            _configured = false;
            _ip = string.Empty;
            _rack = 0;
            _slot = 1;
            _cpu = CpuType.S71200;
            _cpuCode = 4;

            _lastError = string.Empty;
            _lastErrorAt = DateTime.MinValue;
            _lastSuccessAt = DateTime.MinValue;
            _consecutiveFailures = 0;
            _readCount = 0;
            _writeCount = 0;
            _failureCount = 0;

            lock (LogGate)
            {
                _throttleKey = string.Empty;
                _throttleAt = DateTime.MinValue;
                _throttleSuppressed = 0;
            }
        }

        /// <summary>
        /// 保证处于连接状态：已连接直接返回 true，否则尝试连接一次。
        /// 供“连接定时器 / 手动重连”这类场景使用，普通页面读点位请先判断 <see cref="IsConnected"/>。
        /// </summary>
        public static bool EnsureConnected()
        {
            return IsConnected() || Connect();
        }

        /// <summary>是否已连接（只读本地 socket 状态，不发报文，可以放心在 UI 定时器里高频调用）</summary>
        public static bool IsConnected()
        {
            Plc plc = _plc;
            if (plc == null) return false;

            try
            {
                return plc.IsConnected;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>关闭并释放当前连接对象（调用方负责持有 IoGate）</summary>
        private static void CloseInternal()
        {
            Plc plc = _plc;
            _plc = null;
            if (plc == null) return;

            SafeClose(plc);
        }

        /// <summary>安全关闭 Plc（S7.Net 0.20 只开放 Close，不实现公开 Dispose）</summary>
        private static void SafeClose(Plc plc)
        {
            if (plc == null) return;
            try
            {
                plc.Close();
            }
            catch
            {
                // 关闭失败无所谓，对象马上丢弃
            }
        }

        /// <summary>通讯出错后检查 socket：已断开就释放对象，让 MainForm 的掉线检测立刻生效</summary>
        private static void DropBrokenConnection()
        {
            Plc plc = _plc;
            if (plc == null) return;

            bool alive;
            try
            {
                alive = plc.IsConnected;
            }
            catch
            {
                alive = false;
            }

            if (!alive) CloseInternal();
        }

        #endregion

        #region 4. 运行状态与诊断（状态栏 / 页面诊断卡片）

        /// <summary>最近一次失败原因；没有失败时为空串</summary>
        public static string LastError
        {
            get { return _lastError; }
        }

        /// <summary>最近一次失败时间</summary>
        public static DateTime LastErrorAt
        {
            get { return _lastErrorAt; }
        }

        /// <summary>最近一次读写成功时间</summary>
        public static DateTime LastSuccessAt
        {
            get { return _lastSuccessAt; }
        }

        /// <summary>连续失败次数（成功一次即清零）</summary>
        public static int ConsecutiveFailures
        {
            get { return _consecutiveFailures; }
        }

        /// <summary>累计读取次数</summary>
        public static long ReadCount
        {
            get { return Interlocked.Read(ref _readCount); }
        }

        /// <summary>累计写入次数</summary>
        public static long WriteCount
        {
            get { return Interlocked.Read(ref _writeCount); }
        }

        /// <summary>累计失败次数</summary>
        public static long FailureCount
        {
            get { return Interlocked.Read(ref _failureCount); }
        }

        /// <summary>
        /// 通讯是否健康：已连接且没有连续失败。
        /// 状态栏用它区分“在线”和“在线但读写出错”，页面可据此把数值标灰。
        /// </summary>
        public static bool IsHealthy
        {
            get { return IsConnected() && _consecutiveFailures == 0; }
        }

        /// <summary>一行式状态描述，用于状态栏、日志与页面诊断区</summary>
        public static string Describe()
        {
            if (!_configured) return "PLC 未配置（IP 为空）";

            string connection = IsConnected() ? "已连接" : "未连接";
            string lastOk = _lastSuccessAt == DateTime.MinValue ? "—" : _lastSuccessAt.ToString("HH:mm:ss");
            string error = _lastErrorAt == DateTime.MinValue
                ? "无异常"
                : string.Format("{0:HH:mm:ss} {1}", _lastErrorAt, _lastError);

            return string.Format("PLC {0}:{1} Rack={2} Slot={3} {4}；连续失败 {5}；最后成功 {6}；{7}",
                _ip, _port, _rack, _slot, connection, _consecutiveFailures, lastOk, error);
        }

        /// <summary>型号代码 → 中文名（日志用）</summary>
        private static string CpuToText(int cpuCode)
        {
            switch (cpuCode)
            {
                case 1: return "S7-200";
                case 2: return "S7-300";
                case 3: return "S7-400";
                case 4: return "S7-1200";
                case 5: return "S7-1500";
                case 6: return "S7-200Smart";
                default: return "S7-1200(默认)";
            }
        }

        #endregion

        #region 5. 读取（DB 块原始字节 / 位 / 字节 / 字 / 双字 / 实数 / 字符串）

        // ---------- 5.1 原始字节：所有读取方法都以它为基础 ----------

        /// <summary>
        /// 读取 DB 块一段连续字节。失败返回 null（页面既有代码就是按 null 判断失败）。
        /// </summary>
        public static byte[] ReadDbBytes(int dbNumber, int startByte, int length)
        {
            byte[] data;
            return TryReadDbBytes(dbNumber, startByte, length, out data) ? data : null;
        }

        /// <summary>
        /// 读取 DB 块一段连续字节（可区分失败原因）。页面对同一 DB 的多个点位可按最小/最大偏移合并成一次读。
        /// </summary>
        public static bool TryReadDbBytes(int dbNumber, int startByte, int length, out byte[] data)
        {
            data = null;

            string error;
            if (!ValidateRange(dbNumber, startByte, length, out error))
            {
                RegisterFailure(error, "读取 DB" + dbNumber, false);
                return false;
            }

            string what = string.Format("读取 DB{0}.DBB{1}~{2}（{3} 字节）", dbNumber, startByte, startByte + length - 1, length);
            byte[] result;
            if (!Execute(what, () => _plc.ReadBytes(DataType.DataBlock, dbNumber, startByte, length), out result, out error))
                return false;

            if (result == null || result.Length < length)
            {
                RegisterFailure("返回长度不足（期望 " + length + "，实际 " + (result == null ? 0 : result.Length) + "）", what, true);
                return false;
            }

            Interlocked.Increment(ref _readCount);
            data = result;
            return true;
        }

        // ---------- 5.2 位 ----------

        /// <summary>读取一个位；失败返回 false（与“读到 0”无法区分，需要区分请用 Try 版）</summary>
        public static bool ReadDbBit(int dbNumber, int startByte, byte bit)
        {
            bool value;
            return TryReadDbBit(dbNumber, startByte, bit, out value) && value;
        }

        /// <summary>读取一个位，可区分失败</summary>
        public static bool TryReadDbBit(int dbNumber, int startByte, byte bit, out bool value)
        {
            value = false;

            if (bit > 7)
            {
                RegisterFailure("位偏移必须在 0~7 之间（当前 " + bit + "）", "读取 DB" + dbNumber + ".DBX" + startByte, false);
                return false;
            }

            byte[] buffer;
            if (!TryReadDbBytes(dbNumber, startByte, 1, out buffer)) return false;

            value = (buffer[0] & (1 << bit)) != 0;
            return true;
        }

        // ---------- 5.3 字节 / 字 / 双字 / 实数 ----------

        /// <summary>读取 1 字节；失败返回 0</summary>
        public static byte ReadDbByte(int dbNumber, int startByte)
        {
            byte value;
            return TryReadDbByte(dbNumber, startByte, out value) ? value : (byte)0;
        }

        /// <summary>读取 1 字节，可区分失败</summary>
        public static bool TryReadDbByte(int dbNumber, int startByte, out byte value)
        {
            value = 0;
            byte[] buffer;
            if (!TryReadDbBytes(dbNumber, startByte, 1, out buffer)) return false;
            value = buffer[0];
            return true;
        }

        /// <summary>读取 Int16（字，有符号，S7 大端）；失败返回 0</summary>
        public static short ReadDbInt16(int dbNumber, int startByte)
        {
            short value;
            return TryReadDbInt16(dbNumber, startByte, out value) ? value : (short)0;
        }

        /// <summary>读取 Int16，可区分失败</summary>
        public static bool TryReadDbInt16(int dbNumber, int startByte, out short value)
        {
            value = 0;
            byte[] buffer;
            if (!TryReadDbBytes(dbNumber, startByte, 2, out buffer)) return false;
            value = (short)((buffer[0] << 8) | buffer[1]);
            return true;
        }

        /// <summary>读取 Word（字，无符号）；失败返回 0</summary>
        public static ushort ReadDbUInt16(int dbNumber, int startByte)
        {
            ushort value;
            return TryReadDbUInt16(dbNumber, startByte, out value) ? value : (ushort)0;
        }

        /// <summary>读取 Word（无符号），可区分失败</summary>
        public static bool TryReadDbUInt16(int dbNumber, int startByte, out ushort value)
        {
            value = 0;
            byte[] buffer;
            if (!TryReadDbBytes(dbNumber, startByte, 2, out buffer)) return false;
            value = (ushort)((buffer[0] << 8) | buffer[1]);
            return true;
        }

        /// <summary>读取 DInt（双字，有符号，S7 大端）；失败返回 0</summary>
        public static int ReadDbInt32(int dbNumber, int startByte)
        {
            int value;
            return TryReadDbInt32(dbNumber, startByte, out value) ? value : 0;
        }

        /// <summary>读取 DInt（有符号），可区分失败</summary>
        public static bool TryReadDbInt32(int dbNumber, int startByte, out int value)
        {
            value = 0;
            byte[] buffer;
            if (!TryReadDbBytes(dbNumber, startByte, 4, out buffer)) return false;
            value = (buffer[0] << 24) | (buffer[1] << 16) | (buffer[2] << 8) | buffer[3];
            return true;
        }

        /// <summary>读取 Real（浮点，S7 大端）；失败返回 0</summary>
        public static float ReadDbReal(int dbNumber, int startByte)
        {
            float value;
            return TryReadDbReal(dbNumber, startByte, out value) ? value : 0f;
        }

        /// <summary>读取 Real，可区分失败</summary>
        public static bool TryReadDbReal(int dbNumber, int startByte, out float value)
        {
            value = 0f;

            byte[] buffer;
            if (!TryReadDbBytes(dbNumber, startByte, 4, out buffer)) return false;

            // S7 是大端，而 x86 是小端，需要翻转后交给 BitConverter
            if (BitConverter.IsLittleEndian) Array.Reverse(buffer);

            value = BitConverter.ToSingle(buffer, 0);
            return true;
        }

        // ---------- 5.4 S7 String ----------

        /// <summary>
        /// 读取 S7 标准字符串（首字节最大长度、次字节实际长度，其后为单字节字符）。
        /// 失败或非字符串返回空串（页面既有代码就是按空串处理）。
        /// </summary>
        public static string ReadDbString(int dbNumber, int startByte)
        {
            string value;
            return TryReadDbString(dbNumber, startByte, out value) ? value : string.Empty;
        }

        /// <summary>读取 S7 标准字符串，可区分失败</summary>
        public static bool TryReadDbString(int dbNumber, int startByte, out string value)
        {
            value = string.Empty;

            byte[] head;
            if (!TryReadDbBytes(dbNumber, startByte, 2, out head)) return false;

            int maxLength = head[0];
            int actualLength = head[1];

            if (maxLength <= 0)
            {
                RegisterFailure("该地址不是合法的 S7 String（最大长度字节为 0）",
                    "读取字符串 DB" + dbNumber + ".DBB" + startByte, true);
                return false;
            }

            // PLC 里长度字节被写坏时按最大长度裁剪，避免读到相邻变量
            if (actualLength > maxLength) actualLength = maxLength;
            if (actualLength <= 0) return true;

            byte[] body;
            if (!TryReadDbBytes(dbNumber, startByte + 2, actualLength, out body)) return false;

            int length = Math.Min(actualLength, body.Length);
            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                // S7 String 是单字节字符集：只保留可打印 ASCII，其余当空白，避免界面出现乱码方块
                byte b = body[i];
                chars[i] = (b >= 32 && b < 127) ? (char)b : ' ';
            }

            value = new string(chars).TrimEnd(' ', '\0');
            return true;
        }

        #endregion

        #region 6. 写入（DB 块原始字节 / 位 / 字节 / 字 / 双字 / 实数 / 字符串）

        // ---------- 6.1 原始字节：所有写入方法都以它为基础 ----------

        /// <summary>写入一段连续字节；失败返回 false，原因见 <see cref="LastError"/></summary>
        public static bool WriteDbBytes(int dbNumber, int startByte, byte[] data)
        {
            string error;
            return TryWriteDbBytes(dbNumber, startByte, data, out error);
        }

        /// <summary>写入一段连续字节，输出失败原因</summary>
        public static bool TryWriteDbBytes(int dbNumber, int startByte, byte[] data, out string error)
        {
            error = null;

            if (data == null || data.Length == 0)
            {
                error = "写入数据为空";
                RegisterFailure(error, "写入 DB" + dbNumber, false);
                return false;
            }

            if (!ValidateRange(dbNumber, startByte, data.Length, out error))
            {
                RegisterFailure(error, "写入 DB" + dbNumber, false);
                return false;
            }

            string what = string.Format("写入 DB{0}.DBB{1}~{2}（{3} 字节）",
                dbNumber, startByte, startByte + data.Length - 1, data.Length);

            int dummy;
            bool ok = Execute(what, () =>
            {
                _plc.WriteBytes(DataType.DataBlock, dbNumber, startByte, data);
                return 0;
            }, out dummy, out error);

            if (ok) Interlocked.Increment(ref _writeCount);
            return ok;
        }

        // ---------- 6.2 位 ----------

        /// <summary>写入一个位</summary>
        public static bool WriteDbBit(int dbNumber, int startByte, byte bit, bool value)
        {
            if (bit > 7)
            {
                RegisterFailure("位偏移必须在 0~7 之间（当前 " + bit + "）",
                    "写入 DB" + dbNumber + ".DBX" + startByte, false);
                return false;
            }

            string what = string.Format("写入 DB{0}.DBX{1}.{2}={3}", dbNumber, startByte, bit, value ? 1 : 0);

            int dummy;
            string error;
            bool ok = Execute(what, () =>
            {
                _plc.WriteBit(DataType.DataBlock, dbNumber, startByte, bit, value);
                return 0;
            }, out dummy, out error);

            if (ok) Interlocked.Increment(ref _writeCount);
            return ok;
        }

        // ---------- 6.3 字节 / 字 / 双字 / 实数 ----------

        /// <summary>写入 1 字节</summary>
        public static bool WriteDbByte(int dbNumber, int startByte, byte value)
        {
            return WriteDbBytes(dbNumber, startByte, new[] { value });
        }

        /// <summary>写入 Int16（大端）</summary>
        public static bool WriteDbInt16(int dbNumber, int startByte, short value)
        {
            return WriteDbBytes(dbNumber, startByte, new[]
            {
                (byte)((value >> 8) & 0xFF),
                (byte)(value & 0xFF)
            });
        }

        /// <summary>写入 Word（无符号，大端）</summary>
        public static bool WriteDbUInt16(int dbNumber, int startByte, ushort value)
        {
            return WriteDbInt16(dbNumber, startByte, unchecked((short)value));
        }

        /// <summary>写入 DInt（大端）</summary>
        public static bool WriteDbInt32(int dbNumber, int startByte, int value)
        {
            return WriteDbBytes(dbNumber, startByte, new[]
            {
                (byte)((value >> 24) & 0xFF),
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)(value & 0xFF)
            });
        }

        /// <summary>写入 Real（转成大端）</summary>
        public static bool WriteDbReal(int dbNumber, int startByte, float value)
        {
            byte[] buffer = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian) Array.Reverse(buffer);
            return WriteDbBytes(dbNumber, startByte, buffer);
        }

        // ---------- 6.4 S7 String ----------

        /// <summary>
        /// 写入 S7 标准字符串。
        /// 先读 PLC 里的“最大长度”字节，超出部分截断——PLC 侧 String 定义太小时不会写坏相邻变量。
        /// 仅支持单字节（ASCII）内容，中文等非 ASCII 字符会被替换为 '?'。
        /// </summary>
        public static bool WriteDbString(int dbNumber, int startByte, string str)
        {
            if (str == null) str = string.Empty;

            byte[] head;
            if (!TryReadDbBytes(dbNumber, startByte, 1, out head))
            {
                // 读不到最大长度就没法安全构造报文，直接失败（页面会收到 false 并提示）
                return false;
            }

            int maxLength = head[0];
            if (maxLength <= 0)
            {
                RegisterFailure("该地址不是合法的 S7 String（最大长度字节为 0）",
                    "写入字符串 DB" + dbNumber + ".DBB" + startByte, true);
                return false;
            }

            byte[] content = Encoding.ASCII.GetBytes(ToAscii(str));
            int length = Math.Min(content.Length, maxLength);

            byte[] buffer = new byte[2 + maxLength];
            buffer[0] = (byte)maxLength;
            buffer[1] = (byte)length;
            Array.Copy(content, 0, buffer, 2, length);

            return WriteDbBytes(dbNumber, startByte, buffer);
        }

        /// <summary>把任意字符串压成单字节可写内容（非 ASCII 一律变 '?'）</summary>
        private static string ToAscii(string str)
        {
            char[] chars = str.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] > 126) chars[i] = '?';
            }

            return new string(chars);
        }

        #endregion

        #region 7. 文本地址解析（DB104.DBX0.0 / DBB8 / DBW2 / DBD4 / DBB10.20）

        /// <summary>
        /// 地址文本格式：DB&lt;块号&gt;.&lt;DBD|DBW|DBX|DBB&gt;&lt;字节&gt;[.&lt;位或长度&gt;]
        /// </summary>
        private static readonly Regex DbAddressPattern = new Regex(
            @"^\s*DB\s*(?<db>\d+)\s*\.\s*(?<kind>DBX|DBB|DBW|DBD)\s*(?<byte>\d+)\s*(?:\.\s*(?<tail>\d+))?\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// 解析 DB 文本地址（默认类型：DBX→Bool、DBB→Byte、DBW→Int16、DBD→Real）。
        /// 页面上有点位声明了数据类型时，用带 hint 的重载解析，语义更准确。
        /// </summary>
        public static bool TryParseDbAddress(string text, out PlcDbAddress address)
        {
            return TryParseDbAddress(text, PlcValueKind.Real, out address);
        }

        /// <summary>
        /// 解析 DB 文本地址，用 hint 决定 DBW / DBD 的取值类型（无符号字、DInt 等）。
        /// DBX 恒为 Bool；DBB 带长度时按 String 解析。
        /// </summary>
        public static bool TryParseDbAddress(string text, PlcValueKind hint, out PlcDbAddress address)
        {
            address = new PlcDbAddress();

            if (string.IsNullOrWhiteSpace(text)) return false;

            Match match = DbAddressPattern.Match(text);
            if (!match.Success) return false;

            int dbNumber, byteOffset;
            if (!int.TryParse(match.Groups["db"].Value, out dbNumber)) return false;
            if (!int.TryParse(match.Groups["byte"].Value, out byteOffset)) return false;
            if (dbNumber <= 0 || byteOffset < 0) return false;

            string kind = match.Groups["kind"].Value.ToUpperInvariant();
            string tail = match.Groups["tail"].Success ? match.Groups["tail"].Value : null;

            address.DbNumber = dbNumber;
            address.ByteOffset = byteOffset;

            switch (kind)
            {
                case "DBX":
                    {
                        int bit;
                        if (tail == null || !int.TryParse(tail, out bit) || bit < 0 || bit > 7) return false;
                        address.BitOffset = bit;
                        address.Kind = PlcValueKind.Bool;
                        return true;
                    }

                case "DBB":
                    {
                        if (tail == null)
                        {
                            address.Kind = PlcValueKind.Byte;
                            return true;
                        }

                        int length;
                        if (!int.TryParse(tail, out length) || length <= 0 || length > 254) return false;
                        address.Length = length;
                        address.Kind = PlcValueKind.String;
                        return true;
                    }

                case "DBW":
                    {
                        if (tail != null) return false;
                        address.Kind = hint == PlcValueKind.UInt16 ? PlcValueKind.UInt16 : PlcValueKind.Int16;
                        return true;
                    }

                case "DBD":
                    {
                        if (tail != null) return false;
                        address.Kind = hint == PlcValueKind.Int32 ? PlcValueKind.Int32 : PlcValueKind.Real;
                        return true;
                    }

                default:
                    return false;
            }
        }

        /// <summary>把地址结构还原成标准文本（等价于 address.ToString()，保留此方法方便页面统一调用）</summary>
        public static string FormatDbAddress(PlcDbAddress address)
        {
            return address.ToString();
        }

        #endregion

        #region 8. 按地址读写（点位表 / 台账里的文本地址直接可用）

        /// <summary>按地址读取一个值；失败返回 null</summary>
        public static object ReadAddress(PlcDbAddress address)
        {
            object value;
            return TryReadAddress(address, out value) ? value : null;
        }

        /// <summary>按地址读取一个值，可区分失败</summary>
        public static bool TryReadAddress(PlcDbAddress address, out object value)
        {
            value = null;

            switch (address.Kind)
            {
                case PlcValueKind.Bool:
                    {
                        bool v;
                        if (!TryReadDbBit(address.DbNumber, address.ByteOffset, (byte)address.BitOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                case PlcValueKind.Byte:
                    {
                        byte v;
                        if (!TryReadDbByte(address.DbNumber, address.ByteOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                case PlcValueKind.Int16:
                    {
                        short v;
                        if (!TryReadDbInt16(address.DbNumber, address.ByteOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                case PlcValueKind.UInt16:
                    {
                        ushort v;
                        if (!TryReadDbUInt16(address.DbNumber, address.ByteOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                case PlcValueKind.Int32:
                    {
                        int v;
                        if (!TryReadDbInt32(address.DbNumber, address.ByteOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                case PlcValueKind.Real:
                    {
                        float v;
                        if (!TryReadDbReal(address.DbNumber, address.ByteOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                case PlcValueKind.String:
                    {
                        string v;
                        if (!TryReadDbString(address.DbNumber, address.ByteOffset, out v)) return false;
                        value = v;
                        return true;
                    }

                default:
                    RegisterFailure("不支持的地址类型：" + address.Kind, "读取地址 " + address, false);
                    return false;
            }
        }

        /// <summary>
        /// 按地址写入一个值（值类型会自动转换，转换失败直接返回 false）。
        /// Bool 传 bool / "1" / 数值；字传数值或可解析的字符串。
        /// </summary>
        public static bool WriteAddress(PlcDbAddress address, object value)
        {
            try
            {
                switch (address.Kind)
                {
                    case PlcValueKind.Bool:
                        return WriteDbBit(address.DbNumber, address.ByteOffset, (byte)address.BitOffset,
                            Convert.ToBoolean(value));

                    case PlcValueKind.Byte:
                        return WriteDbByte(address.DbNumber, address.ByteOffset, Convert.ToByte(value));

                    case PlcValueKind.Int16:
                        return WriteDbInt16(address.DbNumber, address.ByteOffset, Convert.ToInt16(value));

                    case PlcValueKind.UInt16:
                        return WriteDbUInt16(address.DbNumber, address.ByteOffset, Convert.ToUInt16(value));

                    case PlcValueKind.Int32:
                        return WriteDbInt32(address.DbNumber, address.ByteOffset, Convert.ToInt32(value));

                    case PlcValueKind.Real:
                        return WriteDbReal(address.DbNumber, address.ByteOffset, Convert.ToSingle(value));

                    case PlcValueKind.String:
                        return WriteDbString(address.DbNumber, address.ByteOffset, value == null ? string.Empty : value.ToString());

                    default:
                        RegisterFailure("不支持的地址类型：" + address.Kind, "写入地址 " + address, false);
                        return false;
                }
            }
            catch (Exception ex)
            {
                RegisterFailure("数值转换失败：" + ErrorMessage(ex), "写入地址 " + address, true);
                return false;
            }
        }

        #endregion

        #region 9. 内部执行器（串行锁 / 超时 / 异常归一 / 日志节流）

        /// <summary>
        /// 所有 PLC 报文的唯一出口：
        /// 1) 未连接直接失败（不刷日志，未连接属于正常状态）；
        /// 2) 用 TryEnter 抢通道，抢不到就快速失败，避免界面线程被长时间挂住；
        /// 3) 异常统一转成 <see cref="LastError"/>，并检查 socket 是否已经断开。
        /// </summary>
        private static bool Execute<T>(string what, Func<T> operation, out T value, out string error)
        {
            value = default(T);
            error = null;

            if (_plc == null || !IsConnected())
            {
                error = _configured ? "PLC 未连接" : "PLC 未配置";
                RegisterFailure(error, what, false);
                return false;
            }

            if (!Monitor.TryEnter(IoGate, ChannelWaitMs))
            {
                error = "PLC 通道忙（前一次读写尚未结束）";
                RegisterFailure(error, what, true);
                return false;
            }

            try
            {
                value = operation();
                RegisterSuccess();
                return true;
            }
            catch (Exception ex)
            {
                error = ErrorMessage(ex);
                RegisterFailure(error, what, true);

                // 报文层异常往往意味着连接已经废了：立刻释放，IsConnected 变 false，
                // MainForm 的掉线检测与页面的“未连接”提示下一轮就生效
                DropBrokenConnection();
                return false;
            }
            finally
            {
                Monitor.Exit(IoGate);
            }
        }

        /// <summary>记录一次成功（清零连续失败），并解除失败日志节流</summary>
        private static void RegisterSuccess()
        {
            _lastSuccessAt = DateTime.Now;
            _consecutiveFailures = 0;

            if (_throttleKey.Length == 0) return;

            lock (LogGate)
            {
                _throttleKey = string.Empty;
                _throttleSuppressed = 0;
            }
        }

        /// <summary>记录一次失败；writeLog=false 时不写日志（未连接 / 参数非法这类“可预期”的失败）</summary>
        private static void RegisterFailure(string message, string what, bool writeLog)
        {
            _lastError = message;
            _lastErrorAt = DateTime.Now;
            _consecutiveFailures++;
            Interlocked.Increment(ref _failureCount);

            if (!writeLog) return;

            string key = what + "|" + message;
            DateTime now = DateTime.Now;

            lock (LogGate)
            {
                if (key == _throttleKey && (now - _throttleAt).TotalMilliseconds < FailureLogIntervalMs)
                {
                    _throttleSuppressed++;
                    return;
                }

                string extra = _throttleSuppressed > 0
                    ? "（同类错误已省略 " + _throttleSuppressed + " 次）"
                    : string.Empty;

                _throttleKey = key;
                _throttleAt = now;
                _throttleSuppressed = 0;

                LogHelper.Warn(string.Format("PLC {0} 失败：{1}{2}", what, message, extra), LogCategory);
            }
        }

        /// <summary>地址与长度合法性检查（页面上点位表填错时在这里拦住，避免把异常打到 Plc 内部）</summary>
        private static bool ValidateRange(int dbNumber, int startByte, int length, out string error)
        {
            error = null;

            if (dbNumber <= 0 || dbNumber > 65535)
            {
                error = "DB 块号超出范围（1~65535）：" + dbNumber;
                return false;
            }

            if (startByte < 0)
            {
                error = "字节偏移不能为负数：" + startByte;
                return false;
            }

            if (length <= 0)
            {
                error = "读取/写入长度必须大于 0";
                return false;
            }

            if (length > MaxBlockLength)
            {
                error = "单次读写长度过大（" + length + " > " + MaxBlockLength + "），请拆分读取";
                return false;
            }

            if (startByte + length > 65536)
            {
                error = string.Format("地址越界：DB{0}.DBB{1} + {2} 字节超出 DB 最大范围", dbNumber, startByte, length);
                return false;
            }

            return true;
        }

        /// <summary>异常 → 一行文本（S7.Net 的异常信息有时第一行为空，做一次兜底）</summary>
        private static string ErrorMessage(Exception ex)
        {
            if (ex == null) return "未知错误";

            string message = ex.Message == null ? string.Empty : ex.Message.Trim();
            if (message.Length == 0) message = ex.GetType().Name;

            Exception inner = ex.InnerException;
            if (inner != null && inner.Message != null && inner.Message.Trim().Length > 0)
                message += " → " + inner.Message.Trim();

            return message;
        }

        #endregion
    }
}
