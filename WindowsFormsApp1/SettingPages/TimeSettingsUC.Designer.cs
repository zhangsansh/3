namespace WindowsFormsApp1.SettingPages
{
    partial class TimeSettingsUC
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
            this.lblGroupSystem = new System.Windows.Forms.Label();
            this.lblSystemTime = new System.Windows.Forms.Label();
            this.txtSystemTime = new System.Windows.Forms.TextBox();
            this.lblTimeZone = new System.Windows.Forms.Label();
            this.cboTimeZone = new System.Windows.Forms.ComboBox();
            this.lblGroupNtp = new System.Windows.Forms.Label();
            this.lblNtpEnabled = new System.Windows.Forms.Label();
            this.chkNtpEnabled = new System.Windows.Forms.CheckBox();
            this.lblNtpServer = new System.Windows.Forms.Label();
            this.txtNtpServer = new System.Windows.Forms.TextBox();
            this.lblNtpPort = new System.Windows.Forms.Label();
            this.numNtpPort = new System.Windows.Forms.NumericUpDown();
            this.lblNtpInterval = new System.Windows.Forms.Label();
            this.numNtpInterval = new System.Windows.Forms.NumericUpDown();
            this.lblNtpMaxOffset = new System.Windows.Forms.Label();
            this.numNtpMaxOffset = new System.Windows.Forms.NumericUpDown();
            this.lblNtpRetry = new System.Windows.Forms.Label();
            this.numNtpRetry = new System.Windows.Forms.NumericUpDown();
            this.lblGroupCycle = new System.Windows.Forms.Label();
            this.lblCycleWeld = new System.Windows.Forms.Label();
            this.numCycleWeld = new System.Windows.Forms.NumericUpDown();
            this.lblCycleChange = new System.Windows.Forms.Label();
            this.numCycleChange = new System.Windows.Forms.NumericUpDown();
            this.lblCycleLoad = new System.Windows.Forms.Label();
            this.numCycleLoad = new System.Windows.Forms.NumericUpDown();
            this.lblShiftHours = new System.Windows.Forms.Label();
            this.numShiftHours = new System.Windows.Forms.NumericUpDown();
            this.lblShifts = new System.Windows.Forms.Label();
            this.txtShifts = new System.Windows.Forms.TextBox();
            this.lblGroupDelay = new System.Windows.Forms.Label();
            this.lblArcPre = new System.Windows.Forms.Label();
            this.numArcPre = new System.Windows.Forms.NumericUpDown();
            this.lblArcStable = new System.Windows.Forms.Label();
            this.numArcStable = new System.Windows.Forms.NumericUpDown();
            this.lblArcStop = new System.Windows.Forms.Label();
            this.numArcStop = new System.Windows.Forms.NumericUpDown();
            this.lblGasPre = new System.Windows.Forms.Label();
            this.numGasPre = new System.Windows.Forms.NumericUpDown();
            this.lblGasPost = new System.Windows.Forms.Label();
            this.numGasPost = new System.Windows.Forms.NumericUpDown();
            this.lblTorchLift = new System.Windows.Forms.Label();
            this.numTorchLift = new System.Windows.Forms.NumericUpDown();
            this.lblGroupKeep = new System.Windows.Forms.Label();
            this.lblKeepWeld = new System.Windows.Forms.Label();
            this.numKeepWeld = new System.Windows.Forms.NumericUpDown();
            this.lblKeepCurve = new System.Windows.Forms.Label();
            this.numKeepCurve = new System.Windows.Forms.NumericUpDown();
            this.lblKeepLog = new System.Windows.Forms.Label();
            this.numKeepLog = new System.Windows.Forms.NumericUpDown();
            this.lblCleanTime = new System.Windows.Forms.Label();
            this.txtCleanTime = new System.Windows.Forms.TextBox();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpMaxOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpRetry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycleWeld)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycleChange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycleLoad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShiftHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArcPre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArcStable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArcStop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGasPre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGasPost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTorchLift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepWeld)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepCurve)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepLog)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.AutoSize = true;
            this.tableLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 30;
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
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.Size = new System.Drawing.Size(1100, 900);
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "时间设置";
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "时间戳会写进焊接记录与上传报文，校时失败时应及时检查网络。";
            this.tableLayout.Controls.Add(this.lblHint, 0, 1);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            // 
            // lblGroupSystem
            // 
            this.lblGroupSystem.AutoSize = true;
            this.lblGroupSystem.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupSystem.Name = "lblGroupSystem";
            this.lblGroupSystem.Text = "系统时间";
            this.tableLayout.Controls.Add(this.lblGroupSystem, 0, 2);
            this.tableLayout.SetColumnSpan(this.lblGroupSystem, 2);
            // 
            // lblSystemTime
            // 
            this.lblSystemTime.AutoSize = true;
            this.lblSystemTime.Name = "lblSystemTime";
            this.lblSystemTime.Text = "当前系统时间";
            this.tableLayout.Controls.Add(this.lblSystemTime, 0, 3);
            // 
            // txtSystemTime
            // 
            this.txtSystemTime.Name = "txtSystemTime";
            this.txtSystemTime.Size = new System.Drawing.Size(220, 25);
            this.tableLayout.Controls.Add(this.txtSystemTime, 1, 3);
            // 
            // lblTimeZone
            // 
            this.lblTimeZone.AutoSize = true;
            this.lblTimeZone.Name = "lblTimeZone";
            this.lblTimeZone.Text = "时区";
            this.tableLayout.Controls.Add(this.lblTimeZone, 0, 4);
            // 
            // cboTimeZone
            // 
            this.cboTimeZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimeZone.Items.AddRange(new object[] { "China Standard Time", "UTC", "Tokyo Standard Time" });
            this.cboTimeZone.Name = "cboTimeZone";
            this.cboTimeZone.Size = new System.Drawing.Size(220, 25);
            this.tableLayout.Controls.Add(this.cboTimeZone, 1, 4);
            // 
            // lblGroupNtp
            // 
            this.lblGroupNtp.AutoSize = true;
            this.lblGroupNtp.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupNtp.Name = "lblGroupNtp";
            this.lblGroupNtp.Text = "自动校时";
            this.tableLayout.Controls.Add(this.lblGroupNtp, 0, 5);
            this.tableLayout.SetColumnSpan(this.lblGroupNtp, 2);
            // 
            // lblNtpEnabled
            // 
            this.lblNtpEnabled.AutoSize = true;
            this.lblNtpEnabled.Name = "lblNtpEnabled";
            this.lblNtpEnabled.Text = "NTP 校时";
            this.tableLayout.Controls.Add(this.lblNtpEnabled, 0, 6);
            // 
            // chkNtpEnabled
            // 
            this.chkNtpEnabled.AutoSize = true;
            this.chkNtpEnabled.Name = "chkNtpEnabled";
            this.chkNtpEnabled.Text = "启用";
            this.tableLayout.Controls.Add(this.chkNtpEnabled, 1, 6);
            // 
            // lblNtpServer
            // 
            this.lblNtpServer.AutoSize = true;
            this.lblNtpServer.Name = "lblNtpServer";
            this.lblNtpServer.Text = "校时服务器";
            this.tableLayout.Controls.Add(this.lblNtpServer, 0, 7);
            // 
            // txtNtpServer
            // 
            this.txtNtpServer.Name = "txtNtpServer";
            this.txtNtpServer.Size = new System.Drawing.Size(220, 25);
            this.tableLayout.Controls.Add(this.txtNtpServer, 1, 7);
            // 
            // lblNtpPort
            // 
            this.lblNtpPort.AutoSize = true;
            this.lblNtpPort.Name = "lblNtpPort";
            this.lblNtpPort.Text = "端口";
            this.tableLayout.Controls.Add(this.lblNtpPort, 0, 8);
            // 
            // numNtpPort
            // 
            this.numNtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numNtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNtpPort.Name = "numNtpPort";
            this.numNtpPort.Size = new System.Drawing.Size(100, 25);
            this.numNtpPort.TabIndex = 5;
            this.numNtpPort.Value = new decimal(new int[] { 123, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numNtpPort, 1, 8);
            // 
            // lblNtpInterval
            // 
            this.lblNtpInterval.AutoSize = true;
            this.lblNtpInterval.Name = "lblNtpInterval";
            this.lblNtpInterval.Text = "同步间隔 (分钟)";
            this.tableLayout.Controls.Add(this.lblNtpInterval, 0, 9);
            // 
            // numNtpInterval
            // 
            this.numNtpInterval.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            this.numNtpInterval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNtpInterval.Name = "numNtpInterval";
            this.numNtpInterval.Size = new System.Drawing.Size(100, 25);
            this.numNtpInterval.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numNtpInterval, 1, 9);
            // 
            // lblNtpMaxOffset
            // 
            this.lblNtpMaxOffset.AutoSize = true;
            this.lblNtpMaxOffset.Name = "lblNtpMaxOffset";
            this.lblNtpMaxOffset.Text = "最大允许偏差 (ms)";
            this.tableLayout.Controls.Add(this.lblNtpMaxOffset, 0, 10);
            // 
            // numNtpMaxOffset
            // 
            this.numNtpMaxOffset.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numNtpMaxOffset.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            this.numNtpMaxOffset.Name = "numNtpMaxOffset";
            this.numNtpMaxOffset.Size = new System.Drawing.Size(100, 25);
            this.numNtpMaxOffset.Value = new decimal(new int[] { 500, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numNtpMaxOffset, 1, 10);
            // 
            // lblNtpRetry
            // 
            this.lblNtpRetry.AutoSize = true;
            this.lblNtpRetry.Name = "lblNtpRetry";
            this.lblNtpRetry.Text = "失败重试次数";
            this.tableLayout.Controls.Add(this.lblNtpRetry, 0, 11);
            // 
            // numNtpRetry
            // 
            this.numNtpRetry.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numNtpRetry.Name = "numNtpRetry";
            this.numNtpRetry.Size = new System.Drawing.Size(100, 25);
            this.numNtpRetry.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numNtpRetry, 1, 11);
            // 
            // lblGroupCycle
            // 
            this.lblGroupCycle.AutoSize = true;
            this.lblGroupCycle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupCycle.Name = "lblGroupCycle";
            this.lblGroupCycle.Text = "节拍设定";
            this.tableLayout.Controls.Add(this.lblGroupCycle, 0, 12);
            this.tableLayout.SetColumnSpan(this.lblGroupCycle, 2);
            // 
            // lblCycleWeld
            // 
            this.lblCycleWeld.AutoSize = true;
            this.lblCycleWeld.Name = "lblCycleWeld";
            this.lblCycleWeld.Text = "单根焊接节拍 (s)";
            this.tableLayout.Controls.Add(this.lblCycleWeld, 0, 13);
            // 
            // numCycleWeld
            // 
            this.numCycleWeld.DecimalPlaces = 1;
            this.numCycleWeld.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.numCycleWeld.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numCycleWeld.Name = "numCycleWeld";
            this.numCycleWeld.Size = new System.Drawing.Size(120, 25);
            this.numCycleWeld.Value = new decimal(new int[] { 45, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numCycleWeld, 1, 13);
            // 
            // lblCycleChange
            // 
            this.lblCycleChange.AutoSize = true;
            this.lblCycleChange.Name = "lblCycleChange";
            this.lblCycleChange.Text = "换枪时间 (s)";
            this.tableLayout.Controls.Add(this.lblCycleChange, 0, 14);
            // 
            // numCycleChange
            // 
            this.numCycleChange.DecimalPlaces = 1;
            this.numCycleChange.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numCycleChange.Name = "numCycleChange";
            this.numCycleChange.Size = new System.Drawing.Size(120, 25);
            this.numCycleChange.Value = new decimal(new int[] { 8, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numCycleChange, 1, 14);
            // 
            // lblCycleLoad
            // 
            this.lblCycleLoad.AutoSize = true;
            this.lblCycleLoad.Name = "lblCycleLoad";
            this.lblCycleLoad.Text = "上下料时间 (s)";
            this.tableLayout.Controls.Add(this.lblCycleLoad, 0, 15);
            // 
            // numCycleLoad
            // 
            this.numCycleLoad.DecimalPlaces = 1;
            this.numCycleLoad.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.numCycleLoad.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numCycleLoad.Name = "numCycleLoad";
            this.numCycleLoad.Size = new System.Drawing.Size(120, 25);
            this.numCycleLoad.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numCycleLoad, 1, 15);
            // 
            // lblShiftHours
            // 
            this.lblShiftHours.AutoSize = true;
            this.lblShiftHours.Name = "lblShiftHours";
            this.lblShiftHours.Text = "整班计划工时 (h)";
            this.tableLayout.Controls.Add(this.lblShiftHours, 0, 16);
            // 
            // numShiftHours
            // 
            this.numShiftHours.DecimalPlaces = 2;
            this.numShiftHours.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            this.numShiftHours.Name = "numShiftHours";
            this.numShiftHours.Size = new System.Drawing.Size(120, 25);
            this.numShiftHours.Value = new decimal(new int[] { 8, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numShiftHours, 1, 16);
            // 
            // lblShifts
            // 
            this.lblShifts.AutoSize = true;
            this.lblShifts.Name = "lblShifts";
            this.lblShifts.Text = "班次（一行一个）";
            this.tableLayout.Controls.Add(this.lblShifts, 0, 17);
            // 
            // txtShifts
            // 
            this.txtShifts.Multiline = true;
            this.txtShifts.Name = "txtShifts";
            this.txtShifts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtShifts.Size = new System.Drawing.Size(300, 66);
            this.tableLayout.Controls.Add(this.txtShifts, 1, 17);
            // 
            // lblGroupDelay
            // 
            this.lblGroupDelay.AutoSize = true;
            this.lblGroupDelay.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupDelay.Name = "lblGroupDelay";
            this.lblGroupDelay.Text = "动作延时";
            this.tableLayout.Controls.Add(this.lblGroupDelay, 0, 18);
            this.tableLayout.SetColumnSpan(this.lblGroupDelay, 2);
            // 
            // lblArcPre
            // 
            this.lblArcPre.AutoSize = true;
            this.lblArcPre.Name = "lblArcPre";
            this.lblArcPre.Text = "引弧提前 (ms)";
            this.tableLayout.Controls.Add(this.lblArcPre, 0, 19);
            // 
            // numArcPre
            // 
            this.numArcPre.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numArcPre.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numArcPre.Name = "numArcPre";
            this.numArcPre.Size = new System.Drawing.Size(120, 25);
            this.numArcPre.Value = new decimal(new int[] { 200, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numArcPre, 1, 19);
            // 
            // lblArcStable
            // 
            this.lblArcStable.AutoSize = true;
            this.lblArcStable.Name = "lblArcStable";
            this.lblArcStable.Text = "起弧稳定 (ms)";
            this.tableLayout.Controls.Add(this.lblArcStable, 0, 20);
            // 
            // numArcStable
            // 
            this.numArcStable.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numArcStable.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numArcStable.Name = "numArcStable";
            this.numArcStable.Size = new System.Drawing.Size(120, 25);
            this.numArcStable.Value = new decimal(new int[] { 300, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numArcStable, 1, 20);
            // 
            // lblArcStop
            // 
            this.lblArcStop.AutoSize = true;
            this.lblArcStop.Name = "lblArcStop";
            this.lblArcStop.Text = "收弧延时 (ms)";
            this.tableLayout.Controls.Add(this.lblArcStop, 0, 21);
            // 
            // numArcStop
            // 
            this.numArcStop.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numArcStop.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numArcStop.Name = "numArcStop";
            this.numArcStop.Size = new System.Drawing.Size(120, 25);
            this.numArcStop.Value = new decimal(new int[] { 500, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numArcStop, 1, 21);
            // 
            // lblGasPre
            // 
            this.lblGasPre.AutoSize = true;
            this.lblGasPre.Name = "lblGasPre";
            this.lblGasPre.Text = "气体提前 (s)";
            this.tableLayout.Controls.Add(this.lblGasPre, 0, 22);
            // 
            // numGasPre
            // 
            this.numGasPre.DecimalPlaces = 1;
            this.numGasPre.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numGasPre.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numGasPre.Name = "numGasPre";
            this.numGasPre.Size = new System.Drawing.Size(120, 25);
            this.numGasPre.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numGasPre, 1, 22);
            // 
            // lblGasPost
            // 
            this.lblGasPost.AutoSize = true;
            this.lblGasPost.Name = "lblGasPost";
            this.lblGasPost.Text = "气体滞后 (s)";
            this.tableLayout.Controls.Add(this.lblGasPost, 0, 23);
            // 
            // numGasPost
            // 
            this.numGasPost.DecimalPlaces = 1;
            this.numGasPost.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numGasPost.Name = "numGasPost";
            this.numGasPost.Size = new System.Drawing.Size(120, 25);
            this.numGasPost.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numGasPost, 1, 23);
            // 
            // lblTorchLift
            // 
            this.lblTorchLift.AutoSize = true;
            this.lblTorchLift.Name = "lblTorchLift";
            this.lblTorchLift.Text = "焊枪抬升延时 (ms)";
            this.tableLayout.Controls.Add(this.lblTorchLift, 0, 24);
            // 
            // numTorchLift
            // 
            this.numTorchLift.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numTorchLift.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numTorchLift.Name = "numTorchLift";
            this.numTorchLift.Size = new System.Drawing.Size(120, 25);
            this.numTorchLift.Value = new decimal(new int[] { 800, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numTorchLift, 1, 24);
            // 
            // lblGroupKeep
            // 
            this.lblGroupKeep.AutoSize = true;
            this.lblGroupKeep.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupKeep.Name = "lblGroupKeep";
            this.lblGroupKeep.Text = "数据保留";
            this.tableLayout.Controls.Add(this.lblGroupKeep, 0, 25);
            this.tableLayout.SetColumnSpan(this.lblGroupKeep, 2);
            // 
            // lblKeepWeld
            // 
            this.lblKeepWeld.AutoSize = true;
            this.lblKeepWeld.Name = "lblKeepWeld";
            this.lblKeepWeld.Text = "焊接记录保留 (天)";
            this.tableLayout.Controls.Add(this.lblKeepWeld, 0, 26);
            // 
            // numKeepWeld
            // 
            this.numKeepWeld.Increment = new decimal(new int[] { 30, 0, 0, 0 });
            this.numKeepWeld.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            this.numKeepWeld.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKeepWeld.Name = "numKeepWeld";
            this.numKeepWeld.Size = new System.Drawing.Size(120, 25);
            this.numKeepWeld.Value = new decimal(new int[] { 365, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numKeepWeld, 1, 26);
            // 
            // lblKeepCurve
            // 
            this.lblKeepCurve.AutoSize = true;
            this.lblKeepCurve.Name = "lblKeepCurve";
            this.lblKeepCurve.Text = "曲线数据保留 (天)";
            this.tableLayout.Controls.Add(this.lblKeepCurve, 0, 27);
            // 
            // numKeepCurve
            // 
            this.numKeepCurve.Increment = new decimal(new int[] { 30, 0, 0, 0 });
            this.numKeepCurve.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            this.numKeepCurve.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKeepCurve.Name = "numKeepCurve";
            this.numKeepCurve.Size = new System.Drawing.Size(120, 25);
            this.numKeepCurve.Value = new decimal(new int[] { 90, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numKeepCurve, 1, 27);
            // 
            // lblKeepLog
            // 
            this.lblKeepLog.AutoSize = true;
            this.lblKeepLog.Name = "lblKeepLog";
            this.lblKeepLog.Text = "日志保留 (天)";
            this.tableLayout.Controls.Add(this.lblKeepLog, 0, 28);
            // 
            // numKeepLog
            // 
            this.numKeepLog.Increment = new decimal(new int[] { 30, 0, 0, 0 });
            this.numKeepLog.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            this.numKeepLog.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKeepLog.Name = "numKeepLog";
            this.numKeepLog.Size = new System.Drawing.Size(120, 25);
            this.numKeepLog.Value = new decimal(new int[] { 90, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numKeepLog, 1, 28);
            // 
            // lblCleanTime
            // 
            this.lblCleanTime.AutoSize = true;
            this.lblCleanTime.Name = "lblCleanTime";
            this.lblCleanTime.Text = "自动清理时刻";
            this.tableLayout.Controls.Add(this.lblCleanTime, 0, 29);
            // 
            // txtCleanTime
            // 
            this.txtCleanTime.Name = "txtCleanTime";
            this.txtCleanTime.Size = new System.Drawing.Size(120, 25);
            this.txtCleanTime.Text = "02:00";
            this.tableLayout.Controls.Add(this.txtCleanTime, 1, 29);
            // 
            // TimeSettingsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "TimeSettingsUC";
            this.Size = new System.Drawing.Size(1100, 800);
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpMaxOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNtpRetry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycleWeld)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycleChange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycleLoad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShiftHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArcPre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArcStable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArcStop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGasPre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGasPost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTorchLift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepWeld)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepCurve)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupSystem;
        private System.Windows.Forms.Label lblSystemTime;
        private System.Windows.Forms.TextBox txtSystemTime;
        private System.Windows.Forms.Label lblTimeZone;
        private System.Windows.Forms.ComboBox cboTimeZone;
        private System.Windows.Forms.Label lblGroupNtp;
        private System.Windows.Forms.Label lblNtpEnabled;
        private System.Windows.Forms.CheckBox chkNtpEnabled;
        private System.Windows.Forms.Label lblNtpServer;
        private System.Windows.Forms.TextBox txtNtpServer;
        private System.Windows.Forms.Label lblNtpPort;
        private System.Windows.Forms.NumericUpDown numNtpPort;
        private System.Windows.Forms.Label lblNtpInterval;
        private System.Windows.Forms.NumericUpDown numNtpInterval;
        private System.Windows.Forms.Label lblNtpMaxOffset;
        private System.Windows.Forms.NumericUpDown numNtpMaxOffset;
        private System.Windows.Forms.Label lblNtpRetry;
        private System.Windows.Forms.NumericUpDown numNtpRetry;
        private System.Windows.Forms.Label lblGroupCycle;
        private System.Windows.Forms.Label lblCycleWeld;
        private System.Windows.Forms.NumericUpDown numCycleWeld;
        private System.Windows.Forms.Label lblCycleChange;
        private System.Windows.Forms.NumericUpDown numCycleChange;
        private System.Windows.Forms.Label lblCycleLoad;
        private System.Windows.Forms.NumericUpDown numCycleLoad;
        private System.Windows.Forms.Label lblShiftHours;
        private System.Windows.Forms.NumericUpDown numShiftHours;
        private System.Windows.Forms.Label lblShifts;
        private System.Windows.Forms.TextBox txtShifts;
        private System.Windows.Forms.Label lblGroupDelay;
        private System.Windows.Forms.Label lblArcPre;
        private System.Windows.Forms.NumericUpDown numArcPre;
        private System.Windows.Forms.Label lblArcStable;
        private System.Windows.Forms.NumericUpDown numArcStable;
        private System.Windows.Forms.Label lblArcStop;
        private System.Windows.Forms.NumericUpDown numArcStop;
        private System.Windows.Forms.Label lblGasPre;
        private System.Windows.Forms.NumericUpDown numGasPre;
        private System.Windows.Forms.Label lblGasPost;
        private System.Windows.Forms.NumericUpDown numGasPost;
        private System.Windows.Forms.Label lblTorchLift;
        private System.Windows.Forms.NumericUpDown numTorchLift;
        private System.Windows.Forms.Label lblGroupKeep;
        private System.Windows.Forms.Label lblKeepWeld;
        private System.Windows.Forms.NumericUpDown numKeepWeld;
        private System.Windows.Forms.Label lblKeepCurve;
        private System.Windows.Forms.NumericUpDown numKeepCurve;
        private System.Windows.Forms.Label lblKeepLog;
        private System.Windows.Forms.NumericUpDown numKeepLog;
        private System.Windows.Forms.Label lblCleanTime;
        private System.Windows.Forms.TextBox txtCleanTime;
    }
}
