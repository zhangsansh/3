namespace WindowsFormsApp1.SettingPages
{
    partial class FilmNumberSettingsUC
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
            this.lblGroupCode = new System.Windows.Forms.Label();
            this.lblFilmEnabled = new System.Windows.Forms.Label();
            this.chkFilmEnabled = new System.Windows.Forms.CheckBox();
            this.lblFilmPrefix = new System.Windows.Forms.Label();
            this.txtFilmPrefix = new System.Windows.Forms.TextBox();
            this.lblFilmRule = new System.Windows.Forms.Label();
            this.txtFilmRule = new System.Windows.Forms.TextBox();
            this.lblFilmSerialDigits = new System.Windows.Forms.Label();
            this.numFilmSerialDigits = new System.Windows.Forms.NumericUpDown();
            this.lblFilmStartSerial = new System.Windows.Forms.Label();
            this.numFilmStartSerial = new System.Windows.Forms.NumericUpDown();
            this.lblFilmDailyReset = new System.Windows.Forms.Label();
            this.chkFilmDailyReset = new System.Windows.Forms.CheckBox();
            this.lblFilmExample = new System.Windows.Forms.Label();
            this.txtFilmExample = new System.Windows.Forms.TextBox();
            this.lblGroupScan = new System.Windows.Forms.Label();
            this.lblFilmSource = new System.Windows.Forms.Label();
            this.cboFilmSource = new System.Windows.Forms.ComboBox();
            this.lblScanTimeout = new System.Windows.Forms.Label();
            this.numScanTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblAllowManual = new System.Windows.Forms.Label();
            this.chkAllowManual = new System.Windows.Forms.CheckBox();
            this.lblManualCheck = new System.Windows.Forms.Label();
            this.cboManualCheck = new System.Windows.Forms.ComboBox();
            this.lblDuplicateHandle = new System.Windows.Forms.Label();
            this.cboDuplicateHandle = new System.Windows.Forms.ComboBox();
            this.lblNoScanHandle = new System.Windows.Forms.Label();
            this.cboNoScanHandle = new System.Windows.Forms.ComboBox();
            this.lblGroupLength = new System.Windows.Forms.Label();
            this.lblMinLength = new System.Windows.Forms.Label();
            this.numMinLength = new System.Windows.Forms.NumericUpDown();
            this.lblMaxLength = new System.Windows.Forms.Label();
            this.numMaxLength = new System.Windows.Forms.NumericUpDown();
            this.lblGroupSpec = new System.Windows.Forms.Label();
            this.lblFilmWidthMin = new System.Windows.Forms.Label();
            this.numFilmWidthMin = new System.Windows.Forms.NumericUpDown();
            this.lblFilmWidthMax = new System.Windows.Forms.Label();
            this.numFilmWidthMax = new System.Windows.Forms.NumericUpDown();
            this.lblFilmThickMin = new System.Windows.Forms.Label();
            this.numFilmThickMin = new System.Windows.Forms.NumericUpDown();
            this.lblFilmThickMax = new System.Windows.Forms.Label();
            this.numFilmThickMax = new System.Windows.Forms.NumericUpDown();
            this.lblGroupPrint = new System.Windows.Forms.Label();
            this.lblPrintEnabled = new System.Windows.Forms.Label();
            this.chkPrintEnabled = new System.Windows.Forms.CheckBox();
            this.lblPrinter = new System.Windows.Forms.Label();
            this.txtPrinter = new System.Windows.Forms.TextBox();
            this.lblPrintCopies = new System.Windows.Forms.Label();
            this.numPrintCopies = new System.Windows.Forms.NumericUpDown();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmSerialDigits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmStartSerial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmWidthMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmWidthMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmThickMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmThickMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrintCopies)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.AutoSize = true;
            this.tableLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.Controls.Add(this.lblHint, 0, 1);
            this.tableLayout.Controls.Add(this.lblGroupCode, 0, 2);
            this.tableLayout.Controls.Add(this.lblFilmEnabled, 0, 3);
            this.tableLayout.Controls.Add(this.chkFilmEnabled, 1, 3);
            this.tableLayout.Controls.Add(this.lblFilmPrefix, 0, 4);
            this.tableLayout.Controls.Add(this.txtFilmPrefix, 1, 4);
            this.tableLayout.Controls.Add(this.lblFilmRule, 0, 5);
            this.tableLayout.Controls.Add(this.txtFilmRule, 1, 5);
            this.tableLayout.Controls.Add(this.lblFilmSerialDigits, 0, 6);
            this.tableLayout.Controls.Add(this.numFilmSerialDigits, 1, 6);
            this.tableLayout.Controls.Add(this.lblFilmStartSerial, 0, 7);
            this.tableLayout.Controls.Add(this.numFilmStartSerial, 1, 7);
            this.tableLayout.Controls.Add(this.lblFilmDailyReset, 0, 8);
            this.tableLayout.Controls.Add(this.chkFilmDailyReset, 1, 8);
            this.tableLayout.Controls.Add(this.lblFilmExample, 0, 9);
            this.tableLayout.Controls.Add(this.txtFilmExample, 1, 9);
            this.tableLayout.Controls.Add(this.lblGroupScan, 0, 10);
            this.tableLayout.Controls.Add(this.lblFilmSource, 0, 11);
            this.tableLayout.Controls.Add(this.cboFilmSource, 1, 11);
            this.tableLayout.Controls.Add(this.lblScanTimeout, 0, 12);
            this.tableLayout.Controls.Add(this.numScanTimeout, 1, 12);
            this.tableLayout.Controls.Add(this.lblAllowManual, 0, 13);
            this.tableLayout.Controls.Add(this.chkAllowManual, 1, 13);
            this.tableLayout.Controls.Add(this.lblManualCheck, 0, 14);
            this.tableLayout.Controls.Add(this.cboManualCheck, 1, 14);
            this.tableLayout.Controls.Add(this.lblDuplicateHandle, 0, 15);
            this.tableLayout.Controls.Add(this.cboDuplicateHandle, 1, 15);
            this.tableLayout.Controls.Add(this.lblNoScanHandle, 0, 16);
            this.tableLayout.Controls.Add(this.cboNoScanHandle, 1, 16);
            this.tableLayout.Controls.Add(this.lblGroupLength, 0, 17);
            this.tableLayout.Controls.Add(this.lblMinLength, 0, 18);
            this.tableLayout.Controls.Add(this.numMinLength, 1, 18);
            this.tableLayout.Controls.Add(this.lblMaxLength, 0, 19);
            this.tableLayout.Controls.Add(this.numMaxLength, 1, 19);
            this.tableLayout.Controls.Add(this.lblGroupSpec, 0, 20);
            this.tableLayout.Controls.Add(this.lblFilmWidthMin, 0, 21);
            this.tableLayout.Controls.Add(this.numFilmWidthMin, 1, 21);
            this.tableLayout.Controls.Add(this.lblFilmWidthMax, 0, 22);
            this.tableLayout.Controls.Add(this.numFilmWidthMax, 1, 22);
            this.tableLayout.Controls.Add(this.lblFilmThickMin, 0, 23);
            this.tableLayout.Controls.Add(this.numFilmThickMin, 1, 23);
            this.tableLayout.Controls.Add(this.lblFilmThickMax, 0, 24);
            this.tableLayout.Controls.Add(this.numFilmThickMax, 1, 24);
            this.tableLayout.Controls.Add(this.lblGroupPrint, 0, 25);
            this.tableLayout.Controls.Add(this.lblPrintEnabled, 0, 26);
            this.tableLayout.Controls.Add(this.chkPrintEnabled, 1, 26);
            this.tableLayout.Controls.Add(this.lblPrinter, 0, 27);
            this.tableLayout.Controls.Add(this.txtPrinter, 1, 27);
            this.tableLayout.Controls.Add(this.lblPrintCopies, 0, 28);
            this.tableLayout.Controls.Add(this.numPrintCopies, 1, 28);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Location = new System.Drawing.Point(0, 0);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 29;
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
            this.tableLayout.Size = new System.Drawing.Size(1048, 962);
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "膜号设置";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "膜号是焊接记录的唯一业务标识，规则一旦投产请谨慎修改，否则历史数据难以对齐。";
            // 
            // lblGroupCode
            // 
            this.lblGroupCode.AutoSize = true;
            this.lblGroupCode.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupCode, 2);
            this.lblGroupCode.Name = "lblGroupCode";
            this.lblGroupCode.TabIndex = 2;
            this.lblGroupCode.Text = "编码规则";
            // 
            // lblFilmEnabled
            // 
            this.lblFilmEnabled.AutoSize = true;
            this.lblFilmEnabled.Name = "lblFilmEnabled";
            this.lblFilmEnabled.TabIndex = 3;
            this.lblFilmEnabled.Text = "启用膜号校验";
            // 
            // chkFilmEnabled
            // 
            this.chkFilmEnabled.AutoSize = true;
            this.chkFilmEnabled.Location = new System.Drawing.Point(220, 111);
            this.chkFilmEnabled.Name = "chkFilmEnabled";
            this.chkFilmEnabled.Size = new System.Drawing.Size(76, 24);
            this.chkFilmEnabled.TabIndex = 4;
            this.chkFilmEnabled.Text = "启用";
            // 
            // lblFilmPrefix
            // 
            this.lblFilmPrefix.AutoSize = true;
            this.lblFilmPrefix.Name = "lblFilmPrefix";
            this.lblFilmPrefix.TabIndex = 5;
            this.lblFilmPrefix.Text = "前缀";
            // 
            // txtFilmPrefix
            // 
            this.txtFilmPrefix.Location = new System.Drawing.Point(220, 141);
            this.txtFilmPrefix.Name = "txtFilmPrefix";
            this.txtFilmPrefix.Size = new System.Drawing.Size(100, 33);
            this.txtFilmPrefix.TabIndex = 6;
            // 
            // lblFilmRule
            // 
            this.lblFilmRule.AutoSize = true;
            this.lblFilmRule.Name = "lblFilmRule";
            this.lblFilmRule.TabIndex = 7;
            this.lblFilmRule.Text = "编码规则";
            // 
            // txtFilmRule
            // 
            this.txtFilmRule.Location = new System.Drawing.Point(220, 173);
            this.txtFilmRule.Name = "txtFilmRule";
            this.txtFilmRule.Size = new System.Drawing.Size(320, 33);
            this.txtFilmRule.TabIndex = 8;
            // 
            // lblFilmSerialDigits
            // 
            this.lblFilmSerialDigits.AutoSize = true;
            this.lblFilmSerialDigits.Name = "lblFilmSerialDigits";
            this.lblFilmSerialDigits.TabIndex = 9;
            this.lblFilmSerialDigits.Text = "流水号位数";
            // 
            // numFilmSerialDigits
            // 
            this.numFilmSerialDigits.Location = new System.Drawing.Point(220, 205);
            this.numFilmSerialDigits.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numFilmSerialDigits.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFilmSerialDigits.Name = "numFilmSerialDigits";
            this.numFilmSerialDigits.Size = new System.Drawing.Size(100, 33);
            this.numFilmSerialDigits.TabIndex = 10;
            this.numFilmSerialDigits.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblFilmStartSerial
            // 
            this.lblFilmStartSerial.AutoSize = true;
            this.lblFilmStartSerial.Name = "lblFilmStartSerial";
            this.lblFilmStartSerial.TabIndex = 11;
            this.lblFilmStartSerial.Text = "起始流水号";
            // 
            // numFilmStartSerial
            // 
            this.numFilmStartSerial.Location = new System.Drawing.Point(220, 237);
            this.numFilmStartSerial.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numFilmStartSerial.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFilmStartSerial.Name = "numFilmStartSerial";
            this.numFilmStartSerial.Size = new System.Drawing.Size(110, 33);
            this.numFilmStartSerial.TabIndex = 12;
            this.numFilmStartSerial.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblFilmDailyReset
            // 
            this.lblFilmDailyReset.AutoSize = true;
            this.lblFilmDailyReset.Name = "lblFilmDailyReset";
            this.lblFilmDailyReset.TabIndex = 13;
            this.lblFilmDailyReset.Text = "每日重置流水号";
            // 
            // chkFilmDailyReset
            // 
            this.chkFilmDailyReset.AutoSize = true;
            this.chkFilmDailyReset.Location = new System.Drawing.Point(220, 271);
            this.chkFilmDailyReset.Name = "chkFilmDailyReset";
            this.chkFilmDailyReset.Size = new System.Drawing.Size(76, 24);
            this.chkFilmDailyReset.TabIndex = 14;
            this.chkFilmDailyReset.Text = "启用";
            // 
            // lblFilmExample
            // 
            this.lblFilmExample.AutoSize = true;
            this.lblFilmExample.Name = "lblFilmExample";
            this.lblFilmExample.TabIndex = 15;
            this.lblFilmExample.Text = "示例";
            // 
            // txtFilmExample
            // 
            this.txtFilmExample.Location = new System.Drawing.Point(220, 301);
            this.txtFilmExample.Name = "txtFilmExample";
            this.txtFilmExample.Size = new System.Drawing.Size(240, 33);
            this.txtFilmExample.TabIndex = 16;
            // 
            // lblGroupScan
            // 
            this.lblGroupScan.AutoSize = true;
            this.lblGroupScan.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupScan, 2);
            this.lblGroupScan.Name = "lblGroupScan";
            this.lblGroupScan.TabIndex = 17;
            this.lblGroupScan.Text = "扫码";
            // 
            // lblFilmSource
            // 
            this.lblFilmSource.AutoSize = true;
            this.lblFilmSource.Name = "lblFilmSource";
            this.lblFilmSource.TabIndex = 18;
            this.lblFilmSource.Text = "来源";
            // 
            // cboFilmSource
            // 
            this.cboFilmSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilmSource.Items.AddRange(new object[] {
            "扫码枪",
            "手工输入",
            "MES 下发"});
            this.cboFilmSource.Location = new System.Drawing.Point(220, 371);
            this.cboFilmSource.Name = "cboFilmSource";
            this.cboFilmSource.Size = new System.Drawing.Size(180, 33);
            this.cboFilmSource.TabIndex = 19;
            // 
            // lblScanTimeout
            // 
            this.lblScanTimeout.AutoSize = true;
            this.lblScanTimeout.Name = "lblScanTimeout";
            this.lblScanTimeout.TabIndex = 20;
            this.lblScanTimeout.Text = "扫码超时 (s)";
            // 
            // numScanTimeout
            // 
            this.numScanTimeout.Location = new System.Drawing.Point(220, 403);
            this.numScanTimeout.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numScanTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScanTimeout.Name = "numScanTimeout";
            this.numScanTimeout.Size = new System.Drawing.Size(100, 33);
            this.numScanTimeout.TabIndex = 21;
            this.numScanTimeout.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblAllowManual
            // 
            this.lblAllowManual.AutoSize = true;
            this.lblAllowManual.Name = "lblAllowManual";
            this.lblAllowManual.TabIndex = 22;
            this.lblAllowManual.Text = "允许手工输入";
            // 
            // chkAllowManual
            // 
            this.chkAllowManual.AutoSize = true;
            this.chkAllowManual.Location = new System.Drawing.Point(220, 437);
            this.chkAllowManual.Name = "chkAllowManual";
            this.chkAllowManual.Size = new System.Drawing.Size(76, 24);
            this.chkAllowManual.TabIndex = 23;
            this.chkAllowManual.Text = "启用";
            // 
            // lblManualCheck
            // 
            this.lblManualCheck.AutoSize = true;
            this.lblManualCheck.Name = "lblManualCheck";
            this.lblManualCheck.TabIndex = 24;
            this.lblManualCheck.Text = "手工输入校验";
            // 
            // cboManualCheck
            // 
            this.cboManualCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManualCheck.Items.AddRange(new object[] {
            "长度+前缀",
            "仅长度",
            "不校验"});
            this.cboManualCheck.Location = new System.Drawing.Point(220, 467);
            this.cboManualCheck.Name = "cboManualCheck";
            this.cboManualCheck.Size = new System.Drawing.Size(180, 33);
            this.cboManualCheck.TabIndex = 25;
            // 
            // lblDuplicateHandle
            // 
            this.lblDuplicateHandle.AutoSize = true;
            this.lblDuplicateHandle.Name = "lblDuplicateHandle";
            this.lblDuplicateHandle.TabIndex = 26;
            this.lblDuplicateHandle.Text = "重复膜号处理";
            // 
            // cboDuplicateHandle
            // 
            this.cboDuplicateHandle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDuplicateHandle.Items.AddRange(new object[] {
            "提示并拒绝",
            "提示后覆盖",
            "允许重复"});
            this.cboDuplicateHandle.Location = new System.Drawing.Point(220, 499);
            this.cboDuplicateHandle.Name = "cboDuplicateHandle";
            this.cboDuplicateHandle.Size = new System.Drawing.Size(180, 33);
            this.cboDuplicateHandle.TabIndex = 27;
            // 
            // lblNoScanHandle
            // 
            this.lblNoScanHandle.AutoSize = true;
            this.lblNoScanHandle.Name = "lblNoScanHandle";
            this.lblNoScanHandle.TabIndex = 28;
            this.lblNoScanHandle.Text = "未扫码处理";
            // 
            // cboNoScanHandle
            // 
            this.cboNoScanHandle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNoScanHandle.Items.AddRange(new object[] {
            "阻塞启动",
            "报警后放行",
            "自动生成膜号"});
            this.cboNoScanHandle.Location = new System.Drawing.Point(220, 531);
            this.cboNoScanHandle.Name = "cboNoScanHandle";
            this.cboNoScanHandle.Size = new System.Drawing.Size(180, 33);
            this.cboNoScanHandle.TabIndex = 29;
            // 
            // lblGroupLength
            // 
            this.lblGroupLength.AutoSize = true;
            this.lblGroupLength.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupLength, 2);
            this.lblGroupLength.Name = "lblGroupLength";
            this.lblGroupLength.TabIndex = 30;
            this.lblGroupLength.Text = "长度限制";
            // 
            // lblMinLength
            // 
            this.lblMinLength.AutoSize = true;
            this.lblMinLength.Name = "lblMinLength";
            this.lblMinLength.TabIndex = 31;
            this.lblMinLength.Text = "最小长度";
            // 
            // numMinLength
            // 
            this.numMinLength.Location = new System.Drawing.Point(220, 601);
            this.numMinLength.Maximum = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.numMinLength.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMinLength.Name = "numMinLength";
            this.numMinLength.Size = new System.Drawing.Size(100, 33);
            this.numMinLength.TabIndex = 32;
            this.numMinLength.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // lblMaxLength
            // 
            this.lblMaxLength.AutoSize = true;
            this.lblMaxLength.Name = "lblMaxLength";
            this.lblMaxLength.TabIndex = 33;
            this.lblMaxLength.Text = "最大长度";
            // 
            // numMaxLength
            // 
            this.numMaxLength.Location = new System.Drawing.Point(220, 633);
            this.numMaxLength.Maximum = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.numMaxLength.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMaxLength.Name = "numMaxLength";
            this.numMaxLength.Size = new System.Drawing.Size(100, 33);
            this.numMaxLength.TabIndex = 34;
            this.numMaxLength.Value = new decimal(new int[] {
            32,
            0,
            0,
            0});
            // 
            // lblGroupSpec
            // 
            this.lblGroupSpec.AutoSize = true;
            this.lblGroupSpec.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupSpec, 2);
            this.lblGroupSpec.Name = "lblGroupSpec";
            this.lblGroupSpec.TabIndex = 35;
            this.lblGroupSpec.Text = "规格范围";
            // 
            // lblFilmWidthMin
            // 
            this.lblFilmWidthMin.AutoSize = true;
            this.lblFilmWidthMin.Name = "lblFilmWidthMin";
            this.lblFilmWidthMin.TabIndex = 36;
            this.lblFilmWidthMin.Text = "膜宽最小 (mm)";
            // 
            // numFilmWidthMin
            // 
            this.numFilmWidthMin.DecimalPlaces = 1;
            this.numFilmWidthMin.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numFilmWidthMin.Location = new System.Drawing.Point(220, 703);
            this.numFilmWidthMin.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numFilmWidthMin.Name = "numFilmWidthMin";
            this.numFilmWidthMin.Size = new System.Drawing.Size(120, 33);
            this.numFilmWidthMin.TabIndex = 37;
            this.numFilmWidthMin.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // lblFilmWidthMax
            // 
            this.lblFilmWidthMax.AutoSize = true;
            this.lblFilmWidthMax.Name = "lblFilmWidthMax";
            this.lblFilmWidthMax.TabIndex = 38;
            this.lblFilmWidthMax.Text = "膜宽最大 (mm)";
            // 
            // numFilmWidthMax
            // 
            this.numFilmWidthMax.DecimalPlaces = 1;
            this.numFilmWidthMax.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numFilmWidthMax.Location = new System.Drawing.Point(220, 735);
            this.numFilmWidthMax.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numFilmWidthMax.Name = "numFilmWidthMax";
            this.numFilmWidthMax.Size = new System.Drawing.Size(120, 33);
            this.numFilmWidthMax.TabIndex = 39;
            this.numFilmWidthMax.Value = new decimal(new int[] {
            2600,
            0,
            0,
            0});
            // 
            // lblFilmThickMin
            // 
            this.lblFilmThickMin.AutoSize = true;
            this.lblFilmThickMin.Name = "lblFilmThickMin";
            this.lblFilmThickMin.TabIndex = 40;
            this.lblFilmThickMin.Text = "膜厚最小 (mm)";
            // 
            // numFilmThickMin
            // 
            this.numFilmThickMin.DecimalPlaces = 2;
            this.numFilmThickMin.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numFilmThickMin.Location = new System.Drawing.Point(220, 767);
            this.numFilmThickMin.Name = "numFilmThickMin";
            this.numFilmThickMin.Size = new System.Drawing.Size(120, 33);
            this.numFilmThickMin.TabIndex = 41;
            this.numFilmThickMin.Value = new decimal(new int[] {
            50,
            0,
            0,
            131072});
            // 
            // lblFilmThickMax
            // 
            this.lblFilmThickMax.AutoSize = true;
            this.lblFilmThickMax.Name = "lblFilmThickMax";
            this.lblFilmThickMax.TabIndex = 42;
            this.lblFilmThickMax.Text = "膜厚最大 (mm)";
            // 
            // numFilmThickMax
            // 
            this.numFilmThickMax.DecimalPlaces = 2;
            this.numFilmThickMax.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numFilmThickMax.Location = new System.Drawing.Point(220, 799);
            this.numFilmThickMax.Name = "numFilmThickMax";
            this.numFilmThickMax.Size = new System.Drawing.Size(120, 33);
            this.numFilmThickMax.TabIndex = 43;
            this.numFilmThickMax.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // lblGroupPrint
            // 
            this.lblGroupPrint.AutoSize = true;
            this.lblGroupPrint.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupPrint, 2);
            this.lblGroupPrint.Name = "lblGroupPrint";
            this.lblGroupPrint.TabIndex = 44;
            this.lblGroupPrint.Text = "打印";
            // 
            // lblPrintEnabled
            // 
            this.lblPrintEnabled.AutoSize = true;
            this.lblPrintEnabled.Name = "lblPrintEnabled";
            this.lblPrintEnabled.TabIndex = 45;
            this.lblPrintEnabled.Text = "启用打印";
            // 
            // chkPrintEnabled
            // 
            this.chkPrintEnabled.AutoSize = true;
            this.chkPrintEnabled.Location = new System.Drawing.Point(220, 871);
            this.chkPrintEnabled.Name = "chkPrintEnabled";
            this.chkPrintEnabled.Size = new System.Drawing.Size(76, 24);
            this.chkPrintEnabled.TabIndex = 46;
            this.chkPrintEnabled.Text = "启用";
            // 
            // lblPrinter
            // 
            this.lblPrinter.AutoSize = true;
            this.lblPrinter.Name = "lblPrinter";
            this.lblPrinter.TabIndex = 47;
            this.lblPrinter.Text = "打印机";
            // 
            // txtPrinter
            // 
            this.txtPrinter.Location = new System.Drawing.Point(220, 901);
            this.txtPrinter.Name = "txtPrinter";
            this.txtPrinter.Size = new System.Drawing.Size(220, 33);
            this.txtPrinter.TabIndex = 48;
            // 
            // lblPrintCopies
            // 
            this.lblPrintCopies.AutoSize = true;
            this.lblPrintCopies.Name = "lblPrintCopies";
            this.lblPrintCopies.TabIndex = 49;
            this.lblPrintCopies.Text = "份数";
            // 
            // numPrintCopies
            // 
            this.numPrintCopies.Location = new System.Drawing.Point(220, 933);
            this.numPrintCopies.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPrintCopies.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPrintCopies.Name = "numPrintCopies";
            this.numPrintCopies.Size = new System.Drawing.Size(100, 33);
            this.numPrintCopies.TabIndex = 50;
            this.numPrintCopies.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FilmNumberSettingsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "FilmNumberSettingsUC";
            this.Size = new System.Drawing.Size(1048, 800);
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmSerialDigits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmStartSerial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmWidthMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmWidthMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmThickMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilmThickMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrintCopies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupCode;
        private System.Windows.Forms.Label lblFilmEnabled;
        private System.Windows.Forms.CheckBox chkFilmEnabled;
        private System.Windows.Forms.Label lblFilmPrefix;
        private System.Windows.Forms.TextBox txtFilmPrefix;
        private System.Windows.Forms.Label lblFilmRule;
        private System.Windows.Forms.TextBox txtFilmRule;
        private System.Windows.Forms.Label lblFilmSerialDigits;
        private System.Windows.Forms.NumericUpDown numFilmSerialDigits;
        private System.Windows.Forms.Label lblFilmStartSerial;
        private System.Windows.Forms.NumericUpDown numFilmStartSerial;
        private System.Windows.Forms.Label lblFilmDailyReset;
        private System.Windows.Forms.CheckBox chkFilmDailyReset;
        private System.Windows.Forms.Label lblFilmExample;
        private System.Windows.Forms.TextBox txtFilmExample;
        private System.Windows.Forms.Label lblGroupScan;
        private System.Windows.Forms.Label lblFilmSource;
        private System.Windows.Forms.ComboBox cboFilmSource;
        private System.Windows.Forms.Label lblScanTimeout;
        private System.Windows.Forms.NumericUpDown numScanTimeout;
        private System.Windows.Forms.Label lblAllowManual;
        private System.Windows.Forms.CheckBox chkAllowManual;
        private System.Windows.Forms.Label lblManualCheck;
        private System.Windows.Forms.ComboBox cboManualCheck;
        private System.Windows.Forms.Label lblDuplicateHandle;
        private System.Windows.Forms.ComboBox cboDuplicateHandle;
        private System.Windows.Forms.Label lblNoScanHandle;
        private System.Windows.Forms.ComboBox cboNoScanHandle;
        private System.Windows.Forms.Label lblGroupLength;
        private System.Windows.Forms.Label lblMinLength;
        private System.Windows.Forms.NumericUpDown numMinLength;
        private System.Windows.Forms.Label lblMaxLength;
        private System.Windows.Forms.NumericUpDown numMaxLength;
        private System.Windows.Forms.Label lblGroupSpec;
        private System.Windows.Forms.Label lblFilmWidthMin;
        private System.Windows.Forms.NumericUpDown numFilmWidthMin;
        private System.Windows.Forms.Label lblFilmWidthMax;
        private System.Windows.Forms.NumericUpDown numFilmWidthMax;
        private System.Windows.Forms.Label lblFilmThickMin;
        private System.Windows.Forms.NumericUpDown numFilmThickMin;
        private System.Windows.Forms.Label lblFilmThickMax;
        private System.Windows.Forms.NumericUpDown numFilmThickMax;
        private System.Windows.Forms.Label lblGroupPrint;
        private System.Windows.Forms.Label lblPrintEnabled;
        private System.Windows.Forms.CheckBox chkPrintEnabled;
        private System.Windows.Forms.Label lblPrinter;
        private System.Windows.Forms.TextBox txtPrinter;
        private System.Windows.Forms.Label lblPrintCopies;
        private System.Windows.Forms.NumericUpDown numPrintCopies;
    }
}
