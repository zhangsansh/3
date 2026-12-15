using System;
using System.Collections.Generic;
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

namespace WindowsFormsApp1.OperationPages
{
    #region 使用说明（本页做什么、数据落哪、PLC 怎么对）
    /*
     * 一、页面形态（不用表格）
     *   顶部工具条：追溯码 / 产品SN / 工单 / 箱码 / 批次 + 绑定·解绑·上传·追溯查询·刷新列表
     *                + 「本地模拟」「PLC联动」两个开关 + 连接状态。
     *   左侧：当前追溯码卡片（码、产品、工单、绑定信息、状态、上传情况、关联焊接记录、箱码）
     *         + 最近 30 条绑定列表（自绘，点击即载入卡片与输入框）。
     *   右上：最近一次操作结果（成功/失败大字 + 动作/返回码/时间 + 提示 + 明细原文）。
     *   右下：操作流水（最近 200 条，选中可回看请求/应答原文）。
     *   底部：操作提示与当前站别/线别/设备/接口地址。
     *
     * 二、四个动作
     *   1) 绑定追溯码：追溯码 + 产品SN 必填。自动按 SN 找最近一条焊接记录（tb_weld_record），
     *      按工单号找工作单（tb_weld_task）与产品（tb_product），把这些信息一起冗余进绑定记录。
     *      同一个追溯码重复绑定到不同 SN 会被拦下（需先解绑）；绑到同一 SN 视为「刷新工单/批次」。
     *   2) 解绑：保留记录不删（Status=已解绑、记 UnbindTime），历史可查。
     *   3) 上传追溯：把绑定记录 + 关联焊接记录摘要 POST 给追溯平台；成功置已上传，失败置上传失败并记原因。
     *   4) 追溯查询：配置了接口就查平台；未配置 / 勾了本地模拟就查本地库，
     *      把「绑定信息 + 该 SN 的焊接记录」整理成一份可读的追溯链显示出来。
     *
     * 三、落库
     *   tb_trace_code：绑定主体（一条 = 一个产品身上的码），状态 0待上传/1已上传/2上传失败/3已解绑。
     *   tb_trace_log ：每个动作一条流水（含失败），带请求/应答原文、返回码、耗时、重试、是否模拟。
     *                  只保留最近 5000 条。
     *
     * 四、配置（SettingsConfig.json → "Trace模组"，缺键自动补写）
     *   启用 / 服务地址 / 站别 / 线别 / Token / 超时秒 / 重试次数 / 本地模拟 /
     *   绑定后自动上传 / 读PLC / DB块号
     *   接口未配置或勾了本地模拟 → 只落本地库，不联网。
     *
     * 五、PLC 交互区（默认 DB107，读 60 字节、写 60 字节以后）
     *   读：DBX0.0 请求绑定  DBX0.1 请求上传  DBX0.2 请求查询  DBX0.3 请求解绑
     *       DBB4  S7 String[32] 追溯码（第 0 字节最大长度、第 1 字节实际长度）
     *       DBB38 S7 String[20] 产品SN
     *   写：DBW60 结果码（0 空闲 / 1 成功 / 2 失败）
     *       DBW62 状态字（bit0 绑定完成 bit1 上传成功 bit2 上传失败 bit3 查询完成 bit8 处理中）
     *       DBB64 S7 String[20] 提示信息（ASCII）
     *   请求位按上升沿触发，一次只处理一个请求；PLC 未连接时页面只提示离线，不阻塞手动操作。
     *
     * 六、线程
     *   HTTP 与数据库读写都在后台 Task 里跑，回 UI 走 SafeInvoke；
     *   _busy 保证同一时刻只有一个手动动作在跑，按钮期间置灰，避免连点重复绑定/上传。
     */
    #endregion

    /// <summary>
    /// Trace 模组：产品追溯码绑定、上传与追溯查询。
    /// 绑定 / 上传 / 查询全部写库（tb_trace_code / tb_trace_log），可离线本地追溯。
    /// </summary>
    public partial class TraceUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类（Logs 下的子目录名）</summary>
        private const string LogCategory = "Trace";

        /// <summary>时间格式（库里统一这个格式，字符串比较即时间比较）</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>按天统计用的日期格式</summary>
        private const string DayFormat = "yyyy-MM-dd";

        /// <summary>操作人（AppSession 未编入工程时统一用这个常量）</summary>
        private const string OperatorUser = "operator";

        /// <summary>左侧绑定列表最多显示多少条</summary>
        private const int MaxTraceItems = 30;

        /// <summary>右下操作流水最多显示多少条</summary>
        private const int MaxLogItems = 200;

        /// <summary>流水表保留条数</summary>
        private const int LogKeepCount = 5000;

        /// <summary>上传接口路径（现场不一致就改这里）</summary>
        private const string PathUpload = "/trace/upload";

        /// <summary>查询接口路径</summary>
        private const string PathQuery = "/trace/query";

        // ---------------- PLC 交互区偏移（默认 DB107，见文件头说明）----------------
        /// <summary>一次读多少字节（0~59）</summary>
        private const int PlcReadLength = 60;

        /// <summary>追溯码字符串起始字节（S7 String[32] → 34 字节，4~37）</summary>
        private const int PlcOffsetCode = 4;

        /// <summary>产品SN字符串起始字节（S7 String[20] → 22 字节，38~59）</summary>
        private const int PlcOffsetSn = 38;

        /// <summary>结果码字节（Short）</summary>
        private const int PlcOffsetResult = 60;

        /// <summary>状态字字节（Short）</summary>
        private const int PlcOffsetStatus = 62;

        /// <summary>提示信息起始字节（S7 String[20]）</summary>
        private const int PlcOffsetMessage = 64;

        private static readonly Color ColorText = Color.FromArgb(48, 49, 51);
        private static readonly Color ColorMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color ColorFaint = Color.FromArgb(158, 163, 171);
        private static readonly Color ColorGrid = Color.FromArgb(236, 238, 241);
        private static readonly Color ColorSoft = Color.FromArgb(246, 248, 250);
        private static readonly Color ColorOk = Color.FromArgb(13, 148, 136);
        private static readonly Color ColorDanger = Color.FromArgb(214, 57, 45);
        private static readonly Color ColorWarn = Color.FromArgb(217, 119, 6);
        private static readonly Color ColorBlue = Color.FromArgb(51, 112, 255);

        private static readonly Font SubFont = new Font("微软雅黑", 8F);

        #endregion

        #region 内部类型

        /// <summary>绑定列表项（自绘用，整行按需回查数据库）</summary>
        private sealed class TraceItem
        {
            public int Id;
            public string TraceCode;
            public string Sn;
            public string WorkOrder;
            public int Status;
            public int UploadCount;
            public string BindTime;
            public string ProductName;

            public string StatusText
            {
                get { return TraceStatus.ToText(Status); }
            }
        }

        /// <summary>流水列表项</summary>
        private sealed class LogItem
        {
            public int Id;
            public int Action;
            public string TraceCode;
            public string Sn;
            public bool Success;
            public string Code;
            public string Message;
            public string Time;
            public long ElapsedMs;
            public bool IsMock;
            public string Url;
            public string RequestText;
            public string ResponseText;
        }

        /// <summary>一次动作的结果（HTTP 与本地动作共用一个结构，方便统一回显与落库）</summary>
        private sealed class TraceResult
        {
            public bool Success;
            public string Code = "";
            public string Message = "";
            public string Detail = "";
            public string Code2 = "";
            public string Url = "";
            public string RequestText = "";
            public string ResponseText = "";
            public int HttpStatus;
            public long ElapsedMs;
            public int Retry;
            public bool IsMock;

            public static TraceResult Fail(string message)
            {
                return new TraceResult { Success = false, Code = "ERR", Message = message };
            }

            public static TraceResult Ok(string message)
            {
                return new TraceResult { Success = true, Code = "OK", Message = message };
            }
        }

        /// <summary>绑定动作的返回：结果 + 落库后的记录（失败时 Record 可能为 null）</summary>
        private sealed class BindOutcome
        {
            public TraceResult Result;
            public TraceCode Record;
        }

        #endregion

        #region 字段

        /// <summary>运行配置</summary>
        private RuntimeSettings _settings;

        /// <summary>服务根地址（去末尾斜杠）</summary>
        private string _baseUrl = "";

        /// <summary>站别 / 线别 / 设备编号</summary>
        private string _station = "";
        private string _line = "";
        private string _deviceCode = "";

        /// <summary>接口超时（秒）与 Token</summary>
        private int _timeoutSec = 5;
        private string _token = "";

        /// <summary>当前卡片上显示的追溯码记录</summary>
        private TraceCode _currentTrace;

