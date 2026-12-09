namespace WindowsFormsApp1.SettingPages
{
    partial class CloudAIJudgmentUC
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
            this.lblGroupService = new System.Windows.Forms.Label();
            this.lblEnabled = new System.Windows.Forms.Label();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.lblServiceUrl = new System.Windows.Forms.Label();
            this.txtServiceUrl = new System.Windows.Forms.TextBox();
            this.lblAppKey = new System.Windows.Forms.Label();
            this.txtAppKey = new System.Windows.Forms.TextBox();
            this.lblAppSecret = new System.Windows.Forms.Label();
            this.txtAppSecret = new System.Windows.Forms.TextBox();
            this.lblModelName = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.lblModelVersion = new System.Windows.Forms.Label();
            this.txtModelVersion = new System.Windows.Forms.TextBox();
            this.lblGroupThreshold = new System.Windows.Forms.Label();
            this.lblPassScore = new System.Windows.Forms.Label();
            this.numPassScore = new System.Windows.Forms.NumericUpDown();
            this.lblWarnScore = new System.Windows.Forms.Label();
            this.numWarnScore = new System.Windows.Forms.NumericUpDown();
            this.lblPorositySens = new System.Windows.Forms.Label();
            this.numPorositySens = new System.Windows.Forms.NumericUpDown();
            this.lblUndercutSens = new System.Windows.Forms.Label();
            this.numUndercutSens = new System.Windows.Forms.NumericUpDown();
            this.lblDiscontSens = new System.Windows.Forms.Label();
            this.numDiscontSens = new System.Windows.Forms.NumericUpDown();
            this.lblGroupCapture = new System.Windows.Forms.Label();
            this.lblImageCount = new System.Windows.Forms.Label();
            this.numImageCount = new System.Windows.Forms.NumericUpDown();
            this.lblResolution = new System.Windows.Forms.Label();
            this.cboResolution = new System.Windows.Forms.ComboBox();
            this.lblUploadCurve = new System.Windows.Forms.Label();
            this.chkUploadCurve = new System.Windows.Forms.CheckBox();
            this.lblUploadRecord = new System.Windows.Forms.Label();
            this.chkUploadRecord = new System.Windows.Forms.CheckBox();
            this.lblSamplePoints = new System.Windows.Forms.Label();
            this.numSamplePoints = new System.Windows.Forms.NumericUpDown();
            this.lblCompressQuality = new System.Windows.Forms.Label();
            this.numCompressQuality = new System.Windows.Forms.NumericUpDown();
            this.lblGroupStrategy = new System.Windows.Forms.Label();
            this.lblStrategy = new System.Windows.Forms.Label();
            this.cboStrategy = new System.Windows.Forms.ComboBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblRetry = new System.Windows.Forms.Label();
            this.numRetry = new System.Windows.Forms.NumericUpDown();
            this.lblFallbackModel = new System.Windows.Forms.Label();
            this.txtFallbackModel = new System.Windows.Forms.TextBox();
            this.lblGroupResult = new System.Windows.Forms.Label();
            this.lblWriteBack = new System.Windows.Forms.Label();
            this.chkWriteBack = new System.Windows.Forms.CheckBox();
            this.lblNgAlarm = new System.Windows.Forms.Label();
            this.chkNgAlarm = new System.Windows.Forms.CheckBox();
            this.lblNgStopLine = new System.Windows.Forms.Label();
            this.chkNgStopLine = new System.Windows.Forms.CheckBox();
            this.lblManualReview = new System.Windows.Forms.Label();
            this.chkManualReview = new System.Windows.Forms.CheckBox();
            this.lblReviewTimeout = new System.Windows.Forms.Label();
            this.numReviewTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblGroupStat = new System.Windows.Forms.Label();
            this.lblSyncPeriod = new System.Windows.Forms.Label();
            this.numSyncPeriod = new System.Windows.Forms.NumericUpDown();
            this.lblRetainDays = new System.Windows.Forms.Label();
            this.numRetainDays = new System.Windows.Forms.NumericUpDown();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPassScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWarnScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPorositySens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUndercutSens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscontSens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImageCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSamplePoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCompressQuality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReviewTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSyncPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetainDays)).BeginInit();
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
            this.tableLayout.Controls.Add(this.lblGroupService, 0, 2);
            this.tableLayout.Controls.Add(this.lblEnabled, 0, 3);
            this.tableLayout.Controls.Add(this.chkEnabled, 1, 3);
            this.tableLayout.Controls.Add(this.lblServiceUrl, 0, 4);
            this.tableLayout.Controls.Add(this.txtServiceUrl, 1, 4);
            this.tableLayout.Controls.Add(this.lblAppKey, 0, 5);
            this.tableLayout.Controls.Add(this.txtAppKey, 1, 5);
            this.tableLayout.Controls.Add(this.lblAppSecret, 0, 6);
            this.tableLayout.Controls.Add(this.txtAppSecret, 1, 6);
            this.tableLayout.Controls.Add(this.lblModelName, 0, 7);
            this.tableLayout.Controls.Add(this.txtModelName, 1, 7);
            this.tableLayout.Controls.Add(this.lblModelVersion, 0, 8);
            this.tableLayout.Controls.Add(this.txtModelVersion, 1, 8);
            this.tableLayout.Controls.Add(this.lblGroupThreshold, 0, 9);
            this.tableLayout.Controls.Add(this.lblPassScore, 0, 10);
            this.tableLayout.Controls.Add(this.numPassScore, 1, 10);
            this.tableLayout.Controls.Add(this.lblWarnScore, 0, 11);
            this.tableLayout.Controls.Add(this.numWarnScore, 1, 11);
            this.tableLayout.Controls.Add(this.lblPorositySens, 0, 12);
            this.tableLayout.Controls.Add(this.numPorositySens, 1, 12);
            this.tableLayout.Controls.Add(this.lblUndercutSens, 0, 13);
            this.tableLayout.Controls.Add(this.numUndercutSens, 1, 13);
            this.tableLayout.Controls.Add(this.lblDiscontSens, 0, 14);
            this.tableLayout.Controls.Add(this.numDiscontSens, 1, 14);
            this.tableLayout.Controls.Add(this.lblGroupCapture, 0, 15);
            this.tableLayout.Controls.Add(this.lblImageCount, 0, 16);
            this.tableLayout.Controls.Add(this.numImageCount, 1, 16);
            this.tableLayout.Controls.Add(this.lblResolution, 0, 17);
            this.tableLayout.Controls.Add(this.cboResolution, 1, 17);
            this.tableLayout.Controls.Add(this.lblUploadCurve, 0, 18);
            this.tableLayout.Controls.Add(this.chkUploadCurve, 1, 18);
            this.tableLayout.Controls.Add(this.lblUploadRecord, 0, 19);
            this.tableLayout.Controls.Add(this.chkUploadRecord, 1, 19);
            this.tableLayout.Controls.Add(this.lblSamplePoints, 0, 20);
            this.tableLayout.Controls.Add(this.numSamplePoints, 1, 20);
            this.tableLayout.Controls.Add(this.lblCompressQuality, 0, 21);
            this.tableLayout.Controls.Add(this.numCompressQuality, 1, 21);
            this.tableLayout.Controls.Add(this.lblGroupStrategy, 0, 22);
            this.tableLayout.Controls.Add(this.lblStrategy, 0, 23);
            this.tableLayout.Controls.Add(this.cboStrategy, 1, 23);
            this.tableLayout.Controls.Add(this.lblTimeout, 0, 24);
            this.tableLayout.Controls.Add(this.numTimeout, 1, 24);
            this.tableLayout.Controls.Add(this.lblRetry, 0, 25);
            this.tableLayout.Controls.Add(this.numRetry, 1, 25);
            this.tableLayout.Controls.Add(this.lblFallbackModel, 0, 26);
            this.tableLayout.Controls.Add(this.txtFallbackModel, 1, 26);
            this.tableLayout.Controls.Add(this.lblGroupResult, 0, 27);
            this.tableLayout.Controls.Add(this.lblWriteBack, 0, 28);
            this.tableLayout.Controls.Add(this.chkWriteBack, 1, 28);
            this.tableLayout.Controls.Add(this.lblNgAlarm, 0, 29);
            this.tableLayout.Controls.Add(this.chkNgAlarm, 1, 29);
            this.tableLayout.Controls.Add(this.lblNgStopLine, 0, 30);
            this.tableLayout.Controls.Add(this.chkNgStopLine, 1, 30);
            this.tableLayout.Controls.Add(this.lblManualReview, 0, 31);
            this.tableLayout.Controls.Add(this.chkManualReview, 1, 31);
            this.tableLayout.Controls.Add(this.lblReviewTimeout, 0, 32);
            this.tableLayout.Controls.Add(this.numReviewTimeout, 1, 32);
            this.tableLayout.Controls.Add(this.lblGroupStat, 0, 33);
            this.tableLayout.Controls.Add(this.lblSyncPeriod, 0, 34);
            this.tableLayout.Controls.Add(this.numSyncPeriod, 1, 34);
            this.tableLayout.Controls.Add(this.lblRetainDays, 0, 35);
            this.tableLayout.Controls.Add(this.numRetainDays, 1, 35);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Location = new System.Drawing.Point(0, 0);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 36;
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
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayout.Size = new System.Drawing.Size(1048, 1192);
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "云智判";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "阈值越高越严格；云服务不可用时自动落到本地兜底模型，避免整线停等。";
            // 
            // lblGroupService
            // 
            this.lblGroupService.AutoSize = true;
            this.lblGroupService.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupService, 2);
            this.lblGroupService.Name = "lblGroupService";
            this.lblGroupService.TabIndex = 2;
            this.lblGroupService.Text = "云服务";
            // 
            // lblEnabled
            // 
            this.lblEnabled.AutoSize = true;
            this.lblEnabled.Name = "lblEnabled";
            this.lblEnabled.TabIndex = 3;
            this.lblEnabled.Text = "启用云智判";
            // 
            // chkEnabled
            // 
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Location = new System.Drawing.Point(220, 111);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(76, 24);
            this.chkEnabled.TabIndex = 4;
            this.chkEnabled.Text = "启用";
            // 
            // lblServiceUrl
            // 
            this.lblServiceUrl.AutoSize = true;
            this.lblServiceUrl.Name = "lblServiceUrl";
            this.lblServiceUrl.TabIndex = 5;
            this.lblServiceUrl.Text = "服务地址";
            // 
            // txtServiceUrl
            // 
            this.txtServiceUrl.Location = new System.Drawing.Point(220, 141);
            this.txtServiceUrl.Name = "txtServiceUrl";
            this.txtServiceUrl.Size = new System.Drawing.Size(420, 33);
            this.txtServiceUrl.TabIndex = 6;
            // 
            // lblAppKey
            // 
            this.lblAppKey.AutoSize = true;
            this.lblAppKey.Name = "lblAppKey";
            this.lblAppKey.TabIndex = 7;
            this.lblAppKey.Text = "AppKey";
            // 
            // txtAppKey
            // 
            this.txtAppKey.Location = new System.Drawing.Point(220, 173);
            this.txtAppKey.Name = "txtAppKey";
            this.txtAppKey.Size = new System.Drawing.Size(260, 33);
            this.txtAppKey.TabIndex = 8;
            // 
            // lblAppSecret
            // 
            this.lblAppSecret.AutoSize = true;
            this.lblAppSecret.Name = "lblAppSecret";
            this.lblAppSecret.TabIndex = 9;
            this.lblAppSecret.Text = "AppSecret";
            // 
            // txtAppSecret
            // 
            this.txtAppSecret.Location = new System.Drawing.Point(220, 205);
            this.txtAppSecret.Name = "txtAppSecret";
            this.txtAppSecret.Size = new System.Drawing.Size(260, 33);
            this.txtAppSecret.TabIndex = 10;
            this.txtAppSecret.UseSystemPasswordChar = true;
            // 
            // lblModelName
            // 
            this.lblModelName.AutoSize = true;
            this.lblModelName.Name = "lblModelName";
            this.lblModelName.TabIndex = 11;
            this.lblModelName.Text = "模型名称";
            // 
            // txtModelName
            // 
            this.txtModelName.Location = new System.Drawing.Point(220, 237);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(260, 33);
            this.txtModelName.TabIndex = 12;
            // 
            // lblModelVersion
            // 
            this.lblModelVersion.AutoSize = true;
            this.lblModelVersion.Name = "lblModelVersion";
            this.lblModelVersion.TabIndex = 13;
            this.lblModelVersion.Text = "模型版本";
            // 
            // txtModelVersion
            // 
            this.txtModelVersion.Location = new System.Drawing.Point(220, 269);
            this.txtModelVersion.Name = "txtModelVersion";
            this.txtModelVersion.Size = new System.Drawing.Size(160, 33);
            this.txtModelVersion.TabIndex = 14;
            // 
            // lblGroupThreshold
            // 
            this.lblGroupThreshold.AutoSize = true;
            this.lblGroupThreshold.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupThreshold, 2);
            this.lblGroupThreshold.Name = "lblGroupThreshold";
            this.lblGroupThreshold.TabIndex = 15;
            this.lblGroupThreshold.Text = "判定阈值";
            // 
            // lblPassScore
            // 
            this.lblPassScore.AutoSize = true;
            this.lblPassScore.Name = "lblPassScore";
            this.lblPassScore.TabIndex = 16;
            this.lblPassScore.Text = "合格分 (0~1)";
            // 
            // numPassScore
            // 
            this.numPassScore.DecimalPlaces = 2;
            this.numPassScore.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numPassScore.Location = new System.Drawing.Point(220, 339);
            this.numPassScore.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPassScore.Name = "numPassScore";
            this.numPassScore.Size = new System.Drawing.Size(110, 33);
            this.numPassScore.TabIndex = 17;
            this.numPassScore.Value = new decimal(new int[] {
            85,
            0,
            0,
            131072});
            // 
            // lblWarnScore
            // 
            this.lblWarnScore.AutoSize = true;
            this.lblWarnScore.Name = "lblWarnScore";
            this.lblWarnScore.TabIndex = 18;
            this.lblWarnScore.Text = "预警分 (0~1)";
            // 
            // numWarnScore
            // 
            this.numWarnScore.DecimalPlaces = 2;
            this.numWarnScore.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numWarnScore.Location = new System.Drawing.Point(220, 371);
            this.numWarnScore.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numWarnScore.Name = "numWarnScore";
            this.numWarnScore.Size = new System.Drawing.Size(110, 33);
            this.numWarnScore.TabIndex = 19;
            this.numWarnScore.Value = new decimal(new int[] {
            60,
            0,
            0,
            131072});
            // 
            // lblPorositySens
            // 
            this.lblPorositySens.AutoSize = true;
            this.lblPorositySens.Name = "lblPorositySens";
            this.lblPorositySens.TabIndex = 20;
            this.lblPorositySens.Text = "气孔敏感度";
            // 
            // numPorositySens
            // 
            this.numPorositySens.DecimalPlaces = 2;
            this.numPorositySens.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numPorositySens.Location = new System.Drawing.Point(220, 403);
            this.numPorositySens.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPorositySens.Name = "numPorositySens";
            this.numPorositySens.Size = new System.Drawing.Size(110, 33);
            this.numPorositySens.TabIndex = 21;
            this.numPorositySens.Value = new decimal(new int[] {
            75,
            0,
            0,
            131072});
            // 
            // lblUndercutSens
            // 
            this.lblUndercutSens.AutoSize = true;
            this.lblUndercutSens.Name = "lblUndercutSens";
            this.lblUndercutSens.TabIndex = 22;
            this.lblUndercutSens.Text = "咬边敏感度";
            // 
            // numUndercutSens
            // 
            this.numUndercutSens.DecimalPlaces = 2;
            this.numUndercutSens.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numUndercutSens.Location = new System.Drawing.Point(220, 435);
            this.numUndercutSens.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUndercutSens.Name = "numUndercutSens";
            this.numUndercutSens.Size = new System.Drawing.Size(110, 33);
            this.numUndercutSens.TabIndex = 23;
            this.numUndercutSens.Value = new decimal(new int[] {
            80,
            0,
            0,
            131072});
            // 
            // lblDiscontSens
            // 
            this.lblDiscontSens.AutoSize = true;
            this.lblDiscontSens.Name = "lblDiscontSens";
            this.lblDiscontSens.TabIndex = 24;
            this.lblDiscontSens.Text = "焊缝不连续敏感度";
            // 
            // numDiscontSens
            // 
            this.numDiscontSens.DecimalPlaces = 2;
            this.numDiscontSens.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numDiscontSens.Location = new System.Drawing.Point(220, 467);
            this.numDiscontSens.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDiscontSens.Name = "numDiscontSens";
            this.numDiscontSens.Size = new System.Drawing.Size(110, 33);
            this.numDiscontSens.TabIndex = 25;
            this.numDiscontSens.Value = new decimal(new int[] {
            70,
            0,
            0,
            131072});
            // 
            // lblGroupCapture
            // 
            this.lblGroupCapture.AutoSize = true;
            this.lblGroupCapture.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupCapture, 2);
            this.lblGroupCapture.Name = "lblGroupCapture";
            this.lblGroupCapture.TabIndex = 26;
            this.lblGroupCapture.Text = "采集配置";
            // 
            // lblImageCount
            // 
            this.lblImageCount.AutoSize = true;
            this.lblImageCount.Name = "lblImageCount";
            this.lblImageCount.TabIndex = 27;
            this.lblImageCount.Text = "每组图像张数";
            // 
            // numImageCount
            // 
            this.numImageCount.Location = new System.Drawing.Point(220, 537);
            this.numImageCount.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.numImageCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numImageCount.Name = "numImageCount";
            this.numImageCount.Size = new System.Drawing.Size(110, 33);
            this.numImageCount.TabIndex = 28;
            this.numImageCount.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lblResolution
            // 
            this.lblResolution.AutoSize = true;
            this.lblResolution.Name = "lblResolution";
            this.lblResolution.TabIndex = 29;
            this.lblResolution.Text = "图像分辨率";
            // 
            // cboResolution
            // 
            this.cboResolution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResolution.Items.AddRange(new object[] {
            "1280x720",
            "1920x1080",
            "2592x1944"});
            this.cboResolution.Location = new System.Drawing.Point(220, 569);
            this.cboResolution.Name = "cboResolution";
            this.cboResolution.Size = new System.Drawing.Size(180, 33);
            this.cboResolution.TabIndex = 30;
            // 
            // lblUploadCurve
            // 
            this.lblUploadCurve.AutoSize = true;
            this.lblUploadCurve.Name = "lblUploadCurve";
            this.lblUploadCurve.TabIndex = 31;
            this.lblUploadCurve.Text = "上传工艺曲线";
            // 
            // chkUploadCurve
            // 
            this.chkUploadCurve.AutoSize = true;
            this.chkUploadCurve.Location = new System.Drawing.Point(220, 603);
            this.chkUploadCurve.Name = "chkUploadCurve";
            this.chkUploadCurve.Size = new System.Drawing.Size(76, 24);
            this.chkUploadCurve.TabIndex = 32;
            this.chkUploadCurve.Text = "启用";
            // 
            // lblUploadRecord
            // 
            this.lblUploadRecord.AutoSize = true;
            this.lblUploadRecord.Name = "lblUploadRecord";
            this.lblUploadRecord.TabIndex = 33;
            this.lblUploadRecord.Text = "上传焊接记录";
            // 
            // chkUploadRecord
            // 
            this.chkUploadRecord.AutoSize = true;
            this.chkUploadRecord.Location = new System.Drawing.Point(220, 635);
            this.chkUploadRecord.Name = "chkUploadRecord";
            this.chkUploadRecord.Size = new System.Drawing.Size(76, 24);
            this.chkUploadRecord.TabIndex = 34;
            this.chkUploadRecord.Text = "启用";
            // 
            // lblSamplePoints
            // 
            this.lblSamplePoints.AutoSize = true;
            this.lblSamplePoints.Name = "lblSamplePoints";
            this.lblSamplePoints.TabIndex = 35;
            this.lblSamplePoints.Text = "采样点数";
            // 
            // numSamplePoints
            // 
            this.numSamplePoints.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numSamplePoints.Location = new System.Drawing.Point(220, 665);
            this.numSamplePoints.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numSamplePoints.Name = "numSamplePoints";
            this.numSamplePoints.Size = new System.Drawing.Size(120, 33);
            this.numSamplePoints.TabIndex = 36;
            this.numSamplePoints.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lblCompressQuality
            // 
            this.lblCompressQuality.AutoSize = true;
            this.lblCompressQuality.Name = "lblCompressQuality";
            this.lblCompressQuality.TabIndex = 37;
            this.lblCompressQuality.Text = "图像压缩质量 (1~100)";
            // 
            // numCompressQuality
            // 
            this.numCompressQuality.Location = new System.Drawing.Point(220, 697);
            this.numCompressQuality.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCompressQuality.Name = "numCompressQuality";
            this.numCompressQuality.Size = new System.Drawing.Size(110, 33);
            this.numCompressQuality.TabIndex = 38;
            this.numCompressQuality.Value = new decimal(new int[] {
            85,
            0,
            0,
            0});
            // 
            // lblGroupStrategy
            // 
            this.lblGroupStrategy.AutoSize = true;
            this.lblGroupStrategy.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupStrategy, 2);
            this.lblGroupStrategy.Name = "lblGroupStrategy";
            this.lblGroupStrategy.TabIndex = 39;
            this.lblGroupStrategy.Text = "判定策略";
            // 
            // lblStrategy
            // 
            this.lblStrategy.AutoSize = true;
            this.lblStrategy.Name = "lblStrategy";
            this.lblStrategy.TabIndex = 40;
            this.lblStrategy.Text = "判定策略";
            // 
            // cboStrategy
            // 
            this.cboStrategy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStrategy.Items.AddRange(new object[] {
            "云优先，超时转本地兜底",
            "仅云端判定",
            "仅本地兜底"});
            this.cboStrategy.Location = new System.Drawing.Point(220, 767);
            this.cboStrategy.Name = "cboStrategy";
            this.cboStrategy.Size = new System.Drawing.Size(280, 33);
            this.cboStrategy.TabIndex = 41;
            // 
            // lblTimeout
            // 
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.TabIndex = 42;
            this.lblTimeout.Text = "超时 (s)";
            // 
            // numTimeout
            // 
            this.numTimeout.Location = new System.Drawing.Point(220, 799);
            this.numTimeout.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(110, 33);
            this.numTimeout.TabIndex = 43;
            this.numTimeout.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblRetry
            // 
            this.lblRetry.AutoSize = true;
            this.lblRetry.Name = "lblRetry";
            this.lblRetry.TabIndex = 44;
            this.lblRetry.Text = "失败重试次数";
            // 
            // numRetry
            // 
            this.numRetry.Location = new System.Drawing.Point(220, 831);
            this.numRetry.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numRetry.Name = "numRetry";
            this.numRetry.Size = new System.Drawing.Size(110, 33);
            this.numRetry.TabIndex = 45;
            this.numRetry.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // lblFallbackModel
            // 
            this.lblFallbackModel.AutoSize = true;
            this.lblFallbackModel.Name = "lblFallbackModel";
            this.lblFallbackModel.TabIndex = 46;
            this.lblFallbackModel.Text = "本地兜底模型";
            // 
            // txtFallbackModel
            // 
            this.txtFallbackModel.Location = new System.Drawing.Point(220, 863);
            this.txtFallbackModel.Name = "txtFallbackModel";
            this.txtFallbackModel.Size = new System.Drawing.Size(260, 33);
            this.txtFallbackModel.TabIndex = 47;
            // 
            // lblGroupResult
            // 
            this.lblGroupResult.AutoSize = true;
            this.lblGroupResult.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupResult, 2);
            this.lblGroupResult.Name = "lblGroupResult";
            this.lblGroupResult.TabIndex = 48;
            this.lblGroupResult.Text = "结果处理";
            // 
            // lblWriteBack
            // 
            this.lblWriteBack.AutoSize = true;
            this.lblWriteBack.Name = "lblWriteBack";
            this.lblWriteBack.TabIndex = 49;
            this.lblWriteBack.Text = "回写焊接记录";
            // 
            // chkWriteBack
            // 
            this.chkWriteBack.AutoSize = true;
            this.chkWriteBack.Location = new System.Drawing.Point(220, 935);
            this.chkWriteBack.Name = "chkWriteBack";
            this.chkWriteBack.Size = new System.Drawing.Size(76, 24);
            this.chkWriteBack.TabIndex = 50;
            this.chkWriteBack.Text = "启用";
            // 
            // lblNgAlarm
            // 
            this.lblNgAlarm.AutoSize = true;
            this.lblNgAlarm.Name = "lblNgAlarm";
            this.lblNgAlarm.TabIndex = 51;
            this.lblNgAlarm.Text = "NG 自动报警";
            // 
            // chkNgAlarm
            // 
            this.chkNgAlarm.AutoSize = true;
            this.chkNgAlarm.Location = new System.Drawing.Point(220, 967);
            this.chkNgAlarm.Name = "chkNgAlarm";
            this.chkNgAlarm.Size = new System.Drawing.Size(76, 24);
            this.chkNgAlarm.TabIndex = 52;
            this.chkNgAlarm.Text = "启用";
            // 
            // lblNgStopLine
            // 
            this.lblNgStopLine.AutoSize = true;
            this.lblNgStopLine.Name = "lblNgStopLine";
            this.lblNgStopLine.TabIndex = 53;
            this.lblNgStopLine.Text = "NG 是否停线";
            // 
            // chkNgStopLine
            // 
            this.chkNgStopLine.AutoSize = true;
            this.chkNgStopLine.Location = new System.Drawing.Point(220, 999);
            this.chkNgStopLine.Name = "chkNgStopLine";
            this.chkNgStopLine.Size = new System.Drawing.Size(76, 24);
            this.chkNgStopLine.TabIndex = 54;
            this.chkNgStopLine.Text = "启用";
            // 
            // lblManualReview
            // 
            this.lblManualReview.AutoSize = true;
            this.lblManualReview.Name = "lblManualReview";
            this.lblManualReview.TabIndex = 55;
            this.lblManualReview.Text = "人工复判";
            // 
            // chkManualReview
            // 
            this.chkManualReview.AutoSize = true;
            this.chkManualReview.Location = new System.Drawing.Point(220, 1031);
            this.chkManualReview.Name = "chkManualReview";
            this.chkManualReview.Size = new System.Drawing.Size(76, 24);
            this.chkManualReview.TabIndex = 56;
            this.chkManualReview.Text = "启用";
            // 
            // lblReviewTimeout
            // 
            this.lblReviewTimeout.AutoSize = true;
            this.lblReviewTimeout.Name = "lblReviewTimeout";
            this.lblReviewTimeout.TabIndex = 57;
            this.lblReviewTimeout.Text = "复判超时 (分钟)";
            // 
            // numReviewTimeout
            // 
            this.numReviewTimeout.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numReviewTimeout.Location = new System.Drawing.Point(220, 1061);
            this.numReviewTimeout.Maximum = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numReviewTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numReviewTimeout.Name = "numReviewTimeout";
            this.numReviewTimeout.Size = new System.Drawing.Size(120, 33);
            this.numReviewTimeout.TabIndex = 58;
            this.numReviewTimeout.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblGroupStat
            // 
            this.lblGroupStat.AutoSize = true;
            this.lblGroupStat.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.tableLayout.SetColumnSpan(this.lblGroupStat, 2);
            this.lblGroupStat.Name = "lblGroupStat";
            this.lblGroupStat.TabIndex = 59;
            this.lblGroupStat.Text = "统计";
            // 
            // lblSyncPeriod
            // 
            this.lblSyncPeriod.AutoSize = true;
            this.lblSyncPeriod.Name = "lblSyncPeriod";
            this.lblSyncPeriod.TabIndex = 60;
            this.lblSyncPeriod.Text = "结果同步周期 (分钟)";
            // 
            // numSyncPeriod
            // 
            this.numSyncPeriod.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numSyncPeriod.Location = new System.Drawing.Point(220, 1131);
            this.numSyncPeriod.Maximum = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numSyncPeriod.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSyncPeriod.Name = "numSyncPeriod";
            this.numSyncPeriod.Size = new System.Drawing.Size(120, 33);
            this.numSyncPeriod.TabIndex = 61;
            this.numSyncPeriod.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblRetainDays
            // 
            this.lblRetainDays.AutoSize = true;
            this.lblRetainDays.Name = "lblRetainDays";
            this.lblRetainDays.TabIndex = 62;
            this.lblRetainDays.Text = "保留天数";
            // 
            // numRetainDays
            // 
            this.numRetainDays.Increment = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numRetainDays.Location = new System.Drawing.Point(220, 1163);
            this.numRetainDays.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.numRetainDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRetainDays.Name = "numRetainDays";
            this.numRetainDays.Size = new System.Drawing.Size(120, 33);
            this.numRetainDays.TabIndex = 63;
            this.numRetainDays.Value = new decimal(new int[] {
            180,
            0,
            0,
            0});
            // 
            // CloudAIJudgmentUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "CloudAIJudgmentUC";
            this.Size = new System.Drawing.Size(1048, 800);
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPassScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWarnScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPorositySens)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUndercutSens)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscontSens)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImageCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSamplePoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCompressQuality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReviewTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSyncPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetainDays)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupService;
        private System.Windows.Forms.Label lblEnabled;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.Label lblServiceUrl;
        private System.Windows.Forms.TextBox txtServiceUrl;
        private System.Windows.Forms.Label lblAppKey;
        private System.Windows.Forms.TextBox txtAppKey;
        private System.Windows.Forms.Label lblAppSecret;
        private System.Windows.Forms.TextBox txtAppSecret;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label lblModelVersion;
        private System.Windows.Forms.TextBox txtModelVersion;
        private System.Windows.Forms.Label lblGroupThreshold;
        private System.Windows.Forms.Label lblPassScore;
        private System.Windows.Forms.NumericUpDown numPassScore;
        private System.Windows.Forms.Label lblWarnScore;
        private System.Windows.Forms.NumericUpDown numWarnScore;
        private System.Windows.Forms.Label lblPorositySens;
        private System.Windows.Forms.NumericUpDown numPorositySens;
        private System.Windows.Forms.Label lblUndercutSens;
        private System.Windows.Forms.NumericUpDown numUndercutSens;
        private System.Windows.Forms.Label lblDiscontSens;
        private System.Windows.Forms.NumericUpDown numDiscontSens;
        private System.Windows.Forms.Label lblGroupCapture;
        private System.Windows.Forms.Label lblImageCount;
        private System.Windows.Forms.NumericUpDown numImageCount;
        private System.Windows.Forms.Label lblResolution;
        private System.Windows.Forms.ComboBox cboResolution;
        private System.Windows.Forms.Label lblUploadCurve;
        private System.Windows.Forms.CheckBox chkUploadCurve;
        private System.Windows.Forms.Label lblUploadRecord;
        private System.Windows.Forms.CheckBox chkUploadRecord;
        private System.Windows.Forms.Label lblSamplePoints;
        private System.Windows.Forms.NumericUpDown numSamplePoints;
        private System.Windows.Forms.Label lblCompressQuality;
        private System.Windows.Forms.NumericUpDown numCompressQuality;
        private System.Windows.Forms.Label lblGroupStrategy;
        private System.Windows.Forms.Label lblStrategy;
        private System.Windows.Forms.ComboBox cboStrategy;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.Label lblRetry;
        private System.Windows.Forms.NumericUpDown numRetry;
        private System.Windows.Forms.Label lblFallbackModel;
        private System.Windows.Forms.TextBox txtFallbackModel;
        private System.Windows.Forms.Label lblGroupResult;
        private System.Windows.Forms.Label lblWriteBack;
        private System.Windows.Forms.CheckBox chkWriteBack;
        private System.Windows.Forms.Label lblNgAlarm;
        private System.Windows.Forms.CheckBox chkNgAlarm;
        private System.Windows.Forms.Label lblNgStopLine;
        private System.Windows.Forms.CheckBox chkNgStopLine;
        private System.Windows.Forms.Label lblManualReview;
        private System.Windows.Forms.CheckBox chkManualReview;
        private System.Windows.Forms.Label lblReviewTimeout;
        private System.Windows.Forms.NumericUpDown numReviewTimeout;
        private System.Windows.Forms.Label lblGroupStat;
        private System.Windows.Forms.Label lblSyncPeriod;
        private System.Windows.Forms.NumericUpDown numSyncPeriod;
        private System.Windows.Forms.Label lblRetainDays;
        private System.Windows.Forms.NumericUpDown numRetainDays;
    }
}
