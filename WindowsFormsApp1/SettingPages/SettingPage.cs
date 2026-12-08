using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 系统设置页：演示页面写入共享数据、主页面实时响应，以及“未保存不允许离开”的拦截。
    /// </summary>
    public class SettingPage : PageBase
    {
        public override string PageKey { get { return "系统设置"; } }

        private readonly TextBox _txtDeviceName;
        private readonly TextBox _txtLineName;
        private readonly Label _lblDirty;
        private bool _dirty;

        public SettingPage()
        {
            BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "系统设置";
            lblTitle.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 50, 66);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(32, 24);
            Controls.Add(lblTitle);

            Label lblTip = new Label();
            lblTip.Text = "修改后点“保存”写入共享数据，主页面状态栏会立即响应。";
            lblTip.AutoSize = true;
            lblTip.ForeColor = Color.Gray;
            lblTip.Location = new Point(36, 74);
            Controls.Add(lblTip);

            Label lblDevice = new Label();
            lblDevice.Text = "设备名称：";
            lblDevice.AutoSize = true;
            lblDevice.Location = new Point(36, 124);
            Controls.Add(lblDevice);

            _txtDeviceName = new TextBox();
            _txtDeviceName.Location = new Point(126, 120);
            _txtDeviceName.Size = new Size(300, 28);
            _txtDeviceName.TextChanged += MarkDirty;
            Controls.Add(_txtDeviceName);

            Label lblLine = new Label();
            lblLine.Text = "产线名称：";
            lblLine.AutoSize = true;
            lblLine.Location = new Point(36, 172);
            Controls.Add(lblLine);

            _txtLineName = new TextBox();
            _txtLineName.Location = new Point(126, 168);
            _txtLineName.Size = new Size(300, 28);
            _txtLineName.TextChanged += MarkDirty;
            Controls.Add(_txtLineName);

            _lblDirty = new Label();
            _lblDirty.AutoSize = true;
            _lblDirty.ForeColor = Color.Firebrick;
            _lblDirty.Location = new Point(36, 212);
            Controls.Add(_lblDirty);

            Button btnSave = new Button();
            btnSave.Text = "保存";
            btnSave.Location = new Point(126, 250);
            btnSave.Size = new Size(140, 40);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(0, 122, 204);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += OnSave;
            Controls.Add(btnSave);

            Button btnReset = new Button();
            btnReset.Text = "还原";
            btnReset.Location = new Point(286, 250);
            btnReset.Size = new Size(140, 40);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.BackColor = Color.FromArgb(108, 117, 125);
            btnReset.ForeColor = Color.White;
            btnReset.Cursor = Cursors.Hand;
            btnReset.Click += OnReset;
            Controls.Add(btnReset);
        }

        private void MarkDirty(object sender, EventArgs e)
        {
            _dirty = true;
            _lblDirty.Text = "有未保存的修改";
        }

        private void OnSave(object sender, EventArgs e)
        {
            Host.Session.DeviceName = _txtDeviceName.Text.Trim();
            Host.Session.LineName = _txtLineName.Text.Trim();
            _dirty = false;
            _lblDirty.Text = string.Empty;
            Host.ShowStatus("设置已保存");
        }

        private void OnReset(object sender, EventArgs e)
        {
            LoadFromSession();
            Host.ShowStatus("设置已还原");
        }

        private void LoadFromSession()
        {
            _txtDeviceName.Text = Host.Session.DeviceName;
            _txtLineName.Text = Host.Session.LineName;
            _dirty = false;
            _lblDirty.Text = string.Empty;
        }

        protected override void OnPageEnter(object parameter)
        {
            LoadFromSession();
        }

        // 有未保存修改时先确认，拒绝则本次切换/关闭被取消
        protected override bool OnPageLeave()
        {
            if (!_dirty) return true;

            DialogResult result = MessageBox.Show(this, "设置尚未保存，确定要离开吗？",
                "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return false;

            _dirty = false;
            return true;
        }
    }
}