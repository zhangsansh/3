namespace WindowsFormsApp1.SettingPages
{
    partial class ProcessParametersUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        private void InitializeComponent()
        {
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblGroupRecipe = new System.Windows.Forms.Label();
            this.lblDefaultRecipe = new System.Windows.Forms.Label();
            this.txtDefaultRecipe = new System.Windows.Forms.TextBox();
            this.lblRecipeRule = new System.Windows.Forms.Label();
            this.txtRecipeRule = new System.Windows.Forms.TextBox();
            this.lblOverLimitHandle = new System.Windows.Forms.Label();
            this.cboOverLimitHandle = new System.Windows.Forms.ComboBox();
            this.lblVerifyReadback = new System.Windows.Forms.Label();
            this.chkVerifyReadback = new System.Windows.Forms.CheckBox();
            this.lblModifyPermission = new System.Windows.Forms.Label();
            this.cboModifyPermission = new System.Windows.Forms.ComboBox();
            this.lblModifyTrace = new System.Windows.Forms.Label();
            this.chkModifyTrace = new System.Windows.Forms.CheckBox();
            this.lblGroupParams = new System.Windows.Forms.Label();
            this.dgvParams = new System.Windows.Forms.DataGridView();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnAddParam = new System.Windows.Forms.Button();
            this.btnDelParam = new System.Windows.Forms.Button();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParams)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.AutoSize = true;
            this.tableLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 12;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.Size = new System.Drawing.Size(1100, 670);
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "工艺参数";
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "参数值必须落在上下限之内才会下发给 PLC；改动会记入留痕，投产前请确认单位与量程。";
            this.tableLayout.Controls.Add(this.lblHint, 0, 1);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            // 
            // lblGroupRecipe
            // 
            this.lblGroupRecipe.AutoSize = true;
            this.lblGroupRecipe.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupRecipe.Name = "lblGroupRecipe";
            this.lblGroupRecipe.Text = "配方与下发";
            this.tableLayout.Controls.Add(this.lblGroupRecipe, 0, 2);
            this.tableLayout.SetColumnSpan(this.lblGroupRecipe, 2);
            // 
            // lblDefaultRecipe
            // 
            this.lblDefaultRecipe.AutoSize = true;
            this.lblDefaultRecipe.Name = "lblDefaultRecipe";
            this.lblDefaultRecipe.Text = "默认配方";
            this.tableLayout.Controls.Add(this.lblDefaultRecipe, 0, 3);
            // 
            // txtDefaultRecipe
            // 
            this.txtDefaultRecipe.Name = "txtDefaultRecipe";
            this.txtDefaultRecipe.Size = new System.Drawing.Size(240, 25);
            this.tableLayout.Controls.Add(this.txtDefaultRecipe, 1, 3);
            // 
            // lblRecipeRule
            // 
            this.lblRecipeRule.AutoSize = true;
            this.lblRecipeRule.Name = "lblRecipeRule";
            this.lblRecipeRule.Text = "配方编号规则";
            this.tableLayout.Controls.Add(this.lblRecipeRule, 0, 4);
            // 
            // txtRecipeRule
            // 
            this.txtRecipeRule.Name = "txtRecipeRule";
            this.txtRecipeRule.Size = new System.Drawing.Size(240, 25);
            this.tableLayout.Controls.Add(this.txtRecipeRule, 1, 4);
            // 
            // lblOverLimitHandle
            // 
            this.lblOverLimitHandle.AutoSize = true;
            this.lblOverLimitHandle.Name = "lblOverLimitHandle";
            this.lblOverLimitHandle.Text = "参数超限处理";
            this.tableLayout.Controls.Add(this.lblOverLimitHandle, 0, 5);
            // 
            // cboOverLimitHandle
            // 
            this.cboOverLimitHandle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOverLimitHandle.Items.AddRange(new object[] { "警告并记录", "拒绝下发", "直接截断到限值" });
            this.cboOverLimitHandle.Name = "cboOverLimitHandle";
            this.cboOverLimitHandle.Size = new System.Drawing.Size(200, 25);
            this.tableLayout.Controls.Add(this.cboOverLimitHandle, 1, 5);
            // 
            // lblVerifyReadback
            // 
            this.lblVerifyReadback.AutoSize = true;
            this.lblVerifyReadback.Name = "lblVerifyReadback";
            this.lblVerifyReadback.Text = "下发校验回读";
            this.tableLayout.Controls.Add(this.lblVerifyReadback, 0, 6);
            // 
            // chkVerifyReadback
            // 
            this.chkVerifyReadback.AutoSize = true;
            this.chkVerifyReadback.Name = "chkVerifyReadback";
            this.chkVerifyReadback.Text = "启用";
            this.tableLayout.Controls.Add(this.chkVerifyReadback, 1, 6);
            // 
            // lblModifyPermission
            // 
            this.lblModifyPermission.AutoSize = true;
            this.lblModifyPermission.Name = "lblModifyPermission";
            this.lblModifyPermission.Text = "修改权限";
            this.tableLayout.Controls.Add(this.lblModifyPermission, 0, 7);
            // 
            // cboModifyPermission
            // 
            this.cboModifyPermission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModifyPermission.Items.AddRange(new object[] { "操作员及以上", "工程师及以上", "管理员" });
            this.cboModifyPermission.Name = "cboModifyPermission";
            this.cboModifyPermission.Size = new System.Drawing.Size(200, 25);
            this.tableLayout.Controls.Add(this.cboModifyPermission, 1, 7);
            // 
            // lblModifyTrace
            // 
            this.lblModifyTrace.AutoSize = true;
            this.lblModifyTrace.Name = "lblModifyTrace";
            this.lblModifyTrace.Text = "修改留痕";
            this.tableLayout.Controls.Add(this.lblModifyTrace, 0, 8);
            // 
            // chkModifyTrace
            // 
            this.chkModifyTrace.AutoSize = true;
            this.chkModifyTrace.Name = "chkModifyTrace";
            this.chkModifyTrace.Text = "启用";
            this.tableLayout.Controls.Add(this.chkModifyTrace, 1, 8);
            // 
            // lblGroupParams
            // 
            this.lblGroupParams.AutoSize = true;
            this.lblGroupParams.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupParams.Name = "lblGroupParams";
            this.lblGroupParams.Text = "参数列表";
            this.tableLayout.Controls.Add(this.lblGroupParams, 0, 9);
            this.tableLayout.SetColumnSpan(this.lblGroupParams, 2);
            // 
            // dgvParams
            // 
            this.dgvParams.AllowUserToAddRows = false;
            this.dgvParams.AllowUserToDeleteRows = false;
            this.dgvParams.AllowUserToResizeRows = false;
            this.dgvParams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvParams.BackgroundColor = System.Drawing.Color.White;
            this.dgvParams.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvParams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvParams.ColumnHeadersHeight = 30;
            this.dgvParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParams.MultiSelect = false;
            this.dgvParams.Name = "dgvParams";
            this.dgvParams.RowHeadersVisible = false;
            this.dgvParams.RowTemplate.Height = 26;
            this.dgvParams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableLayout.Controls.Add(this.dgvParams, 0, 10);
            this.tableLayout.SetColumnSpan(this.dgvParams, 2);
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnAddParam);
            this.panelButtons.Controls.Add(this.btnDelParam);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelButtons.Name = "panelButtons";
            this.tableLayout.Controls.Add(this.panelButtons, 0, 11);
            this.tableLayout.SetColumnSpan(this.panelButtons, 2);
            // 
            // btnAddParam
            // 
            this.btnAddParam.Location = new System.Drawing.Point(0, 0);
            this.btnAddParam.Name = "btnAddParam";
            this.btnAddParam.Size = new System.Drawing.Size(100, 30);
            this.btnAddParam.Text = "添加参数";
            this.btnAddParam.UseVisualStyleBackColor = true;
            // 
            // btnDelParam
            // 
            this.btnDelParam.Location = new System.Drawing.Point(110, 0);
            this.btnDelParam.Name = "btnDelParam";
            this.btnDelParam.Size = new System.Drawing.Size(100, 30);
            this.btnDelParam.Text = "删除选中";
            this.btnDelParam.UseVisualStyleBackColor = true;
            // 
            // ProcessParametersUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "ProcessParametersUC";
            this.Size = new System.Drawing.Size(1100, 700);
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParams)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupRecipe;
        private System.Windows.Forms.Label lblDefaultRecipe;
        private System.Windows.Forms.TextBox txtDefaultRecipe;
        private System.Windows.Forms.Label lblRecipeRule;
        private System.Windows.Forms.TextBox txtRecipeRule;
        private System.Windows.Forms.Label lblOverLimitHandle;
        private System.Windows.Forms.ComboBox cboOverLimitHandle;
        private System.Windows.Forms.Label lblVerifyReadback;
        private System.Windows.Forms.CheckBox chkVerifyReadback;
        private System.Windows.Forms.Label lblModifyPermission;
        private System.Windows.Forms.ComboBox cboModifyPermission;
        private System.Windows.Forms.Label lblModifyTrace;
        private System.Windows.Forms.CheckBox chkModifyTrace;
        private System.Windows.Forms.Label lblGroupParams;
        private System.Windows.Forms.DataGridView dgvParams;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAddParam;
        private System.Windows.Forms.Button btnDelParam;
    }
}
