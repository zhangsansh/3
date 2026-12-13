#region 使用示例
/*
// ===== 1. 准备配置：可直接读 SettingsConfig.json 的「通讯设置.MQTT」节点（缺省键会自动补齐）=====
MqttConfig cfg = MqttConfig.Load();      // 或 new MqttConfig { Server = "192.168.0.10", Port = 1883 }
cfg.Server = "192.168.0.10";
cfg.Port = 1883;
cfg.ClientId = "WeldingPC-01";
cfg.SubscribeTopics = new[] { "welding/+/status", "welding/cmd" };

// ===== 2. 创建帮助类（第二个参数 true 表示回调自动切回创建它的 UI 线程）=====
MqttHelper mqtt = new MqttHelper(cfg, true);

mqtt.Connected += (s, e) => LogHelper.Info("MQTT 已连接", "Mqtt");
mqtt.Disconnected += (s, e) => LogHelper.Warn("MQTT 已断开", "Mqtt");
mqtt.Error += (s, e) => LogHelper.Error(e.Exception, "MQTT 操作失败：" + e.Operation, "Mqtt");
mqtt.MessageReceived += (s, e) =>
{
    string topic = e.Topic;          // 主题
    string text = e.Payload;         // UTF8 文本（JSON 可直接 JsonConvert.DeserializeObject）
    byte[] raw = e.PayloadBytes;     // 原始字节
    bool retain = e.Retain;          // 是否保留消息
};

// ===== 3. 连接（同步版，内部不会卡死 UI）=====
if (mqtt.Connect())
{
    // 订阅（配置里 SubscribeTopics 会在连接成功后自动订阅）
    mqtt.Subscribe("welding/cmd", MqttQosLevel.AtLeastOnce);

    // 发布文本 / 字节 / 对象(JSON)
    mqtt.Publish("welding/status", "online", MqttQosLevel.AtLeastOnce);
    mqtt.Publish("welding/raw", new byte[] { 0x01, 0x02 }, MqttQosLevel.AtMostOnce);
    mqtt.PublishJson("welding/data", new { WeldId = 1001, Current = 120.5, Result = "OK" });
}

// 异步版：await mqtt.ConnectAsync();
// 关闭：mqtt.Disconnect(); / mqtt.Dispose();
*/
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Helper.Config;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using Newtonsoft.Json;

namespace Helper
{
    /// <summary>
    /// MQTT 服务质量等级（对外暴露的枚举，调用方不必引用 MQTTnet）。
    /// </summary>
    public enum MqttQosLevel
    {
        /// <summary>最多一次：只管发，不确认，可能丢</summary>
        AtMostOnce = 0,
        /// <summary>至少一次：有确认，可能重复（工业现场最常用）</summary>
        AtLeastOnce = 1,
        /// <summary>只有一次：四次握手，最可靠但开销大</summary>
        ExactlyOnce = 2
    }

    /// <summary>
    /// 收到 MQTT 消息时的事件参数。
    /// </summary>
    public sealed class MqttMessageEventArgs : EventArgs
    {
        /// <summary>消息主题</summary>
        public string Topic { get; set; }

        /// <summary>原始字节（二进制协议用这个）</summary>
        public byte[] PayloadBytes { get; set; }

        /// <summary>是否服务器保留消息（新订阅者会立刻收到上一条）</summary>
        public bool Retain { get; set; }

        /// <summary>服务质量等级</summary>
        public MqttQosLevel QualityOfServiceLevel { get; set; }

        /// <summary>报文来源客户端ID</summary>
        public string ClientId { get; set; }

        private string _payload;

        /// <summary>按 UTF8 解码后的文本（JSON 报文可直接反序列化）</summary>
        public string Payload
        {
            get
            {
                if (_payload == null)
                {
                    _payload = PayloadBytes == null || PayloadBytes.Length == 0
                        ? string.Empty
                        : Encoding.UTF8.GetString(PayloadBytes);
                }
                return _payload;
            }
        }
    }

    /// <summary>
    /// MQTT 出错时的事件参数。
    /// </summary>
    public sealed class MqttErrorEventArgs : EventArgs
    {
        /// <summary>异常对象</summary>
        public Exception Exception { get; set; }

        /// <summary>发生错误的操作名称：连接/订阅/发布/断开/自动重连 …</summary>
        public string Operation { get; set; }
    }