        /// <summary>绑定列表数据（与 listTrace 一一对应）</summary>
        private readonly List<TraceItem> _traceItems = new List<TraceItem>();

        /// <summary>流水数据（与 listLog 一一对应）</summary>
        private readonly List<LogItem> _logs = new List<LogItem>();

        /// <summary>有动作在跑（防连点）</summary>
        private bool _busy;

        /// <summary>「本地模拟」勾选缓存（后台线程要读，不能跨线程读控件）</summary>
        private volatile bool _mockChecked;

        /// <summary>「PLC联动」勾选缓存</summary>
        private volatile bool _plcChecked;

        /// <summary>PLC 轮询中（防止定时器叠加）</summary>
        private volatile bool _plcBusy;

        /// <summary>重填流水列表时屏蔽选中事件</summary>
        private bool _suppressLogSelection;

        /// <summary>重填绑定列表时屏蔽选中事件</summary>
        private bool _suppressTraceSelection;

        /// <summary>PLC 追溯交互 DB 块号</summary>
        private int _plcDb = 107;

        /// <summary>PLC 请求位上一轮状态（做上升沿判断）</summary>
        private bool _plcPrevBind;
        private bool _plcPrevUpload;
        private bool _plcPrevQuery;
        private bool _plcPrevUnbind;

        #endregion

        public TraceUC()
        {
            InitializeComponent();
        }

        #region 生命周期

