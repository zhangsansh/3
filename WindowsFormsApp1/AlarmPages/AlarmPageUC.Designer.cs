namespace WindowsFormsApp1.AlarmPages
{
    partial class AlarmPageUC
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
            this.AlarmNavigationUCbutton = new System.Windows.Forms.Button();
            this.OperationLogbutton = new System.Windows.Forms.Button();
            this.Top10AlarmsUCbutton = new System.Windows.Forms.Button();
            this.AlarmHistoryUCbutton = new System.Windows.Forms.Button();
            this.CurrentAlarmUCbutton = new System.Windows.Forms.Button();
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
            this.splitContainer1.Panel1.Controls.Add(this.AlarmNavigationUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.OperationLogbutton);
            this.splitContainer1.Panel1.Controls.Add(this.Top10AlarmsUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.AlarmHistoryUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.CurrentAlarmUCbutton);
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Panel1.AutoScroll = true;
            this.splitContainer1.Panel1MinSize = 196;
            this.splitContainer1.Panel2MinSize = 320;
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 196;
            this.splitContainer1.TabIndex = 1;
            // 
            // AlarmNavigationUCbutton
            // 
            this.AlarmNavigationUCbutton.Location = new System.Drawing.Point(4, 307);
            this.AlarmNavigationUCbutton.Name = "AlarmNavigationUCbutton";
            this.AlarmNavigationUCbutton.Size = new System.Drawing.Size(172, 61);
            this.AlarmNavigationUCbutton.TabIndex = 9;
            this.AlarmNavigationUCbutton.Text = "报警导航";
            this.AlarmNavigationUCbutton.UseVisualStyleBackColor = true;
            // 
            // OperationLogbutton
            // 
            this.OperationLogbutton.Location = new System.Drawing.Point(4, 231);
            this.OperationLogbutton.Name = "OperationLogbutton";
            this.OperationLogbutton.Size = new System.Drawing.Size(172, 61);
            this.OperationLogbutton.TabIndex = 8;
            this.OperationLogbutton.Text = "操作日志";
            this.OperationLogbutton.UseVisualStyleBackColor = true;
            // 
            // Top10AlarmsUCbutton
            // 
            this.Top10AlarmsUCbutton.Location = new System.Drawing.Point(4, 155);
            this.Top10AlarmsUCbutton.Name = "Top10AlarmsUCbutton";
            this.Top10AlarmsUCbutton.Size = new System.Drawing.Size(172, 61);
            this.Top10AlarmsUCbutton.TabIndex = 7;
            this.Top10AlarmsUCbutton.Text = "报警TOP10";
            this.Top10AlarmsUCbutton.UseVisualStyleBackColor = true;
            // 
            // AlarmHistoryUCbutton
            // 
            this.AlarmHistoryUCbutton.Location = new System.Drawing.Point(4, 79);
            this.AlarmHistoryUCbutton.Name = "AlarmHistoryUCbutton";
            this.AlarmHistoryUCbutton.Size = new System.Drawing.Size(172, 61);
            this.AlarmHistoryUCbutton.TabIndex = 6;
            this.AlarmHistoryUCbutton.Text = "报警历史";
            this.AlarmHistoryUCbutton.UseVisualStyleBackColor = true;
            // 
            // CurrentAlarmUCbutton
            // 
            this.CurrentAlarmUCbutton.Location = new System.Drawing.Point(4, 3);
            this.CurrentAlarmUCbutton.Name = "CurrentAlarmUCbutton";
            this.CurrentAlarmUCbutton.Size = new System.Drawing.Size(172, 61);
            this.CurrentAlarmUCbutton.TabIndex = 5;
            this.CurrentAlarmUCbutton.Text = "当前报警";
            this.CurrentAlarmUCbutton.UseVisualStyleBackColor = true;
            // 
            // AlarmPageUC
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Name = "AlarmPageUC";
            this.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button AlarmNavigationUCbutton;
        private System.Windows.Forms.Button OperationLogbutton;
        private System.Windows.Forms.Button Top10AlarmsUCbutton;
        private System.Windows.Forms.Button AlarmHistoryUCbutton;
        private System.Windows.Forms.Button CurrentAlarmUCbutton;
    }
}
