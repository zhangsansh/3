namespace WindowsFormsApp1.SettingPages
{
    partial class UploadSettingsUC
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
            this.lblGroupInterface = new System.Windows.Forms.Label();
            this.lblUploadEnabled = new System.Windows.Forms.Label();
            this.chkUploadEnabled = new System.Windows.Forms.CheckBox();
            this.lblUploadProtocol = new System.Windows.Forms.Label();
            this.cboUploadProtocol = new System.Windows.Forms.ComboBox();
            this.lblUploadUrl = new System.Windows.Forms.Label();
            this.txtUploadUrl = new System.Windows.Forms.TextBox();
            this.lblUploadMethod = new System.Windows.Forms.Label();
            this.cboUploadMethod = new System.Windows.Forms.ComboBox();
            this.lblUploadTimeout = new System.Windows.Forms.Label();
            this.numUploadTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblUploadRetry = new System.Windows.Forms.Label();
            this.numUploadRetry = new System.Windows.Forms.NumericUpDown();
            this.lblUploadRetryInterval = new System.Windows.Forms.Label();
            this.numUploadRetryInterval = new System.Windows.Forms.NumericUpDown();
            this.lblUploadBatch = new System.Windows.Forms.Label();
            this.numUploadBatch = new System.Windows.Forms.NumericUpDown();
            this.lblUploadTiming = new System.Windows.Forms.Label();
            this.cboUploadTiming = new System.Windows.Forms.ComboBox();
            this.lblGroupContent = new System.Windows.Forms.Label();
            this.lblUpContentWeld = new System.Windows.Forms.Label();
            this.chkUpContentWeld = new System.Windows.Forms.CheckBox();
            this.lblUpContentCurve = new System.Windows.Forms.Label();
            this.chkUpContentCurve = new System.Windows.Forms.CheckBox();
            this.lblUpContentAlarm = new System.Windows.Forms.Label();
            this.chkUpContentAlarm = new System.Windows.Forms.CheckBox();
            this.lblUpContentCloud = new System.Windows.Forms.Label();
            this.chkUpContentCloud = new System.Windows.Forms.CheckBox();
            this.lblUpContentLog = new System.Windows.Forms.Label();
            this.chkUpContentLog = new System.Windows.Forms.CheckBox();
            this.lblCurveSamples = new System.Windows.Forms.Label();
            this.numCurveSamples = new System.Windows.Forms.NumericUpDown();
            this.lblGroupAuth = new System.Windows.Forms.Label();
            this.lblAuthType = new System.Windows.Forms.Label();
            this.cboAuthType = new System.Windows.Forms.ComboBox();
            this.lblAppKey = new System.Windows.Forms.Label();
            this.txtAppKey = new System.Windows.Forms.TextBox();
            this.lblAppSecret = new System.Windows.Forms.Label();
            this.txtAppSecret = new System.Windows.Forms.TextBox();
            this.lblTokenExpire = new System.Windows.Forms.Label();
            this.numTokenExpire = new System.Windows.Forms.NumericUpDown();
            this.lblGroupCache = new System.Windows.Forms.Label();
            this.lblCacheDir = new System.Windows.Forms.Label();
            this.txtCacheDir = new System.Windows.Forms.TextBox();
            this.lblCacheLimit = new System.Windows.Forms.Label();
            this.numCacheLimit = new System.Windows.Forms.NumericUpDown();
            this.lblRetryInterval = new System.Windows.Forms.Label();
            this.numRetryInterval = new System.Windows.Forms.NumericUpDown();
            this.lblRetryConcurrency = new System.Windows.Forms.Label();
            this.numRetryConcurrency = new System.Windows.Forms.NumericUpDown();
            this.lblFailToManual = new System.Windows.Forms.Label();
            this.chkFailToManual = new System.Windows.Forms.CheckBox();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadRetry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadRetryInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadBatch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCurveSamples)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTokenExpire)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCacheLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryConcurrency)).BeginInit();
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
            this.tableLayout.Size = new System.Drawing.Size(1100, 1000);
            this.tableLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "上传设置";
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.SetColumnSpan(this.lblTitle, 2);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "断网期间数据先落本地缓存，恢复后按补传策略回传，建议不要关掉离线补传。";
            this.tableLayout.Controls.Add(this.lblHint, 0, 1);
            this.tableLayout.SetColumnSpan(this.lblHint, 2);
            // 
            // lblGroupInterface
            // 
            this.lblGroupInterface.AutoSize = true;
            this.lblGroupInterface.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupInterface.Name = "lblGroupInterface";
            this.lblGroupInterface.Text = "接口";
            this.tableLayout.Controls.Add(this.lblGroupInterface, 0, 2);
            this.tableLayout.SetColumnSpan(this.lblGroupInterface, 2);
            // 
            // lblUploadEnabled
            // 
            this.lblUploadEnabled.AutoSize = true;
            this.lblUploadEnabled.Name = "lblUploadEnabled";
            this.lblUploadEnabled.Text = "启用上传";
            this.tableLayout.Controls.Add(this.lblUploadEnabled, 0, 3);
            // 
            // chkUploadEnabled
            // 
            this.chkUploadEnabled.AutoSize = true;
            this.chkUploadEnabled.Name = "chkUploadEnabled";
            this.chkUploadEnabled.Text = "启用";
            this.tableLayout.Controls.Add(this.chkUploadEnabled, 1, 3);
            // 
            // lblUploadProtocol
            // 
            this.lblUploadProtocol.AutoSize = true;
            this.lblUploadProtocol.Name = "lblUploadProtocol";
            this.lblUploadProtocol.Text = "协议";
            this.tableLayout.Controls.Add(this.lblUploadProtocol, 0, 4);
            // 
            // cboUploadProtocol
            // 
            this.cboUploadProtocol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUploadProtocol.Items.AddRange(new object[] { "HTTP", "HTTPS", "MQTT", "FTP" });
            this.cboUploadProtocol.Name = "cboUploadProtocol";
            this.cboUploadProtocol.Size = new System.Drawing.Size(180, 25);
            this.tableLayout.Controls.Add(this.cboUploadProtocol, 1, 4);
            // 
            // lblUploadUrl
            // 
            this.lblUploadUrl.AutoSize = true;
            this.lblUploadUrl.Name = "lblUploadUrl";
            this.lblUploadUrl.Text = "服务器地址";
            this.tableLayout.Controls.Add(this.lblUploadUrl, 0, 5);
            // 
            // txtUploadUrl
            // 
            this.txtUploadUrl.Name = "txtUploadUrl";
            this.txtUploadUrl.Size = new System.Drawing.Size(420, 25);
            this.tableLayout.Controls.Add(this.txtUploadUrl, 1, 5);
            // 
            // lblUploadMethod
            // 
            this.lblUploadMethod.AutoSize = true;
            this.lblUploadMethod.Name = "lblUploadMethod";
            this.lblUploadMethod.Text = "请求方法";
            this.tableLayout.Controls.Add(this.lblUploadMethod, 0, 6);
            // 
            // cboUploadMethod
            // 
            this.cboUploadMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUploadMethod.Items.AddRange(new object[] { "POST", "PUT", "GET" });
            this.cboUploadMethod.Name = "cboUploadMethod";
            this.cboUploadMethod.Size = new System.Drawing.Size(140, 25);
            this.tableLayout.Controls.Add(this.cboUploadMethod, 1, 6);
            // 
            // lblUploadTimeout
            // 
            this.lblUploadTimeout.AutoSize = true;
            this.lblUploadTimeout.Name = "lblUploadTimeout";
            this.lblUploadTimeout.Text = "超时 (s)";
            this.tableLayout.Controls.Add(this.lblUploadTimeout, 0, 7);
            // 
            // numUploadTimeout
            // 
            this.numUploadTimeout.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numUploadTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numUploadTimeout.Name = "numUploadTimeout";
            this.numUploadTimeout.Size = new System.Drawing.Size(110, 25);
            this.numUploadTimeout.Value = new decimal(new int[] { 15, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numUploadTimeout, 1, 7);
            // 
            // lblUploadRetry
            // 
            this.lblUploadRetry.AutoSize = true;
            this.lblUploadRetry.Name = "lblUploadRetry";
            this.lblUploadRetry.Text = "重试次数";
            this.tableLayout.Controls.Add(this.lblUploadRetry, 0, 8);
            // 
            // numUploadRetry
            // 
            this.numUploadRetry.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numUploadRetry.Name = "numUploadRetry";
            this.numUploadRetry.Size = new System.Drawing.Size(110, 25);
            this.numUploadRetry.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numUploadRetry, 1, 8);
            // 
            // lblUploadRetryInterval
            // 
            this.lblUploadRetryInterval.AutoSize = true;
            this.lblUploadRetryInterval.Name = "lblUploadRetryInterval";
            this.lblUploadRetryInterval.Text = "重试间隔 (s)";
            this.tableLayout.Controls.Add(this.lblUploadRetryInterval, 0, 9);
            // 
            // numUploadRetryInterval
            // 
            this.numUploadRetryInterval.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numUploadRetryInterval.Name = "numUploadRetryInterval";
            this.numUploadRetryInterval.Size = new System.Drawing.Size(110, 25);
            this.numUploadRetryInterval.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numUploadRetryInterval, 1, 9);
            // 
            // lblUploadBatch
            // 
            this.lblUploadBatch.AutoSize = true;
            this.lblUploadBatch.Name = "lblUploadBatch";
            this.lblUploadBatch.Text = "批量条数";
            this.tableLayout.Controls.Add(this.lblUploadBatch, 0, 10);
            // 
            // numUploadBatch
            // 
            this.numUploadBatch.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numUploadBatch.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numUploadBatch.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numUploadBatch.Name = "numUploadBatch";
            this.numUploadBatch.Size = new System.Drawing.Size(110, 25);
            this.numUploadBatch.Value = new decimal(new int[] { 50, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numUploadBatch, 1, 10);
            // 
            // lblUploadTiming
            // 
            this.lblUploadTiming.AutoSize = true;
            this.lblUploadTiming.Name = "lblUploadTiming";
            this.lblUploadTiming.Text = "上传时机";
            this.tableLayout.Controls.Add(this.lblUploadTiming, 0, 11);
            // 
            // cboUploadTiming
            // 
            this.cboUploadTiming.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUploadTiming.Items.AddRange(new object[] { "实时上传+离线补传", "仅实时上传", "仅批量定时上传" });
            this.cboUploadTiming.Name = "cboUploadTiming";
            this.cboUploadTiming.Size = new System.Drawing.Size(240, 25);
            this.tableLayout.Controls.Add(this.cboUploadTiming, 1, 11);
            // 
            // lblGroupContent
            // 
            this.lblGroupContent.AutoSize = true;
            this.lblGroupContent.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupContent.Name = "lblGroupContent";
            this.lblGroupContent.Text = "上传内容";
            this.tableLayout.Controls.Add(this.lblGroupContent, 0, 12);
            this.tableLayout.SetColumnSpan(this.lblGroupContent, 2);
            // 
            // lblUpContentWeld
            // 
            this.lblUpContentWeld.AutoSize = true;
            this.lblUpContentWeld.Name = "lblUpContentWeld";
            this.lblUpContentWeld.Text = "焊接记录";
            this.tableLayout.Controls.Add(this.lblUpContentWeld, 0, 13);
            // 
            // chkUpContentWeld
            // 
            this.chkUpContentWeld.AutoSize = true;
            this.chkUpContentWeld.Name = "chkUpContentWeld";
            this.chkUpContentWeld.Text = "启用";
            this.tableLayout.Controls.Add(this.chkUpContentWeld, 1, 13);
            // 
            // lblUpContentCurve
            // 
            this.lblUpContentCurve.AutoSize = true;
            this.lblUpContentCurve.Name = "lblUpContentCurve";
            this.lblUpContentCurve.Text = "工艺曲线";
            this.tableLayout.Controls.Add(this.lblUpContentCurve, 0, 14);
            // 
            // chkUpContentCurve
            // 
            this.chkUpContentCurve.AutoSize = true;
            this.chkUpContentCurve.Name = "chkUpContentCurve";
            this.chkUpContentCurve.Text = "启用";
            this.tableLayout.Controls.Add(this.chkUpContentCurve, 1, 14);
            // 
            // lblUpContentAlarm
            // 
            this.lblUpContentAlarm.AutoSize = true;
            this.lblUpContentAlarm.Name = "lblUpContentAlarm";
            this.lblUpContentAlarm.Text = "报警记录";
            this.tableLayout.Controls.Add(this.lblUpContentAlarm, 0, 15);
            // 
            // chkUpContentAlarm
            // 
            this.chkUpContentAlarm.AutoSize = true;
            this.chkUpContentAlarm.Name = "chkUpContentAlarm";
            this.chkUpContentAlarm.Text = "启用";
            this.tableLayout.Controls.Add(this.chkUpContentAlarm, 1, 15);
            // 
            // lblUpContentCloud
            // 
            this.lblUpContentCloud.AutoSize = true;
            this.lblUpContentCloud.Name = "lblUpContentCloud";
            this.lblUpContentCloud.Text = "云智判结果";
            this.tableLayout.Controls.Add(this.lblUpContentCloud, 0, 16);
            // 
            // chkUpContentCloud
            // 
            this.chkUpContentCloud.AutoSize = true;
            this.chkUpContentCloud.Name = "chkUpContentCloud";
            this.chkUpContentCloud.Text = "启用";
            this.tableLayout.Controls.Add(this.chkUpContentCloud, 1, 16);
            // 
            // lblUpContentLog
            // 
            this.lblUpContentLog.AutoSize = true;
            this.lblUpContentLog.Name = "lblUpContentLog";
            this.lblUpContentLog.Text = "操作日志";
            this.tableLayout.Controls.Add(this.lblUpContentLog, 0, 17);
            // 
            // chkUpContentLog
            // 
            this.chkUpContentLog.AutoSize = true;
            this.chkUpContentLog.Name = "chkUpContentLog";
            this.chkUpContentLog.Text = "启用";
            this.tableLayout.Controls.Add(this.chkUpContentLog, 1, 17);
            // 
            // lblCurveSamples
            // 
            this.lblCurveSamples.AutoSize = true;
            this.lblCurveSamples.Name = "lblCurveSamples";
            this.lblCurveSamples.Text = "曲线采样点数";
            this.tableLayout.Controls.Add(this.lblCurveSamples, 0, 18);
            // 
            // numCurveSamples
            // 
            this.numCurveSamples.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numCurveSamples.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numCurveSamples.Name = "numCurveSamples";
            this.numCurveSamples.Size = new System.Drawing.Size(120, 25);
            this.numCurveSamples.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numCurveSamples, 1, 18);
            // 
            // lblGroupAuth
            // 
            this.lblGroupAuth.AutoSize = true;
            this.lblGroupAuth.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupAuth.Name = "lblGroupAuth";
            this.lblGroupAuth.Text = "认证";
            this.tableLayout.Controls.Add(this.lblGroupAuth, 0, 19);
            this.tableLayout.SetColumnSpan(this.lblGroupAuth, 2);
            // 
            // lblAuthType
            // 
            this.lblAuthType.AutoSize = true;
            this.lblAuthType.Name = "lblAuthType";
            this.lblAuthType.Text = "认证方式";
            this.tableLayout.Controls.Add(this.lblAuthType, 0, 20);
            // 
            // cboAuthType
            // 
            this.cboAuthType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAuthType.Items.AddRange(new object[] { "Token", "Basic", "签名", "无" });
            this.cboAuthType.Name = "cboAuthType";
            this.cboAuthType.Size = new System.Drawing.Size(160, 25);
            this.tableLayout.Controls.Add(this.cboAuthType, 1, 20);
            // 
            // lblAppKey
            // 
            this.lblAppKey.AutoSize = true;
            this.lblAppKey.Name = "lblAppKey";
            this.lblAppKey.Text = "AppKey";
            this.tableLayout.Controls.Add(this.lblAppKey, 0, 21);
            // 
            // txtAppKey
            // 
            this.txtAppKey.Name = "txtAppKey";
            this.txtAppKey.Size = new System.Drawing.Size(260, 25);
            this.tableLayout.Controls.Add(this.txtAppKey, 1, 21);
            // 
            // lblAppSecret
            // 
            this.lblAppSecret.AutoSize = true;
            this.lblAppSecret.Name = "lblAppSecret";
            this.lblAppSecret.Text = "AppSecret";
            this.tableLayout.Controls.Add(this.lblAppSecret, 0, 22);
            // 
            // txtAppSecret
            // 
            this.txtAppSecret.Name = "txtAppSecret";
            this.txtAppSecret.Size = new System.Drawing.Size(260, 25);
            this.txtAppSecret.UseSystemPasswordChar = true;
            this.tableLayout.Controls.Add(this.txtAppSecret, 1, 22);
            // 
            // lblTokenExpire
            // 
            this.lblTokenExpire.AutoSize = true;
            this.lblTokenExpire.Name = "lblTokenExpire";
            this.lblTokenExpire.Text = "Token 有效期 (分钟)";
            this.tableLayout.Controls.Add(this.lblTokenExpire, 0, 23);
            // 
            // numTokenExpire
            // 
            this.numTokenExpire.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numTokenExpire.Maximum = new decimal(new int[] { 10080, 0, 0, 0 });
            this.numTokenExpire.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTokenExpire.Name = "numTokenExpire";
            this.numTokenExpire.Size = new System.Drawing.Size(120, 25);
            this.numTokenExpire.Value = new decimal(new int[] { 120, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numTokenExpire, 1, 23);
            // 
            // lblGroupCache
            // 
            this.lblGroupCache.AutoSize = true;
            this.lblGroupCache.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblGroupCache.Name = "lblGroupCache";
            this.lblGroupCache.Text = "离线缓存";
            this.tableLayout.Controls.Add(this.lblGroupCache, 0, 24);
            this.tableLayout.SetColumnSpan(this.lblGroupCache, 2);
            // 
            // lblCacheDir
            // 
            this.lblCacheDir.AutoSize = true;
            this.lblCacheDir.Name = "lblCacheDir";
            this.lblCacheDir.Text = "缓存目录";
            this.tableLayout.Controls.Add(this.lblCacheDir, 0, 25);
            // 
            // txtCacheDir
            // 
            this.txtCacheDir.Name = "txtCacheDir";
            this.txtCacheDir.Size = new System.Drawing.Size(260, 25);
            this.tableLayout.Controls.Add(this.txtCacheDir, 1, 25);
            // 
            // lblCacheLimit
            // 
            this.lblCacheLimit.AutoSize = true;
            this.lblCacheLimit.Name = "lblCacheLimit";
            this.lblCacheLimit.Text = "缓存上限 (MB)";
            this.tableLayout.Controls.Add(this.lblCacheLimit, 0, 26);
            // 
            // numCacheLimit
            // 
            this.numCacheLimit.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numCacheLimit.Maximum = new decimal(new int[] { 102400, 0, 0, 0 });
            this.numCacheLimit.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numCacheLimit.Name = "numCacheLimit";
            this.numCacheLimit.Size = new System.Drawing.Size(120, 25);
            this.numCacheLimit.Value = new decimal(new int[] { 2048, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numCacheLimit, 1, 26);
            // 
            // lblRetryInterval
            // 
            this.lblRetryInterval.AutoSize = true;
            this.lblRetryInterval.Name = "lblRetryInterval";
            this.lblRetryInterval.Text = "补传间隔 (s)";
            this.tableLayout.Controls.Add(this.lblRetryInterval, 0, 27);
            // 
            // numRetryInterval
            // 
            this.numRetryInterval.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numRetryInterval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRetryInterval.Name = "numRetryInterval";
            this.numRetryInterval.Size = new System.Drawing.Size(120, 25);
            this.numRetryInterval.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numRetryInterval, 1, 27);
            // 
            // lblRetryConcurrency
            // 
            this.lblRetryConcurrency.AutoSize = true;
            this.lblRetryConcurrency.Name = "lblRetryConcurrency";
            this.lblRetryConcurrency.Text = "补传并发数";
            this.tableLayout.Controls.Add(this.lblRetryConcurrency, 0, 28);
            // 
            // numRetryConcurrency
            // 
            this.numRetryConcurrency.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            this.numRetryConcurrency.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRetryConcurrency.Name = "numRetryConcurrency";
            this.numRetryConcurrency.Size = new System.Drawing.Size(110, 25);
            this.numRetryConcurrency.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.tableLayout.Controls.Add(this.numRetryConcurrency, 1, 28);
            // 
            // lblFailToManual
            // 
            this.lblFailToManual.AutoSize = true;
            this.lblFailToManual.Name = "lblFailToManual";
            this.lblFailToManual.Text = "失败后转人工";
            this.tableLayout.Controls.Add(this.lblFailToManual, 0, 29);
            // 
            // chkFailToManual
            // 
            this.chkFailToManual.AutoSize = true;
            this.chkFailToManual.Name = "chkFailToManual";
            this.chkFailToManual.Text = "启用";
            this.tableLayout.Controls.Add(this.chkFailToManual, 1, 29);
            // 
            // UploadSettingsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayout);
            this.Name = "UploadSettingsUC";
            this.Size = new System.Drawing.Size(1100, 800);
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadRetry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadRetryInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUploadBatch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCurveSamples)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTokenExpire)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCacheLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryConcurrency)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblGroupInterface;
        private System.Windows.Forms.Label lblUploadEnabled;
        private System.Windows.Forms.CheckBox chkUploadEnabled;
        private System.Windows.Forms.Label lblUploadProtocol;
        private System.Windows.Forms.ComboBox cboUploadProtocol;
        private System.Windows.Forms.Label lblUploadUrl;
        private System.Windows.Forms.TextBox txtUploadUrl;
        private System.Windows.Forms.Label lblUploadMethod;
        private System.Windows.Forms.ComboBox cboUploadMethod;
        private System.Windows.Forms.Label lblUploadTimeout;
        private System.Windows.Forms.NumericUpDown numUploadTimeout;
        private System.Windows.Forms.Label lblUploadRetry;
        private System.Windows.Forms.NumericUpDown numUploadRetry;
        private System.Windows.Forms.Label lblUploadRetryInterval;
        private System.Windows.Forms.NumericUpDown numUploadRetryInterval;
        private System.Windows.Forms.Label lblUploadBatch;
        private System.Windows.Forms.NumericUpDown numUploadBatch;
        private System.Windows.Forms.Label lblUploadTiming;
        private System.Windows.Forms.ComboBox cboUploadTiming;
        private System.Windows.Forms.Label lblGroupContent;
        private System.Windows.Forms.Label lblUpContentWeld;
        private System.Windows.Forms.CheckBox chkUpContentWeld;
        private System.Windows.Forms.Label lblUpContentCurve;
        private System.Windows.Forms.CheckBox chkUpContentCurve;
        private System.Windows.Forms.Label lblUpContentAlarm;
        private System.Windows.Forms.CheckBox chkUpContentAlarm;
        private System.Windows.Forms.Label lblUpContentCloud;
        private System.Windows.Forms.CheckBox chkUpContentCloud;
        private System.Windows.Forms.Label lblUpContentLog;
        private System.Windows.Forms.CheckBox chkUpContentLog;
        private System.Windows.Forms.Label lblCurveSamples;
        private System.Windows.Forms.NumericUpDown numCurveSamples;
        private System.Windows.Forms.Label lblGroupAuth;
        private System.Windows.Forms.Label lblAuthType;
        private System.Windows.Forms.ComboBox cboAuthType;
        private System.Windows.Forms.Label lblAppKey;
        private System.Windows.Forms.TextBox txtAppKey;
        private System.Windows.Forms.Label lblAppSecret;
        private System.Windows.Forms.TextBox txtAppSecret;
        private System.Windows.Forms.Label lblTokenExpire;
        private System.Windows.Forms.NumericUpDown numTokenExpire;
        private System.Windows.Forms.Label lblGroupCache;
        private System.Windows.Forms.Label lblCacheDir;
        private System.Windows.Forms.TextBox txtCacheDir;
        private System.Windows.Forms.Label lblCacheLimit;
        private System.Windows.Forms.NumericUpDown numCacheLimit;
        private System.Windows.Forms.Label lblRetryInterval;
        private System.Windows.Forms.NumericUpDown numRetryInterval;
        private System.Windows.Forms.Label lblRetryConcurrency;
        private System.Windows.Forms.NumericUpDown numRetryConcurrency;
        private System.Windows.Forms.Label lblFailToManual;
        private System.Windows.Forms.CheckBox chkFailToManual;
    }
}