        /// <summary>首次显示：读配置、建表、灌列表与流水（全程序只做一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取运行配置失败，Trace 接口按未配置处理：" + ex.Message, LogCategory);
                _settings = new RuntimeSettings();
            }

            _baseUrl = string.IsNullOrWhiteSpace(_settings.TraceBaseUrl) ? "" : _settings.TraceBaseUrl.Trim().TrimEnd('/');
            _station = string.IsNullOrWhiteSpace(_settings.TraceStation) ? "ST01" : _settings.TraceStation.Trim();
            _line = string.IsNullOrWhiteSpace(_settings.TraceLine) ? "L01" : _settings.TraceLine.Trim();
            _token = _settings.TraceToken;
            _timeoutSec = _settings.TraceTimeoutSec <= 0 ? 5 : _settings.TraceTimeoutSec;
            _plcDb = _settings.TraceDbBlock <= 0 ? 107 : _settings.TraceDbBlock;

            _deviceCode = ResolveDeviceCode();

            checkBoxMock.Checked = _settings.TraceMockMode || !_settings.TraceEnabled || _baseUrl.Length == 0;
            _mockChecked = checkBoxMock.Checked;

            checkBoxPlc.Checked = _settings.TracePlcEnabled;
            _plcChecked = checkBoxPlc.Checked;

            EnsureTables();
            UpdateConnLabel();
            LoadTraceList(false);
            LoadRecentLogs();
            UpdateTodayStats();
            UpdateHint();
            StartPlcTimerIfNeeded();
        }

        /// <summary>每次显示：刷新列表、统计与连接状态</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            _deviceCode = ResolveDeviceCode();
            UpdateConnLabel();
            LoadTraceList(false);
            UpdateTodayStats();
            StartPlcTimerIfNeeded();
        }

        /// <summary>页面被切走就停掉 PLC 轮询，别在后台空读</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            StartPlcTimerIfNeeded();
        }

        /// <summary>按当前状态决定 PLC 定时器开还是关（只有可见 + 勾选 + 已连接才开）</summary>
        private void StartPlcTimerIfNeeded()
        {
            try
            {
                bool shouldRun = Visible && _plcChecked;
                if (shouldRun && !timerPlc.Enabled) timerPlc.Start();
                if (!shouldRun && timerPlc.Enabled) timerPlc.Stop();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("启停 PLC 轮询失败：" + ex.Message, LogCategory);
            }
        }

        #endregion

        #region 工具条事件

        private void buttonBind_Click(object sender, EventArgs e)
        {
            string code = txtTraceCode.Text.Trim();
            string sn = txtSn.Text.Trim();

            if (!CheckKeyForBind(code, sn)) return;
            if (_busy) return;

            string order = txtWorkOrder.Text.Trim();
            string outer = txtOuterCode.Text.Trim();
            string batch = txtBatch.Text.Trim();

            SetBusy(true, "绑定中…");

            Task.Run(() =>
            {
                BindOutcome outcome = null;
                try
                {
                    outcome = BindCore(code, sn, order, outer, batch, TraceBindType.Manual);

                    if (outcome.Result.Success && outcome.Record != null && _settings != null && _settings.TraceAutoUpload)
                    {
                        TraceResult upload = UploadCore(outcome.Record);
                        SaveLog(TraceActionType.Upload, upload, "Manual",
                            outcome.Record.TraceCodeValue, outcome.Record.Sn, outcome.Record.WorkOrder);
                        outcome.Result.Detail += (outcome.Result.Detail.Length == 0 ? "" : "\r\n") +
                                                 "自动上传：" + upload.Message;
                    }

                    SaveLog(TraceActionType.Bind, outcome.Result, "Manual",
                        outcome.Record != null ? outcome.Record.TraceCodeValue : code,
                        outcome.Record != null ? outcome.Record.Sn : sn,
                        outcome.Record != null ? outcome.Record.WorkOrder : order);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "绑定追溯码异常", LogCategory);
                    outcome = new BindOutcome { Result = TraceResult.Fail("绑定异常：" + ex.Message) };
                    SaveLog(TraceActionType.Bind, outcome.Result, "Manual", code, sn, order);
                }

                BindOutcome final = outcome;
                SafeInvoke(() =>
                {
                    SetBusy(false, null);
                    ShowResult("绑定追溯码", final.Result);
                    if (final.Result.Success && final.Record != null) ApplyRecordToUi(final.Record, true);
                    LoadTraceList(true);
                    UpdateTodayStats();
                });
            });
        }

        private void buttonUnbind_Click(object sender, EventArgs e)
        {
            string code = txtTraceCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                Warn("请先输入或选中要解绑的追溯码。");
                txtTraceCode.Focus();
                return;
            }
            if (_busy) return;

            if (MessageBox.Show(this, "确定解绑追溯码 " + code + " 吗？\r\n记录会保留（状态改为已解绑），历史可查。",
                    "解绑确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SetBusy(true, "解绑中…");

            Task.Run(() =>
            {
                TraceResult result;
                try
                {
                    result = UnbindCore(code);
                    SaveLog(TraceActionType.Unbind, result, "Manual", code,
                        _currentTrace != null ? _currentTrace.Sn : txtSn.Text.Trim(), "");
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "解绑追溯码异常", LogCategory);
                    result = TraceResult.Fail("解绑异常：" + ex.Message);
                }

                TraceResult final = result;
                SafeInvoke(() =>
                {
                    SetBusy(false, null);
                    ShowResult("解绑追溯码", final);
                    if (final.Success) ClearCard();
                    LoadTraceList(true);
                    UpdateTodayStats();
                });
            });
        }

        private void buttonUpload_Click(object sender, EventArgs e)
        {
            string code = txtTraceCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                Warn("请先输入或选中要上传的追溯码。");
                txtTraceCode.Focus();
                return;
            }
            if (_busy) return;

            SetBusy(true, "上传中…");

            Task.Run(() =>
            {
                TraceResult result;
                try
                {
                    TraceCode record = FreeSQLHelper.First<TraceCode>(t => t.TraceCodeValue == code);
                    if (record == null)
                    {
                        result = TraceResult.Fail("本地没有这个追溯码的绑定记录，请先绑定。");
                    }
                    else if (record.Status == TraceStatus.Unbound)
                    {
                        result = TraceResult.Fail("该追溯码已解绑，不能上传。");
                    }
                    else
                    {
                        result = UploadCore(record);
                    }

                    SaveLog(TraceActionType.Upload, result, "Manual", code,
                        record != null ? record.Sn : txtSn.Text.Trim(),
                        record != null ? record.WorkOrder : "");
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "上传追溯数据异常", LogCategory);
                    result = TraceResult.Fail("上传异常：" + ex.Message);
                }

                TraceResult final = result;
                SafeInvoke(() =>
                {
                    SetBusy(false, null);
                    ShowResult("上传追溯", final);
                    LoadTraceList(true);
                    ReloadCurrentCard(code);
                    UpdateTodayStats();
                });
            });
        }

        private void buttonQuery_Click(object sender, EventArgs e)
        {
            string code = txtTraceCode.Text.Trim();
            string sn = txtSn.Text.Trim();
            if (string.IsNullOrEmpty(code) && string.IsNullOrEmpty(sn))
            {
                Warn("请输入追溯码或产品 SN 再查询。");
                txtTraceCode.Focus();
                return;
            }
            if (_busy) return;

            SetBusy(true, "查询中…");

            Task.Run(() =>
            {
                TraceResult result;
                try
                {
                    result = QueryCore(code, sn);
                    SaveLog(TraceActionType.Query, result, "Manual", code, sn, "");
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "追溯查询异常", LogCategory);
                    result = TraceResult.Fail("查询异常：" + ex.Message);
                }

                TraceResult final = result;
                SafeInvoke(() =>
                {
                    SetBusy(false, null);
                    ShowResult("追溯查询", final);
                    if (!string.IsNullOrEmpty(code)) ReloadCurrentCard(code);
                    UpdateTodayStats();
                });
            });
        }

        /// <summary>重新读一遍绑定列表（keepSelection=true 时按当前追溯码恢复选中）</summary>
        private void buttonReloadTrace_Click(object sender, EventArgs e)
        {
            LoadTraceList(true);
            UpdateTodayStats();
        }

        /// <summary>左侧列表下方的刷新按钮（与工具条那个做同一件事）</summary>
        private void buttonReloadList_Click(object sender, EventArgs e)
        {
            LoadTraceList(true);
            UpdateTodayStats();
        }

        private void checkBoxMock_CheckedChanged(object sender, EventArgs e)
        {
            _mockChecked = checkBoxMock.Checked;
            UpdateConnLabel();
        }

        private void checkBoxPlc_CheckedChanged(object sender, EventArgs e)
        {
            _plcChecked = checkBoxPlc.Checked;
            _plcPrevBind = false;
            _plcPrevUpload = false;
            _plcPrevQuery = false;
            _plcPrevUnbind = false;
            UpdateConnLabel();
            StartPlcTimerIfNeeded();
        }

        #endregion

        #region 绑定 / 解绑（后台方法）

        /// <summary>
        /// 绑定核心：查重 → 找工作单/产品/焊接记录 → 写 tb_trace_code → 返回结果与记录。
        /// 该方法在后台线程执行，内部不碰任何控件。
        /// </summary>
        private BindOutcome BindCore(string code, string sn, string workOrder, string outerCode,
            string batchNo, int bindType)
        {
            string now = DateTime.Now.ToString(TimeFormat);

            TraceCode existing = null;
            try
            {
                existing = FreeSQLHelper.First<TraceCode>(t => t.TraceCodeValue == code);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("查询追溯码失败：" + ex.Message, LogCategory);
            }

            if (existing != null && existing.Status != TraceStatus.Unbound && !string.IsNullOrEmpty(existing.Sn) &&
                !string.Equals(existing.Sn, sn, StringComparison.OrdinalIgnoreCase))
            {
                TraceResult conflict = TraceResult.Fail(string.Format(
                    "追溯码已被占用：已绑定 SN {0}（{1}，{2}）。如需改绑，请先解绑。",
                    existing.Sn, TraceStatus.ToText(existing.Status), existing.BindTime));
                conflict.Code = "E-DUP";
                conflict.Detail = DescribeRecord(existing);
                return new BindOutcome { Result = conflict, Record = existing };
            }

            // 工单 / 产品（工单找不到不拦，现场常有先绑码后派工）
            WeldTask task = null;
            Product product = null;
            if (!string.IsNullOrEmpty(workOrder))
            {
                try
                {
                    task = FreeSQLHelper.First<WeldTask>(t => t.TaskNo == workOrder);
                    if (task != null && task.ProductId > 0)
                        product = FreeSQLHelper.First<Product>(p => p.Id == task.ProductId);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("查询工单/产品失败：" + ex.Message, LogCategory);
                }
            }

            // 该 SN 最近一条焊接记录（追溯链上的关键节点）
            WeldRecord record = null;
            try
            {
                List<WeldRecord> list = FreeSQLHelper.Top<WeldRecord>(1, r => r.SerialNo == sn, r => r.Id, false);
                if (list != null && list.Count > 0) record = list[0];
            }
            catch (Exception ex)
            {
                LogHelper.Warn("查询焊接记录失败：" + ex.Message, LogCategory);
            }

            TraceCode entity = existing ?? new TraceCode();
            bool isNew = existing == null || existing.Id == 0;

            entity.TraceCodeValue = code;
            entity.Sn = sn;
            entity.OuterCode = string.IsNullOrEmpty(outerCode) ? (entity.OuterCode ?? "") : outerCode;
            entity.WorkOrder = string.IsNullOrEmpty(workOrder) ? (entity.WorkOrder ?? "") : workOrder;
            entity.BatchNo = string.IsNullOrEmpty(batchNo) ? (entity.BatchNo ?? "") : batchNo;

            if (task != null)
            {
                entity.ProductId = task.ProductId;
                entity.StationCode = string.IsNullOrEmpty(entity.StationCode) ? _station : entity.StationCode;
                entity.DeviceCode = string.IsNullOrEmpty(entity.DeviceCode) ? _deviceCode : entity.DeviceCode;
            }
            if (product != null)
            {
                entity.ProductCode = product.ProductCode;
                entity.ProductName = product.ProductName;
            }
            if (record != null)
            {
                entity.WeldRecordId = record.Id;
                entity.WeldRecordNo = record.RecordNo;
            }

            entity.LineCode = string.IsNullOrEmpty(entity.LineCode) ? _line : entity.LineCode;
            entity.BindOperator = OperatorUser;
            entity.BindType = bindType;
            entity.IsMock = MockEnabled;

            if (isNew)
            {
                entity.BindTime = now;
                entity.Status = TraceStatus.Unuploaded;
                entity.UploadCount = 0;
                entity.CreateTime = now;
                entity.UpdateTime = now;
                entity.UploadTime = "";
                entity.LastError = "";
                entity.UnbindTime = "";

                long id = FreeSQLHelper.InsertAndGetId(entity);
                entity.Id = (int)id;
            }
            else
            {
                entity.UpdateTime = now;
                // 解绑后重新绑定：状态回到待上传，把解绑痕迹清掉（历史在流水表里）
                if (entity.Status == TraceStatus.Unbound)
                {
                    entity.Status = TraceStatus.Unuploaded;
                    entity.BindTime = now;
                    entity.UnbindTime = "";
                }
                FreeSQLHelper.Update(entity);
            }

            TraceResult result = TraceResult.Ok(string.Format(
                "{0} {1}\r\nSN：{2}；工单：{3}；产品：{4}\r\n状态：{5}{6}",
                isNew ? "绑定成功" : "绑定已更新",
                code, sn,
                string.IsNullOrEmpty(entity.WorkOrder) ? "（未指定）" : entity.WorkOrder,
                string.IsNullOrEmpty(entity.ProductName) ? "（未匹配到产品）" : entity.ProductName,
                TraceStatus.ToText(entity.Status),
                record == null ? "\r\n提示：该 SN 还没有焊接记录，焊接完成后可再绑定/刷新。" : ""));

            result.Code = "OK";
            result.Detail = DescribeRecord(entity);
            if (record != null)
                result.Detail += "\r\n\r\n" + DescribeWeld(record);

            return new BindOutcome { Result = result, Record = entity };
        }

        /// <summary>解绑核心：只改状态，不删记录</summary>
        private TraceResult UnbindCore(string code)
        {
            string now = DateTime.Now.ToString(TimeFormat);

            TraceCode record = FreeSQLHelper.First<TraceCode>(t => t.TraceCodeValue == code);
            if (record == null)
                return TraceResult.Fail("本地没有这个追溯码的绑定记录。");

            if (record.Status == TraceStatus.Unbound)
            {
                TraceResult already = TraceResult.Ok("该追溯码已经是解绑状态，无需重复解绑。");
                already.Detail = DescribeRecord(record);
                return already;
            }

            record.Status = TraceStatus.Unbound;
            record.UnbindTime = now;
            record.UpdateTime = now;
            FreeSQLHelper.Update(record);

            TraceResult result = TraceResult.Ok("解绑成功：" + code);
            result.Detail = DescribeRecord(record);
            return result;
        }

        #endregion

        #region 上传（后台方法）

        /// <summary>
        /// 上传核心：组装追溯包 →（真实/模拟）发送 → 更新 tb_trace_code 状态。
        /// 在后台线程执行。
        /// </summary>
        private TraceResult UploadCore(TraceCode record)
        {
            string now = DateTime.Now.ToString(TimeFormat);
            string url = _baseUrl + PathUpload;

            // 关联焊接记录摘要（追溯包里最有价值的是焊接结果，不只是码本身）
            WeldRecord weld = null;
            try
            {
                if (record.WeldRecordId > 0)
                    weld = FreeSQLHelper.GetById<WeldRecord>(record.WeldRecordId);
                if (weld == null && !string.IsNullOrEmpty(record.Sn))
                {
                    List<WeldRecord> list = FreeSQLHelper.Top<WeldRecord>(1, r => r.SerialNo == record.Sn, r => r.Id, false);
                    if (list != null && list.Count > 0) weld = list[0];
                }
            }
            catch (Exception ex)
            {
                LogHelper.Warn("上传前查焊接记录失败：" + ex.Message, LogCategory);
            }

            JObject body = new JObject();
            body["traceCode"] = record.TraceCodeValue;
            body["sn"] = record.Sn;
            body["outerCode"] = record.OuterCode ?? "";
            body["workOrder"] = record.WorkOrder ?? "";
            body["productCode"] = record.ProductCode ?? "";
            body["productName"] = record.ProductName ?? "";
            body["batchNo"] = record.BatchNo ?? "";
            body["station"] = string.IsNullOrEmpty(record.StationCode) ? _station : record.StationCode;
            body["line"] = string.IsNullOrEmpty(record.LineCode) ? _line : record.LineCode;
            body["device"] = string.IsNullOrEmpty(record.DeviceCode) ? _deviceCode : record.DeviceCode;
            body["bindTime"] = record.BindTime;
            body["operator"] = record.BindOperator;

            if (weld != null)
            {
                JObject weldNode = new JObject();
                weldNode["recordNo"] = weld.RecordNo;
                weldNode["startTime"] = weld.StartTime;
                weldNode["endTime"] = weld.EndTime;
                weldNode["durationMs"] = weld.DurationMs;
                weldNode["avgCurrent"] = Math.Round(weld.AvgCurrent, 2);
                weldNode["avgVoltage"] = Math.Round(weld.AvgVoltage, 2);
                weldNode["avgWireSpeed"] = Math.Round(weld.AvgWireSpeed, 2);
                weldNode["heatInput"] = Math.Round(weld.HeatInput, 3);
                weldNode["result"] = weld.Result.ToString();
                weldNode["ngCode"] = weld.NgCode ?? "";
                body["weldRecord"] = weldNode;
            }

            string requestText = body.ToString(Formatting.None);

            TraceResult result = SendWithRetry(url, requestText, "POST");
            result.Url = url;
            result.RequestText = requestText;

            record.UploadCount = record.UploadCount + 1;
            record.UploadUrl = url;
            record.UpdateTime = now;
            record.IsMock = result.IsMock;

            if (result.Success)
            {
                record.Status = TraceStatus.Uploaded;
                record.UploadTime = now;
                record.LastError = "";
                result.Message = "上传成功：" + record.TraceCodeValue;
            }
            else
            {
                record.Status = TraceStatus.UploadFailed;
                record.LastError = Cut(result.Message, 480);
                result.Message = "上传失败：" + result.Message;
            }

            try
            {
                FreeSQLHelper.Update(record);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "回写追溯码上传状态失败", LogCategory);
                result.Detail += "\r\n（警告：上传状态回写数据库失败：" + ex.Message + "）";
            }

            result.Detail = DescribeRecord(record);
            return result;
        }

        /// <summary>带重试的发送：先真实 HTTP，本地模拟时直接造应答</summary>
        private TraceResult SendWithRetry(string url, string requestText, string method)
        {
            int retry = _settings == null ? 0 : Math.Max(0, _settings.TraceRetry);
            TraceResult last = null;

            for (int i = 0; i <= retry; i++)
            {
                if (i > 0)
                {
                    LogHelper.Warn("追溯接口第 " + i + " 次重试：" + url, LogCategory);
                    System.Threading.Thread.Sleep(200 * i);
                }

                TraceResult one = MockEnabled
                    ? MockHttp(url, requestText)
                    : SendOnce(url, requestText, method);

                one.Retry = i;
                last = one;

                if (one.Success) return one;
                if (one.HttpStatus == 0) break; // 网络层就发不出去，重试也没意义
            }

            return last ?? TraceResult.Fail("接口未发送");
        }

        /// <summary>真实 HTTP 一次</summary>
        private TraceResult SendOnce(string url, string requestText, string method)
        {
            HttpResult http;
            try
            {
                http = string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase)
                    ? HttpsHelper.GetEx(url, _timeoutSec, _token)
                    : HttpsHelper.PostJsonEx(url, requestText, _timeoutSec, _token);
            }
            catch (Exception ex)
            {
                return new TraceResult
                {
                    Success = false,
                    Code = "EX",
                    Message = "请求异常：" + ex.Message,
                    HttpStatus = 0,
                    ResponseText = ""
                };
            }

            TraceResult result = new TraceResult
            {
                HttpStatus = http.StatusCode,
                ElapsedMs = http.ElapsedMs,
                ResponseText = Cut(http.Body ?? "", 4000)
            };

            bool httpOk = http.StatusCode >= 200 && http.StatusCode < 300;

            if (!http.IsSuccessStatusCode)
            {
                result.Success = false;
                result.Code = http.StatusCode.ToString(CultureInfo.InvariantCulture);
                result.Message = string.IsNullOrEmpty(http.Error)
                    ? "HTTP " + http.StatusCode + "：" + Cut(http.Body ?? "", 200)
                    : http.Error;
                return result;
            }

            // 解析业务码：body 不是 JSON 就当纯文本成功
            string code = null;
            string message = null;
            try
            {
                JObject root = JObject.Parse(http.Body);
                code = GetString(root, "code", "status", "resultCode", "retCode");
                message = GetString(root, "message", "msg", "resultMessage", "desc");
            }
            catch
            {
                // 不是 JSON，按 HTTP 成功处理
            }

            result.Code = code ?? (httpOk ? "HTTP200" : http.StatusCode.ToString(CultureInfo.InvariantCulture));

            if (string.IsNullOrEmpty(code))
            {
                result.Success = httpOk;
                result.Message = httpOk
                    ? (string.IsNullOrEmpty(message) ? "上传成功（非 JSON 应答）" : message)
                    : "HTTP " + http.StatusCode;
            }
            else
            {
                result.Success = IsOkCode(code);
                result.Message = string.IsNullOrEmpty(message)
                    ? (result.Success ? "接口返回成功" : "接口返回失败：" + code)
                    : message;
            }

            return result;
        }

        /// <summary>本地模拟应答：不联网，造一份和真实接口同结构的 JSON</summary>
        private TraceResult MockHttp(string url, string requestText)
        {
            JObject req = null;
            try
            {
                req = JObject.Parse(requestText);
            }
            catch
            {
                // 解析失败也照样给成功应答，模拟只用于联调
            }

            string code = GetString(req, "traceCode") ?? "";
            string sn = GetString(req, "sn") ?? "";

            JObject data = new JObject();
            data["traceCode"] = code;
            data["sn"] = sn;
            data["accepted"] = true;
            data["uploadTime"] = DateTime.Now.ToString(TimeFormat);
            data["serverCode"] = "MOCK";

            JObject root = new JObject();
            root["code"] = "0";
            root["message"] = "OK（本地模拟）";
            root["data"] = data;

            return new TraceResult
            {
                Success = true,
                Code = "0",
                Message = "上传成功（本地模拟）",
                Url = url,
                RequestText = requestText,
                ResponseText = root.ToString(Formatting.Indented),
                HttpStatus = 0,
                ElapsedMs = 0,
                IsMock = true
            };
        }

        #endregion

        #region 追溯查询

        /// <summary>
        /// 查询核心：接口可用就查平台，否则查本地库并整理成可读的追溯链。
        /// 在后台线程执行。
        /// </summary>
        private TraceResult QueryCore(string code, string sn)
        {
            if (!MockEnabled && _baseUrl.Length > 0)
                return QueryRemote(code, sn);

            return QueryLocal(code, sn);
        }

        /// <summary>远程查询</summary>
        private TraceResult QueryRemote(string code, string sn)
        {
            StringBuilder url = new StringBuilder();
            url.Append(_baseUrl).Append(PathQuery);
            url.Append("?traceCode=").Append(Uri.EscapeDataString(code ?? ""));
            url.Append("&sn=").Append(Uri.EscapeDataString(sn ?? ""));
            url.Append("&station=").Append(Uri.EscapeDataString(_station));
            url.Append("&line=").Append(Uri.EscapeDataString(_line));

            TraceResult result = SendWithRetry(url.ToString(), "", "GET");
            result.Url = url.ToString();
            result.RequestText = "";

            if (result.Success)
            {
                result.Message = "查询成功" + (string.IsNullOrEmpty(result.Code) ? "" : "（返回码 " + result.Code + "）");
                result.Detail = "【接口应答】\r\n" + PrettyJson(result.ResponseText);
            }
            else
            {
                result.Message = "查询失败：" + result.Message;
                result.Detail = "【接口应答】\r\n" + PrettyJson(result.ResponseText) +
                                "\r\n\r\n可勾选「本地模拟」改查本地库。";
            }

            return result;
        }

        /// <summary>本地查询：绑定记录 + 该 SN 的焊接记录，拼成一份追溯链</summary>
        private TraceResult QueryLocal(string code, string sn)
        {
            TraceCode record = null;
            try
            {
                if (!string.IsNullOrEmpty(code))
                    record = FreeSQLHelper.First<TraceCode>(t => t.TraceCodeValue == code);
                if (record == null && !string.IsNullOrEmpty(sn))
                    record = FreeSQLHelper.First<TraceCode>(t => t.Sn == sn && t.Status != TraceStatus.Unbound);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("本地追溯查询失败：" + ex.Message, LogCategory);
                return TraceResult.Fail("本地查询失败：" + ex.Message);
            }

            if (record == null)
            {
                TraceResult none = TraceResult.Fail("本地没有匹配的追溯记录（码：" +
                                                    (string.IsNullOrEmpty(code) ? "空" : code) +
                                                    "，SN：" + (string.IsNullOrEmpty(sn) ? "空" : sn) + "）。");
                none.Code = "E-NONE";
                return none;
            }

            List<WeldRecord> welds = new List<WeldRecord>();
            try
            {
                welds = FreeSQLHelper.GetList<WeldRecord>(r => r.SerialNo == record.Sn, r => r.Id, false);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("查询该 SN 焊接记录失败：" + ex.Message, LogCategory);
            }

            StringBuilder detail = new StringBuilder();
            detail.AppendLine(DescribeRecord(record));
            detail.AppendLine();
            detail.AppendLine("【焊接记录】共 " + welds.Count + " 条" + (welds.Count > 5 ? "，下列最近 5 条：" : "："));
            int shown = 0;
            foreach (WeldRecord w in welds)
            {
                if (shown >= 5) break;
                detail.AppendLine("· " + DescribeWeld(w).Replace("\r\n", " "));
                shown++;
            }
            if (welds.Count == 0)
                detail.AppendLine("· 暂无（该 SN 还没有焊接记录）");

            TraceResult result = TraceResult.Ok("本地追溯：找到 1 条绑定，焊接记录 " + welds.Count + " 条。");
            result.Code = "LOCAL";
            result.Detail = detail.ToString();

            // 本地查询也要留一份“查询当时”的快照原文，方便事后对账
            result.ResponseText = record.TraceCodeValue + " | " + record.Sn + " | " +
                                  TraceStatus.ToText(record.Status) + " | 焊接记录 " + welds.Count + " 条";
            return result;
        }

        #endregion

        #region 列表与卡片

        /// <summary>读数据库里的绑定列表（keepSelection=true 按当前码恢复选中）</summary>
        private void LoadTraceList(bool keepSelection)
        {
            string keepCode = keepSelection ? txtTraceCode.Text.Trim() : "";

            Task.Run(() =>
            {
                List<TraceItem> items = new List<TraceItem>();
                try
                {
                    List<TraceCode> list = FreeSQLHelper.Top<TraceCode>(MaxTraceItems,
                        t => t.Status != TraceStatus.Unbound, t => t.Id, false);

                    foreach (TraceCode t in list)
                    {
                        items.Add(new TraceItem
                        {
                            Id = t.Id,
                            TraceCode = t.TraceCodeValue,
                            Sn = t.Sn,
                            WorkOrder = t.WorkOrder,
                            Status = t.Status,
                            UploadCount = t.UploadCount,
                            BindTime = t.BindTime,
                            ProductName = t.ProductName
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取追溯绑定列表失败：" + ex.Message, LogCategory);
                }

                SafeInvoke(() =>
                {
                    _traceItems.Clear();
                    _traceItems.AddRange(items);

                    _suppressTraceSelection = true;
                    listTrace.BeginUpdate();
                    listTrace.Items.Clear();
                    foreach (TraceItem item in _traceItems) listTrace.Items.Add(item);

                    if (!string.IsNullOrEmpty(keepCode))
                    {
                        for (int i = 0; i < _traceItems.Count; i++)
                        {
                            if (string.Equals(_traceItems[i].TraceCode, keepCode, StringComparison.OrdinalIgnoreCase))
                            {
                                listTrace.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                    listTrace.EndUpdate();
                    _suppressTraceSelection = false;

                    labelTraceListTitle.Text = string.Format("最近绑定（最近 {0} 条，点击载入）", _traceItems.Count);
                });
            });
        }

        /// <summary>左侧列表选中：按 Id 回读整行，填卡片与输入框</summary>
        private void listTrace_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressTraceSelection) return;

            int index = listTrace.SelectedIndex;
            if (index < 0 || index >= _traceItems.Count) return;

            int id = _traceItems[index].Id;

            Task.Run(() =>
            {
                TraceCode record = null;
                try
                {
                    record = FreeSQLHelper.GetById<TraceCode>(id);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取追溯码详情失败：" + ex.Message, LogCategory);
                }

                if (record != null) SafeInvoke(() => ApplyRecordToUi(record, true));
            });
        }

        /// <summary>按追溯码重新载入当前卡片（上传 / 查询后刷新状态用）</summary>
        private void ReloadCurrentCard(string code)
        {
            if (string.IsNullOrEmpty(code)) return;

            Task.Run(() =>
            {
                TraceCode record = null;
                try
                {
                    record = FreeSQLHelper.First<TraceCode>(t => t.TraceCodeValue == code);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("刷新当前追溯码失败：" + ex.Message, LogCategory);
                }

                if (record != null) SafeInvoke(() => ApplyRecordToUi(record, false));
            });
        }

        /// <summary>把一条记录填进卡片（fillInputs=true 时同时回填输入框）</summary>
        private void ApplyRecordToUi(TraceCode record, bool fillInputs)
        {
            if (record == null) return;

            _currentTrace = record;

            labelTraceNo.Text = record.TraceCodeValue;
            labelTraceProduct.Text = "产品：" +
                (string.IsNullOrEmpty(record.ProductName) ? "—" : record.ProductName) +
                (string.IsNullOrEmpty(record.ProductCode) ? "" : "（" + record.ProductCode + "）");
            labelTraceOrder.Text = "工单：" + (string.IsNullOrEmpty(record.WorkOrder) ? "—" : record.WorkOrder) +
                                   " / 批次：" + (string.IsNullOrEmpty(record.BatchNo) ? "—" : record.BatchNo);
            labelTraceBind.Text = "绑定：" + record.BindTime + " / " + TraceBindType.ToText(record.BindType) +
                                  " / " + (string.IsNullOrEmpty(record.BindOperator) ? "operator" : record.BindOperator);

            labelTraceStatus.Text = "状态：" + TraceStatus.ToText(record.Status) +
                                    (record.Status == TraceStatus.UploadFailed && !string.IsNullOrEmpty(record.LastError)
                                        ? "（" + Cut(record.LastError, 40) + "）"
                                        : "");
            switch (record.Status)
            {
                case TraceStatus.Uploaded:
                    labelTraceStatus.ForeColor = ColorOk;
                    break;
                case TraceStatus.UploadFailed:
                    labelTraceStatus.ForeColor = ColorDanger;
                    break;
                case TraceStatus.Unbound:
                    labelTraceStatus.ForeColor = ColorFaint;
                    break;
                default:
                    labelTraceStatus.ForeColor = ColorWarn;
                    break;
            }

            labelTraceUpload.Text = "上传：累计 " + record.UploadCount + " 次" +
                                    (string.IsNullOrEmpty(record.UploadTime) ? " / 未成功" : " / 最近成功 " + record.UploadTime);

            labelTraceWeld.Text = "焊接记录：" +
                                  (record.WeldRecordId > 0 ? record.WeldRecordNo : "—") +
                                  (string.IsNullOrEmpty(record.Sn) ? "" : "（SN " + record.Sn + "）");

            labelTraceOuter.Text = "箱码：" + (string.IsNullOrEmpty(record.OuterCode) ? "—" : record.OuterCode) +
                                   (record.IsMock ? "　·　模拟记录" : "");

            if (fillInputs)
            {
                txtTraceCode.Text = record.TraceCodeValue ?? "";
                txtSn.Text = record.Sn ?? "";
                txtWorkOrder.Text = record.WorkOrder ?? "";
                txtOuterCode.Text = record.OuterCode ?? "";
                txtBatch.Text = record.BatchNo ?? "";
            }
        }

        /// <summary>清空卡片（解绑后调）</summary>
        private void ClearCard()
        {
            _currentTrace = null;

            labelTraceNo.Text = "—";
            labelTraceProduct.Text = "产品：—";
            labelTraceOrder.Text = "工单：—";
            labelTraceBind.Text = "绑定：—";
            labelTraceStatus.Text = "状态：—";
            labelTraceStatus.ForeColor = ColorWarn;
            labelTraceUpload.Text = "上传：—";
            labelTraceWeld.Text = "焊接记录：—";
            labelTraceOuter.Text = "箱码：—";
        }

        #endregion

        #region 流水落库与显示

        /// <summary>写一条流水（失败也写），并把最旧的裁掉</summary>
        private void SaveLog(int actionType, TraceResult result, string source, string code, string sn, string workOrder)
        {
            if (result == null) result = TraceResult.Fail("未知结果");

            try
            {
                TraceLog log = new TraceLog
                {
                    ActionType = actionType,
                    TraceCodeValue = Cut(code ?? "", 100),
                    Sn = Cut(sn ?? "", 100),
                    WorkOrder = Cut(workOrder ?? "", 50),
                    IsSuccess = result.Success,
                    ResultCode = Cut(result.Code ?? "", 50),
                    ResultMessage = Cut(result.Message ?? "", 480),
                    RequestUrl = Cut(result.Url ?? "", 200),
                    RequestText = Cut(result.RequestText ?? "", 4000),
                    ResponseText = Cut(result.ResponseText ?? "", 4000),
                    HttpStatus = result.HttpStatus,
                    ElapsedMs = result.ElapsedMs,
                    RetryCount = result.Retry,
                    IsMock = result.IsMock,
                    Source = Cut(source ?? "", 20),
                    OperatorName = OperatorUser,
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                };

                FreeSQLHelper.Insert(log);

                // 只留最近 LogKeepCount 条
                long total = FreeSQLHelper.Count<TraceLog>();
                if (total > LogKeepCount)
                {
                    FreeSQLHelper.Delete<TraceLog>(l => l.Id <= total - LogKeepCount);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写追溯流水失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>读最近 MaxLogItems 条流水</summary>
        private void LoadRecentLogs()
        {
            Task.Run(() =>
            {
                List<LogItem> items = new List<LogItem>();
                try
                {
                    List<TraceLog> list = FreeSQLHelper.Top<TraceLog>(MaxLogItems, null, l => l.Id, false);
                    foreach (TraceLog l in list)
                    {
                        items.Add(new LogItem
                        {
                            Id = l.Id,
                            Action = l.ActionType,
                            TraceCode = l.TraceCodeValue,
                            Sn = l.Sn,
                            Success = l.IsSuccess,
                            Code = l.ResultCode,
                            Message = l.ResultMessage,
                            Time = l.CreateTime,
                            ElapsedMs = l.ElapsedMs,
                            IsMock = l.IsMock,
                            Url = l.RequestUrl,
                            RequestText = l.RequestText,
                            ResponseText = l.ResponseText
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取追溯流水失败：" + ex.Message, LogCategory);
                }

                SafeInvoke(() =>
                {
                    _logs.Clear();
                    _logs.AddRange(items);
                    RebuildLogList();
                });
            });
        }

        /// <summary>重填流水列表（保持最新一条在最上）</summary>
        private void RebuildLogList()
        {
            _suppressLogSelection = true;
            listLog.BeginUpdate();
            listLog.Items.Clear();
            foreach (LogItem item in _logs) listLog.Items.Add(item);
            listLog.EndUpdate();

            if (listLog.Items.Count > 0) listLog.SelectedIndex = 0;
            _suppressLogSelection = false;
        }

        /// <summary>把一条新流水插到列表最上面（不重查数据库，省一次 IO）</summary>
        private void PrependLog(LogItem item)
        {
            if (item == null) return;

            _logs.Insert(0, item);
            while (_logs.Count > MaxLogItems) _logs.RemoveAt(_logs.Count - 1);

            _suppressLogSelection = true;
            listLog.BeginUpdate();
            listLog.Items.Insert(0, item);
            while (listLog.Items.Count > MaxLogItems) listLog.Items.RemoveAt(listLog.Items.Count - 1);
            listLog.SelectedIndex = 0;
            listLog.TopIndex = 0;
            listLog.EndUpdate();
            _suppressLogSelection = false;
        }

        /// <summary>选中一条流水：把动作明细显示到右上（换动作也能回看）</summary>
        private void listLog_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressLogSelection) return;

            int index = listLog.SelectedIndex;
            if (index < 0 || index >= _logs.Count) return;

            LogItem item = _logs[index];
            ShowResult(item.Action == 0 ? "历史流水" : TraceActionType.ToText(item.Action) + "（历史流水）",
                new TraceResult
                {
                    Success = item.Success,
                    Code = item.Code ?? "",
                    Message = item.Message ?? "",
                    Detail = "【请求】" + (string.IsNullOrEmpty(item.Url) ? "（本地动作）" : item.Url) + "\r\n" +
                             "【时间】" + item.Time + "　耗时 " + item.ElapsedMs + " ms\r\n\r\n" +
                             "【请求原文】\r\n" + PrettyJson(item.RequestText) + "\r\n\r\n" +
                             "【应答原文】\r\n" + PrettyJson(item.ResponseText),
                    Url = item.Url ?? "",
                    RequestText = item.RequestText ?? "",
                    ResponseText = item.ResponseText ?? "",
                    ElapsedMs = item.ElapsedMs,
                    IsMock = item.IsMock
                });
        }

        #endregion

        #region PLC 联动（DB107）

        /// <summary>定时器：连接正常才读，读的动作丢后台，避免卡界面</summary>
        private void timerPlc_Tick(object sender, EventArgs e)
        {
            if (!_plcChecked || _plcBusy || _busy) return;
            if (!Visible) return;

            if (!S7PlcHelper.IsConnected())
            {
                SafeInvoke(UpdateConnLabel);
                return;
            }

            _plcBusy = true;
            Task.Run(() =>
            {
                try
                {
                    PollPlcOnce();
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("PLC 追溯轮询异常：" + ex.Message, LogCategory);
                }
                finally
                {
                    _plcBusy = false;
                }
            });
        }

        /// <summary>
        /// 读一次 DB107：请求位做上升沿判断，取到追溯码/SN 就按请求类型执行对应动作，
        /// 结果写回 DBW60/DBW62/DBB64，让 PLC 侧能拿到“成了没有、为什么没成”。
        /// </summary>
        private void PollPlcOnce()
        {
            byte[] buf = S7PlcHelper.ReadDbBytes(_plcDb, 0, PlcReadLength);
            if (buf == null || buf.Length < PlcReadLength)
            {
                SetConnText("PLC 读取失败（" + _plcDb + "）", false);
                return;
            }

            bool bindReq = (buf[0] & 0x01) != 0;
            bool uploadReq = (buf[0] & 0x02) != 0;
            bool queryReq = (buf[0] & 0x04) != 0;
            bool unbindReq = (buf[0] & 0x08) != 0;

            bool bindEdge = bindReq && !_plcPrevBind;
            bool uploadEdge = uploadReq && !_plcPrevUpload;
            bool queryEdge = queryReq && !_plcPrevQuery;
            bool unbindEdge = unbindReq && !_plcPrevUnbind;

            _plcPrevBind = bindReq;
            _plcPrevUpload = uploadReq;
            _plcPrevQuery = queryReq;
            _plcPrevUnbind = unbindReq;

            string code = DecodeS7String(buf, PlcOffsetCode);
            string sn = DecodeS7String(buf, PlcOffsetSn);

            if (bindEdge)
            {
                WritePlcBusy();
                if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(sn))
                {
                    TraceResult bad = TraceResult.Fail("PLC 请求绑定但追溯码或 SN 为空");
                    SaveLog(TraceActionType.Bind, bad, "Plc", code, sn, "");
                    WritePlcResult(false, 0, "码或SN为空");
                    NotifyPlcResult("绑定（PLC）", bad);
                    return;
                }

                BindOutcome outcome = BindCore(code, sn, "", "", "", TraceBindType.Plc);
                SaveLog(TraceActionType.Bind, outcome.Result, "Plc", code, sn, "");
                WritePlcResult(outcome.Result.Success, 0, outcome.Result.Success ? "绑定成功" : "绑定失败");
                if (outcome.Result.Success && outcome.Record != null)
                    SafeInvoke(() => ApplyRecordToUi(outcome.Record, true));
                NotifyPlcResult("绑定（PLC）", outcome.Result);
                return;
            }

            if (uploadEdge)
            {
                WritePlcBusy();
                TraceCode record = null;
                try
                {
                    record = FreeSQLHelper.First<TraceCode>(t => t.TraceCodeValue == code);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("PLC 上传前查绑定记录失败：" + ex.Message, LogCategory);
                }

                TraceResult result = record == null
                    ? TraceResult.Fail("PLC 请求上传，但本地没有该追溯码的绑定记录")
                    : UploadCore(record);

                SaveLog(TraceActionType.Upload, result, "Plc", code, record != null ? record.Sn : sn,
                    record != null ? record.WorkOrder : "");
                WritePlcResult(result.Success, 1, result.Success ? "上传成功" : "上传失败");
                if (record != null) SafeInvoke(() => ReloadCurrentCard(code));
                NotifyPlcResult("上传（PLC）", result);
                return;
            }

            if (queryEdge)
            {
                WritePlcBusy();
                TraceResult result = QueryCore(code, sn);
                SaveLog(TraceActionType.Query, result, "Plc", code, sn, "");
                WritePlcResult(result.Success, 3, result.Success ? "查询完成" : "查询失败");
                NotifyPlcResult("查询（PLC）", result);
                return;
            }

            if (unbindEdge)
            {
                WritePlcBusy();
                TraceResult result = string.IsNullOrEmpty(code)
                    ? TraceResult.Fail("PLC 请求解绑但追溯码为空")
                    : UnbindCore(code);

                SaveLog(TraceActionType.Unbind, result, "Plc", code, sn, "");
                WritePlcResult(result.Success, 0, result.Success ? "解绑成功" : "解绑失败");
                NotifyPlcResult("解绑（PLC）", result);
            }
        }

        /// <summary>把结果回显到界面 + 刷新流水（PLC 触发时用）</summary>
        private void NotifyPlcResult(string actionText, TraceResult result)
        {
            SafeInvoke(() =>
            {
                ShowResult(actionText, result);
                LoadRecentLogs();
                LoadTraceList(true);
                UpdateTodayStats();
            });
        }

        /// <summary>写“处理中”位（bit8）</summary>
        private void WritePlcBusy()
        {
            try
            {
                S7PlcHelper.WriteDbInt16(_plcDb, PlcOffsetStatus, 0x0100);
            }
            catch
            {
                // PLC 侧写失败不影响本地动作
            }
        }

        /// <summary>
        /// 写回结果：DBW60 结果码（1成功/2失败）、DBW62 状态字（对应完成位 + 失败位）、DBB64 提示。
        /// </summary>
        private void WritePlcResult(bool success, int doneBit, string message)
        {
            try
            {
                short resultCode = (short)(success ? 1 : 2);
                S7PlcHelper.WriteDbInt16(_plcDb, PlcOffsetResult, resultCode);

                int status = 1 << doneBit;
                if (!success) status |= 0x8000;
                S7PlcHelper.WriteDbInt16(_plcDb, PlcOffsetStatus, (short)status);

                S7PlcHelper.WriteDbString(_plcDb, PlcOffsetMessage, Cut(message ?? "", 18));
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写 PLC 追溯结果失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>从原始字节里解一条 S7 String（第 0 字节最大长度，第 1 字节实际长度）</summary>
        private static string DecodeS7String(byte[] buf, int offset)
        {
            if (buf == null || buf.Length < offset + 2) return "";

            int maxLen = buf[offset];
            int actLen = buf[offset + 1];

            if (actLen <= 0) return "";
            if (actLen > maxLen) actLen = maxLen;
            if (offset + 2 + actLen > buf.Length) actLen = buf.Length - offset - 2;
            if (actLen <= 0) return "";

            return Encoding.ASCII.GetString(buf, offset + 2, actLen).TrimEnd('\0', ' ');
        }

        #endregion

        #region 界面刷新

        /// <summary>右上结果区：大字 + 动作/返回码/时间 + 提示 + 明细</summary>
        private void ShowResult(string actionText, TraceResult result)
        {
            if (result == null) result = TraceResult.Fail("未知结果");

            labelResultBig.Text = result.Success ? "成功" : "失败";
            labelResultBig.ForeColor = result.Success ? ColorOk : ColorDanger;

            labelResultType.Text = "动作：" + actionText +
                                   (result.IsMock ? "　·　本地模拟" : "") +
                                   (result.Retry > 0 ? "　·　重试 " + result.Retry + " 次" : "");

            labelResultCode.Text = "返回码：" + (string.IsNullOrEmpty(result.Code) ? "—" : result.Code) +
                                   (result.HttpStatus > 0 ? " / HTTP " + result.HttpStatus : "") +
                                   "　耗时 " + result.ElapsedMs + " ms";

            labelResultTime.Text = "时间：" + DateTime.Now.ToString(TimeFormat);

            labelResultMessage.Text = result.Message ?? "";
            labelResultMessage.ForeColor = result.Success ? ColorMuted : ColorDanger;

            string detail = result.Detail;
            if (string.IsNullOrEmpty(detail))
            {
                if (!string.IsNullOrEmpty(result.RequestText) || !string.IsNullOrEmpty(result.ResponseText))
                {
                    detail = "【请求原文】\r\n" + PrettyJson(result.RequestText) +
                             "\r\n\r\n【应答原文】\r\n" + PrettyJson(result.ResponseText);
                }
                else
                {
                    detail = "（本次为本地动作，没有请求报文）";
                }
            }
            txtDetail.Text = detail.Replace("\r\n", "\r\n").Replace("\n", "\r\n").Replace("\r\r", "\r");
        }

        /// <summary>按行绘制左侧绑定列表</summary>
        private void listTrace_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _traceItems.Count) return;

            TraceItem item = _traceItems[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(232, 240, 255) : Color.White))
                e.Graphics.FillRectangle(back, e.Bounds);

            using (Pen line = new Pen(ColorGrid))
                e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle r = e.Bounds;
            using (Font bold = new Font(e.Font, FontStyle.Bold))
            using (SolidBrush text = new SolidBrush(ColorText))
            using (SolidBrush sub = new SolidBrush(ColorMuted))
            using (SolidBrush warn = new SolidBrush(ColorWarn))
            using (SolidBrush ok = new SolidBrush(ColorOk))
            using (SolidBrush danger = new SolidBrush(ColorDanger))
            {
                e.Graphics.DrawString(Cut(item.TraceCode ?? "—", 30), bold, text,
                    new RectangleF(r.Left + 8, r.Top + 2, r.Width - 90, 18));

                string statusText = item.StatusText;
                Brush statusBrush = item.Status == TraceStatus.Uploaded ? ok
                    : (item.Status == TraceStatus.UploadFailed ? danger : warn);
                e.Graphics.DrawString(statusText, SubFont, statusBrush,
                    new RectangleF(r.Right - 76, r.Top + 3, 70, 16));

                string line2 = (string.IsNullOrEmpty(item.Sn) ? "SN —" : "SN " + item.Sn) +
                               " · " + (string.IsNullOrEmpty(item.WorkOrder) ? "无工单" : item.WorkOrder);
                e.Graphics.DrawString(Cut(line2, 40), SubFont, sub,
                    new RectangleF(r.Left + 8, r.Top + 20, r.Width - 16, 16));
            }
        }

        /// <summary>按行绘制右下流水列表</summary>
        private void listLog_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _logs.Count) return;

            LogItem item = _logs[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(232, 240, 255) : Color.White))
                e.Graphics.FillRectangle(back, e.Bounds);

            using (Pen line = new Pen(ColorGrid))
                e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle r = e.Bounds;
            using (Font bold = new Font(e.Font, FontStyle.Bold))
            using (SolidBrush text = new SolidBrush(ColorText))
            using (SolidBrush sub = new SolidBrush(ColorMuted))
            using (SolidBrush ok = new SolidBrush(ColorOk))
            using (SolidBrush danger = new SolidBrush(ColorDanger))
            {
                string head = "[" + TraceActionType.ToText(item.Action) + "] " +
                              (string.IsNullOrEmpty(item.TraceCode) ? (string.IsNullOrEmpty(item.Sn) ? "—" : item.Sn) : item.TraceCode);
                e.Graphics.DrawString(Cut(head, 46), bold, text,
                    new RectangleF(r.Left + 8, r.Top + 2, r.Width - 120, 18));

                string tail = item.Success ? "成功" : "失败";
                if (item.IsMock) tail += "·模拟";
                e.Graphics.DrawString(tail, SubFont, item.Success ? ok : danger,
                    new RectangleF(r.Right - 92, r.Top + 4, 84, 16));

                string line2 = item.Time + " · 返回码 " + (string.IsNullOrEmpty(item.Code) ? "—" : item.Code) +
                               " · " + item.ElapsedMs + " ms · " + Cut(item.Message ?? "", 42);
                e.Graphics.DrawString(Cut(line2, 70), SubFont, sub,
                    new RectangleF(r.Left + 8, r.Top + 21, r.Width - 16, 16));
            }
        }

        /// <summary>连接状态：追溯接口 + PLC 联动</summary>
        private void UpdateConnLabel()
        {
            string trace = _baseUrl.Length == 0 ? "追溯接口 未配置" : (MockEnabled ? "追溯接口 模拟" : "追溯接口 已连接");
            string plc = !_plcChecked ? "PLC 未联动" : (S7PlcHelper.IsConnected() ? "PLC 在线" : "PLC 离线");

            labelConn.Text = "● " + trace + " / " + plc;
            labelConn.ForeColor = (!MockEnabled && _baseUrl.Length > 0) || (_plcChecked && S7PlcHelper.IsConnected())
                ? ColorOk
                : ColorMuted;
        }

        /// <summary>后台线程改连接文案（必须走 UI 线程）</summary>
        private void SetConnText(string text, bool ok)
        {
            SafeInvoke(() =>
            {
                labelConn.Text = "● " + text;
                labelConn.ForeColor = ok ? ColorOk : ColorMuted;
            });
        }

        /// <summary>今日统计（写在流水标题上）</summary>
        private void UpdateTodayStats()
        {
            string day = DateTime.Now.ToString(DayFormat, CultureInfo.InvariantCulture);

            Task.Run(() =>
            {
                long total = 0, ok = 0, bind = 0, upload = 0, mock = 0;
                try
                {
                    total = FreeSQLHelper.Count<TraceLog>(l => l.CreateTime.StartsWith(day));
                    ok = FreeSQLHelper.Count<TraceLog>(l => l.CreateTime.StartsWith(day) && l.IsSuccess);
                    bind = FreeSQLHelper.Count<TraceLog>(l => l.CreateTime.StartsWith(day) && l.ActionType == TraceActionType.Bind);
                    upload = FreeSQLHelper.Count<TraceLog>(l => l.CreateTime.StartsWith(day) && l.ActionType == TraceActionType.Upload && l.IsSuccess);
                    mock = FreeSQLHelper.Count<TraceLog>(l => l.CreateTime.StartsWith(day) && l.IsMock);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("统计今日追溯操作失败：" + ex.Message, LogCategory);
                }

                SafeInvoke(() =>
                {
                    labelLogTitle.Text = string.Format(
                        "操作流水（最近 {0} 条 · 今日 {1} 条：成功 {2} / 失败 {3}，绑定 {4}，上传成功 {5}，模拟 {6}）",
                        MaxLogItems, total, ok, total - ok, bind, upload, mock);
                });
            });
        }

        /// <summary>底部提示：站别/线别/设备/接口</summary>
        private void UpdateHint()
        {
            labelHint.Text = string.Format(
                "站别 {0} / 线别 {1} / 设备 {2}；{3}；{4}",
                _station, _line, _deviceCode,
                _baseUrl.Length == 0 ? "未配置追溯服务地址，默认走本地" : "服务地址 " + _baseUrl,
                _plcChecked ? ("PLC 联动 DB" + _plcDb + "（请求 DT0.0~DT0.3，回写 DW60/DW62/DBB64）") : "PLC 联动已关闭");
        }

        #endregion

        #region 基础工具

        /// <summary>跨线程回 UI（页面销毁则丢弃）</summary>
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
                LogHelper.Warn("刷新 Trace 界面失败：" + ex.Message, LogCategory);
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

            FreeSQLHelper.EnsureTables(typeof(TraceCode), typeof(TraceLog),
                typeof(WeldRecord), typeof(WeldTask), typeof(Product));
        }

        /// <summary>当前设备 Id（未选设备为 0）</summary>
        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;
            return host.CurrentDevice.Id;
        }

        /// <summary>设备编号：优先取当前设备档案</summary>
        private string ResolveDeviceCode()
        {
            MainForm host = FindForm() as MainForm;
            if (host != null && host.CurrentDevice != null && !string.IsNullOrWhiteSpace(host.CurrentDevice.DeviceCode))
                return host.CurrentDevice.DeviceCode.Trim();

            return "TRACE-01";
        }

        /// <summary>是否走本地模拟（勾选、未启用、未配地址，三者任一成立）</summary>
        private bool MockEnabled
        {
            get
            {
                if (_mockChecked) return true;
                if (_settings == null) return true;
                return !_settings.TraceEnabled || _baseUrl.Length == 0;
            }
        }

        /// <summary>绑定前的必填校验（追溯码 + SN）</summary>
        private bool CheckKeyForBind(string code, string sn)
        {
            if (string.IsNullOrEmpty(code))
            {
                Warn("追溯码不能为空。\r\n提示：把光标放在「追溯码」框里扫一下产品上的码即可。");
                txtTraceCode.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(sn))
            {
                Warn("产品 SN 不能为空（追溯链要靠 SN 找到焊接记录）。");
                txtSn.Focus();
                return false;
            }
            if (code.Length > 100 || sn.Length > 100)
            {
                Warn("追溯码或 SN 超过 100 个字符，检查一下扫码枪有没有带进多余内容。");
                return false;
            }
            return true;
        }

        /// <summary>按钮期间置灰（防连点），状态文案写底部提示</summary>
        private void SetBusy(bool busy, string text)
        {
            _busy = busy;

            buttonBind.Enabled = !busy;
            buttonUnbind.Enabled = !busy;
            buttonUpload.Enabled = !busy;
            buttonQuery.Enabled = !busy;
            buttonReloadTrace.Enabled = !busy;
            buttonReloadList.Enabled = !busy;
            checkBoxMock.Enabled = !busy;
            checkBoxPlc.Enabled = !busy;

            if (busy)
                labelHint.Text = "处理中：" + (text ?? "");
            else
                UpdateHint();
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>记录 → 多行可读文本（结果明细、查询结果共用）</summary>
        private static string DescribeRecord(TraceCode t)
        {
            if (t == null) return "（无记录）";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("【追溯码】" + t.TraceCodeValue);
            sb.AppendLine("SN：" + (string.IsNullOrEmpty(t.Sn) ? "—" : t.Sn) +
                          "　箱码：" + (string.IsNullOrEmpty(t.OuterCode) ? "—" : t.OuterCode));
            sb.AppendLine("工单：" + (string.IsNullOrEmpty(t.WorkOrder) ? "—" : t.WorkOrder) +
                          "　批次：" + (string.IsNullOrEmpty(t.BatchNo) ? "—" : t.BatchNo));
            sb.AppendLine("产品：" + (string.IsNullOrEmpty(t.ProductName) ? "—" : t.ProductName) +
                          (string.IsNullOrEmpty(t.ProductCode) ? "" : "（" + t.ProductCode + "）"));
            sb.AppendLine("站别/线别/设备：" + (string.IsNullOrEmpty(t.StationCode) ? "—" : t.StationCode) + " / " +
                          (string.IsNullOrEmpty(t.LineCode) ? "—" : t.LineCode) + " / " +
                          (string.IsNullOrEmpty(t.DeviceCode) ? "—" : t.DeviceCode));
            sb.AppendLine("绑定：" + t.BindTime + "　方式：" + TraceBindType.ToText(t.BindType) +
                          "　操作人：" + (string.IsNullOrEmpty(t.BindOperator) ? "—" : t.BindOperator));
            sb.AppendLine("状态：" + TraceStatus.ToText(t.Status) +
                          "　上传次数：" + t.UploadCount +
                          (string.IsNullOrEmpty(t.UploadTime) ? "" : "　最近成功：" + t.UploadTime));
            if (!string.IsNullOrEmpty(t.UnbindTime)) sb.AppendLine("解绑时间：" + t.UnbindTime);
            if (!string.IsNullOrEmpty(t.LastError)) sb.AppendLine("上次失败原因：" + t.LastError);
            if (t.WeldRecordId > 0)
                sb.AppendLine("焊接记录：" + t.WeldRecordNo + "（Id " + t.WeldRecordId + "）");

            return sb.ToString().TrimEnd();
        }

        /// <summary>焊接记录 → 一行摘要</summary>
        private static string DescribeWeld(WeldRecord w)
        {
            if (w == null) return "（无焊接记录）";

            return string.Format(
                "{0} 起弧 · 结果 {1} · 时长 {2} ms · 电流 {3:F1} A · 电压 {4:F1} V · 热输入 {5:F3} kJ/mm{6}",
                w.StartTime, w.Result, w.DurationMs, w.AvgCurrent, w.AvgVoltage, w.HeatInput,
                string.IsNullOrEmpty(w.NgCode) ? "" : " · NG " + w.NgCode);
        }

        /// <summary>取字符串字段（兼容多种叫法），没有返回 null</summary>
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

        /// <summary>业务码是否算成功</summary>
        private static bool IsOkCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;

            string c = code.Trim().ToUpperInvariant();
            return c == "0" || c == "00" || c == "200" || c == "OK" || c == "SUCCESS" || c == "TRUE" || c == "S";
        }

        /// <summary>JSON 美化；不是 JSON 就原样返回</summary>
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
