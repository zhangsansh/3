using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.MonitoringPages
{
    /// <summary>
    /// 实时监控页：演示页面接收主页面传参、对外暴露公开数据供其他页面读取、资源在关闭时释放。
    /// </summary>
    public class MonitorPage : PageBase
    {
        public override string PageKey { get { return "实时监控"; } }

        private readonly Timer _timer;
        private readonly Label _lblCount;
        private readonly Label _lblState;
        private readonly Label _lblParameter;
        private int _weldCount;

        public MonitorPage()
        {
            BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "实时监控";
            lblTitle.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 50, 66);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(32, 24);
            Controls.Add(lblTitle);

            _lblParameter = new Label();
            _lblParameter.AutoSize = true;
            _lblParameter.ForeColor = Color.Gray;
            _lblParameter.Location = new Point(36, 74);
            Controls.Add(_lblParameter);

            _lblState = new Label();
            _lblState.AutoSize = true;
            _lblState.ForeColor = Color.FromArgb(200, 120, 0);
            _lblState.Location = new Point(36, 106);
            _lblState.Text = "计数未启动";
            Controls.Add(_lblState);

            _lblCount = new Label();
            _lblCount.Text = "0";
            _lblCount.Font = new Font("微软雅黑", 48F, FontStyle.Bold);
            _lblCount.ForeColor = Color.FromArgb(0, 122, 204);
            _lblCount.AutoSize = true;
            _lblCount.Location = new Point(32, 140);
            Controls.Add(_lblCount);

            Label lblUnit = new Label();
            lblUnit.Text = "焊点";
            lblUnit.Font = new Font("微软雅黑", 12F);
            lblUnit.ForeColor = Color.Gray;
            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(160, 210);
            Controls.Add(lblUnit);

            Controls.Add(CreateButton("开始计数", 36, 300, OnStart));
            Controls.Add(CreateButton("暂停", 196, 300, OnStop));
            Controls.Add(CreateButton("清零", 356, 300, OnReset));

            _timer = new Timer();
            _timer.Interval = 500;
            _timer.Tick += Timer_Tick;
        }

        /// <summary>焊点计数（对外公开，供主页面或其他页面直接读取）。</summary>
        public int WeldCount
        {
            get { return _weldCount; }
        }

        /// <summary>最后一次从主页面 / 其他页面传入的参数。</summary>
        public string LastParameter { get; private set; }

        /// <summary>外部重置计数。</summary>
        public void ResetCounter()
        {
            _weldCount = 0;
            _lblCount.Text = "0";
        }

        /// <summary>外部设置计数。</summary>
        public void SetCounter(int value)
        {
            _weldCount = value < 0 ? 0 : value;
            _lblCount.Text = _weldCount.ToString();
        }

        private Button CreateButton(string text, int x, int y, EventHandler onClick)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(140, 40);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(0, 122, 204);
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.Click += onClick;
            return button;
        }

        private void OnStart(object sender, EventArgs e)
        {
            _timer.Start();
            _lblState.Text = "计数中…";
            Host.ShowStatus("监控页开始计数");
        }

        private void OnStop(object sender, EventArgs e)
        {
            _timer.Stop();
            _lblState.Text = "已暂停";
        }

        private void OnReset(object sender, EventArgs e)
        {
            ResetCounter();
            Host.ShowStatus("监控页计数已清零");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _weldCount++;
            _lblCount.Text = _weldCount.ToString();
        }

        protected override void OnPageLoad(object parameter)
        {
            _lblParameter.Text = parameter == null
                ? "未收到跳转参数"
                : "来自其他页面的参数：" + parameter;
        }

        protected override void OnPageEnter(object parameter)
        {
            LastParameter = parameter as string;
            _lblParameter.Text = parameter == null
                ? "未收到跳转参数"
                : "来自其他页面的参数：" + parameter;
        }

        // 离开页面时暂停计时，避免后台空跑
        protected override bool OnPageLeave()
        {
            _timer.Stop();
            _lblState.Text = "已暂停";
            return true;
        }

        protected override void OnPageClosed()
        {
            _timer.Stop();
            _timer.Dispose();
        }
    }
}