namespace WindowsFormsApp1.HomePages
{
    partial class VKMainUC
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.groupTask = new System.Windows.Forms.GroupBox();
            this.dgvTask = new System.Windows.Forms.DataGridView();
            this.colTaskNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskRecipe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskStation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskPlan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskFinished = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskOk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskNg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskProgress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaskCreate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelTaskSummary = new System.Windows.Forms.Label();
            this.panelTaskTop = new System.Windows.Forms.Panel();
            this.btnTaskRefresh = new System.Windows.Forms.Button();
            this.btnTerminate = new System.Windows.Forms.Button();
            this.btnFinish = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.labelQty = new System.Windows.Forms.Label();
            this.comboStation = new System.Windows.Forms.ComboBox();
            this.labelStation = new System.Windows.Forms.Label();
            this.lblSelProduct = new System.Windows.Forms.Label();
            this.splitTop = new System.Windows.Forms.SplitContainer();
            this.groupProduct = new System.Windows.Forms.GroupBox();
            this.dgvProduct = new System.Windows.Forms.DataGridView();
            this.colPCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPSpec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPMaterial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPThickness = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPWeldLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelProductTools = new System.Windows.Forms.Panel();
            this.btnRefreshProduct = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnQuery = new System.Windows.Forms.Button();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.groupRecipe = new System.Windows.Forms.GroupBox();
            this.dgvParam = new System.Windows.Forms.DataGridView();
            this.colParamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParamKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParamValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParamUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParamSort = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelRecipeSummary = new System.Windows.Forms.Label();
            this.panelRecipeTop = new System.Windows.Forms.Panel();
            this.comboRecipe = new System.Windows.Forms.ComboBox();
            this.labelRecipeTitle = new System.Windows.Forms.Label();
            this.labelPlaceholder = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.groupTask.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTask)).BeginInit();
            this.panelTaskTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitTop)).BeginInit();
            this.splitTop.Panel1.SuspendLayout();
            this.splitTop.Panel2.SuspendLayout();
            this.splitTop.SuspendLayout();
            this.groupProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).BeginInit();
            this.panelProductTools.SuspendLayout();
            this.groupRecipe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParam)).BeginInit();
            this.panelRecipeTop.SuspendLayout();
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
            this.panelHeader.Padding = new System.Windows.Forms.Padding(16, 6, 16, 6);
            this.panelHeader.Size = new System.Drawing.Size(1030, 56);
            this.panelHeader.TabIndex = 0;
            // 
            // labelDescription
            // 
            this.labelDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelDescription.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelDescription.Location = new System.Drawing.Point(16, 34);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(998, 16);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "产品档案（tb_product）· 配方与参数（tb_recipe / tb_recipe_param）· 生产工单生成与回写（tb_weld_task）";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTitle.Location = new System.Drawing.Point(16, 6);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(998, 28);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "VK主页面 · 产品与生产";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.groupTask);
            this.panelContent.Controls.Add(this.splitTop);
            this.panelContent.Controls.Add(this.labelPlaceholder);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 56);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(8, 8, 8, 6);
            this.panelContent.Size = new System.Drawing.Size(1030, 465);
            this.panelContent.TabIndex = 1;
            // 
            // groupTask
            // 
            this.groupTask.Controls.Add(this.dgvTask);
            this.groupTask.Controls.Add(this.labelTaskSummary);
            this.groupTask.Controls.Add(this.panelTaskTop);
            this.groupTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupTask.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupTask.Location = new System.Drawing.Point(8, 256);
            this.groupTask.Name = "groupTask";
            this.groupTask.Size = new System.Drawing.Size(1014, 206);
            this.groupTask.TabIndex = 2;
            this.groupTask.TabStop = false;
            this.groupTask.Text = "生产工单（tb_weld_task）· 按 产品 + 配方 + 工位 生成，开始 / 完工 / 终止即时回写状态";
            // 
            // dgvTask
            // 
            this.dgvTask.AllowUserToAddRows = false;
            this.dgvTask.AutoGenerateColumns = false;
            this.dgvTask.AllowUserToDeleteRows = false;
            this.dgvTask.AllowUserToResizeRows = false;
            this.dgvTask.BackgroundColor = System.Drawing.Color.White;
            this.dgvTask.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvTask.ColumnHeadersHeight = 26;
            this.dgvTask.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTask.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTaskNo,
            this.colTaskProduct,
            this.colTaskRecipe,
            this.colTaskStation,
            this.colTaskPlan,
            this.colTaskFinished,
            this.colTaskOk,
            this.colTaskNg,
            this.colTaskProgress,
            this.colTaskStatus,
            this.colTaskCreate});
            this.dgvTask.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(226)))), ((int)(((byte)(255)))));
            this.dgvTask.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.dgvTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTask.EnableHeadersVisualStyles = false;
            this.dgvTask.Location = new System.Drawing.Point(3, 81);
            this.dgvTask.MultiSelect = false;
            this.dgvTask.Name = "dgvTask";
            this.dgvTask.ReadOnly = true;
            this.dgvTask.RowHeadersVisible = false;
            this.dgvTask.RowTemplate.Height = 22;
            this.dgvTask.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTask.Size = new System.Drawing.Size(1008, 101);
            this.dgvTask.TabIndex = 1;
            this.dgvTask.SelectionChanged += new System.EventHandler(this.dgvTask_SelectionChanged);
            // 
            // colTaskNo
            // 
            this.colTaskNo.HeaderText = "工单号";
            this.colTaskNo.Name = "colTaskNo";
            this.colTaskNo.DataPropertyName = "TaskNo";
            this.colTaskNo.ReadOnly = true;
            this.colTaskNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskNo.Width = 130;
            // 
            // colTaskProduct
            // 
            this.colTaskProduct.HeaderText = "产品";
            this.colTaskProduct.Name = "colTaskProduct";
            this.colTaskProduct.DataPropertyName = "ProductName";
            this.colTaskProduct.ReadOnly = true;
            this.colTaskProduct.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskProduct.Width = 120;
            // 
            // colTaskRecipe
            // 
            this.colTaskRecipe.HeaderText = "配方";
            this.colTaskRecipe.Name = "colTaskRecipe";
            this.colTaskRecipe.DataPropertyName = "RecipeName";
            this.colTaskRecipe.ReadOnly = true;
            this.colTaskRecipe.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskRecipe.Width = 130;
            // 
            // colTaskStation
            // 
            this.colTaskStation.HeaderText = "工位";
            this.colTaskStation.Name = "colTaskStation";
            this.colTaskStation.DataPropertyName = "StationName";
            this.colTaskStation.ReadOnly = true;
            this.colTaskStation.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskStation.Width = 90;
            // 
            // colTaskPlan
            // 
            this.colTaskPlan.HeaderText = "计划";
            this.colTaskPlan.Name = "colTaskPlan";
            this.colTaskPlan.DataPropertyName = "PlanQty";
            this.colTaskPlan.ReadOnly = true;
            this.colTaskPlan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskPlan.Width = 55;
            // 
            // colTaskFinished
            // 
            this.colTaskFinished.HeaderText = "完成";
            this.colTaskFinished.Name = "colTaskFinished";
            this.colTaskFinished.DataPropertyName = "FinishedQty";
            this.colTaskFinished.ReadOnly = true;
            this.colTaskFinished.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskFinished.Width = 55;
            // 
            // colTaskOk
            // 
            this.colTaskOk.HeaderText = "良品";
            this.colTaskOk.Name = "colTaskOk";
            this.colTaskOk.DataPropertyName = "OkQty";
            this.colTaskOk.ReadOnly = true;
            this.colTaskOk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskOk.Width = 55;
            // 
            // colTaskNg
            // 
            this.colTaskNg.HeaderText = "不良";
            this.colTaskNg.Name = "colTaskNg";
            this.colTaskNg.DataPropertyName = "NgQty";
            this.colTaskNg.ReadOnly = true;
            this.colTaskNg.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskNg.Width = 55;
            // 
            // colTaskProgress
            // 
            this.colTaskProgress.HeaderText = "进度";
            this.colTaskProgress.Name = "colTaskProgress";
            this.colTaskProgress.DataPropertyName = "ProgressText";
            this.colTaskProgress.ReadOnly = true;
            this.colTaskProgress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskProgress.Width = 65;
            // 
            // colTaskStatus
            // 
            this.colTaskStatus.HeaderText = "状态";
            this.colTaskStatus.Name = "colTaskStatus";
            this.colTaskStatus.DataPropertyName = "StatusText";
            this.colTaskStatus.ReadOnly = true;
            this.colTaskStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTaskStatus.Width = 75;
            // 
            // colTaskCreate
            // 
            this.colTaskCreate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTaskCreate.HeaderText = "创建时间";
            this.colTaskCreate.Name = "colTaskCreate";
            this.colTaskCreate.DataPropertyName = "CreateTime";
            this.colTaskCreate.ReadOnly = true;
            this.colTaskCreate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // labelTaskSummary
            // 
            this.labelTaskSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelTaskSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(103)))), ((int)(((byte)(110)))));
            this.labelTaskSummary.Location = new System.Drawing.Point(3, 182);
            this.labelTaskSummary.Name = "labelTaskSummary";
            this.labelTaskSummary.Size = new System.Drawing.Size(1008, 21);
            this.labelTaskSummary.TabIndex = 2;
            this.labelTaskSummary.Text = "工单统计：--";
            this.labelTaskSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTaskTop
            // 
            this.panelTaskTop.Controls.Add(this.btnTaskRefresh);
            this.panelTaskTop.Controls.Add(this.btnTerminate);
            this.panelTaskTop.Controls.Add(this.btnFinish);
            this.panelTaskTop.Controls.Add(this.btnStart);
            this.panelTaskTop.Controls.Add(this.btnGenerate);
            this.panelTaskTop.Controls.Add(this.numQty);
            this.panelTaskTop.Controls.Add(this.labelQty);
            this.panelTaskTop.Controls.Add(this.comboStation);
            this.panelTaskTop.Controls.Add(this.labelStation);
            this.panelTaskTop.Controls.Add(this.lblSelProduct);
            this.panelTaskTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTaskTop.Location = new System.Drawing.Point(3, 21);
            this.panelTaskTop.Name = "panelTaskTop";
            this.panelTaskTop.Size = new System.Drawing.Size(1008, 60);
            this.panelTaskTop.TabIndex = 0;
            // 
            // btnTaskRefresh
            // 
            this.btnTaskRefresh.Location = new System.Drawing.Point(556, 33);
            this.btnTaskRefresh.Name = "btnTaskRefresh";
            this.btnTaskRefresh.Size = new System.Drawing.Size(82, 26);
            this.btnTaskRefresh.TabIndex = 9;
            this.btnTaskRefresh.Text = "刷新工单";
            this.btnTaskRefresh.UseVisualStyleBackColor = true;
            this.btnTaskRefresh.Click += new System.EventHandler(this.btnTaskRefresh_Click);
            // 
            // btnTerminate
            // 
            this.btnTerminate.Location = new System.Drawing.Point(470, 33);
            this.btnTerminate.Name = "btnTerminate";
            this.btnTerminate.Size = new System.Drawing.Size(82, 26);
            this.btnTerminate.TabIndex = 8;
            this.btnTerminate.Text = "终止";
            this.btnTerminate.UseVisualStyleBackColor = true;
            this.btnTerminate.Click += new System.EventHandler(this.btnTerminate_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.Location = new System.Drawing.Point(384, 33);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(82, 26);
            this.btnFinish.TabIndex = 7;
            this.btnFinish.Text = "完工";
            this.btnFinish.UseVisualStyleBackColor = true;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(298, 33);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(82, 26);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "开始生产";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(186, 33);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(104, 26);
            this.btnGenerate.TabIndex = 5;
            this.btnGenerate.Text = "生成工单";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // numQty
            // 
            this.numQty.Location = new System.Drawing.Point(96, 35);
            this.numQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(80, 23);
            this.numQty.TabIndex = 4;
            this.numQty.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // labelQty
            // 
            this.labelQty.AutoSize = true;
            this.labelQty.Location = new System.Drawing.Point(6, 37);
            this.labelQty.Name = "labelQty";
            this.labelQty.Size = new System.Drawing.Size(62, 18);
            this.labelQty.TabIndex = 3;
            this.labelQty.Text = "计划数量";
            // 
            // comboStation
            // 
            this.comboStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboStation.FormattingEnabled = true;
            this.comboStation.Location = new System.Drawing.Point(96, 3);
            this.comboStation.Name = "comboStation";
            this.comboStation.Size = new System.Drawing.Size(194, 25);
            this.comboStation.TabIndex = 2;
            // 
            // labelStation
            // 
            this.labelStation.AutoSize = true;
            this.labelStation.Location = new System.Drawing.Point(48, 7);
            this.labelStation.Name = "labelStation";
            this.labelStation.Size = new System.Drawing.Size(32, 18);
            this.labelStation.TabIndex = 1;
            this.labelStation.Text = "工位";
            // 
            // lblSelProduct
            // 
            this.lblSelProduct.AutoEllipsis = true;
            this.lblSelProduct.Location = new System.Drawing.Point(300, 6);
            this.lblSelProduct.Name = "lblSelProduct";
            this.lblSelProduct.Size = new System.Drawing.Size(700, 20);
            this.lblSelProduct.TabIndex = 0;
            this.lblSelProduct.Text = "当前产品：未选择（请在左侧产品列表点一行）";
            // 
            // splitTop
            // 
            this.splitTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitTop.Location = new System.Drawing.Point(8, 8);
            this.splitTop.Name = "splitTop";
            this.splitTop.Panel1.Controls.Add(this.groupProduct);
            this.splitTop.Panel1MinSize = 360;
            this.splitTop.Panel2.Controls.Add(this.groupRecipe);
            this.splitTop.Panel2MinSize = 300;
            this.splitTop.Size = new System.Drawing.Size(1014, 400);
            this.splitTop.SplitterDistance = 600;
            this.splitTop.SplitterWidth = 5;
            this.splitTop.TabIndex = 1;
            // 
            // groupProduct
            // 
            this.groupProduct.Controls.Add(this.dgvProduct);
            this.groupProduct.Controls.Add(this.panelProductTools);
            this.groupProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupProduct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupProduct.Location = new System.Drawing.Point(0, 0);
            this.groupProduct.Name = "groupProduct";
            this.groupProduct.Size = new System.Drawing.Size(520, 210);
            this.groupProduct.TabIndex = 0;
            this.groupProduct.TabStop = false;
            this.groupProduct.Text = "产品档案（tb_product）· 双击一行可修改";
            // 
            // dgvProduct
            // 
            this.dgvProduct.AllowUserToAddRows = false;
            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.AllowUserToDeleteRows = false;
            this.dgvProduct.AllowUserToResizeRows = false;
            this.dgvProduct.BackgroundColor = System.Drawing.Color.White;
            this.dgvProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProduct.ColumnHeadersHeight = 26;
            this.dgvProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProduct.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPCode,
            this.colPName,
            this.colPSpec,
            this.colPMaterial,
            this.colPThickness,
            this.colPWeldLength});
            this.dgvProduct.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(226)))), ((int)(((byte)(255)))));
            this.dgvProduct.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.dgvProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProduct.EnableHeadersVisualStyles = false;
            this.dgvProduct.Location = new System.Drawing.Point(3, 54);
            this.dgvProduct.MultiSelect = false;
            this.dgvProduct.Name = "dgvProduct";
            this.dgvProduct.ReadOnly = true;
            this.dgvProduct.RowHeadersVisible = false;
            this.dgvProduct.RowTemplate.Height = 22;
            this.dgvProduct.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProduct.Size = new System.Drawing.Size(514, 153);
            this.dgvProduct.TabIndex = 1;
            this.dgvProduct.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduct_CellDoubleClick);
            this.dgvProduct.SelectionChanged += new System.EventHandler(this.dgvProduct_SelectionChanged);
            // 
            // colPCode
            // 
            this.colPCode.HeaderText = "编码";
            this.colPCode.Name = "colPCode";
            this.colPCode.DataPropertyName = "ProductCode";
            this.colPCode.ReadOnly = true;
            this.colPCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPCode.Width = 72;
            // 
            // colPName
            // 
            this.colPName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPName.HeaderText = "产品名称";
            this.colPName.Name = "colPName";
            this.colPName.DataPropertyName = "ProductName";
            this.colPName.ReadOnly = true;
            this.colPName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPSpec
            // 
            this.colPSpec.HeaderText = "规格";
            this.colPSpec.Name = "colPSpec";
            this.colPSpec.DataPropertyName = "Spec";
            this.colPSpec.ReadOnly = true;
            this.colPSpec.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPSpec.Width = 80;
            // 
            // colPMaterial
            // 
            this.colPMaterial.HeaderText = "母材";
            this.colPMaterial.Name = "colPMaterial";
            this.colPMaterial.DataPropertyName = "Material";
            this.colPMaterial.ReadOnly = true;
            this.colPMaterial.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPMaterial.Width = 52;
            // 
            // colPThickness
            // 
            this.colPThickness.HeaderText = "板厚";
            this.colPThickness.Name = "colPThickness";
            this.colPThickness.DataPropertyName = "Thickness";
            this.colPThickness.ReadOnly = true;
            this.colPThickness.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPThickness.Width = 44;
            // 
            // colPWeldLength
            // 
            this.colPWeldLength.HeaderText = "缝长";
            this.colPWeldLength.Name = "colPWeldLength";
            this.colPWeldLength.DataPropertyName = "WeldLength";
            this.colPWeldLength.ReadOnly = true;
            this.colPWeldLength.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPWeldLength.Width = 55;
            // 
            // panelProductTools
            // 
            this.panelProductTools.Controls.Add(this.btnRefreshProduct);
            this.panelProductTools.Controls.Add(this.btnDelete);
            this.panelProductTools.Controls.Add(this.btnEdit);
            this.panelProductTools.Controls.Add(this.btnAdd);
            this.panelProductTools.Controls.Add(this.btnQuery);
            this.panelProductTools.Controls.Add(this.txtKeyword);
            this.panelProductTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProductTools.Location = new System.Drawing.Point(3, 21);
            this.panelProductTools.Name = "panelProductTools";
            this.panelProductTools.Size = new System.Drawing.Size(514, 33);
            this.panelProductTools.TabIndex = 0;
            // 
            // btnRefreshProduct
            // 
            this.btnRefreshProduct.Location = new System.Drawing.Point(398, 2);
            this.btnRefreshProduct.Name = "btnRefreshProduct";
            this.btnRefreshProduct.Size = new System.Drawing.Size(58, 28);
            this.btnRefreshProduct.TabIndex = 5;
            this.btnRefreshProduct.Text = "刷新";
            this.btnRefreshProduct.UseVisualStyleBackColor = true;
            this.btnRefreshProduct.Click += new System.EventHandler(this.btnRefreshProduct_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(334, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(58, 28);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "删除";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(270, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(58, 28);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "修改";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(206, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(58, 28);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "新增";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(142, 2);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(58, 28);
            this.btnQuery.TabIndex = 1;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(2, 3);
            this.txtKeyword.MaxLength = 50;
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(134, 25);
            this.txtKeyword.TabIndex = 0;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);
            // 
            // groupRecipe
            // 
            this.groupRecipe.Controls.Add(this.dgvParam);
            this.groupRecipe.Controls.Add(this.labelRecipeSummary);
            this.groupRecipe.Controls.Add(this.panelRecipeTop);
            this.groupRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupRecipe.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupRecipe.Location = new System.Drawing.Point(0, 0);
            this.groupRecipe.Name = "groupRecipe";
            this.groupRecipe.Size = new System.Drawing.Size(489, 210);
            this.groupRecipe.TabIndex = 0;
            this.groupRecipe.TabStop = false;
            this.groupRecipe.Text = "配方与工艺参数（tb_recipe / tb_recipe_param）";
            // 
            // dgvParam
            // 
            this.dgvParam.AllowUserToAddRows = false;
            this.dgvParam.AutoGenerateColumns = false;
            this.dgvParam.AllowUserToDeleteRows = false;
            this.dgvParam.AllowUserToResizeRows = false;
            this.dgvParam.BackgroundColor = System.Drawing.Color.White;
            this.dgvParam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvParam.ColumnHeadersHeight = 26;
            this.dgvParam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvParam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colParamName,
            this.colParamKey,
            this.colParamValue,
            this.colParamUnit,
            this.colParamSort});
            this.dgvParam.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(226)))), ((int)(((byte)(255)))));
            this.dgvParam.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.dgvParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParam.EnableHeadersVisualStyles = false;
            this.dgvParam.Location = new System.Drawing.Point(3, 53);
            this.dgvParam.MultiSelect = false;
            this.dgvParam.Name = "dgvParam";
            this.dgvParam.ReadOnly = true;
            this.dgvParam.RowHeadersVisible = false;
            this.dgvParam.RowTemplate.Height = 22;
            this.dgvParam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParam.Size = new System.Drawing.Size(483, 128);
            this.dgvParam.TabIndex = 1;
            // 
            // colParamName
            // 
            this.colParamName.HeaderText = "参数名";
            this.colParamName.Name = "colParamName";
            this.colParamName.DataPropertyName = "ParamName";
            this.colParamName.ReadOnly = true;
            this.colParamName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParamName.Width = 90;
            // 
            // colParamKey
            // 
            this.colParamKey.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colParamKey.HeaderText = "参数键";
            this.colParamKey.Name = "colParamKey";
            this.colParamKey.DataPropertyName = "ParamKey";
            this.colParamKey.ReadOnly = true;
            this.colParamKey.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colParamValue
            // 
            this.colParamValue.HeaderText = "值";
            this.colParamValue.Name = "colParamValue";
            this.colParamValue.DataPropertyName = "ParamValue";
            this.colParamValue.ReadOnly = true;
            this.colParamValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParamValue.Width = 80;
            // 
            // colParamUnit
            // 
            this.colParamUnit.HeaderText = "单位";
            this.colParamUnit.Name = "colParamUnit";
            this.colParamUnit.DataPropertyName = "Unit";
            this.colParamUnit.ReadOnly = true;
            this.colParamUnit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParamUnit.Width = 55;
            // 
            // colParamSort
            // 
            this.colParamSort.HeaderText = "顺序";
            this.colParamSort.Name = "colParamSort";
            this.colParamSort.DataPropertyName = "SortNo";
            this.colParamSort.ReadOnly = true;
            this.colParamSort.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParamSort.Width = 52;
            // 
            // labelRecipeSummary
            // 
            this.labelRecipeSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelRecipeSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(103)))), ((int)(((byte)(110)))));
            this.labelRecipeSummary.Location = new System.Drawing.Point(3, 181);
            this.labelRecipeSummary.Name = "labelRecipeSummary";
            this.labelRecipeSummary.Size = new System.Drawing.Size(483, 26);
            this.labelRecipeSummary.TabIndex = 2;
            this.labelRecipeSummary.Text = "配方参数：未选择产品";
            // 
            // panelRecipeTop
            // 
            this.panelRecipeTop.Controls.Add(this.comboRecipe);
            this.panelRecipeTop.Controls.Add(this.labelRecipeTitle);
            this.panelRecipeTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRecipeTop.Location = new System.Drawing.Point(3, 21);
            this.panelRecipeTop.Name = "panelRecipeTop";
            this.panelRecipeTop.Size = new System.Drawing.Size(483, 32);
            this.panelRecipeTop.TabIndex = 0;
            // 
            // comboRecipe
            // 
            this.comboRecipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRecipe.FormattingEnabled = true;
            this.comboRecipe.Location = new System.Drawing.Point(44, 3);
            this.comboRecipe.Name = "comboRecipe";
            this.comboRecipe.Size = new System.Drawing.Size(250, 25);
            this.comboRecipe.TabIndex = 1;
            this.comboRecipe.SelectedIndexChanged += new System.EventHandler(this.comboRecipe_SelectedIndexChanged);
            // 
            // labelRecipeTitle
            // 
            this.labelRecipeTitle.AutoSize = true;
            this.labelRecipeTitle.Location = new System.Drawing.Point(4, 8);
            this.labelRecipeTitle.Name = "labelRecipeTitle";
            this.labelRecipeTitle.Size = new System.Drawing.Size(32, 18);
            this.labelRecipeTitle.TabIndex = 0;
            this.labelRecipeTitle.Text = "配方";
            // 
            // labelPlaceholder
            // 
            this.labelPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelPlaceholder.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPlaceholder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.labelPlaceholder.Location = new System.Drawing.Point(8, 8);
            this.labelPlaceholder.Name = "labelPlaceholder";
            this.labelPlaceholder.Size = new System.Drawing.Size(1014, 451);
            this.labelPlaceholder.TabIndex = 3;
            this.labelPlaceholder.Text = "占位提示：数据库未就绪时显示。";
            this.labelPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPlaceholder.Visible = false;
            // 
            // VKMainUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "VKMainUC";
            this.Size = new System.Drawing.Size(1030, 521);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.groupTask.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTask)).EndInit();
            this.panelTaskTop.ResumeLayout(false);
            this.panelTaskTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.splitTop.Panel1.ResumeLayout(false);
            this.splitTop.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitTop)).EndInit();
            this.splitTop.ResumeLayout(false);
            this.groupProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).EndInit();
            this.panelProductTools.ResumeLayout(false);
            this.panelProductTools.PerformLayout();
            this.groupRecipe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParam)).EndInit();
            this.panelRecipeTop.ResumeLayout(false);
            this.panelRecipeTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        /// <summary>标题栏容器（Dock=Top）</summary>
        private System.Windows.Forms.Panel panelHeader;
        /// <summary>标题栏第一行：主标题</summary>
        private System.Windows.Forms.Label labelTitle;
        /// <summary>标题栏第二行：副标题</summary>
        private System.Windows.Forms.Label labelDescription;
        /// <summary>内容区（Dock=Fill）：业务控件加到这里</summary>
        private System.Windows.Forms.Panel panelContent;
        /// <summary>占位提示：数据库未就绪时用它给出提示，正常时隐藏</summary>
        protected System.Windows.Forms.Label labelPlaceholder;

        // ---------- 上左：产品档案 ----------
        private System.Windows.Forms.SplitContainer splitTop;
        private System.Windows.Forms.GroupBox groupProduct;
        private System.Windows.Forms.Panel panelProductTools;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefreshProduct;
        private System.Windows.Forms.DataGridView dgvProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPSpec;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPMaterial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPThickness;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPWeldLength;

        // ---------- 上右：配方与参数 ----------
        private System.Windows.Forms.GroupBox groupRecipe;
        private System.Windows.Forms.Panel panelRecipeTop;
        private System.Windows.Forms.Label labelRecipeTitle;
        private System.Windows.Forms.ComboBox comboRecipe;
        private System.Windows.Forms.DataGridView dgvParam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParamName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParamKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParamValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParamUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParamSort;
        private System.Windows.Forms.Label labelRecipeSummary;

        // ---------- 下：工单生成与列表 ----------
        private System.Windows.Forms.GroupBox groupTask;
        private System.Windows.Forms.Panel panelTaskTop;
        private System.Windows.Forms.Label lblSelProduct;
        private System.Windows.Forms.Label labelStation;
        private System.Windows.Forms.ComboBox comboStation;
        private System.Windows.Forms.Label labelQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Button btnTerminate;
        private System.Windows.Forms.Button btnTaskRefresh;
        private System.Windows.Forms.DataGridView dgvTask;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskRecipe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskStation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskPlan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskFinished;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskOk;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskNg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskProgress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskCreate;
        private System.Windows.Forms.Label labelTaskSummary;
    }
}
