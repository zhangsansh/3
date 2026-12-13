namespace WindowsFormsApp1.SettingPages
{
    partial class CommunicationSettingsUC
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
            this.lblGroupPlc = new System.Windows.Forms.Label();
            this.lblPlcEnabled = new System.Windows.Forms.Label();
            this.chkPlcEnabled = new System.Windows.Forms.CheckBox();
            this.lblPlcModel = new System.Windows.Forms.Label();
            this.cboPlcModel = new System.Windows.Forms.ComboBox();
            this.lblPlcIp = new System.Windows.Forms.Label();
            this.txtPlcIp = new System.Windows.Forms.TextBox();
            this.lblPlcRack = new System.Windows.Forms.Label();
            this.numPlcRack = new System.Windows.Forms.NumericUpDown();
            this.lblPlcSlot = new System.Windows.Forms.Label();
            this.numPlcSlot = new System.Windows.Forms.NumericUpDown();
            this.lblPlcPort = new System.Windows.Forms.Label();
            this.numPlcPort = new System.Windows.Forms.NumericUpDown();
            this.lblPlcReadCycle = new System.Windows.Forms.Label();
            this.numPlcReadCycle = new System.Windows.Forms.NumericUpDown();
            this.lblPlcWriteCycle = new System.Windows.Forms.Label();
            this.numPlcWriteCycle = new System.Windows.Forms.NumericUpDown();
            this.lblPlcTimeout = new System.Windows.Forms.Label();
            this.numPlcTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblPlcReconnect = new System.Windows.Forms.Label();
            this.numPlcReconnect = new System.Windows.Forms.NumericUpDown();
            this.lblDbWrite = new System.Windows.Forms.Label();
            this.numDbWrite = new System.Windows.Forms.NumericUpDown();
            this.lblDbRead = new System.Windows.Forms.Label();
            this.numDbRead = new System.Windows.Forms.NumericUpDown();
            this.lblDbParam = new System.Windows.Forms.Label();
            this.numDbParam = new System.Windows.Forms.NumericUpDown();
            this.lblGroupTcp = new System.Windows.Forms.Label();
            this.lblListenIp = new System.Windows.Forms.Label();
            this.txtListenIp = new System.Windows.Forms.TextBox();
            this.lblListenPort = new System.Windows.Forms.Label();
            this.numListenPort = new System.Windows.Forms.NumericUpDown();
            this.lblGroupMes = new System.Windows.Forms.Label();
            this.lblMesEnabled = new System.Windows.Forms.Label();
            this.chkMesEnabled = new System.Windows.Forms.CheckBox();
            this.lblMesIp = new System.Windows.Forms.Label();
            this.txtMesIp = new System.Windows.Forms.TextBox();
            this.lblMesPort = new System.Windows.Forms.Label();
            this.numMesPort = new System.Windows.Forms.NumericUpDown();
            this.lblGroupCommon = new System.Windows.Forms.Label();
            this.lblCommLog = new System.Windows.Forms.Label();
            this.chkCommLog = new System.Windows.Forms.CheckBox();
            this.lblLogLevel = new System.Windows.Forms.Label();
            this.cboLogLevel = new System.Windows.Forms.ComboBox();
            this.lblOfflineCache = new System.Windows.Forms.Label();
            this.numOfflineCache = new System.Windows.Forms.NumericUpDown();
            this.lblAutoReconnect = new System.Windows.Forms.Label();
            this.chkAutoReconnect = new System.Windows.Forms.CheckBox();
            this.lblGroupDb = new System.Windows.Forms.Label();
            this.lblDbEnabled = new System.Windows.Forms.Label();
            this.chkDbEnabled = new System.Windows.Forms.CheckBox();
            this.lblDbFile = new System.Windows.Forms.Label();
            this.panelDbFile = new System.Windows.Forms.FlowLayoutPanel();
            this.txtDbFile = new System.Windows.Forms.TextBox();
            this.btnDbBrowse = new System.Windows.Forms.Button();
            this.lblDbAutoSync = new System.Windows.Forms.Label();
            this.chkDbAutoSync = new System.Windows.Forms.CheckBox();
            this.lblDbTimeout = new System.Windows.Forms.Label();
            this.numDbTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblDbTest = new System.Windows.Forms.Label();
            this.btnDbTest = new System.Windows.Forms.Button();
            this.lblDbTestResult = new System.Windows.Forms.Label();
            this.tableLayout.SuspendLayout();
            this.panelDbFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcRack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcSlot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcReadCycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcWriteCycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcReconnect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbWrite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbRead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbParam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numListenPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMesPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOfflineCache)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbTimeout)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.AutoSize = true;
            this.tableLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.Controls.Add(this.lblHint, 0, 1);
            this.tableLayout.Controls.Add(this.lblGroupPlc, 0, 2);
            this.tableLayout.Controls.Add(this.lblPlcEnabled, 0, 3);
            this.tableLayout.Controls.Add(this.chkPlcEnabled, 1, 3);
            this.tableLayout.Controls.Add(this.lblPlcModel, 0, 4);
            this.tableLayout.Controls.Add(this.cboPlcModel, 1, 4);
            this.tableLayout.Controls.Add(this.lblPlcIp, 0, 5);
            this.tableLayout.Controls.Add(this.txtPlcIp, 1, 5);
            this.tableLayout.Controls.Add(this.lblPlcRack, 0, 6);
            this.tableLayout.Controls.Add(this.numPlcRack, 1, 6);
            this.tableLayout.Controls.Add(this.lblPlcSlot, 0, 7);
            this.tableLayout.Controls.Add(this.numPlcSlot, 1, 7);
            this.tableLayout.Controls.Add(this.lblPlcPort, 0, 8);
            this.tableLayout.Controls.Add(this.numPlcPort, 1, 8);
            this.tableLayout.Controls.Add(this.lblPlcReadCycle, 0, 9);
            this.tableLayout.Controls.Add(this.numPlcReadCycle, 1, 9);
            this.tableLayout.Controls.Add(this.lblPlcWriteCycle, 0, 10);
            this.tableLayout.Controls.Add(this.numPlcWriteCycle, 1, 10);
            this.tableLayout.Controls.Add(this.lblPlcTimeout, 0, 11);
            this.tableLayout.Controls.Add(this.numPlcTimeout, 1, 11);
            this.tableLayout.Controls.Add(this.lblPlcReconnect, 0, 12);
            this.tableLayout.Controls.Add(this.numPlcReconnect, 1, 12);
            this.tableLayout.Controls.Add(this.lblDbWrite, 0, 13);
            this.tableLayout.Controls.Add(this.numDbWrite, 1, 13);
            this.tableLayout.Controls.Add(this.lblDbRead, 0, 14);
            this.tableLayout.Controls.Add(this.numDbRead, 1, 14);
            this.tableLayout.Controls.Add(this.lblDbParam, 0, 15);
            this.tableLayout.Controls.Add(this.numDbParam, 1, 15);
            this.tableLayout.Controls.Add(this.lblGroupTcp, 0, 16);
            this.tableLayout.Controls.Add(this.lblListenIp, 0, 17);
            this.tableLayout.Controls.Add(this.txtListenIp, 1, 17);
            this.tableLayout.Controls.Add(this.lblListenPort, 0, 18);
            this.tableLayout.Controls.Add(this.numListenPort, 1, 18);
            this.tableLayout.Controls.Add(this.lblGroupMes, 0, 19);
            this.tableLayout.Controls.Add(this.lblMesEnabled, 0, 20);
            this.tableLayout.Controls.Add(this.chkMesEnabled, 1, 20);
            this.tableLayout.Controls.Add(this.lblMesIp, 0, 21);
            this.tableLayout.Controls.Add(this.txtMesIp, 1, 21);
            this.tableLayout.Controls.Add(this.lblMesPort, 0, 22);
            this.tableLayout.Controls.Add(this.numMesPort, 1, 22);
            this.tableLayout.Controls.Add(this.lblGroupCommon, 0, 23);
            this.tableLayout.Controls.Add(this.lblCommLog, 0, 24);
            this.tableLayout.Controls.Add(this.chkCommLog, 1, 24);
            this.tableLayout.Controls.Add(this.lblLogLevel, 0, 25);
            this.tableLayout.Controls.Add(this.cboLogLevel, 1, 25);
            this.tableLayout.Controls.Add(this.lblOfflineCache, 0, 26);
            this.tableLayout.Controls.Add(this.numOfflineCache, 1, 26);
            this.tableLayout.Controls.Add(this.lblAutoReconnect, 0, 27);
            this.tableLayout.Controls.Add(this.chkAutoReconnect, 1, 27);
            this.tableLayout.Controls.Add(this.lblGroupDb, 0, 28);
            this.tableLayout.Controls.Add(this.lblDbEnabled, 0, 29);
            this.tableLayout.Controls.Add(this.chkDbEnabled, 1, 29);
            this.tableLayout.Controls.Add(this.lblDbFile, 0, 30);
            this.tableLayout.Controls.Add(this.panelDbFile, 1, 30);
            this.tableLayout.Controls.Add(this.lblDbAutoSync, 0, 31);
            this.tableLayout.Controls.Add(this.chkDbAutoSync, 1, 31);
            this.tableLayout.Controls.Add(this.lblDbTimeout, 0, 32);
            this.tableLayout.Controls.Add(this.numDbTimeout, 1, 32);
            this.tableLayout.Controls.Add(this.lblDbTest, 0, 33);
            this.tableLayout.Controls.Add(this.btnDbTest, 1, 33);
            this.tableLayout.Controls.Add(this.lblDbTestResult, 0, 34);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 35;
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
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "通讯设置";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "IP、端口与数据库文件是现场值，改错会导致连接失败；PLC/TCP 参数保存后重连生效，数据库设置需重启程序生效。";
            // 
            // lblGroupPlc
            // 
            this.lblGroupPlc.AutoSize = true;
            this.lblGroupPlc.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupPlc, 2);
            this.lblGroupPlc.Name = "lblGroupPlc";
            this.lblGroupPlc.TabIndex = 3;
            this.lblGroupPlc.Text = "PLC";
            // 
            // lblPlcEnabled
            // 
            this.lblPlcEnabled.AutoSize = true;
            this.lblPlcEnabled.Name = "lblPlcEnabled";
            this.lblPlcEnabled.TabIndex = 4;
            this.lblPlcEnabled.Text = "启用";
            // 
            // chkPlcEnabled
            // 
            this.chkPlcEnabled.AutoSize = true;
            this.chkPlcEnabled.Name = "chkPlcEnabled";
            this.chkPlcEnabled.TabIndex = 5;
            this.chkPlcEnabled.Text = "";
            // 
            // lblPlcModel
            // 
            this.lblPlcModel.AutoSize = true;
            this.lblPlcModel.Name = "lblPlcModel";
            this.lblPlcModel.TabIndex = 6;
            this.lblPlcModel.Text = "型号";
            // 
            // cboPlcModel
            // 
            this.cboPlcModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlcModel.Items.AddRange(new object[] {
            "Siemens S7-1200"
            ,"Siemens S7-1500"
            ,"Siemens S7-300"
            ,"Modbus TCP"
            });
            this.cboPlcModel.Name = "cboPlcModel";
            this.cboPlcModel.Size = new System.Drawing.Size(220, 23);
            this.cboPlcModel.TabIndex = 7;
            // 
            // lblPlcIp
            // 
            this.lblPlcIp.AutoSize = true;
            this.lblPlcIp.Name = "lblPlcIp";
            this.lblPlcIp.TabIndex = 8;
            this.lblPlcIp.Text = "IP 地址";
            // 
            // txtPlcIp
            // 
            this.txtPlcIp.Name = "txtPlcIp";
            this.txtPlcIp.Size = new System.Drawing.Size(180, 23);
            this.txtPlcIp.TabIndex = 9;
            // 
            // lblPlcRack
            // 
            this.lblPlcRack.AutoSize = true;
            this.lblPlcRack.Name = "lblPlcRack";
            this.lblPlcRack.TabIndex = 10;
            this.lblPlcRack.Text = "机架号";
            // 
            // numPlcRack
            // 
            this.numPlcRack.Maximum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numPlcRack.Name = "numPlcRack";
            this.numPlcRack.Size = new System.Drawing.Size(120, 23);
            this.numPlcRack.TabIndex = 11;
            this.numPlcRack.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPlcSlot
            // 
            this.lblPlcSlot.AutoSize = true;
            this.lblPlcSlot.Name = "lblPlcSlot";
            this.lblPlcSlot.TabIndex = 12;
            this.lblPlcSlot.Text = "槽号";
            // 
            // numPlcSlot
            // 
            this.numPlcSlot.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.numPlcSlot.Name = "numPlcSlot";
            this.numPlcSlot.Size = new System.Drawing.Size(120, 23);
            this.numPlcSlot.TabIndex = 13;
            this.numPlcSlot.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblPlcPort
            // 
            this.lblPlcPort.AutoSize = true;
            this.lblPlcPort.Name = "lblPlcPort";
            this.lblPlcPort.TabIndex = 14;
            this.lblPlcPort.Text = "端口";
            // 
            // numPlcPort
            // 
            this.numPlcPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPlcPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPlcPort.Name = "numPlcPort";
            this.numPlcPort.Size = new System.Drawing.Size(120, 23);
            this.numPlcPort.TabIndex = 15;
            this.numPlcPort.Value = new decimal(new int[] {
            102,
            0,
            0,
            0});
            // 
            // lblPlcReadCycle
            // 
            this.lblPlcReadCycle.AutoSize = true;
            this.lblPlcReadCycle.Name = "lblPlcReadCycle";
            this.lblPlcReadCycle.TabIndex = 16;
            this.lblPlcReadCycle.Text = "读取周期 (ms)";
            // 
            // numPlcReadCycle
            // 
            this.numPlcReadCycle.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPlcReadCycle.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numPlcReadCycle.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPlcReadCycle.Name = "numPlcReadCycle";
            this.numPlcReadCycle.Size = new System.Drawing.Size(120, 23);
            this.numPlcReadCycle.TabIndex = 17;
            this.numPlcReadCycle.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblPlcWriteCycle
            // 
            this.lblPlcWriteCycle.AutoSize = true;
            this.lblPlcWriteCycle.Name = "lblPlcWriteCycle";
            this.lblPlcWriteCycle.TabIndex = 18;
            this.lblPlcWriteCycle.Text = "写入周期 (ms)";
            // 
            // numPlcWriteCycle
            // 
            this.numPlcWriteCycle.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPlcWriteCycle.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numPlcWriteCycle.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPlcWriteCycle.Name = "numPlcWriteCycle";
            this.numPlcWriteCycle.Size = new System.Drawing.Size(120, 23);
            this.numPlcWriteCycle.TabIndex = 19;
            this.numPlcWriteCycle.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblPlcTimeout
            // 
            this.lblPlcTimeout.AutoSize = true;
            this.lblPlcTimeout.Name = "lblPlcTimeout";
            this.lblPlcTimeout.TabIndex = 20;
            this.lblPlcTimeout.Text = "超时 (ms)";
            // 
            // numPlcTimeout
            // 
            this.numPlcTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numPlcTimeout.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numPlcTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numPlcTimeout.Name = "numPlcTimeout";
            this.numPlcTimeout.Size = new System.Drawing.Size(120, 23);
            this.numPlcTimeout.TabIndex = 21;
            this.numPlcTimeout.Value = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            // 
            // lblPlcReconnect
            // 
            this.lblPlcReconnect.AutoSize = true;
            this.lblPlcReconnect.Name = "lblPlcReconnect";
            this.lblPlcReconnect.TabIndex = 22;
            this.lblPlcReconnect.Text = "重连间隔 (s)";
            // 
            // numPlcReconnect
            // 
            this.numPlcReconnect.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPlcReconnect.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numPlcReconnect.Name = "numPlcReconnect";
            this.numPlcReconnect.Size = new System.Drawing.Size(120, 23);
            this.numPlcReconnect.TabIndex = 23;
            this.numPlcReconnect.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblDbWrite
            // 
            this.lblDbWrite.AutoSize = true;
            this.lblDbWrite.Name = "lblDbWrite";
            this.lblDbWrite.TabIndex = 24;
            this.lblDbWrite.Text = "DB 写控制";
            // 
            // numDbWrite
            // 
            this.numDbWrite.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDbWrite.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numDbWrite.Name = "numDbWrite";
            this.numDbWrite.Size = new System.Drawing.Size(120, 23);
            this.numDbWrite.TabIndex = 25;
            this.numDbWrite.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblDbRead
            // 
            this.lblDbRead.AutoSize = true;
            this.lblDbRead.Name = "lblDbRead";
            this.lblDbRead.TabIndex = 26;
            this.lblDbRead.Text = "DB 读状态";
            // 
            // numDbRead
            // 
            this.numDbRead.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDbRead.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numDbRead.Name = "numDbRead";
            this.numDbRead.Size = new System.Drawing.Size(120, 23);
            this.numDbRead.TabIndex = 27;
            this.numDbRead.Value = new decimal(new int[] {
            101,
            0,
            0,
            0});
            // 
            // lblDbParam
            // 
            this.lblDbParam.AutoSize = true;
            this.lblDbParam.Name = "lblDbParam";
            this.lblDbParam.TabIndex = 28;
            this.lblDbParam.Text = "DB 工艺参数";
            // 
            // numDbParam
            // 
            this.numDbParam.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDbParam.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numDbParam.Name = "numDbParam";
            this.numDbParam.Size = new System.Drawing.Size(120, 23);
            this.numDbParam.TabIndex = 29;
            this.numDbParam.Value = new decimal(new int[] {
            102,
            0,
            0,
            0});
            // 
            // lblGroupTcp
            // 
            this.lblGroupTcp.AutoSize = true;
            this.lblGroupTcp.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupTcp, 2);
            this.lblGroupTcp.Name = "lblGroupTcp";
            this.lblGroupTcp.TabIndex = 30;
            this.lblGroupTcp.Text = "上位机 TCP 服务";
            // 
            // lblListenIp
            // 
            this.lblListenIp.AutoSize = true;
            this.lblListenIp.Name = "lblListenIp";
            this.lblListenIp.TabIndex = 31;
            this.lblListenIp.Text = "监听 IP";
            // 
            // txtListenIp
            // 
            this.txtListenIp.Name = "txtListenIp";
            this.txtListenIp.Size = new System.Drawing.Size(180, 23);
            this.txtListenIp.TabIndex = 32;
            // 
            // lblListenPort
            // 
            this.lblListenPort.AutoSize = true;
            this.lblListenPort.Name = "lblListenPort";
            this.lblListenPort.TabIndex = 33;
            this.lblListenPort.Text = "监听端口";
            // 
            // numListenPort
            // 
            this.numListenPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numListenPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numListenPort.Name = "numListenPort";
            this.numListenPort.Size = new System.Drawing.Size(120, 23);
            this.numListenPort.TabIndex = 34;
            this.numListenPort.Value = new decimal(new int[] {
            8889,
            0,
            0,
            0});
            // 
            // lblGroupMes
            // 
            this.lblGroupMes.AutoSize = true;
            this.lblGroupMes.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupMes, 2);
            this.lblGroupMes.Name = "lblGroupMes";
            this.lblGroupMes.TabIndex = 35;
            this.lblGroupMes.Text = "上位系统 MES";
            // 
            // lblMesEnabled
            // 
            this.lblMesEnabled.AutoSize = true;
            this.lblMesEnabled.Name = "lblMesEnabled";
            this.lblMesEnabled.TabIndex = 36;
            this.lblMesEnabled.Text = "启用";
            // 
            // chkMesEnabled
            // 
            this.chkMesEnabled.AutoSize = true;
            this.chkMesEnabled.Name = "chkMesEnabled";
            this.chkMesEnabled.TabIndex = 37;
            this.chkMesEnabled.Text = "";
            // 
            // lblMesIp
            // 
            this.lblMesIp.AutoSize = true;
            this.lblMesIp.Name = "lblMesIp";
            this.lblMesIp.TabIndex = 38;
            this.lblMesIp.Text = "IP 地址";
            // 
            // txtMesIp
            // 
            this.txtMesIp.Name = "txtMesIp";
            this.txtMesIp.Size = new System.Drawing.Size(180, 23);
            this.txtMesIp.TabIndex = 39;
            // 
            // lblMesPort
            // 
            this.lblMesPort.AutoSize = true;
            this.lblMesPort.Name = "lblMesPort";
            this.lblMesPort.TabIndex = 40;
            this.lblMesPort.Text = "端口";
            // 
            // numMesPort
            // 
            this.numMesPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMesPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numMesPort.Name = "numMesPort";
            this.numMesPort.Size = new System.Drawing.Size(120, 23);
            this.numMesPort.TabIndex = 41;
            this.numMesPort.Value = new decimal(new int[] {
            502,
            0,
            0,
            0});
            // 
            // lblGroupCommon
            // 
            this.lblGroupCommon.AutoSize = true;
            this.lblGroupCommon.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupCommon, 2);
            this.lblGroupCommon.Name = "lblGroupCommon";
            this.lblGroupCommon.TabIndex = 42;
            this.lblGroupCommon.Text = "通用";
            // 
            // lblCommLog
            // 
            this.lblCommLog.AutoSize = true;
            this.lblCommLog.Name = "lblCommLog";
            this.lblCommLog.TabIndex = 43;
            this.lblCommLog.Text = "通讯日志";
            // 
            // chkCommLog
            // 
            this.chkCommLog.AutoSize = true;
            this.chkCommLog.Name = "chkCommLog";
            this.chkCommLog.TabIndex = 44;
            this.chkCommLog.Text = "";
            // 
            // lblLogLevel
            // 
            this.lblLogLevel.AutoSize = true;
            this.lblLogLevel.Name = "lblLogLevel";
            this.lblLogLevel.TabIndex = 45;
            this.lblLogLevel.Text = "日志级别";
            // 
            // cboLogLevel
            // 
            this.cboLogLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLogLevel.Items.AddRange(new object[] {
            "Debug"
            ,"Info"
            ,"Warn"
            ,"Error"
            });
            this.cboLogLevel.Name = "cboLogLevel";
            this.cboLogLevel.Size = new System.Drawing.Size(220, 23);
            this.cboLogLevel.TabIndex = 46;
            // 
            // lblOfflineCache
            // 
            this.lblOfflineCache.AutoSize = true;
            this.lblOfflineCache.Name = "lblOfflineCache";
            this.lblOfflineCache.TabIndex = 47;
            this.lblOfflineCache.Text = "断线缓存条数";
            // 
            // numOfflineCache
            // 
            this.numOfflineCache.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numOfflineCache.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numOfflineCache.Name = "numOfflineCache";
            this.numOfflineCache.Size = new System.Drawing.Size(120, 23);
            this.numOfflineCache.TabIndex = 48;
            this.numOfflineCache.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            // 
            // lblAutoReconnect
            // 
            this.lblAutoReconnect.AutoSize = true;
            this.lblAutoReconnect.Name = "lblAutoReconnect";
            this.lblAutoReconnect.TabIndex = 49;
            this.lblAutoReconnect.Text = "自动重连";
            // 
            // chkAutoReconnect
            // 
            this.chkAutoReconnect.AutoSize = true;
            this.chkAutoReconnect.Name = "chkAutoReconnect";
            this.chkAutoReconnect.TabIndex = 50;
            this.chkAutoReconnect.Text = "";
            // 
            // lblGroupDb
            // 
            this.lblGroupDb.AutoSize = true;
            this.lblGroupDb.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupDb, 2);
            this.lblGroupDb.Name = "lblGroupDb";
            this.lblGroupDb.TabIndex = 51;
            this.lblGroupDb.Text = "数据库";
            // 
            // lblDbEnabled
            // 
            this.lblDbEnabled.AutoSize = true;
            this.lblDbEnabled.Name = "lblDbEnabled";
            this.lblDbEnabled.TabIndex = 52;
            this.lblDbEnabled.Text = "启用数据库";
            // 
            // chkDbEnabled
            // 
            this.chkDbEnabled.AutoSize = true;
            this.chkDbEnabled.Name = "chkDbEnabled";
            this.chkDbEnabled.TabIndex = 53;
            this.chkDbEnabled.Text = "";
            // 
            // lblDbFile
            // 
            this.lblDbFile.AutoSize = true;
            this.lblDbFile.Name = "lblDbFile";
            this.lblDbFile.TabIndex = 54;
            this.lblDbFile.Text = "数据库文件";
            // 
            // panelDbFile
            // 
            this.panelDbFile.AutoSize = true;
            this.panelDbFile.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelDbFile.Controls.Add(this.txtDbFile);
            this.panelDbFile.Controls.Add(this.btnDbBrowse);
            this.panelDbFile.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.panelDbFile.Name = "panelDbFile";
            this.panelDbFile.WrapContents = false;
            this.panelDbFile.TabIndex = 55;
            // 
            // txtDbFile
            // 
            this.txtDbFile.Name = "txtDbFile";
            this.txtDbFile.Size = new System.Drawing.Size(420, 23);
            this.txtDbFile.TabIndex = 0;
            // 
            // btnDbBrowse
            // 
            this.btnDbBrowse.Name = "btnDbBrowse";
            this.btnDbBrowse.Size = new System.Drawing.Size(90, 25);
            this.btnDbBrowse.TabIndex = 1;
            this.btnDbBrowse.Text = "浏览...";
            this.btnDbBrowse.UseVisualStyleBackColor = true;
            // 
            // lblDbAutoSync
            // 
            this.lblDbAutoSync.AutoSize = true;
            this.lblDbAutoSync.Name = "lblDbAutoSync";
            this.lblDbAutoSync.TabIndex = 56;
            this.lblDbAutoSync.Text = "启动时自动建表";
            // 
            // chkDbAutoSync
            // 
            this.chkDbAutoSync.AutoSize = true;
            this.chkDbAutoSync.Name = "chkDbAutoSync";
            this.chkDbAutoSync.TabIndex = 57;
            this.chkDbAutoSync.Text = "";
            // 
            // lblDbTimeout
            // 
            this.lblDbTimeout.AutoSize = true;
            this.lblDbTimeout.Name = "lblDbTimeout";
            this.lblDbTimeout.TabIndex = 58;
            this.lblDbTimeout.Text = "连接超时 (s)";
            // 
            // numDbTimeout
            // 
            this.numDbTimeout.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numDbTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDbTimeout.Name = "numDbTimeout";
            this.numDbTimeout.Size = new System.Drawing.Size(120, 23);
            this.numDbTimeout.TabIndex = 59;
            this.numDbTimeout.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // lblDbTest
            // 
            this.lblDbTest.AutoSize = true;
            this.lblDbTest.Name = "lblDbTest";
            this.lblDbTest.TabIndex = 60;
            this.lblDbTest.Text = "连接测试";
            // 
            // btnDbTest
            // 
            this.btnDbTest.Name = "btnDbTest";
            this.btnDbTest.Size = new System.Drawing.Size(120, 28);
            this.btnDbTest.TabIndex = 61;
            this.btnDbTest.Text = "测试连接";
            this.btnDbTest.UseVisualStyleBackColor = true;
            // Tag 供 SettingPageUC 识别：只读状态下仍允许点击（纯读操作，不修改配置）
            this.btnDbTest.Tag = "AlwaysEnabled";
            // 
            // lblDbTestResult
            // 
            this.lblDbTestResult.AutoSize = true;
            this.lblDbTestResult.Margin = new System.Windows.Forms.Padding(3, 2, 3, 6);
            this.tableLayout.SetColumnSpan(this.lblDbTestResult, 2);
            this.lblDbTestResult.Name = "lblDbTestResult";
            this.lblDbTestResult.TabIndex = 62;
            this.lblDbTestResult.Text = "尚未测试";
            // 
            // CommunicationSettingsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "CommunicationSettingsUC";
            this.Size = new System.Drawing.Size(1074, 800);
            this.panelDbFile.ResumeLayout(false);
            this.panelDbFile.PerformLayout();
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcRack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcSlot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcReadCycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcWriteCycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlcReconnect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbWrite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbRead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbParam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numListenPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMesPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOfflineCache)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDbTimeout)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupPlc;
        private System.Windows.Forms.Label lblPlcEnabled;
        private System.Windows.Forms.CheckBox chkPlcEnabled;
        private System.Windows.Forms.Label lblPlcModel;
        private System.Windows.Forms.ComboBox cboPlcModel;
        private System.Windows.Forms.Label lblPlcIp;
        private System.Windows.Forms.TextBox txtPlcIp;
        private System.Windows.Forms.Label lblPlcRack;
        private System.Windows.Forms.NumericUpDown numPlcRack;
        private System.Windows.Forms.Label lblPlcSlot;
        private System.Windows.Forms.NumericUpDown numPlcSlot;
        private System.Windows.Forms.Label lblPlcPort;
        private System.Windows.Forms.NumericUpDown numPlcPort;
        private System.Windows.Forms.Label lblPlcReadCycle;
        private System.Windows.Forms.NumericUpDown numPlcReadCycle;
        private System.Windows.Forms.Label lblPlcWriteCycle;
        private System.Windows.Forms.NumericUpDown numPlcWriteCycle;
        private System.Windows.Forms.Label lblPlcTimeout;
        private System.Windows.Forms.NumericUpDown numPlcTimeout;
        private System.Windows.Forms.Label lblPlcReconnect;
        private System.Windows.Forms.NumericUpDown numPlcReconnect;
        private System.Windows.Forms.Label lblDbWrite;
        private System.Windows.Forms.NumericUpDown numDbWrite;
        private System.Windows.Forms.Label lblDbRead;
        private System.Windows.Forms.NumericUpDown numDbRead;
        private System.Windows.Forms.Label lblDbParam;
        private System.Windows.Forms.NumericUpDown numDbParam;
        private System.Windows.Forms.Label lblGroupTcp;
        private System.Windows.Forms.Label lblListenIp;
        private System.Windows.Forms.TextBox txtListenIp;
        private System.Windows.Forms.Label lblListenPort;
        private System.Windows.Forms.NumericUpDown numListenPort;
        private System.Windows.Forms.Label lblGroupMes;
        private System.Windows.Forms.Label lblMesEnabled;
        private System.Windows.Forms.CheckBox chkMesEnabled;
        private System.Windows.Forms.Label lblMesIp;
        private System.Windows.Forms.TextBox txtMesIp;
        private System.Windows.Forms.Label lblMesPort;
        private System.Windows.Forms.NumericUpDown numMesPort;
        private System.Windows.Forms.Label lblGroupCommon;
        private System.Windows.Forms.Label lblCommLog;
        private System.Windows.Forms.CheckBox chkCommLog;
        private System.Windows.Forms.Label lblLogLevel;
        private System.Windows.Forms.ComboBox cboLogLevel;
        private System.Windows.Forms.Label lblOfflineCache;
        private System.Windows.Forms.NumericUpDown numOfflineCache;
        private System.Windows.Forms.Label lblAutoReconnect;
        private System.Windows.Forms.CheckBox chkAutoReconnect;
        private System.Windows.Forms.Label lblGroupDb;
        private System.Windows.Forms.Label lblDbEnabled;
        private System.Windows.Forms.CheckBox chkDbEnabled;
        private System.Windows.Forms.Label lblDbFile;
        private System.Windows.Forms.FlowLayoutPanel panelDbFile;
        private System.Windows.Forms.TextBox txtDbFile;
        private System.Windows.Forms.Button btnDbBrowse;
        private System.Windows.Forms.Label lblDbAutoSync;
        private System.Windows.Forms.CheckBox chkDbAutoSync;
        private System.Windows.Forms.Label lblDbTimeout;
        private System.Windows.Forms.NumericUpDown numDbTimeout;
        private System.Windows.Forms.Label lblDbTest;
        private System.Windows.Forms.Button btnDbTest;
        private System.Windows.Forms.Label lblDbTestResult;
    }
}
