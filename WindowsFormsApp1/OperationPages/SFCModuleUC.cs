using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WindowsFormsApp1.Framework;
using TaskStatus = Entity.TaskStatus;

namespace WindowsFormsApp1.OperationPages
{
    #region 使用说明（本页做什么、接口怎么对、数据怎么落）
    /*
     * 一、页面形态（不用表格）
     *   顶部工具条：工单号 / 产品SN 输入框 + 进站 / 出站 / 拉取工单 / 查询SN + 本地模拟开关 + 连接状态。
     *   左侧：当前工单卡片（工单号、产品、计划/完成/OK/NG、进度条、状态、来源）+ 近 30 条工单列表（选中即载入）。
     *   右上：最近一次报文结果（成功/失败大字 + 类型/返回码/耗时/时间 + 提示语 + 原始 JSON）。
     *   右下：报文流水（最近 200 条，选中看请求/应答原文）。
     *   底部：操作提示与今日统计。
     *
     * 二、配置（SettingsConfig.json → "SFC模组"，缺键会自动补写）
     *   启用        ：是否启用 SFC 接口（关闭后只能用本地模拟）
     *   服务地址    ：SFC 服务根地址，例如 http://10.10.20.5:8080/api/sfc（末尾斜杠会自动去掉）
     *   站别 / 线别 ：报文里的 station / line
     *   Token       ：非空时按 Authorization: Bearer 发送
     *   超时秒 / 重试次数
     *   本地模拟    ：默认是否走本地模拟应答（页面上的勾选框以配置为初值）
     *   设备编号取当前设备（MainForm.CurrentDevice.DeviceCode），取不到用 SFC-01。
     *
     * 三、接口契约（可按现场改路径，只改下面的常量）
     *   查询工单   GET  {base}/workorder/current?station=&line=&device=
     *   进  站     POST {base}/pass/track-in
     *   出  站     POST {base}/pass/track-out   body 里多一个 "result":"OK"/"NG"
     *   查询 SN    GET  {base}/sn/query?sn=&station=&line=
     *   应答统一按下面这套解析（字段名容忍大小写与 data 包裹）：
     *     { "code":"0", "message":"OK",
     *       "data":{ "workOrder":"WO20261216-001", "productCode":"P-1001", "productName":"支架A",
     *                "planQty":100, "finishedQty":40, "okQty":38, "ngQty":2, "status":"Running" } }
     *   code 取 0/00/200/OK/SUCCESS/TRUE 视为业务成功；data 缺失时按根节点取。
     *   成功 = HTTP 2xx 且业务码判定为成功，两者任一不满足都算 NG，原始应答照样落库。
     *
     * 四、落库
     *   1) 每条报文（请求 + 应答 + 返回码 + 耗时 + 重试 + 是否模拟）写 tb_sfc_message，
     *      失败也写——现场对账要的就是"什么时候发了什么、对方回了什么"。
     *   2) 工单写 tb_weld_task（工单号唯一）：MES 拉回来的计划数/完成数按「取大不取小」合并，
     *      避免 MES 延迟回传把本地已经累加的产量冲回去；产品按产品编码补建 tb_product。
     *   3) 出站成功且本地找到工单时，完成数 / OK / NG 自增，完成数≥计划数时状态置「已完成」。
     *   4) 报文表只保留最近 5000 条（按 Id 从旧删），防止长期运行把 SQLite 撑大。
     *
     * 五、线程
     *   HTTP 一律在后台 Task 里跑（HttpsHelper 是同步 HttpClient），回 UI 走 SafeInvoke；
     *   同一时刻只允许一条报文在飞（_busy），按钮期间置灰，避免现场连点刷出成串重复过站。
     */
    #endregion

    /// <summary>
    /// SFC 模组：与 SFC / MES 做「工单查询 + 进站 + 出站 + SN 查询」的报文交互，
    /// 结果实时回显，报文与工单全部落库（tb_sfc_message / tb_weld_task）。
    /// </summary>
    public partial class SFCModuleUC : SubPageBase
    {
        #region 常量

        /// <summary>本地日志分类（Logs\SFC\yyyyMMdd.log）</summary>
        private const string LogCategory = "SFC";

        /// <summary>与项目其它表一致的字符串时间格式</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>只取日期部分的格式（按天统计、清理用）</summary>
        private const string DayFormat = "yyyy-MM-dd";

        /// <summary>操作人：工程未启用登录（AppSession 未编入 csproj），统一记 operator</summary>
        private const string OperatorUser = "operator";

        /// <summary>报文流水列表最多显示多少条</summary>
        private const int MaxMessageItems = 200;

        /// <summary>工单列表最多显示多少条</summary>
        private const int MaxOrderItems = 30;

        /// <summary>报文表保留条数，超出按 Id 从旧删</summary>
        private const int MessageKeepCount = 5000;

        /// <summary>工单接口</summary>
        private const string PathWorkOrder = "/workorder/current";

        /// <summary>进站接口</summary>
        private const string PathTrackIn = "/pass/track-in";

        /// <summary>出站接口</summary>
        private const string PathTrackOut = "/pass/track-out";

        /// <summary>SN 查询接口</summary>
        private const string PathQuerySn = "/sn/query";

        private static readonly Color ColorText = Color.FromArgb(48, 49, 51);
        private static readonly Color ColorMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color ColorFaint = Color.FromArgb(158, 163, 171);
        private static readonly Color ColorGrid = Color.FromArgb(236, 238, 241);
        private static readonly Color ColorOk = Color.FromArgb(13, 148, 136);
        private static readonly Color ColorDanger = Color.FromArgb(214, 57, 45);
        private static readonly Color ColorWarn = Color.FromArgb(217, 119, 6);
        private static readonly Color ColorBlue = Color.FromArgb(51, 112, 255);

        private static readonly Font SubFont = new Font("微软雅黑", 8F);

        #endregion

        #region 内部类型

        /// <summary>一次报文的结果（UI 与落库共用）</summary>
        private sealed class SfcResponse
        {
            public int Type;
            public string Url = "";
            public string RequestText = "";
            public string Raw = "";
            public string Code = "";
            public string Message = "";
            public bool Success;
            public int HttpStatus;
            public long ElapsedMs;
            public int RetryCount;
            public bool IsMock;
            public int MessageId;
            public JObject Data;
        }

        /// <summary>MES 返回的工单信息（解析后的中间结构）</summary>
        private sealed class OrderData
        {
            public string OrderNo = "";
            public string ProductCode = "";
            public string ProductName = "";
            public int PlanQty;
            public int FinishedQty;
            public int OkQty;
            public int NgQty;
            public int Status = (int)TaskStatus.Pending;
            public string StatusText = "";

            public bool IsEmpty
            {
                get { return string.IsNullOrEmpty(OrderNo); }
            }
        }

        /// <summary>工单列表项（界面展示用，按需回查数据库拿整行）</summary>
        private sealed class OrderItem
        {
            public int Id;
            public string TaskNo;
            public string ProductName;
            public int PlanQty;
            public int FinishedQty;
            public int Status;

            public int Percent
            {
                get
                {
                    if (PlanQty <= 0) return 0;
                    int p = (int)(FinishedQty * 100L / PlanQty);
                    return p > 100 ? 100 : p;
                }
            }
        }

