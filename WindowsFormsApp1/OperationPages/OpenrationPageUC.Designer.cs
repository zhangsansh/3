namespace WindowsFormsApp1.OperationPages
{
    partial class OpenrationPageUC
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
            this.WeldingMachineUCbutton = new System.Windows.Forms.Button();
            this.PressureCurveUCbutton = new System.Windows.Forms.Button();
            this.OEEUCbutton = new System.Windows.Forms.Button();
            this.TraceUCbutton = new System.Windows.Forms.Button();
            this.MechanismOperationUCbutton = new System.Windows.Forms.Button();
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
            this.splitContainer1.Panel1.Controls.Add(this.WeldingMachineUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.PressureCurveUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.OEEUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.TraceUCbutton);
            this.splitContainer1.Panel1.Controls.Add(this.MechanismOperationUCbutton);
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Panel1.AutoScroll = true;
            this.splitContainer1.Panel1MinSize = 196;
            this.splitContainer1.Panel2MinSize = 320;
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 196;
            this.splitContainer1.TabIndex = 1;
            // 
            // WeldingMachineUCbutton
            // 
            this.WeldingMachineUCbutton.Location = new System.Drawing.Point(4, 307);
            this.WeldingMachineUCbutton.Name = "WeldingMachineUCbutton";
            this.WeldingMachineUCbutton.Size = new System.Drawing.Size(172, 61);
            this.WeldingMachineUCbutton.TabIndex = 4;
            this.WeldingMachineUCbutton.Text = "焊接机点击模组页面";
            this.WeldingMachineUCbutton.UseVisualStyleBackColor = true;
            // 
            // PressureCurveUCbutton
            // 
            this.PressureCurveUCbutton.Location = new System.Drawing.Point(4, 231);
            this.PressureCurveUCbutton.Name = "PressureCurveUCbutton";
            this.PressureCurveUCbutton.Size = new System.Drawing.Size(172, 61);
            this.PressureCurveUCbutton.TabIndex = 3;
            this.PressureCurveUCbutton.Text = "压力曲线操作页面";
            this.PressureCurveUCbutton.UseVisualStyleBackColor = true;
            // 
            // OEEUCbutton
            // 
            this.OEEUCbutton.Location = new System.Drawing.Point(4, 155);
            this.OEEUCbutton.Name = "OEEUCbutton";
            this.OEEUCbutton.Size = new System.Drawing.Size(172, 61);
            this.OEEUCbutton.TabIndex = 2;
            this.OEEUCbutton.Text = "SFC模组页面";
            this.OEEUCbutton.UseVisualStyleBackColor = true;
            // 
            // TraceUCbutton
            // 
            this.TraceUCbutton.Location = new System.Drawing.Point(4, 79);
            this.TraceUCbutton.Name = "TraceUCbutton";
            this.TraceUCbutton.Size = new System.Drawing.Size(172, 61);
            this.TraceUCbutton.TabIndex = 1;
            this.TraceUCbutton.Text = "Trace模组页面";
            this.TraceUCbutton.UseVisualStyleBackColor = true;
            // 
            // MechanismOperationUCbutton
            // 
            this.MechanismOperationUCbutton.Location = new System.Drawing.Point(4, 3);
            this.MechanismOperationUCbutton.Name = "MechanismOperationUCbutton";
            this.MechanismOperationUCbutton.Size = new System.Drawing.Size(172, 61);
            this.MechanismOperationUCbutton.TabIndex = 0;
            this.MechanismOperationUCbutton.Text = "机构模组操作页面";
            this.MechanismOperationUCbutton.UseVisualStyleBackColor = true;
            // 
            // OpenrationPageUC
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Name = "OpenrationPageUC";
            this.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button WeldingMachineUCbutton;
        private System.Windows.Forms.Button PressureCurveUCbutton;
        private System.Windows.Forms.Button OEEUCbutton;
        private System.Windows.Forms.Button TraceUCbutton;
        private System.Windows.Forms.Button MechanismOperationUCbutton;
    }
}
