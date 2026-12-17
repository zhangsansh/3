namespace WindowsFormsApp1.UserPages
{
    partial class UserPageUC
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.UserInformitionUCbutton = new System.Windows.Forms.Button();
            this.FingerprintEnrollmentUCbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.UserInformitionUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.FingerprintEnrollmentUCbutton);
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Panel1.AutoScroll = true;
            this.splitContainer1.Panel1MinSize = 196;
            this.splitContainer1.Panel2MinSize = 320;
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 196;
            this.splitContainer1.TabIndex = 1;
            // 
            // UserInformitionUCbutton
            // 
            this.UserInformitionUCbutton.Location = new System.Drawing.Point(4, 79);
            this.UserInformitionUCbutton.Name = "UserInformitionUCbutton";
            this.UserInformitionUCbutton.Size = new System.Drawing.Size(172, 61);
            this.UserInformitionUCbutton.TabIndex = 1;
            this.UserInformitionUCbutton.Text = "用户信息";
            this.UserInformitionUCbutton.UseVisualStyleBackColor = true;
            // 
            // FingerprintEnrollmentUCbutton
            // 
            this.FingerprintEnrollmentUCbutton.Location = new System.Drawing.Point(4, 3);
            this.FingerprintEnrollmentUCbutton.Name = "FingerprintEnrollmentUCbutton";
            this.FingerprintEnrollmentUCbutton.Size = new System.Drawing.Size(172, 61);
            this.FingerprintEnrollmentUCbutton.TabIndex = 0;
            this.FingerprintEnrollmentUCbutton.Text = "指纹登记";
            this.FingerprintEnrollmentUCbutton.UseVisualStyleBackColor = true;
            // 
            // UserPageUC
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Name = "UserPageUC";
            this.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button UserInformitionUCbutton;
        private System.Windows.Forms.Button FingerprintEnrollmentUCbutton;
    }
}