        /// <summary>报文流水项</summary>
        private sealed class MessageItem
        {
            public int Id;
            public int Type;
            public string Sn;
            public string WorkOrder;
            public bool Success;
            public string Code;
            public string ResultMessage;
            public string Time;
            public long ElapsedMs;
            public bool IsMock;
            public string Url;
            public string RequestText;
            public string ResponseText;
        }

        #endregion

        #region 字段

        /// <summary>运行配置（SFC 服务地址、站别线别、超时重试）</summary>
        private RuntimeSettings _settings;

        /// <summary>服务根地址（去掉末尾斜杠）</summary>
        private string _baseUrl = "";

        /// <summary>站别 / 线别 / 设备编号（报文头字段）</summary>
        private string _station = "";
        private string _line = "";
        private string _deviceCode = "";

        /// <summary>接口超时（秒）与 Token</summary>
        private int _timeoutSec = 5;
        private string _token = "";

        /// <summary>是否有一条报文正在飞（防连点重复过站）</summary>
        private bool _busy;

        /// <summary>「本地模拟」勾选状态的缓存（后台线程判断时要读，不能直接读控件）</summary>
        private volatile bool _mockChecked;

        /// <summary>重填流水列表时屏蔽选中事件，避免把结果区刷成「历史流水」</summary>
        private bool _suppressMessageSelection;

        /// <summary>当前工单（数据库里那一行，出站计数直接改它）</summary>
        private WeldTask _currentTask;

        /// <summary>工单列表数据</summary>
        private readonly List<OrderItem> _orderItems = new List<OrderItem>();

        /// <summary>报文流水数据（与 listMessage 一一对应）</summary>
        private readonly List<MessageItem> _messages = new List<MessageItem>();

        #endregion

        public SFCModuleUC()
        {
            InitializeComponent();
        }

        #region 生命周期

        /// <summary>首次显示：读配置、建表、灌工单与报文流水（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取运行配置失败，SFC 接口按未配置处理：" + ex.Message, LogCategory);
                _settings = new RuntimeSettings();
            }

            _baseUrl = (string.IsNullOrWhiteSpace(_settings.SfcBaseUrl) ? "" : _settings.SfcBaseUrl.Trim().TrimEnd('/'));
            _station = string.IsNullOrWhiteSpace(_settings.SfcStation) ? "ST01" : _settings.SfcStation.Trim();
            _line = string.IsNullOrWhiteSpace(_settings.SfcLine) ? "L01" : _settings.SfcLine.Trim();
            _timeoutSec = _settings.SfcTimeoutSec <= 0 ? 5 : _settings.SfcTimeoutSec;
            _token = _settings.SfcToken;

            _deviceCode = ResolveDeviceCode();

            checkBoxMock.Checked = _settings.SfcMockMode || !_settings.SfcEnabled || _baseUrl.Length == 0;
            _mockChecked = checkBoxMock.Checked;
            comboResult.SelectedIndex = 0;

            EnsureTables();
            UpdateConnLabel();
            UpdateTodayStats();
            LoadOrders(false);
            LoadRecentMessages();

