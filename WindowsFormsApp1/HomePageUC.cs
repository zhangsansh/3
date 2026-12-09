using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Helper;
using Helper.Config;
using WindowsFormsApp1.HomePages;
using WindowsFormsApp1.ProducePages;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 首页控件：左边 splitContainer1.Panel1 是功能导航按钮，
    /// 右边 splitContainer1.Panel2 就是这里用代码搭出来的「主页面」：
    ///
    /// 1）顶部：标题、当前时间、在线通道数汇总；
    /// 2）中部：四条通讯通道的状态卡（PLC / TCP 监听 / 数据库 / 云智判），
    ///    每张卡都带状态灯、连接详情、一个「屏蔽」按钮和一个「操作」按钮；
    /// 3）底部：运行日志。按分类目录（Logs\PLC、Logs\Database …）增量读取，
    ///    分级别上色，可按分类、级别过滤，可暂停自动滚动。
    ///
    /// 「屏蔽」的语义：只影响本页的呈现与提示，不干预底层通讯。
    /// 屏蔽后该通道卡片变灰、操作按钮禁用、不再记录状态变化提示，
    /// 并且日志区会过滤掉该分类的日志。这样现场想安静看某一路日志时不用关服务。
    /// </summary>
    public partial class HomePageUC : UserControl
    {
        #region 常量与配色

        /// <summary>日志区最多保留的字符数，超过后裁掉最前面的一段，防止长时间运行后卡顿</summary>
        private const int MaxLogChars = 300000;

        /// <summary>裁剪后保留的字符数</summary>
        private const int KeepLogChars = 200000;

        /// <summary>首次进入页面时每个分类回读的行数</summary>
        private const int InitialLinesPerCategory = 120;

        /// <summary>日志行格式：2026-12-10 08:31:02.145 [INFO] 内容</summary>
        private static readonly Regex LineRegex = new Regex(
            @"^(?<time>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3})\s+\[(?<level>[A-Z]+)\]\s?(?<msg>.*)$",
            RegexOptions.Compiled);

        private static readonly Color ColorText = Color.FromArgb(38, 50, 66);
        private static readonly Color ColorSub = Color.FromArgb(122, 134, 150);
        private static readonly Color ColorPageBg = Color.FromArgb(245, 247, 250);
        private static readonly Color ColorLine = Color.FromArgb(226, 232, 240);
        private static readonly Color ColorAccent = Color.FromArgb(0, 122, 204);
        private static readonly Color ColorOk = Color.FromArgb(46, 168, 92);
        private static readonly Color ColorWarn = Color.FromArgb(230, 145, 40);
        private static readonly Color ColorError = Color.FromArgb(214, 64, 64);
        private static readonly Color ColorIdle = Color.FromArgb(150, 158, 170);

        #endregion

        #region 字段

        /// <summary>通道状态定时器：1 秒刷新状态灯、时间</summary>
        private readonly Timer _statusTimer = new Timer();

        /// <summary>日志定时器：1.5 秒增量拉一次日志文件</summary>
        private readonly Timer _logTimer = new Timer();

        /// <summary>四张通道卡</summary>
        private readonly List<ChannelCard> _cards = new List<ChannelCard>();

        /// <summary>各分类日志的读取游标（文件 + 已读偏移 + 半行缓存）</summary>
        private readonly Dictionary<string, LogCursor> _cursors =
            new Dictionary<string, LogCursor>(StringComparer.OrdinalIgnoreCase);

        /// <summary>通道卡片所在的横向容器</summary>
        private FlowLayoutPanel _deviceFlow;

        private RichTextBox _rtbLog;
        private ComboBox _cmbCategory;
        private ComboBox _cmbLevel;
        private CheckBox _chkAutoScroll;
        private Label _lblClock;
        private Label _lblSummary;

        /// <summary>配置快照：只在页面加载和点「刷新」时读，避免每秒读 JSON 写盘</summary>
        private RuntimeSettings _settings = new RuntimeSettings();

        /// <summary>正在批量填充分类下拉框，屏蔽该期间的 SelectedIndexChanged</summary>
        private bool _loadingFilters;

        /// <summary>主页面根布局，切走时先摘下、切回来再装回（见 BuildLayout）</summary>
        private Control _homeRoot;

        /// <summary>左侧 8 个导航按钮，按界面从上到下排列</summary>
        private Button[] _navButtons;

        /// <summary>当前高亮的导航按钮</summary>
        private Button _currentNav;

        #endregion

        #region 构造

        public HomePageUC()
        {
            InitializeComponent();

            BuildLayout();
            BuildChannels();
            WireTimers();
            InitNavigation();   // 左侧 8 个导航按钮：主页面 + 7 个功能页

            Load += HomePageUC_Load;
            HandleDestroyed += HomePageUC_HandleDestroyed;
        }

        private void HomePageUC_Load(object sender, EventArgs e)
        {
            try { _settings = RuntimeSettings.Load(); }
            catch (Exception ex) { LogHelper.Error(ex, "主页读取配置失败", "System"); }

            LogHelper.Info("主页面已加载", "System");

            // Load 可能因句柄重建再次触发，先退订避免重复订阅
            SettingsConfigHelper.Saved -= SettingsConfigHelper_Saved;

            ReloadCategoryItems();
            LoadRecentLogs();
            RefreshCards();
            UpdateClock();

            SettingsConfigHelper.Saved += SettingsConfigHelper_Saved;

            _statusTimer.Start();
            _logTimer.Start();
        }

        private void HomePageUC_HandleDestroyed(object sender, EventArgs e)
        {
            // 页面销毁必须停掉定时器、退订静态事件，否则会一直往已释放的控件里写
            _statusTimer.Stop();
            _logTimer.Stop();
            _logTimer.Dispose();
            _statusTimer.Dispose();
            SettingsConfigHelper.Saved -= SettingsConfigHelper_Saved;
        }

        private void WireTimers()
        {
            _statusTimer.Interval = 1000;
            _statusTimer.Tick += StatusTimer_Tick;

            _logTimer.Interval = 1500;
            _logTimer.Tick += LogTimer_Tick;
        }

        /// <summary>设置页保存后重读一次配置，卡片上的 IP、端口立即跟着变</summary>
        private void SettingsConfigHelper_Saved(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { _settings = RuntimeSettings.Load(); }
            catch (Exception ex) { LogHelper.Error(ex, "主页刷新配置失败", "System"); }

            if (InvokeRequired) BeginInvoke(new Action(RefreshCards));
            else RefreshCards();
        }

        #endregion

        #region 左侧导航

        /// <summary>
        /// 初始化左侧导航：
        ///   1）统一样式（扁平、左对齐、整宽），并重排位置，避免设计器里手拖出来的 3px 误差；
        ///   2）绑定 8 个按钮的 Click，切到对应功能页；
        ///   3）默认选中"主页面"。
        ///
        /// 7 个功能页都放在 HomePages 目录下，用 FormFactory.GetInstance&lt;T&gt;() 取单例：
        /// 同一个页面在整个进程里只有一个实例，反复切换不会重复查询数据库、也不会丢勾选状态。
        /// </summary>
        private void InitNavigation()
        {
            splitContainer1.Panel1.BackColor = Color.White;
            splitContainer1.Panel1.Padding = new Padding(0);

            _navButtons = new Button[]
            {
                MainFrombutton, VKMainFormbutton, OEEFormbutton, DataFormbutton,
                ContorFormlbutton, ParamFormbutton, TimeShowFormbutton, PHMFormbutton,
                CreateNavButton("生产监控"), CreateNavButton("产品绑码"), CreateNavButton("MES同步")
            };

            LayoutNav();
            splitContainer1.Panel1.Resize += (s, e) => LayoutNav();

            for (int i = 0; i < _navButtons.Length; i++)
            {
                Button btn = _navButtons[i];

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = Color.White;
                btn.ForeColor = ColorText;
                btn.Font = new Font("微软雅黑", 10.5F);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(24, 0, 0, 0);
                btn.Cursor = Cursors.Hand;
                btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                btn.MouseEnter += NavButton_MouseEnter;
                btn.MouseLeave += NavButton_MouseLeave;
            }

            // 位置由 LayoutNav 统一算（11 个按钮，窗口矮的时候自动压缩高度）

            // 主页面：已经存在的监控 + 日志页
            MainFrombutton.Click += (s, e) =>
            {
                SelectNav(MainFrombutton);
                ShowContent(_homeRoot);
            };

            // VK 主页面：焊接实时监控
            VKMainFormbutton.Click += (s, e) =>
            {
                SelectNav(VKMainFormbutton);
                ShowContent(FormFactory.GetInstance<VKMainUC>());
            };

            // OEE 记录
            OEEFormbutton.Click += (s, e) =>
            {
                SelectNav(OEEFormbutton);
                ShowContent(FormFactory.GetInstance<OeeRecordUC>());
            };

            // 数据图表
            DataFormbutton.Click += (s, e) =>
            {
                SelectNav(DataFormbutton);
                ShowContent(FormFactory.GetInstance<DataChartUC>());
            };

            // 配件管控
            ContorFormlbutton.Click += (s, e) =>
            {
                SelectNav(ContorFormlbutton);
                ShowContent(FormFactory.GetInstance<SparePartUC>());
            };

            // 参数管控
            ParamFormbutton.Click += (s, e) =>
            {
                SelectNav(ParamFormbutton);
                ShowContent(FormFactory.GetInstance<ParamControlUC>());
            };

            // 时间明细
            TimeShowFormbutton.Click += (s, e) =>
            {
                SelectNav(TimeShowFormbutton);
                ShowContent(FormFactory.GetInstance<TimeDetailUC>());
            };

            // PHM 记录
            PHMFormbutton.Click += (s, e) =>
            {
                SelectNav(PHMFormbutton);
                ShowContent(FormFactory.GetInstance<PhmRecordUC>());
            };

            // ---------- 生产执行三页（ProducePages 目录：TCP 命令 / 绑码 / MES 对接）----------
            Button navMonitor = _navButtons[8];
            Button navBind = _navButtons[9];
            Button navMes = _navButtons[10];

            navMonitor.Click += (s, e) =>
            {
                SelectNav(navMonitor);
                ShowContent(FormFactory.GetInstance<ProduceMonitorUC>());
            };

            navBind.Click += (s, e) =>
            {
                SelectNav(navBind);
                ShowContent(FormFactory.GetInstance<BindCodeUC>());
            };

            navMes.Click += (s, e) =>
            {
                SelectNav(navMes);
                ShowContent(FormFactory.GetInstance<MesSyncUC>());
            };

            SelectNav(MainFrombutton);

            // HomePageUC 最终被释放时，把 7 个子页面的单例一起释放，
            // 否则它们的定时器/事件订阅会拖到进程退出，调试时看不出，正式跑久了就是内存增长
            Disposed += (s, e) => DisposeSubPages();
        }

        /// <summary>
        /// 动态创建一个导航按钮（生产监控/产品绑码/MES同步 三页用）。
        /// 这三页放在 ProducePages 目录，内部依赖 Production 目录的 TcpCommandServer、
        /// ProductionCenter 与 MesGateway，为了不改设计器文件，按钮直接在代码里建并加进 Panel1。
        /// </summary>
        private Button CreateNavButton(string text)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = Color.White;
            btn.ForeColor = ColorText;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(24, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            splitContainer1.Panel1.Controls.Add(btn);
            btn.BringToFront();
            return btn;
        }

        /// <summary>
        /// 重排左侧导航：11 个按钮等高铺满 Panel1。
        /// 默认 61px，窗口高度不够时按可用高度均分（最小 44px），
        /// 保证小屏（1366×768）上 11 个入口也都能点到。
        /// </summary>
        private void LayoutNav()
        {
            if (_navButtons == null || _navButtons.Length == 0) return;

            int panelHeight = splitContainer1.Panel1.Height;
            int panelWidth = splitContainer1.Panel1.Width;
            if (panelHeight <= 0) return;

            int buttonHeight = 61;
            if (_navButtons.Length * buttonHeight > panelHeight - 6)
                buttonHeight = Math.Max(44, (panelHeight - 6) / _navButtons.Length);

            for (int i = 0; i < _navButtons.Length; i++)
            {
                _navButtons[i].Location = new Point(0, i * buttonHeight);
                _navButtons[i].Size = new Size(panelWidth, buttonHeight);
            }
        }

        /// <summary>把内容控件装进 splitContainer1.Panel2（先清空，再填满）</summary>
        private void ShowContent(Control content)
        {
            if (content == null || content.IsDisposed) return;

            Control panel = splitContainer1.Panel2;
            if (panel.Controls.Count == 1 && panel.Controls[0] == content) return;

            panel.SuspendLayout();
            panel.Controls.Clear();     // Clear 只解除父子关系，不销毁控件，所以主页面的状态能保留
            content.Dock = DockStyle.Fill;
            panel.Controls.Add(content);
            panel.ResumeLayout(true);

            // 切换后刷新一次，让页面拿到最新数据
            content.Visible = true;
        }

        /// <summary>高亮当前按钮，其余恢复常态</summary>
        private void SelectNav(Button selected)
        {
            if (_navButtons == null) return;

            foreach (Button btn in _navButtons)
            {
                bool isSelected = btn == selected;
                btn.BackColor = isSelected ? Color.FromArgb(232, 243, 252) : Color.White;
                btn.ForeColor = isSelected ? ColorAccent : ColorText;
                btn.Font = new Font("微软雅黑", 10.5F, isSelected ? FontStyle.Bold : FontStyle.Regular);
            }

            _currentNav = selected;
        }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn == _currentNav) return;
            btn.BackColor = Color.FromArgb(247, 249, 252);
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn == _currentNav) return;
            btn.BackColor = Color.White;
        }

        /// <summary>释放 7 个功能页的单例（下次点击会重新创建并重新查数据）</summary>
        private void DisposeSubPages()
        {
            try
            {
                FormFactory.DisposeInstance<VKMainUC>();
                FormFactory.DisposeInstance<OeeRecordUC>();
                FormFactory.DisposeInstance<DataChartUC>();
                FormFactory.DisposeInstance<SparePartUC>();
                FormFactory.DisposeInstance<ParamControlUC>();
                FormFactory.DisposeInstance<TimeDetailUC>();
                FormFactory.DisposeInstance<PhmRecordUC>();

                // 生产执行三页（TCP 命令、绑码、MES 同步）
                FormFactory.DisposeInstance<ProduceMonitorUC>();
                FormFactory.DisposeInstance<BindCodeUC>();
                FormFactory.DisposeInstance<MesSyncUC>();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "释放功能页单例失败", "System");
            }
        }

        #endregion

        #region 界面搭建

        /// <summary>
        /// 主页面骨架：三行布局（标题 / 设备卡 / 日志），用 TableLayoutPanel 固定比例，
        /// 窗口缩放时只有日志区变高，标题和卡片高度不受影响。
        /// </summary>
        private void BuildLayout()
        {
            SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.Panel2.BackColor = ColorPageBg;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.BackColor = ColorPageBg;
            root.Padding = new Padding(24, 16, 24, 16);
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 178F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildDeviceArea(), 0, 1);
            root.Controls.Add(BuildLogArea(), 0, 2);

            splitContainer1.Panel2.Controls.Add(root);
            splitContainer1.Panel2.ResumeLayout(false);
            ResumeLayout(false);

            // 记住主页面的根布局：点其它导航按钮时把它从 Panel2 摘下来，点回"主页面"再装回去，
            // 这样主页面上的通道卡、日志框、定时器都不会被销毁重建，切来切去不丢状态。
            _homeRoot = root;
        }

        /// <summary>标题行：左标题+副标题，右侧时钟与在线通道汇总</summary>
        private Control BuildHeader()
        {
            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Color.Transparent;
            header.ColumnCount = 2;
            header.RowCount = 1;
            header.Margin = new Padding(0);
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 左：标题
            Panel left = new Panel();
            left.Dock = DockStyle.Fill;
            left.Margin = new Padding(0);

            Label title = new Label();
            title.Text = "主页面";
            title.AutoSize = true;
            title.Font = new Font("微软雅黑", 20F, FontStyle.Bold);
            title.ForeColor = ColorText;
            title.Location = new Point(0, 0);

            Label sub = new Label();
            sub.Text = "设备连接状况 · 运行日志总览";
            sub.AutoSize = true;
            sub.Font = new Font("微软雅黑", 9F);
            sub.ForeColor = ColorSub;
            sub.Location = new Point(5, 47);

            left.Controls.Add(title);
            left.Controls.Add(sub);

            // 右：时钟 + 汇总，一个靠上、一个靠下，不存在停靠顺序问题
            Panel right = new Panel();
            right.Dock = DockStyle.Fill;
            right.Margin = new Padding(0);

            _lblClock = new Label();
            _lblClock.Dock = DockStyle.Top;
            _lblClock.Height = 28;
            _lblClock.TextAlign = ContentAlignment.MiddleRight;
            _lblClock.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            _lblClock.ForeColor = ColorText;
            _lblClock.Text = "--";

            _lblSummary = new Label();
            _lblSummary.Dock = DockStyle.Bottom;
            _lblSummary.Height = 24;
            _lblSummary.TextAlign = ContentAlignment.MiddleRight;
            _lblSummary.Font = new Font("微软雅黑", 9F);
            _lblSummary.ForeColor = ColorSub;
            _lblSummary.Text = "通道在线 --/--";

            right.Controls.Add(_lblClock);
            right.Controls.Add(_lblSummary);

            header.Controls.Add(left, 0, 0);
            header.Controls.Add(right, 1, 0);
            return header;
        }

        /// <summary>设备卡片区：横向排列，宽度不够时出现横向滚动条</summary>
        private Control BuildDeviceArea()
        {
            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.BackColor = Color.Transparent;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            flow.Margin = new Padding(0, 0, 0, 8);
            flow.Padding = new Padding(0);

            _deviceFlow = flow;
            return flow;
        }

        /// <summary>
        /// 建四张通道卡。每个通道只提供两件事：
        /// 一个「当前状态」取值函数，一个「操作」按钮的点击处理，卡片外观统一在这里生成。
        /// </summary>
        private void BuildChannels()
        {
            FlowLayoutPanel flow = _deviceFlow;
            if (flow == null) return;

            _cards.Add(CreateCard(flow, "plc", "PLC 通讯", "PLC",
                () => ProbePlc(), "重连", OnPlcAction));

            _cards.Add(CreateCard(flow, "tcp", "TCP 监听", "Communication",
                () => ProbeTcp(), "重启监听", OnTcpAction));

            _cards.Add(CreateCard(flow, "db", "数据库", "Database",
                () => ProbeDatabase(), "检测连接", OnDatabaseAction));

            _cards.Add(CreateCard(flow, "cloud", "云智判接口", "Cloud",
                () => ProbeCloud(), "测试地址", OnCloudAction));
        }

        /// <summary>生成一张通道卡</summary>
        private ChannelCard CreateCard(FlowLayoutPanel parent, string key, string title, string category,
                                       Func<ChannelState> state, string actionText, EventHandler actionClick)
        {
            ChannelCard card = new ChannelCard();
            card.Key = key;
            card.Title = title;
            card.Category = category;
            card.State = state;

            Panel view = new Panel();
            view.Size = new Size(356, 158);
            view.BackColor = Color.White;
            view.Margin = new Padding(0, 0, 12, 0);
            view.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, view.ClientRectangle, ColorLine, ButtonBorderStyle.Solid);

            // 顶部主题色条
            Panel accent = new Panel();
            accent.Dock = DockStyle.Top;
            accent.Height = 3;
            accent.BackColor = ColorAccent;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("微软雅黑", 11.5F, FontStyle.Bold);
            lblTitle.ForeColor = ColorText;
            lblTitle.Location = new Point(16, 16);

            Label dot = new Label();
            dot.Text = "●";
            dot.AutoSize = true;
            dot.Font = new Font("微软雅黑", 11F);
            dot.ForeColor = ColorIdle;
            dot.Location = new Point(14, 46);

            Label lblStatus = new Label();
            lblStatus.Text = "检测中";
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            lblStatus.ForeColor = ColorSub;
            lblStatus.Location = new Point(34, 46);

            Label lblDetail = new Label();
            lblDetail.Text = string.Empty;
            lblDetail.AutoEllipsis = true;
            lblDetail.Size = new Size(324, 34);
            lblDetail.Font = new Font("微软雅黑", 8.5F);
            lblDetail.ForeColor = ColorSub;
            lblDetail.Location = new Point(16, 74);

            Button btnMute = CreateFlatButton("屏蔽", 108, 30, false);
            btnMute.Location = new Point(16, 114);

            Button btnAction = CreateFlatButton(actionText, 108, 30, true);
            btnAction.Location = new Point(232, 114);

            view.Controls.Add(lblTitle);
            view.Controls.Add(dot);
            view.Controls.Add(lblStatus);
            view.Controls.Add(lblDetail);
            view.Controls.Add(btnMute);
            view.Controls.Add(btnAction);
            view.Controls.Add(accent);
            accent.BringToFront();

            card.View = view;
            card.Accent = accent;
            card.Dot = dot;
            card.LblTitle = lblTitle;
            card.LblStatus = lblStatus;
            card.LblDetail = lblDetail;
            card.BtnMute = btnMute;
            card.BtnAction = btnAction;

            btnMute.Click += (s, e) => ToggleMute(card);
            btnAction.Click += actionClick;
            btnAction.Tag = card;

            parent.Controls.Add(view);
            return card;
        }

        /// <summary>扁平按钮：primary 为主操作（蓝底白字），否则为次要操作（白底描边）</summary>
        private static Button CreateFlatButton(string text, int width, int height, bool primary)
        {
            Button button = new Button();
            button.Text = text;
            button.Size = new Size(width, height);
            button.Font = new Font("微软雅黑", 9F);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = primary ? ColorAccent : Color.FromArgb(206, 214, 224);
            button.FlatAppearance.MouseOverBackColor = primary
                ? Color.FromArgb(0, 105, 180)
                : Color.FromArgb(240, 244, 249);
            button.BackColor = primary ? ColorAccent : Color.White;
            button.ForeColor = primary ? Color.White : ColorText;
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(0);
            return button;
        }

        /// <summary>日志区：上方筛选/工具栏，下方日志正文</summary>
        private Control BuildLogArea()
        {
            Panel box = new Panel();
            box.Dock = DockStyle.Fill;
            box.BackColor = Color.White;
            box.Margin = new Padding(0);
            box.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, box.ClientRectangle, ColorLine, ButtonBorderStyle.Solid);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.White;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.Padding = new Padding(0);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            #region 工具栏

            TableLayoutPanel toolbar = new TableLayoutPanel();
            toolbar.Dock = DockStyle.Fill;
            toolbar.BackColor = Color.FromArgb(250, 251, 253);
            toolbar.ColumnCount = 2;
            toolbar.RowCount = 1;
            toolbar.Margin = new Padding(0);
            toolbar.Padding = new Padding(10, 0, 10, 0);
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel left = new FlowLayoutPanel();
            left.Dock = DockStyle.Fill;
            left.BackColor = Color.Transparent;
            left.WrapContents = false;
            left.Margin = new Padding(0);
            left.Padding = new Padding(0);

            Label lblLogTitle = new Label();
            lblLogTitle.Text = "运行日志";
            lblLogTitle.AutoSize = true;
            lblLogTitle.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            lblLogTitle.ForeColor = ColorText;
            lblLogTitle.Margin = new Padding(0, 14, 12, 0);

            _cmbCategory = CreateComboBox(148);
            _cmbLevel = CreateComboBox(112);

            _cmbCategory.SelectedIndexChanged += (s, e) => { if (!_loadingFilters) LoadRecentLogs(); };
            _cmbLevel.SelectedIndexChanged += (s, e) => { if (!_loadingFilters) LoadRecentLogs(); };

            _chkAutoScroll = new CheckBox();
            _chkAutoScroll.Text = "自动滚动";
            _chkAutoScroll.AutoSize = true;
            _chkAutoScroll.Checked = true;
            _chkAutoScroll.Font = new Font("微软雅黑", 9F);
            _chkAutoScroll.ForeColor = ColorSub;
            _chkAutoScroll.Margin = new Padding(2, 13, 0, 0);

            left.Controls.Add(lblLogTitle);
            left.Controls.Add(_cmbCategory);
            left.Controls.Add(_cmbLevel);
            left.Controls.Add(_chkAutoScroll);

            FlowLayoutPanel right = new FlowLayoutPanel();
            right.AutoSize = true;
            right.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            right.BackColor = Color.Transparent;
            right.WrapContents = false;
            right.FlowDirection = FlowDirection.RightToLeft;
            right.Margin = new Padding(0);
            right.Anchor = AnchorStyles.Right;

            Button btnOpenDir = CreateFlatButton("打开日志目录", 110, 30, false);
            btnOpenDir.Margin = new Padding(8, 8, 0, 0);
            btnOpenDir.Click += OnOpenLogFolder;

            Button btnClear = CreateFlatButton("清空显示", 88, 30, false);
            btnClear.Margin = new Padding(8, 8, 0, 0);
            btnClear.Click += OnClearLog;

            Button btnRefresh = CreateFlatButton("刷新", 76, 30, false);
            btnRefresh.Margin = new Padding(8, 8, 0, 0);
            btnRefresh.Click += OnReloadLog;

            // RightToLeft：先加的靠最右，最终视觉顺序为 刷新 | 清空显示 | 打开日志目录
            right.Controls.Add(btnOpenDir);
            right.Controls.Add(btnClear);
            right.Controls.Add(btnRefresh);

            toolbar.Controls.Add(left, 0, 0);
            toolbar.Controls.Add(right, 1, 0);

            #endregion

            #region 日志正文

            Panel body = new Panel();
            body.Dock = DockStyle.Fill;
            body.BackColor = Color.White;
            body.Padding = new Padding(12, 4, 12, 10);
            body.Margin = new Padding(0);

            _rtbLog = new RichTextBox();
            _rtbLog.Dock = DockStyle.Fill;
            _rtbLog.BorderStyle = BorderStyle.None;
            _rtbLog.ReadOnly = true;
            _rtbLog.BackColor = Color.White;
            _rtbLog.ForeColor = ColorText;
            _rtbLog.Font = new Font("Consolas", 9.5F);
            _rtbLog.WordWrap = false;
            _rtbLog.ScrollBars = RichTextBoxScrollBars.Both;
            _rtbLog.DetectUrls = false;
            _rtbLog.HideSelection = true;

            body.Controls.Add(_rtbLog);

            #endregion

            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(body, 0, 1);
            box.Controls.Add(layout);
            return box;
        }

        private static ComboBox CreateComboBox(int width)
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FlatStyle = FlatStyle.Flat;
            combo.Font = new Font("微软雅黑", 9.5F);
            combo.Width = width;
            combo.Margin = new Padding(0, 11, 10, 0);
            return combo;
        }

        #endregion

        #region 通道状态

        /// <summary>PLC：连接是否可用</summary>
        private ChannelState ProbePlc()
        {
            ChannelState state = new ChannelState();
            bool online = false;
            try { online = S7PlcHelper.IsConnected(); } catch { }

            state.Online = online;
            state.Text = online ? "在线" : "离线";
            state.Color = online ? ColorOk : ColorError;

            if (!_settings.PlcEnabled)
            {
                state.Text = "已停用";
                state.Color = ColorIdle;
                state.Detail = "设置页已停用 PLC 通讯";
                return state;
            }

            string ip = string.IsNullOrWhiteSpace(_settings.PlcIp) ? "未配置 IP" : _settings.PlcIp;
            state.Detail = string.Format("S7 · {0} · Rack {1} / Slot {2}", ip, _settings.PlcRack, _settings.PlcSlot);
            return state;
        }

        /// <summary>TCP 监听：是否已建立客户端连接</summary>
        private ChannelState ProbeTcp()
        {
            ChannelState state = new ChannelState();
            int clients = 0;
            try { clients = TcpSocketHelper.GetConnectedClientCount(); } catch { }

            state.Online = clients > 0;
            state.Text = clients > 0 ? ("已连接 " + clients) : "等待接入";
            state.Color = clients > 0 ? ColorOk : ColorWarn;
            state.Detail = string.Format("监听 {0}:{1} · 当前客户端 {2} 个",
                _settings.ListenIp, _settings.ListenPort, clients);
            return state;
        }

        /// <summary>数据库：FreeSql 是否已初始化</summary>
        private ChannelState ProbeDatabase()
        {
            bool ready = false;
            try { ready = FreeSQLHelper.IsInitialized; } catch { }

            ChannelState state = new ChannelState();
            state.Online = ready;
            state.Text = ready ? "就绪" : "未就绪";
            state.Color = ready ? ColorOk : ColorError;
            state.Detail = ready ? "SQLite 3.db · FreeSql 已初始化" : "数据库未初始化，生产数据无法落库";
            return state;
        }

        /// <summary>云智判：只看配置是否启用、地址是否填写（不做实时探测，避免每次刷新都发请求）</summary>
        private ChannelState ProbeCloud()
        {
            ChannelState state = new ChannelState();
            bool configured = _settings.CloudEnabled && !string.IsNullOrWhiteSpace(_settings.CloudUrl);

            state.Online = configured;
            state.Text = configured ? "已启用" : "未启用";
            state.Color = configured ? ColorOk : ColorIdle;
            state.Detail = configured
                ? (_settings.CloudUrl + (_settings.CloudModel.Length > 0 ? " · " + _settings.CloudModel : string.Empty))
                : "未配置服务地址，可在「系统设置 → 云智判」中填写";
            return state;
        }

        /// <summary>每秒刷新四张卡片的状态灯与文字，并在状态变化时记一条日志</summary>
        private void RefreshCards()
        {
            if (IsDisposed) return;

            int online = 0;
            int total = 0;

            foreach (ChannelCard card in _cards)
            {
                ChannelState state;
                try { state = card.State(); }
                catch (Exception ex)
                {
                    state = new ChannelState { Text = "检测异常", Color = ColorError, Detail = ex.Message, Online = false };
                }

                // 状态变化写一条日志（屏蔽的通道不写，避免刷屏）
                if (!card.Muted && card.LastText != null && card.LastText != state.Text)
                {
                    LogHelper.Info(string.Format("{0} 状态变化：{1} → {2}（{3}）",
                        card.Title, card.LastText, state.Text, state.Detail), card.Category);
                }
                card.LastText = state.Text;

                ApplyCardVisual(card, state);

                total++;
                if (!card.Muted && state.Online) online++;
            }

            if (_lblSummary != null && !_lblSummary.IsDisposed)
                _lblSummary.Text = string.Format("通道在线 {0}/{1}", online, total);
        }

        /// <summary>把状态刷到卡片上；屏蔽状态下整体变灰</summary>
        private void ApplyCardVisual(ChannelCard card, ChannelState state)
        {
            if (card.View.IsDisposed) return;

            if (card.Muted)
            {
                card.Dot.ForeColor = ColorIdle;
                card.LblStatus.Text = "已屏蔽";
                card.LblStatus.ForeColor = ColorIdle;
                card.LblTitle.ForeColor = ColorIdle;
                card.LblDetail.ForeColor = ColorIdle;
                card.View.BackColor = Color.FromArgb(249, 250, 252);
                card.Accent.BackColor = ColorIdle;
            }
            else
            {
                card.Dot.ForeColor = state.Color;
                card.LblStatus.Text = state.Text;
                card.LblStatus.ForeColor = state.Color;
                card.LblTitle.ForeColor = ColorText;
                card.LblDetail.ForeColor = ColorSub;
                card.View.BackColor = Color.White;
                card.Accent.BackColor = ColorAccent;
            }

            card.LblDetail.Text = state.Detail;
        }

        /// <summary>
        /// 屏蔽 / 解除屏蔽。屏蔽后：卡片变灰、操作按钮禁用、状态变化不再记日志，
        /// 并且日志区会把该分类的日志过滤掉；解除后立即把该分类的近期日志补回来。
        /// </summary>
        private void ToggleMute(ChannelCard card)
        {
            card.Muted = !card.Muted;
            card.BtnMute.Text = card.Muted ? "解除屏蔽" : "屏蔽";
            card.BtnAction.Enabled = !card.Muted;

            LogHelper.Info(card.Muted
                ? "通道已屏蔽：" + card.Title
                : "通道已解除屏蔽：" + card.Title, "System");

            RefreshCards();
            LoadRecentLogs();
        }

        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            RefreshCards();
            UpdateClock();
        }

        private void UpdateClock()
        {
            if (_lblClock == null || _lblClock.IsDisposed) return;

            DateTime now = DateTime.Now;
            string[] week = { "周日", "周一", "周二", "周三", "周四", "周五", "周六" };
            _lblClock.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss} {1}", now, week[(int)now.DayOfWeek]);
        }

        #endregion

        #region 操作按钮

        /// <summary>PLC：断开（如果连着）再重新连接，连接参数沿用主窗体已初始化的那一套</summary>
        private async void OnPlcAction(object sender, EventArgs e)
        {
            ChannelCard card = FindCard(sender);
            if (card == null) return;

            Button button = card.BtnAction;
            string oldText = button.Text;

            button.Enabled = false;
            button.Text = "连接中...";
            LogHelper.Info("主页面发起 PLC 重连", "PLC");

            bool ok = false;
            try
            {
                ok = await Task.Run(() =>
                {
                    try
                    {
                        if (S7PlcHelper.IsConnected()) S7PlcHelper.Disconnect();
                        return S7PlcHelper.Connect();
                    }
                    catch { return false; }
                });
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "主页面 PLC 重连异常", "PLC");
            }

            button.Text = oldText;
            button.Enabled = !card.Muted;

            LogHelper.Info(ok ? "PLC 重连成功" : "PLC 重连失败，请检查 IP / 机架号 / 槽号与网络", "PLC");
            RefreshCards();
        }

        /// <summary>TCP：按当前配置停掉监听再重新启动，已连接的客户端会断开重连</summary>
        private async void OnTcpAction(object sender, EventArgs e)
        {
            ChannelCard card = FindCard(sender);
            if (card == null) return;

            Button button = card.BtnAction;
            string oldText = button.Text;

            button.Enabled = false;
            button.Text = "重启中...";
            LogHelper.Info("主页面重启 TCP 监听", "Communication");

            try
            {
                await Task.Run(() =>
                {
                    TcpSocketHelper.StopServer();
                    TcpSocketHelper.StartServer(_settings.ListenIp, _settings.ListenPort);
                });
                LogHelper.Info(string.Format("TCP 监听已重启：{0}:{1}", _settings.ListenIp, _settings.ListenPort), "Communication");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, string.Format("TCP 监听重启失败（{0}:{1}）", _settings.ListenIp, _settings.ListenPort), "Communication");
            }

            button.Text = oldText;
            button.Enabled = !card.Muted;
            RefreshCards();
        }

        /// <summary>数据库：执行一条 select 1 探活，确认连接还能用</summary>
        private async void OnDatabaseAction(object sender, EventArgs e)
        {
            ChannelCard card = FindCard(sender);
            if (card == null) return;

            Button button = card.BtnAction;
            string oldText = button.Text;

            button.Enabled = false;
            button.Text = "检测中...";

            object result = null;
            Exception error = null;
            try
            {
                await Task.Run(() =>
                {
                    try
                    {
                        if (FreeSQLHelper.IsInitialized) result = FreeSQLHelper.ExecuteScalar("select 1");
                    }
                    catch (Exception ex) { error = ex; }
                });
            }
            catch (Exception ex) { error = ex; }

            if (error != null)
                LogHelper.Error(error, "数据库探活失败", "Database");
            else if (result == null)
                LogHelper.Warn("数据库未初始化，探活跳过", "Database");
            else
                LogHelper.Info("数据库探活正常（select 1 = " + result + "）", "Database");

            button.Text = oldText;
            button.Enabled = !card.Muted;
            RefreshCards();
        }

        /// <summary>云智判：向配置的服务地址发一次 GET，验证网络与地址是否可用</summary>
        private async void OnCloudAction(object sender, EventArgs e)
        {
            ChannelCard card = FindCard(sender);
            if (card == null) return;

            if (string.IsNullOrWhiteSpace(_settings.CloudUrl))
            {
                MessageBox.Show(this, "尚未配置云智判服务地址，请到「系统设置 → 云智判」中填写。",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Button button = card.BtnAction;
            string oldText = button.Text;

            button.Enabled = false;
            button.Text = "测试中...";
            LogHelper.Info("主页面测试云智判地址：" + _settings.CloudUrl, "Cloud");

            string response = null;
            Exception error = null;
            try
            {
                string url = _settings.CloudUrl;
                await Task.Run(() =>
                {
                    try { response = HttpsHelper.Get(url); }
                    catch (Exception ex) { error = ex; }
                });
            }
            catch (Exception ex) { error = ex; }

            if (error != null)
                LogHelper.Error(error, "云智判地址测试失败", "Cloud");
            else
                LogHelper.Info("云智判地址可用，返回 " + (response == null ? "空" : response.Length + " 字符"), "Cloud");

            button.Text = oldText;
            button.Enabled = !card.Muted;
            RefreshCards();
        }

        private ChannelCard FindCard(object sender)
        {
            Button button = sender as Button;
            if (button == null) return null;

            ChannelCard card = button.Tag as ChannelCard;
            if (card != null) return card;

            foreach (ChannelCard item in _cards)
                if (item.BtnAction == button) return item;
            return null;
        }

        #endregion

        #region 日志读取

        /// <summary>当前分类下拉里选中的分类；空串表示「全部」</summary>
        private string SelectedCategory
        {
            get
            {
                if (_cmbCategory == null || _cmbCategory.SelectedItem == null) return string.Empty;
                ComboItem item = _cmbCategory.SelectedItem as ComboItem;
                return item == null ? string.Empty : item.Key;
            }
        }

        /// <summary>当前级别下拉里选中的级别；空串表示「全部」</summary>
        private string SelectedLevel
        {
            get
            {
                if (_cmbLevel == null || _cmbLevel.SelectedItem == null) return string.Empty;
                ComboItem item = _cmbLevel.SelectedItem as ComboItem;
                return item == null ? string.Empty : item.Key;
            }
        }

        /// <summary>分类下拉：先给固定分类，再补上日志目录里实际存在的其它分类</summary>
        private void ReloadCategoryItems()
        {
            if (_cmbCategory == null) return;

            string current = SelectedCategory;
            string currentLevel = SelectedLevel;

            _loadingFilters = true;
            _cmbCategory.Items.Clear();
            _cmbCategory.Items.Add(new ComboItem(string.Empty, "全部分类"));
            foreach (string category in CollectCategories())
                _cmbCategory.Items.Add(new ComboItem(category, GetCategoryDisplay(category)));

            _cmbLevel.Items.Clear();
            _cmbLevel.Items.Add(new ComboItem(string.Empty, "全部级别"));
            _cmbLevel.Items.Add(new ComboItem("INFO", "INFO"));
            _cmbLevel.Items.Add(new ComboItem("WARN", "WARN"));
            _cmbLevel.Items.Add(new ComboItem("ERROR", "ERROR"));

            SelectItem(_cmbCategory, current);
            SelectItem(_cmbLevel, currentLevel);
            _loadingFilters = false;
        }

        private static void SelectItem(ComboBox combo, string key)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                ComboItem item = combo.Items[i] as ComboItem;
                if (item != null && string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.SelectedIndex = 0;
        }

        /// <summary>固定分类（顺序即展示顺序）+ 日志目录下实际存在的分类</summary>
        private List<string> CollectCategories()
        {
            List<string> result = new List<string> { "PLC", "Communication", "Database", "Cloud", "System" };

            try
            {
                if (Directory.Exists(LogHelper.BaseLogRoot))
                {
                    foreach (string dir in Directory.GetDirectories(LogHelper.BaseLogRoot))
                    {
                        string name = Path.GetFileName(dir);
                        if (string.IsNullOrEmpty(name)) continue;

                        bool exists = false;
                        foreach (string item in result)
                            if (string.Equals(item, name, StringComparison.OrdinalIgnoreCase)) { exists = true; break; }

                        if (!exists) result.Add(name);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[HomePageUC] 枚举日志目录失败：" + ex.Message);
            }

            return result;
        }

        /// <summary>分类显示名，没登记过的分类直接显示原名</summary>
        private static string GetCategoryDisplay(string category)
        {
            switch (category.ToUpperInvariant())
            {
                case "PLC": return "PLC 通讯";
                case "COMMUNICATION": return "通讯";
                case "DATABASE": return "数据库";
                case "CLOUD": return "云智判";
                case "SYSTEM": return "系统";
                case "SETTINGS": return "配置";
                case "DEVICE": return "设备";
                case "BUSINESS": return "业务";
                case "UPLOAD": return "上传";
                default: return category;
            }
        }

        private static string GetTodayLogPath(string category)
        {
            string dirName = string.IsNullOrWhiteSpace(category) ? LogHelper.DefaultCategory : category;
            return Path.Combine(LogHelper.BaseLogRoot, dirName, DateTime.Now.ToString("yyyyMMdd") + ".log");
        }

        /// <summary>是否被某张卡片的屏蔽状态过滤掉</summary>
        private bool IsCategoryMuted(string category)
        {
            foreach (ChannelCard card in _cards)
            {
                if (card.Muted && string.Equals(card.Category, category, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 重新装载日志：清空界面，按当前分类回读每个分类今天的最后若干行，
        /// 合并后按时间排序显示，同时把增量游标定位到文件末尾。
        /// 用于进入页面、切换筛选、点「刷新」、解除屏蔽后补内容。
        /// </summary>
        private void LoadRecentLogs()
        {
            if (_rtbLog == null || _rtbLog.IsDisposed) return;

            _rtbLog.Clear();
            _cursors.Clear();

            string filterCategory = SelectedCategory;
            List<string> categories = filterCategory.Length > 0
                ? new List<string> { filterCategory }
                : CollectCategories();

            List<LogEntry> entries = new List<LogEntry>();

            foreach (string category in categories)
            {
                string path = GetTodayLogPath(category);
                if (!File.Exists(path)) continue;

                ParseLines(ReadTailLines(path, InitialLinesPerCategory), category, entries);

                try
                {
                    _cursors[category] = new LogCursor
                    {
                        Path = path,
                        Offset = new FileInfo(path).Length,
                        Pending = string.Empty
                    };
                }
                catch { }
            }

            entries.Sort((a, b) => a.Time.CompareTo(b.Time));

            List<LogEntry> visible = Filter(entries);
            RenderEntries(visible);

            if (visible.Count == 0)
                AppendHint("（暂无日志）");
        }

        /// <summary>按分类、级别、屏蔽状态过滤</summary>
        private List<LogEntry> Filter(List<LogEntry> entries)
        {
            string category = SelectedCategory;
            string level = SelectedLevel;
            List<LogEntry> result = new List<LogEntry>(entries.Count);

            foreach (LogEntry entry in entries)
            {
                if (category.Length > 0 && !string.Equals(entry.Category, category, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (level.Length > 0 && !string.Equals(entry.Level, level, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (IsCategoryMuted(entry.Category))
                    continue;

                result.Add(entry);
            }

            return result;
        }

        private void LogTimer_Tick(object sender, EventArgs e)
        {
            if (_rtbLog == null || _rtbLog.IsDisposed) return;

            List<LogEntry> fresh = new List<LogEntry>();
            foreach (string category in CollectCategories())
            {
                if (!File.Exists(GetTodayLogPath(category))) continue;
                fresh.AddRange(ReadAppended(category));
            }

            if (fresh.Count == 0) return;

            fresh.Sort((a, b) => a.Time.CompareTo(b.Time));
            RenderEntries(Filter(fresh));
        }

        /// <summary>
        /// 增量读取某个分类今天的日志：从上次位置继续读，只返回完整行。
        /// 末尾没有换行的半行先缓存起来，等下一个周期补齐再解析，避免出现截断的记录。
        /// </summary>
        private List<LogEntry> ReadAppended(string category)
        {
            List<LogEntry> result = new List<LogEntry>();
            string path = GetTodayLogPath(category);

            LogCursor cursor;
            if (!_cursors.TryGetValue(category, out cursor) ||
                !string.Equals(cursor.Path, path, StringComparison.OrdinalIgnoreCase))
            {
                cursor = new LogCursor { Path = path, Offset = 0, Pending = string.Empty };
                _cursors[category] = cursor;
            }

            try
            {
                long length = new FileInfo(path).Length;

                // 当天日志被清空或被人工替换：游标归零重读
                if (length < cursor.Offset)
                {
                    cursor.Offset = 0;
                    cursor.Pending = string.Empty;
                }
                if (length == cursor.Offset) return result;

                string text;
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    stream.Seek(cursor.Offset, SeekOrigin.Begin);
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        text = reader.ReadToEnd();
                        cursor.Offset = stream.Position;
                    }
                }

                string content = cursor.Pending + text;
                cursor.Pending = string.Empty;

                // 末尾不是换行，说明这条还没写完，留到下个周期
                if (!content.EndsWith("\n"))
                {
                    int lastBreak = content.LastIndexOf('\n');
                    if (lastBreak < 0)
                    {
                        cursor.Pending = content;
                        return result;
                    }
                    cursor.Pending = content.Substring(lastBreak + 1);
                    content = content.Substring(0, lastBreak + 1);
                }

                string[] lines = content.Replace("\r\n", "\n").Split('\n');
                List<string> buffer = new List<string>(lines.Length);
                foreach (string line in lines)
                    if (line.Length > 0) buffer.Add(line);

                ParseLines(buffer, category, result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[HomePageUC] 读取日志失败：" + ex.Message);
            }

            return result;
        }

        /// <summary>
        /// 解析日志行。标准行形如「2026-12-10 08:31:02.145 [ERROR] 内容」；
        /// 不以时间开头的行视为上一条的续行（异常堆栈就是这种），追加到上一条后面。
        /// </summary>
        private static void ParseLines(IEnumerable<string> lines, string category, List<LogEntry> output)
        {
            LogEntry current = null;

            foreach (string raw in lines)
            {
                string line = raw.TrimEnd('\r');
                if (line.Length == 0) continue;

                Match match = LineRegex.Match(line);
                if (match.Success)
                {
                    DateTime time;
                    if (!DateTime.TryParseExact(match.Groups["time"].Value, "yyyy-MM-dd HH:mm:ss.fff",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
                        time = DateTime.Now;

                    current = new LogEntry
                    {
                        Time = time,
                        Level = match.Groups["level"].Value,
                        Category = category,
                        Message = match.Groups["msg"].Value
                    };
                    output.Add(current);
                }
                else if (current != null)
                {
                    current.Message += Environment.NewLine + "        " + line.Trim();
                }
            }
        }

        /// <summary>读取文件最后若干行，大文件只从尾部 256KB 开始读</summary>
        private static List<string> ReadTailLines(string path, int maxLines)
        {
            List<string> result = new List<string>();

            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    long start = Math.Max(0, stream.Length - 256 * 1024);
                    stream.Seek(start, SeekOrigin.Begin);

                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        string text = reader.ReadToEnd();
                        string[] lines = text.Replace("\r\n", "\n").Split('\n');
                        int from = Math.Max(0, lines.Length - maxLines - 1);

                        for (int i = from; i < lines.Length; i++)
                            if (lines[i].Length > 0) result.Add(lines[i]);
                    }
                }
            }
            catch { }

            return result;
        }

        #endregion

        #region 日志渲染

        /// <summary>
        /// 追加渲染一批日志。勾选「自动滚动」时滚到最新；
        /// 没勾选时记住当前首行位置再恢复，保证边看历史边有新日志进来时视图不被顶走。
        /// </summary>
        private void RenderEntries(List<LogEntry> entries)
        {
            if (entries == null || entries.Count == 0) return;
            if (_rtbLog == null || _rtbLog.IsDisposed) return;

            bool keepPosition = _chkAutoScroll != null && !_chkAutoScroll.Checked;
            int anchor = 0;
            if (keepPosition)
            {
                try { anchor = _rtbLog.GetCharIndexFromPosition(new Point(2, 2)); }
                catch { keepPosition = false; }
            }

            _rtbLog.SuspendLayout();

            foreach (LogEntry entry in entries)
                AppendEntry(entry);

            TrimLog();

            if (keepPosition)
            {
                _rtbLog.Select(Math.Min(anchor, _rtbLog.TextLength), 0);
                _rtbLog.ScrollToCaret();
            }
            else
            {
                _rtbLog.SelectionStart = _rtbLog.TextLength;
                _rtbLog.SelectionLength = 0;
                _rtbLog.ScrollToCaret();
            }

            _rtbLog.ResumeLayout();
        }

        /// <summary>单行日志上色：时间灰、分类蓝、级别按级别配色、正文深色</summary>
        private void AppendEntry(LogEntry entry)
        {
            string message = entry.Message.Replace("\r\n", "\n").Replace("\n", Environment.NewLine + "        ");

            _rtbLog.SelectionStart = _rtbLog.TextLength;
            _rtbLog.SelectionLength = 0;

            _rtbLog.SelectionColor = ColorIdle;
            _rtbLog.AppendText(entry.Time.ToString("HH:mm:ss.fff") + "  ");

            _rtbLog.SelectionColor = Color.FromArgb(86, 132, 190);
            _rtbLog.AppendText("[" + GetCategoryDisplay(entry.Category) + "] ");

            _rtbLog.SelectionColor = GetLevelColor(entry.Level);
            _rtbLog.AppendText("[" + entry.Level + "] ");

            _rtbLog.SelectionColor = string.Equals(entry.Level, "ERROR", StringComparison.OrdinalIgnoreCase)
                ? ColorError : ColorText;
            _rtbLog.AppendText(message + Environment.NewLine);
        }

        private void AppendHint(string text)
        {
            _rtbLog.SelectionStart = _rtbLog.TextLength;
            _rtbLog.SelectionLength = 0;
            _rtbLog.SelectionColor = ColorIdle;
            _rtbLog.AppendText(text + Environment.NewLine);
        }

        private static Color GetLevelColor(string level)
        {
            switch ((level ?? string.Empty).ToUpperInvariant())
            {
                case "ERROR": return ColorError;
                case "WARN": return ColorWarn;
                case "INFO": return Color.FromArgb(46, 134, 222);
                default: return ColorIdle;
            }
        }

        /// <summary>日志太长时从前面裁掉一段，保证长时间运行也不卡</summary>
        private void TrimLog()
        {
            if (_rtbLog.TextLength <= MaxLogChars) return;

            int cut = _rtbLog.TextLength - KeepLogChars;
            int lineBreak = _rtbLog.Text.IndexOf('\n', cut);
            if (lineBreak < 0) return;

            _rtbLog.Select(0, lineBreak + 1);
            _rtbLog.SelectedText = string.Empty;
            _rtbLog.SelectionStart = _rtbLog.TextLength;
            _rtbLog.SelectionLength = 0;
        }

        #endregion

        #region 工具栏按钮

        private void OnReloadLog(object sender, EventArgs e)
        {
            try { _settings = RuntimeSettings.Load(); }
            catch (Exception ex) { LogHelper.Error(ex, "主页刷新配置失败", "System"); }

            ReloadCategoryItems();
            LoadRecentLogs();
            RefreshCards();
        }

        /// <summary>只清空界面，不动游标；新日志照常从当前位置继续进来</summary>
        private void OnClearLog(object sender, EventArgs e)
        {
            _rtbLog.Clear();
            AppendHint("（日志显示已清空，新日志会继续追加）");
        }

        private void OnOpenLogFolder(object sender, EventArgs e)
        {
            try
            {
                string root = LogHelper.BaseLogRoot;
                if (!Directory.Exists(root)) Directory.CreateDirectory(root);
                System.Diagnostics.Process.Start("explorer.exe", "\"" + root + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "打开日志目录失败：" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region 内部类型

        /// <summary>通道状态快照</summary>
        private sealed class ChannelState
        {
            public string Text = "--";
            public string Detail = string.Empty;
            public Color Color = ColorIdle;
            public bool Online;
        }

        /// <summary>一张通道卡的控件引用与运行状态</summary>
        private sealed class ChannelCard
        {
            public string Key;
            public string Title;
            public string Category;
            public Func<ChannelState> State;

            public Panel View;
            public Panel Accent;
            public Label Dot;
            public Label LblTitle;
            public Label LblStatus;
            public Label LblDetail;
            public Button BtnMute;
            public Button BtnAction;

            /// <summary>是否已屏蔽（只影响本页显示与提示）</summary>
            public bool Muted;

            /// <summary>上一次的状态文字，用来判断是否发生了变化</summary>
            public string LastText;
        }

        /// <summary>日志增量读取游标</summary>
        private sealed class LogCursor
        {
            public string Path;
            public long Offset;
            public string Pending;
        }

        /// <summary>一条解析后的日志</summary>
        private sealed class LogEntry
        {
            public DateTime Time;
            public string Level;
            public string Category;
            public string Message;
        }

        /// <summary>下拉框项：Key 为真实值，Text 为显示文字</summary>
        private sealed class ComboItem
        {
            public readonly string Key;
            public readonly string Text;

            public ComboItem(string key, string text)
            {
                Key = key;
                Text = text;
            }

            public override string ToString()
            {
                return Text;
            }
        }

        #endregion
    }
}