    /// <summary>
    /// MQTT 连接参数。可以直接 new，也可以用 Load() 从 SettingsConfig.json 读取。
    /// </summary>
    public sealed class MqttConfig
    {
        /// <summary>是否启用（关闭后调用方不应创建帮助类）</summary>
        public bool Enabled = true;

        /// <summary>Broker 地址（IP 或域名）</summary>
        public string Server = "127.0.0.1";

        /// <summary>Broker 端口，明文 1883，TLS 8883</summary>
        public int Port = 1883;

        /// <summary>客户端ID。同一 Broker 下必须唯一，重复会被踢下线</summary>
        public string ClientId = "WeldingPC-" + Environment.MachineName;

        /// <summary>用户名，留空表示匿名</summary>
        public string Username = "";

        /// <summary>密码</summary>
        public string Password = "";

        /// <summary>心跳间隔（秒），0 表示不发送心跳</summary>
        public int KeepAliveSeconds = 60;

        /// <summary>
        /// 干净会话：true = 断线后服务端丢弃订阅和离线消息；
        /// false = 服务端保留会话（需要固定的 ClientId），重连后能收到离线消息。
        /// </summary>
        public bool CleanSession = true;

        /// <summary>连接/发送超时（秒）</summary>
        public int TimeoutSeconds = 5;

        /// <summary>断线后是否自动重连</summary>
        public bool AutoReconnect = true;

        /// <summary>自动重连间隔（秒）</summary>
        public int ReconnectSeconds = 5;

        /// <summary>是否使用 TLS（端口一般 8883，且服务端需配置证书）</summary>
        public bool UseTls = false;

        /// <summary>连接成功后自动订阅的主题列表，支持通配符 + / #</summary>
        public string[] SubscribeTopics = new string[0];

        /// <summary>自动订阅使用的 QoS</summary>
        public MqttQosLevel SubscribeQos = MqttQosLevel.AtLeastOnce;

        /// <summary>未连接时最多缓存多少条待发消息，0 表示不缓存</summary>
        public int OfflineQueueLimit = 1000;

        /// <summary>遗嘱主题（本机异常掉线时由 Broker 代发），留空不启用</summary>
        public string WillTopic = "";

        /// <summary>遗嘱内容</summary>
        public string WillPayload = "offline";

        /// <summary>遗嘱 QoS</summary>
        public MqttQosLevel WillQos = MqttQosLevel.AtLeastOnce;

        /// <summary>配置来源文件路径（写日志用）</summary>
        public string SourcePath = "";

        /// <summary>本次读取时被自动补齐的键路径</summary>
        public string[] AddedKeys = new string[0];

        /// <summary>
        /// 从 SettingsConfig.json 的「通讯设置.MQTT」节点读一份配置；
        /// 文件里没有的键会按默认值补进内存并落盘，保证设置页能看到这一节。
        /// </summary>
        public static MqttConfig Load()
        {
            MqttConfig c = new MqttConfig();

            c.SourcePath = SettingsConfigHelper.FilePath;

            c.Enabled = Bool("通讯设置.MQTT.启用", c.Enabled);
            c.Server = Text("通讯设置.MQTT.服务器地址", c.Server);
            c.Port = Int("通讯设置.MQTT.端口", c.Port, 1, 65535);
            c.ClientId = Text("通讯设置.MQTT.客户端ID", c.ClientId);
            c.Username = Text("通讯设置.MQTT.用户名", "");
            c.Password = Text("通讯设置.MQTT.密码", "");
            c.KeepAliveSeconds = Int("通讯设置.MQTT.保活秒", c.KeepAliveSeconds, 0, 3600);
            c.CleanSession = Bool("通讯设置.MQTT.干净会话", c.CleanSession);
            c.TimeoutSeconds = Int("通讯设置.MQTT.超时秒", c.TimeoutSeconds, 1, 120);
            c.AutoReconnect = Bool("通讯设置.MQTT.自动重连", c.AutoReconnect);
            c.ReconnectSeconds = Int("通讯设置.MQTT.重连间隔秒", c.ReconnectSeconds, 1, 600);
            c.UseTls = Bool("通讯设置.MQTT.启用TLS", c.UseTls);
            c.SubscribeTopics = TextArray("通讯设置.MQTT.订阅主题");
            c.SubscribeQos = (MqttQosLevel)Int("通讯设置.MQTT.订阅QoS", (int)c.SubscribeQos, 0, 2);
            c.OfflineQueueLimit = Int("通讯设置.MQTT.离线缓存条数", c.OfflineQueueLimit, 0, 100000);
            c.WillTopic = Text("通讯设置.MQTT.遗嘱主题", "");
            c.WillPayload = Text("通讯设置.MQTT.遗嘱内容", c.WillPayload);
            c.WillQos = (MqttQosLevel)Int("通讯设置.MQTT.遗嘱QoS", (int)c.WillQos, 0, 2);

            c.AddedKeys = SettingsConfigHelper.GetMissingValues();
            SettingsConfigHelper.FlushMissing();

            return c;
        }