            labelHint.Text = string.Format(
                "站别 {0} / 线别 {1} / 设备 {2}；{3}",
                _station, _line, _deviceCode,
                _baseUrl.Length == 0
                    ? "未配置 SFC 服务地址，已切到本地模拟（结果只落本地库）"
                    : "服务地址 " + _baseUrl);
        }

        /// <summary>每次显示：刷新工单列表与今日统计</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            // 切设备后设备编号要跟着变（报文头里的 device 现场是按设备对的）
            _deviceCode = ResolveDeviceCode();
            UpdateConnLabel();
            LoadOrders(false);
            UpdateTodayStats();
        }

        #endregion

        #region 工具条事件

        private void buttonPullOrder_Click(object sender, EventArgs e)
        {
            if (_busy) { WarnBusy(); return; }

            string url = PathWorkOrder + "?station=" + Uri.EscapeDataString(_station)
                       + "&line=" + Uri.EscapeDataString(_line)
                       + "&device=" + Uri.EscapeDataString(_deviceCode);

            Run(SfcMessageType.PullWorkOrder, "GET", url, null, string.Empty, txtWorkOrder.Text.Trim(), response =>
            {
                ShowResult(response);

                if (!response.Success)
                {
                    labelHint.Text = "工单拉取失败：" + DescribeFailure(response);
                    return;
                }

                OrderData order = ReadOrder(response.Data);
                if (order.IsEmpty)
                {
                    labelHint.Text = "工单拉取成功，但应答里没有工单号（检查 data.workOrder 字段）。";
                    return;
                }

                ApplyOrder(order, response.IsMock ? "MES · 模拟" : "MES");
                labelHint.Text = string.Format("已拉取工单 {0}：计划 {1}，完成 {2}（{3}）",
                    order.OrderNo, order.PlanQty, order.FinishedQty,
                    response.IsMock ? "模拟应答，仅本地留痕" : "来源 MES");
            });
        }

        private void buttonTrackIn_Click(object sender, EventArgs e)
        {
            if (_busy) { WarnBusy(); return; }

            string sn = txtSn.Text.Trim();
            if (sn.Length == 0)
            {
                labelHint.Text = "请先扫/输入产品 SN，再点「进站」。";
                txtSn.Focus();
                return;
            }

            JObject payload = BuildPassPayload(sn, string.Empty);
            Run(SfcMessageType.TrackIn, "POST", PathTrackIn, payload, sn, txtWorkOrder.Text.Trim(), response =>
            {
                ShowResult(response);

                if (!response.Success)
                {
                    labelHint.Text = "进站失败（" + sn + "）：" + DescribeFailure(response);
                    LogHelper.Warn("进站失败 " + sn + "：" + DescribeFailure(response), LogCategory);
                    return;
                }

                // 进站成功：工单从「待生产」推到「生产中」
                if (_currentTask != null && _currentTask.Status == TaskStatus.Pending)
                {
                    _currentTask.Status = TaskStatus.Running;
                    UpdateTaskFields(_currentTask, null, null, null, TaskStatus.Running);
                    RefreshOrderCard();
                    LoadOrders(false);
                }

                labelHint.Text = "进站成功（" + sn + "）：" + response.Message;
                LogHelper.Info("进站成功 " + sn + "，工单 " + txtWorkOrder.Text.Trim(), LogCategory);
            });
        }

        private void buttonTrackOut_Click(object sender, EventArgs e)
        {
            if (_busy) { WarnBusy(); return; }

            string sn = txtSn.Text.Trim();
            if (sn.Length == 0)
            {
                labelHint.Text = "请先扫/输入产品 SN，再点「出站」。";
                txtSn.Focus();
                return;
            }

            string result = comboResult.SelectedItem == null ? "OK" : comboResult.SelectedItem.ToString();
            JObject payload = BuildPassPayload(sn, result);

            Run(SfcMessageType.TrackOut, "POST", PathTrackOut, payload, sn, txtWorkOrder.Text.Trim(), response =>
            {
                ShowResult(response);

                if (!response.Success)
                {
                    labelHint.Text = "出站失败（" + sn + "）：" + DescribeFailure(response);
                    LogHelper.Warn("出站失败 " + sn + "：" + DescribeFailure(response), LogCategory);
                    return;
                }

                bool ok = result == "OK";
                BumpTaskCount(ok);

                labelHint.Text = string.Format("出站成功（{0}，{1}）：{2}", sn, result, response.Message);
                LogHelper.Info(string.Format("出站成功 {0}，结果 {1}，工单 {2}", sn, result, txtWorkOrder.Text.Trim()), LogCategory);

                txtSn.SelectAll();
                txtSn.Focus();
            });
        }

        private void buttonQuerySn_Click(object sender, EventArgs e)
        {
            if (_busy) { WarnBusy(); return; }

            string sn = txtSn.Text.Trim();
            if (sn.Length == 0)
            {
                labelHint.Text = "请先输入要查询的 SN。";
                txtSn.Focus();
                return;
            }

            string url = PathQuerySn + "?sn=" + Uri.EscapeDataString(sn)
                       + "&station=" + Uri.EscapeDataString(_station)
                       + "&line=" + Uri.EscapeDataString(_line);

            Run(SfcMessageType.QuerySn, "GET", url, null, sn, txtWorkOrder.Text.Trim(), response =>
            {
                ShowResult(response);

                if (!response.Success)
                {
                    labelHint.Text = "SN 查询失败（" + sn + "）：" + DescribeFailure(response);
                    return;
                }

                labelHint.Text = "SN 查询成功（" + sn + "）：" + response.Message + "，原始应答见右侧 JSON。";
            });
        }

        private void buttonReloadOrder_Click(object sender, EventArgs e)
        {
            LoadOrders(true);
        }

        private void checkBoxMock_CheckedChanged(object sender, EventArgs e)
        {
            _mockChecked = checkBoxMock.Checked;
            UpdateConnLabel();
            labelHint.Text = checkBoxMock.Checked
                ? "已切到本地模拟：报文只落本地库、不发给 MES，正式过站前记得取消勾选。"
                : (_baseUrl.Length == 0
                    ? "未配置 SFC 服务地址（SettingsConfig.json → SFC模组.服务地址），取消模拟会直接失败。"
                    : "已切回真实接口：" + _baseUrl);
        }

        /// <summary>扫码枪回车即进站：现场最常见的操作节奏</summary>
        private void txtSn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            e.Handled = true;
            buttonTrackIn_Click(sender, EventArgs.Empty);
        }

        #endregion

        #region 报文执行（后台线程）

        /// <summary>
        /// 发一条报文：后台执行 → 回 UI 刷结果。同一时刻只允许一条在飞。
        /// </summary>
        private void Run(int type, string method, string path, JObject payload,
            string sn, string workOrder, Action<SfcResponse> done)
        {
            _busy = true;
            SetButtonsEnabled(false);
            labelHint.Text = "正在发送「" + SfcMessageType.ToText(type) + "」报文…";

            Task.Run(() => Execute(type, method, path, payload, sn, workOrder))
                .ContinueWith(t =>
                {
                    _busy = false;
                    SfcResponse response = t.Result;

                    bool posted = SafeInvoke(() =>
                    {
                        SetButtonsEnabled(true);
                        if (done != null) done(response);
                        UpdateTodayStats();
                    });

                    // 页面已销毁也要复位，否则下次进来按钮永远灰着
                    if (!posted) _busy = false;
                });
        }

        /// <summary>
        /// 真正发请求 + 解析 + 落库（后台线程，绝不碰控件）。
        /// 任何异常都在这里吞掉并转成 NG 结果，保证界面永远拿得到一条"结论"。
        /// </summary>
        private SfcResponse Execute(int type, string method, string path, JObject payload, string sn, string workOrder)
        {
            SfcResponse response = new SfcResponse();
            response.Type = type;
            response.Url = BuildUrl(path);
            response.RequestText = payload == null ? string.Empty : payload.ToString(Formatting.None);
            response.IsMock = MockEnabled;
            response.ElapsedMs = 0;

            Stopwatch watch = Stopwatch.StartNew();
            HttpResult http;

            try
            {
                if (response.IsMock)
                {
                    http = MockHttp(type, payload, sn);
                }
                else if (_baseUrl.Length == 0)
                {
                    http = new HttpResult();
                    http.Success = false;
                    http.Error = "未配置 SFC 服务地址（SettingsConfig.json → SFC模组.服务地址）";
                }
                else
                {
                    http = SendWithRetry(method, response.Url, response.RequestText, response);
                }
            }
            catch (Exception ex)
            {
                http = new HttpResult();
                http.Success = false;
                http.Error = ex.Message;
                LogHelper.Error(ex, "SFC 报文异常（" + SfcMessageType.ToText(type) + "）", LogCategory);
            }

            watch.Stop();
            response.ElapsedMs = watch.ElapsedMilliseconds;
            response.HttpStatus = http.StatusCode;
            response.Raw = http.Body ?? string.Empty;

            ParseResponse(response, http);
            SaveMessage(response, sn, workOrder);
            return response;
        }

        /// <summary>带重试的 HTTP 调用；每次失败记一条告警，最后一次的结果照原样返回</summary>
        private HttpResult SendWithRetry(string method, string url, string body, SfcResponse response)
        {
            int maxRetry = _settings == null ? 1 : Math.Max(0, _settings.SfcRetry);
            HttpResult last = null;

            for (int attempt = 0; attempt <= maxRetry; attempt++)
            {
                last = string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase)
                    ? HttpsHelper.GetEx(url, _timeoutSec, _token)
                    : HttpsHelper.PostJsonEx(url, string.IsNullOrEmpty(body) ? "{}" : body, _timeoutSec, _token);

                if (last.Success) return last;

                response.RetryCount = attempt + 1;
                LogHelper.Warn(string.Format("SFC 请求失败（第 {0} 次）：{1} {2} → {3}",
                    attempt + 1, method, url, string.IsNullOrEmpty(last.Error) ? ("HTTP " + last.StatusCode) : last.Error), LogCategory);

                // 连接都没建立（状态码 0）时再试也没意义，直接返回
                if (last.StatusCode == 0) break;
            }

            return last ?? new HttpResult();
        }

        /// <summary>解析应答：业务码 + message + data，解析不了就按 HTTP 结果判定</summary>
        private static void ParseResponse(SfcResponse response, HttpResult http)
        {
            response.Success = http != null && http.Success;
            response.Code = string.Empty;
            response.Message = string.Empty;

            string raw = response.Raw;
            if (string.IsNullOrWhiteSpace(raw))
            {
                response.Success = false;
                response.Message = http == null || string.IsNullOrEmpty(http.Error)
                    ? "应答为空"
                    : http.Error;
                return;
            }

            try
            {
                JObject root = JObject.Parse(raw);

                string code = GetString(root, "code", "result", "status", "retCode", "errCode");
                string message = GetString(root, "message", "msg", "errMsg", "error", "info");

                JToken dataToken = root["data"];
                JObject data = dataToken as JObject;
                if (data == null)
                {
                    JToken result = root["result"];
                    data = result as JObject;
                }
                response.Data = data ?? root;

                response.Code = code ?? string.Empty;
                response.Message = message ?? string.Empty;
                response.Success = response.Success && IsOkCode(code);

                if (!response.Success && response.Message.Length == 0)
                    response.Message = "业务码 " + (code ?? "(空)") + " 判定为失败";
            }
            catch (Exception ex)
            {
                // 返回的不是 JSON（网关报错页之类）：保留原文，按 HTTP 结果判定
                response.Message = "应答不是 JSON：" + ex.Message;
                if (response.Success) response.Message = "OK（非 JSON 应答）";
            }
        }

        /// <summary>业务码判定：0 / 00 / 200 / OK / SUCCESS / TRUE 都算成功；空码按 HTTP 成功算</summary>
        private static bool IsOkCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return true;

            string value = code.Trim().ToUpperInvariant();
            return value == "0" || value == "00" || value == "200" || value == "OK"
                || value == "SUCCESS" || value == "TRUE" || value == "S";
        }

        /// <summary>是否走本地模拟：勾选框优先，其次看有没有配地址/是否启用</summary>
        private bool MockEnabled
        {
            get
            {
                if (_mockChecked) return true;
                if (_settings == null) return true;
                return !_settings.SfcEnabled || _baseUrl.Length == 0;
            }
        }

        private string BuildUrl(string path)
        {
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return _baseUrl + (path.StartsWith("/") ? path : "/" + path);
        }

        /// <summary>过站报文正文（进站/出站共用，出站多带 result）</summary>
        private JObject BuildPassPayload(string sn, string result)
        {
            JObject payload = new JObject();
            payload["station"] = _station;
            payload["line"] = _line;
            payload["device"] = _deviceCode;
            payload["sn"] = sn;
            payload["workOrder"] = txtWorkOrder.Text.Trim();
            payload["operator"] = OperatorUser;
            payload["time"] = DateTime.Now.ToString(TimeFormat);
            payload["client"] = "WeldHmi";

            if (!string.IsNullOrEmpty(result)) payload["result"] = result;
            return payload;
        }

        #endregion

        #region 本地模拟应答

        /// <summary>
        /// 本地模拟：按同一套契约造应答，界面/落库/计数逻辑全都走真实分支，
        /// 只是数据不落到 MES。现场没接口时用它可以先把页面跑通。
        /// </summary>
        private HttpResult MockHttp(int type, JObject payload, string sn)
        {
            JObject root = new JObject();
            JObject data = new JObject();

            switch (type)
            {
                case SfcMessageType.PullWorkOrder:
                    {
                        OrderData order = MockOrder();

                        root["code"] = "0";
                        root["message"] = "OK（模拟）";
                        data["workOrder"] = order.OrderNo;
                        data["productCode"] = order.ProductCode;
                        data["productName"] = order.ProductName;
                        data["planQty"] = order.PlanQty;
                        data["finishedQty"] = order.FinishedQty;
                        data["okQty"] = order.OkQty;
                        data["ngQty"] = order.NgQty;
                        data["status"] = order.StatusText;
                        break;
                    }

                case SfcMessageType.TrackIn:
                    {
                        if (sn != null && sn.Trim().Length < 4)
                        {
                            root["code"] = "1002";
                            root["message"] = "SN 长度不足 4 位（模拟拒绝）";
                        }
                        else
                        {
                            root["code"] = "0";
                            root["message"] = "进站成功（模拟）";
                            data["sn"] = sn;
                            data["station"] = _station;
                        }
                        break;
                    }

                case SfcMessageType.TrackOut:
                    {
                        string result = payload == null ? "OK" : (GetString(payload, "result") ?? "OK");
                        root["code"] = "0";
                        root["message"] = result == "OK" ? "出站成功（模拟）" : "出站成功，NG 已记录（模拟）";
                        data["sn"] = sn;
                        data["result"] = result;
                        break;
                    }

                case SfcMessageType.QuerySn:
                    {
                        int passCount = 0;
                        try
                        {
                            passCount = (int)FreeSQLHelper.Count<SfcMessage>(m => m.Sn == sn && m.IsSuccess);
                        }
                        catch { /* 查询失败不影响模拟应答 */ }

                        root["code"] = "0";
                        root["message"] = "查询成功（模拟）";
                        data["sn"] = sn;
                        data["passCount"] = passCount;
                        data["lastTime"] = DateTime.Now.ToString(TimeFormat);
                        break;
                    }

                default:
                    root["code"] = "0";
                    root["message"] = "OK（模拟）";
                    break;
            }

            if (data.HasValues) root["data"] = data;

            HttpResult result2 = new HttpResult();
            result2.Success = true;
            result2.StatusCode = 200;
            result2.Body = root.ToString(Formatting.None);
            result2.ElapsedMs = 12;
            return result2;
        }

        /// <summary>模拟工单：库里有未完成工单就复用，否则按日期造一条</summary>
        private OrderData MockOrder()
        {
            OrderData order = new OrderData();

            try
            {
                WeldTask running = FreeSQLHelper.First<WeldTask>(t => t.Status == TaskStatus.Running)
                                ?? FreeSQLHelper.First<WeldTask>(t => t.Status == TaskStatus.Pending);

                if (running != null)
                {
                    order.OrderNo = running.TaskNo;
                    order.PlanQty = running.PlanQty;
                    order.FinishedQty = running.FinishedQty;
                    order.OkQty = running.OkQty;
                    order.NgQty = running.NgQty;
                    order.Status = (int)running.Status;
                    order.StatusText = StatusText(running.Status);

                    if (running.ProductId > 0)
                    {
                        Product product = FreeSQLHelper.GetById<Product>(running.ProductId);
                        if (product != null)
                        {
                            order.ProductCode = product.ProductCode;
                            order.ProductName = product.ProductName;
                        }
                    }
                    return order;
                }

                string day = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                long count = FreeSQLHelper.Count<WeldTask>();
                order.OrderNo = string.Format("WO{0}-{1:000}", day, count + 1);
                order.ProductCode = "P-1001";
                order.ProductName = "焊接支架 A（模拟）";
                order.PlanQty = 100;
                order.Status = (int)TaskStatus.Running;
                order.StatusText = "Running";
            }
            catch (Exception ex)
            {
                LogHelper.Warn("生成模拟工单失败：" + ex.Message, LogCategory);
                order.OrderNo = "WO-MOCK-001";
                order.ProductCode = "P-1001";
                order.ProductName = "焊接支架 A（模拟）";
                order.PlanQty = 100;
                order.Status = (int)TaskStatus.Running;
                order.StatusText = "Running";
            }

            return order;
        }

        #endregion

        #region 应答 → 工单落库

        /// <summary>从应答 data 里读工单（字段名兼容常见几种写法）</summary>
        private static OrderData ReadOrder(JObject data)
        {
            OrderData order = new OrderData();
            if (data == null) return order;

            // 有些 MES 把工单再包一层：data.workOrder = {...}
            JObject wo = data["workOrder"] as JObject;
            if (wo != null) data = wo;

            order.OrderNo = GetString(data, "workOrder", "workOrderNo", "orderNo", "mo", "taskNo") ?? "";
            order.ProductCode = GetString(data, "productCode", "itemCode", "partNo", "product") ?? "";
            order.ProductName = GetString(data, "productName", "itemName", "partName") ?? "";
            order.PlanQty = GetInt(data, "planQty", "qty", "planQuantity", "orderQty");
            order.FinishedQty = GetInt(data, "finishedQty", "doneQty", "completedQty");
            order.OkQty = GetInt(data, "okQty", "passQty");
            order.NgQty = GetInt(data, "ngQty", "failQty");

            string status = GetString(data, "status", "state");
            order.StatusText = status ?? "";
            order.Status = ParseStatus(status);

            if (order.ProductName.Length == 0) order.ProductName = order.ProductCode;
            return order;
        }

        /// <summary>工单状态文本 → TaskStatus（认不出来按「生产中」处理，别把工单卡在待生产）</summary>
        private static int ParseStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return (int)TaskStatus.Running;

            string value = status.Trim().ToUpperInvariant();
            if (value == "0" || value.Contains("PENDING") || value.Contains("待")) return (int)TaskStatus.Pending;
            if (value == "1" || value.Contains("RUN") || value.Contains("生产")) return (int)TaskStatus.Running;
            if (value == "2" || value.Contains("COMPLETE") || value.Contains("FINISH") || value.Contains("完成")) return (int)TaskStatus.Completed;
            if (value == "3" || value.Contains("PAUSE") || value.Contains("暂停")) return (int)TaskStatus.Paused;
            if (value == "4" || value.Contains("TERMIN") || value.Contains("终止")) return (int)TaskStatus.Terminated;
            return (int)TaskStatus.Running;
        }

        private static string StatusText(TaskStatus status)
        {
            switch (status)
            {
                case TaskStatus.Pending: return "待生产";
                case TaskStatus.Running: return "生产中";
                case TaskStatus.Completed: return "已完成";
                case TaskStatus.Paused: return "已暂停";
                case TaskStatus.Terminated: return "已终止";
                default: return status.ToString();
            }
        }

        /// <summary>
        /// 把 MES 工单写入 tb_weld_task（工单号唯一）。产品按编码补建。
        /// 数量按「取大不取小」合并：MES 回传慢时不会把本地已累加的产量冲掉。
        /// </summary>
        private WeldTask UpsertOrder(OrderData order)
        {
            Product product = null;
            if (!string.IsNullOrEmpty(order.ProductCode))
            {
                product = FreeSQLHelper.First<Product>(p => p.ProductCode == order.ProductCode);
                if (product == null)
                {
                    product = new Product();
                    product.ProductCode = Cut(order.ProductCode, 50);
                    product.ProductName = Cut(order.ProductName.Length == 0 ? order.ProductCode : order.ProductName, 100);
                    product.CreateTime = DateTime.Now.ToString(TimeFormat);
                    product.Id = (int)FreeSQLHelper.InsertAndGetId(product);
                    LogHelper.Info("按 MES 工单补建产品：" + product.ProductCode + " / " + product.ProductName, LogCategory);
                }
            }

            WeldTask task = FreeSQLHelper.First<WeldTask>(t => t.TaskNo == order.OrderNo);

            if (task == null)
            {
                task = new WeldTask();
                task.TaskNo = Cut(order.OrderNo, 50);
                task.ProductId = product == null ? 0 : product.Id;
                task.DeviceId = CurrentDeviceId();
                task.PlanQty = order.PlanQty;
                task.FinishedQty = order.FinishedQty;
                task.OkQty = order.OkQty;
                task.NgQty = order.NgQty;
                task.Status = (TaskStatus)order.Status;
                task.StartTime = DateTime.Now.ToString(TimeFormat);
                task.Remark = "由 SFC 模组写入";
                task.CreateTime = DateTime.Now.ToString(TimeFormat);
                task.Id = (int)FreeSQLHelper.InsertAndGetId(task);

                LogHelper.Info("MES 工单已建单：" + task.TaskNo, LogCategory);
                return task;
            }

            int plan = Math.Max(task.PlanQty, order.PlanQty);
            int finished = Math.Max(task.FinishedQty, order.FinishedQty);
            int ok = Math.Max(task.OkQty, order.OkQty);
            int ng = Math.Max(task.NgQty, order.NgQty);

            TaskStatus status = (TaskStatus)order.Status;
            if (status == TaskStatus.Completed && finished < plan) status = TaskStatus.Running;

            task.PlanQty = plan;
            task.FinishedQty = finished;
            task.OkQty = ok;
            task.NgQty = ng;
            task.Status = status;
            if (product != null) task.ProductId = product.Id;

            UpdateTaskFields(task, plan, finished, ok, status, ng);
            return task;
        }

        /// <summary>只回写这几个统计列，避免整行覆盖把别人刚改的字段冲掉</summary>
        private void UpdateTaskFields(WeldTask task, int? plan, int? finished, int? okQty, TaskStatus? status,
            int ngQty = -1)
        {
            if (task == null || task.Id <= 0) return;

            try
            {
                if (plan.HasValue)
                    FreeSQLHelper.UpdateField<WeldTask, int>(t => t.Id == task.Id, t => t.PlanQty, plan.Value);
                if (finished.HasValue)
                    FreeSQLHelper.UpdateField<WeldTask, int>(t => t.Id == task.Id, t => t.FinishedQty, finished.Value);
                if (okQty.HasValue)
                    FreeSQLHelper.UpdateField<WeldTask, int>(t => t.Id == task.Id, t => t.OkQty, okQty.Value);
                if (ngQty >= 0)
                    FreeSQLHelper.UpdateField<WeldTask, int>(t => t.Id == task.Id, t => t.NgQty, ngQty);

                if (status.HasValue)
                {
                    FreeSQLHelper.UpdateField<WeldTask, TaskStatus>(t => t.Id == task.Id, t => t.Status, status.Value);

                    if (status.Value == TaskStatus.Completed)
                    {
                        string endTime = DateTime.Now.ToString(TimeFormat);
                        FreeSQLHelper.UpdateField<WeldTask, string>(t => t.Id == task.Id, t => t.EndTime, endTime);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "回写工单统计失败（" + task.TaskNo + "）", LogCategory);
            }
        }

        /// <summary>出站成功后本地累加产量：完成 +1，OK/NG 各自 +1，够数自动结单</summary>
        private void BumpTaskCount(bool ok)
        {
            if (_currentTask == null || _currentTask.Id <= 0)
            {
                LogHelper.Warn("出站成功但本地没有当前工单，产量未累加（先点「拉取工单」）", LogCategory);
                return;
            }

            _currentTask.FinishedQty = _currentTask.FinishedQty + 1;
            if (ok) _currentTask.OkQty = _currentTask.OkQty + 1;
            else _currentTask.NgQty = _currentTask.NgQty + 1;

            TaskStatus status = _currentTask.Status;
            if (_currentTask.PlanQty > 0 && _currentTask.FinishedQty >= _currentTask.PlanQty)
                status = TaskStatus.Completed;

            _currentTask.Status = status;
            UpdateTaskFields(_currentTask, null, _currentTask.FinishedQty, _currentTask.OkQty, status, _currentTask.NgQty);

            if (status == TaskStatus.Completed)
            {
                _currentTask.EndTime = DateTime.Now.ToString(TimeFormat);
                LogHelper.Info("工单已结单：" + _currentTask.TaskNo + "（" + _currentTask.FinishedQty + "/" + _currentTask.PlanQty + "）", LogCategory);
            }

            RefreshOrderCard();
            LoadOrders(false);
        }

        /// <summary>把工单套到界面上并同步数据库</summary>
        private void ApplyOrder(OrderData order, string source)
        {
            try
            {
                EnsureTables();
                _currentTask = UpsertOrder(order);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "工单落库失败（" + order.OrderNo + "）", LogCategory);
                labelHint.Text = "工单已拉到界面，但写库失败：" + ex.Message;
            }

            txtWorkOrder.Text = order.OrderNo;
            RefreshOrderCard();
            labelOrderSource.Text = "来源：" + source + " · " + DateTime.Now.ToString("HH:mm:ss");
            LoadOrders(false);
        }

        /// <summary>用 _currentTask 刷左侧卡片（没有工单时显示占位）</summary>
        private void RefreshOrderCard()
        {
            WeldTask task = _currentTask;
            if (task == null)
            {
                labelOrderNo.Text = "—";
                labelOrderProduct.Text = "产品：—";
                labelOrderQty.Text = "计划 — / 完成 — / OK — / NG —";
                labelOrderStatus.Text = "状态：—";
                progressBarOrder.Value = 0;
                return;
            }

            labelOrderNo.Text = task.TaskNo;

            string productText = "—";
            if (task.ProductId > 0)
            {
                try
                {
                    Product product = FreeSQLHelper.GetById<Product>(task.ProductId);
                    if (product != null)
                        productText = string.IsNullOrEmpty(product.ProductName)
                            ? product.ProductCode
                            : product.ProductName + "（" + product.ProductCode + "）";
                }
                catch { /* 产品查不到就显示 — */ }
            }
            labelOrderProduct.Text = "产品：" + productText;

            labelOrderQty.Text = string.Format("计划 {0} / 完成 {1} / OK {2} / NG {3}",
                task.PlanQty, task.FinishedQty, task.OkQty, task.NgQty);

            int percent = task.PlanQty <= 0 ? 0 : (int)Math.Min(100, task.FinishedQty * 100L / task.PlanQty);
            progressBarOrder.Value = percent;

            labelOrderStatus.Text = "状态：" + StatusText(task.Status) + "（" + percent + "%）";
            labelOrderStatus.ForeColor = task.Status == TaskStatus.Completed ? ColorOk
                : (task.Status == TaskStatus.Terminated ? ColorDanger : ColorMuted);
        }

        #endregion

        #region 报文落库与流水

        /// <summary>保存一条报文（失败也保存），返回主键写到 response.MessageId</summary>
        private void SaveMessage(SfcResponse response, string sn, string workOrder)
        {
            try
            {
                EnsureTables();

                SfcMessage message = new SfcMessage();
                message.MessageType = response.Type;
                message.Sn = Cut(sn, 60);
                message.WorkOrder = Cut(workOrder, 50);
                message.StationCode = Cut(_station, 50);
                message.LineCode = Cut(_line, 50);
                message.DeviceCode = Cut(_deviceCode, 50);
                message.RequestUrl = Cut(response.Url, 300);
                message.RequestText = Cut(response.RequestText, 4000);
                message.ResponseText = Cut(response.Raw, 4000);
                message.ResultCode = Cut(response.Code, 50);
                message.ResultMessage = Cut(response.Message, 300);
                message.IsSuccess = response.Success;
                message.HttpStatus = response.HttpStatus;
                message.ElapsedMs = (int)Math.Min(int.MaxValue, response.ElapsedMs);
                message.RetryCount = response.RetryCount;
                message.IsMock = response.IsMock;
                message.OperatorName = OperatorUser;
                message.CreateTime = DateTime.Now.ToString(TimeFormat);
                message.Remark = response.IsMock ? "本地模拟应答" : "";

                response.MessageId = (int)FreeSQLHelper.InsertAndGetId(message);
                CleanupMessages();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "SFC 报文落库失败（" + SfcMessageType.ToText(response.Type) + "）", LogCategory);
            }
        }

        /// <summary>报文表只留最近 MessageKeepCount 条，超出按 Id 从旧删</summary>
        private static void CleanupMessages()
        {
            try
            {
                long total = FreeSQLHelper.Count<SfcMessage>();
                if (total <= MessageKeepCount) return;

                List<SfcMessage> olds = FreeSQLHelper.Top<SfcMessage>(
                    (int)(total - MessageKeepCount), null, m => m.Id, true);

                if (olds.Count == 0) return;

                List<int> ids = olds.Select(m => m.Id).ToList();
                FreeSQLHelper.Delete<SfcMessage>(m => ids.Contains(m.Id));

                LogHelper.Info("SFC 报文清理：删除 " + ids.Count + " 条旧报文", LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("SFC 报文清理失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>启动时从库里取最近 50 条报文填流水（重启后现场还能看到刚才发生了什么）</summary>
        private void LoadRecentMessages()
        {
            Task.Run(() =>
            {
                List<MessageItem> items = new List<MessageItem>();

                try
                {
                    EnsureTables();

                    List<SfcMessage> rows = FreeSQLHelper.Top<SfcMessage>(50, null, m => m.Id, false);
                    foreach (SfcMessage row in rows)
                    {
                        MessageItem item = new MessageItem();
                        item.Id = row.Id;
                        item.Type = row.MessageType;
                        item.Sn = row.Sn;
                        item.WorkOrder = row.WorkOrder;
                        item.Success = row.IsSuccess;
                        item.Code = row.ResultCode;
                        item.ResultMessage = row.ResultMessage;
                        item.Time = row.CreateTime;
                        item.ElapsedMs = row.ElapsedMs;
                        item.IsMock = row.IsMock;
                        item.Url = row.RequestUrl;
                        item.RequestText = row.RequestText;
                        item.ResponseText = row.ResponseText;
                        items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取历史报文字失败：" + ex.Message, LogCategory);
                }

                if (items.Count == 0) return;

                SafeInvoke(() =>
                {
                    _messages.Clear();
                    _messages.AddRange(items);
                    RebuildMessageList();
                });
            });
        }

        /// <summary>把一条报文插到流水最上面（不重查数据库，落库已经在后台做完）</summary>
        private void AddMessageItem(SfcResponse response, string sn, string workOrder)
        {
            MessageItem item = new MessageItem();
            item.Id = response.MessageId;
            item.Type = response.Type;
            item.Sn = sn;
            item.WorkOrder = workOrder;
            item.Success = response.Success;
            item.Code = response.Code;
            item.ResultMessage = response.Message;
            item.Time = DateTime.Now.ToString(TimeFormat);
            item.ElapsedMs = response.ElapsedMs;
            item.IsMock = response.IsMock;
            item.Url = response.Url;
            item.RequestText = response.RequestText;
            item.ResponseText = response.Raw;

            _messages.Insert(0, item);
            while (_messages.Count > MaxMessageItems) _messages.RemoveAt(_messages.Count - 1);

            RebuildMessageList();
        }

        /// <summary>重填 listMessage（保持滚动位置在顶部，最新一条先看）</summary>
        private void RebuildMessageList()
        {
            _suppressMessageSelection = true;
            listMessage.BeginUpdate();
            listMessage.Items.Clear();
            foreach (MessageItem item in _messages) listMessage.Items.Add(item);
            listMessage.EndUpdate();

            if (listMessage.Items.Count > 0) listMessage.SelectedIndex = 0;
            _suppressMessageSelection = false;
        }

        #endregion

        #region 界面刷新

        /// <summary>结果回显：成功/失败大字 + 类型/返回码/耗时/时间 + 提示语 + 原始 JSON</summary>
        private void ShowResult(SfcResponse response)
        {
            if (response == null) return;

            labelResultBig.Text = response.Success ? "成功" : "失败";
            labelResultBig.ForeColor = response.Success ? ColorOk : ColorDanger;

            labelResultType.Text = "类型：" + SfcMessageType.ToText(response.Type)
                + (response.IsMock ? "（本地模拟）" : "");
            labelResultCode.Text = "返回码：" + (string.IsNullOrEmpty(response.Code) ? "—" : response.Code)
                + (response.HttpStatus > 0 ? " / HTTP " + response.HttpStatus : "");
            labelResultElapsed.Text = "耗时：" + response.ElapsedMs + " ms"
                + (response.RetryCount > 0 ? "（重试 " + response.RetryCount + " 次）" : "");
            labelResultTime.Text = "时间：" + DateTime.Now.ToString("HH:mm:ss");

            string message = string.IsNullOrEmpty(response.Message) ? "（无提示语）" : response.Message;
            labelResultMessage.Text = "提示：" + message;
            labelResultMessage.ForeColor = response.Success ? ColorMuted : ColorDanger;

            StringBuilder raw = new StringBuilder();
            raw.AppendLine("[请求] " + (string.IsNullOrEmpty(response.RequestText) ? "GET" : "POST"));
            raw.AppendLine(response.Url);
            if (!string.IsNullOrEmpty(response.RequestText)) raw.AppendLine(response.RequestText);
            raw.AppendLine();
            raw.AppendLine("[应答] HTTP " + response.HttpStatus + " · " + response.ElapsedMs + " ms");
            raw.AppendLine(PrettyJson(response.Raw));
            txtRaw.Text = raw.ToString();

            AddMessageItem(response, txtSn.Text.Trim(), txtWorkOrder.Text.Trim());
        }

        /// <summary>失败原因统一成一句话，界面与日志共用</summary>
        private static string DescribeFailure(SfcResponse response)
        {
            if (response == null) return "未知错误";

            string message = string.IsNullOrEmpty(response.Message) ? "无提示语" : response.Message;
            if (!string.IsNullOrEmpty(response.Code)) message += "（返回码 " + response.Code + "）";
            if (response.HttpStatus > 0 && response.HttpStatus != 200) message += " HTTP " + response.HttpStatus;
            return message;
        }

        private void WarnBusy()
        {
            labelHint.Text = "上一条报文还在等应答，稍等一下再点。";
        }

        /// <summary>报文在飞时禁用全部动作按钮，避免连点重复过站</summary>
        private void SetButtonsEnabled(bool enabled)
        {
            buttonTrackIn.Enabled = enabled;
            buttonTrackOut.Enabled = enabled;
            buttonPullOrder.Enabled = enabled;
            buttonQuerySn.Enabled = enabled;
            buttonReloadOrder.Enabled = enabled;
        }

        private void UpdateConnLabel()
        {
            if (MockEnabled)
            {
                labelConn.ForeColor = ColorWarn;
                labelConn.Text = "● 本地模拟";
                return;
            }

            labelConn.ForeColor = ColorOk;
            string host = _baseUrl;
            try
            {
                Uri uri = new Uri(_baseUrl);
                host = uri.Host + (uri.IsDefaultPort ? "" : ":" + uri.Port);
            }
            catch { /* 地址不合法就原样显示 */ }

            labelConn.Text = "● " + host;
        }

        /// <summary>今日统计写到流水标题上：条数 / 成功 / 失败 / 模拟占比</summary>
        private void UpdateTodayStats()
        {
            string day = DateTime.Now.ToString(DayFormat, CultureInfo.InvariantCulture);

            Task.Run(() =>
            {
                long total = 0, ok = 0, mock = 0;
                try
                {
                    total = FreeSQLHelper.Count<SfcMessage>(m => m.CreateTime.StartsWith(day));
                    ok = FreeSQLHelper.Count<SfcMessage>(m => m.CreateTime.StartsWith(day) && m.IsSuccess);
                    mock = FreeSQLHelper.Count<SfcMessage>(m => m.CreateTime.StartsWith(day) && m.IsMock);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("统计今日 SFC 报文失败：" + ex.Message, LogCategory);
                }

                SafeInvoke(() =>
                {
                    labelMessageTitle.Text = string.Format(
                        "报文流水（最近 {0} 条 · 今日 {1} 条：成功 {2} / 失败 {3}，模拟 {4} 条）",
                        MaxMessageItems, total, ok, total - ok, mock);
                });
            });
        }

        /// <summary>读数据库里的工单列表（MES 拉下来的都在这张表里）</summary>
        private void LoadOrders(bool notify)
        {
            Task.Run(() =>
            {
                List<OrderItem> items = new List<OrderItem>();
                string error = null;

                try
                {
                    EnsureTables();

                    List<WeldTask> tasks = FreeSQLHelper.Top<WeldTask>(MaxOrderItems, null, t => t.Id, false);
                    Dictionary<int, Product> products = new Dictionary<int, Product>();

                    foreach (WeldTask task in tasks)
                    {
                        OrderItem item = new OrderItem();
                        item.Id = task.Id;
                        item.TaskNo = task.TaskNo;
                        item.PlanQty = task.PlanQty;
                        item.FinishedQty = task.FinishedQty;
                        item.Status = (int)task.Status;

                        if (task.ProductId > 0)
                        {
                            Product product;
                            if (!products.TryGetValue(task.ProductId, out product))
                            {
                                product = FreeSQLHelper.GetById<Product>(task.ProductId);
                                products[task.ProductId] = product;
                            }
                            if (product != null) item.ProductName = product.ProductName;
                        }

                        items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    LogHelper.Error(ex, "读取工单列表失败", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _orderItems.Clear();
                    _orderItems.AddRange(items);

                    int keepIndex = listOrder.SelectedIndex;
                    listOrder.BeginUpdate();
                    listOrder.Items.Clear();
                    foreach (OrderItem item in _orderItems) listOrder.Items.Add(item);
                    listOrder.EndUpdate();

                    if (keepIndex >= 0 && keepIndex < listOrder.Items.Count)
                        listOrder.SelectedIndex = keepIndex;

                    if (error != null) labelHint.Text = "工单列表读取失败：" + error;
                    else if (notify) labelHint.Text = "工单列表已刷新，共 " + items.Count + " 条。";
                });
            });
        }

        private void listOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listOrder.SelectedIndex;
            if (index < 0 || index >= _orderItems.Count) return;

            OrderItem item = _orderItems[index];
            txtWorkOrder.Text = item.TaskNo;

            // 选中即把整行读回来，出站计数才能接着累加
            try
            {
                _currentTask = FreeSQLHelper.First<WeldTask>(t => t.Id == item.Id);
                RefreshOrderCard();
                labelOrderSource.Text = "来源：本地工单（" + item.TaskNo + "）";
            }
            catch (Exception ex)
            {
                LogHelper.Warn("载入工单失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>工单列表自绘：两行（工单号 + 产品/进度），已完成置绿、终止置红</summary>
        private void listOrder_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= _orderItems.Count) return;

            OrderItem item = _orderItems[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(232, 240, 255) : Color.White))
                e.Graphics.FillRectangle(back, e.Bounds);

            Color titleColor = item.Status == (int)TaskStatus.Completed ? ColorOk
                : (item.Status == (int)TaskStatus.Terminated ? ColorDanger : ColorText);

            using (SolidBrush brush = new SolidBrush(titleColor))
                e.Graphics.DrawString(item.TaskNo, e.Font, brush, e.Bounds.Left + 8, e.Bounds.Top + 4);

            string sub = string.Format("{0} · {1}% · {2}/{3}",
                string.IsNullOrEmpty(item.ProductName) ? "—" : item.ProductName,
                item.Percent, item.FinishedQty, item.PlanQty);

            using (SolidBrush brush = new SolidBrush(ColorMuted))
                e.Graphics.DrawString(sub, SubFont, brush, e.Bounds.Left + 8, e.Bounds.Top + 19);

            using (Pen pen = new Pen(ColorGrid))
                e.Graphics.DrawLine(pen, e.Bounds.Left + 4, e.Bounds.Bottom - 1, e.Bounds.Right - 4, e.Bounds.Bottom - 1);
        }

        /// <summary>报文流水自绘：第一行「类型 · SN · 结果」，第二行「时间 · 返回码 · 耗时」</summary>
        private void listMessage_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= _messages.Count) return;

            MessageItem item = _messages[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(232, 240, 255) : Color.White))
                e.Graphics.FillRectangle(back, e.Bounds);

            Color resultColor = item.Success ? ColorOk : ColorDanger;
            string title = string.Format("[{0}] {1}",
                SfcMessageType.ToText(item.Type),
                string.IsNullOrEmpty(item.Sn) ? (string.IsNullOrEmpty(item.WorkOrder) ? "—" : item.WorkOrder) : item.Sn);

            using (SolidBrush brush = new SolidBrush(ColorText))
                e.Graphics.DrawString(title, e.Font, brush, e.Bounds.Left + 8, e.Bounds.Top + 4);

            string resultText = (item.Success ? "成功" : "失败") + (item.IsMock ? " · 模拟" : "");
            SizeF resultSize = e.Graphics.MeasureString(resultText, SubFont);
            using (SolidBrush brush = new SolidBrush(resultColor))
                e.Graphics.DrawString(resultText, SubFont, brush, e.Bounds.Right - resultSize.Width - 10, e.Bounds.Top + 5);

            string sub = string.Format("{0} · 返回码 {1} · {2} ms{3}",
                item.Time, string.IsNullOrEmpty(item.Code) ? "—" : item.Code, item.ElapsedMs,
                string.IsNullOrEmpty(item.ResultMessage) ? "" : " · " + Cut(item.ResultMessage, 40));

            using (SolidBrush brush = new SolidBrush(ColorMuted))
                e.Graphics.DrawString(sub, SubFont, brush, e.Bounds.Left + 8, e.Bounds.Top + 22);

            using (Pen pen = new Pen(ColorGrid))
                e.Graphics.DrawLine(pen, e.Bounds.Left + 4, e.Bounds.Bottom - 1, e.Bounds.Right - 4, e.Bounds.Bottom - 1);
        }

        /// <summary>选中流水查看请求/应答原文</summary>
        private void listMessage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressMessageSelection) return;

            int index = listMessage.SelectedIndex;
            if (index < 0 || index >= _messages.Count) return;

            MessageItem item = _messages[index];
            StringBuilder raw = new StringBuilder();
            raw.AppendLine("[请求] " + (string.IsNullOrEmpty(item.RequestText) ? "GET" : "POST"));
            raw.AppendLine(item.Url);
            if (!string.IsNullOrEmpty(item.RequestText)) raw.AppendLine(item.RequestText);
            raw.AppendLine();
            raw.AppendLine("[应答] " + item.Time + " · " + item.ElapsedMs + " ms"
                + (item.IsMock ? " · 本地模拟" : ""));
            raw.AppendLine(PrettyJson(item.ResponseText));
            txtRaw.Text = raw.ToString();

            labelResultBig.Text = item.Success ? "成功" : "失败";
            labelResultBig.ForeColor = item.Success ? ColorOk : ColorDanger;
            labelResultType.Text = "类型：" + SfcMessageType.ToText(item.Type) + "（历史流水）";
            labelResultCode.Text = "返回码：" + (string.IsNullOrEmpty(item.Code) ? "—" : item.Code);
            labelResultElapsed.Text = "耗时：" + item.ElapsedMs + " ms";
            labelResultTime.Text = "时间：" + item.Time;
            labelResultMessage.Text = "提示：" + (string.IsNullOrEmpty(item.ResultMessage) ? "—" : item.ResultMessage);
            labelResultMessage.ForeColor = item.Success ? ColorMuted : ColorDanger;
        }

        #endregion

        #region 基础工具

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
                LogHelper.Warn("刷新 SFC 界面失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>建表 + 数据库未初始化时按运行配置补一次</summary>
        private void EnsureTables()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                RuntimeSettings settings = _settings ?? RuntimeSettings.Load();
                FreeSQLHelper.Init(settings.BuildDbConnectionString(), FreeSql.DataType.Sqlite,
                    settings.DbAutoSync, null);
            }

            FreeSQLHelper.EnsureTables(typeof(SfcMessage), typeof(WeldTask), typeof(Product));
        }

        /// <summary>当前设备 Id（未选设备时为 0）</summary>
        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;
            return host.CurrentDevice.Id;
        }

        /// <summary>设备编号：优先取当前设备档案，取不到用固定值</summary>
        private string ResolveDeviceCode()
        {
            MainForm host = FindForm() as MainForm;
            if (host != null && host.CurrentDevice != null && !string.IsNullOrWhiteSpace(host.CurrentDevice.DeviceCode))
                return host.CurrentDevice.DeviceCode.Trim();

            return "SFC-01";
        }

        /// <summary>取字符串字段（兼容大小写与多种叫法），没有返回 null</summary>
        private static string GetString(JObject obj, params string[] names)
        {
            if (obj == null) return null;

            foreach (string name in names)
            {
                JToken token = obj.GetValue(name, StringComparison.OrdinalIgnoreCase);
                if (token == null || token.Type == JTokenType.Null) continue;

                string value = token.ToString();
                if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            }
            return null;
        }

        /// <summary>取整数字段（字符串数字也能认），没有返回 0</summary>
        private static int GetInt(JObject obj, params string[] names)
        {
            string text = GetString(obj, names);
            if (string.IsNullOrEmpty(text)) return 0;

            int value;
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) return value;

            double d;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return (int)d;

            return 0;
        }

        /// <summary>JSON 美化输出，交给 TextBox 显示；不是 JSON 就原样返回</summary>
        private static string PrettyJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "（空）";

            try
            {
                return JToken.Parse(json).ToString(Formatting.Indented);
            }
            catch
            {
                return json;
            }
        }

        private static string Cut(string value, int max)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= max ? value : value.Substring(0, max);
        }

        #endregion
    }
}
