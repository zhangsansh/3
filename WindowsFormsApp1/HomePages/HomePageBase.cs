using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Helper;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// HomePages 下 7 个功能页的统一骨架：
    ///
    ///  ┌──────────────────────────────────────────────┐
    ///  │ 大标题 + 副标题                    右侧信息区 │  72px
    ///  ├──────────────────────────────────────────────┤
    ///  │ 工具栏（筛选条件、查询/导出按钮）              │  46px
    ///  ├──────────────────────────────────────────────┤
    ///  │ 主体区（KPI 卡片 + 表格 + 图表，由子类填充）   │  自适应
    ///  ├──────────────────────────────────────────────┤
    ///  │ 状态栏：最近一次查询结果/异常提示               │  26px
    ///  └──────────────────────────────────────────────┘
    ///
    /// 子类只需要：在构造函数里往 <see cref="Body"/> 里加内容，
    /// 并重写 <see cref="OnPageLoad"/>（首次加载）与 <see cref="OnPageVisible"/>（每次切回来）。
    /// </summary>
    public class HomePageBase : UserControl
    {
        /// <summary>
        /// 无参构造：只给 VS 设计器用。
        ///
        /// Visual Studio 的 WinForms 设计器会 new 一个"基类实例"来搭设计画面，
        /// 如果基类是 abstract（或者没有公开无参构造），就会报
        /// "设计器必须创建类型 HomePageBase 的实例，但该类型已声明为抽象"，
        /// 页面在 IDE 里就打不开了。所以这里保留一个公开无参构造，
        /// 运行时走下面的 (title, subtitle) 构造，行为完全不受影响。
        /// </summary>
        public HomePageBase() : this("页面", string.Empty)
        {
        }

        /// <summary>页面根布局（4 行）</summary>
        protected readonly TableLayoutPanel Root;

        /// <summary>工具栏：子类往里加 ComboBox / DateTimePicker / 按钮</summary>
        protected readonly FlowLayoutPanel Toolbar;

        /// <summary>主体区：子类往里加 KPI、表格、图表</summary>
        protected readonly Panel Body;

        /// <summary>标题右侧区域（从右往左排）：放刷新时间、数据源提示等</summary>
        protected readonly FlowLayoutPanel HeaderRight;

        private readonly Label _lblStatus;
        private bool _loadedOnce;

        protected HomePageBase(string title, string subtitle)
        {
            Dock = DockStyle.Fill;
            BackColor = PageUi.PageBg;
            Font = PageUi.BodyFont;

            // ---------- 根布局 ----------
            Root = new TableLayoutPanel();
            Root.Dock = DockStyle.Fill;
            Root.BackColor = PageUi.PageBg;
            Root.Padding = new Padding(24, 14, 24, 10);
            Root.ColumnCount = 1;
            Root.RowCount = 4;
            Root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            Root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));    // 标题
            Root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));    // 工具栏
            Root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));    // 主体
            Root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));    // 状态栏

            // ---------- 标题行 ----------
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Color.Transparent;
            header.Margin = new Padding(0);

            HeaderRight = new FlowLayoutPanel();
            HeaderRight.Dock = DockStyle.Right;
            HeaderRight.Width = 360;
            HeaderRight.FlowDirection = FlowDirection.RightToLeft;
            HeaderRight.WrapContents = false;
            HeaderRight.BackColor = Color.Transparent;
            HeaderRight.Padding = new Padding(0, 8, 0, 0);
            header.Controls.Add(HeaderRight);

            Label lblTitle = PageUi.Title(title);
            Label lblSub = PageUi.Subtitle(subtitle);
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);

            // ---------- 工具栏 ----------
            Toolbar = new FlowLayoutPanel();
            Toolbar.Dock = DockStyle.Fill;
            Toolbar.BackColor = Color.Transparent;
            Toolbar.WrapContents = false;
            Toolbar.AutoScroll = true;
            Toolbar.Margin = new Padding(0);
            Toolbar.Padding = new Padding(0, 8, 0, 0);

            // ---------- 主体区 ----------
            Body = new Panel();
            Body.Dock = DockStyle.Fill;
            Body.BackColor = Color.Transparent;
            Body.Margin = new Padding(0, 6, 0, 0);

            // ---------- 状态栏 ----------
            _lblStatus = new Label();
            _lblStatus.Dock = DockStyle.Fill;
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            _lblStatus.Font = new Font("微软雅黑", 8.5F);
            _lblStatus.ForeColor = PageUi.SubColor;
            _lblStatus.BackColor = Color.Transparent;
            _lblStatus.Text = "就绪";

            Root.Controls.Add(header, 0, 0);
            Root.Controls.Add(Toolbar, 0, 1);
            Root.Controls.Add(Body, 0, 2);
            Root.Controls.Add(_lblStatus, 0, 3);
            Controls.Add(Root);

            Load += HomePageBase_Load;
            VisibleChanged += HomePageBase_VisibleChanged;
        }

        #region 生命周期

        /// <summary>是否在设计器里（设计态不查库、不启定时器，避免 IDE 卡顿或报错）</summary>
        protected static bool IsDesignTime
        {
            get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime; }
        }

        private void HomePageBase_Load(object sender, EventArgs e)
        {
            // 设计器里只摆样子，不执行真实业务逻辑
            if (IsDesignTime) return;

            // Load 可能因句柄重建再次触发，用标记保证首次加载逻辑只跑一次
            if (_loadedOnce) return;
            _loadedOnce = true;

            try
            {
                OnPageLoad();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "功能页首次加载失败：" + GetType().Name, "System");
                SetStatus("页面加载失败：" + ex.Message, true);
            }
        }

        private void HomePageBase_VisibleChanged(object sender, EventArgs e)
        {
            // 从别的页面切回来时刷新，保证看到的是最新数据（用户切回来就是要看新数据）
            if (IsDesignTime || !Visible || !_loadedOnce || IsDisposed) return;
            try
            {
                OnPageVisible();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "功能页刷新失败：" + GetType().Name, "System");
                SetStatus("刷新失败：" + ex.Message, true);
            }
        }

        /// <summary>首次加载（此时句柄已创建，可以取数据）</summary>
        protected virtual void OnPageLoad()
        {
        }

        /// <summary>每次切回本页时触发，默认什么都不做；有数据的页面建议重写它做一次刷新</summary>
        protected virtual void OnPageVisible()
        {
        }

        #endregion

        #region 公共辅助

        /// <summary>状态栏文字；error = true 显示为红色</summary>
        protected void SetStatus(string text, bool error = false)
        {
            if (_lblStatus.IsDisposed) return;
            _lblStatus.Text = text;
            _lblStatus.ForeColor = error ? PageUi.ErrorColor : PageUi.SubColor;
        }

        /// <summary>数据库是否已初始化（未启用数据库时页面要给出空状态而不是抛异常）</summary>
        protected bool DbReady
        {
            get { return FreeSQLHelper.IsInitialized; }
        }

        /// <summary>
        /// 检查数据库是否可用。返回 false 时状态栏已给出提示，调用方直接 return 即可。
        /// </summary>
        protected bool RequireDb()
        {
            if (DbReady) return true;
            SetStatus("数据库未初始化：请到【设置 - 通讯设置 - 数据库】启用数据库并测试连接。", true);
            return false;
        }

        /// <summary>
        /// 业务动作统一包裹：捕获异常 → 写日志 → 状态栏提示，绝不让异常冒泡到 WinForms 消息循环
        /// （否则现场看到的就是 .NET 的崩溃对话框）。
        /// </summary>
        /// <param name="actionName">动作名称，用于日志与提示，如 "查询OEE"</param>
        /// <param name="body">具体逻辑</param>
        protected void Guard(string actionName, Action body)
        {
            try
            {
                Cursor previous = Cursor;
                Cursor = Cursors.WaitCursor;
                try
                {
                    body();
                }
                finally
                {
                    Cursor = previous;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, actionName + "失败", "Database");
                SetStatus(actionName + "失败：" + ex.Message, true);
            }
        }

        /// <summary>给工具栏加一个日期选择器并返回它（统一宽度与格式）</summary>
        protected DateTimePicker AddDatePicker(string caption, DateTime value, int width)
        {
            Toolbar.Controls.Add(PageUi.Caption(caption));
            DateTimePicker picker = new DateTimePicker();
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy-MM-dd";
            picker.Value = value;
            picker.Width = width;
            picker.Font = PageUi.BodyFont;
            picker.Margin = new Padding(0, 4, 14, 0);
            Toolbar.Controls.Add(picker);
            return picker;
        }

        /// <summary>给工具栏加一个下拉框（外部自行填充 Items）</summary>
        protected ComboBox AddComboBox(string caption, int width)
        {
            Toolbar.Controls.Add(PageUi.Caption(caption));
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Width = width;
            combo.Font = PageUi.BodyFont;
            combo.Margin = new Padding(0, 5, 14, 0);
            Toolbar.Controls.Add(combo);
            return combo;
        }

        /// <summary>给工具栏加一个按钮并绑定点击事件</summary>
        protected Button AddToolButton(string text, int width, bool primary, EventHandler onClick)
        {
            Button btn = PageUi.FlatButton(text, width, primary);
            btn.Margin = new Padding(0, 5, 8, 0);
            if (onClick != null) btn.Click += onClick;
            Toolbar.Controls.Add(btn);
            return btn;
        }

        #endregion
    }
}