        /// <summary>
        /// 校验参数；返回空串表示通过，否则返回可直接提示给用户的原因。
        /// </summary>
        public string Validate()
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(Server)) errors.Add("MQTT 服务器地址为空");
            if (Port < 1 || Port > 65535) errors.Add("MQTT 端口超出范围：" + Port);
            if (string.IsNullOrWhiteSpace(ClientId)) errors.Add("MQTT 客户端ID为空");
            if (KeepAliveSeconds < 0) errors.Add("MQTT 保活时间不能为负数");
            if (AutoReconnect && ReconnectSeconds < 1) errors.Add("MQTT 重连间隔至少 1 秒");

            return string.Join("；", errors.ToArray());
        }

        /// <summary>一行摘要，写启动日志用。</summary>
        public string Describe()
        {
            return string.Format("MQTT={0} {1}:{2} ClientId={3} 订阅 {4} 个主题 TLS={5}",
                Enabled ? "启用" : "停用", Server, Port, ClientId,
                SubscribeTopics == null ? 0 : SubscribeTopics.Length,
                UseTls ? "是" : "否");
        }

        #region 取值工具

        private static string Text(string path, string fallback)
        {
            var token = SettingsConfigHelper.EnsureValue(path, fallback);
            if (token == null || token.Type == Newtonsoft.Json.Linq.JTokenType.Null) return fallback;

            string text = token.ToString().Trim();
            return text.Length == 0 ? fallback : text;
        }

        private static int Int(string path, int fallback, int min, int max)
        {
            var token = SettingsConfigHelper.EnsureValue(path, fallback);
            int value = fallback;

            if (token != null && token.Type != Newtonsoft.Json.Linq.JTokenType.Null)
                int.TryParse(token.ToString(), out value);

            if (value < min) value = min;
            if (value > max) value = max;
            return value;
        }

        private static bool Bool(string path, bool fallback)
        {
            var token = SettingsConfigHelper.EnsureValue(path, fallback);
            if (token == null || token.Type == Newtonsoft.Json.Linq.JTokenType.Null) return fallback;

            if (token.Type == Newtonsoft.Json.Linq.JTokenType.Boolean) return (bool)token;

            bool value;
            return bool.TryParse(token.ToString(), out value) ? value : fallback;
        }

        /// <summary>字符串数组：支持 JSON 数组，也兼容"a;b"或"a,b"这种手写形式。</summary>
        private static string[] TextArray(string path)
        {
            var token = SettingsConfigHelper.EnsureValue(path, new string[0]);
            if (token == null || token.Type == Newtonsoft.Json.Linq.JTokenType.Null) return new string[0];

            if (token is Newtonsoft.Json.Linq.JArray)
            {
                return token.Select(t => t.ToString().Trim())
                            .Where(s => s.Length > 0)
                            .ToArray();
            }

            return token.ToString()
                        .Split(new[] { ';', ',', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => s.Length > 0)
                        .ToArray();
        }

        #endregion
    }

    /// <summary>
    /// MQTT 通讯帮助类（基于 MQTTnet 4.3.7，MQTT 3.1.1），.NET Framework 4.7.2。
    ///
    /// 特性：
    ///   1. 同步 + 异步两套接口，同步接口内部走线程池，不会卡死 WinForms 界面；
    ///   2. 断线自动重连，重连成功后自动恢复之前的订阅；
    ///   3. 未连接时按配置缓存待发消息，连接恢复后自动补发；
    ///   4. 事件回调可自动切回创建它的 UI 线程，界面里直接刷控件即可；
    ///   5. 统一用 LogHelper 记录，分类「Mqtt」。
    /// </summary>
    public sealed class MqttHelper : IDisposable
    {
        /// <summary>日志分类名</summary>
        public const string LogCategory = "Mqtt";

        private readonly MqttConfig _config;
        private readonly IMqttClient _client;
        private readonly SynchronizationContext _uiContext;
        private readonly object _stateLock = new object();

        /// <summary>已订阅主题，重连后用于恢复订阅</summary>
        private readonly Dictionary<string, MqttQosLevel> _subscriptions =
            new Dictionary<string, MqttQosLevel>(StringComparer.Ordinal);

        /// <summary>未连接期间的待发消息</summary>
        private readonly Queue<PendingMessage> _offlineQueue = new Queue<PendingMessage>();

        private int _reconnectRunning;   // 1 = 重连线程在跑
        private volatile bool _manualDisconnect;
        private volatile bool _disposed;

        private sealed class PendingMessage
        {
            public string Topic;
            public byte[] Payload;
            public MqttQosLevel Qos;
            public bool Retain;
        }

        #region 事件

        /// <summary>连接成功（含自动重连成功）</summary>
        public event EventHandler Connected;

        /// <summary>连接断开（含服务端踢下线、网络异常）</summary>
        public event EventHandler Disconnected;

        /// <summary>收到订阅主题的消息</summary>
        public event EventHandler<MqttMessageEventArgs> MessageReceived;

        /// <summary>发生异常（连接、订阅、发布、回调内部异常等）</summary>
        public event EventHandler<MqttErrorEventArgs> Error;

        #endregion

        #region 构造 / 属性

        /// <summary>用配置创建，事件回调在 MQTTnet 线程上触发。</summary>
        public MqttHelper(MqttConfig config) : this(config, false)
        {
        }

        /// <summary>
        /// 用配置创建。
        /// </summary>
        /// <param name="config">连接参数</param>
        /// <param name="useUiThread">
        /// true 时记录当前同步上下文（WinForms 即 UI 线程），所有事件自动 Post 回 UI 线程，
        /// 界面里可以直接改控件；false 时事件在 MQTTnet 接收线程上触发，需要自己 Invoke。
        /// </param>
        public MqttHelper(MqttConfig config, bool useUiThread)
        {
            if (config == null) throw new ArgumentNullException("config");

            _config = config;
            _uiContext = useUiThread ? SynchronizationContext.Current : null;

            _client = new MqttFactory().CreateMqttClient();
            _client.ConnectedAsync += HandleConnectedAsync;
            _client.DisconnectedAsync += HandleDisconnectedAsync;
            _client.ApplicationMessageReceivedAsync += HandleMessageAsync;
        }

        /// <summary>当前是否已连接</summary>
        public bool IsConnected
        {
            get { return _client != null && _client.IsConnected; }
        }

        /// <summary>最近一次异常信息，便于状态栏显示</summary>
        public string LastError { get; private set; }

        /// <summary>当前配置（只读引用）</summary>
        public MqttConfig Config
        {
            get { return _config; }
        }

        /// <summary>当前已登记（含等待重连恢复）的订阅主题</summary>
        public string[] SubscribedTopics
        {
            get
            {
                lock (_stateLock) return _subscriptions.Keys.ToArray();
            }
        }

        /// <summary>未连接期间缓存的待发消息条数</summary>
        public int PendingCount
        {
            get
            {
                lock (_offlineQueue) return _offlineQueue.Count;
            }
        }

        #endregion

        #region 连接 / 断开

        /// <summary>同步连接（内部线程池执行，UI 线程可安全调用）。</summary>
        public bool Connect()
        {
            return RunSync(() => ConnectAsync(CancellationToken.None), false);
        }

        /// <summary>异步连接。</summary>
        public Task<bool> ConnectAsync()
        {
            return ConnectAsync(CancellationToken.None);
        }

        /// <summary>异步连接，可取消。</summary>
        public async Task<bool> ConnectAsync(CancellationToken token)
        {
            if (_disposed) return false;

            _manualDisconnect = false;

            if (IsConnected) return true;

            try
            {
                return await ConnectCoreAsync(token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // 统一交给 Error 事件（MainForm 会写一条带堆栈的日志），这里不再重复记录
                RaiseError(ex, "连接");
                return false;
            }
        }

        /// <summary>同步断开（不会触发自动重连）。</summary>
        public bool Disconnect()
        {
            return RunSync(async () =>
            {
                await DisconnectAsync().ConfigureAwait(false);
                return true;
            }, false);
        }

        /// <summary>异步断开（不会触发自动重连）。</summary>
        public async Task DisconnectAsync()
        {
            _manualDisconnect = true;

            try
            {
                if (_client.IsConnected)
                {
                    var options = new MqttClientDisconnectOptionsBuilder()
                        .WithReason(MqttClientDisconnectOptionsReason.NormalDisconnection)
                        .Build();

                    await _client.DisconnectAsync(options, CancellationToken.None).ConfigureAwait(false);
                    LogHelper.Info("MQTT 主动断开连接", LogCategory);
                }
            }
            catch (Exception ex)
            {
                RaiseError(ex, "断开");
                LogHelper.Error(ex, "MQTT 断开连接异常", LogCategory);
            }
        }

        private async Task<bool> ConnectCoreAsync(CancellationToken token)
        {
            MqttClientOptions options = BuildOptions();

            MqttClientConnectResult result = await _client.ConnectAsync(options, token).ConfigureAwait(false);

            if (result == null || result.ResultCode != MqttClientConnectResultCode.Success)
            {
                string code = result == null ? "无返回" : result.ResultCode.ToString();
                LastError = "MQTT 服务端拒绝连接：" + code;
                RaiseError(new InvalidOperationException(LastError), "连接");
                LogHelper.Warn(LastError, LogCategory);
                return false;
            }

            return true;
        }

        private MqttClientOptions BuildOptions()
        {
            var builder = new MqttClientOptionsBuilder()
                .WithTcpServer(_config.Server, _config.Port)
                .WithClientId(_config.ClientId)
                .WithProtocolVersion(MqttProtocolVersion.V311)
                .WithCleanSession(_config.CleanSession)
                .WithTimeout(TimeSpan.FromSeconds(Math.Max(1, _config.TimeoutSeconds)))
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(Math.Max(5, _config.KeepAliveSeconds)));

            if (_config.KeepAliveSeconds <= 0)
                builder.WithNoKeepAlive();

            if (!string.IsNullOrEmpty(_config.Username))
                builder.WithCredentials(_config.Username, _config.Password);

            if (_config.UseTls)
            {
                // 自签名证书的现场可改成 o.WithAllowUntrustedCertificates(true) 等放宽校验（生产环境建议保留默认校验）
                builder.WithTlsOptions(o => o.UseTls());
            }

            if (!string.IsNullOrWhiteSpace(_config.WillTopic))
            {
                builder.WithWillTopic(_config.WillTopic)
                       .WithWillPayload(_config.WillPayload ?? string.Empty)
                       .WithWillQualityOfServiceLevel(ToQos(_config.WillQos))
                       .WithWillRetain(false);
            }

            return builder.Build();
        }

        #endregion

        #region 订阅 / 取消订阅

        /// <summary>同步订阅。</summary>
        public bool Subscribe(string topic, MqttQosLevel qos = MqttQosLevel.AtLeastOnce)
        {
            return RunSync(() => SubscribeAsync(topic, qos), false);
        }

        /// <summary>异步订阅单个主题，支持 + 和 # 通配符。</summary>
        public async Task<bool> SubscribeAsync(string topic, MqttQosLevel qos = MqttQosLevel.AtLeastOnce)
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                RaiseError(new ArgumentException("订阅主题不能为空"), "订阅");
                return false;
            }

            // 先登记，断线重连时据此恢复
            lock (_stateLock) _subscriptions[topic] = qos;

            if (!IsConnected)
            {
                LogHelper.Warn("MQTT 未连接，订阅已登记待重连后生效：" + topic, LogCategory);
                return false;
            }

            try
            {
                return await SubscribeCoreAsync(topic, qos).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                RaiseError(ex, "订阅");
                LogHelper.Error(ex, "MQTT 订阅失败：" + topic, LogCategory);
                return false;
            }
        }

        /// <summary>同步批量订阅（配置里的 SubscribeTopics）。</summary>
        public bool SubscribeAll()
        {
            if (_config.SubscribeTopics == null || _config.SubscribeTopics.Length == 0) return true;

            bool ok = true;
            foreach (string topic in _config.SubscribeTopics)
            {
                if (string.IsNullOrWhiteSpace(topic)) continue;
                if (!Subscribe(topic, _config.SubscribeQos)) ok = false;
            }
            return ok;
        }

        /// <summary>同步取消订阅。</summary>
        public bool Unsubscribe(string topic)
        {
            return RunSync(() => UnsubscribeAsync(topic), false);
        }

        /// <summary>异步取消订阅。</summary>
        public async Task<bool> UnsubscribeAsync(string topic)
        {
            if (string.IsNullOrWhiteSpace(topic)) return false;

            lock (_stateLock) _subscriptions.Remove(topic);

            if (!IsConnected) return false;

            try
            {
                var options = new MqttClientUnsubscribeOptionsBuilder()
                    .WithTopicFilter(topic)
                    .Build();

                await _client.UnsubscribeAsync(options, CancellationToken.None).ConfigureAwait(false);
                LogHelper.Info("MQTT 取消订阅：" + topic, LogCategory);
                return true;
            }
            catch (Exception ex)
            {
                RaiseError(ex, "取消订阅");
                LogHelper.Error(ex, "MQTT 取消订阅失败：" + topic, LogCategory);
                return false;
            }
        }

        private async Task<bool> SubscribeCoreAsync(string topic, MqttQosLevel qos)
        {
            var options = new MqttClientSubscribeOptionsBuilder()
                .WithTopicFilter(topic, ToQos(qos), false, false, MqttRetainHandling.SendAtSubscribe)
                .Build();

            MqttClientSubscribeResult result = await _client.SubscribeAsync(options, CancellationToken.None).ConfigureAwait(false);

            // 返回码 < 0x80 表示订阅成功
            bool ok = result != null && result.Items != null && result.Items.Count > 0
                      && result.Items.All(i => (int)i.ResultCode < 0x80);

            if (ok)
                LogHelper.Info(string.Format("MQTT 订阅成功：{0}（QoS={1}）", topic, qos), LogCategory);
            else
                LogHelper.Warn(string.Format("MQTT 订阅被拒绝：{0}（原因：{1}）", topic,
                    result == null || result.ReasonString == null ? "未知" : result.ReasonString), LogCategory);

            return ok;
        }

        #endregion

        #region 发布

        /// <summary>同步发布文本（UTF8）。</summary>
        public bool Publish(string topic, string payload,
            MqttQosLevel qos = MqttQosLevel.AtLeastOnce, bool retain = false)
        {
            return RunSync(() => PublishAsync(topic, payload, qos, retain), false);
        }

        /// <summary>同步发布二进制数据。</summary>
        public bool Publish(string topic, byte[] payload,
            MqttQosLevel qos = MqttQosLevel.AtLeastOnce, bool retain = false)
        {
            return RunSync(() => PublishAsync(topic, payload, qos, retain), false);
        }

        /// <summary>同步发布对象（Newtonsoft 序列化为 JSON）。</summary>
        public bool PublishJson(string topic, object data,
            MqttQosLevel qos = MqttQosLevel.AtLeastOnce, bool retain = false)
        {
            try
            {
                string json = JsonConvert.SerializeObject(data);
                return Publish(topic, json, qos, retain);
            }
            catch (Exception ex)
            {
                RaiseError(ex, "发布");
                LogHelper.Error(ex, "MQTT 发布对象序列化失败：" + topic, LogCategory);
                return false;
            }
        }

        /// <summary>异步发布文本（UTF8）。</summary>
        public Task<bool> PublishAsync(string topic, string payload,
            MqttQosLevel qos = MqttQosLevel.AtLeastOnce, bool retain = false)
        {
            byte[] bytes = payload == null ? new byte[0] : Encoding.UTF8.GetBytes(payload);
            return PublishAsync(topic, bytes, qos, retain);
        }

        /// <summary>
        /// 异步发布二进制数据。
        /// 返回 true 表示已交给网络发送（或发布成功）；未连接且允许缓存时进离线队列，返回 false。
        /// </summary>
        public async Task<bool> PublishAsync(string topic, byte[] payload,
            MqttQosLevel qos = MqttQosLevel.AtLeastOnce, bool retain = false)
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                RaiseError(new ArgumentException("发布主题不能为空"), "发布");
                return false;
            }

            if (!IsConnected)
            {
                bool queued = EnqueueOffline(topic, payload, qos, retain);
                LogHelper.Warn(string.Format("MQTT 未连接，消息{0}：{1}（待发 {2} 条）",
                    queued ? "已缓存" : "丢弃", topic, PendingCount), LogCategory);
                return false;
            }

            try
            {
                MqttApplicationMessage message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload ?? new byte[0])
                    .WithQualityOfServiceLevel(ToQos(qos))
                    .WithRetainFlag(retain)
                    .Build();

                MqttClientPublishResult result = await _client.PublishAsync(message, CancellationToken.None)
                                                                 .ConfigureAwait(false);

                if (result != null && !result.IsSuccess)
                {
                    string reason = result.ReasonString ?? result.ReasonCode.ToString();
                    LastError = "MQTT 发布失败：" + topic + "（" + reason + "）";
                    LogHelper.Warn(LastError, LogCategory);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                RaiseError(ex, "发布");
                LogHelper.Error(ex, "MQTT 发布异常：" + topic, LogCategory);
                return false;
            }
        }

        #endregion

        #region 内部：MQTTnet 事件

        private Task HandleConnectedAsync(MqttClientConnectedEventArgs e)
        {
            LogHelper.Info(string.Format("MQTT 连接成功 {0}:{1}，ClientId={2}",
                _config.Server, _config.Port, _config.ClientId), LogCategory);

            RaiseEvent(() =>
            {
                var handler = Connected;
                if (handler != null) handler(this, EventArgs.Empty);
            });

            // 恢复订阅（配置里的主题 + 断线前手动订阅过的主题）
            if (_config.SubscribeTopics != null)
            {
                foreach (string topic in _config.SubscribeTopics)
                {
                    if (string.IsNullOrWhiteSpace(topic)) continue;
                    if (!_subscriptions.ContainsKey(topic))
                    {
                        lock (_stateLock) _subscriptions[topic] = _config.SubscribeQos;
                    }
                }
            }

            // 订阅和补发放到后台执行：不在 MQTTnet 的连接回调里做网络往返，
            // 避免回调还没返回时 ConnectAsync 一直被挂住。
            Task.Run(async () =>
            {
                try
                {
                    await ResubscribeAllAsync().ConfigureAwait(false);
                    await FlushOfflineQueueAsync().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    RaiseError(ex, "恢复订阅/补发");
                    LogHelper.Error(ex, "MQTT 连接后恢复订阅或补发缓存失败", LogCategory);
                }
            });

            return Task.CompletedTask;
        }

        private Task HandleDisconnectedAsync(MqttClientDisconnectedEventArgs e)
        {
            // 主动 Dispose 时的断开是预期行为，不再刷日志、不再触发事件
            if (_disposed) return Task.CompletedTask;

            string reason = e.Exception != null
                ? e.Exception.Message
                : (e.ReasonString != null ? e.ReasonString : e.Reason.ToString());

            // ClientWasConnected=false 表示这次是「重连/首次连接失败」，不是掉线，
            // 只写日志不触发 Disconnected 事件，避免界面上反复闪“已断开”。
            if (e.ClientWasConnected)
            {
                LogHelper.Warn("MQTT 连接断开：" + reason, LogCategory);
                LastError = "MQTT 连接断开：" + reason;

                if (e.Exception != null)
                    RaiseError(e.Exception, "连接断开");

                RaiseEvent(() =>
                {
                    var handler = Disconnected;
                    if (handler != null) handler(this, EventArgs.Empty);
                });
            }
            else
            {
                LogHelper.Info("MQTT 重连尝试失败：" + reason, LogCategory);
            }

            if (_config.AutoReconnect && !_manualDisconnect && !_disposed)
                StartReconnectLoop();

            return Task.CompletedTask;
        }

        private Task HandleMessageAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            MqttApplicationMessage message = e.ApplicationMessage;

            MqttMessageEventArgs args = new MqttMessageEventArgs
            {
                Topic = message.Topic,
                PayloadBytes = message.PayloadSegment.Array == null
                    ? new byte[0]
                    : message.PayloadSegment.ToArray(),
                Retain = message.Retain,
                QualityOfServiceLevel = (MqttQosLevel)(int)message.QualityOfServiceLevel,
                ClientId = e.ClientId
            };

            RaiseEvent(() =>
            {
                var handler = MessageReceived;
                if (handler != null) handler(this, args);
            });

            return Task.CompletedTask;
        }

        #endregion

        #region 内部：重连 / 订阅恢复 / 离线补发

        private void StartReconnectLoop()
        {
            if (Interlocked.CompareExchange(ref _reconnectRunning, 1, 0) != 0) return;

            int interval = Math.Max(1, _config.ReconnectSeconds);

            Task.Run(async () =>
            {
                try
                {
                    while (!_disposed && !_manualDisconnect && _config.AutoReconnect && !IsConnected)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(interval)).ConfigureAwait(false);

                        if (_disposed || _manualDisconnect) break;
                        if (IsConnected) break;

                        try
                        {
                            if (await ConnectCoreAsync(CancellationToken.None).ConfigureAwait(false))
                                break;
                        }
                        catch (Exception)
                        {
                            // 重连失败很常见（服务端没起/网络未恢复）。断开回调里已经写过一行原因，
                            // 这里不再重复记录，也不触发 Error 事件，避免每次重试刷一整段堆栈。
                            if (_disposed || _manualDisconnect) break;
                        }
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _reconnectRunning, 0);
                }
            });
        }

        private async Task ResubscribeAllAsync()
        {
            string[] topics;
            lock (_stateLock)
            {
                topics = _subscriptions.Keys.ToArray();
            }

            foreach (string topic in topics)
            {
                MqttQosLevel qos;
                lock (_stateLock)
                {
                    if (!_subscriptions.TryGetValue(topic, out qos)) continue;
                }

                try
                {
                    await SubscribeCoreAsync(topic, qos).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    RaiseError(ex, "恢复订阅");
                    LogHelper.Error(ex, "MQTT 恢复订阅失败：" + topic, LogCategory);
                }
            }
        }

        private bool EnqueueOffline(string topic, byte[] payload, MqttQosLevel qos, bool retain)
        {
            if (_config.OfflineQueueLimit <= 0) return false;

            lock (_offlineQueue)
            {
                // 满了就丢最旧的，保证缓存的是最新数据
                while (_offlineQueue.Count >= _config.OfflineQueueLimit)
                    _offlineQueue.Dequeue();

                _offlineQueue.Enqueue(new PendingMessage
                {
                    Topic = topic,
                    Payload = payload ?? new byte[0],
                    Qos = qos,
                    Retain = retain
                });
            }

            return true;
        }

        private async Task FlushOfflineQueueAsync()
        {
            while (true)
            {
                PendingMessage item;
                lock (_offlineQueue)
                {
                    if (_offlineQueue.Count == 0) return;
                    item = _offlineQueue.Dequeue();
                }

                await PublishAsync(item.Topic, item.Payload, item.Qos, item.Retain).ConfigureAwait(false);
            }
        }

        #endregion

        #region 内部：工具方法

        private static MqttQualityOfServiceLevel ToQos(MqttQosLevel qos)
        {
            switch (qos)
            {
                case MqttQosLevel.AtMostOnce: return MqttQualityOfServiceLevel.AtMostOnce;
                case MqttQosLevel.ExactlyOnce: return MqttQualityOfServiceLevel.ExactlyOnce;
                default: return MqttQualityOfServiceLevel.AtLeastOnce;
            }
        }

        /// <summary>触发事件：配置了 UI 上下文时 Post 回 UI 线程，回调里的异常不会打断通讯线程。</summary>
        private void RaiseEvent(Action action)
        {
            if (action == null) return;

            if (_uiContext != null && SynchronizationContext.Current != _uiContext)
            {
                try
                {
                    _uiContext.Post(_ =>
                    {
                        try { action(); }
                        catch (Exception ex) { LogHelper.Error(ex, "MQTT 事件回调异常", LogCategory); }
                    }, null);
                    return;
                }
                catch
                {
                    // UI 线程已退出时退化为直接调用
                }
            }

            try
            {
                action();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "MQTT 事件回调异常", LogCategory);
            }
        }

        private void RaiseError(Exception ex, string operation)
        {
            if (ex == null) return;

            LastError = operation + "：" + ex.Message;

            RaiseEvent(() =>
            {
                var handler = Error;
                if (handler != null) handler(this, new MqttErrorEventArgs { Exception = ex, Operation = operation });
            });
        }

        /// <summary>
        /// 同步包装：丢到线程池执行再阻塞等待，避免在 UI 线程上直接等待造成卡死。
        /// </summary>
        private static T RunSync<T>(Func<Task<T>> func, T fallback)
        {
            try
            {
                return Task.Run(func).ConfigureAwait(false).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "MQTT 同步调用异常", LogCategory);
                return fallback;
            }
        }

        #endregion

        #region 释放

        /// <summary>断开并释放 MQTT 客户端。</summary>
        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _manualDisconnect = true;

            try
            {
                if (_client.IsConnected)
                {
                    var options = new MqttClientDisconnectOptionsBuilder()
                        .WithReason(MqttClientDisconnectOptionsReason.NormalDisconnection)
                        .Build();

                    _client.DisconnectAsync(options, CancellationToken.None).Wait(2000);
                }
            }
            catch
            {
                // 释放阶段忽略异常
            }

            try
            {
                _client.Dispose();
            }
            catch
            {
                // 释放阶段忽略异常
            }

            LogHelper.Info("MQTT 客户端已释放", LogCategory);
        }

        #endregion
    }
}