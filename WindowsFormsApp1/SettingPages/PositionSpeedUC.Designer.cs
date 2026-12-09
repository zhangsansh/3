namespace WindowsFormsApp1.SettingPages
{
    partial class PositionSpeedUC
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
            this.lblGroupBasic = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.lblPositionMode = new System.Windows.Forms.Label();
            this.cboPositionMode = new System.Windows.Forms.ComboBox();
            this.lblTolerance = new System.Windows.Forms.Label();
            this.numTolerance = new System.Windows.Forms.NumericUpDown();
            this.lblPositionTimeout = new System.Windows.Forms.Label();
            this.numPositionTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblIdleSpeed = new System.Windows.Forms.Label();
            this.numIdleSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblGroupAxis = new System.Windows.Forms.Label();
            this.pnlAxisTools = new System.Windows.Forms.Panel();
            this.btnAddAxis = new System.Windows.Forms.Button();
            this.btnDelAxis = new System.Windows.Forms.Button();
            this.dgvAxes = new System.Windows.Forms.DataGridView();
            this.lblGroupPosition = new System.Windows.Forms.Label();
            this.lblWeldStartSpeed = new System.Windows.Forms.Label();
            this.numWeldStartSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblWeldSpeed = new System.Windows.Forms.Label();
            this.numWeldSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblRetractSpeed = new System.Windows.Forms.Label();
            this.numRetractSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblToolChangeSpeed = new System.Windows.Forms.Label();
            this.numToolChangeSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblLoadSpeed = new System.Windows.Forms.Label();
            this.numLoadSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblEscapeSpeed = new System.Windows.Forms.Label();
            this.numEscapeSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblDecelDistance = new System.Windows.Forms.Label();
            this.numDecelDistance = new System.Windows.Forms.NumericUpDown();
            this.lblGroupWait = new System.Windows.Forms.Label();
            this.lblCylinderTimeout = new System.Windows.Forms.Label();
            this.numCylinderTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblAirDelay = new System.Windows.Forms.Label();
            this.numAirDelay = new System.Windows.Forms.NumericUpDown();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPositionTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIdleSpeed)).BeginInit();
            this.pnlAxisTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAxes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeldStartSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeldSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetractSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numToolChangeSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLoadSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEscapeSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDecelDistance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylinderTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAirDelay)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.AutoSize = true;
            this.tableLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.Controls.Add(this.lblHint, 0, 1);
            this.tableLayout.Controls.Add(this.lblGroupBasic, 0, 2);
            this.tableLayout.Controls.Add(this.lblUnit, 0, 3);
            this.tableLayout.Controls.Add(this.cboUnit, 1, 3);
            this.tableLayout.Controls.Add(this.lblPositionMode, 0, 4);
            this.tableLayout.Controls.Add(this.cboPositionMode, 1, 4);
            this.tableLayout.Controls.Add(this.lblTolerance, 0, 5);
            this.tableLayout.Controls.Add(this.numTolerance, 1, 5);
            this.tableLayout.Controls.Add(this.lblPositionTimeout, 0, 6);
            this.tableLayout.Controls.Add(this.numPositionTimeout, 1, 6);
            this.tableLayout.Controls.Add(this.lblIdleSpeed, 0, 7);
            this.tableLayout.Controls.Add(this.numIdleSpeed, 1, 7);
            this.tableLayout.Controls.Add(this.lblGroupAxis, 0, 8);
            this.tableLayout.Controls.Add(this.pnlAxisTools, 0, 9);
            this.tableLayout.Controls.Add(this.dgvAxes, 0, 10);
            this.tableLayout.Controls.Add(this.lblGroupPosition, 0, 11);
            this.tableLayout.Controls.Add(this.lblWeldStartSpeed, 0, 12);
            this.tableLayout.Controls.Add(this.numWeldStartSpeed, 1, 12);
            this.tableLayout.Controls.Add(this.lblWeldSpeed, 0, 13);
            this.tableLayout.Controls.Add(this.numWeldSpeed, 1, 13);
            this.tableLayout.Controls.Add(this.lblRetractSpeed, 0, 14);
            this.tableLayout.Controls.Add(this.numRetractSpeed, 1, 14);
            this.tableLayout.Controls.Add(this.lblToolChangeSpeed, 0, 15);
            this.tableLayout.Controls.Add(this.numToolChangeSpeed, 1, 15);
            this.tableLayout.Controls.Add(this.lblLoadSpeed, 0, 16);
            this.tableLayout.Controls.Add(this.numLoadSpeed, 1, 16);
            this.tableLayout.Controls.Add(this.lblEscapeSpeed, 0, 17);
            this.tableLayout.Controls.Add(this.numEscapeSpeed, 1, 17);
            this.tableLayout.Controls.Add(this.lblDecelDistance, 0, 18);
            this.tableLayout.Controls.Add(this.numDecelDistance, 1, 18);
            this.tableLayout.Controls.Add(this.lblGroupWait, 0, 19);
            this.tableLayout.Controls.Add(this.lblCylinderTimeout, 0, 20);
            this.tableLayout.Controls.Add(this.numCylinderTimeout, 1, 20);
            this.tableLayout.Controls.Add(this.lblAirDelay, 0, 21);
            this.tableLayout.Controls.Add(this.numAirDelay, 1, 21);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Location = new System.Drawing.Point(0, 0);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 22;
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
            this.tableLayout.Size = new System.Drawing.Size(1022, 950);
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "位置速度";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "轴速度、软限位直接决定走位安全边界，改动后请先空跑一遍回零与点动。";
            // 
            // lblGroupBasic
            // 
            this.lblGroupBasic.AutoSize = true;
            this.lblGroupBasic.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupBasic, 2);
            this.lblGroupBasic.Name = "lblGroupBasic";
            this.lblGroupBasic.TabIndex = 2;
            this.lblGroupBasic.Text = "基础设置";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.TabIndex = 3;
            this.lblUnit.Text = "单位";
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Items.AddRange(new object[] {
            "mm",
            "脉冲",
            "度"});
            this.cboUnit.Location = new System.Drawing.Point(210, 109);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(200, 33);
            this.cboUnit.TabIndex = 4;
            // 
            // lblPositionMode
            // 
            this.lblPositionMode.AutoSize = true;
            this.lblPositionMode.Name = "lblPositionMode";
            this.lblPositionMode.TabIndex = 5;
            this.lblPositionMode.Text = "定位方式";
            // 
            // cboPositionMode
            // 
            this.cboPositionMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPositionMode.Items.AddRange(new object[] {
            "绝对定位",
            "相对定位"});
            this.cboPositionMode.Location = new System.Drawing.Point(210, 141);
            this.cboPositionMode.Name = "cboPositionMode";
            this.cboPositionMode.Size = new System.Drawing.Size(200, 33);
            this.cboPositionMode.TabIndex = 6;
            // 
            // lblTolerance
            // 
            this.lblTolerance.AutoSize = true;
            this.lblTolerance.Name = "lblTolerance";
            this.lblTolerance.TabIndex = 7;
            this.lblTolerance.Text = "到位允差 (mm)";
            // 
            // numTolerance
            // 
            this.numTolerance.DecimalPlaces = 3;
            this.numTolerance.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numTolerance.Location = new System.Drawing.Point(210, 173);
            this.numTolerance.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numTolerance.Name = "numTolerance";
            this.numTolerance.Size = new System.Drawing.Size(120, 33);
            this.numTolerance.TabIndex = 8;
            // 
            // lblPositionTimeout
            // 
            this.lblPositionTimeout.AutoSize = true;
            this.lblPositionTimeout.Name = "lblPositionTimeout";
            this.lblPositionTimeout.TabIndex = 9;
            this.lblPositionTimeout.Text = "定位超时 (ms)";
            // 
            // numPositionTimeout
            // 
            this.numPositionTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numPositionTimeout.Location = new System.Drawing.Point(210, 205);
            this.numPositionTimeout.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numPositionTimeout.Name = "numPositionTimeout";
            this.numPositionTimeout.Size = new System.Drawing.Size(120, 33);
            this.numPositionTimeout.TabIndex = 10;
            // 
            // lblIdleSpeed
            // 
            this.lblIdleSpeed.AutoSize = true;
            this.lblIdleSpeed.Name = "lblIdleSpeed";
            this.lblIdleSpeed.TabIndex = 11;
            this.lblIdleSpeed.Text = "空移速度 (mm/min)";
            // 
            // numIdleSpeed
            // 
            this.numIdleSpeed.DecimalPlaces = 1;
            this.numIdleSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numIdleSpeed.Location = new System.Drawing.Point(210, 237);
            this.numIdleSpeed.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numIdleSpeed.Name = "numIdleSpeed";
            this.numIdleSpeed.Size = new System.Drawing.Size(120, 33);
            this.numIdleSpeed.TabIndex = 12;
            // 
            // lblGroupAxis
            // 
            this.lblGroupAxis.AutoSize = true;
            this.lblGroupAxis.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupAxis, 2);
            this.lblGroupAxis.Name = "lblGroupAxis";
            this.lblGroupAxis.TabIndex = 13;
            this.lblGroupAxis.Text = "轴配置";
            // 
            // pnlAxisTools
            // 
            this.pnlAxisTools.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayout.SetColumnSpan(this.pnlAxisTools, 2);
            this.pnlAxisTools.Controls.Add(this.btnAddAxis);
            this.pnlAxisTools.Controls.Add(this.btnDelAxis);
            this.pnlAxisTools.Location = new System.Drawing.Point(0, 304);
            this.pnlAxisTools.Name = "pnlAxisTools";
            this.pnlAxisTools.Size = new System.Drawing.Size(1014, 30);
            this.pnlAxisTools.TabIndex = 14;
            // 
            // btnAddAxis
            // 
            this.btnAddAxis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddAxis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAxis.Location = new System.Drawing.Point(1478, 1);
            this.btnAddAxis.Name = "btnAddAxis";
            this.btnAddAxis.Size = new System.Drawing.Size(92, 27);
            this.btnAddAxis.TabIndex = 0;
            this.btnAddAxis.Text = "新增一行";
            this.btnAddAxis.UseVisualStyleBackColor = false;
            // 
            // btnDelAxis
            // 
            this.btnDelAxis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelAxis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelAxis.Location = new System.Drawing.Point(1576, 1);
            this.btnDelAxis.Name = "btnDelAxis";
            this.btnDelAxis.Size = new System.Drawing.Size(92, 27);
            this.btnDelAxis.TabIndex = 1;
            this.btnDelAxis.Text = "删除选中";
            this.btnDelAxis.UseVisualStyleBackColor = false;
            // 
            // dgvAxes
            // 
            this.dgvAxes.AllowUserToAddRows = false;
            this.dgvAxes.AllowUserToDeleteRows = false;
            this.dgvAxes.AllowUserToResizeRows = false;
            this.dgvAxes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAxes.BackgroundColor = System.Drawing.Color.White;
            this.dgvAxes.ColumnHeadersHeight = 30;
            this.tableLayout.SetColumnSpan(this.dgvAxes, 2);
            this.dgvAxes.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvAxes.Location = new System.Drawing.Point(0, 338);
            this.dgvAxes.MultiSelect = false;
            this.dgvAxes.Name = "dgvAxes";
            this.dgvAxes.RowHeadersVisible = false;
            this.dgvAxes.RowHeadersWidth = 62;
            this.dgvAxes.RowTemplate.Height = 26;
            this.dgvAxes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAxes.Size = new System.Drawing.Size(1014, 238);
            this.dgvAxes.TabIndex = 2;
            // 
            // lblGroupPosition
            // 
            this.lblGroupPosition.AutoSize = true;
            this.lblGroupPosition.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupPosition, 2);
            this.lblGroupPosition.Name = "lblGroupPosition";
            this.lblGroupPosition.TabIndex = 15;
            this.lblGroupPosition.Text = "各位置速度";
            // 
            // lblWeldStartSpeed
            // 
            this.lblWeldStartSpeed.AutoSize = true;
            this.lblWeldStartSpeed.Name = "lblWeldStartSpeed";
            this.lblWeldStartSpeed.TabIndex = 16;
            this.lblWeldStartSpeed.Text = "焊接起点速度";
            // 
            // numWeldStartSpeed
            // 
            this.numWeldStartSpeed.DecimalPlaces = 1;
            this.numWeldStartSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numWeldStartSpeed.Location = new System.Drawing.Point(210, 627);
            this.numWeldStartSpeed.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numWeldStartSpeed.Name = "numWeldStartSpeed";
            this.numWeldStartSpeed.Size = new System.Drawing.Size(120, 33);
            this.numWeldStartSpeed.TabIndex = 17;
            // 
            // lblWeldSpeed
            // 
            this.lblWeldSpeed.AutoSize = true;
            this.lblWeldSpeed.Name = "lblWeldSpeed";
            this.lblWeldSpeed.TabIndex = 18;
            this.lblWeldSpeed.Text = "焊接段速度";
            // 
            // numWeldSpeed
            // 
            this.numWeldSpeed.DecimalPlaces = 1;
            this.numWeldSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numWeldSpeed.Location = new System.Drawing.Point(210, 659);
            this.numWeldSpeed.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numWeldSpeed.Name = "numWeldSpeed";
            this.numWeldSpeed.Size = new System.Drawing.Size(120, 33);
            this.numWeldSpeed.TabIndex = 19;
            // 
            // lblRetractSpeed
            // 
            this.lblRetractSpeed.AutoSize = true;
            this.lblRetractSpeed.Name = "lblRetractSpeed";
            this.lblRetractSpeed.TabIndex = 20;
            this.lblRetractSpeed.Text = "收弧段速度";
            // 
            // numRetractSpeed
            // 
            this.numRetractSpeed.DecimalPlaces = 1;
            this.numRetractSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numRetractSpeed.Location = new System.Drawing.Point(210, 691);
            this.numRetractSpeed.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numRetractSpeed.Name = "numRetractSpeed";
            this.numRetractSpeed.Size = new System.Drawing.Size(120, 33);
            this.numRetractSpeed.TabIndex = 21;
            // 
            // lblToolChangeSpeed
            // 
            this.lblToolChangeSpeed.AutoSize = true;
            this.lblToolChangeSpeed.Name = "lblToolChangeSpeed";
            this.lblToolChangeSpeed.TabIndex = 22;
            this.lblToolChangeSpeed.Text = "换枪位速度";
            // 
            // numToolChangeSpeed
            // 
            this.numToolChangeSpeed.DecimalPlaces = 1;
            this.numToolChangeSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numToolChangeSpeed.Location = new System.Drawing.Point(210, 723);
            this.numToolChangeSpeed.Maximum = new decimal(new int[] {
            8000,
            0,
            0,
            0});
            this.numToolChangeSpeed.Name = "numToolChangeSpeed";
            this.numToolChangeSpeed.Size = new System.Drawing.Size(120, 33);
            this.numToolChangeSpeed.TabIndex = 23;
            // 
            // lblLoadSpeed
            // 
            this.lblLoadSpeed.AutoSize = true;
            this.lblLoadSpeed.Name = "lblLoadSpeed";
            this.lblLoadSpeed.TabIndex = 24;
            this.lblLoadSpeed.Text = "上下料位速度";
            // 
            // numLoadSpeed
            // 
            this.numLoadSpeed.DecimalPlaces = 1;
            this.numLoadSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numLoadSpeed.Location = new System.Drawing.Point(210, 755);
            this.numLoadSpeed.Maximum = new decimal(new int[] {
            8000,
            0,
            0,
            0});
            this.numLoadSpeed.Name = "numLoadSpeed";
            this.numLoadSpeed.Size = new System.Drawing.Size(120, 33);
            this.numLoadSpeed.TabIndex = 25;
            // 
            // lblEscapeSpeed
            // 
            this.lblEscapeSpeed.AutoSize = true;
            this.lblEscapeSpeed.Name = "lblEscapeSpeed";
            this.lblEscapeSpeed.TabIndex = 26;
            this.lblEscapeSpeed.Text = "安全撤退速度";
            // 
            // numEscapeSpeed
            // 
            this.numEscapeSpeed.DecimalPlaces = 1;
            this.numEscapeSpeed.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numEscapeSpeed.Location = new System.Drawing.Point(210, 787);
            this.numEscapeSpeed.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numEscapeSpeed.Name = "numEscapeSpeed";
            this.numEscapeSpeed.Size = new System.Drawing.Size(120, 33);
            this.numEscapeSpeed.TabIndex = 27;
            // 
            // lblDecelDistance
            // 
            this.lblDecelDistance.AutoSize = true;
            this.lblDecelDistance.Name = "lblDecelDistance";
            this.lblDecelDistance.TabIndex = 28;
            this.lblDecelDistance.Text = "减速提前距离 (mm)";
            // 
            // numDecelDistance
            // 
            this.numDecelDistance.DecimalPlaces = 1;
            this.numDecelDistance.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numDecelDistance.Location = new System.Drawing.Point(210, 819);
            this.numDecelDistance.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numDecelDistance.Name = "numDecelDistance";
            this.numDecelDistance.Size = new System.Drawing.Size(120, 33);
            this.numDecelDistance.TabIndex = 29;
            // 
            // lblGroupWait
            // 
            this.lblGroupWait.AutoSize = true;
            this.lblGroupWait.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupWait, 2);
            this.lblGroupWait.Name = "lblGroupWait";
            this.lblGroupWait.TabIndex = 30;
            this.lblGroupWait.Text = "等待条件";
            // 
            // lblCylinderTimeout
            // 
            this.lblCylinderTimeout.AutoSize = true;
            this.lblCylinderTimeout.Name = "lblCylinderTimeout";
            this.lblCylinderTimeout.TabIndex = 31;
            this.lblCylinderTimeout.Text = "气缸到位超时 (ms)";
            // 
            // numCylinderTimeout
            // 
            this.numCylinderTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numCylinderTimeout.Location = new System.Drawing.Point(210, 889);
            this.numCylinderTimeout.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numCylinderTimeout.Name = "numCylinderTimeout";
            this.numCylinderTimeout.Size = new System.Drawing.Size(120, 33);
            this.numCylinderTimeout.TabIndex = 32;
            // 
            // lblAirDelay
            // 
            this.lblAirDelay.AutoSize = true;
            this.lblAirDelay.Name = "lblAirDelay";
            this.lblAirDelay.TabIndex = 33;
            this.lblAirDelay.Text = "气压就绪延时 (ms)";
            // 
            // numAirDelay
            // 
            this.numAirDelay.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numAirDelay.Location = new System.Drawing.Point(210, 921);
            this.numAirDelay.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numAirDelay.Name = "numAirDelay";
            this.numAirDelay.Size = new System.Drawing.Size(120, 33);
            this.numAirDelay.TabIndex = 34;
            // 
            // PositionSpeedUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "PositionSpeedUC";
            this.Size = new System.Drawing.Size(1022, 700);
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPositionTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIdleSpeed)).EndInit();
            this.pnlAxisTools.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAxes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeldStartSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeldSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetractSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numToolChangeSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLoadSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEscapeSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDecelDistance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylinderTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAirDelay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupBasic;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cboUnit;
        private System.Windows.Forms.Label lblPositionMode;
        private System.Windows.Forms.ComboBox cboPositionMode;
        private System.Windows.Forms.Label lblTolerance;
        private System.Windows.Forms.NumericUpDown numTolerance;
        private System.Windows.Forms.Label lblPositionTimeout;
        private System.Windows.Forms.NumericUpDown numPositionTimeout;
        private System.Windows.Forms.Label lblIdleSpeed;
        private System.Windows.Forms.NumericUpDown numIdleSpeed;
        private System.Windows.Forms.Label lblGroupAxis;
        private System.Windows.Forms.Panel pnlAxisTools;
        private System.Windows.Forms.Button btnAddAxis;
        private System.Windows.Forms.Button btnDelAxis;
        private System.Windows.Forms.DataGridView dgvAxes;
        private System.Windows.Forms.Label lblGroupPosition;
        private System.Windows.Forms.Label lblWeldStartSpeed;
        private System.Windows.Forms.NumericUpDown numWeldStartSpeed;
        private System.Windows.Forms.Label lblWeldSpeed;
        private System.Windows.Forms.NumericUpDown numWeldSpeed;
        private System.Windows.Forms.Label lblRetractSpeed;
        private System.Windows.Forms.NumericUpDown numRetractSpeed;
        private System.Windows.Forms.Label lblToolChangeSpeed;
        private System.Windows.Forms.NumericUpDown numToolChangeSpeed;
        private System.Windows.Forms.Label lblLoadSpeed;
        private System.Windows.Forms.NumericUpDown numLoadSpeed;
        private System.Windows.Forms.Label lblEscapeSpeed;
        private System.Windows.Forms.NumericUpDown numEscapeSpeed;
        private System.Windows.Forms.Label lblDecelDistance;
        private System.Windows.Forms.NumericUpDown numDecelDistance;
        private System.Windows.Forms.Label lblGroupWait;
        private System.Windows.Forms.Label lblCylinderTimeout;
        private System.Windows.Forms.NumericUpDown numCylinderTimeout;
        private System.Windows.Forms.Label lblAirDelay;
        private System.Windows.Forms.NumericUpDown numAirDelay;
    }
}
