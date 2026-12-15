using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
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
     *   顶部工具条：开始采集 / 停止并保存 / 清空 / 刷新历史 + 「自动跟随压紧循环」+ 采集状态 + PLC 状态。
     *   中间：压力曲线画布（Panel 自绘，工程未引用 DataVisualization，和首页 DataChartUC 一样用 GDI+）。
     *     蓝实线 = 本次实时曲线；橙虚线 = 从历史里选中的对比曲线；浅红带 = 设定值 ±10% 合格带。
     *   右侧：实时统计（当前压力大字 + 设定/峰值/均值/最低/点数/超限次数）+ 历史曲线列表。
     *   底部：提示条，显示保存结果、对比结论。
     *
     * 二、PLC 地址约定（新增一块，编号写成常量，改了只改 PressureDb）
     *   DB106 压力采样（只读，一次读 16 字节，TIA 里要设「非优化访问」）：
     *     DBD0  实测焊接压力 Real（MPa）
     *     DBD4  压力设定值 Real（MPa），PLC 侧给，用于画合格带 / 判定超限
     *     DBW8  采样计数 Int（PLC 自增，仅参考，本页用本机时间轴）
     *     DBW10 状态字：0.0 加压中 / 0.1 保压 / 0.2 泄压 / 0.3 超压报警
     *     DBW12 曲线号/工单号 Int（PLC 侧可写工单序号，仅显示）
     *   另读 DB101 前 4 字节（设置页「DB块号.读状态」，默认 101）的 1.4 运行中，用于状态显示。
     *
     * 三、采样与判定
     *   1) Timer(100ms) → Task.Run 读 DB106（_ioLock 串行化，S7.Net 的 Plc 不适合并发）
     *      → BeginInvoke 回 UI 追加一个采样点并重绘画布。
     *   2) 手动「开始采集」：随时可采；「自动跟随压紧循环」：状态字 bit0/bit1 上升沿自动开始，
     *      泄压且连续 500ms 无压紧信号自动结束并保存。
     *   3) 判定：设定值 > 0 时，超出 ±10% 的点计一次超限；超限 0 次 → 合格(1)，否则超限(2)。
     *      设定值为 0（PLC 没给设定）时不做判定，结果仍记合格但备注说明。
     *   4) 保护：最多 6000 点（10 分钟）自动停止保存；连续 3 次读失败视为通讯中断，
     *      自动结束本次曲线并保存（备注写明中断）；点数 < 5 的曲线直接丢弃，不落库。
     *
     * 四、落库（写 tb_pressure_curve + tb_pressure_curve_point，与 tb_weld_record/tb_weld_curve 同结构）
     *   停止时把曲线头（曲线号、起止时间、时长、点数、设定/峰值/均值/最低、超限次数、判定、备注）
     *   用 InsertAndGetId 取主键，再把逐点数据 CurveId 回填后 InsertBatch 批量写。
     *   每次保存后清理：只保留最近 300 条曲线（先删明细再删头）。
     *   操作留痕写 tb_operate_log（module=压力曲线操作）：开始采集 / 停止保存 / 清空 / 删除历史。
     *
     * 五、生命周期
     *   实例由 FormFactory 单例缓存：OnPageLoaded 只做一次（建表、建定时器、载入历史列表）；
     *   OnPageShown 每次进来刷新；页面切走（Parent == null）停表，回来再启动，
     *   避免后台每 100ms 读一次 PLC 拖慢其它页。
     */
    #endregion

    /// <summary>
    /// 压力曲线操作：焊接压力实时曲线采集 + 历史曲线对比查看，
    /// 数据取自 PLC 压力采样块，停止后写入数据库留痕，历史曲线可叠加对比、可删除。
    /// </summary>
    public partial class PressureCurveUC : SubPageBase
    {
        #region 常量

        /// <summary>本地日志分类（Logs\PressureCurve\yyyyMMdd.log）</summary>
        private const string LogCategory = "PressureCurve";

        /// <summary>操作日志里的业务模块名（tb_operate_log.module）</summary>
        private const string ModuleName = "压力曲线操作";

        /// <summary>与项目其它表一致的字符串时间格式</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>压力采样 DB（只读）：见文件头注释</summary>
        private const int PressureDb = 106;

        /// <summary>一次读取的字节数：0~13 用满，留 2 字节余量给 PLC 扩展</summary>
        private const int PressureReadBytes = 16;

        /// <summary>采样周期（ms）：10 Hz，一次压紧循环约 30~80 点</summary>
        private const int SampleIntervalMs = 100;

        /// <summary>单条曲线最多点数（10 分钟），防止异常工况把内存和数据库撑爆</summary>
        private const int MaxSamples = 6000;

        /// <summary>少于这个点数视为无效曲线，直接丢弃</summary>
        private const int MinSamplesToSave = 5;

        /// <summary>历史列表一次取多少条</summary>
        private const int HistoryPageSize = 200;

        /// <summary>库里最多保留多少条曲线（超出按时间从旧到新删）</summary>
        private const int HistoryKeepCount = 300;

        /// <summary>压力合格带：设定值 ±10%</summary>
        private const double ToleranceRatio = 0.10;

        /// <summary>泄压后连续多久无压紧信号判定压紧循环结束（ms）</summary>
        private const int ReleaseConfirmMs = 500;

        /// <summary>连续读失败多少次视为通讯中断（3 次 × 100ms ≈ 0.3s）</summary>
        private const int CommFailLimit = 3;

        /// <summary>操作人标识：工程未启用登录（AppSession 未编入 csproj），统一记 operator</summary>
        private const string OperatorUser = "operator";

        // ---------- DB106 偏移 ----------
        private const int DbPressure = 0;        // DBD0  实测压力 Real
        private const int DbSetPressure = 4;     // DBD4  设定压力 Real
        private const int DbSampleCounter = 8;   // DBW8  采样计数 Int
        private const int DbStateWord = 10;      // DBW10 状态字
        private const int DbCurveNo = 12;        // DBW12 曲线号/工单号 Int

        // ---------- DB106 状态字位 ----------
        private const int BitPressurize = 0;     // 加压中
        private const int BitHold = 1;           // 保压
        private const int BitRelease = 2;        // 泄压
        private const int BitOverLimit = 3;      // 超压报警

        // ---------- DB101 位（运行中） ----------
        private const int BitRunning = 4;

        // ---------- 压力阶段 ----------
        private const int StageUnknown = 0;
        private const int StagePressurize = 1;
        private const int StageHold = 2;
        private const int StageRelease = 3;

        #endregion

        #region 配色与字体（全部静态缓存，避免每帧 new Font 造成 GDI 句柄泄漏）

        private static readonly Color ColorText = Color.FromArgb(48, 49, 51);
        private static readonly Color ColorMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color ColorFaint = Color.FromArgb(150, 154, 160);
        private static readonly Color ColorBorder = Color.FromArgb(214, 218, 224);
        private static readonly Color ColorGrid = Color.FromArgb(236, 238, 241);
        private static readonly Color ColorLive = Color.FromArgb(51, 112, 255);
        private static readonly Color ColorHistory = Color.FromArgb(250, 140, 22);
        private static readonly Color ColorBand = Color.FromArgb(255, 244, 244);
        private static readonly Color ColorBandLine = Color.FromArgb(248, 187, 187);
        private static readonly Color ColorOk = Color.FromArgb(13, 148, 136);
        private static readonly Color ColorDanger = Color.FromArgb(214, 57, 45);
        private static readonly Color ColorWarn = Color.FromArgb(217, 119, 6);

        private static readonly Font AxisFont = new Font("微软雅黑", 8F);
        private static readonly Font LegendFont = new Font("微软雅黑", 8.5F, FontStyle.Regular);
        private static readonly Font LegendBoldFont = new Font("微软雅黑", 8.5F, FontStyle.Bold);
        private static readonly Font EmptyFont = new Font("微软雅黑", 10F);
        private static readonly Font PeakFont = new Font("微软雅黑", 8.5F, FontStyle.Bold);

        #endregion

        #region 内部类型

        /// <summary>一个采样点（实时曲线与历史曲线共用）</summary>
        private sealed class Sample
        {
            /// <summary>相对采集开始的毫秒数</summary>
            public int Ms;
            /// <summary>实测压力 MPa</summary>
            public double Pressure;
            /// <summary>当时设定压力 MPa</summary>
            public double Set;
            /// <summary>压力阶段（1 加压 / 2 保压 / 3 泄压 / 0 未知）</summary>
            public int Stage;
        }

        /// <summary>历史列表项（只放界面展示需要的字段，点开才去查明细）</summary>
        private sealed class HistoryItem
        {
            public int Id;
            public string CurveNo;
            public string StartTime;
            public double MaxPressure;
            public double AvgPressure;
            public double SetPressure;
            public int SampleCount;
            public int OverLimitCount;
            public int Result;

            public bool IsOverLimit { get { return Result == PressureCurveResult.OverLimit; } }
        }

        /// <summary>一次 PLC 读取的结果快照</summary>
        private sealed class PlcSnapshot
        {
            public bool Connected;
            public bool ReadOk;
            public string Error;
            public DateTime Time;
            public double Pressure;
            public double SetPressure;
            public int StateWord;
            public int PlcCurveNo;
            public bool Running;

            public bool Pressurizing { get { return (StateWord & (1 << BitPressurize)) != 0; } }
            public bool Holding { get { return (StateWord & (1 << BitHold)) != 0; } }
            public bool Releasing { get { return (StateWord & (1 << BitRelease)) != 0; } }
            public bool OverLimitBit { get { return (StateWord & (1 << BitOverLimit)) != 0; } }

            /// <summary>加压或保压：用于自动跟随的开始/结束判定</summary>
            public bool Clamping { get { return Pressurizing || Holding; } }

            public int Stage
            {
                get
                {
                    if (Pressurizing) return StagePressurize;
                    if (Holding) return StageHold;
                    if (Releasing) return StageRelease;
                    return StageUnknown;
                }
            }
        }

        /// <summary>落库结果</summary>
        private sealed class SaveResult
        {
            public bool Ok;
            public int CurveId;
            public string CurveNo;
            public string Message;
            public int PointCount;
            public double MaxPressure;
            public double AvgPressure;
            public int OverLimitCount;
        }

        #endregion

        #region 字段

        /// <summary>采集定时器（Dispose 里统一收尾）</summary>
        private System.Windows.Forms.Timer _captureTimer;

        /// <summary>PLC 读写锁：S7.Net 的 Plc 不是线程安全的，本页所有 DB 访问都进这把锁</summary>
        private readonly object _ioLock = new object();

        /// <summary>上一轮读取是否还在跑（防止慢响应时任务堆积）</summary>
        private volatile bool _reading;

        /// <summary>运行时配置（DB 块号等），首次使用时载入</summary>
        private RuntimeSettings _settings;

        /// <summary>本次实时曲线采样点</summary>
        private readonly List<Sample> _livePoints = new List<Sample>(1024);

        /// <summary>本次采集开始时刻</summary>
        private DateTime _liveStart = DateTime.MinValue;

        /// <summary>本次曲线号（保存时写库）</summary>
        private string _liveCurveNo = string.Empty;

        /// <summary>本次采集是否为自动跟随触发</summary>
        private bool _liveAuto;

        /// <summary>采集开始时的设备 Id（页面切设备时曲线仍归属开始的那台设备）</summary>
        private int _liveDeviceId;

        /// <summary>是否正在采集</summary>
        private bool _capturing;

        /// <summary>是否正在保存（保存期间不追加采样）</summary>
        private volatile bool _saving;

        /// <summary>最近一次采样的毫秒数（用于最小间隔判重）</summary>
        private int _lastSampleMs = int.MinValue;

        /// <summary>连续读失败次数</summary>
        private int _readFailCount;

        /// <summary>泄压确认累计毫秒（自动结束用）</summary>
        private int _releaseMs;

        /// <summary>历史对比曲线点</summary>
        private List<Sample> _histPoints;

        /// <summary>历史对比曲线时长（ms）</summary>
        private int _histDuration;

        /// <summary>历史对比曲线号（图例与底部对比文案用）</summary>
        private string _histCurveNo = string.Empty;

        /// <summary>历史列表数据</summary>
        private readonly List<HistoryItem> _historyItems = new List<HistoryItem>();

        /// <summary>历史明细加载中标记（防止连点抖动）</summary>
        private bool _historyLoading;

        /// <summary>当前实测压力（未采集时也显示）</summary>
        private double _currentPressure;

        /// <summary>当前设定压力</summary>
        private double _currentSet;

        /// <summary>离屏缓冲：每次重绘先在位图上画完再整体贴，杜绝闪烁</summary>
        private Bitmap _buffer;

        /// <summary>离屏缓冲尺寸（与画布不一致时重建）</summary>
        private Size _bufferSize = Size.Empty;

        /// <summary>鼠标悬停位置（-1 表示不在画布内）</summary>
        private int _hoverX = -1;

        /// <summary>最近一次绘制的绘图区（鼠标换算坐标用）</summary>
        private Rectangle _plotRect = Rectangle.Empty;

        #endregion

        public PressureCurveUC()
        {
            InitializeComponent();
        }

        #region 生命周期

        /// <summary>首次显示：建表、建定时器、载入历史列表（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取运行配置失败，改用默认 DB 号：" + ex.Message, LogCategory);
            }

            EnsureTables();
            LoadHistory(false);

            _captureTimer = new System.Windows.Forms.Timer();
            _captureTimer.Interval = SampleIntervalMs;
            _captureTimer.Tick += CaptureTimer_Tick;
            _captureTimer.Start();

            UpdatePlcStateLabels(null);
            UpdateStatsLabels();
            labelHint.Text = "提示：DB" + PressureDb + " 组态好后点「开始采集」；勾选自动跟随时，压紧循环开始自动采、泄压后自动存。";
        }

        /// <summary>每次显示：恢复定时器、刷新 PLC 状态与历史列表</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (_captureTimer != null && !_captureTimer.Enabled)
                _captureTimer.Start();

            LoadHistory(false);
            UpdateStatsLabels();
            InvalidateChart();
        }

        /// <summary>
        /// 页面被 FormFactory 移出容器时 Parent 变 null，停表省资源；切回来再启动。
        /// （切页只做 Controls.Clear()，VisibleChanged 不一定触发，必须看 Parent）
        /// </summary>
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (_captureTimer == null) return;

            if (Parent == null)
            {
                _captureTimer.Stop();
                _hoverX = -1;
            }
            else if (IsHandleCreated)
            {
                _captureTimer.Start();
            }
        }

        #endregion

        #region 工具条事件

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (_capturing)
            {
                labelHint.Text = "已经在采集了，先点「停止并保存」再重新开始。";
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                labelHint.Text = "PLC 未连接，无法采集压力：请先在「设置」页连上 PLC。";
                LogHelper.Warn("PLC 未连接，手动开始采集被拒绝", LogCategory);
                return;
            }

            StartCapture(false);
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            StopAndSave("手动停止");
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            if (_capturing)
            {
                DialogResult confirm = MessageBox.Show(this,
                    "正在采集，清空会丢弃本次曲线（不落库）。确定继续？",
                    "清空曲线", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (confirm != DialogResult.OK) return;

                StopCaptureOnly();
                LogHelper.Warn("采集被清空丢弃，曲线号 " + _liveCurveNo, LogCategory);
                WriteOperateLog("清空", "丢弃采集中曲线 " + _liveCurveNo, false, 0);
            }

            _livePoints.Clear();
            _liveStart = DateTime.MinValue;
            _liveCurveNo = string.Empty;
            _lastSampleMs = int.MinValue;
            ClearHistoryOverlay();

            UpdateStatsLabels();
            InvalidateChart();
            labelHint.Text = "已清空实时曲线（历史曲线未删除）。";
        }

        private void buttonRefreshHistory_Click(object sender, EventArgs e)
        {
            LoadHistory(true);
        }

        private void buttonDeleteHistory_Click(object sender, EventArgs e)
        {
            HistoryItem item = GetSelectedHistoryItem();
            if (item == null)
            {
                labelHint.Text = "先在右边历史列表里选中一条曲线再删除。";
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                "删除曲线「" + item.CurveNo + "」及其 " + item.SampleCount + " 个采样点？删除后不可恢复。",
                "删除历史曲线", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (confirm != DialogResult.OK) return;

            int id = item.Id;
            string no = item.CurveNo;

            Task.Run(() =>
            {
                bool ok = false;
                string message;
                try
                {
                    FreeSQLHelper.EnsureTables(typeof(PressureCurve), typeof(PressureCurvePoint));
                    FreeSQLHelper.Delete<PressureCurvePoint>(p => p.CurveId == id);
                    ok = FreeSQLHelper.Delete<PressureCurve>(c => c.Id == id) > 0;
                    message = ok ? "已删除曲线 " + no : "曲线 " + no + " 已不存在";
                }
                catch (Exception ex)
                {
                    message = "删除失败：" + ex.Message;
                    LogHelper.Error(ex, "删除压力曲线 " + no + " 失败", LogCategory);
                }

                WriteOperateLog("删除历史", no, ok, id);
                SafeInvoke(() =>
                {
                    labelHint.Text = message;
                    if (_histCurveNo == no) ClearHistoryOverlay();
                    LoadHistory(false);
                });
            });
        }

        private void checkBoxOverlay_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBoxOverlay.Checked)
            {
                ClearHistoryOverlay();
                InvalidateChart();
                return;
            }

            HistoryItem item = GetSelectedHistoryItem();
            if (item != null) LoadHistoryPoints(item);
        }

        #endregion

        #region 采集控制

        /// <summary>开始一次采集（auto=true 表示由压紧循环自动触发）</summary>
        private void StartCapture(bool auto)
        {
            if (_capturing) return;

            _livePoints.Clear();
            _liveStart = DateTime.Now;
            _liveCurveNo = BuildCurveNo(_liveStart);
            _liveAuto = auto;
            _liveDeviceId = CurrentDeviceId();
            _lastSampleMs = int.MinValue;
            _releaseMs = 0;
            _readFailCount = 0;
            _capturing = true;

            buttonStart.Enabled = false;
            buttonStop.Enabled = true;
            labelCaptureState.ForeColor = ColorOk;
            labelCaptureState.Text = "● 采集中" + (auto ? "（自动）" : "");

            LogHelper.Info("开始压力采集，曲线号 " + _liveCurveNo + (auto ? "，自动跟随压紧循环" : "，手动"), LogCategory);
            WriteOperateLog("开始采集", "曲线号 " + _liveCurveNo + (auto ? "（自动跟随压紧循环）" : "（手动）"), true, 0);

            labelHint.Text = "采集中：曲线号 " + _liveCurveNo + "，按「停止并保存」落库。";
            UpdateStatsLabels();
            InvalidateChart();
        }

        /// <summary>停止采集但保留内存曲线（清空用，不落库）</summary>
        private void StopCaptureOnly()
        {
            _capturing = false;
            buttonStart.Enabled = true;
            buttonStop.Enabled = false;
            labelCaptureState.ForeColor = ColorFaint;
            labelCaptureState.Text = "● 未采集";
        }

        /// <summary>停止采集并异步保存到数据库</summary>
        private void StopAndSave(string reason)
        {
            if (!_capturing) return;

            StopCaptureOnly();

            // 先切一份快照出去，异步保存期间界面还能继续画
            List<Sample> points = _livePoints.ToList();
            string curveNo = _liveCurveNo;
            DateTime start = _liveStart;
            DateTime end = DateTime.Now;
            int deviceId = _liveDeviceId;
            double set = _currentSet;

            _saving = true;
            labelHint.Text = "正在保存曲线 " + curveNo + "（" + points.Count + " 点）…";

            Task.Run(() => SaveCurve(curveNo, start, end, deviceId, set, points, reason))
                .ContinueWith(t =>
                {
                    SaveResult result = t.Result;
                    _saving = false;

                    SafeInvoke(() =>
                    {
                        if (result.Ok)
                        {
                            labelHint.Text = string.Format(
                                "已保存曲线 {0}：{1} 点，峰值 {2:0.00} MPa，均值 {3:0.00} MPa，超限 {4} 次 → {5}。",
                                result.CurveNo, result.PointCount, result.MaxPressure, result.AvgPressure,
                                result.OverLimitCount, result.OverLimitCount == 0 ? "合格" : "超限");
                        }
                        else
                        {
                            labelHint.Text = "曲线保存失败：" + result.Message + "（明细见日志）";
                        }

                        UpdateStatsLabels();
                        LoadHistory(false);
                    });
                });
        }

        /// <summary>
        /// 落库：曲线头 + 明细点。跑在后台线程，绝不碰控件。
        /// </summary>
        private SaveResult SaveCurve(string curveNo, DateTime start, DateTime end, int deviceId,
            double set, List<Sample> points, string reason)
        {
            SaveResult result = new SaveResult();
            result.CurveNo = curveNo;

            try
            {
                if (points == null || points.Count < MinSamplesToSave)
                {
                    result.Message = "采样点只有 " + (points == null ? 0 : points.Count) + " 个（少于 " + MinSamplesToSave + "），已丢弃";
                    LogHelper.Warn("压力曲线 " + curveNo + " 点数过少，未落库：" + result.Message, LogCategory);
                    WriteOperateLog("停止保存", curveNo + "：" + result.Message, false, 0);
                    return result;
                }

                FreeSQLHelper.EnsureTables(typeof(PressureCurve), typeof(PressureCurvePoint));

                // ---------- 统计 ----------
                double max = double.MinValue;
                double min = double.MaxValue;
                double sum = 0;
                int over = 0;

                for (int i = 0; i < points.Count; i++)
                {
                    double p = points[i].Pressure;
                    if (p > max) max = p;
                    if (p < min) min = p;
                    sum += p;
                    if (IsOverLimit(p, set, points[i].Stage)) over++;
                }

                int duration = points[points.Count - 1].Ms;
                PressureCurve head = new PressureCurve();
                head.CurveNo = Cut(curveNo, 40);
                head.DeviceId = deviceId;
                head.RecordId = 0;
                head.StartTime = start.ToString(TimeFormat);
                head.EndTime = end.ToString(TimeFormat);
                head.DurationMs = duration < 0 ? 0 : duration;
                head.SampleCount = points.Count;
                head.SetPressure = Math.Round(set, 3);
                head.MaxPressure = Math.Round(max, 3);
                head.MinPressure = Math.Round(min, 3);
                head.AvgPressure = Math.Round(sum / points.Count, 3);
                head.OverLimitCount = over;
                head.Result = over == 0 ? PressureCurveResult.Ok : PressureCurveResult.OverLimit;
                head.Remark = Cut(BuildRemark(reason, set, over), 200);
                head.CreateTime = DateTime.Now.ToString(TimeFormat);

                long curveId = FreeSQLHelper.InsertAndGetId(head);
                if (curveId <= 0)
                {
                    result.Message = "曲线头未写入（InsertAndGetId 返回 0）";
                    LogHelper.Error("压力曲线头写入失败：" + curveNo, LogCategory);
                    WriteOperateLog("停止保存", curveNo + "：" + result.Message, false, 0);
                    return result;
                }

                List<PressureCurvePoint> details = new List<PressureCurvePoint>(points.Count);
                for (int i = 0; i < points.Count; i++)
                {
                    Sample s = points[i];
                    PressureCurvePoint point = new PressureCurvePoint();
                    point.CurveId = (int)curveId;
                    point.SeqNo = i;
                    point.SampleTime = s.Ms < 0 ? 0 : s.Ms;
                    point.Pressure = Math.Round(s.Pressure, 4);
                    point.SetPressure = Math.Round(s.Set, 3);
                    point.Stage = s.Stage;
                    details.Add(point);
                }

                int rows = FreeSQLHelper.InsertBatch(details);
                result.Ok = rows > 0;
                result.CurveId = (int)curveId;
                result.PointCount = points.Count;
                result.MaxPressure = head.MaxPressure;
                result.AvgPressure = head.AvgPressure;
                result.OverLimitCount = over;

                if (!result.Ok)
                {
                    result.Message = "明细点未写入（InsertBatch 返回 0）";
                    LogHelper.Error("压力曲线明细写入失败：" + curveNo, LogCategory);
                }
                else
                {
                    LogHelper.Info(string.Format("压力曲线已保存：{0}，{1} 点，峰值 {2:0.00}，均值 {3:0.00}，超限 {4} 次，原因 {5}",
                        curveNo, points.Count, head.MaxPressure, head.AvgPressure, over, reason), LogCategory);
                }

                WriteOperateLog("停止保存",
                    string.Format("曲线号 {0}，{1} 点，峰值 {2:0.00} MPa，均值 {3:0.00} MPa，超限 {4} 次（{5}）",
                        curveNo, points.Count, head.MaxPressure, head.AvgPressure, over, reason),
                    result.Ok, (int)curveId);

                CleanupHistory();
                return result;
            }
            catch (Exception ex)
            {
                result.Ok = false;
                result.Message = ex.Message;
                LogHelper.Error(ex, "保存压力曲线 " + curveNo + " 失败", LogCategory);
                WriteOperateLog("停止保存", curveNo + "：" + ex.Message, false, 0);
                return result;
            }
        }

        /// <summary>
        /// 超限判定：只看保压阶段（加压/泄压过程本来就离开合格带，算了会满屏误报）。
        /// stage = 0（PLC 没给阶段）时按保压处理，设定值 <= 0 一律不判。
        /// </summary>
        private static bool IsOverLimit(double pressure, double set, int stage)
        {
            if (set <= 0) return false;
            if (stage == StagePressurize || stage == StageRelease) return false;

            return pressure > set * (1 + ToleranceRatio) || pressure < set * (1 - ToleranceRatio);
        }

        /// <summary>保存备注：把“为什么停”“有没有设定值”写清楚，方便追溯</summary>
        private static string BuildRemark(string reason, double set, int over)
        {
            string remark = "结束原因：" + reason;
            if (set <= 0) remark += "；PLC 未给设定值，未做超限判定";
            else remark += string.Format("；合格带 {0:0.00}~{1:0.00} MPa，超限 {2} 点",
                set * (1 - ToleranceRatio), set * (1 + ToleranceRatio), over);
            return remark;
        }

        /// <summary>清理旧曲线：只留最近 HistoryKeepCount 条（先删明细再删头，避免悬空明细）</summary>
        private static void CleanupHistory()
        {
            try
            {
                List<PressureCurve> all = FreeSQLHelper.GetList<PressureCurve>(null, c => c.Id, false);
                if (all.Count <= HistoryKeepCount) return;

                List<int> removeIds = all.Skip(HistoryKeepCount).Select(c => c.Id).ToList();
                if (removeIds.Count == 0) return;

                FreeSQLHelper.Delete<PressureCurvePoint>(p => removeIds.Contains(p.CurveId));
                FreeSQLHelper.Delete<PressureCurve>(c => removeIds.Contains(c.Id));

                LogHelper.Info("压力曲线清理：删除 " + removeIds.Count + " 条旧曲线", LogCategory);
            }
            catch (Exception ex)
            {
                // 清理失败不影响本次保存结果，记日志即可
                LogHelper.Warn("压力曲线清理失败：" + ex.Message, LogCategory);
            }
        }

        #endregion

        #region 采样定时器与 PLC 读取

        private void CaptureTimer_Tick(object sender, EventArgs e)
        {
            if (_reading || _saving) return;

            _reading = true;
            Task.Run(() =>
            {
                PlcSnapshot snapshot = null;
                string error = null;

                lock (_ioLock)
                {
                    try
                    {
                        snapshot = ReadSnapshot();
                    }
                    catch (Exception ex)
                    {
                        error = ex.Message;
                    }
                }

                bool posted = SafeInvoke(() =>
                {
                    _reading = false;
                    ApplySnapshot(snapshot, error);
                });

                // 页面已经销毁、投递失败时必须复位，否则定时器永久停摆
                if (!posted) _reading = false;
            });
        }

        /// <summary>读一次 DB106（调用方负责加 _ioLock）</summary>
        private PlcSnapshot ReadSnapshot()
        {
            PlcSnapshot snapshot = new PlcSnapshot();
            snapshot.Time = DateTime.Now;
            snapshot.Connected = S7PlcHelper.IsConnected();
            if (!snapshot.Connected) return snapshot;

            byte[] buffer = S7PlcHelper.ReadDbBytes(PressureDb, 0, PressureReadBytes);
            if (buffer == null || buffer.Length < DbCurveNo + 2)
            {
                snapshot.ReadOk = false;
                snapshot.Error = "DB" + PressureDb + " 读取失败";
                return snapshot;
            }

            snapshot.ReadOk = true;
            snapshot.Pressure = ReadReal(buffer, DbPressure);
            snapshot.SetPressure = ReadReal(buffer, DbSetPressure);
            snapshot.StateWord = ReadInt16(buffer, DbStateWord);
            snapshot.PlcCurveNo = ReadInt16(buffer, DbCurveNo);

            // 顺带读 DB101 的「运行中」位，只做状态显示
            try
            {
                RuntimeSettings settings = _settings ?? RuntimeSettings.Load();
                int statusDb = settings == null ? 101 : settings.DbReadStatus;
                byte[] status = S7PlcHelper.ReadDbBytes(statusDb, 0, 4);
                if (status != null && status.Length >= 2)
                    snapshot.Running = (status[1] & (1 << BitRunning)) != 0;
            }
            catch
            {
                // 状态块读不到不影响压力采集，忽略
            }

            return snapshot;
        }

        /// <summary>把一次快照应用到界面（UI 线程）</summary>
        private void ApplySnapshot(PlcSnapshot snapshot, string error)
        {
            if (!string.IsNullOrEmpty(error))
            {
                labelPlcState.ForeColor = ColorDanger;
                labelPlcState.Text = "● PLC：读取异常";
                HandleReadFault("读取异常：" + error);
                return;
            }

            if (snapshot == null || !snapshot.Connected)
            {
                UpdatePlcStateLabels(null);
                HandleReadFault("PLC 未连接");
                return;
            }

            if (!snapshot.ReadOk)
            {
                labelPlcState.ForeColor = ColorWarn;
                labelPlcState.Text = "● PLC：已连接 / DB" + PressureDb + " 不可读";
                HandleReadFault(snapshot.Error);
                return;
            }

            // ---------- 状态正常 ----------
            _readFailCount = 0;
            UpdatePlcStateLabels(snapshot);

            double pressure = SanitizePressure(snapshot.Pressure);
            _currentPressure = pressure;
            _currentSet = SanitizePressure(snapshot.SetPressure);

            labelPressureValue.Text = pressure.ToString("0.00", CultureInfo.InvariantCulture) + " MPa";
            labelPressureValue.ForeColor = pressure > 0 && _currentSet > 0 && pressure > _currentSet * (1 + ToleranceRatio)
                ? ColorDanger
                : ColorLive;

            // ---------- 自动开始 ----------
            if (!_capturing && checkBoxAuto.Checked && snapshot.Clamping)
                StartCapture(true);

            // ---------- 追加采样 ----------
            if (_capturing)
            {
                int ms = (int)Math.Max(0, (snapshot.Time - _liveStart).TotalMilliseconds);

                // 读取偶发快于 100ms（重连后立刻回包）时不重复取点，保证横轴均匀
                if (ms - _lastSampleMs >= SampleIntervalMs / 2)
                {
                    Sample sample = new Sample();
                    sample.Ms = ms;
                    sample.Pressure = pressure;
                    sample.Set = _currentSet;
                    sample.Stage = snapshot.Stage;
                    _livePoints.Add(sample);
                    _lastSampleMs = ms;

                    if (_livePoints.Count >= MaxSamples)
                    {
                        labelHint.Text = "已达单条曲线上限（" + MaxSamples + " 点），自动停止保存。";
                        LogHelper.Warn("压力曲线 " + _liveCurveNo + " 达到点数上限，自动停止", LogCategory);
                        StopAndSave("达到点数上限");
                    }
                }

                labelCaptureState.Text = string.Format("● 采集中{0} · {1:0.0}s / {2} 点",
                    _liveAuto ? "（自动）" : "", ms / 1000.0, _livePoints.Count);
            }

            // ---------- 自动结束（压紧循环结束） ----------
            if (_capturing && _liveAuto)
            {
                if (!snapshot.Clamping && !snapshot.Pressurizing)
                {
                    _releaseMs += SampleIntervalMs;
                    if (_releaseMs >= ReleaseConfirmMs)
                    {
                        StopAndSave("压紧循环结束");
                        _releaseMs = 0;
                    }
                }
                else
                {
                    _releaseMs = 0;
                }
            }

            UpdateStatsLabels();
            InvalidateChart();
        }

        /// <summary>读失败计数与自动收尾：连续失败到阈值就结束当前曲线并保存，避免丢数据</summary>
        private void HandleReadFault(string reason)
        {
            _readFailCount++;

            if (_capturing && _readFailCount >= CommFailLimit)
            {
                LogHelper.Warn("压力采集因通讯中断结束：" + reason, LogCategory);
                StopAndSave("通讯中断（" + reason + "）");
                _readFailCount = 0;
            }
        }

        /// <summary>刷新工具条右侧的 PLC 状态文字</summary>
        private void UpdatePlcStateLabels(PlcSnapshot snapshot)
        {
            if (snapshot == null)
            {
                labelPlcState.ForeColor = ColorFaint;
                labelPlcState.Text = "● PLC：未连接";
                return;
            }

            labelPlcState.ForeColor = ColorOk;
            string runText = snapshot.Running ? "运行中" : "待机";
            string stageText;
            switch (snapshot.Stage)
            {
                case StagePressurize: stageText = "加压"; break;
                case StageHold: stageText = "保压"; break;
                case StageRelease: stageText = "泄压"; break;
                default: stageText = "无压紧信号"; break;
            }

            labelPlcState.Text = "● PLC：" + runText + " / " + stageText;
            if (snapshot.OverLimitBit)
            {
                labelPlcState.ForeColor = ColorDanger;
                labelPlcState.Text += " / 超压";
            }
        }

        #endregion

        #region 历史曲线

        /// <summary>载入历史曲线列表（后台查库，回 UI 填充）</summary>
        private void LoadHistory(bool notify)
        {
            int deviceId = CurrentDeviceId();

            Task.Run(() =>
            {
                List<HistoryItem> items = new List<HistoryItem>();
                string error = null;

                try
                {
                    FreeSQLHelper.EnsureTables(typeof(PressureCurve), typeof(PressureCurvePoint));

                    List<PressureCurve> curves = deviceId > 0
                        ? FreeSQLHelper.Top<PressureCurve>(HistoryPageSize, c => c.DeviceId == deviceId, c => c.Id, false)
                        : FreeSQLHelper.Top<PressureCurve>(HistoryPageSize, null, c => c.Id, false);

                    foreach (PressureCurve c in curves)
                    {
                        HistoryItem item = new HistoryItem();
                        item.Id = c.Id;
                        item.CurveNo = c.CurveNo;
                        item.StartTime = c.StartTime;
                        item.MaxPressure = c.MaxPressure;
                        item.AvgPressure = c.AvgPressure;
                        item.SetPressure = c.SetPressure;
                        item.SampleCount = c.SampleCount;
                        item.OverLimitCount = c.OverLimitCount;
                        item.Result = c.Result;
                        items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    LogHelper.Error(ex, "查询压力历史曲线失败", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _historyItems.Clear();
                    _historyItems.AddRange(items);

                    int keepIndex = listHistory.SelectedIndex;
                    listHistory.BeginUpdate();
                    listHistory.Items.Clear();
                    foreach (HistoryItem item in _historyItems)
                        listHistory.Items.Add(item);
                    listHistory.EndUpdate();

                    if (keepIndex >= 0 && keepIndex < listHistory.Items.Count)
                        listHistory.SelectedIndex = keepIndex;

                    if (error != null)
                    {
                        labelHint.Text = "历史曲线读取失败：" + error + "（先看数据库是否可用）";
                    }
                    else if (notify)
                    {
                        labelHint.Text = "历史曲线已刷新，共 " + items.Count + " 条（最多保留 " + HistoryKeepCount + " 条）。";
                    }
                });
            });
        }

        /// <summary>加载选中曲线的明细点，作为对比曲线</summary>
        private void LoadHistoryPoints(HistoryItem item)
        {
            if (item == null || _historyLoading) return;

            _historyLoading = true;
            int curveId = item.Id;
            string curveNo = item.CurveNo;

            Task.Run(() =>
            {
                List<Sample> samples = new List<Sample>();
                string error = null;

                try
                {
                    List<PressureCurvePoint> points = FreeSQLHelper.GetList<PressureCurvePoint>(
                        p => p.CurveId == curveId, p => p.SeqNo, true);

                    foreach (PressureCurvePoint p in points)
                    {
                        Sample s = new Sample();
                        s.Ms = p.SampleTime;
                        s.Pressure = p.Pressure;
                        s.Set = p.SetPressure;
                        s.Stage = p.Stage;
                        samples.Add(s);
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    LogHelper.Error(ex, "读取压力曲线明细失败（" + curveNo + "）", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _historyLoading = false;

                    if (error != null)
                    {
                        labelHint.Text = "对比曲线加载失败：" + error;
                        return;
                    }

                    if (samples.Count == 0)
                    {
                        labelHint.Text = "曲线 " + curveNo + " 没有明细点（可能已被清理），无法对比。";
                        ClearHistoryOverlay();
                        return;
                    }

                    _histPoints = samples;
                    _histDuration = samples[samples.Count - 1].Ms;
                    _histCurveNo = curveNo;

                    labelChartTitle.Text = "压力曲线（蓝色＝实时，橙色虚线＝" + curveNo + "）";
                    labelHint.Text = string.Format(
                        "已加载对比曲线 {0}：{1} 点，时长 {2:0.0} 秒；橙虚线按采样进度与实时曲线对齐。",
                        curveNo, samples.Count, _histDuration / 1000.0);

                    UpdateStatsLabels();
                    InvalidateChart();
                });
            });
        }

        /// <summary>清掉对比曲线</summary>
        private void ClearHistoryOverlay()
        {
            if (_histPoints == null && _histCurveNo.Length == 0) return;

            _histPoints = null;
            _histDuration = 0;
            _histCurveNo = string.Empty;
            labelChartTitle.Text = "压力曲线（蓝色＝实时，橙色虚线＝历史对比）";
        }

        private HistoryItem GetSelectedHistoryItem()
        {
            int index = listHistory.SelectedIndex;
            if (index < 0 || index >= _historyItems.Count) return null;
            return _historyItems[index];
        }

        private void listHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!checkBoxOverlay.Checked) return;

            HistoryItem item = GetSelectedHistoryItem();
            if (item != null) LoadHistoryPoints(item);
        }

        /// <summary>历史列表自绘：两行（曲线号 + 峰值/点数/时间），超限标红</summary>
        private void listHistory_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= _historyItems.Count) return;

            HistoryItem item = _historyItems[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color back = selected ? Color.FromArgb(232, 240, 255) : Color.White;
            using (SolidBrush brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, e.Bounds);

            Color noColor = item.IsOverLimit ? ColorDanger : ColorText;
            using (SolidBrush brush = new SolidBrush(noColor))
                e.Graphics.DrawString(item.CurveNo, e.Font, brush, e.Bounds.Left + 8, e.Bounds.Top + 4);

            string sub = string.Format("{0} 峰值{1:0.00} · {2}点 · {3}",
                item.IsOverLimit ? "超限" : "合格",
                item.MaxPressure,
                item.SampleCount,
                ShortTime(item.StartTime));

            using (SolidBrush brush = new SolidBrush(item.IsOverLimit ? ColorWarn : ColorMuted))
                e.Graphics.DrawString(sub, AxisFont, brush, e.Bounds.Left + 8, e.Bounds.Top + 18);

            using (Pen pen = new Pen(ColorGrid))
                e.Graphics.DrawLine(pen, e.Bounds.Left + 4, e.Bounds.Bottom - 1, e.Bounds.Right - 4, e.Bounds.Bottom - 1);
        }

        #endregion

        #region 画布绘制（GDI+ 自绘）

        private void InvalidateChart()
        {
            if (panelCanvas == null || panelCanvas.IsDisposed) return;
            panelCanvas.Invalidate();
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            Size size = panelCanvas.ClientSize;
            if (size.Width < 40 || size.Height < 40) return;

            // 离屏缓冲：先全部画在位图上，再一次性贴到画布，避免 10Hz 重绘闪烁
            if (_buffer == null || _bufferSize != size)
            {
                if (_buffer != null) _buffer.Dispose();
                _buffer = new Bitmap(size.Width, size.Height);
                _bufferSize = size;
            }

            using (Graphics g = Graphics.FromImage(_buffer))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                DrawChart(g, size);
            }

            e.Graphics.DrawImageUnscaled(_buffer, 0, 0);
        }

        /// <summary>画网格 / 合格带 / 两条曲线 / 图例 / 悬停标注</summary>
        private void DrawChart(Graphics g, Size size)
        {
            g.Clear(Color.White);

            // 绘图区：左边留 Y 轴刻度，底部留 X 轴标签，其余全给曲线
            int left = 56;
            int top = 34;
            int right = size.Width - 16;
            int bottom = size.Height - 30;

            if (right - left < 60 || bottom - top < 60) return;

            Rectangle plot = new Rectangle(left, top, right - left, bottom - top);
            _plotRect = plot;

            List<Sample> live = _livePoints;
            List<Sample> hist = checkBoxOverlay.Checked ? _histPoints : null;

            // ---------- Y 轴量程 ----------
            double maxValue = _currentSet > 0 ? _currentSet * 1.2 : 1.0;
            double setForBand = 0;

            for (int i = 0; i < live.Count; i++)
            {
                if (live[i].Pressure > maxValue) maxValue = live[i].Pressure;
            }
            if (hist != null)
            {
                for (int i = 0; i < hist.Count; i++)
                {
                    if (hist[i].Pressure > maxValue) maxValue = hist[i].Pressure;
                    if (hist[i].Set > setForBand) setForBand = hist[i].Set;
                }
            }
            if (_currentSet > setForBand) setForBand = _currentSet;
            if (setForBand > 0 && setForBand * 1.2 > maxValue) maxValue = setForBand * 1.2;

            maxValue = NiceCeil(maxValue * 1.1);

            using (Pen gridPen = new Pen(ColorGrid))
            using (Pen borderPen = new Pen(ColorBorder))
            using (SolidBrush axisBrush = new SolidBrush(ColorMuted))
            {
                // ---------- 合格带（设定值 ±10%） ----------
                if (setForBand > 0)
                {
                    double upper = setForBand * (1 + ToleranceRatio);
                    double lower = setForBand * (1 - ToleranceRatio);
                    float yTop = ValueToY(upper, plot, maxValue);
                    float yBottom = ValueToY(lower, plot, maxValue);

                    using (SolidBrush bandBrush = new SolidBrush(ColorBand))
                        g.FillRectangle(bandBrush, plot.Left, yTop, plot.Width, Math.Max(1, yBottom - yTop));

                    using (Pen bandPen = new Pen(ColorBandLine) { DashStyle = DashStyle.Dot })
                    {
                        g.DrawLine(bandPen, plot.Left, yTop, plot.Right, yTop);
                        g.DrawLine(bandPen, plot.Left, yBottom, plot.Right, yBottom);
                    }
                }

                // ---------- Y 网格 + 刻度（0 / 25% / 50% / 75% / 100%） ----------
                for (int i = 0; i <= 4; i++)
                {
                    int y = plot.Bottom - plot.Height * i / 4;
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                    string label = (maxValue * i / 4).ToString("0.00", CultureInfo.InvariantCulture);
                    SizeF textSize = g.MeasureString(label, AxisFont);
                    g.DrawString(label, AxisFont, axisBrush, plot.Left - textSize.Width - 6, y - textSize.Height / 2);
                }

                // ---------- X 网格（按采样进度 0~100%） ----------
                for (int i = 0; i <= 4; i++)
                {
                    int x = plot.Left + plot.Width * i / 4;
                    g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);

                    string label = (i * 25) + "%";
                    SizeF textSize = g.MeasureString(label, AxisFont);
                    float drawX = x - textSize.Width / 2;
                    drawX = Math.Max(0, Math.Min(drawX, size.Width - textSize.Width));
                    g.DrawString(label, AxisFont, axisBrush, drawX, plot.Bottom + 6);
                }

                g.DrawRectangle(borderPen, plot);
            }

            bool hasLive = live.Count >= 2;
            bool hasHist = hist != null && hist.Count >= 2;

            // ---------- 历史曲线（橙色虚线，先画，避免压住实时曲线） ----------
            if (hasHist)
            {
                PointF[] pts = BuildPolyline(hist, _histDuration, plot, maxValue);
                if (pts.Length >= 2)
                {
                    using (Pen pen = new Pen(ColorHistory, 1.6f) { DashStyle = DashStyle.Dash })
                        g.DrawLines(pen, pts);

                    using (SolidBrush brush = new SolidBrush(ColorHistory))
                        g.FillEllipse(brush, pts[pts.Length - 1].X - 2.5f, pts[pts.Length - 1].Y - 2.5f, 5, 5);
                }
            }

            // ---------- 实时曲线（蓝色实线 + 峰值标记） ----------
            double liveMax = 0;
            int liveMaxIndex = -1;

            if (hasLive)
            {
                int duration = live[live.Count - 1].Ms;
                PointF[] pts = BuildPolyline(live, duration, plot, maxValue);
                if (pts.Length >= 2)
                {
                    using (Pen pen = new Pen(ColorLive, 2f) { LineJoin = LineJoin.Round })
                        g.DrawLines(pen, pts);

                    using (SolidBrush brush = new SolidBrush(ColorLive))
                        g.FillEllipse(brush, pts[pts.Length - 1].X - 3.5f, pts[pts.Length - 1].Y - 3.5f, 7, 7);
                }

                for (int i = 0; i < live.Count; i++)
                {
                    if (live[i].Pressure > liveMax)
                    {
                        liveMax = live[i].Pressure;
                        liveMaxIndex = i;
                    }
                }

                if (liveMaxIndex >= 0)
                {
                    float px = TimeToX(live[liveMaxIndex].Ms, duration, plot);
                    float py = ValueToY(liveMax, plot, maxValue);

                    using (SolidBrush brush = new SolidBrush(ColorDanger))
                        g.FillEllipse(brush, px - 3f, py - 3f, 6, 6);

                    string peakText = "峰值 " + liveMax.ToString("0.00", CultureInfo.InvariantCulture);
                    SizeF textSize = g.MeasureString(peakText, PeakFont);
                    float textX = Math.Min(px + 6, plot.Right - textSize.Width - 2);
                    float textY = Math.Max(plot.Top + 2, py - textSize.Height - 4);

                    using (SolidBrush brush = new SolidBrush(ColorDanger))
                        g.DrawString(peakText, PeakFont, brush, textX, textY);
                }
            }

            // ---------- 图例 ----------
            float legendY = plot.Top + 6;
            using (SolidBrush brush = new SolidBrush(ColorLive))
            using (Pen livePen = new Pen(ColorLive, 2f))
            {
                g.DrawLine(livePen, plot.Left + 8, legendY + 6, plot.Left + 30, legendY + 6);
                string text = "实时 " + live.Count + " 点" + (_capturing ? "（采集中）" : "");
                g.DrawString(text, LegendBoldFont, brush, plot.Left + 34, legendY - 4);
            }

            if (hasHist)
            {
                using (Pen pen = new Pen(ColorHistory, 1.6f) { DashStyle = DashStyle.Dash })
                    g.DrawLine(pen, plot.Left + 150, legendY + 6, plot.Left + 172, legendY + 6);

                using (SolidBrush brush = new SolidBrush(ColorHistory))
                    g.DrawString("历史 " + _histCurveNo, LegendFont, brush, plot.Left + 176, legendY - 4);
            }

            // ---------- 空状态提示 ----------
            if (!hasLive && !hasHist)
            {
                string tip = "暂无压力数据：点「开始采集」，或等压紧循环自动开始";
                SizeF tipSize = g.MeasureString(tip, EmptyFont);
                using (SolidBrush brush = new SolidBrush(ColorFaint))
                    g.DrawString(tip, EmptyFont, brush,
                        plot.Left + (plot.Width - tipSize.Width) / 2,
                        plot.Top + (plot.Height - tipSize.Height) / 2);
            }

            // ---------- 鼠标悬停竖线与数值 ----------
            if (_hoverX >= plot.Left && _hoverX <= plot.Right && hasLive)
            {
                int duration = live[live.Count - 1].Ms;
                if (duration > 0)
                {
                    double ratio = (double)(_hoverX - plot.Left) / plot.Width;
                    int targetMs = (int)(ratio * duration);

                    int nearest = 0;
                    int minDelta = int.MaxValue;
                    for (int i = 0; i < live.Count; i++)
                    {
                        int delta = Math.Abs(live[i].Ms - targetMs);
                        if (delta < minDelta)
                        {
                            minDelta = delta;
                            nearest = i;
                        }
                    }

                    Sample s = live[nearest];
                    float px = TimeToX(s.Ms, duration, plot);
                    float py = ValueToY(s.Pressure, plot, maxValue);

                    using (Pen pen = new Pen(Color.FromArgb(170, 176, 186)) { DashStyle = DashStyle.Dot })
                        g.DrawLine(pen, px, plot.Top, px, plot.Bottom);

                    using (SolidBrush brush = new SolidBrush(ColorLive))
                        g.FillEllipse(brush, px - 3.5f, py - 3.5f, 7, 7);

                    string hoverText = string.Format("{0:0.0}s  {1:0.00} MPa", s.Ms / 1000.0, s.Pressure);
                    SizeF textSize = g.MeasureString(hoverText, PeakFont);

                    float boxX = Math.Min(px + 8, plot.Right - textSize.Width - 12);
                    float boxY = Math.Max(plot.Top + 22, py - textSize.Height - 14);

                    using (SolidBrush back = new SolidBrush(Color.FromArgb(248, 249, 251)))
                    using (Pen border = new Pen(ColorBorder))
                    {
                        g.FillRectangle(back, boxX, boxY, textSize.Width + 10, textSize.Height + 6);
                        g.DrawRectangle(border, boxX, boxY, textSize.Width + 10, textSize.Height + 6);
                    }

                    using (SolidBrush brush = new SolidBrush(ColorText))
                        g.DrawString(hoverText, PeakFont, brush, boxX + 5, boxY + 3);
                }
            }
        }

        /// <summary>把采样点换算成屏幕折线</summary>
        private static PointF[] BuildPolyline(List<Sample> samples, int duration, Rectangle plot, double maxValue)
        {
            if (samples == null || samples.Count == 0) return new PointF[0];

            PointF[] points = new PointF[samples.Count];
            for (int i = 0; i < samples.Count; i++)
            {
                points[i].X = TimeToX(samples[i].Ms, duration, plot);
                points[i].Y = ValueToY(samples[i].Pressure, plot, maxValue);
            }
            return points;
        }

        private static float TimeToX(int ms, int duration, Rectangle plot)
        {
            if (duration <= 0) return plot.Left;
            float ratio = ms / (float)duration;
            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;
            return plot.Left + plot.Width * ratio;
        }

        private static float ValueToY(double value, Rectangle plot, double maxValue)
        {
            if (maxValue <= 0) return plot.Bottom;
            float ratio = (float)(value / maxValue);
            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;
            return plot.Bottom - plot.Height * ratio;
        }

        /// <summary>把量程取整到好看的刻度（1/1.2/1.5/2/2.5/3/4/5/6/8/10 系列），别让 3.4 顶到 5.0</summary>
        private static double NiceCeil(double value)
        {
            if (value <= 0.2) return 0.2;

            double unit = Math.Pow(10, Math.Floor(Math.Log10(value)));
            double normalized = value / unit;

            double[] steps = { 1, 1.2, 1.5, 2, 2.5, 3, 3.5, 4, 5, 6, 8, 10 };
            for (int i = 0; i < steps.Length; i++)
            {
                if (normalized <= steps[i] + 1e-9) return Math.Round(steps[i] * unit, 6);
            }
            return Math.Round(10 * unit, 6);
        }

        private void panelCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_plotRect.Contains(e.X, e.Y))
            {
                if (_hoverX != -1)
                {
                    _hoverX = -1;
                    InvalidateChart();
                }
                return;
            }

            _hoverX = e.X;
            InvalidateChart();
        }

        private void panelCanvas_MouseLeave(object sender, EventArgs e)
        {
            if (_hoverX == -1) return;
            _hoverX = -1;
            InvalidateChart();
        }

        #endregion

        #region 统计与界面数字

        /// <summary>刷新右侧统计与采集状态（只在 UI 线程调用）</summary>
        private void UpdateStatsLabels()
        {
            List<Sample> live = _livePoints;

            labelSetValue.Text = _currentSet > 0
                ? _currentSet.ToString("0.00", CultureInfo.InvariantCulture) + " MPa"
                : "—";

            labelCountValue.Text = live.Count.ToString(CultureInfo.InvariantCulture);

            if (live.Count == 0)
            {
                labelMaxValue.Text = "—";
                labelAvgValue.Text = "—";
                labelMinValue.Text = "—";
                labelOverValue.Text = "0";
                labelSetValue.Text = _currentSet > 0
                    ? _currentSet.ToString("0.00", CultureInfo.InvariantCulture) + " MPa"
                    : "—";
            }
            else
            {
                double max = double.MinValue;
                double min = double.MaxValue;
                double sum = 0;
                int over = 0;

                for (int i = 0; i < live.Count; i++)
                {
                    double p = live[i].Pressure;
                    if (p > max) max = p;
                    if (p < min) min = p;
                    sum += p;
                    if (IsOverLimit(p, _currentSet, live[i].Stage)) over++;
                }

                double avg = sum / live.Count;
                labelMaxValue.Text = max.ToString("0.00", CultureInfo.InvariantCulture) + " MPa";
                labelAvgValue.Text = avg.ToString("0.00", CultureInfo.InvariantCulture) + " MPa";
                labelMinValue.Text = min.ToString("0.00", CultureInfo.InvariantCulture) + " MPa";
                labelOverValue.Text = over.ToString(CultureInfo.InvariantCulture);
                labelOverValue.ForeColor = over > 0 ? ColorDanger : ColorWarn;

                // 峰值只有真超限才标红，正常保压时用正文色，免得和报警混淆
                labelMaxValue.ForeColor = (_currentSet > 0 && max > _currentSet * (1 + ToleranceRatio))
                    ? ColorDanger
                    : ColorText;
            }

            if (!_capturing)
            {
                labelCaptureState.Text = "● 未采集";
                labelCaptureState.ForeColor = ColorFaint;
            }

            RefreshCompareHint();
        }

        /// <summary>底部对比文案：历史曲线在场时算峰值差，帮助判断这一枪压得够不够</summary>
        private void RefreshCompareHint()
        {
            if (_histPoints == null || _histPoints.Count == 0) return;
            if (_livePoints.Count == 0) return;

            double liveMax = 0;
            double liveSum = 0;
            for (int i = 0; i < _livePoints.Count; i++)
            {
                if (_livePoints[i].Pressure > liveMax) liveMax = _livePoints[i].Pressure;
                liveSum += _livePoints[i].Pressure;
            }
            double liveAvg = liveSum / _livePoints.Count;

            double histMax = 0;
            double histSum = 0;
            for (int i = 0; i < _histPoints.Count; i++)
            {
                if (_histPoints[i].Pressure > histMax) histMax = _histPoints[i].Pressure;
                histSum += _histPoints[i].Pressure;
            }
            double histAvg = histSum / _histPoints.Count;

            string diffText;
            if (histMax > 0.0001)
            {
                double diff = (liveMax - histMax) / histMax * 100;
                diffText = string.Format("{0}{1:0.0}%", diff >= 0 ? "+" : "", diff);
            }
            else
            {
                diffText = "—";
            }

            labelHint.Text = string.Format(
                "对比 {0}：实时峰值 {1:0.00} / 历史 {2:0.00} MPa（{3}），实时均值 {4:0.00} / 历史 {5:0.00} MPa。",
                _histCurveNo, liveMax, histMax, diffText, liveAvg, histAvg);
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
                LogHelper.Warn("刷新压力曲线界面失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>建表：曲线头 + 明细（已存在不会重复建；数据库没初始化时按运行配置补一次）</summary>
        private void EnsureTables()
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized)
                {
                    RuntimeSettings settings = _settings ?? RuntimeSettings.Load();
                    FreeSQLHelper.Init(settings.BuildDbConnectionString(), FreeSql.DataType.Sqlite,
                        settings.DbAutoSync, null);
                }

                FreeSQLHelper.EnsureTables(typeof(PressureCurve), typeof(PressureCurvePoint));
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "压力曲线相关表初始化失败", LogCategory);
                labelHint.Text = "数据库表初始化失败：" + ex.Message;
            }
        }

        /// <summary>写一条操作日志（失败只记本地日志，绝不打断业务流程）</summary>
        private void WriteOperateLog(string action, string content, bool result, int targetId)
        {
            try
            {
                FreeSQLHelper.EnsureTable(typeof(OperateLog));

                OperateLog log = new OperateLog();
                log.UserId = 0;
                log.UserName = OperatorUser;
                log.Module = ModuleName;
                log.Action = Cut(action, 50);
                log.Content = Cut(content, 500);
                log.TargetId = targetId;
                log.Result = result;
                log.IpAddress = string.Empty;
                log.CreateTime = DateTime.Now.ToString(TimeFormat);
                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写压力曲线操作日志失败（" + action + "）：" + ex.Message, LogCategory);
            }
        }

        /// <summary>曲线号：P + 开始时间（到秒），同秒重复时补序号，保证列表里不重名</summary>
        private string BuildCurveNo(DateTime time)
        {
            string baseNo = "P" + time.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

            // 同秒重复（连续两次开始采集）时加 -1、-2 后缀
            string candidate = baseNo;
            int suffix = 0;
            while (_historyItems.Exists(i => i.CurveNo == candidate) && suffix < 100)
            {
                suffix++;
                candidate = baseNo + "-" + suffix;
            }
            return candidate;
        }

        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;
            return host.CurrentDevice.Id;
        }

        /// <summary>压力值清洗：NaN / Infinity / 明显跳变的负值都按 0 处理</summary>
        private static double SanitizePressure(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return 0;
            if (value < -5 || value > 200) return 0;
            return value;
        }

        /// <summary>大端 Real（西门子 DBD 的字节序）→ double</summary>
        private static double ReadReal(byte[] buffer, int offset)
        {
            if (buffer == null || offset < 0 || offset + 4 > buffer.Length) return 0;

            byte[] tmp = new byte[4];
            tmp[0] = buffer[offset + 3];
            tmp[1] = buffer[offset + 2];
            tmp[2] = buffer[offset + 1];
            tmp[3] = buffer[offset];

            float value = BitConverter.ToSingle(tmp, 0);
            if (float.IsNaN(value) || float.IsInfinity(value)) return 0;
            return value;
        }

        /// <summary>大端 Int16（DBW）→ int</summary>
        private static int ReadInt16(byte[] buffer, int offset)
        {
            if (buffer == null || offset < 0 || offset + 2 > buffer.Length) return 0;
            return (short)((buffer[offset] << 8) | buffer[offset + 1]);
        }

        private static string Cut(string value, int max)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= max ? value : value.Substring(0, max);
        }

        /// <summary>列表里只显示「MM-dd HH:mm:ss」，省地方</summary>
        private static string ShortTime(string text)
        {
            if (string.IsNullOrEmpty(text)) return "—";
            DateTime time;
            if (DateTime.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out time))
                return time.ToString("MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return text;
        }

        #endregion
    }
}

