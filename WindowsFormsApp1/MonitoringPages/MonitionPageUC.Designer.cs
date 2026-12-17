namespace WindowsFormsApp1.MonitoringPages
{
    partial class MonitionPageUC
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
            this.OutputMonitoringbutton = new System.Windows.Forms.Button();
            this.InputMonitoringUCbutton = new System.Windows.Forms.Button();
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
            this.splitContainer1.Panel1.Controls.Add(this.OutputMonitoringbutton);
            this.splitContainer1.Panel1.Controls.Add(this.InputMonitoringUCbutton);
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Panel1.AutoScroll = true;
            this.splitContainer1.Panel1MinSize = 196;
            this.splitContainer1.Panel2MinSize = 320;
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 196;
            this.splitContainer1.TabIndex = 1;
            // 
            // OutputMonitoringbutton
            // 
            this.OutputMonitoringbutton.Location = new System.Drawing.Point(4, 79);
            this.OutputMonitoringbutton.Name = "OutputMonitoringbutton";
            this.OutputMonitoringbutton.Size = new System.Drawing.Size(172, 61);
            this.OutputMonitoringbutton.TabIndex = 1;
            this.OutputMonitoringbutton.Text = "输出监控";
            this.OutputMonitoringbutton.UseVisualStyleBackColor = true;
            // 
            // InputMonitoringUCbutton
            // 
            this.InputMonitoringUCbutton.Location = new System.Drawing.Point(4, 3);
            this.InputMonitoringUCbutton.Name = "InputMonitoringUCbutton";
            this.InputMonitoringUCbutton.Size = new System.Drawing.Size(172, 61);
            this.InputMonitoringUCbutton.TabIndex = 0;
            this.InputMonitoringUCbutton.Text = "输入监控";
            this.InputMonitoringUCbutton.UseVisualStyleBackColor = true;
            // 
            // MonitionPageUC
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Name = "MonitionPageUC";
            this.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button OutputMonitoringbutton;
        private System.Windows.Forms.Button InputMonitoringUCbutton;
    }
}
