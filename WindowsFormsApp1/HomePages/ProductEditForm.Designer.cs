namespace WindowsFormsApp1.HomePages
{
    partial class ProductEditForm
    {
        /// <summary>必需的设计器变量。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理所有正在使用的资源。</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            this.labelCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnAutoCode = new System.Windows.Forms.Button();
            this.labelName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.labelSpec = new System.Windows.Forms.Label();
            this.txtSpec = new System.Windows.Forms.TextBox();
            this.labelMaterial = new System.Windows.Forms.Label();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.labelThickness = new System.Windows.Forms.Label();
            this.numThickness = new System.Windows.Forms.NumericUpDown();
            this.labelWeldLength = new System.Windows.Forms.Label();
            this.numWeldLength = new System.Windows.Forms.NumericUpDown();
            this.labelDrawing = new System.Windows.Forms.Label();
            this.txtDrawing = new System.Windows.Forms.TextBox();
            this.labelUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.labelRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.labelTip = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numThickness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeldLength)).BeginInit();
            this.SuspendLayout();
            // 
            // labelCode
            // 
            this.labelCode.AutoSize = true;
            this.labelCode.Location = new System.Drawing.Point(18, 22);
            this.labelCode.Name = "labelCode";
            this.labelCode.Size = new System.Drawing.Size(68, 17);
            this.labelCode.TabIndex = 0;
            this.labelCode.Text = "产品编码 *";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(108, 19);
            this.txtCode.MaxLength = 50;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(160, 23);
            this.txtCode.TabIndex = 1;
            // 
            // btnAutoCode
            // 
            this.btnAutoCode.Location = new System.Drawing.Point(274, 18);
            this.btnAutoCode.Name = "btnAutoCode";
            this.btnAutoCode.Size = new System.Drawing.Size(80, 26);
            this.btnAutoCode.TabIndex = 2;
            this.btnAutoCode.Text = "自动编号";
            this.btnAutoCode.UseVisualStyleBackColor = true;
            this.btnAutoCode.Click += new System.EventHandler(this.btnAutoCode_Click);
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(18, 58);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(68, 17);
            this.labelName.TabIndex = 3;
            this.labelName.Text = "产品名称 *";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(108, 55);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(246, 23);
            this.txtName.TabIndex = 4;
            // 
            // labelSpec
            // 
            this.labelSpec.AutoSize = true;
            this.labelSpec.Location = new System.Drawing.Point(18, 94);
            this.labelSpec.Name = "labelSpec";
            this.labelSpec.Size = new System.Drawing.Size(56, 17);
            this.labelSpec.TabIndex = 5;
            this.labelSpec.Text = "规格尺寸";
            // 
            // txtSpec
            // 
            this.txtSpec.Location = new System.Drawing.Point(108, 91);
            this.txtSpec.MaxLength = 100;
            this.txtSpec.Name = "txtSpec";
            this.txtSpec.Size = new System.Drawing.Size(246, 23);
            this.txtSpec.TabIndex = 6;
            // 
            // labelMaterial
            // 
            this.labelMaterial.AutoSize = true;
            this.labelMaterial.Location = new System.Drawing.Point(18, 130);
            this.labelMaterial.Name = "labelMaterial";
            this.labelMaterial.Size = new System.Drawing.Size(32, 17);
            this.labelMaterial.TabIndex = 7;
            this.labelMaterial.Text = "母材";
            // 
            // txtMaterial
            // 
            this.txtMaterial.Location = new System.Drawing.Point(108, 127);
            this.txtMaterial.MaxLength = 50;
            this.txtMaterial.Name = "txtMaterial";
            this.txtMaterial.Size = new System.Drawing.Size(120, 23);
            this.txtMaterial.TabIndex = 8;
            // 
            // labelThickness
            // 
            this.labelThickness.AutoSize = true;
            this.labelThickness.Location = new System.Drawing.Point(240, 130);
            this.labelThickness.Name = "labelThickness";
            this.labelThickness.Size = new System.Drawing.Size(44, 17);
            this.labelThickness.TabIndex = 9;
            this.labelThickness.Text = "板厚mm";
            // 
            // numThickness
            // 
            this.numThickness.DecimalPlaces = 2;
            this.numThickness.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numThickness.Location = new System.Drawing.Point(292, 127);
            this.numThickness.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numThickness.Name = "numThickness";
            this.numThickness.Size = new System.Drawing.Size(62, 23);
            this.numThickness.TabIndex = 10;
            // 
            // labelWeldLength
            // 
            this.labelWeldLength.AutoSize = true;
            this.labelWeldLength.Location = new System.Drawing.Point(18, 166);
            this.labelWeldLength.Name = "labelWeldLength";
            this.labelWeldLength.Size = new System.Drawing.Size(68, 17);
            this.labelWeldLength.TabIndex = 11;
            this.labelWeldLength.Text = "焊缝总长mm";
            // 
            // numWeldLength
            // 
            this.numWeldLength.DecimalPlaces = 1;
            this.numWeldLength.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numWeldLength.Location = new System.Drawing.Point(108, 163);
            this.numWeldLength.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numWeldLength.Name = "numWeldLength";
            this.numWeldLength.Size = new System.Drawing.Size(90, 23);
            this.numWeldLength.TabIndex = 12;
            // 
            // labelDrawing
            // 
            this.labelDrawing.AutoSize = true;
            this.labelDrawing.Location = new System.Drawing.Point(18, 202);
            this.labelDrawing.Name = "labelDrawing";
            this.labelDrawing.Size = new System.Drawing.Size(56, 17);
            this.labelDrawing.TabIndex = 13;
            this.labelDrawing.Text = "图号";
            // 
            // txtDrawing
            // 
            this.txtDrawing.Location = new System.Drawing.Point(108, 199);
            this.txtDrawing.MaxLength = 50;
            this.txtDrawing.Name = "txtDrawing";
            this.txtDrawing.Size = new System.Drawing.Size(160, 23);
            this.txtDrawing.TabIndex = 14;
            // 
            // labelUnit
            // 
            this.labelUnit.AutoSize = true;
            this.labelUnit.Location = new System.Drawing.Point(280, 202);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(32, 17);
            this.labelUnit.TabIndex = 15;
            this.labelUnit.Text = "单位";
            // 
            // txtUnit
            // 
            this.txtUnit.Location = new System.Drawing.Point(318, 199);
            this.txtUnit.MaxLength = 10;
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(36, 23);
            this.txtUnit.TabIndex = 16;
            this.txtUnit.Text = "件";
            // 
            // labelRemark
            // 
            this.labelRemark.AutoSize = true;
            this.labelRemark.Location = new System.Drawing.Point(18, 238);
            this.labelRemark.Name = "labelRemark";
            this.labelRemark.Size = new System.Drawing.Size(32, 17);
            this.labelRemark.TabIndex = 17;
            this.labelRemark.Text = "备注";
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(108, 235);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(246, 60);
            this.txtRemark.TabIndex = 18;
            // 
            // labelTip
            // 
            this.labelTip.AutoSize = true;
            this.labelTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelTip.Location = new System.Drawing.Point(18, 306);
            this.labelTip.Name = "labelTip";
            this.labelTip.Size = new System.Drawing.Size(320, 17);
            this.labelTip.TabIndex = 19;
            this.labelTip.Text = "带 * 为必填；产品编码不可重复，保存后可在右侧绑定配方。";
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(190, 336);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(78, 30);
            this.btnOk.TabIndex = 20;
            this.btnOk.Text = "保存";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(276, 336);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(78, 30);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ProductEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(376, 380);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.labelTip);
            this.Controls.Add(this.txtRemark);
            this.Controls.Add(this.labelRemark);
            this.Controls.Add(this.txtUnit);
            this.Controls.Add(this.labelUnit);
            this.Controls.Add(this.txtDrawing);
            this.Controls.Add(this.labelDrawing);
            this.Controls.Add(this.numWeldLength);
            this.Controls.Add(this.labelWeldLength);
            this.Controls.Add(this.numThickness);
            this.Controls.Add(this.labelThickness);
            this.Controls.Add(this.txtMaterial);
            this.Controls.Add(this.labelMaterial);
            this.Controls.Add(this.txtSpec);
            this.Controls.Add(this.labelSpec);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.btnAutoCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.labelCode);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "产品档案";
            ((System.ComponentModel.ISupportInitialize)(this.numThickness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeldLength)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnAutoCode;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label labelSpec;
        private System.Windows.Forms.TextBox txtSpec;
        private System.Windows.Forms.Label labelMaterial;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.Label labelThickness;
        private System.Windows.Forms.NumericUpDown numThickness;
        private System.Windows.Forms.Label labelWeldLength;
        private System.Windows.Forms.NumericUpDown numWeldLength;
        private System.Windows.Forms.Label labelDrawing;
        private System.Windows.Forms.TextBox txtDrawing;
        private System.Windows.Forms.Label labelUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label labelRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label labelTip;
    }
}
