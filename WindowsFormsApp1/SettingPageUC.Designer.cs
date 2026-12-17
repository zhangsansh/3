namespace WindowsFormsApp1
{
    partial class SettingPageUC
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
            this.CloudAIJudgmentUCbutton = new System.Windows.Forms.Button();
            this.ProcessParametersUCbutton = new System.Windows.Forms.Button();
            this.FilmNumberSettingsUCbutton = new System.Windows.Forms.Button();
            this.UploadSettingsUCbutton = new System.Windows.Forms.Button();
            this.CommunicationSettingsUCbutton = new System.Windows.Forms.Button();
            this.TimeSettingsUCbutton = new System.Windows.Forms.Button();
            this.PositionSpeedUCbutton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ResetSettingsbutton = new System.Windows.Forms.Button();
            this.SaveSettingsbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.CloudAIJudgmentUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.ProcessParametersUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.FilmNumberSettingsUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.UploadSettingsUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.CommunicationSettingsUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.TimeSettingsUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.PositionSpeedUCbutton);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel2);
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Panel1.AutoScroll = true;
            this.splitContainer1.Panel1MinSize = 196;
            this.splitContainer1.Panel2MinSize = 320;
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 196;
            this.splitContainer1.TabIndex = 1;
            // 
            // CloudAIJudgmentUCbutton
            // 
            this.CloudAIJudgmentUCbutton.Location = new System.Drawing.Point(4, 459);
            this.CloudAIJudgmentUCbutton.Name = "CloudAIJudgmentUCbutton";
            this.CloudAIJudgmentUCbutton.Size = new System.Drawing.Size(172, 61);
            this.CloudAIJudgmentUCbutton.TabIndex = 6;
            this.CloudAIJudgmentUCbutton.Text = "云智判";
            this.CloudAIJudgmentUCbutton.UseVisualStyleBackColor = true;
            // 
            // ProcessParametersUCbutton
            // 
            this.ProcessParametersUCbutton.Location = new System.Drawing.Point(4, 383);
            this.ProcessParametersUCbutton.Name = "ProcessParametersUCbutton";
            this.ProcessParametersUCbutton.Size = new System.Drawing.Size(172, 61);
            this.ProcessParametersUCbutton.TabIndex = 5;
            this.ProcessParametersUCbutton.Text = "工艺参数";
            this.ProcessParametersUCbutton.UseVisualStyleBackColor = true;
            // 
            // FilmNumberSettingsUCbutton
            // 
            this.FilmNumberSettingsUCbutton.Location = new System.Drawing.Point(4, 307);
            this.FilmNumberSettingsUCbutton.Name = "FilmNumberSettingsUCbutton";
            this.FilmNumberSettingsUCbutton.Size = new System.Drawing.Size(172, 61);
            this.FilmNumberSettingsUCbutton.TabIndex = 4;
            this.FilmNumberSettingsUCbutton.Text = "膜号设置";
            this.FilmNumberSettingsUCbutton.UseVisualStyleBackColor = true;
            // 
            // UploadSettingsUCbutton
            // 
            this.UploadSettingsUCbutton.Location = new System.Drawing.Point(4, 231);
            this.UploadSettingsUCbutton.Name = "UploadSettingsUCbutton";
            this.UploadSettingsUCbutton.Size = new System.Drawing.Size(172, 61);
            this.UploadSettingsUCbutton.TabIndex = 3;
            this.UploadSettingsUCbutton.Text = "上传设置";
            this.UploadSettingsUCbutton.UseVisualStyleBackColor = true;
            // 
            // CommunicationSettingsUCbutton
            // 
            this.CommunicationSettingsUCbutton.Location = new System.Drawing.Point(4, 155);
            this.CommunicationSettingsUCbutton.Name = "CommunicationSettingsUCbutton";
            this.CommunicationSettingsUCbutton.Size = new System.Drawing.Size(172, 61);
            this.CommunicationSettingsUCbutton.TabIndex = 2;
            this.CommunicationSettingsUCbutton.Text = "通讯设置";
            this.CommunicationSettingsUCbutton.UseVisualStyleBackColor = true;
            // 
            // TimeSettingsUCbutton
            // 
            this.TimeSettingsUCbutton.Location = new System.Drawing.Point(4, 79);
            this.TimeSettingsUCbutton.Name = "TimeSettingsUCbutton";
            this.TimeSettingsUCbutton.Size = new System.Drawing.Size(172, 61);
            this.TimeSettingsUCbutton.TabIndex = 1;
            this.TimeSettingsUCbutton.Text = "时间设置";
            this.TimeSettingsUCbutton.UseVisualStyleBackColor = true;
            // 
            // PositionSpeedUCbutton
            // 
            this.PositionSpeedUCbutton.Location = new System.Drawing.Point(4, 3);
            this.PositionSpeedUCbutton.Name = "PositionSpeedUCbutton";
            this.PositionSpeedUCbutton.Size = new System.Drawing.Size(172, 61);
            this.PositionSpeedUCbutton.TabIndex = 0;
            this.PositionSpeedUCbutton.Text = "位置速度";
            this.PositionSpeedUCbutton.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.SaveSettingsbutton);
            this.panel1.Controls.Add(this.ResetSettingsbutton);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 671);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1545, 100);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1545, 671);
            this.panel2.TabIndex = 1;
            // 
            // ResetSettingsbutton
            // 
            this.ResetSettingsbutton.Location = new System.Drawing.Point(346, 6);
            this.ResetSettingsbutton.Name = "ResetSettingsbutton";
            this.ResetSettingsbutton.Size = new System.Drawing.Size(206, 79);
            this.ResetSettingsbutton.TabIndex = 0;
            this.ResetSettingsbutton.Text = "重置";
            this.ResetSettingsbutton.UseVisualStyleBackColor = true;
            // 
            // SaveSettingsbutton
            // 
            this.SaveSettingsbutton.Location = new System.Drawing.Point(939, 6);
            this.SaveSettingsbutton.Name = "SaveSettingsbutton";
            this.SaveSettingsbutton.Size = new System.Drawing.Size(206, 79);
            this.SaveSettingsbutton.TabIndex = 1;
            this.SaveSettingsbutton.Text = "保存";
            this.SaveSettingsbutton.UseVisualStyleBackColor = true;
            // 
            // SettingPageUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Name = "SettingPageUC";
            this.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button CloudAIJudgmentUCbutton;
        private System.Windows.Forms.Button ProcessParametersUCbutton;
        private System.Windows.Forms.Button FilmNumberSettingsUCbutton;
        private System.Windows.Forms.Button UploadSettingsUCbutton;
        private System.Windows.Forms.Button CommunicationSettingsUCbutton;
        private System.Windows.Forms.Button TimeSettingsUCbutton;
        private System.Windows.Forms.Button PositionSpeedUCbutton;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button SaveSettingsbutton;
        private System.Windows.Forms.Button ResetSettingsbutton;
    }
}
