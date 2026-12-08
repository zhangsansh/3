using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Framework;
using WindowsFormsApp1.MonitoringPages;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 首页：演示页面 → 主页面、页面 → 其他页面、共享数据 三种反向调用。
    /// </summary>
    public class HomePage : PageBase
    {
        public override string PageKey { get { return "首页"; } }

        private readonly Label _lblSession;
        private readonly TextBox _txtParameter;

        public HomePage()
        {
            BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "首页";
            lblTitle.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 50, 66);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(32, 24);
            Controls.Add(lblTitle);

            Label lblTip = new Label();
            lblTip.Text = "本页演示：页面与主页面、页面与页面之间的数据互相引用调用。";
            lblTip.AutoSize = true;
            lblTip.ForeColor = Color.Gray;
            lblTip.Location = new Point(36, 74);
            Controls.Add(lblTip);

            _lblSession = new Label();
            _lblSession.AutoSize = true;
            _lblSession.ForeColor = Color.FromArgb(0, 122, 204);
            _lblSession.Location = new Point(36, 108);
            Controls.Add(_lblSession);

            Label lblParam = new Label();
            lblParam.Text = "跳转参数：";
            lblParam.AutoSize = true;
            lblParam.Location = new Point(36, 154);
            Controls.Add(lblParam);

            _txtParameter = new TextBox();
            _txtParameter.Text = "工单 A20261204";
            _txtParameter.Location = new Point(122, 150);
            _txtParameter.Size = new Size(320, 28);
            Controls.Add(_txtParameter);

            Controls.Add(CreateButton("打开监控页并传参", 36, 200, OnOpenMonitor));
            Controls.Add(CreateButton("读取监控页数据", 236, 200, OnReadMonitor));
            Controls.Add(CreateButton("查看共享数据", 436, 200, OnShowSession));
        }

        private Button CreateButton(string text, int x, int y, EventHandler onClick)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(190, 40);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(0, 122, 204);
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.Click += onClick;
            return button;
        }

        // 页面 → 主页面：调用主页面导航，并把数据传给目标页面
        private void OnOpenMonitor(object sender, EventArgs e)
        {
            Host.ShowStatus("首页发起跳转：实时监控");
            Host.NavigateTo<MonitorPage>(_txtParameter.Text);
        }

        // 页面 → 其他页面：直接取已创建的页面实例并读取其公开数据（不会创建页面）
        private void OnReadMonitor(object sender, EventArgs e)
        {
            MonitorPage monitor = Host.Pages.Get<MonitorPage>();
            if (monitor == null)
            {
                Host.ShowStatus("监控页还没有打开过，没有可读取的数据");
                MessageBox.Show(this, "监控页尚未创建，请先打开一次。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Host.ShowStatus("从监控页读取到焊点计数：" + monitor.WeldCount);
            MessageBox.Show(this,
                string.Format("焊点计数：{0}\r\n最近接收的参数：{1}", monitor.WeldCount, monitor.LastParameter ?? "无"),
                "监控页数据", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 主页面 ↔ 页面的共享数据
        private void OnShowSession(object sender, EventArgs e)
        {
            AppSession session = Host.Session;
            MessageBox.Show(this,
                string.Format("设备：{0}\r\n产线：{1}\r\n用户：{2}\r\n可直接在“系统设置”页修改。",
                    session.DeviceName, session.LineName, session.UserName),
                "共享会话数据", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnPageEnter(object parameter)
        {
            RefreshSessionLabel();
            if (parameter != null) Host.ShowStatus("首页收到参数：" + parameter);
        }

        private void RefreshSessionLabel()
        {
            AppSession session = Host.Session;
            _lblSession.Text = string.Format("共享数据：设备 {0} ｜ 产线 {1} ｜ 用户 {2}",
                session.DeviceName, session.LineName, session.UserName);
        }
    }
}