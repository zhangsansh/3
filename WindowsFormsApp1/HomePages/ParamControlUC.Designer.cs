namespace WindowsFormsApp1.HomePages
{
    partial class ParamControlUC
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
        /// 设计器支持所需的方法 - 不要使用代码编辑器修改
        /// 此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.gridRecipes = new System.Windows.Forms.DataGridView();
            this.panelProduct = new System.Windows.Forms.Panel();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.labelProduct = new System.Windows.Forms.Label();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.gbProcess = new System.Windows.Forms.GroupBox();
            this.panelProcessScroll = new System.Windows.Forms.Panel();
            this.tableProcess = new System.Windows.Forms.TableLayoutPanel();
            this.gbMachine = new System.Windows.Forms.GroupBox();
            this.gridParam = new System.Windows.Forms.DataGridView();
            this.flowParamButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddParam = new System.Windows.Forms.Button();
            this.btnDelParam = new System.Windows.Forms.Button();
            this.panelSave = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblEditHint = new System.Windows.Forms.Label();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnNewRecipe = new System.Windows.Forms.Button();
            this.btnNewVersion = new System.Windows.Forms.Button();
            this.btnSetDefault = new System.Windows.Forms.Button();
            this.btnCompare = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReadPlc = new System.Windows.Forms.Button();
            this.btnWritePlc = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDataHint = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecipes)).BeginInit();
            this.panelProduct.SuspendLayout();
            this.gbProcess.SuspendLayout();
            this.panelProcessScroll.SuspendLayout();
            this.gbMachine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridParam)).BeginInit();
            this.flowParamButtons.SuspendLayout();
            this.panelSave.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelHeader.Controls.Add(this.labelDescription);
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.panelHeader.Size = new System.Drawing.Size(1200, 64);
            this.panelHeader.TabIndex = 0;
            // 
            // labelDescription
            // 
            this.labelDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelDescription.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelDescription.Location = new System.Drawing.Point(16, 38);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(1168, 18);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "按产品维护工艺配方与机台运行参数，支持版本比对、变更留痕与 PLC 下发";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTitle.Location = new System.Drawing.Point(16, 8);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1168, 30);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "参数管控";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.splitMain);
            this.panelContent.Controls.Add(this.flowToolbar);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // splitMain
            // 
            this.splitMain.BackColor = System.Drawing.Color.White;
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(12, 58);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.gridRecipes);
            this.splitMain.Panel1.Controls.Add(this.panelProduct);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.gbProcess);
            this.splitMain.Panel2.Controls.Add(this.gbMachine);
            this.splitMain.Panel2.Controls.Add(this.panelSave);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.splitMain.Size = new System.Drawing.Size(1176, 536);
            this.splitMain.SplitterDistance = 424;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // gridRecipes
            // 
            this.gridRecipes.AllowUserToAddRows = false;
            this.gridRecipes.AllowUserToDeleteRows = false;
            this.gridRecipes.AllowUserToOrderColumns = false;
            this.gridRecipes.AllowUserToResizeRows = false;
            this.gridRecipes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRecipes.BackgroundColor = System.Drawing.Color.White;
            this.gridRecipes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridRecipes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridRecipes.ColumnHeadersHeight = 32;
            this.gridRecipes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridRecipes.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridRecipes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRecipes.EnableHeadersVisualStyles = false;
            this.gridRecipes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridRecipes.Location = new System.Drawing.Point(0, 40);
            this.gridRecipes.MultiSelect = false;
            this.gridRecipes.Name = "gridRecipes";
            this.gridRecipes.ReadOnly = true;
            this.gridRecipes.RowHeadersVisible = false;
            this.gridRecipes.RowTemplate.Height = 30;
            this.gridRecipes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRecipes.Size = new System.Drawing.Size(421, 496);
            this.gridRecipes.TabIndex = 1;
            // 
            // panelProduct
            // 
            this.panelProduct.Controls.Add(this.btnAddProduct);
            this.panelProduct.Controls.Add(this.cboProduct);
            this.panelProduct.Controls.Add(this.labelProduct);
            this.panelProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProduct.Location = new System.Drawing.Point(0, 0);
            this.panelProduct.Name = "panelProduct";
            this.panelProduct.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.panelProduct.Size = new System.Drawing.Size(421, 40);
            this.panelProduct.TabIndex = 0;
            // 
            // cboProduct
            // 
            this.cboProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboProduct.FormattingEnabled = true;
            this.cboProduct.Location = new System.Drawing.Point(58, 6);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Size = new System.Drawing.Size(266, 25);
            this.cboProduct.TabIndex = 1;
            // 
            // labelProduct
            // 
            this.labelProduct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelProduct.Location = new System.Drawing.Point(0, 6);
            this.labelProduct.Name = "labelProduct";
            this.labelProduct.Size = new System.Drawing.Size(56, 25);
            this.labelProduct.TabIndex = 0;
            this.labelProduct.Text = "产品：";
            this.labelProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddProduct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddProduct.Location = new System.Drawing.Point(328, 4);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(90, 28);
            this.btnAddProduct.TabIndex = 2;
            this.btnAddProduct.Text = "新增产品";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            // 
            // gbProcess
            // 
            this.gbProcess.Controls.Add(this.panelProcessScroll);
            this.gbProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbProcess.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbProcess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gbProcess.Location = new System.Drawing.Point(3, 0);
            this.gbProcess.Name = "gbProcess";
            this.gbProcess.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.gbProcess.Size = new System.Drawing.Size(743, 312);
            this.gbProcess.TabIndex = 0;
            this.gbProcess.TabStop = false;
            this.gbProcess.Text = "工艺参数（产品配方）";
            // 
            // panelProcessScroll
            // 
            this.panelProcessScroll.AutoScroll = true;
            this.panelProcessScroll.Controls.Add(this.tableProcess);
            this.panelProcessScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelProcessScroll.Location = new System.Drawing.Point(8, 20);
            this.panelProcessScroll.Name = "panelProcessScroll";
            this.panelProcessScroll.Size = new System.Drawing.Size(727, 264);
            this.panelProcessScroll.TabIndex = 0;
            // 
            // tableProcess
            // 
            this.tableProcess.ColumnCount = 4;
            this.tableProcess.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tableProcess.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableProcess.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tableProcess.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableProcess.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableProcess.Location = new System.Drawing.Point(0, 0);
            this.tableProcess.Name = "tableProcess";
            this.tableProcess.RowCount = 9;
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableProcess.Size = new System.Drawing.Size(727, 306);
            this.tableProcess.TabIndex = 0;
            // 
            // gbMachine
            // 
            this.gbMachine.Controls.Add(this.gridParam);
            this.gbMachine.Controls.Add(this.flowParamButtons);
            this.gbMachine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbMachine.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbMachine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gbMachine.Location = new System.Drawing.Point(3, 312);
            this.gbMachine.Name = "gbMachine";
            this.gbMachine.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.gbMachine.Size = new System.Drawing.Size(743, 180);
            this.gbMachine.TabIndex = 1;
            this.gbMachine.TabStop = false;
            this.gbMachine.Text = "机台运行参数（键值表，可填 PLC 地址参与下发）";
            // 
            // gridParam
            // 
            this.gridParam.AllowUserToAddRows = false;
            this.gridParam.AllowUserToDeleteRows = false;
            this.gridParam.AllowUserToResizeRows = false;
            this.gridParam.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridParam.BackgroundColor = System.Drawing.Color.White;
            this.gridParam.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridParam.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridParam.ColumnHeadersHeight = 30;
            this.gridParam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridParam.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridParam.EnableHeadersVisualStyles = false;
            this.gridParam.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridParam.Location = new System.Drawing.Point(8, 54);
            this.gridParam.MultiSelect = false;
            this.gridParam.Name = "gridParam";
            this.gridParam.RowHeadersVisible = false;
            this.gridParam.RowTemplate.Height = 28;
            this.gridParam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridParam.Size = new System.Drawing.Size(727, 118);
            this.gridParam.TabIndex = 0;
            // 
            // flowParamButtons
            // 
            this.flowParamButtons.Controls.Add(this.btnAddParam);
            this.flowParamButtons.Controls.Add(this.btnDelParam);
            this.flowParamButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowParamButtons.Location = new System.Drawing.Point(8, 20);
            this.flowParamButtons.Name = "flowParamButtons";
            this.flowParamButtons.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.flowParamButtons.Size = new System.Drawing.Size(727, 34);
            this.flowParamButtons.TabIndex = 1;
            // 
            // btnAddParam
            // 
            this.btnAddParam.AutoSize = true;
            this.btnAddParam.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddParam.Location = new System.Drawing.Point(0, 2);
            this.btnAddParam.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAddParam.MinimumSize = new System.Drawing.Size(88, 28);
            this.btnAddParam.Name = "btnAddParam";
            this.btnAddParam.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnAddParam.Size = new System.Drawing.Size(88, 28);
            this.btnAddParam.TabIndex = 0;
            this.btnAddParam.Text = "增加一行";
            this.btnAddParam.UseVisualStyleBackColor = true;
            // 
            // btnDelParam
            // 
            this.btnDelParam.AutoSize = true;
            this.btnDelParam.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDelParam.Location = new System.Drawing.Point(96, 2);
            this.btnDelParam.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelParam.MinimumSize = new System.Drawing.Size(88, 28);
            this.btnDelParam.Name = "btnDelParam";
            this.btnDelParam.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnDelParam.Size = new System.Drawing.Size(88, 28);
            this.btnDelParam.TabIndex = 1;
            this.btnDelParam.Text = "删除选中行";
            this.btnDelParam.UseVisualStyleBackColor = true;
            // 
            // panelSave
            // 
            this.panelSave.Controls.Add(this.btnSave);
            this.panelSave.Controls.Add(this.lblEditHint);
            this.panelSave.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSave.Location = new System.Drawing.Point(3, 492);
            this.panelSave.Name = "panelSave";
            this.panelSave.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.panelSave.Size = new System.Drawing.Size(743, 44);
            this.panelSave.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(623, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "保存参数";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // lblEditHint
            // 
            this.lblEditHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEditHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblEditHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblEditHint.Location = new System.Drawing.Point(0, 6);
            this.lblEditHint.Name = "lblEditHint";
            this.lblEditHint.Size = new System.Drawing.Size(623, 38);
            this.lblEditHint.TabIndex = 0;
            this.lblEditHint.Text = "未选择配方：请在左侧选择配方，或点“新建配方”。";
            this.lblEditHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowToolbar
            // 
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.White;
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnNewRecipe);
            this.flowToolbar.Controls.Add(this.btnNewVersion);
            this.flowToolbar.Controls.Add(this.btnSetDefault);
            this.flowToolbar.Controls.Add(this.btnCompare);
            this.flowToolbar.Controls.Add(this.btnDelete);
            this.flowToolbar.Controls.Add(this.btnReadPlc);
            this.flowToolbar.Controls.Add(this.btnWritePlc);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowToolbar.Location = new System.Drawing.Point(12, 12);
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flowToolbar.Size = new System.Drawing.Size(1176, 46);
            this.flowToolbar.TabIndex = 1;
            this.flowToolbar.WrapContents = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(0, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(88, 30);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnNewRecipe
            // 
            this.btnNewRecipe.AutoSize = true;
            this.btnNewRecipe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnNewRecipe.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNewRecipe.Location = new System.Drawing.Point(96, 4);
            this.btnNewRecipe.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNewRecipe.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnNewRecipe.Name = "btnNewRecipe";
            this.btnNewRecipe.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnNewRecipe.Size = new System.Drawing.Size(88, 30);
            this.btnNewRecipe.TabIndex = 1;
            this.btnNewRecipe.Text = "新建配方";
            this.btnNewRecipe.UseVisualStyleBackColor = true;
            // 
            // btnNewVersion
            // 
            this.btnNewVersion.AutoSize = true;
            this.btnNewVersion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnNewVersion.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNewVersion.Location = new System.Drawing.Point(192, 4);
            this.btnNewVersion.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNewVersion.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnNewVersion.Name = "btnNewVersion";
            this.btnNewVersion.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnNewVersion.Size = new System.Drawing.Size(104, 30);
            this.btnNewVersion.TabIndex = 2;
            this.btnNewVersion.Text = "另存新版本";
            this.btnNewVersion.UseVisualStyleBackColor = true;
            // 
            // btnSetDefault
            // 
            this.btnSetDefault.AutoSize = true;
            this.btnSetDefault.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSetDefault.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSetDefault.Location = new System.Drawing.Point(304, 4);
            this.btnSetDefault.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSetDefault.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnSetDefault.Name = "btnSetDefault";
            this.btnSetDefault.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnSetDefault.Size = new System.Drawing.Size(88, 30);
            this.btnSetDefault.TabIndex = 3;
            this.btnSetDefault.Text = "设为默认";
            this.btnSetDefault.UseVisualStyleBackColor = true;
            // 
            // btnCompare
            // 
            this.btnCompare.AutoSize = true;
            this.btnCompare.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCompare.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCompare.Location = new System.Drawing.Point(400, 4);
            this.btnCompare.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCompare.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnCompare.Size = new System.Drawing.Size(116, 30);
            this.btnCompare.TabIndex = 4;
            this.btnCompare.Text = "对比默认配方";
            this.btnCompare.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.AutoSize = true;
            this.btnDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelete.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDelete.Location = new System.Drawing.Point(524, 4);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnDelete.Size = new System.Drawing.Size(88, 30);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "删除配方";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnReadPlc
            // 
            this.btnReadPlc.AutoSize = true;
            this.btnReadPlc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReadPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReadPlc.Location = new System.Drawing.Point(620, 4);
            this.btnReadPlc.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReadPlc.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnReadPlc.Name = "btnReadPlc";
            this.btnReadPlc.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnReadPlc.Size = new System.Drawing.Size(104, 30);
            this.btnReadPlc.TabIndex = 6;
            this.btnReadPlc.Text = "从 PLC 读取";
            this.btnReadPlc.UseVisualStyleBackColor = true;
            // 
            // btnWritePlc
            // 
            this.btnWritePlc.AutoSize = true;
            this.btnWritePlc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnWritePlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnWritePlc.Location = new System.Drawing.Point(732, 4);
            this.btnWritePlc.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnWritePlc.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnWritePlc.Name = "btnWritePlc";
            this.btnWritePlc.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnWritePlc.Size = new System.Drawing.Size(104, 30);
            this.btnWritePlc.TabIndex = 7;
            this.btnWritePlc.Text = "下发到 PLC";
            this.btnWritePlc.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.White;
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblDataHint);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(12, 594);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.panelStatus.Size = new System.Drawing.Size(1176, 30);
            this.panelStatus.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblStatus.Location = new System.Drawing.Point(4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(848, 30);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDataHint
            // 
            this.lblDataHint.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDataHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDataHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblDataHint.Location = new System.Drawing.Point(852, 0);
            this.lblDataHint.Name = "lblDataHint";
            this.lblDataHint.Size = new System.Drawing.Size(320, 30);
            this.lblDataHint.TabIndex = 1;
            this.lblDataHint.Text = "数据库未连接";
            this.lblDataHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ParamControlUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "ParamControlUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRecipes)).EndInit();
            this.panelProduct.ResumeLayout(false);
            this.gbProcess.ResumeLayout(false);
            this.panelProcessScroll.ResumeLayout(false);
            this.gbMachine.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridParam)).EndInit();
            this.flowParamButtons.ResumeLayout(false);
            this.flowParamButtons.PerformLayout();
            this.panelSave.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnNewRecipe;
        private System.Windows.Forms.Button btnNewVersion;
        private System.Windows.Forms.Button btnSetDefault;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReadPlc;
        private System.Windows.Forms.Button btnWritePlc;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView gridRecipes;
        private System.Windows.Forms.Panel panelProduct;
        private System.Windows.Forms.Label labelProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.GroupBox gbProcess;
        private System.Windows.Forms.Panel panelProcessScroll;
        private System.Windows.Forms.TableLayoutPanel tableProcess;
        private System.Windows.Forms.GroupBox gbMachine;
        private System.Windows.Forms.FlowLayoutPanel flowParamButtons;
        private System.Windows.Forms.Button btnAddParam;
        private System.Windows.Forms.Button btnDelParam;
        private System.Windows.Forms.DataGridView gridParam;
        private System.Windows.Forms.Panel panelSave;
        private System.Windows.Forms.Label lblEditHint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDataHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
