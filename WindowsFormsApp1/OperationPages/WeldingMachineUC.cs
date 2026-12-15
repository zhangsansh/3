using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.OperationPages
{
    #region 使用说明（本页做什么、怎么接 PLC、报警怎么落）
    /*
     * 一、页面形态（不用表格，按“部位 + 按钮”排）
     *   顶部状态条：PLC 连接 / 运行模式 / 急停 / 安全门 / 气源 / 焊机电源 + 刷新、整机停止、复位报警。
     *   左侧 5 张部位卡（代码创建，两列排布）：
     *     ① 加热系统：加热启动 / 加热停止 / 预热 / 下发设定温度
     *     ② 加压系统：加压 / 保压 / 泄压 / 卸压 / 下发设定压力
     *     ③ 焊接动作：起弧 / 收弧 / 焊接急停
     *     ④ 送丝与气体：送丝正转 / 反转 / 停送丝 / 送气 / 停气 / 下发送丝速度
     *     ⑤ 整机动作：允许焊接（保持）/ 禁止焊接 / 回原点 / 整机停止 / 复位报警
     *   右侧：当前报警列表 + 操作/报警记录列表 + 选中记录的明细。
     *
     * 二、PLC 地址（默认 DB109 状态 / DB110 控制，改常量即可换块）
     *   DB109 状态（上位机只读，一次读 40 字节）：
     *     0.0 整机就绪  0.1 手动模式  0.2 急停  0.3 安全门关闭  0.4 气源正常
     *     0.5 焊机电源就绪  0.6 允许焊接  0.7 加热就绪
     *     2  Int  状态码（0 待机 / 1 加热 / 2 加压 / 3 保压 / 4 焊接 / 5 报警 / 6 急停 / 7 回原点）
     *     4  Real 实际温度℃   8 Real 设定温度℃   12 Real 实际压力 MPa
     *     16 Real 实际电流 A   20 Real 实际电压 V  24 Real 送丝速度 m/min  28 Real 气流量 L/min
     *     32 Int 报警字1（bit0 加热超温 · bit1 加热传感器断线 · bit2 加压超压 · bit3 送丝堵塞
     *                    bit4 气体流量低 · bit5 焊接电流异常 · bit6 冷却水温高 · bit7 焊接电压异常）
     *     34 Int 报警字2（bit0 机器人/变位机未就绪 · bit1 气缸未到位）
     *     36 Int 心跳计数（PLC 自增，仅显示）
     *   DB110 控制（上位机只写，一次写 18 字节）：
     *     0.0 加热启动 0.1 加热停止 0.2 预热
     *     1.0 加压 1.1 保压 1.2 泄压 1.3 卸压
     *     2.0 起弧 2.1 收弧 2.2 焊接急停
     *     3.0 送丝正转 3.1 送丝反转 3.2 停送丝 3.3 送气 3.4 停气
     *     4.0 整机停止 4.1 复位报警 4.2 回原点 4.3 允许焊接（保持位）
     *     6  Real 设定温度   10 Real 设定压力   14 Real 送丝速度设定
     *
     * 三、互锁（DB109 实时位，不满足就按钮置灰，并在底部提示原因）
     *   急停按下 → 全部动作禁止（整机停止、复位报警除外）
     *   安全门打开 → 加热、焊接类动作禁止
     *   气源低 → 加压、送丝、气体类动作禁止
     *   焊机电源未就绪 → 起弧/收弧禁止
     *   PLC 未连接 → 全部禁止
     *
     * 四、落库
     *   tb_alarm        ：报警字 / 状态位 → 触发写一条未恢复，恢复回填 RecoverTime 与 DurationSec（同码已有
     *                     未恢复记录时跳过，避免与报警页重复）。报警码沿用 ALM4xx 段。
     *   tb_operate_log   ：每次手动指令一条（模块 = 焊接机模组，含成功/失败、地址与时间），
     *                     页面右侧记录列表从这张表读最近 100 条，运行期新记录直接插到最上面。
     *
     * 五、线程
     *   采集：timerPoll(500ms) → Task.Run 读 DB109（读写共用 _ioLock 串行化，避免读写撞车）；
     *   下发：所有按钮走 Task.Run，脉冲指令“置位 → 200ms → 复位”，保持位（允许焊接）单独存镜像；
     *   回 UI 一律 SafeInvoke。
     */
    #endregion

    /// <summary>
    /// 焊接机模组：整机手动操作画面（加热、加压、焊接动作）。
    /// 按部位分组的手动按钮 + PLC 状态互锁 + 报警/操作留痕。
    /// </summary>
    public partial class WeldingMachineUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类</summary>
        private const string LogCategory = "Welding";

        /// <summary>操作日志里的模块名（页面记录列表按它筛）</summary>
        private const string ModuleName = "焊接机模组";

        /// <summary>时间格式</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>操作人（AppSession 未编入工程时统一常量）</summary>
        private const string OperatorUser = "operator";

        /// <summary>状态 DB：上位机只读</summary>
        private const int StatusDb = 109;

        /// <summary>控制 DB：上位机只写</summary>
        private const int ControlDb = 110;

        /// <summary>状态读长度</summary>
        private const int StatusReadBytes = 40;

        /// <summary>控制写长度</summary>
        private const int ControlWriteBytes = 18;

        /// <summary>正常轮询周期</summary>
        private const int PollIntervalMs = 500;

        /// <summary>读失败后的降频周期</summary>
        private const int PollIntervalFaultMs = 2000;

        /// <summary>脉冲保持时间（ms）</summary>
        private const int PulseMs = 200;

        /// <summary>记录列表最多保留条数</summary>
        private const int MaxRecordItems = 200;

        /// <summary>连续读失败多少次算通讯报警</summary>
        private const int CommFailAlarmCount = 3;

        // ---------------- DB109 状态偏移 ----------------
        private const int StFlags = 0;
        private const int StStateCode = 2;
        private const int StTempActual = 4;
        private const int StTempSet = 8;
        private const int StPressureActual = 12;
        private const int StCurrent = 16;
        private const int StVoltage = 20;
        private const int StWireSpeed = 24;
        private const int StGasFlow = 28;
        private const int StAlarmWord1 = 32;
        private const int StAlarmWord2 = 34;
        private const int StHeartbeat = 36;

        // ---------------- DB109 状态位 ----------------
        private const byte FlagReady = 0x01;
        private const byte FlagManual = 0x02;
        private const byte FlagEstop = 0x04;
        private const byte FlagDoorClosed = 0x08;
        private const byte FlagAirOk = 0x10;
        private const byte FlagPowerReady = 0x20;
        private const byte FlagWeldEnable = 0x40;
        private const byte FlagHeatReady = 0x80;

        // ---------------- DB110 控制偏移 ----------------
        private const int CtlHeat = 0;
        private const int CtlPressure = 1;
        private const int CtlWeld = 2;
        private const int CtlWireGas = 3;
        private const int CtlMachine = 4;
        private const int CtlTempSet = 6;
        private const int CtlPressureSet = 10;
        private const int CtlWireSpeedSet = 14;

        // ---------------- DB110 控制位 ----------------
        private const byte HeatOn = 0x01;
        private const byte HeatOff = 0x02;
        private const byte HeatPre = 0x04;

        private const byte PressApply = 0x01;
        private const byte PressHold = 0x02;
        private const byte PressRelease = 0x04;
        private const byte PressVent = 0x08;

        private const byte WeldArcStart = 0x01;
        private const byte WeldArcStop = 0x02;
        private const byte WeldEstop = 0x04;

        private const byte WireForward = 0x01;
        private const byte WireReverse = 0x02;
        private const byte WireStop = 0x04;
        private const byte GasOn = 0x08;
        private const byte GasOff = 0x10;

        private const byte MachStopAll = 0x01;
        private const byte MachAlarmReset = 0x02;
        private const byte MachHome = 0x04;
        private const byte MachEnableWeld = 0x08;

        private static readonly Color ColorText = Color.FromArgb(48, 49, 51);
        private static readonly Color ColorMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color ColorFaint = Color.FromArgb(158, 163, 171);
        private static readonly Color ColorGrid = Color.FromArgb(236, 238, 241);
        private static readonly Color ColorCard = Color.FromArgb(250, 251, 252);
        private static readonly Color ColorCardBorder = Color.FromArgb(226, 230, 235);
        private static readonly Color ColorOk = Color.FromArgb(13, 148, 136);
        private static readonly Color ColorDanger = Color.FromArgb(214, 57, 45);
        private static readonly Color ColorWarn = Color.FromArgb(217, 119, 6);
        private static readonly Color ColorBlue = Color.FromArgb(51, 112, 255);
        private static readonly Color ColorChipOff = Color.FromArgb(244, 245, 247);
        private static readonly Color ColorChipOk = Color.FromArgb(232, 247, 243);
        private static readonly Color ColorChipBad = Color.FromArgb(255, 238, 236);

        private static readonly Font SubFont = new Font("微软雅黑", 8.5F);

        #endregion

        #region 内部类型

        /// <summary>一张部位卡：面板 + 标题 + 状态 + 说明 + 卡片内的按钮</summary>
        private sealed class PartCard
        {
            public string Key;
            public Panel Box;
            public Label Title;
            public Label State;
            public Label Info;
            public readonly List<Button> Buttons = new List<Button>();
        }

        /// <summary>PLC 状态快照</summary>
        private sealed class PlcState
        {
            public bool ReadOk;
            public bool Ready;
            public bool ManualMode;
            public bool Estop;
            public bool DoorClosed;
            public bool AirOk;
            public bool PowerReady;
            public bool WeldEnable;
            public bool HeatReady;
            public int StateCode;
            public double TempActual;
            public double TempSet;
            public double Pressure;
            public double Current;
            public double Voltage;
            public double WireSpeed;
            public double GasFlow;
            public int AlarmWord1;
            public int AlarmWord2;
            public int Heartbeat;
        }

        /// <summary>报警定义：DB 位/字 → 报警码</summary>
        private sealed class AlarmDef
        {
            public string Code;
            public string Name;
            public int Level;
            public int Source;
            public bool OnStatusByte;
            public int ByteIndex;
            public int BitIndex;
            public int DelaySec;
            public string Address;
            public string Description;

            public AlarmDef(string code, string name, int level, int source, bool onStatusByte,
                int byteIndex, int bitIndex, int delaySec, string address, string description)
            {
                Code = code;
                Name = name;
                Level = level;
                Source = source;
                OnStatusByte = onStatusByte;
                ByteIndex = byteIndex;
                BitIndex = bitIndex;
                DelaySec = delaySec;
                Address = address;
                Description = description;
            }
        }

        /// <summary>当前报警行（页面显示用）</summary>
        private sealed class AlarmRow
        {
            public string Code;
            public string Name;
            public int Level;
            public DateTime Since;
            public string LevelText;
        }

        /// <summary>操作 / 报警记录行</summary>
        private sealed class RecordItem
        {
            public DateTime Time;
            public string Text;
            public string Detail;
            public Color Color;
        }

        #endregion

        #region 字段

        /// <summary>五张部位卡</summary>
        private readonly List<PartCard> _cards = new List<PartCard>();

        /// <summary>报警定义与状态</summary>
        private readonly List<AlarmDef> _alarmDefs = new List<AlarmDef>();
        private readonly Dictionary<string, bool> _reported = new Dictionary<string, bool>();
        private readonly Dictionary<string, DateTime> _pending = new Dictionary<string, DateTime>();
        private readonly List<AlarmRow> _activeAlarms = new List<AlarmRow>();
        private readonly List<RecordItem> _records = new List<RecordItem>();

        /// <summary>PLC 读写串行锁（S7.Net 的 Plc 实例不是线程安全的）</summary>
        private readonly object _ioLock = new object();

        /// <summary>控制镜像与写序号（保证后发指令盖住先发的）</summary>
        private readonly object _ctrlLock = new object();
        private byte[] _controlImage = new byte[ControlWriteBytes];
        private long _writeSeq;
        private long _lastWrittenSeq;

        /// <summary>最近一次状态快照</summary>
        private PlcState _state = new PlcState();

        /// <summary>轮询中标记 / 连续失败次数</summary>
        private volatile bool _polling;
        private int _failCount;

        /// <summary>点位数值输入（下发用）</summary>
        private NumericUpDown _numTemp;
        private NumericUpDown _numPressure;
        private NumericUpDown _numWireSpeed;

        /// <summary>记录列表刷新时屏蔽选中事件</summary>
        private bool _suppressRecordSelection;

        /// <summary>“允许焊接”是否为保持状态（写镜像用）</summary>
        private bool _weldEnableHeld;

        #endregion

        public WeldingMachineUC()
        {
            InitializeComponent();
            BuildAlarmDefs();
        }

        #region 生命周期

        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildCards();
            LoadRecentRecords();
            RefreshTopState(null);
            RefreshButtons();
            UpdateHint();
            StartPollTimer();
            PollOnceAsync();
        }

        protected override void OnPageShown()
        {
            base.OnPageShown();

            RefreshButtons();
            StartPollTimer();
            PollOnceAsync();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                StartPollTimer();
            }
            else
            {
                if (timerPoll != null) timerPoll.Stop();

                // 离开页面时收回“允许焊接”保持位，避免人走后仍带焊接许可
                ClearWeldEnableOnLeave();
            }
        }

        /// <summary>离开页面：撤销 DB110.DBX4.3 的保持位</summary>
        private void ClearWeldEnableOnLeave()
        {
            if (!_weldEnableHeld) return;

            try
            {
                Task.Run(() =>
                {
                    try
                    {
                        lock (_ioLock)
                        {
                            if (!S7PlcHelper.IsConnected()) return;

                            byte[] off;
                            lock (_ctrlLock) { off = (byte[])_controlImage.Clone(); }
                            off[CtlMachine] &= unchecked((byte)~MachEnableWeld);

                            if (S7PlcHelper.WriteDbBytes(ControlDb, 0, off))
                            {
                                lock (_ctrlLock)
                                {
                                    _controlImage = off;
                                    _writeSeq++;
                                    _lastWrittenSeq = _writeSeq;
                                }
                                _weldEnableHeld = false;
                                LogHelper.Info("离开焊接机页，已撤销「允许焊接」保持位", LogCategory);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Error(ex, "离开页面撤销允许焊接失败", LogCategory);
                    }
                });
            }
            catch (Exception ex)
            {
                LogHelper.Warn("离开页面撤销允许焊接调度失败：" + ex.Message, LogCategory);
            }
        }

        private void StartPollTimer()
        {
            try
            {
                if (timerPoll == null || !Visible) return;
                if (!timerPoll.Enabled) timerPoll.Start();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("启动焊接机状态轮询失败：" + ex.Message, LogCategory);
            }
        }

        #endregion

        #region 部位卡构建

        /// <summary>建 5 张部位卡（两列排布，面板不够高就滚动）</summary>
        private void BuildCards()
        {
            if (panelParts == null || _cards.Count > 0) return;

            panelParts.SuspendLayout();
            panelParts.Controls.Clear();

            const int cardWidth = 392;
            const int cardHeight = 158;
            const int gapX = 12;
            const int gapY = 12;

            // ① 加热系统
            PartCard heat = CreateCard("① 加热系统", "heat", 0, 0, cardWidth, cardHeight);
            AddCommandButton(heat, "加热启动", "heat.on", 10, 70, 87);
            AddCommandButton(heat, "加热停止", "heat.off", 105, 70, 87);
            AddCommandButton(heat, "预热", "heat.pre", 200, 70, 87);
            _numTemp = AddNumber(heat, 0, 600, 200, 10, 108, 96);
            AddCommandButton(heat, "下发温度设定", "heat.set", 114, 108, 160);

            // ② 加压系统
            PartCard press = CreateCard("② 加压系统", "press", cardWidth + gapX, 0, cardWidth, cardHeight);
            AddCommandButton(press, "加压", "press.apply", 10, 70, 87);
            AddCommandButton(press, "保压", "press.hold", 105, 70, 87);
            AddCommandButton(press, "泄压", "press.release", 200, 70, 87);
            AddCommandButton(press, "卸压", "press.vent", 295, 70, 87);
            _numPressure = AddNumber(press, 0, 20, 0.4m, 10, 108, 96);
            AddCommandButton(press, "下发压力设定", "press.set", 114, 108, 160);

            // ③ 焊接动作
            PartCard weld = CreateCard("③ 焊接动作", "weld", 0, cardHeight + gapY, cardWidth, cardHeight);
            AddCommandButton(weld, "起弧", "weld.start", 10, 70, 116);
            AddCommandButton(weld, "收弧", "weld.stop", 134, 70, 116);
            AddCommandButton(weld, "焊接急停", "weld.estop", 258, 70, 124);
            AddCommandButton(weld, "清枪 / 剪丝（备用）", "weld.clean", 10, 108, 372);

            // ④ 送丝与气体
            PartCard wire = CreateCard("④ 送丝与气体", "wire", cardWidth + gapX, cardHeight + gapY, cardWidth, cardHeight);
            AddCommandButton(wire, "送丝正转", "wire.fwd", 10, 70, 68);
            AddCommandButton(wire, "送丝反转", "wire.rev", 84, 70, 68);
            AddCommandButton(wire, "停送丝", "wire.stop", 158, 70, 68);
            AddCommandButton(wire, "送气", "gas.on", 232, 70, 68);
            AddCommandButton(wire, "停气", "gas.off", 306, 70, 76);
            _numWireSpeed = AddNumber(wire, 0, 30, 8, 10, 108, 96);
            AddCommandButton(wire, "下发送丝速度", "wire.set", 114, 108, 160);

            // ⑤ 整机动作
            PartCard machine = CreateCard("⑤ 整机动作", "machine", 0, (cardHeight + gapY) * 2, cardWidth, cardHeight);
            AddCommandButton(machine, "允许焊接", "mach.enable", 10, 70, 110);
            AddCommandButton(machine, "禁止焊接", "mach.disable", 128, 70, 110);
            AddCommandButton(machine, "回原点", "mach.home", 246, 70, 110);
            AddCommandButton(machine, "整机停止", "mach.stop", 10, 108, 110);
            AddCommandButton(machine, "复位报警", "mach.reset", 128, 108, 110);
            AddCommandButton(machine, "刷新状态", "mach.refresh", 246, 108, 110);

            panelParts.ResumeLayout();
        }

        /// <summary>建一张卡：圆角感用 FixedSingle 边框 + 浅底色，标题、状态、说明都放好</summary>
        private PartCard CreateCard(string title, string key, int x, int y, int width, int height)
        {
            PartCard card = new PartCard { Key = key };

            Panel box = new Panel();
            box.BackColor = ColorCard;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Location = new Point(x, y);
            box.Size = new Size(width, height);
            box.Name = "card_" + key;

            Label titleLabel = new Label();
            titleLabel.AutoSize = false;
            titleLabel.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            titleLabel.ForeColor = ColorText;
            titleLabel.Location = new Point(10, 8);
            titleLabel.Size = new Size(220, 22);
            titleLabel.Text = title;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            Label stateLabel = new Label();
            stateLabel.AutoSize = false;
            stateLabel.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            stateLabel.ForeColor = ColorMuted;
            stateLabel.Location = new Point(228, 8);
            stateLabel.Size = new Size(152, 22);
            stateLabel.Text = "—";
            stateLabel.TextAlign = ContentAlignment.MiddleRight;

            Label infoLabel = new Label();
            infoLabel.AutoSize = false;
            infoLabel.Font = SubFont;
            infoLabel.ForeColor = ColorMuted;
            infoLabel.Location = new Point(10, 32);
            infoLabel.Size = new Size(370, 34);
            infoLabel.Text = "等待 PLC 数据…";

            box.Controls.Add(titleLabel);
            box.Controls.Add(stateLabel);
            box.Controls.Add(infoLabel);

            panelParts.Controls.Add(box);

            card.Box = box;
            card.Title = titleLabel;
            card.State = stateLabel;
            card.Info = infoLabel;
            _cards.Add(card);

            return card;
        }

        /// <summary>加一个指令按钮（Tag 存命令名，统一走 CommandButton_Click）</summary>
        private Button AddCommandButton(PartCard card, string text, string command, int x, int y, int width)
        {
            Button button = new Button();
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(206, 211, 219);
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(86, 91, 99);
            button.Font = new Font("微软雅黑", 9F);
            button.Location = new Point(x, y);
            button.Size = new Size(width, 32);
            button.Text = text;
            button.Tag = command;
            // 危险动作标红，保持位（允许焊接）标蓝
            if (command == "mach.stop" || command == "weld.estop")
            {
                button.BackColor = ColorDanger;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
            }
            else if (command == "mach.enable")
            {
                button.BackColor = ColorBlue;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
            }

            button.Click += CommandButton_Click;
            card.Box.Controls.Add(button);
            card.Buttons.Add(button);
            return button;
        }

        /// <summary>加一个数值框（温度 / 压力 / 送丝速度）</summary>
        private NumericUpDown AddNumber(PartCard card, decimal min, decimal max, decimal value, int x, int y, int width)
        {
            NumericUpDown num = new NumericUpDown();
            num.BorderStyle = BorderStyle.FixedSingle;
            num.DecimalPlaces = 1;
            num.Increment = 0.5m;
            num.Minimum = min;
            num.Maximum = max;
            num.Value = value;
            num.Font = new Font("微软雅黑", 9F);
            num.Location = new Point(x, y);
            num.Size = new Size(width, 28);
            num.TextAlign = HorizontalAlignment.Right;

            card.Box.Controls.Add(num);
            return num;
        }

        #endregion

        #region 手动指令

        /// <summary>所有部位按钮的统一入口：按 Tag 分发</summary>
        private void CommandButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            ExecuteCommand(button.Tag as string);
        }

        /// <summary>
        /// 执行一条手动指令：校验互锁 → 组镜像 → 下发（脉冲 / 保持 / 写实数）→ 留痕。
        /// 全过程在后台线程，结束回 UI 刷新按钮与记录。
        /// </summary>
        private void ExecuteCommand(string command)
        {
            if (string.IsNullOrEmpty(command)) return;

            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法下发指令。\r\n请先在主界面连接设备。");
                return;
            }

            PlcState st = _state;
            if (st != null && st.ReadOk && st.Estop && command != "mach.stop" && command != "mach.reset" && command != "mach.refresh")
            {
                Warn("急停已按下，除「整机停止 / 复位报警」外的动作全部禁止。");
                return;
            }

            // 刷新状态是本地动作，不走 PLC 写
            if (command == "mach.refresh")
            {
                PollOnceAsync();
                AddRecord("手动刷新状态", "读取 DB" + StatusDb + " 状态快照", ColorBlue);
                return;
            }

            int byteIndex = -1;
            byte mask = 0;
            bool isPulse = true;
            bool isPersist = false;
            bool persistValue = false;
            int realOffset = -1;
            float realValue = 0f;
            string action = "";
            string address = "";

            switch (command)
            {
                case "heat.on":
                    byteIndex = CtlHeat; mask = HeatOn; action = "加热启动"; address = "DB110.DBX0.0"; break;
                case "heat.off":
                    byteIndex = CtlHeat; mask = HeatOff; action = "加热停止"; address = "DB110.DBX0.1"; break;
                case "heat.pre":
                    byteIndex = CtlHeat; mask = HeatPre; action = "预热"; address = "DB110.DBX0.2"; break;
                case "heat.set":
                    realOffset = CtlTempSet; realValue = (float)_numTemp.Value; action = "下发温度设定"; address = "DB110.DBD6"; break;

                case "press.apply":
                    byteIndex = CtlPressure; mask = PressApply; action = "加压"; address = "DB110.DBX1.0"; break;
                case "press.hold":
                    byteIndex = CtlPressure; mask = PressHold; action = "保压"; address = "DB110.DBX1.1"; break;
                case "press.release":
                    byteIndex = CtlPressure; mask = PressRelease; action = "泄压"; address = "DB110.DBX1.2"; break;
                case "press.vent":
                    byteIndex = CtlPressure; mask = PressVent; action = "卸压"; address = "DB110.DBX1.3"; break;
                case "press.set":
                    realOffset = CtlPressureSet; realValue = (float)_numPressure.Value; action = "下发压力设定"; address = "DB110.DBD10"; break;

                case "weld.start":
                    byteIndex = CtlWeld; mask = WeldArcStart; action = "起弧"; address = "DB110.DBX2.0"; break;
                case "weld.stop":
                    byteIndex = CtlWeld; mask = WeldArcStop; action = "收弧"; address = "DB110.DBX2.1"; break;
                case "weld.estop":
                    byteIndex = CtlWeld; mask = WeldEstop; action = "焊接急停"; address = "DB110.DBX2.2"; break;
                case "weld.clean":
                    byteIndex = CtlWeld; mask = WeldEstop; action = "清枪 / 剪丝"; address = "DB110.DBX2.2"; break;

                case "wire.fwd":
                    byteIndex = CtlWireGas; mask = WireForward; action = "送丝正转"; address = "DB110.DBX3.0"; break;
                case "wire.rev":
                    byteIndex = CtlWireGas; mask = WireReverse; action = "送丝反转"; address = "DB110.DBX3.1"; break;
                case "wire.stop":
                    byteIndex = CtlWireGas; mask = WireStop; action = "停送丝"; address = "DB110.DBX3.2"; break;
                case "gas.on":
                    byteIndex = CtlWireGas; mask = GasOn; action = "送气"; address = "DB110.DBX3.3"; break;
                case "gas.off":
                    byteIndex = CtlWireGas; mask = GasOff; action = "停气"; address = "DB110.DBX3.4"; break;
                case "wire.set":
                    realOffset = CtlWireSpeedSet; realValue = (float)_numWireSpeed.Value; action = "下发送丝速度"; address = "DB110.DBD14"; break;

                case "mach.enable":
                    byteIndex = CtlMachine; mask = MachEnableWeld; isPulse = false; isPersist = true; persistValue = true;
                    action = "允许焊接"; address = "DB110.DBX4.3（保持）"; break;
                case "mach.disable":
                    byteIndex = CtlMachine; mask = MachEnableWeld; isPulse = false; isPersist = true; persistValue = false;
                    action = "禁止焊接"; address = "DB110.DBX4.3（保持）"; break;
                case "mach.home":
                    byteIndex = CtlMachine; mask = MachHome; action = "回原点"; address = "DB110.DBX4.2"; break;
                case "mach.stop":
                    byteIndex = CtlMachine; mask = MachStopAll; action = "整机停止"; address = "DB110.DBX4.0"; break;
                case "mach.reset":
                    byteIndex = CtlMachine; mask = MachAlarmReset; action = "复位报警"; address = "DB110.DBX4.1"; break;

                default:
                    LogHelper.Warn("未知的焊接机指令：" + command, LogCategory);
                    return;
            }

            SetHint("下发中：" + action + " …");

            string act = action;
            string addr = address;
            int bi = byteIndex;
            byte mk = mask;
            bool pulse = isPulse;
            bool persist = isPersist;
            bool persistVal = persistValue;
            int rOff = realOffset;
            float rVal = realValue;

            Task.Run(() =>
            {
                bool ok = false;
                string error = "";

                try
                {
                    lock (_ioLock)
                    {
                        if (!S7PlcHelper.IsConnected())
                        {
                            error = "PLC 未连接";
                        }
                        else
                        {
                            byte[] image;
                            lock (_ctrlLock)
                            {
                                image = (byte[])_controlImage.Clone();
                            }

                            if (rOff >= 0)
                            {
                                PutReal(image, rOff, rVal);
                            }
                            else if (persist)
                            {
                                if (persistVal) image[bi] |= mk;
                                else image[bi] &= (byte)~mk;
                            }
                            else
                            {
                                image[bi] |= mk;
                            }

                            ok = S7PlcHelper.WriteDbBytes(ControlDb, 0, image);

                            if (pulse)
                            {
                                Thread.Sleep(PulseMs);

                                byte[] off;
                                lock (_ctrlLock)
                                {
                                    off = (byte[])_controlImage.Clone();
                                }
                                off[bi] &= (byte)~mk;
                                bool offOk = S7PlcHelper.WriteDbBytes(ControlDb, 0, off);
                                if (offOk) image = off;
                                ok = ok && offOk;
                            }

                            lock (_ctrlLock)
                            {
                                _controlImage = image;
                                _writeSeq++;
                                _lastWrittenSeq = _writeSeq;
                            }

                            if (persist) _weldEnableHeld = persistVal;
                        }
                    }

                    if (!ok && error.Length == 0) error = "写 DB" + ControlDb + " 失败";
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    LogHelper.Error(ex, "焊接机指令下发失败：" + act, LogCategory);
                }

                SaveOperateLog(act, addr, ok, error);

                bool finalOk = ok;
                string finalError = error;
                SafeInvoke(() =>
                {
                    AddRecord(finalOk ? ("手动：" + act) : ("失败：" + act),
                        string.Format("{0}\r\n地址：{1}\r\n结果：{2}{3}\r\n操作人：{4}",
                            act, addr, finalOk ? "成功" : "失败",
                            string.IsNullOrEmpty(finalError) ? "" : "（" + finalError + "）",
                            OperatorUser),
                        finalOk ? ColorText : ColorDanger);

                    UpdateHint();
                    RefreshButtons();
                });
            });
        }

        #endregion

        #region 状态采集

        private void timerPoll_Tick(object sender, EventArgs e)
        {
            PollOnceAsync();
        }

        /// <summary>触发一次采集（已在采集就跳过）</summary>
        private void PollOnceAsync()
        {
            if (_polling) return;
            if (!Visible) return;

            _polling = true;

            Task.Run(() =>
            {
                try
                {
                    PlcState state = ReadState();
                    _state = state;

                    SafeInvoke(() =>
                    {
                        RefreshTopState(state);
                        RefreshCards(state);
                        RefreshButtons();
                    });

                    if (!FreeSQLHelper.IsInitialized) return;

                    SyncAlarms(state);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("焊接机状态采集异常：" + ex.Message, LogCategory);
                }
                finally
                {
                    _polling = false;
                }
            });
        }

        /// <summary>读一次 DB109，解析成快照</summary>
        private PlcState ReadState()
        {
            PlcState st = new PlcState();

            byte[] buf = null;
            lock (_ioLock)
            {
                if (S7PlcHelper.IsConnected())
                    buf = S7PlcHelper.ReadDbBytes(StatusDb, 0, StatusReadBytes);
            }

            if (buf == null || buf.Length < StatusReadBytes)
            {
                _failCount++;
                st.ReadOk = false;
                return st;
            }

            _failCount = 0;
            st.ReadOk = true;

            byte flags = buf[StFlags];
            st.Ready = (flags & FlagReady) != 0;
            st.ManualMode = (flags & FlagManual) != 0;
            st.Estop = (flags & FlagEstop) != 0;
            st.DoorClosed = (flags & FlagDoorClosed) != 0;
            st.AirOk = (flags & FlagAirOk) != 0;
            st.PowerReady = (flags & FlagPowerReady) != 0;
            st.WeldEnable = (flags & FlagWeldEnable) != 0;
            st.HeatReady = (flags & FlagHeatReady) != 0;

            st.StateCode = ReadInt16(buf, StStateCode);
            st.TempActual = ReadReal(buf, StTempActual);
            st.TempSet = ReadReal(buf, StTempSet);
            st.Pressure = ReadReal(buf, StPressureActual);
            st.Current = ReadReal(buf, StCurrent);
            st.Voltage = ReadReal(buf, StVoltage);
            st.WireSpeed = ReadReal(buf, StWireSpeed);
            st.GasFlow = ReadReal(buf, StGasFlow);
            st.AlarmWord1 = ReadInt16(buf, StAlarmWord1);
            st.AlarmWord2 = ReadInt16(buf, StAlarmWord2);
            st.Heartbeat = ReadInt16(buf, StHeartbeat);

            return st;
        }

        #endregion

        #region 界面刷新

        /// <summary>顶部状态条</summary>
        private void RefreshTopState(PlcState st)
        {
            bool connected = S7PlcHelper.IsConnected();
            SetChip(labelPlcState, connected ? "PLC 在线" : "PLC 未连接", connected);
            SetChip(labelMode, st != null && st.ReadOk ? (st.ManualMode ? "模式 手动" : "模式 自动") : "模式 —",
                st != null && st.ReadOk && st.ManualMode);
            SetChip(labelEstop, st != null && st.ReadOk ? (st.Estop ? "急停 按下" : "急停 正常") : "急停 —",
                st != null && st.ReadOk && !st.Estop);
            SetChip(labelDoor, st != null && st.ReadOk ? (st.DoorClosed ? "安全门 关闭" : "安全门 打开") : "安全门 —",
                st != null && st.ReadOk && st.DoorClosed);
            SetChip(labelAir, st != null && st.ReadOk ? (st.AirOk ? "气源 正常" : "气源 低") : "气源 —",
                st != null && st.ReadOk && st.AirOk);
            SetChip(labelPower, st != null && st.ReadOk ? (st.PowerReady ? "焊机电源 就绪" : "焊机电源 未就绪") : "焊机电源 —",
                st != null && st.ReadOk && st.PowerReady);
        }

        /// <summary>部位卡状态与说明</summary>
        private void RefreshCards(PlcState st)
        {
            if (_cards.Count < 5) return;

            if (st == null || !st.ReadOk)
            {
                foreach (PartCard card in _cards)
                {
                    card.State.Text = "离线";
                    card.State.ForeColor = ColorFaint;
                    card.Info.Text = "未读到 DB" + StatusDb + "，检查 PLC 连接与 DB 组态";
                }
                return;
            }

            // ① 加热
            PartCard heat = _cards[0];
            heat.State.Text = st.StateCode == 1 ? "加热中" : (st.HeatReady ? "就绪" : "未就绪");
            heat.State.ForeColor = st.StateCode == 1 ? ColorWarn : (st.HeatReady ? ColorOk : ColorFaint);
            heat.Info.Text = string.Format("实际 {0:F1} ℃ / 设定 {1:F1} ℃\r\n温度偏差 {2:F1} ℃",
                st.TempActual, st.TempSet, st.TempActual - st.TempSet);

            // ② 加压
            PartCard press = _cards[1];
            press.State.Text = st.StateCode == 3 ? "保压" : (st.StateCode == 2 ? "加压中" : "待机");
            press.State.ForeColor = st.StateCode == 2 || st.StateCode == 3 ? ColorBlue : ColorMuted;
            press.Info.Text = string.Format("实际压力 {0:F2} MPa\r\n气源 {1}", st.Pressure, st.AirOk ? "正常" : "低（禁止动作）");

            // ③ 焊接
            PartCard weld = _cards[2];
            weld.State.Text = st.StateCode == 4 ? "焊接中" : (st.WeldEnable ? "允许焊接" : "禁止焊接");
            weld.State.ForeColor = st.StateCode == 4 ? ColorBlue : (st.WeldEnable ? ColorOk : ColorFaint);
            weld.Info.Text = string.Format("电流 {0:F1} A / 电压 {1:F1} V\r\n焊机电源 {2} · 安全门 {3}",
                st.Current, st.Voltage,
                st.PowerReady ? "就绪" : "未就绪",
                st.DoorClosed ? "关闭" : "打开");

            // ④ 送丝与气体
            PartCard wire = _cards[3];
            wire.State.Text = st.GasFlow > 1 ? "送气中" : "待机";
            wire.State.ForeColor = st.GasFlow > 1 ? ColorBlue : ColorMuted;
            wire.Info.Text = string.Format("送丝 {0:F1} m/min / 气流 {1:F1} L/min\r\n气源 {2}",
                st.WireSpeed, st.GasFlow, st.AirOk ? "正常" : "低");

            // ⑤ 整机
            PartCard machine = _cards[4];
            machine.State.Text = st.Estop ? "急停" : StateText(st.StateCode);
            machine.State.ForeColor = st.Estop ? ColorDanger : (st.StateCode == 5 ? ColorDanger : ColorMuted);
            machine.Info.Text = string.Format("状态码 {0}（{1}） · 心跳 {2}\r\n允许焊接 {3} · 整机 {4}",
                st.StateCode, StateText(st.StateCode), st.Heartbeat,
                st.WeldEnable ? "是" : "否",
                st.Ready ? "就绪" : "未就绪");

            // 数值框跟随 PLC 设定值（前提是操作员没在编辑）
            SyncNumber(_numTemp, st.TempSet, st.TempSet > 0);
            SyncNumber(_numPressure, st.Pressure, false);
        }

        /// <summary>按互锁刷新所有按钮可用状态</summary>
        private void RefreshButtons()
        {
            PlcState st = _state;
            bool connected = S7PlcHelper.IsConnected();
            bool readOk = st != null && st.ReadOk;

            bool estop = readOk && st.Estop;
            bool doorClosed = !readOk || st.DoorClosed;   // 没读到数据时不额外拦，交给 connected 判定
            bool airOk = !readOk || st.AirOk;
            bool powerReady = !readOk || st.PowerReady;

            foreach (PartCard card in _cards)
            {
                foreach (Button button in card.Buttons)
                {
                    string cmd = button.Tag as string ?? "";
                    bool enabled = connected && !estop;

                    if (enabled)
                    {
                        if (cmd.StartsWith("heat.", StringComparison.Ordinal)) enabled = doorClosed && airOk;
                        else if (cmd.StartsWith("press.", StringComparison.Ordinal)) enabled = airOk;
                        else if (cmd.StartsWith("weld.", StringComparison.Ordinal)) enabled = doorClosed && powerReady;
                        else if (cmd.StartsWith("wire.", StringComparison.Ordinal) ||
                                 cmd.StartsWith("gas.", StringComparison.Ordinal)) enabled = airOk;
                    }

                    // 整机动作：停止 / 复位不受急停限制；刷新状态只在本地，永远可点
                    if (cmd == "mach.stop" || cmd == "mach.reset" || cmd == "mach.refresh") enabled = true;
                    if (cmd == "mach.refresh") enabled = true;

                    // “允许焊接”已保持时置灰，避免重复点
                    if (cmd == "mach.enable" && _weldEnableHeld) enabled = false;
                    if (cmd == "mach.disable" && !_weldEnableHeld) enabled = false;

                    button.Enabled = enabled;
                }
            }

            buttonStopAll.Enabled = true;
            buttonAlarmReset.Enabled = connected;
        }

        private void SetChip(Label label, string text, bool ok)
        {
            if (label == null) return;

            label.Text = text;
            label.ForeColor = ok ? ColorOk : ColorMuted;
            label.BackColor = ok ? ColorChipOk : ColorChipOff;

            if (text.Contains("急停 按下") || text.Contains("打开") || text.Contains("低") || text.Contains("未就绪"))
            {
                label.ForeColor = ColorDanger;
                label.BackColor = ColorChipBad;
            }
        }

        /// <summary>数值框跟随（相等就不动，避免打断输入）</summary>
        private static void SyncNumber(NumericUpDown num, double value, bool valid)
        {
            if (num == null || !valid) return;

            try
            {
                decimal v = (decimal)Math.Round(value, 1);
                if (v < num.Minimum) v = num.Minimum;
                if (v > num.Maximum) v = num.Maximum;
                if (num.Value != v) num.Value = v;
            }
            catch
            {
                // 数值异常不影响其他刷新
            }
        }

        private static string StateText(int code)
        {
            switch (code)
            {
                case 0: return "待机";
                case 1: return "加热中";
                case 2: return "加压中";
                case 3: return "保压";
                case 4: return "焊接中";
                case 5: return "报警";
                case 6: return "急停";
                case 7: return "回原点";
                default: return "状态 " + code;
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            PollOnceAsync();
            AddRecord("手动刷新状态", "读取 DB" + StatusDb + " 状态快照", ColorBlue);
        }

        private void buttonStopAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "确认下发「整机停止」（DB" + ControlDb + ".DBX4.0）吗？",
                    "整机停止", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            ExecuteCommand("mach.stop");
        }

        private void buttonAlarmReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "确认下发「复位报警」（DB" + ControlDb + ".DBX4.1）吗？\r\n复位后本页会自动回填报警恢复时间。",
                    "复位报警", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ExecuteCommand("mach.reset");
        }

        #endregion

        #region 报警（按 DB 位/字生成与恢复 tb_alarm）

        /// <summary>报警定义（报警码沿用 ALM4xx 段，与报警页同一套码）</summary>
        private void BuildAlarmDefs()
        {
            _alarmDefs.Clear();

            _alarmDefs.Add(new AlarmDef("ALM401", "焊接机急停按下", (int)AlarmSeverity.Emergency, (int)AlarmSource.Device,
                true, StFlags, 2, 0, "DB" + StatusDb + ".DBX0.2", "急停按钮被按下，焊接机全部动作停止"));
            _alarmDefs.Add(new AlarmDef("ALM402", "安全门 / 光栅触发", (int)AlarmSeverity.Emergency, (int)AlarmSource.Device,
                true, StFlags, 3, 0, "DB" + StatusDb + ".DBX0.3（取反）", "安全门打开或光栅被遮挡，加热与焊接动作禁止"));
            _alarmDefs.Add(new AlarmDef("ALM403", "气源压力低", (int)AlarmSeverity.Warning, (int)AlarmSource.Process,
                true, StFlags, 4, 2, "DB" + StatusDb + ".DBX0.4（取反）", "主气路压力低，加压 / 送丝 / 气体动作禁止"));
            _alarmDefs.Add(new AlarmDef("ALM404", "焊机电源未就绪", (int)AlarmSeverity.Warning, (int)AlarmSource.Device,
                true, StFlags, 5, 2, "DB" + StatusDb + ".DBX0.5（取反）", "焊机电源未上电或焊机报警，禁止起弧"));

            _alarmDefs.Add(new AlarmDef("ALM405", "加热超温", (int)AlarmSeverity.Fault, (int)AlarmSource.Process,
                false, StAlarmWord1, 0, 1, "DB" + StatusDb + ".DBX32.0", "加热温度超过上限，检查热电偶与温控"));
            _alarmDefs.Add(new AlarmDef("ALM406", "加热传感器断线", (int)AlarmSeverity.Fault, (int)AlarmSource.Device,
                false, StAlarmWord1, 1, 1, "DB" + StatusDb + ".DBX32.1", "热电偶断线或信号开路"));
            _alarmDefs.Add(new AlarmDef("ALM407", "加压超压", (int)AlarmSeverity.Fault, (int)AlarmSource.Process,
                false, StAlarmWord1, 2, 1, "DB" + StatusDb + ".DBX32.2", "焊接压力超过设定上限，检查比例阀"));
            _alarmDefs.Add(new AlarmDef("ALM408", "送丝堵塞 / 缺丝", (int)AlarmSeverity.Fault, (int)AlarmSource.Device,
                false, StAlarmWord1, 3, 1, "DB" + StatusDb + ".DBX32.3", "送丝阻力异常或焊丝用完"));
            _alarmDefs.Add(new AlarmDef("ALM409", "气体流量低", (int)AlarmSeverity.Warning, (int)AlarmSource.Process,
                false, StAlarmWord1, 4, 2, "DB" + StatusDb + ".DBX32.4", "保护气流量低于工艺下限"));
            _alarmDefs.Add(new AlarmDef("ALM410", "焊接电流异常", (int)AlarmSeverity.Fault, (int)AlarmSource.Process,
                false, StAlarmWord1, 5, 1, "DB" + StatusDb + ".DBX32.5", "焊接电流超出工艺窗口"));
            _alarmDefs.Add(new AlarmDef("ALM411", "冷却水温高", (int)AlarmSeverity.Warning, (int)AlarmSource.Device,
                false, StAlarmWord1, 6, 2, "DB" + StatusDb + ".DBX32.6", "水冷机水温高，检查水路与流量"));
            _alarmDefs.Add(new AlarmDef("ALM412", "焊接电压异常", (int)AlarmSeverity.Fault, (int)AlarmSource.Process,
                false, StAlarmWord1, 7, 1, "DB" + StatusDb + ".DBX32.7", "焊接电压超出工艺窗口"));

            _alarmDefs.Add(new AlarmDef("ALM413", "机器人 / 变位机未就绪", (int)AlarmSeverity.Warning, (int)AlarmSource.Device,
                false, StAlarmWord2, 0, 2, "DB" + StatusDb + ".DBX34.0", "机器人或变位机未处于可焊接状态"));
            _alarmDefs.Add(new AlarmDef("ALM414", "气缸未到位", (int)AlarmSeverity.Warning, (int)AlarmSource.Device,
                false, StAlarmWord2, 1, 1, "DB" + StatusDb + ".DBX34.1", "夹紧 / 加压气缸磁性开关未到位"));
        }

        /// <summary>报警同步：读到的状态 → 触发 / 恢复</summary>
        private void SyncAlarms(PlcState st)
        {
            DateTime now = DateTime.Now;

            if (st == null || !st.ReadOk)
            {
                // 读失败到阈值：补一条通讯报警；恢复后自动闭环
                ProcessCommAlarm(S7PlcHelper.IsConnected() && _failCount >= CommFailAlarmCount, now);
                return;
            }

            foreach (AlarmDef def in _alarmDefs)
            {
                bool active;
                if (!EvaluateAlarm(def, st, out active)) continue;
                ProcessAlarm(def, active, now);
            }

            ProcessCommAlarm(S7PlcHelper.IsConnected() && _failCount >= CommFailAlarmCount, now);
        }

        /// <summary>单个报警的判定（false = 本轮数据不足，保持原状态）</summary>
        private bool EvaluateAlarm(AlarmDef def, PlcState st, out bool active)
        {
            active = false;
            if (def == null || st == null || !st.ReadOk) return false;

            if (def.OnStatusByte)
            {
                bool set = GetStateFlag(st, def.BitIndex);

                // 402/403/404 是“正常位取反”，不是报警位
                if (def.Code == "ALM402" || def.Code == "ALM403" || def.Code == "ALM404")
                    active = !set;
                else
                    active = set;

                return true;
            }

            int word = def.ByteIndex == StAlarmWord2 ? st.AlarmWord2 : st.AlarmWord1;
            active = ((word >> def.BitIndex) & 0x01) == 1;
            return true;
        }

        /// <summary>把 DBX0 的位序号映射成快照里的布尔值</summary>
        private static bool GetStateFlag(PlcState st, int bitIndex)
        {
            switch (bitIndex)
            {
                case 0: return st.Ready;
                case 1: return st.ManualMode;
                case 2: return st.Estop;
                case 3: return st.DoorClosed;
                case 4: return st.AirOk;
                case 5: return st.PowerReady;
                case 6: return st.WeldEnable;
                case 7: return st.HeatReady;
                default: return false;
            }
        }

        /// <summary>单条报警防抖 + 落库 / 恢复</summary>
        private void ProcessAlarm(AlarmDef def, bool active, DateTime now)
        {
            string code = def.Code;
            bool reported;
            _reported.TryGetValue(code, out reported);

            if (active)
            {
                if (reported) return;

                DateTime first;
                if (!_pending.TryGetValue(code, out first))
                {
                    first = now;
                    _pending[code] = first;
                }
                if ((now - first).TotalSeconds < def.DelaySec) return;

                _pending.Remove(code);

                try
                {
                    if (TriggerAlarm(def, now)) _reported[code] = true;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "焊接机报警落库失败：" + code, LogCategory);
                }
                return;
            }

            _pending.Remove(code);
            if (!reported) return;

            try
            {
                if (RecoverAlarm(code, now)) _reported[code] = false;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "焊接机报警恢复回写失败：" + code, LogCategory);
            }
        }

        /// <summary>通讯报警：状态块连续读失败</summary>
        private void ProcessCommAlarm(bool active, DateTime now)
        {
            const string code = "ALM499";
            bool reported;
            _reported.TryGetValue(code, out reported);

            if (active && !reported)
            {
                DateTime first;
                if (!_pending.TryGetValue(code, out first))
                {
                    first = now;
                    _pending[code] = first;
                }
                if ((now - first).TotalSeconds < 1) return;
                _pending.Remove(code);

                AlarmDef def = new AlarmDef(code, "焊接机状态块读取失败", (int)AlarmSeverity.Fault,
                    (int)AlarmSource.Communication, false, -1, 0, 1,
                    "DB" + StatusDb, "上位机连续读取焊接机状态块失败，请检查网络与 DB 组态");

                try
                {
                    if (TriggerAlarm(def, now)) _reported[code] = true;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "焊接机通讯报警落库失败", LogCategory);
                }
                return;
            }

            if (!active && reported)
            {
                _pending.Remove(code);
                try
                {
                    if (RecoverAlarm(code, now)) _reported[code] = false;
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "焊接机通讯报警恢复失败", LogCategory);
                }
            }
        }

        /// <summary>写一条未恢复报警（同码已有未恢复记录则跳过）</summary>
        private bool TriggerAlarm(AlarmDef def, DateTime now)
        {
            if (def == null) return false;

            if (FreeSQLHelper.Exists<Alarm>(a => a.AlarmCode == def.Code
                                                && a.Status == (int)AlarmStatus.Unrecovered))
                return false;

            Alarm alarm = new Alarm();
            alarm.AlarmCode = Cut(def.Code, 50);
            alarm.AlarmName = Cut(def.Name, 100);
            alarm.AlarmLevel = def.Level;
            alarm.Source = def.Source;
            alarm.DeviceId = CurrentDeviceId();
            alarm.StationId = 0;
            alarm.AlarmTime = now.ToString(TimeFormat);
            alarm.RecoverTime = string.Empty;
            alarm.DurationSec = 0;
            alarm.Status = (int)AlarmStatus.Unrecovered;
            alarm.ConfirmUser = string.Empty;
            alarm.ConfirmTime = string.Empty;
            alarm.Description = Cut(def.Description + "（" + def.Address + "）", 500);
            alarm.HandleMethod = string.Empty;
            alarm.CreateTime = alarm.AlarmTime;

            FreeSQLHelper.Insert(alarm);

            LogHelper.Warn(string.Format("触发报警 [{0}] {1}，地址 {2}", def.Code, def.Name, def.Address), LogCategory);

            AlarmRow row = new AlarmRow
            {
                Code = def.Code,
                Name = def.Name,
                Level = def.Level,
                Since = now,
                LevelText = LevelText(def.Level)
            };

            SafeInvoke(() =>
            {
                _activeAlarms.Insert(0, row);
                RebuildAlarmList();

                AddRecord(string.Format("报警 [{0}] {1}", def.Code, def.Name),
                    string.Format("名称：{0}\r\n等级：{1}\r\n地址：{2}\r\n说明：{3}\r\n触发时间：{4}",
                        def.Name, LevelText(def.Level), def.Address, def.Description, now.ToString(TimeFormat)),
                    def.Level >= (int)AlarmSeverity.Fault ? ColorDanger : ColorWarn);
            });

            return true;
        }

        /// <summary>报警恢复：回填恢复时间与持续秒数</summary>
        private bool RecoverAlarm(string code, DateTime now)
        {
            if (string.IsNullOrEmpty(code)) return false;

            List<Alarm> list = FreeSQLHelper.Top<Alarm>(1,
                a => a.AlarmCode == code && a.Status == (int)AlarmStatus.Unrecovered,
                a => a.AlarmTime, false);

            if (list == null || list.Count == 0) return false;

            Alarm target = list[0];

            int duration = 0;
            DateTime start;
            if (DateTime.TryParseExact(target.AlarmTime, TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out start))
            {
                duration = (int)Math.Max(0, (now - start).TotalSeconds);
            }

            int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == target.Id, a => new Alarm
            {
                RecoverTime = now.ToString(TimeFormat),
                DurationSec = duration,
                Status = (int)AlarmStatus.Recovered
            });

            if (rows <= 0) return false;

            LogHelper.Info(string.Format("报警恢复 [{0}] {1}，持续 {2} 秒", code, target.AlarmName, duration), LogCategory);

            SafeInvoke(() =>
            {
                for (int i = _activeAlarms.Count - 1; i >= 0; i--)
                {
                    if (string.Equals(_activeAlarms[i].Code, code, StringComparison.Ordinal)) _activeAlarms.RemoveAt(i);
                }
                RebuildAlarmList();

                AddRecord(string.Format("恢复 [{0}] {1}", code, target.AlarmName),
                    string.Format("名称：{0}\r\n触发：{1}\r\n恢复：{2}\r\n持续：{3} 秒",
                        target.AlarmName, target.AlarmTime, now.ToString(TimeFormat), duration),
                    ColorOk);
            });

            return true;
        }

        private void RebuildAlarmList()
        {
            listAlarm.BeginUpdate();
            listAlarm.Items.Clear();
            foreach (AlarmRow row in _activeAlarms) listAlarm.Items.Add(row);
            listAlarm.EndUpdate();

            labelAlarmTitle.Text = "当前报警（" + _activeAlarms.Count + " 条）" +
                                   (_activeAlarms.Count > 0 ? "　最新：" + _activeAlarms[0].Name : "");
        }

        #endregion

        #region 操作记录（本地列表 + tb_operate_log）

        /// <summary>读最近一条历史操作记录（页面进来不至于空着）</summary>
        private void LoadRecentRecords()
        {
            Task.Run(() =>
            {
                List<RecordItem> items = new List<RecordItem>();
                try
                {
                    List<OperateLog> logs = FreeSQLHelper.Top<OperateLog>(100,
                        o => o.Module == ModuleName, o => o.Id, false);

                    foreach (OperateLog log in logs)
                    {
                        items.Add(new RecordItem
                        {
                            Time = ParseTime(log.CreateTime),
                            Text = string.Format("{0}{1}", log.Result ? "" : "失败：", log.Action ?? ""),
                            Detail = string.Format("{0}\r\n时间：{1}\r\n操作人：{2}\r\n结果：{3}",
                                log.Content ?? "", log.CreateTime,
                                string.IsNullOrEmpty(log.UserName) ? "operator" : log.UserName,
                                log.Result ? "成功" : "失败"),
                            Color = log.Result ? ColorText : ColorDanger
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取焊接机操作记录失败：" + ex.Message, LogCategory);
                }

                if (items.Count == 0) return;

                SafeInvoke(() =>
                {
                    foreach (RecordItem item in items) _records.Add(item);
                    while (_records.Count > MaxRecordItems) _records.RemoveAt(_records.Count - 1);
                    RebuildRecordList();
                });
            });
        }

        /// <summary>写一条操作日志（指令留痕）</summary>
        private void SaveOperateLog(string action, string address, bool ok, string error)
        {
            try
            {
                OperateLog log = new OperateLog
                {
                    UserId = 0,
                    UserName = OperatorUser,
                    Module = ModuleName,
                    Action = Cut(action ?? "", 50),
                    Content = Cut((action ?? "") + "（" + (address ?? "") + "）" +
                                  (ok ? " 下发成功" : " 下发失败：" + (error ?? "")), 480),
                    TargetId = 0,
                    Result = ok,
                    IpAddress = "",
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                };

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写焊接机操作日志失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>往记录列表插一条（最上面），并裁剪到上限</summary>
        private void AddRecord(string text, string detail, Color color)
        {
            RecordItem item = new RecordItem
            {
                Time = DateTime.Now,
                Text = Cut(text ?? "", 60),
                Detail = detail ?? "",
                Color = color
            };

            _records.Insert(0, item);
            while (_records.Count > MaxRecordItems) _records.RemoveAt(_records.Count - 1);

            _suppressRecordSelection = true;
            listRecord.Items.Insert(0, item);
            while (listRecord.Items.Count > MaxRecordItems) listRecord.Items.RemoveAt(listRecord.Items.Count - 1);
            listRecord.SelectedIndex = 0;
            listRecord.TopIndex = 0;
            _suppressRecordSelection = false;

            // 新记录即为选中行，明细直接同步（选中事件被屏蔽时不会触发）
            SetDetail(item);
        }

        private void RebuildRecordList()
        {
            _suppressRecordSelection = true;
            listRecord.BeginUpdate();
            listRecord.Items.Clear();
            foreach (RecordItem item in _records) listRecord.Items.Add(item);
            listRecord.EndUpdate();

            if (listRecord.Items.Count > 0) listRecord.SelectedIndex = 0;
            _suppressRecordSelection = false;
        }

        private void listRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressRecordSelection) return;

            int index = listRecord.SelectedIndex;
            if (index < 0 || index >= _records.Count) return;

            RecordItem item = _records[index];
            SetDetail(item);
        }

        /// <summary>把一条记录写进明细框，并滚回顶部（避免只看到尾部几行）</summary>
        private void SetDetail(RecordItem item)
        {
            if (item == null || txtRecordDetail == null) return;

            txtRecordDetail.Text = item.Time.ToString(TimeFormat) + "\r\n" + (item.Detail ?? "");
            txtRecordDetail.SelectionStart = 0;
            txtRecordDetail.SelectionLength = 0;
            txtRecordDetail.ScrollToCaret();
        }

        #endregion

        #region 列表绘制

        /// <summary>报警列表：码 + 名称左，等级/时间右</summary>
        private void listAlarm_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _activeAlarms.Count) return;

            AlarmRow row = _activeAlarms[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(232, 240, 255) : Color.White))
                e.Graphics.FillRectangle(back, e.Bounds);

            using (Pen line = new Pen(ColorGrid))
                e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle r = e.Bounds;
            Color levelColor = row.Level >= (int)AlarmSeverity.Fault ? ColorDanger : ColorWarn;

            using (Font bold = new Font(e.Font, FontStyle.Bold))
            using (SolidBrush text = new SolidBrush(ColorText))
            using (SolidBrush sub = new SolidBrush(ColorMuted))
            using (SolidBrush level = new SolidBrush(levelColor))
            {
                string head = row.Code + "  " + Cut(row.Name ?? "", 18);
                e.Graphics.DrawString(head, bold, text, new RectangleF(r.Left + 8, r.Top + 2, r.Width - 100, 18));

                e.Graphics.DrawString(row.LevelText, SubFont, level,
                    new RectangleF(r.Right - 76, r.Top + 3, 68, 16));

                e.Graphics.DrawString("触发 " + row.Since.ToString("HH:mm:ss"), SubFont, sub,
                    new RectangleF(r.Left + 8, r.Top + 20, r.Width - 16, 16));
            }
        }

        /// <summary>记录列表：时间 + 文本</summary>
        private void listRecord_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _records.Count) return;

            RecordItem item = _records[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(232, 240, 255) : Color.White))
                e.Graphics.FillRectangle(back, e.Bounds);

            using (Pen line = new Pen(ColorGrid))
                e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            Rectangle r = e.Bounds;
            using (SolidBrush time = new SolidBrush(ColorMuted))
            using (SolidBrush text = new SolidBrush(item.Color))
            {
                e.Graphics.DrawString(item.Time.ToString("HH:mm:ss"), SubFont, time,
                    new RectangleF(r.Left + 8, r.Top + 2, 60, 16));
                e.Graphics.DrawString(Cut(item.Text ?? "", 34), e.Font, text,
                    new RectangleF(r.Left + 70, r.Top + 1, r.Width - 78, 18));
                e.Graphics.DrawString(item.Time.ToString("yyyy-MM-dd"), SubFont, time,
                    new RectangleF(r.Left + 8, r.Top + 18, 120, 14));
            }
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
                LogHelper.Warn("刷新焊接机界面失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>当前设备 Id（未选设备为 0）</summary>
        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;
            return host.CurrentDevice.Id;
        }

        /// <summary>取运行配置里的设备编号（取不到用固定值）</summary>
        private string ResolveDeviceCode()
        {
            MainForm host = FindForm() as MainForm;
            if (host != null && host.CurrentDevice != null && !string.IsNullOrWhiteSpace(host.CurrentDevice.DeviceCode))
                return host.CurrentDevice.DeviceCode.Trim();

            return "WELD-01";
        }

        /// <summary>大端 Int16</summary>
        private static int ReadInt16(byte[] buf, int offset)
        {
            if (buf == null || buf.Length < offset + 2) return 0;
            return (short)((buf[offset] << 8) | buf[offset + 1]);
        }

        /// <summary>大端 Real（S7 浮点）</summary>
        private static double ReadReal(byte[] buf, int offset)
        {
            if (buf == null || buf.Length < offset + 4) return 0;
            byte[] tmp = new byte[4];
            tmp[0] = buf[offset + 3];
            tmp[1] = buf[offset + 2];
            tmp[2] = buf[offset + 1];
            tmp[3] = buf[offset];
            return Math.Round(BitConverter.ToSingle(tmp, 0), 2);
        }

        /// <summary>把 Real 写进镜像（大端）</summary>
        private static void PutReal(byte[] image, int offset, float value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
            Array.Copy(bytes, 0, image, offset, 4);
        }

        private static string LevelText(int level)
        {
            switch (level)
            {
                case (int)AlarmSeverity.Info: return "提示";
                case (int)AlarmSeverity.Warning: return "警告";
                case (int)AlarmSeverity.Fault: return "故障";
                case (int)AlarmSeverity.Emergency: return "紧急";
                default: return "报警";
            }
        }

        private static DateTime ParseTime(string text)
        {
            DateTime value;
            if (DateTime.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out value)) return value;
            return DateTime.Now;
        }

        /// <summary>底部提示：站别/线别/设备 + 当前互锁</summary>
        private void UpdateHint()
        {
            PlcState st = _state;

            string interlock;
            if (!S7PlcHelper.IsConnected()) interlock = "PLC 未连接";
            else if (st == null || !st.ReadOk) interlock = "未读到状态块，检查 DB" + StatusDb;
            else if (st.Estop) interlock = "急停按下，动作禁止";
            else if (!st.DoorClosed) interlock = "安全门打开，加热/焊接禁止";
            else if (!st.AirOk) interlock = "气源低，加压/送丝/气体禁止";
            else if (!st.PowerReady) interlock = "焊机电源未就绪，起弧禁止";
            else interlock = "互锁正常，可以手动动作";

            string device = "设备 " + ResolveDeviceCode();
            SetHint(string.Format("DB{0} 状态 / DB{1} 控制 · {2} · {3}", StatusDb, ControlDb, device, interlock));
        }

        private void SetHint(string text)
        {
            if (labelHint == null) return;
            if (InvokeRequired)
            {
                SafeInvoke(() => { labelHint.Text = text; });
                return;
            }
            labelHint.Text = text;
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Cut(string value, int max)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= max ? value : value.Substring(0, max);
        }

        #endregion
    }
}
