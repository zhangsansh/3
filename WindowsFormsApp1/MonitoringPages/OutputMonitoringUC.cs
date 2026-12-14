using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using Newtonsoft.Json.Linq;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.MonitoringPages
{
    #region 使用说明（本页做什么、怎么用、怎么改）
    /*
     * 一、页面形态
     *   不用表格：每一个 PLC 输出点位 / 执行机构 = 一张卡片。
     *   卡片上有：点位名称（标签）、实时值（标签）、状态灯（● 标签）、状态文字（标签）、
     *            地址与部件（标签）、右上角"监控中 / 已暂停"按钮。
     *   默认全部监控；点某张卡片的按钮 → 该路停止采集（卡片变灰、值显示 —）；
     *   再点一次 → 恢复监控。顶部还有"全部监控 / 全部暂停"批量开关。
     *
     * 二、颜色口径（可通过 GreenMeansNormal 常量整体翻转）
     *   绿 = 正常：输出位正在动作 / 设定值已下发 / 故障灯没亮 / 模拟量在范围内
     *   红 = 异常：故障灯或故障位亮起 / 输出读失败 / 模拟量越限
     *   灰 = 未动作或已暂停：输出位 OFF、设定值还是 0、非 DB 区点位、用户手动暂停
     *
     * 三、数据链路
     *   1) 点位：tb_plc_point（Entity.PlcPoint），一卡一点，含地址 / 类型 / 分组 / 换算系数；
     *      只显示"输出类"分组（写控制 / 输出 / 控制 / 执行机构），
     *      状态位、实测值、产量计数、部件寿命、工艺参数这些读类点位留给「输出监控」和数据页。
     *   2) 实时值：S7PlcHelper 读 DB 块（DB100 写控制块）。同一个 DB 的点位合并成一次块读，
     *      读完按偏移切片解码；跨度 > 200 字节或 String 类型才退回单点读。
     *   3) 事件日志：tb_monitor_output_log（Entity.MonitorOutputLog），表不存在时
     *      用 FreeSQLHelper.EnsureTable 自动创建；只在"状态翻转 / 通讯异常 / 操作 / 打开"时写入，
     *      一轮采集的变化合并成一次批量插入，不做高频采样落库。
     *   4) 点位含义（不同信号代表不同执行机构的状态）：
     *      - 输出位（启动 / 停止 / 复位 / 参数下发…）：ON = 输出中，OFF = 未输出
     *      - 故障指示灯（名称含 红 / 故障）：亮 = 异常，灭 = 正常
     *      - 模拟量给定（设定电流 / 设定电压…）：非 0 = 已下发，0 = 未下发
     *   5) 进页面时：先回读今日最近事件 + 今日事件数，再读一次实时值，界面不会空白。
     *
     * 四、线程
     *   Timer 触发 → Task.Run 里读 PLC（S7 通讯阻塞）→ BeginInvoke 回 UI 线程刷新卡片；
     *   _loading 保证同一时刻只有一轮采集；页面不可见时停表。
     */
    #endregion

    /// <summary>
    /// 输出监控（卡片式）：每个 PLC 输出点位 / 执行机构一张卡片，显示名称、实时值、状态灯，
    /// 每张卡片自带"监控中 / 已暂停"按钮；右侧是运行日志，事件落 tb_monitor_output_log。
    ///
    /// 代码分两个文件：
    ///   - OutputMonitoringUC.Designer.cs：控件声明与布局（全部基础控件）；
    ///   - 本文件：卡片生成、采集、判定、日志、落库。
    /// </summary>
    public partial class OutputMonitoringUC : SubPageBase
    {
        #region 常量

        /// <summary>本地日志分类（Logs\Monitor\yyyyMMdd.log）</summary>
        private const string LogCategory = "Monitor";

        /// <summary>字符串时间格式，与项目其它表一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>日志面板最多保留条数</summary>
        private const int MaxLogItems = 400;

        /// <summary>页面打开时回读的最近事件条数</summary>
        private const int MaxRecentEvents = 60;

        /// <summary>单个 DB 块一次读取的最大字节数</summary>
        private const int MaxBlockBytes = 200;

        private const string AllGroups = "全部分组";
        private const string AllStates = "全部状态";
        private const string StateNormal = "正常";
        private const string StateFault = "异常";
        private const string StatePaused = "已暂停";

        /// <summary>
        /// 颜色口径开关：
        ///   true（默认）= 绿色代表正常、红色代表异常（工业通用习惯）；
        ///   false       = 反过来：绿色代表异常、红色代表正常。
        /// 需要整体翻转时只改这一行，卡片、KPI、日志颜色会一起变。
        /// </summary>
        private const bool GreenMeansNormal = true;

        /// <summary>开关量输出没动作（OFF）是否算异常：false = 只显示灰色"未输出"，不算异常</summary>
        private const bool SwitchOffIsFault = false;

        /// <summary>
        /// 只监控这些分组里的点位（分组名包含任一关键字即算输出点）。
        /// 状态位 / 实测值 / 产量计数 / 部件寿命 / 工艺参数 都属于读类点位，留给输出监控与数据页。
        /// </summary>
        private static readonly string[] OutputGroups = { "写控制", "输出", "控制", "执行机构", "气阀", "伺服" };

        #endregion

        #region 配色

        /// <summary>页面统一配色</summary>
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
            public static readonly Color FaultCard = Color.FromArgb(255, 245, 244);
            public static readonly Color PausedCard = Color.FromArgb(245, 246, 248);
        }

        /// <summary>正常 / 异常 两个颜色（受 GreenMeansNormal 控制）</summary>
        private static Color NormalColor
        {
            get { return GreenMeansNormal ? Palette.Green : Palette.Red; }
        }

        private static Color AbnormalColor
        {
            get { return GreenMeansNormal ? Palette.Red : Palette.Green; }
        }

        #endregion

        #region 字段

        private RuntimeSettings _settings;

        /// <summary>全量点位（卡片数据源）</summary>
        private readonly List<PointRow> _allRows = new List<PointRow>();

        /// <summary>点位主键 → 卡片（刷新、筛选都走它）</summary>
        private readonly Dictionary<int, PointCard> _cards = new Dictionary<int, PointCard>();

        /// <summary>被用户暂停监控的点位主键（默认空 = 全部监控）</summary>
        private readonly HashSet<int> _paused = new HashSet<int>();

        /// <summary>卡片区为空时的提示标签（按需创建）</summary>
        private Label _emptyHint;

        /// <summary>设备 id → 名称</summary>
        private readonly Dictionary<int, string> _deviceNames = new Dictionary<int, string>();

        /// <summary>上一次状态文案（判翻转）</summary>
        private readonly Dictionary<int, string> _lastStatus = new Dictionary<int, string>();

        /// <summary>当前读取失败的点位（异常只记一次，恢复再记一次）</summary>
        private readonly HashSet<int> _errorPoints = new HashSet<int>();

        /// <summary>模拟量上下限（AlarmMap.json）</summary>
        private readonly Dictionary<string, Limit> _limits = new Dictionary<string, Limit>();

        private bool _loading;
        private bool _suppressFilter;
        private bool _tableReady;
        private bool _plcTipShown;
        private int _todayEventCount;

        #endregion

        #region 内部类型

        /// <summary>输出信号种类（决定值怎么显示、状态灯怎么判）</summary>
        private enum SignalKind
        {
            /// <summary>输出位：ON = 输出中（启动 / 停止 / 复位 / 参数下发…）</summary>
            OutputBit = 1,
            /// <summary>故障指示灯：亮 = 异常（三色灯-红、故障灯）</summary>
            FaultLamp = 2,
            /// <summary>正常指示灯：亮 = 正常（三色灯-绿）</summary>
            NormalLamp = 3,
            /// <summary>模拟量给定：设定电流 / 设定电压 / 目标程序号…</summary>
            Setpoint = 4,
            /// <summary>字符串输出</summary>
            Text = 5,
            /// <summary>非 DB 区（M / I / Q）或未知类型，暂不采集</summary>
            Unsupported = 9
        }

        /// <summary>卡片显示状态</summary>
        private enum CardState
        {
            /// <summary>还没采集到</summary>
            Unknown = 0,
            /// <summary>正常（绿）</summary>
            Normal = 1,
            /// <summary>异常（红）</summary>
            Fault = 2,
            /// <summary>未输出 / 未下发 / 不支持（灰）</summary>
            Idle = 3,
            /// <summary>用户暂停监控（灰）</summary>
            Paused = 4
        }

        /// <summary>模拟量上下限</summary>
        private sealed class Limit
        {
            public double? Upper;
            public double? Lower;
        }

        /// <summary>单点采集结果</summary>
        private sealed class ReadResult
        {
            public PointRow Row;
            public bool Success;
            public string Text;
            public double Number;
            public bool On;
            public bool OverLimit;
            public string Error;
        }

        /// <summary>点位数据（卡片背后的模型）</summary>
        private sealed class PointRow
        {
            public PlcPoint Point { get; set; }
            public int PointId { get; set; }
            public string PointName { get; set; }
            public string PointCode { get; set; }
            public string DeviceName { get; set; }
            public string GroupName { get; set; }
            public string ComponentName { get; set; }
            public string Address { get; set; }
            public string Unit { get; set; }
            public string Remark { get; set; }
            public PlcDataType DataType { get; set; }
            public PlcArea Area { get; set; }
            public int DbNo { get; set; }
            public int ByteOffset { get; set; }
            public int BitOffset { get; set; }
            public double Scale { get; set; }
            public double Offset { get; set; }
            public SignalKind Kind { get; set; }
            public bool HasLimit { get; set; }
            public double? Upper { get; set; }
            public double? Lower { get; set; }
            public bool HasValue { get; set; }
            public bool IsOn { get; set; }
            public bool OutOfLimit { get; set; }
            public bool Error { get; set; }
            public double Number { get; set; }
            public string ValueText { get; set; }
            public string UpdateTime { get; set; }

            public PointRow()
            {
                ValueText = "—";
                UpdateTime = "—";
            }
        }

        /// <summary>
        /// 一张点位卡片：全部由基础控件拼装（Label + Button + Panel），没有自绘。
        /// 布局：名称 / 监控按钮 / 实时值 / ● 状态 / 时间 / 部件·地址。
        /// </summary>
        private sealed class PointCard : Panel
        {
            private static readonly Font NameFont = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            private static readonly Font ValueFont = new Font("微软雅黑", 15F, FontStyle.Bold);
            private static readonly Font StateFont = new Font("微软雅黑", 9F, FontStyle.Bold);
            private static readonly Font SmallFont = new Font("微软雅黑", 8F);
            private static readonly Font DotFont = new Font("微软雅黑", 11F);

            public readonly PointRow Row;
            public readonly Label LblName;
            public readonly Label LblValue;
            public readonly Label LblDot;
            public readonly Label LblState;
            public readonly Label LblTime;
            public readonly Label LblAddress;
            public readonly Button BtnToggle;

            /// <summary>当前显示状态（筛选"正常/异常/已暂停"用）</summary>
            public CardState State { get; set; }

            public PointCard(PointRow row)
            {
                Row = row;
                State = CardState.Unknown;

                Size = new Size(236, 126);
                Margin = new Padding(6);
                BackColor = Color.White;
                BorderStyle = BorderStyle.FixedSingle;
                Padding = new Padding(0);

                LblName = new Label();
                LblName.AutoEllipsis = true;
                LblName.Font = NameFont;
                LblName.ForeColor = Palette.Ink;
                LblName.Location = new Point(10, 9);
                LblName.Size = new Size(136, 22);
                LblName.Text = row.PointName;

                BtnToggle = new Button();
                BtnToggle.FlatStyle = FlatStyle.Flat;
                BtnToggle.FlatAppearance.BorderSize = 1;
                BtnToggle.Font = SmallFont;
                BtnToggle.Location = new Point(152, 8);
                BtnToggle.Size = new Size(74, 26);
                BtnToggle.Text = "监控中";
                BtnToggle.TabStop = false;
                BtnToggle.Cursor = Cursors.Hand;
                BtnToggle.Tag = this;
                BtnToggle.UseVisualStyleBackColor = false;

                LblValue = new Label();
                LblValue.AutoEllipsis = true;
                LblValue.Font = ValueFont;
                LblValue.ForeColor = Palette.Ink;
                LblValue.Location = new Point(10, 36);
                LblValue.Size = new Size(216, 34);
                LblValue.Text = "—";

                LblDot = new Label();
                LblDot.Font = DotFont;
                LblDot.ForeColor = Palette.Grey;
                LblDot.Location = new Point(10, 78);
                LblDot.Size = new Size(16, 18);
                LblDot.Text = "●";

                LblState = new Label();
                LblState.Font = StateFont;
                LblState.ForeColor = Palette.Grey;
                LblState.Location = new Point(28, 76);
                LblState.Size = new Size(96, 20);
                LblState.Text = "等待采集";

                LblTime = new Label();
                LblTime.Font = SmallFont;
                LblTime.ForeColor = Palette.Grey;
                LblTime.Location = new Point(124, 78);
                LblTime.Size = new Size(102, 18);
                LblTime.Text = string.Empty;
                LblTime.TextAlign = ContentAlignment.MiddleRight;

                LblAddress = new Label();
                LblAddress.AutoEllipsis = true;
                LblAddress.Font = SmallFont;
                LblAddress.ForeColor = Color.FromArgb(158, 163, 171);
                LblAddress.Location = new Point(10, 100);
                LblAddress.Size = new Size(216, 17);
                LblAddress.Text = row.ComponentName + " · " + row.Address;

                Controls.Add(LblName);
                Controls.Add(BtnToggle);
                Controls.Add(LblValue);
                Controls.Add(LblDot);
                Controls.Add(LblState);
                Controls.Add(LblTime);
                Controls.Add(LblAddress);
            }
        }

        #endregion

        #region 构造与生命周期

        public OutputMonitoringUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：配置、阈值、日志表、点位卡片、最近事件（全程序只一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                _settings = new RuntimeSettings();
                LogHelper.Warn("读取运行设置失败，按默认值工作：" + ex.Message, LogCategory);
            }

            LoadLimits();
            EnsureLogTable();

            LoadPoints();

            // 进页面先把数据库里的今日事件摆出来，再读一次实时值
            LoadRecentEvents();
            AdjustLogColumnWidth();

            timerRefresh.Interval = (int)numInterval.Value;
            if (chkAuto.Checked) timerRefresh.Start();

            this.Disposed += OutputMonitoringUC_Disposed;

            UpdatePlcState();
            UpdateKpi();

            if (S7PlcHelper.IsConnected()) PollOnce(false);
        }

        /// <summary>每次显示：恢复自动采集并刷新一次</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!IsLoaded) return;

            if (chkAuto.Checked && !timerRefresh.Enabled) timerRefresh.Start();

            UpdatePlcState();
            AdjustLogColumnWidth();

            if (S7PlcHelper.IsConnected()) PollOnce(false);
        }

        /// <summary>页面隐藏时停表，不在别的页面后台读 PLC</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible) timerRefresh.Stop();
        }

        private void OutputMonitoringUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                timerRefresh.Stop();
            }
            catch
            {
                // 销毁阶段的异常不再处理
            }
        }

        /// <summary>事件集中挂载（Designer 里不挂事件，避免互相引用）</summary>
        private void WireEvents()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnReload.Click += BtnReload_Click;
            btnAllMonitor.Click += BtnAllMonitor_Click;
            btnAllPause.Click += BtnAllPause_Click;
            btnClearLog.Click += BtnClearLog_Click;
            btnExportLog.Click += BtnExportLog_Click;

            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;
            timerRefresh.Tick += TimerRefresh_Tick;

            txtKeyword.TextChanged += Filter_Changed;
            cboGroup.SelectedIndexChanged += Filter_Changed;
            cboState.SelectedIndexChanged += Filter_Changed;

            listViewLog.Resize += ListViewLog_Resize;
            listViewLog.ClientSizeChanged += ListViewLog_Resize;
        }

        /// <summary>布局完成后按真实宽度分配日志列，避免列宽停留在中间态</summary>
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (listViewLog != null && listViewLog.Columns.Count > 0) AdjustLogColumnWidth();
        }

        #endregion

        #region 点位与卡片

        /// <summary>从 tb_plc_point 读点位，重建所有卡片</summary>
        private void LoadPoints()
        {
            // 1) 清掉旧卡片与基线
            _allRows.Clear();
            _cards.Clear();
            _deviceNames.Clear();
            _lastStatus.Clear();
            _errorPoints.Clear();
            _paused.Clear();

            while (flowCards.Controls.Count > 0) flowCards.Controls[0].Dispose();

            if (!FreeSQLHelper.IsInitialized)
            {
                FillFilterOptions();
                ApplyFilter();
                UpdateKpi();
                SetStatus("数据库未初始化，读不到点位配置，事件也不会落库", false);
                AddLog("提示", Palette.Orange, "数据库未初始化：点位与事件日志均不可用");
                return;
            }

            int skippedWriteOnly = 0;
            int skippedGroup = 0;

            // 点位/设备表不存在时顺手建出来（列结构与 Entity 一致），免得读点位直接抛异常
            try
            {
                FreeSQLHelper.EnsureTable<Device>();
                FreeSQLHelper.EnsureTable<PlcPoint>();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("检查设备 / 点位表失败：" + ex.Message, LogCategory);
            }

            try
            {
                List<Device> devices = FreeSQLHelper.GetList<Device>(d => d.Enable);
                foreach (Device device in devices)
                {
                    if (device == null || device.Id <= 0) continue;
                    _deviceNames[device.Id] = string.IsNullOrWhiteSpace(device.DeviceName)
                        ? device.DeviceCode
                        : device.DeviceName;
                }

                int deviceId = CurrentDeviceId();
                List<PlcPoint> points = deviceId > 0
                    ? FreeSQLHelper.GetList<PlcPoint>(p => p.DeviceId == deviceId, p => p.Id, true)
                    : FreeSQLHelper.GetList<PlcPoint>(null, p => p.Id, true);

                flowCards.SuspendLayout();
                try
                {
                    foreach (PlcPoint point in points)
                    {
                        if (point == null || !point.Enable) continue;

                        // 输出页看的是上位机往下发的点位：只读点位（read_write = 1）不在这里显示
                        if (point.ReadWrite == (int)PointAccess.Read)
                        {
                            skippedWriteOnly++;
                            continue;
                        }

                        if (!IsOutputGroup(point))
                        {
                            skippedGroup++;
                            continue;
                        }

                        PointRow row = CreateRow(point);
                        PointCard card = new PointCard(row);
                        card.BtnToggle.Click += CardToggle_Click;

                        _allRows.Add(row);
                        _cards[row.PointId] = card;
                        flowCards.Controls.Add(card);
                    }
                }
                finally
                {
                    flowCards.ResumeLayout(true);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载输出点位失败", LogCategory);
                SetStatus("加载点位失败：" + ex.Message, false);
                AddLog("异常", Palette.Red, "加载点位失败：" + ex.Message);
            }

            FillFilterOptions();
            RefreshAllCards();
            ApplyFilter();
            UpdateKpi();

            if (_allRows.Count == 0)
            {
                SetStatus("没有可监控的输出点位：请确认 tb_plc_point 里 enable = 1，且分组是「写控制 / 输出 / 控制」这类输出类分组", false);
                AddLog("载入", Palette.Orange, "未找到可监控的输出点位（检查点位表的启用状态与分组名）");
            }
            else
            {
                SetStatus(string.Format("已载入输出点位 {0} 个（跳过只读 {1} 个、非输出分组 {2} 个），默认全部监控",
                    _allRows.Count, skippedWriteOnly, skippedGroup), true);
                AddLog("载入", Palette.Blue, string.Format("已载入 {0} 个输出点位并生成卡片（只读 {1} 个、非输出分组 {2} 个未显示）",
                    _allRows.Count, skippedWriteOnly, skippedGroup));
            }
        }

        /// <summary>点位实体 → 卡片数据</summary>
        private PointRow CreateRow(PlcPoint point)
        {
            PlcDataType dataType = (PlcDataType)point.DataType;

            PointRow row = new PointRow
            {
                Point = point,
                PointId = point.Id,
                PointName = point.PointName ?? string.Empty,
                PointCode = point.PointCode ?? string.Empty,
                DeviceName = _deviceNames.ContainsKey(point.DeviceId)
                    ? _deviceNames[point.DeviceId]
                    : ("设备" + point.DeviceId),
                GroupName = point.GroupName ?? string.Empty,
                ComponentName = ComponentOf(point),
                Address = string.IsNullOrWhiteSpace(point.Address) ? BuildAddress(point) : point.Address,
                Unit = point.Unit ?? string.Empty,
                Remark = point.Remark ?? string.Empty,
                DataType = dataType,
                Area = (PlcArea)point.AreaType,
                DbNo = point.DbNo,
                ByteOffset = point.ByteOffset,
                BitOffset = point.BitOffset,
                Scale = point.ScaleFactor == 0d ? 1d : point.ScaleFactor,
                Offset = point.OffsetValue
            };

            row.Kind = Classify(point, dataType);
            ApplyLimits(row);
            return row;
        }

        /// <summary>点位 → 部件（不同信号代表不同执行机构的动作状态）</summary>
        private static string ComponentOf(PlcPoint point)
        {
            string name = point.PointName ?? string.Empty;
            string group = point.GroupName ?? string.Empty;

            if (name.Contains("灯")) return "状态指示";
            if (name.Contains("启动") || name.Contains("停止") || name.Contains("复位")
                || name.Contains("清除") || name.Contains("下发") || name.Contains("急停"))
                return "焊接控制";
            if (name.Contains("程序号") || name.Contains("设定") || name.Contains("配方"))
                return "工艺给定";
            if (name.Contains("阀")) return "气路执行";
            if (name.Contains("伺服") || name.Contains("电机") || name.Contains("滑台")) return "运动执行";

            return string.IsNullOrWhiteSpace(group) ? "执行机构" : group;
        }

        /// <summary>输出点位分类（决定值怎么显示、状态灯怎么判）</summary>
        private static SignalKind Classify(PlcPoint point, PlcDataType dataType)
        {
            // S7PlcHelper 只封装了 DB 读写，M / I / Q 区先按"不支持"显示，不误读也不抛异常
            if ((PlcArea)point.AreaType != PlcArea.Db) return SignalKind.Unsupported;

            string name = point.PointName ?? string.Empty;
            string code = point.PointCode ?? string.Empty;

            if (dataType == PlcDataType.Bool)
            {
                // 故障灯：三色灯-红 / 故障指示，亮起本身就是异常
                if (name.Contains("红") || name.Contains("故障")
                    || code.StartsWith("TowerRed", StringComparison.OrdinalIgnoreCase)
                    || code.Contains("Fault"))
                {
                    return SignalKind.FaultLamp;
                }

                // 正常指示灯：三色灯-绿，亮 = 机器正常
                if (name.Contains("绿") || code.StartsWith("TowerGreen", StringComparison.OrdinalIgnoreCase))
                {
                    return SignalKind.NormalLamp;
                }

                return SignalKind.OutputBit;
            }

            if (dataType == PlcDataType.String) return SignalKind.Text;

            return SignalKind.Setpoint;
        }

        /// <summary>给定值挂上下限：输出侧一般没有报警映射，只有 AlarmMap.json 里配了才判</summary>
        private void ApplyLimits(PointRow row)
        {
            if (row.Kind != SignalKind.Setpoint) return;

            Limit limit;
            if (_limits.TryGetValue(LimitKey(row.DbNo, row.ByteOffset), out limit))
            {
                row.Upper = limit.Upper;
                row.Lower = limit.Lower;
            }

            row.HasLimit = row.Upper.HasValue || row.Lower.HasValue;
        }

        /// <summary>按行数据 + 监控开关算出卡片状态</summary>
        private CardState ResolveState(PointRow row)
        {
            if (!IsMonitoring(row.PointId)) return CardState.Paused;
            if (row.Kind == SignalKind.Unsupported) return CardState.Idle;
            if (row.Error) return CardState.Fault;
            if (!row.HasValue) return CardState.Unknown;

            switch (row.Kind)
            {
                case SignalKind.OutputBit:
                    if (row.IsOn) return CardState.Normal;
                    return SwitchOffIsFault ? CardState.Fault : CardState.Idle;

                case SignalKind.FaultLamp:
                    // 故障灯亮 = 异常；灭 = 正常
                    return row.IsOn ? CardState.Fault : CardState.Normal;

                case SignalKind.NormalLamp:
                    // 正常灯亮 = 正常；灭 = 未亮（灰，不是异常）
                    return row.IsOn ? CardState.Normal : CardState.Idle;

                case SignalKind.Setpoint:
                    if (row.OutOfLimit) return CardState.Fault;
                    return row.IsOn ? CardState.Normal : CardState.Idle;

                default:
                    return CardState.Normal;
            }
        }

        /// <summary>状态文字</summary>
        private string StateText(CardState state, PointRow row)
        {
            switch (state)
            {
                case CardState.Normal:
                    if (row.Kind == SignalKind.Setpoint) return "已下发";
                    if (row.Kind == SignalKind.OutputBit) return "输出中";
                    if (row.Kind == SignalKind.NormalLamp) return "指示正常";
                    return StateNormal;

                case CardState.Fault:
                    if (row.Error) return "读取异常";
                    if (row.Kind == SignalKind.FaultLamp) return "故障点亮";
                    if (row.Kind == SignalKind.Setpoint) return "超范围";
                    if (row.Kind == SignalKind.OutputBit) return "异常";
                    return StateFault;

                case CardState.Idle:
                    if (row.Kind == SignalKind.OutputBit) return "未输出";
                    if (row.Kind == SignalKind.Setpoint) return "未下发";
                    if (row.Kind == SignalKind.NormalLamp) return "未点亮";
                    if (row.Kind == SignalKind.FaultLamp) return "未点亮";
                    return "不支持";

                case CardState.Paused:
                    return StatePaused;

                default:
                    return "等待采集";
            }
        }

        /// <summary>刷新一张卡片的全部显示（值、颜色、按钮样式、可见性）</summary>
        private void RefreshCard(PointCard card)
        {
            PointRow row = card.Row;
            CardState state = ResolveState(row);

            card.State = state;

            card.LblName.Text = row.PointName;
            card.LblAddress.Text = row.ComponentName + " · " + row.Address;
            card.LblTime.Text = row.HasValue ? row.UpdateTime : string.Empty;

            switch (state)
            {
                case CardState.Paused:
                    card.BackColor = Palette.PausedCard;
                    card.LblValue.Text = "—";
                    card.LblValue.ForeColor = Palette.Grey;
                    card.LblDot.ForeColor = Palette.Grey;
                    card.LblState.Text = StatePaused;
                    card.LblState.ForeColor = Palette.Grey;
                    break;

                case CardState.Fault:
                    card.BackColor = Palette.FaultCard;
                    card.LblValue.Text = ValueWithUnit(row);
                    card.LblValue.ForeColor = Palette.Ink;
                    card.LblDot.ForeColor = AbnormalColor;
                    card.LblState.Text = StateText(state, row);
                    card.LblState.ForeColor = AbnormalColor;
                    break;

                case CardState.Normal:
                    card.BackColor = Color.White;
                    card.LblValue.Text = ValueWithUnit(row);
                    card.LblValue.ForeColor = Palette.Ink;
                    card.LblDot.ForeColor = NormalColor;
                    card.LblState.Text = StateText(state, row);
                    card.LblState.ForeColor = NormalColor;
                    break;

                case CardState.Idle:
                    card.BackColor = Color.White;
                    card.LblValue.Text = ValueWithUnit(row);
                    card.LblValue.ForeColor = Palette.Muted;
                    card.LblDot.ForeColor = Palette.Grey;
                    card.LblState.Text = StateText(state, row);
                    card.LblState.ForeColor = Palette.Grey;
                    break;

                default:
                    card.BackColor = Color.White;
                    card.LblValue.Text = "—";
                    card.LblValue.ForeColor = Palette.Muted;
                    card.LblDot.ForeColor = Palette.Grey;
                    card.LblState.Text = "等待采集";
                    card.LblState.ForeColor = Palette.Grey;
                    break;
            }

            // 按钮样式：监控中（浅绿）/ 已暂停（浅灰）
            bool monitoring = IsMonitoring(row.PointId);
            card.BtnToggle.Text = monitoring ? "监控中" : "已暂停";
            card.BtnToggle.BackColor = monitoring
                ? Color.FromArgb(232, 245, 233)
                : Color.FromArgb(243, 244, 246);
            card.BtnToggle.ForeColor = monitoring
                ? Color.FromArgb(22, 128, 61)
                : Palette.Muted;
            card.BtnToggle.FlatAppearance.BorderColor = monitoring
                ? Color.FromArgb(167, 214, 177)
                : Color.FromArgb(214, 218, 224);

            card.Visible = CardMatchesFilter(card);
        }

        /// <summary>实时值 + 单位（数字量不带单位）</summary>
        private static string ValueWithUnit(PointRow row)
        {
            string text = string.IsNullOrEmpty(row.ValueText) ? "—" : row.ValueText;

            if (!row.HasValue) return text;   // 没采到值就只显示占位符，不跟单位

            if (!string.IsNullOrEmpty(row.Unit)
                && (row.Kind == SignalKind.Setpoint || row.Kind == SignalKind.Text))
            {
                return text + " " + row.Unit;
            }

            return text;
        }

        /// <summary>刷新所有卡片</summary>
        private void RefreshAllCards()
        {
            foreach (PointCard card in _cards.Values) RefreshCard(card);
        }

        /// <summary>单张卡片的监控按钮：切换该路采集</summary>
        private void CardToggle_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            PointCard card = button.Tag as PointCard;
            if (card == null) return;

            bool resume = !IsMonitoring(card.Row.PointId);
            SetMonitoring(card.Row.PointId, resume);

            RefreshCard(card);
            ApplyFilter();
            UpdateKpi();

            AddLog("操作", Palette.Blue, card.Row.PointName + (resume ? "：恢复监控" : "：暂停监控"));
            WriteOperateEvent(resume ? "恢复监控" : "暂停监控",
                card.Row.PointName + "（" + card.Row.Address + "）");

            if (resume && S7PlcHelper.IsConnected()) PollOnce(false);
        }

        private bool IsMonitoring(int pointId)
        {
            return !_paused.Contains(pointId);
        }

        private void SetMonitoring(int pointId, bool monitoring)
        {
            if (monitoring) _paused.Remove(pointId);
            else _paused.Add(pointId);
        }

        /// <summary>“全部监控”：清掉所有暂停标记</summary>
        private void BtnAllMonitor_Click(object sender, EventArgs e)
        {
            if (_paused.Count == 0) return;

            _paused.Clear();
            RefreshAllCards();
            ApplyFilter();
            UpdateKpi();

            AddLog("操作", Palette.Blue, "已恢复全部点位的监控");
            WriteOperateEvent("全部监控", "共 " + _allRows.Count + " 个点位");

            if (S7PlcHelper.IsConnected()) PollOnce(false);
        }

        /// <summary>“全部暂停”：所有点位都不再采集</summary>
        private void BtnAllPause_Click(object sender, EventArgs e)
        {
            if (_allRows.Count == 0) return;

            foreach (PointRow row in _allRows) _paused.Add(row.PointId);
            RefreshAllCards();
            ApplyFilter();
            UpdateKpi();

            AddLog("操作", Palette.Orange, "已暂停全部点位的监控");
            WriteOperateEvent("全部暂停", "共 " + _allRows.Count + " 个点位");
        }

        #endregion

        #region 筛选

        /// <summary>按关键字 / 分组 / 状态筛选卡片显隐</summary>
        private void ApplyFilter()
        {
            if (_suppressFilter) return;

            foreach (PointCard card in _cards.Values)
            {
                card.Visible = CardMatchesFilter(card);
            }

            flowCards.PerformLayout();
            UpdateEmptyHint();
        }

        /// <summary>没有卡片可显示时给一句人话提示，避免大片空白</summary>
        private void UpdateEmptyHint()
        {
            bool anyVisible = false;
            foreach (PointCard card in _cards.Values)
            {
                if (card.Visible) { anyVisible = true; break; }
            }

            if (anyVisible)
            {
                if (_emptyHint != null) _emptyHint.Visible = false;
                return;
            }

            if (_emptyHint == null || _emptyHint.IsDisposed)
            {
                _emptyHint = new Label();
                _emptyHint.AutoSize = false;
                _emptyHint.Font = new Font("微软雅黑", 9.5F);
                _emptyHint.ForeColor = Palette.Muted;
                _emptyHint.BackColor = Color.Transparent;
                _emptyHint.TextAlign = ContentAlignment.TopLeft;
                flowCards.Controls.Add(_emptyHint);
            }

            _emptyHint.Text = _allRows.Count == 0
                ? "没有可监控的输出点位。\r\n请先在 [系统设置 → 点位配置] 里维护输出点位：分组填「写控制 / 输出 / 控制」，AreaType = DB（当前只支持 DB 区），\r\n或确认数据库已初始化。"
                : "当前筛选条件下没有点位。\r\n把「分组 / 状态」改回全部，或清空搜索关键字。";
            _emptyHint.Location = new Point(8, 10);
            _emptyHint.Size = new Size(Math.Max(260, flowCards.ClientSize.Width - 32), 80);
            _emptyHint.Visible = true;
            _emptyHint.BringToFront();
        }

        private bool CardMatchesFilter(PointCard card)
        {
            string keyword = txtKeyword.Text.Trim();
            string group = (cboGroup.SelectedItem as string) ?? AllGroups;
            string state = (cboState.SelectedItem as string) ?? AllStates;

            if (group != AllGroups && !string.Equals(card.Row.GroupName, group, StringComparison.Ordinal))
                return false;

            if (state != AllStates)
            {
                if (state == StateNormal && card.State != CardState.Normal) return false;
                if (state == StateFault && card.State != CardState.Fault) return false;
                if (state == StatePaused && card.State != CardState.Paused) return false;
            }

            if (keyword.Length == 0) return true;

            return Contains(card.Row.PointName, keyword)
                   || Contains(card.Row.PointCode, keyword)
                   || Contains(card.Row.Address, keyword)
                   || Contains(card.Row.Remark, keyword);
        }

        private static bool Contains(string source, string keyword)
        {
            return !string.IsNullOrEmpty(source)
                   && source.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>重建分组 / 状态下拉（保留原选项）</summary>
        private void FillFilterOptions()
        {
            _suppressFilter = true;
            try
            {
                string group = cboGroup.SelectedItem as string;
                cboGroup.Items.Clear();
                cboGroup.Items.Add(AllGroups);
                foreach (string item in _allRows
                    .Select(r => r.GroupName)
                    .Where(g => !string.IsNullOrWhiteSpace(g))
                    .Distinct()
                    .OrderBy(g => g, StringComparer.CurrentCulture))
                {
                    cboGroup.Items.Add(item);
                }
                SelectComboItem(cboGroup, group);

                string state = cboState.SelectedItem as string;
                cboState.Items.Clear();
                cboState.Items.Add(AllStates);
                cboState.Items.Add(StateNormal);
                cboState.Items.Add(StateFault);
                cboState.Items.Add(StatePaused);
                SelectComboItem(cboState, state);
            }
            finally
            {
                _suppressFilter = false;
            }
        }

        private static void SelectComboItem(ComboBox combo, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                combo.SelectedIndex = 0;
                return;
            }

            int index = combo.Items.IndexOf(value);
            combo.SelectedIndex = index >= 0 ? index : 0;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>是否属于要监控的输出分组（写控制 / 输出 / 控制 / 执行机构 …）</summary>
        private static bool IsOutputGroup(PlcPoint point)
        {
            string group = (point.GroupName ?? string.Empty).Trim();
            if (group.Length == 0) return false;

            foreach (string token in OutputGroups)
            {
                if (group.IndexOf(token, StringComparison.Ordinal) >= 0) return true;
            }
            return false;
        }

        #endregion

        #region 采集

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                timerRefresh.Interval = (int)numInterval.Value;
                timerRefresh.Start();
                AddLog("状态", Palette.Blue, "自动采集已开启，周期 " + timerRefresh.Interval + "ms");

                if (S7PlcHelper.IsConnected()) PollOnce(false);
                else UpdatePlcState();
            }
            else
            {
                timerRefresh.Stop();
                AddLog("状态", Palette.Grey, "自动采集已关闭（仍可点“立即刷新”读一次）");
                SetStatus("自动采集已关闭", true);
            }
        }

        private void NumInterval_ValueChanged(object sender, EventArgs e)
        {
            timerRefresh.Interval = (int)numInterval.Value;
        }

        private void TimerRefresh_Tick(object sender, EventArgs e)
        {
            if (!Visible) return;
            if (!chkAuto.Checked) return;

            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                return;
            }

            PollOnce(false);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                MessageBox.Show(this,
                    "PLC 未连接，无法采集输出点位。\r\n\r\n" +
                    "请先在主界面点「开始生产」，或到「系统设置 → 通讯设置 → PLC」确认 IP / 机架 / 槽号。",
                    "输出监控", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PollOnce(true);
        }

        private void BtnReload_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "重新从点位表读取并重建卡片？\r\n当前的显示值和暂停状态会清空。",
                    "重新载入点位", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            EnsureLogTable();
            LoadPoints();

            WriteOperateEvent("重新载入点位", "共 " + _allRows.Count + " 个点位");
            AddLog("操作", Palette.Blue, "已重新载入点位：" + _allRows.Count + " 个");

            if (S7PlcHelper.IsConnected()) PollOnce(false);
            else UpdatePlcState();
        }

        /// <summary>采集一轮（只读处于监控中的点位）</summary>
        private void PollOnce(bool manual)
        {
            if (_loading) return;

            List<PointRow> snapshot = new List<PointRow>();
            foreach (PointRow row in _allRows)
            {
                if (IsMonitoring(row.PointId)) snapshot.Add(row);
            }

            if (snapshot.Count == 0)
            {
                if (manual) SetStatus("没有处于监控中的点位（都被暂停了）", false);
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                return;
            }

            _loading = true;
            if (manual) SetStatus("正在采集 " + snapshot.Count + " 个点位…", true);

            Task.Run(() =>
            {
                List<ReadResult> results;
                try
                {
                    results = ReadPoints(snapshot);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "采集输出点位异常", LogCategory);
                    results = new List<ReadResult>(snapshot.Count);
                    foreach (PointRow row in snapshot)
                    {
                        results.Add(new ReadResult { Row = row, Error = ex.Message });
                    }
                }

                SafeInvoke(() => ApplyResults(results, manual));
            });
        }

        /// <summary>同 DB 合并块读，再按偏移切片</summary>
        private List<ReadResult> ReadPoints(List<PointRow> rows)
        {
            List<ReadResult> results = new List<ReadResult>(rows.Count);
            Dictionary<int, List<PointRow>> blocks = new Dictionary<int, List<PointRow>>();

            foreach (PointRow row in rows)
            {
                if (row.Kind == SignalKind.Unsupported || row.Area != PlcArea.Db)
                {
                    results.Add(Fail(row, "该存储区暂不支持采集（当前只读 DB 块）"));
                    continue;
                }

                if (row.DataType == PlcDataType.String)
                {
                    results.Add(ReadSingle(row));
                    continue;
                }

                List<PointRow> list;
                if (!blocks.TryGetValue(row.DbNo, out list))
                {
                    list = new List<PointRow>();
                    blocks[row.DbNo] = list;
                }
                list.Add(row);
            }

            foreach (KeyValuePair<int, List<PointRow>> pair in blocks)
            {
                List<PointRow> list = pair.Value;

                int start = int.MaxValue;
                int end = 0;
                foreach (PointRow row in list)
                {
                    start = Math.Min(start, row.ByteOffset);
                    end = Math.Max(end, row.ByteOffset + ByteLength(row.DataType));
                }

                if (end - start > MaxBlockBytes)
                {
                    foreach (PointRow row in list) results.Add(ReadSingle(row));
                    continue;
                }

                byte[] buffer = S7PlcHelper.ReadDbBytes(pair.Key, start, end - start);
                if (buffer == null || buffer.Length < end - start)
                {
                    foreach (PointRow row in list)
                    {
                        results.Add(Fail(row, "读取 DB" + pair.Key + " 失败（PLC 未连接或块号 / 偏移不对）"));
                    }
                    continue;
                }

                foreach (PointRow row in list) results.Add(Decode(row, buffer, start));
            }

            return results;
        }

        private static ReadResult ReadSingle(PointRow row)
        {
            ReadResult result = new ReadResult { Row = row };

            try
            {
                if (row.Area != PlcArea.Db)
                {
                    result.Error = "该存储区暂不支持采集（当前只读 DB 块）";
                    return result;
                }

                if (row.DataType == PlcDataType.String)
                {
                    result.Success = true;
                    result.Text = S7PlcHelper.ReadDbString(row.DbNo, row.ByteOffset) ?? string.Empty;
                    return result;
                }

                int length = ByteLength(row.DataType);
                byte[] buffer = S7PlcHelper.ReadDbBytes(row.DbNo, row.ByteOffset, length);
                if (buffer == null || buffer.Length < length)
                {
                    result.Error = "读取失败（返回字节不足）";
                    return result;
                }

                return Decode(row, buffer, row.ByteOffset);
            }
            catch (Exception ex)
            {
                result.Error = ex.Message;
                return result;
            }
        }

        /// <summary>从块缓冲区按偏移解码（S7 大端）</summary>
        private static ReadResult Decode(PointRow row, byte[] buffer, int blockStart)
        {
            ReadResult result = new ReadResult { Row = row };

            int offset = row.ByteOffset - blockStart;
            int length = ByteLength(row.DataType);
            if (offset < 0 || buffer.Length < offset + length)
            {
                result.Error = "偏移超出读取范围";
                return result;
            }

            double raw = 0;
            bool on = false;

            switch (row.DataType)
            {
                case PlcDataType.Bool:
                    on = (buffer[offset] & (1 << row.BitOffset)) != 0;
                    raw = on ? 1 : 0;
                    break;

                case PlcDataType.Byte:
                    raw = buffer[offset];
                    break;

                case PlcDataType.Word:
                    raw = (buffer[offset] << 8) | buffer[offset + 1];
                    break;

                case PlcDataType.Int16:
                    raw = (short)((buffer[offset] << 8) | buffer[offset + 1]);
                    break;

                case PlcDataType.Int32:
                    raw = (buffer[offset] << 24) | (buffer[offset + 1] << 16)
                          | (buffer[offset + 2] << 8) | buffer[offset + 3];
                    break;

                case PlcDataType.DWord:
                    raw = (uint)((buffer[offset] << 24) | (buffer[offset + 1] << 16)
                                 | (buffer[offset + 2] << 8) | buffer[offset + 3]);
                    break;

                case PlcDataType.Float:
                {
                    byte[] temp = new byte[4];
                    Array.Copy(buffer, offset, temp, 0, 4);
                    Array.Reverse(temp);
                    float value = BitConverter.ToSingle(temp, 0);
                    if (float.IsNaN(value) || float.IsInfinity(value))
                    {
                        result.Error = "浮点值无效";
                        return result;
                    }
                    raw = value;
                    break;
                }

                case PlcDataType.Double:
                {
                    byte[] temp = new byte[8];
                    Array.Copy(buffer, offset, temp, 0, 8);
                    Array.Reverse(temp);
                    double value = BitConverter.ToDouble(temp, 0);
                    if (double.IsNaN(value) || double.IsInfinity(value))
                    {
                        result.Error = "浮点值无效";
                        return result;
                    }
                    raw = value;
                    break;
                }

                default:
                    result.Error = "不支持的数据类型";
                    return result;
            }

            double converted = raw;
            if (row.DataType != PlcDataType.Bool && (row.Scale != 1d || row.Offset != 0d))
                converted = raw * row.Scale + row.Offset;

            // 输出侧：模拟量非 0 视为"已下发"，卡片靠 On 判断给定有没有真正送出去
            if (row.DataType != PlcDataType.Bool) on = Math.Abs(converted) > 0.0000001;

            result.Success = true;
            result.On = on;
            result.Number = converted;
            result.Text = FormatValue(row, converted, on);
            result.OverLimit = IsOverLimit(row, converted);
            return result;
        }

        private static string FormatValue(PointRow row, double value, bool on)
        {
            switch (row.DataType)
            {
                case PlcDataType.Bool:
                    return on ? "ON" : "OFF";

                case PlcDataType.Byte:
                case PlcDataType.Word:
                case PlcDataType.Int16:
                case PlcDataType.Int32:
                case PlcDataType.DWord:
                    return (row.Scale == 1d && row.Offset == 0d)
                        ? ((long)Math.Round(value)).ToString(CultureInfo.InvariantCulture)
                        : value.ToString("0.###", CultureInfo.CurrentCulture);

                default:
                    return value.ToString("0.###", CultureInfo.CurrentCulture);
            }
        }

        private static bool IsOverLimit(PointRow row, double value)
        {
            if (!row.HasLimit) return false;
            if (row.Upper.HasValue && value > row.Upper.Value) return true;
            if (row.Lower.HasValue && value < row.Lower.Value) return true;
            return false;
        }

        private static int ByteLength(PlcDataType dataType)
        {
            switch (dataType)
            {
                case PlcDataType.Bool:
                case PlcDataType.Byte:
                    return 1;
                case PlcDataType.Int16:
                case PlcDataType.Word:
                    return 2;
                case PlcDataType.Int32:
                case PlcDataType.DWord:
                case PlcDataType.Float:
                    return 4;
                case PlcDataType.Double:
                    return 8;
                default:
                    return 16;
            }
        }

        private static ReadResult Fail(PointRow row, string error)
        {
            return new ReadResult { Row = row, Error = error };
        }

        #endregion

        #region 结果回填

        /// <summary>回 UI 线程：刷卡片、判翻转、写事件日志、刷 KPI</summary>
        private void ApplyResults(List<ReadResult> results, bool manual)
        {
            if (IsDisposed || !IsHandleCreated) return;

            _loading = false;

            int ok = 0;
            int fail = 0;
            int changes = 0;
            List<MonitorOutputLog> pending = new List<MonitorOutputLog>();
            StringBuilder errors = new StringBuilder();

            string timeText = DateTime.Now.ToString("HH:mm:ss");
            string sampleTime = DateTime.Now.ToString(TimeFormat);

            flowCards.SuspendLayout();
            try
            {
                foreach (ReadResult result in results)
                {
                    PointRow row = result.Row;
                    if (row == null) continue;

                    // 采集期间被用户暂停的点位：结果直接丢弃，不刷界面也不写日志
                    if (!IsMonitoring(row.PointId)) continue;

                    if (!result.Success)
                    {
                        fail++;
                        row.Error = true;
                        row.ValueText = "—";
                        row.UpdateTime = timeText;

                        if (_errorPoints.Add(row.PointId))
                        {
                            pending.Add(CreateEventLog(row, MonitorEventType.CommError,
                                "读取失败", sampleTime, result.Error));
                            AddLog("异常", Palette.Red, row.PointName + "：" + result.Error);
                        }

                        if (errors.Length < 300) errors.AppendLine("· " + row.PointName + "：" + result.Error);
                    }
                    else
                    {
                        ok++;

                        bool firstTime = !_lastStatus.ContainsKey(row.PointId);
                        string previous = firstTime ? string.Empty : _lastStatus[row.PointId];

                        row.Error = false;
                        row.HasValue = true;
                        row.IsOn = result.On;
                        row.OutOfLimit = result.OverLimit;
                        row.Number = result.Number;
                        row.ValueText = result.Text;
                        row.UpdateTime = timeText;

                        if (_errorPoints.Remove(row.PointId))
                        {
                            AddLog("恢复", Palette.Green, row.PointName + " 读取恢复正常");
                            LogHelper.Info("点位恢复读取：" + row.PointName, LogCategory);
                        }

                        string current = StateText(ResolveState(row), row);

                        // 首次采集只建基线，不当成"变化"
                        if (!firstTime && !string.Equals(previous, current, StringComparison.Ordinal))
                        {
                            changes++;
                            pending.Add(CreateEventLog(row, MonitorEventType.ValueChanged,
                                previous + " → " + current, sampleTime,
                                row.ComponentName + " " + row.Remark));
                            AddLog("变化", ChangeColor(row, current), string.Format("{0}：{1} → {2}（{3}）",
                                row.PointName, previous, current, ValueWithUnit(row)));
                        }

                        _lastStatus[row.PointId] = current;
                    }

                    PointCard card;
                    if (_cards.TryGetValue(row.PointId, out card)) RefreshCard(card);
                }
            }
            finally
            {
                flowCards.ResumeLayout(true);
            }

            _plcTipShown = S7PlcHelper.IsConnected();
            _todayEventCount += changes;

            WriteEventLogs(pending);

            UpdateKpi();
            SetStatus(string.Format("采集完成 {0} · 成功 {1} / 失败 {2} · 周期 {3}ms",
                timeText, ok, fail, timerRefresh.Interval), fail == 0);

            if (fail > 0)
            {
                LogHelper.Warn(string.Format("输出点位采集：成功 {0} 个，失败 {1} 个\r\n{2}", ok, fail, errors),
                    LogCategory);

                if (manual)
                {
                    MessageBox.Show(this,
                        "部分点位读取失败：\r\n\r\n" + errors +
                        "\r\n请检查 PLC 连接、DB 块号与点位偏移（参考 PLC\\DB块地址对照表.md）。",
                        "采集结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private static Color ChangeColor(PointRow row, string stateText)
        {
            if (stateText == StateFault) return AbnormalColor;
            if (stateText == "读取异常" || stateText == "故障点亮" || stateText == "超范围") return AbnormalColor;
            if (stateText == StateNormal || stateText == "输出中" || stateText == "已下发"
                || stateText == "指示正常" || stateText == "未输出" || stateText == "未下发")
                return NormalColor;
            return Palette.Blue;
        }

        #endregion

        #region 数据库

        /// <summary>事件日志表自检：不存在就按实体建</summary>
        private void EnsureLogTable()
        {
            if (_tableReady) return;

            if (!FreeSQLHelper.IsInitialized)
            {
                SetStatus("数据库未初始化，事件日志不会落库", false);
                return;
            }

            try
            {
                bool created = FreeSQLHelper.EnsureTable<MonitorOutputLog>();
                _tableReady = true;

                if (created)
                {
                    AddLog("DB", Palette.Teal, "已自动创建事件日志表 tb_monitor_output_log");
                    LogHelper.Info("自动创建事件日志表 tb_monitor_output_log", LogCategory);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "创建事件日志表失败", LogCategory);
                AddLog("异常", Palette.Red, "创建事件日志表失败：" + ex.Message);
            }
        }

        /// <summary>回读今日最近事件 + 今日事件数（加载页面即有数据）</summary>
        private void LoadRecentEvents()
        {
            _todayEventCount = 0;

            if (!FreeSQLHelper.IsInitialized || !_tableReady) return;

            string today = DateTime.Now.ToString("yyyy-MM-dd");

            try
            {
                _todayEventCount = (int)FreeSQLHelper.Count<MonitorOutputLog>(
                    x => x.SampleTime.StartsWith(today));

                List<MonitorOutputLog> recent = FreeSQLHelper.Top<MonitorOutputLog>(
                    MaxRecentEvents,
                    x => x.SampleTime.StartsWith(today),
                    x => x.Id,
                    false);

                for (int i = recent.Count - 1; i >= 0; i--)
                {
                    MonitorOutputLog item = recent[i];
                    AddLog(EventTypeLabel(item.EventType), EventTypeColor(item.EventType),
                        string.Format("{0} {1}", item.PointName, item.EventText),
                        ParseTime(item.SampleTime));
                }

                AddLog("回读", Palette.Muted, string.Format("已载入今日已落库事件 {0} 条（tb_monitor_output_log）",
                    recent.Count));
            }
            catch (Exception ex)
            {
                LogHelper.Warn("回读事件日志失败：" + ex.Message, LogCategory);
                AddLog("异常", Palette.Red, "回读事件日志失败：" + ex.Message);
            }

            WritePageOpenEvent();
        }

        private void WritePageOpenEvent()
        {
            if (!FreeSQLHelper.IsInitialized || !_tableReady) return;

            try
            {
                FreeSQLHelper.Insert(new MonitorOutputLog
                {
                    PointId = 0,
                    PointName = "-",
                    PointCode = "-",
                    Address = "-",
                    DataType = (int)PlcDataType.Bool,
                    ValueText = "-",
                    IsOn = false,
                    EventType = (int)MonitorEventType.PageOpen,
                    EventText = "页面打开",
                    OperatorName = Truncate(Environment.UserName, 50),
                    SampleTime = DateTime.Now.ToString(TimeFormat),
                    Remark = Truncate("共 " + _allRows.Count + " 个点位，PLC " +
                                      (S7PlcHelper.IsConnected() ? "已连接" : "未连接"), 200)
                });
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写页面打开事件失败：" + ex.Message, LogCategory);
            }
        }

        private void WriteOperateEvent(string action, string content)
        {
            if (!FreeSQLHelper.IsInitialized || !_tableReady) return;

            try
            {
                FreeSQLHelper.Insert(new MonitorOutputLog
                {
                    PointId = 0,
                    PointName = "-",
                    PointCode = "-",
                    Address = "-",
                    DataType = (int)PlcDataType.Bool,
                    ValueText = "-",
                    IsOn = false,
                    EventType = (int)MonitorEventType.Operation,
                    EventText = Truncate(action, 50),
                    OperatorName = Truncate(Environment.UserName, 50),
                    SampleTime = DateTime.Now.ToString(TimeFormat),
                    Remark = Truncate(content, 200)
                });
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写操作事件失败：" + ex.Message, LogCategory);
            }
        }

        private static MonitorOutputLog CreateEventLog(PointRow row, MonitorEventType eventType,
            string eventText, string sampleTime, string remark)
        {
            return new MonitorOutputLog
            {
                PointId = row.PointId,
                PointName = Truncate(row.PointName, 50),
                PointCode = Truncate(row.PointCode, 50),
                Address = Truncate(row.Address, 50),
                DataType = (int)row.DataType,
                ValueText = Truncate(row.ValueText, 50),
                IsOn = row.IsOn,
                EventType = (int)eventType,
                EventText = Truncate(eventText, 50),
                OperatorName = Truncate(Environment.UserName, 50),
                SampleTime = sampleTime,
                Remark = Truncate(remark, 200)
            };
        }

        private int WriteEventLogs(List<MonitorOutputLog> entries)
        {
            if (entries == null || entries.Count == 0) return 0;
            if (!FreeSQLHelper.IsInitialized || !_tableReady) return 0;

            try
            {
                return FreeSQLHelper.InsertBatch(entries);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "事件日志落库失败", LogCategory);
                AddLog("异常", Palette.Red, "事件日志落库失败：" + ex.Message);
                return 0;
            }
        }

        private static string EventTypeLabel(int eventType)
        {
            switch ((MonitorEventType)eventType)
            {
                case MonitorEventType.PageOpen: return "打开";
                case MonitorEventType.ValueChanged: return "变化";
                case MonitorEventType.CommError: return "异常";
                case MonitorEventType.Operation: return "操作";
                default: return "事件";
            }
        }

        private static Color EventTypeColor(int eventType)
        {
            switch ((MonitorEventType)eventType)
            {
                case MonitorEventType.PageOpen: return Palette.Blue;
                case MonitorEventType.ValueChanged: return Palette.Orange;
                case MonitorEventType.CommError: return Palette.Red;
                case MonitorEventType.Operation: return Palette.Teal;
                default: return Palette.Muted;
            }
        }

        #endregion

        #region 日志面板

        /// <summary>追加一条日志（最新在最上，超过上限挤掉最旧的）</summary>
        private void AddLog(string level, Color color, string message, DateTime? time = null)
        {
            ListViewItem item = new ListViewItem((time ?? DateTime.Now).ToString("HH:mm:ss"));
            item.SubItems.Add(level ?? "信息");
            item.SubItems.Add(message ?? string.Empty);
            item.ForeColor = color;
            item.ToolTipText = message ?? string.Empty;

            listViewLog.Items.Insert(0, item);

            while (listViewLog.Items.Count > MaxLogItems)
            {
                listViewLog.Items.RemoveAt(listViewLog.Items.Count - 1);
            }
        }

        /// <summary>让"内容"列填满日志区宽度</summary>
        private void AdjustLogColumnWidth()
        {
            int width = listViewLog.ClientSize.Width - colLogTime.Width - colLogLevel.Width - 6;
            if (width < 80) width = 80;
            if (colLogMessage.Width != width) colLogMessage.Width = width;
        }

        private void ListViewLog_Resize(object sender, EventArgs e)
        {
            AdjustLogColumnWidth();
        }

        private void BtnClearLog_Click(object sender, EventArgs e)
        {
            if (listViewLog.Items.Count == 0) return;

            if (MessageBox.Show(this, string.Format("清空面板上的 {0} 条日志？\r\n数据库里的事件记录不受影响。",
                    listViewLog.Items.Count), "清空日志", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            listViewLog.Items.Clear();
            AddLog("操作", Palette.Blue, "日志面板已清空（数据库记录不受影响）");
            WriteOperateEvent("清空日志面板", "面板条数已清空");
        }

        private void BtnExportLog_Click(object sender, EventArgs e)
        {
            if (listViewLog.Items.Count == 0)
            {
                SetStatus("日志面板为空，没有可导出的内容", false);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "导出监控日志";
                dialog.Filter = "文本文件(*.log)|*.log|所有文件(*.*)|*.*";
                dialog.FileName = "输出监控日志_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();
                    builder.AppendLine("输出监控 · 日志面板导出");
                    builder.AppendLine("导出时间：" + DateTime.Now.ToString(TimeFormat));
                    builder.AppendLine("操作员：" + Environment.UserName + "　PLC：" +
                                       (_settings == null ? string.Empty : _settings.PlcIp));
                    builder.AppendLine(new string('-', 60));

                    // 面板是最新在上，导出按时间正序
                    for (int i = listViewLog.Items.Count - 1; i >= 0; i--)
                    {
                        ListViewItem item = listViewLog.Items[i];
                        builder.AppendLine(string.Format("{0} [{1}] {2}",
                            item.Text, item.SubItems[1].Text, item.SubItems[2].Text));
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    AddLog("操作", Palette.Teal, "日志已导出：" + Path.GetFileName(dialog.FileName));
                    WriteOperateEvent("导出日志面板", dialog.FileName);
                    SetStatus("日志已导出：" + dialog.FileName, true);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "导出日志失败", LogCategory);
                    MessageBox.Show(this, "导出失败：" + ex.Message, "导出",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region KPI 与状态栏

        private void UpdateKpi()
        {
            int monitoring = 0;
            int normal = 0;
            int fault = 0;

            foreach (PointCard card in _cards.Values)
            {
                if (card.State == CardState.Paused) continue;

                monitoring++;

                if (card.State == CardState.Normal) normal++;
                else if (card.State == CardState.Fault) fault++;
            }

            lblKpiValue1.Text = _cards.Count.ToString(CultureInfo.CurrentCulture);
            lblKpiValue2.Text = monitoring.ToString(CultureInfo.CurrentCulture);
            lblKpiValue3.Text = normal.ToString(CultureInfo.CurrentCulture);
            lblKpiValue4.Text = fault.ToString(CultureInfo.CurrentCulture);
            lblKpiValue5.Text = _todayEventCount.ToString(CultureInfo.CurrentCulture);

            lblKpiCaption1.Text = "输出点位";
            lblKpiCaption2.Text = "监控中";
            lblKpiCaption3.Text = "输出中 / 正常";
            lblKpiCaption4.Text = "异常";
            lblKpiCaption5.Text = "今日事件（数据库）";

            // 颜色随口径：正常 / 异常 两个数字跟着 GreenMeansNormal 走
            lblKpiValue3.ForeColor = fault > 0 ? NormalColor : Palette.Green;
            lblKpiValue4.ForeColor = fault > 0 ? AbnormalColor : Palette.Muted;
        }

        private void UpdatePlcState()
        {
            if (S7PlcHelper.IsConnected())
            {
                _plcTipShown = false;
                return;
            }

            SetStatus("PLC 未连接：请先点顶部「开始生产」，或在「系统设置 → 通讯设置 → PLC」确认 IP / 机架 / 槽号", false);

            if (_plcTipShown) return;

            _plcTipShown = true;
            AddLog("提示", Palette.Orange, "PLC 未连接，点位暂时不会刷新（连上后自动恢复）");
        }

        private void SetStatus(string text, bool ok)
        {
            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        #endregion

        #region 辅助

        private int CurrentDeviceId()
        {
            try
            {
                MainForm host = FindForm() as MainForm;
                if (host == null || host.CurrentDevice == null) return 0;
                return host.CurrentDevice.Id;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>从 AlarmMap.json 读模拟量上下限</summary>
        private void LoadLimits()
        {
            _limits.Clear();

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AlarmMap.json");

            try
            {
                if (!File.Exists(path))
                {
                    LogHelper.Info("未找到 AlarmMap.json，模拟量只显示数值不判越限", LogCategory);
                    return;
                }

                JObject root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8));
                JArray alarms = root["alarms"] as JArray;
                if (alarms == null) return;

                foreach (JToken item in alarms)
                {
                    int db = ToInt(item["db"]);
                    int startByte = ToInt(item["startByte"]);
                    double? upper = ToDouble(item["upper"]);
                    double? lower = ToDouble(item["lower"]);

                    if (db <= 0 || (!upper.HasValue && !lower.HasValue)) continue;

                    _limits[LimitKey(db, startByte)] = new Limit { Upper = upper, Lower = lower };
                }

                LogHelper.Info("模拟量上下限已加载：" + _limits.Count + " 条", LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取 AlarmMap.json 失败，模拟量只显示数值：" + ex.Message, LogCategory);
            }
        }

        private static string LimitKey(int db, int byteOffset)
        {
            return db.ToString(CultureInfo.InvariantCulture) + ":" + byteOffset.ToString(CultureInfo.InvariantCulture);
        }

        private static int ToInt(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return 0;

            int value;
            return int.TryParse(token.ToString(), out value) ? value : 0;
        }

        private static double? ToDouble(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return null;

            double value;
            return double.TryParse(token.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out value)
                ? value
                : (double?)null;
        }

        /// <summary>address 为空时按区 / 偏移拼可读地址</summary>
        private static string BuildAddress(PlcPoint point)
        {
            PlcArea area = (PlcArea)point.AreaType;
            PlcDataType dataType = (PlcDataType)point.DataType;

            switch (area)
            {
                case PlcArea.Db:
                    switch (dataType)
                    {
                        case PlcDataType.Bool:
                            return "DB" + point.DbNo + ".DBX" + point.ByteOffset + "." + point.BitOffset;
                        case PlcDataType.Byte:
                            return "DB" + point.DbNo + ".DBB" + point.ByteOffset;
                        case PlcDataType.Int16:
                        case PlcDataType.Word:
                            return "DB" + point.DbNo + ".DBW" + point.ByteOffset;
                        default:
                            return "DB" + point.DbNo + ".DBD" + point.ByteOffset;
                    }

                case PlcArea.Merker:
                    switch (dataType)
                    {
                        case PlcDataType.Bool:
                            return "M" + point.ByteOffset + "." + point.BitOffset;
                        case PlcDataType.Byte:
                            return "MB" + point.ByteOffset;
                        case PlcDataType.Int16:
                        case PlcDataType.Word:
                            return "MW" + point.ByteOffset;
                        default:
                            return "MD" + point.ByteOffset;
                    }

                case PlcArea.Input:
                    switch (dataType)
                    {
                        case PlcDataType.Bool:
                            return "I" + point.ByteOffset + "." + point.BitOffset;
                        case PlcDataType.Byte:
                            return "IB" + point.ByteOffset;
                        case PlcDataType.Int16:
                        case PlcDataType.Word:
                            return "IW" + point.ByteOffset;
                        default:
                            return "ID" + point.ByteOffset;
                    }

                case PlcArea.Output:
                    switch (dataType)
                    {
                        case PlcDataType.Bool:
                            return "Q" + point.ByteOffset + "." + point.BitOffset;
                        case PlcDataType.Byte:
                            return "QB" + point.ByteOffset;
                        case PlcDataType.Int16:
                        case PlcDataType.Word:
                            return "QW" + point.ByteOffset;
                        default:
                            return "QD" + point.ByteOffset;
                    }

                default:
                    return "-";
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 1) + "…";
        }

        private static DateTime ParseTime(string text)
        {
            DateTime time;
            return DateTime.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out time)
                ? time
                : DateTime.Now;
        }

        /// <summary>跨线程回 UI 线程（页面已销毁则丢弃）</summary>
        private void SafeInvoke(Action action)
        {
            try
            {
                if (IsDisposed || !IsHandleCreated) return;

                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("刷新采集结果失败：" + ex.Message, LogCategory);
            }
        }

        #endregion
    }
}
