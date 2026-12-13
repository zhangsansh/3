namespace WindowsFormsApp1.HomePages
{
    partial class HomeMainUC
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.groupLogs = new System.Windows.Forms.GroupBox();
            this.tabLogs = new System.Windows.Forms.TabControl();
            this.tabSystem = new System.Windows.Forms.TabPage();
            this.txtLogSystem = new System.Windows.Forms.RichTextBox();
            this.tabDatabase = new System.Windows.Forms.TabPage();
            this.txtLogDatabase = new System.Windows.Forms.RichTextBox();
            this.tabPlc = new System.Windows.Forms.TabPage();
            this.txtLogPlc = new System.Windows.Forms.RichTextBox();
            this.tabTcp = new System.Windows.Forms.TabPage();
            this.txtLogTcp = new System.Windows.Forms.RichTextBox();
            this.tabMqtt = new System.Windows.Forms.TabPage();
            this.txtLogMqtt = new System.Windows.Forms.RichTextBox();
            this.tabHttp = new System.Windows.Forms.TabPage();
            this.txtLogHttp = new System.Windows.Forms.RichTextBox();
            this.tabComm = new System.Windows.Forms.TabPage();
            this.txtLogComm = new System.Windows.Forms.RichTextBox();
            this.tabDevice = new System.Windows.Forms.TabPage();
            this.txtLogDevice = new System.Windows.Forms.RichTextBox();
            this.tabPageLog = new System.Windows.Forms.TabPage();
            this.txtLogPage = new System.Windows.Forms.RichTextBox();
            this.tabProd = new System.Windows.Forms.TabPage();
            this.txtLogProd = new System.Windows.Forms.RichTextBox();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.txtLogSettings = new System.Windows.Forms.RichTextBox();
            this.clbLogFilter = new System.Windows.Forms.CheckedListBox();
            this.panelLogTools = new System.Windows.Forms.Panel();
            this.labelLogTip = new System.Windows.Forms.Label();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnOpenLogFolder = new System.Windows.Forms.Button();
            this.btnReloadLog = new System.Windows.Forms.Button();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.panelSend = new System.Windows.Forms.Panel();
            this.groupSend = new System.Windows.Forms.GroupBox();
            this.txtSendLog = new System.Windows.Forms.RichTextBox();
            this.panelSendTop = new System.Windows.Forms.Panel();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtPayload = new System.Windows.Forms.TextBox();
            this.labelPayload = new System.Windows.Forms.Label();
            this.txtTarget = new System.Windows.Forms.TextBox();
            this.labelTarget = new System.Windows.Forms.Label();
            this.comboProtocol = new System.Windows.Forms.ComboBox();
            this.labelChannel = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.dgvStatus = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelStatusBar = new System.Windows.Forms.Panel();
            this.labelLastRefresh = new System.Windows.Forms.Label();
            this.btnRefreshStatus = new System.Windows.Forms.Button();
            this.btnShowDetail = new System.Windows.Forms.Button();
            this.btnMqttToggle = new System.Windows.Forms.Button();
            this.btnTcpToggle = new System.Windows.Forms.Button();
            this.btnStopProduction = new System.Windows.Forms.Button();
            this.btnStartProduction = new System.Windows.Forms.Button();
            this.labelPlaceholder = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.groupLogs.SuspendLayout();
            this.tabLogs.SuspendLayout();
            this.tabSystem.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.tabPlc.SuspendLayout();
            this.tabTcp.SuspendLayout();
            this.tabMqtt.SuspendLayout();
            this.tabHttp.SuspendLayout();
            this.tabComm.SuspendLayout();
            this.tabDevice.SuspendLayout();
            this.tabPageLog.SuspendLayout();
            this.tabProd.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.panelLogTools.SuspendLayout();
            this.panelSend.SuspendLayout();
            this.groupSend.SuspendLayout();
            this.panelSendTop.SuspendLayout();
            this.panelStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatus)).BeginInit();
            this.panelStatusBar.SuspendLayout();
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
            this.labelDescription.Text = "协议状态 · 系统与通讯日志 · 指令发送 · 生产与协议启停";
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
            this.labelTitle.Text = "主页面 · 通讯助手";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.groupLogs);
            this.panelContent.Controls.Add(this.panelSend);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Controls.Add(this.labelPlaceholder);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 56);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(8, 8, 8, 6);
            this.panelContent.Size = new System.Drawing.Size(1030, 744);
            this.panelContent.TabIndex = 1;
            // 
            // groupLogs
            // 
            this.groupLogs.Controls.Add(this.tabLogs);
            this.groupLogs.Controls.Add(this.clbLogFilter);
            this.groupLogs.Controls.Add(this.panelLogTools);
            this.groupLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupLogs.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupLogs.Location = new System.Drawing.Point(8, 316);
            this.groupLogs.Name = "groupLogs";
            this.groupLogs.Size = new System.Drawing.Size(1014, 422);
            this.groupLogs.TabIndex = 2;
            this.groupLogs.TabStop = false;
            this.groupLogs.Text = "系统与通讯日志（按分类分页，取自 Logs 目录当日文件）";
            // 
            // tabLogs
            // 
            this.tabLogs.Controls.Add(this.tabSystem);
            this.tabLogs.Controls.Add(this.tabDatabase);
            this.tabLogs.Controls.Add(this.tabPlc);
            this.tabLogs.Controls.Add(this.tabTcp);
            this.tabLogs.Controls.Add(this.tabMqtt);
            this.tabLogs.Controls.Add(this.tabHttp);
            this.tabLogs.Controls.Add(this.tabComm);
            this.tabLogs.Controls.Add(this.tabDevice);
            this.tabLogs.Controls.Add(this.tabPageLog);
            this.tabLogs.Controls.Add(this.tabProd);
            this.tabLogs.Controls.Add(this.tabSettings);
            this.tabLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLogs.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tabLogs.Location = new System.Drawing.Point(3, 54);
            this.tabLogs.Name = "tabLogs";
            this.tabLogs.SelectedIndex = 0;
            this.tabLogs.Size = new System.Drawing.Size(850, 365);
            this.tabLogs.TabIndex = 2;
            // 
            // tabSystem
            // 
            this.tabSystem.Controls.Add(this.txtLogSystem);
            this.tabSystem.Location = new System.Drawing.Point(4, 28);
            this.tabSystem.Name = "tabSystem";
            this.tabSystem.Padding = new System.Windows.Forms.Padding(2);
            this.tabSystem.Size = new System.Drawing.Size(842, 333);
            this.tabSystem.TabIndex = 0;
            this.tabSystem.Text = "系统";
            this.tabSystem.UseVisualStyleBackColor = true;
            // 
            // txtLogSystem
            // 
            this.txtLogSystem.BackColor = System.Drawing.Color.White;
            this.txtLogSystem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogSystem.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogSystem.Location = new System.Drawing.Point(2, 2);
            this.txtLogSystem.Name = "txtLogSystem";
            this.txtLogSystem.ReadOnly = true;
            this.txtLogSystem.Size = new System.Drawing.Size(838, 329);
            this.txtLogSystem.TabIndex = 0;
            this.txtLogSystem.Text = "";
            this.txtLogSystem.WordWrap = false;
            // 
            // tabDatabase
            // 
            this.tabDatabase.Controls.Add(this.txtLogDatabase);
            this.tabDatabase.Location = new System.Drawing.Point(4, 28);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.Padding = new System.Windows.Forms.Padding(2);
            this.tabDatabase.Size = new System.Drawing.Size(842, 333);
            this.tabDatabase.TabIndex = 1;
            this.tabDatabase.Text = "数据库";
            this.tabDatabase.UseVisualStyleBackColor = true;
            // 
            // txtLogDatabase
            // 
            this.txtLogDatabase.BackColor = System.Drawing.Color.White;
            this.txtLogDatabase.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogDatabase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogDatabase.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogDatabase.Location = new System.Drawing.Point(2, 2);
            this.txtLogDatabase.Name = "txtLogDatabase";
            this.txtLogDatabase.ReadOnly = true;
            this.txtLogDatabase.Size = new System.Drawing.Size(838, 329);
            this.txtLogDatabase.TabIndex = 0;
            this.txtLogDatabase.Text = "";
            this.txtLogDatabase.WordWrap = false;
            // 
            // tabPlc
            // 
            this.tabPlc.Controls.Add(this.txtLogPlc);
            this.tabPlc.Location = new System.Drawing.Point(4, 28);
            this.tabPlc.Name = "tabPlc";
            this.tabPlc.Padding = new System.Windows.Forms.Padding(2);
            this.tabPlc.Size = new System.Drawing.Size(842, 333);
            this.tabPlc.TabIndex = 2;
            this.tabPlc.Text = "PLC";
            this.tabPlc.UseVisualStyleBackColor = true;
            // 
            // txtLogPlc
            // 
            this.txtLogPlc.BackColor = System.Drawing.Color.White;
            this.txtLogPlc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogPlc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogPlc.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogPlc.Location = new System.Drawing.Point(2, 2);
            this.txtLogPlc.Name = "txtLogPlc";
            this.txtLogPlc.ReadOnly = true;
            this.txtLogPlc.Size = new System.Drawing.Size(838, 329);
            this.txtLogPlc.TabIndex = 0;
            this.txtLogPlc.Text = "";
            this.txtLogPlc.WordWrap = false;
            // 
            // tabTcp
            // 
            this.tabTcp.Controls.Add(this.txtLogTcp);
            this.tabTcp.Location = new System.Drawing.Point(4, 28);
            this.tabTcp.Name = "tabTcp";
            this.tabTcp.Padding = new System.Windows.Forms.Padding(2);
            this.tabTcp.Size = new System.Drawing.Size(842, 333);
            this.tabTcp.TabIndex = 3;
            this.tabTcp.Text = "TCP";
            this.tabTcp.UseVisualStyleBackColor = true;
            // 
            // txtLogTcp
            // 
            this.txtLogTcp.BackColor = System.Drawing.Color.White;
            this.txtLogTcp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogTcp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogTcp.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogTcp.Location = new System.Drawing.Point(2, 2);
            this.txtLogTcp.Name = "txtLogTcp";
            this.txtLogTcp.ReadOnly = true;
            this.txtLogTcp.Size = new System.Drawing.Size(838, 329);
            this.txtLogTcp.TabIndex = 0;
            this.txtLogTcp.Text = "";
            this.txtLogTcp.WordWrap = false;
            // 
            // tabMqtt
            // 
            this.tabMqtt.Controls.Add(this.txtLogMqtt);
            this.tabMqtt.Location = new System.Drawing.Point(4, 28);
            this.tabMqtt.Name = "tabMqtt";
            this.tabMqtt.Padding = new System.Windows.Forms.Padding(2);
            this.tabMqtt.Size = new System.Drawing.Size(842, 333);
            this.tabMqtt.TabIndex = 4;
            this.tabMqtt.Text = "MQTT";
            this.tabMqtt.UseVisualStyleBackColor = true;
            // 
            // txtLogMqtt
            // 
            this.txtLogMqtt.BackColor = System.Drawing.Color.White;
            this.txtLogMqtt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogMqtt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogMqtt.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogMqtt.Location = new System.Drawing.Point(2, 2);
            this.txtLogMqtt.Name = "txtLogMqtt";
            this.txtLogMqtt.ReadOnly = true;
            this.txtLogMqtt.Size = new System.Drawing.Size(838, 329);
            this.txtLogMqtt.TabIndex = 0;
            this.txtLogMqtt.Text = "";
            this.txtLogMqtt.WordWrap = false;
            // 
            // tabHttp
            // 
            this.tabHttp.Controls.Add(this.txtLogHttp);
            this.tabHttp.Location = new System.Drawing.Point(4, 28);
            this.tabHttp.Name = "tabHttp";
            this.tabHttp.Padding = new System.Windows.Forms.Padding(2);
            this.tabHttp.Size = new System.Drawing.Size(842, 333);
            this.tabHttp.TabIndex = 5;
            this.tabHttp.Text = "HTTPS";
            this.tabHttp.UseVisualStyleBackColor = true;
            // 
            // txtLogHttp
            // 
            this.txtLogHttp.BackColor = System.Drawing.Color.White;
            this.txtLogHttp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogHttp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogHttp.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogHttp.Location = new System.Drawing.Point(2, 2);
            this.txtLogHttp.Name = "txtLogHttp";
            this.txtLogHttp.ReadOnly = true;
            this.txtLogHttp.Size = new System.Drawing.Size(838, 329);
            this.txtLogHttp.TabIndex = 0;
            this.txtLogHttp.Text = "";
            this.txtLogHttp.WordWrap = false;
            // 
            // tabComm
            // 
            this.tabComm.Controls.Add(this.txtLogComm);
            this.tabComm.Location = new System.Drawing.Point(4, 28);
            this.tabComm.Name = "tabComm";
            this.tabComm.Padding = new System.Windows.Forms.Padding(2);
            this.tabComm.Size = new System.Drawing.Size(842, 333);
            this.tabComm.TabIndex = 6;
            this.tabComm.Text = "通讯";
            this.tabComm.UseVisualStyleBackColor = true;
            // 
            // txtLogComm
            // 
            this.txtLogComm.BackColor = System.Drawing.Color.White;
            this.txtLogComm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogComm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogComm.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogComm.Location = new System.Drawing.Point(2, 2);
            this.txtLogComm.Name = "txtLogComm";
            this.txtLogComm.ReadOnly = true;
            this.txtLogComm.Size = new System.Drawing.Size(838, 329);
            this.txtLogComm.TabIndex = 0;
            this.txtLogComm.Text = "";
            this.txtLogComm.WordWrap = false;
            // 
            // tabDevice
            // 
            this.tabDevice.Controls.Add(this.txtLogDevice);
            this.tabDevice.Location = new System.Drawing.Point(4, 28);
            this.tabDevice.Name = "tabDevice";
            this.tabDevice.Padding = new System.Windows.Forms.Padding(2);
            this.tabDevice.Size = new System.Drawing.Size(842, 333);
            this.tabDevice.TabIndex = 7;
            this.tabDevice.Text = "设备";
            this.tabDevice.UseVisualStyleBackColor = true;
            // 
            // txtLogDevice
            // 
            this.txtLogDevice.BackColor = System.Drawing.Color.White;
            this.txtLogDevice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogDevice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogDevice.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogDevice.Location = new System.Drawing.Point(2, 2);
            this.txtLogDevice.Name = "txtLogDevice";
            this.txtLogDevice.ReadOnly = true;
            this.txtLogDevice.Size = new System.Drawing.Size(838, 329);
            this.txtLogDevice.TabIndex = 0;
            this.txtLogDevice.Text = "";
            this.txtLogDevice.WordWrap = false;
            // 
            // tabPageLog
            // 
            this.tabPageLog.Controls.Add(this.txtLogPage);
            this.tabPageLog.Location = new System.Drawing.Point(4, 28);
            this.tabPageLog.Name = "tabPageLog";
            this.tabPageLog.Padding = new System.Windows.Forms.Padding(2);
            this.tabPageLog.Size = new System.Drawing.Size(842, 333);
            this.tabPageLog.TabIndex = 8;
            this.tabPageLog.Text = "页面";
            this.tabPageLog.UseVisualStyleBackColor = true;
            // 
            // txtLogPage
            // 
            this.txtLogPage.BackColor = System.Drawing.Color.White;
            this.txtLogPage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogPage.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogPage.Location = new System.Drawing.Point(2, 2);
            this.txtLogPage.Name = "txtLogPage";
            this.txtLogPage.ReadOnly = true;
            this.txtLogPage.Size = new System.Drawing.Size(838, 329);
            this.txtLogPage.TabIndex = 0;
            this.txtLogPage.Text = "";
            this.txtLogPage.WordWrap = false;
            // 
            // tabProd
            // 
            this.tabProd.Controls.Add(this.txtLogProd);
            this.tabProd.Location = new System.Drawing.Point(4, 28);
            this.tabProd.Name = "tabProd";
            this.tabProd.Padding = new System.Windows.Forms.Padding(2);
            this.tabProd.Size = new System.Drawing.Size(842, 333);
            this.tabProd.TabIndex = 9;
            this.tabProd.Text = "生产";
            this.tabProd.UseVisualStyleBackColor = true;
            // 
            // txtLogProd
            // 
            this.txtLogProd.BackColor = System.Drawing.Color.White;
            this.txtLogProd.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogProd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogProd.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogProd.Location = new System.Drawing.Point(2, 2);
            this.txtLogProd.Name = "txtLogProd";
            this.txtLogProd.ReadOnly = true;
            this.txtLogProd.Size = new System.Drawing.Size(838, 329);
            this.txtLogProd.TabIndex = 0;
            this.txtLogProd.Text = "";
            this.txtLogProd.WordWrap = false;
            // 
            // tabSettings
            // 
            this.tabSettings.Controls.Add(this.txtLogSettings);
            this.tabSettings.Location = new System.Drawing.Point(4, 28);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Padding = new System.Windows.Forms.Padding(2);
            this.tabSettings.Size = new System.Drawing.Size(842, 333);
            this.tabSettings.TabIndex = 10;
            this.tabSettings.Text = "设置";
            this.tabSettings.UseVisualStyleBackColor = true;
            // 
            // txtLogSettings
            // 
            this.txtLogSettings.BackColor = System.Drawing.Color.White;
            this.txtLogSettings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogSettings.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogSettings.Location = new System.Drawing.Point(2, 2);
            this.txtLogSettings.Name = "txtLogSettings";
            this.txtLogSettings.ReadOnly = true;
            this.txtLogSettings.Size = new System.Drawing.Size(838, 329);
            this.txtLogSettings.TabIndex = 0;
            this.txtLogSettings.Text = "";
            this.txtLogSettings.WordWrap = false;
            // 
            // clbLogFilter
            // 
            this.clbLogFilter.CheckOnClick = true;
            this.clbLogFilter.Dock = System.Windows.Forms.DockStyle.Right;
            this.clbLogFilter.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.clbLogFilter.FormattingEnabled = true;
            this.clbLogFilter.Location = new System.Drawing.Point(853, 54);
            this.clbLogFilter.Name = "clbLogFilter";
            this.clbLogFilter.Size = new System.Drawing.Size(158, 365);
            this.clbLogFilter.TabIndex = 1;
            // 
            // panelLogTools
            // 
            this.panelLogTools.Controls.Add(this.labelLogTip);
            this.panelLogTools.Controls.Add(this.btnClearLog);
            this.panelLogTools.Controls.Add(this.btnOpenLogFolder);
            this.panelLogTools.Controls.Add(this.btnReloadLog);
            this.panelLogTools.Controls.Add(this.chkAutoRefresh);
            this.panelLogTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogTools.Location = new System.Drawing.Point(3, 21);
            this.panelLogTools.Name = "panelLogTools";
            this.panelLogTools.Size = new System.Drawing.Size(1008, 33);
            this.panelLogTools.TabIndex = 0;
            // 
            // labelLogTip
            // 
            this.labelLogTip.AutoSize = true;
            this.labelLogTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelLogTip.Location = new System.Drawing.Point(408, 8);
            this.labelLogTip.Name = "labelLogTip";
            this.labelLogTip.Size = new System.Drawing.Size(300, 18);
            this.labelLogTip.TabIndex = 4;
            this.labelLogTip.Text = "右侧：勾选=显示该分类，取消勾选=界面屏蔽（文件照常写）";
            // 
            // btnClearLog
            // 
            this.btnClearLog.Location = new System.Drawing.Point(306, 2);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(94, 29);
            this.btnClearLog.TabIndex = 3;
            this.btnClearLog.Text = "清空本页";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // btnOpenLogFolder
            // 
            this.btnOpenLogFolder.Location = new System.Drawing.Point(200, 2);
            this.btnOpenLogFolder.Name = "btnOpenLogFolder";
            this.btnOpenLogFolder.Size = new System.Drawing.Size(100, 29);
            this.btnOpenLogFolder.TabIndex = 2;
            this.btnOpenLogFolder.Text = "日志目录";
            this.btnOpenLogFolder.UseVisualStyleBackColor = true;
            this.btnOpenLogFolder.Click += new System.EventHandler(this.btnOpenLogFolder_Click);
            // 
            // btnReloadLog
            // 
            this.btnReloadLog.Location = new System.Drawing.Point(106, 2);
            this.btnReloadLog.Name = "btnReloadLog";
            this.btnReloadLog.Size = new System.Drawing.Size(88, 29);
            this.btnReloadLog.TabIndex = 1;
            this.btnReloadLog.Text = "立即刷新";
            this.btnReloadLog.UseVisualStyleBackColor = true;
            this.btnReloadLog.Click += new System.EventHandler(this.btnReloadLog_Click);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresh.Location = new System.Drawing.Point(4, 6);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(96, 22);
            this.chkAutoRefresh.TabIndex = 0;
            this.chkAutoRefresh.Text = "自动刷新 2s";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // panelSend
            // 
            this.panelSend.Controls.Add(this.groupSend);
            this.panelSend.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSend.Location = new System.Drawing.Point(8, 224);
            this.panelSend.Name = "panelSend";
            this.panelSend.Size = new System.Drawing.Size(1014, 92);
            this.panelSend.TabIndex = 1;
            // 
            // groupSend
            // 
            this.groupSend.Controls.Add(this.txtSendLog);
            this.groupSend.Controls.Add(this.panelSendTop);
            this.groupSend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupSend.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupSend.Location = new System.Drawing.Point(0, 0);
            this.groupSend.Name = "groupSend";
            this.groupSend.Size = new System.Drawing.Size(1014, 92);
            this.groupSend.TabIndex = 0;
            this.groupSend.TabStop = false;
            this.groupSend.Text = "通讯助手 · 发送指令 / 查看信息";
            // 
            // txtSendLog
            // 
            this.txtSendLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.txtSendLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSendLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSendLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSendLog.Location = new System.Drawing.Point(3, 52);
            this.txtSendLog.Name = "txtSendLog";
            this.txtSendLog.ReadOnly = true;
            this.txtSendLog.Size = new System.Drawing.Size(1008, 37);
            this.txtSendLog.TabIndex = 1;
            this.txtSendLog.Text = "";
            this.txtSendLog.WordWrap = false;
            // 
            // panelSendTop
            // 
            this.panelSendTop.Controls.Add(this.btnSend);
            this.panelSendTop.Controls.Add(this.txtPayload);
            this.panelSendTop.Controls.Add(this.labelPayload);
            this.panelSendTop.Controls.Add(this.txtTarget);
            this.panelSendTop.Controls.Add(this.labelTarget);
            this.panelSendTop.Controls.Add(this.comboProtocol);
            this.panelSendTop.Controls.Add(this.labelChannel);
            this.panelSendTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSendTop.Location = new System.Drawing.Point(3, 21);
            this.panelSendTop.Name = "panelSendTop";
            this.panelSendTop.Size = new System.Drawing.Size(1008, 31);
            this.panelSendTop.TabIndex = 0;
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(900, 1);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(104, 28);
            this.btnSend.TabIndex = 6;
            this.btnSend.Text = "发送";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // txtPayload
            // 
            this.txtPayload.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPayload.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPayload.Location = new System.Drawing.Point(472, 3);
            this.txtPayload.Name = "txtPayload";
            this.txtPayload.Size = new System.Drawing.Size(420, 25);
            this.txtPayload.TabIndex = 5;
            this.txtPayload.Text = "{\"device\":\"MIG焊机01\",\"command\":\"readStatus\"}";
            // 
            // labelPayload
            // 
            this.labelPayload.AutoSize = true;
            this.labelPayload.Location = new System.Drawing.Point(432, 7);
            this.labelPayload.Name = "labelPayload";
            this.labelPayload.Size = new System.Drawing.Size(32, 18);
            this.labelPayload.TabIndex = 4;
            this.labelPayload.Text = "内容";
            // 
            // txtTarget
            // 
            this.txtTarget.Location = new System.Drawing.Point(252, 3);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Size = new System.Drawing.Size(172, 25);
            this.txtTarget.TabIndex = 3;
            // 
            // labelTarget
            // 
            this.labelTarget.AutoSize = true;
            this.labelTarget.Location = new System.Drawing.Point(212, 7);
            this.labelTarget.Name = "labelTarget";
            this.labelTarget.Size = new System.Drawing.Size(32, 18);
            this.labelTarget.TabIndex = 2;
            this.labelTarget.Text = "目标";
            // 
            // comboProtocol
            // 
            this.comboProtocol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProtocol.FormattingEnabled = true;
            this.comboProtocol.Items.AddRange(new object[] {
            "TCP 广播给客户端",
            "MQTT 发布消息",
            "HTTP POST 上传"});
            this.comboProtocol.Location = new System.Drawing.Point(52, 3);
            this.comboProtocol.Name = "comboProtocol";
            this.comboProtocol.Size = new System.Drawing.Size(152, 26);
            this.comboProtocol.TabIndex = 1;
            this.comboProtocol.SelectedIndexChanged += new System.EventHandler(this.comboProtocol_SelectedIndexChanged);
            // 
            // labelChannel
            // 
            this.labelChannel.AutoSize = true;
            this.labelChannel.Location = new System.Drawing.Point(4, 7);
            this.labelChannel.Name = "labelChannel";
            this.labelChannel.Size = new System.Drawing.Size(32, 18);
            this.labelChannel.TabIndex = 0;
            this.labelChannel.Text = "通道";
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.dgvStatus);
            this.panelStatus.Controls.Add(this.panelStatusBar);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStatus.Location = new System.Drawing.Point(8, 8);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1014, 216);
            this.panelStatus.TabIndex = 0;
            // 
            // dgvStatus
            // 
            this.dgvStatus.AllowUserToAddRows = false;
            this.dgvStatus.AllowUserToDeleteRows = false;
            this.dgvStatus.AllowUserToResizeRows = false;
            this.dgvStatus.BackgroundColor = System.Drawing.Color.White;
            this.dgvStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvStatus.ColumnHeadersHeight = 28;
            this.dgvStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colState,
            this.colAddress,
            this.colDetail});
            this.dgvStatus.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(226)))), ((int)(((byte)(255)))));
            this.dgvStatus.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.dgvStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStatus.EnableHeadersVisualStyles = false;
            this.dgvStatus.Location = new System.Drawing.Point(0, 0);
            this.dgvStatus.MultiSelect = false;
            this.dgvStatus.Name = "dgvStatus";
            this.dgvStatus.ReadOnly = true;
            this.dgvStatus.RowHeadersVisible = false;
            this.dgvStatus.RowTemplate.Height = 22;
            this.dgvStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatus.Size = new System.Drawing.Size(1014, 172);
            this.dgvStatus.TabIndex = 0;
            this.dgvStatus.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStatus_CellDoubleClick);
            // 
            // colName
            // 
            this.colName.HeaderText = "项目";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.Width = 100;
            // 
            // colState
            // 
            this.colState.HeaderText = "状态";
            this.colState.Name = "colState";
            this.colState.ReadOnly = true;
            this.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colState.Width = 165;
            // 
            // colAddress
            // 
            this.colAddress.HeaderText = "地址 / 参数";
            this.colAddress.Name = "colAddress";
            this.colAddress.ReadOnly = true;
            this.colAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAddress.Width = 280;
            // 
            // colDetail
            // 
            this.colDetail.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDetail.HeaderText = "说明（双击行查看完整信息）";
            this.colDetail.Name = "colDetail";
            this.colDetail.ReadOnly = true;
            this.colDetail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // panelStatusBar
            // 
            this.panelStatusBar.Controls.Add(this.labelLastRefresh);
            this.panelStatusBar.Controls.Add(this.btnRefreshStatus);
            this.panelStatusBar.Controls.Add(this.btnShowDetail);
            this.panelStatusBar.Controls.Add(this.btnMqttToggle);
            this.panelStatusBar.Controls.Add(this.btnTcpToggle);
            this.panelStatusBar.Controls.Add(this.btnStopProduction);
            this.panelStatusBar.Controls.Add(this.btnStartProduction);
            this.panelStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatusBar.Location = new System.Drawing.Point(0, 172);
            this.panelStatusBar.Name = "panelStatusBar";
            this.panelStatusBar.Size = new System.Drawing.Size(1014, 44);
            this.panelStatusBar.TabIndex = 1;
            // 
            // labelLastRefresh
            // 
            this.labelLastRefresh.AutoSize = true;
            this.labelLastRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelLastRefresh.Location = new System.Drawing.Point(690, 13);
            this.labelLastRefresh.Name = "labelLastRefresh";
            this.labelLastRefresh.Size = new System.Drawing.Size(110, 18);
            this.labelLastRefresh.TabIndex = 6;
            this.labelLastRefresh.Text = "状态刷新：--";
            // 
            // btnRefreshStatus
            // 
            this.btnRefreshStatus.Location = new System.Drawing.Point(570, 5);
            this.btnRefreshStatus.Name = "btnRefreshStatus";
            this.btnRefreshStatus.Size = new System.Drawing.Size(100, 32);
            this.btnRefreshStatus.TabIndex = 5;
            this.btnRefreshStatus.Text = "刷新状态";
            this.btnRefreshStatus.UseVisualStyleBackColor = true;
            this.btnRefreshStatus.Click += new System.EventHandler(this.btnRefreshStatus_Click);
            // 
            // btnShowDetail
            // 
            this.btnShowDetail.Location = new System.Drawing.Point(464, 5);
            this.btnShowDetail.Name = "btnShowDetail";
            this.btnShowDetail.Size = new System.Drawing.Size(100, 32);
            this.btnShowDetail.TabIndex = 4;
            this.btnShowDetail.Text = "查看详情";
            this.btnShowDetail.UseVisualStyleBackColor = true;
            this.btnShowDetail.Click += new System.EventHandler(this.btnShowDetail_Click);
            // 
            // btnMqttToggle
            // 
            this.btnMqttToggle.Location = new System.Drawing.Point(346, 5);
            this.btnMqttToggle.Name = "btnMqttToggle";
            this.btnMqttToggle.Size = new System.Drawing.Size(112, 32);
            this.btnMqttToggle.TabIndex = 3;
            this.btnMqttToggle.Text = "断开 MQTT";
            this.btnMqttToggle.UseVisualStyleBackColor = true;
            this.btnMqttToggle.Click += new System.EventHandler(this.btnMqttToggle_Click);
            // 
            // btnTcpToggle
            // 
            this.btnTcpToggle.Location = new System.Drawing.Point(228, 5);
            this.btnTcpToggle.Name = "btnTcpToggle";
            this.btnTcpToggle.Size = new System.Drawing.Size(112, 32);
            this.btnTcpToggle.TabIndex = 2;
            this.btnTcpToggle.Text = "停止 TCP";
            this.btnTcpToggle.UseVisualStyleBackColor = true;
            this.btnTcpToggle.Click += new System.EventHandler(this.btnTcpToggle_Click);
            // 
            // btnStopProduction
            // 
            this.btnStopProduction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnStopProduction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopProduction.ForeColor = System.Drawing.Color.White;
            this.btnStopProduction.Location = new System.Drawing.Point(116, 5);
            this.btnStopProduction.Name = "btnStopProduction";
            this.btnStopProduction.Size = new System.Drawing.Size(104, 32);
            this.btnStopProduction.TabIndex = 1;
            this.btnStopProduction.Text = "停止生产";
            this.btnStopProduction.UseVisualStyleBackColor = false;
            this.btnStopProduction.Click += new System.EventHandler(this.btnStopProduction_Click);
            // 
            // btnStartProduction
            // 
            this.btnStartProduction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(60)))));
            this.btnStartProduction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartProduction.ForeColor = System.Drawing.Color.White;
            this.btnStartProduction.Location = new System.Drawing.Point(6, 5);
            this.btnStartProduction.Name = "btnStartProduction";
            this.btnStartProduction.Size = new System.Drawing.Size(104, 32);
            this.btnStartProduction.TabIndex = 0;
            this.btnStartProduction.Text = "开始生产";
            this.btnStartProduction.UseVisualStyleBackColor = false;
            this.btnStartProduction.Click += new System.EventHandler(this.btnStartProduction_Click);
            // 
            // labelPlaceholder
            // 
            this.labelPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelPlaceholder.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPlaceholder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.labelPlaceholder.Location = new System.Drawing.Point(8, 8);
            this.labelPlaceholder.Name = "labelPlaceholder";
            this.labelPlaceholder.Size = new System.Drawing.Size(1014, 730);
            this.labelPlaceholder.TabIndex = 3;
            this.labelPlaceholder.Text = "占位提示：本页已改造为通讯助手，此标签默认隐藏。";
            this.labelPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPlaceholder.Visible = false;
            // 
            // HomeMainUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "HomeMainUC";
            this.Size = new System.Drawing.Size(1030, 800);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.groupLogs.ResumeLayout(false);
            this.tabLogs.ResumeLayout(false);
            this.tabSystem.ResumeLayout(false);
            this.tabDatabase.ResumeLayout(false);
            this.tabPlc.ResumeLayout(false);
            this.tabTcp.ResumeLayout(false);
            this.tabMqtt.ResumeLayout(false);
            this.tabHttp.ResumeLayout(false);
            this.tabComm.ResumeLayout(false);
            this.tabDevice.ResumeLayout(false);
            this.tabPageLog.ResumeLayout(false);
            this.tabProd.ResumeLayout(false);
            this.tabSettings.ResumeLayout(false);
            this.panelLogTools.ResumeLayout(false);
            this.panelLogTools.PerformLayout();
            this.panelSend.ResumeLayout(false);
            this.groupSend.ResumeLayout(false);
            this.groupSend.PerformLayout();
            this.panelSendTop.ResumeLayout(false);
            this.panelSendTop.PerformLayout();
            this.panelStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatus)).EndInit();
            this.panelStatusBar.ResumeLayout(false);
            this.panelStatusBar.PerformLayout();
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
        /// <summary>占位提示：本页已使用，默认隐藏</summary>
        protected System.Windows.Forms.Label labelPlaceholder;

        // ---------- 协议 / 设备状态 ----------
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.DataGridView dgvStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colState;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetail;
        private System.Windows.Forms.Panel panelStatusBar;
        private System.Windows.Forms.Button btnStartProduction;
        private System.Windows.Forms.Button btnStopProduction;
        private System.Windows.Forms.Button btnTcpToggle;
        private System.Windows.Forms.Button btnMqttToggle;
        private System.Windows.Forms.Button btnShowDetail;
        private System.Windows.Forms.Button btnRefreshStatus;
        private System.Windows.Forms.Label labelLastRefresh;

        // ---------- 通讯助手：发送指令 ----------
        private System.Windows.Forms.Panel panelSend;
        private System.Windows.Forms.GroupBox groupSend;
        private System.Windows.Forms.Panel panelSendTop;
        private System.Windows.Forms.Label labelChannel;
        private System.Windows.Forms.ComboBox comboProtocol;
        private System.Windows.Forms.Label labelTarget;
        private System.Windows.Forms.TextBox txtTarget;
        private System.Windows.Forms.Label labelPayload;
        private System.Windows.Forms.TextBox txtPayload;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.RichTextBox txtSendLog;
        private System.Windows.Forms.ToolTip toolTip1;

        // ---------- 日志 ----------
        private System.Windows.Forms.GroupBox groupLogs;
        private System.Windows.Forms.Panel panelLogTools;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Button btnReloadLog;
        private System.Windows.Forms.Button btnOpenLogFolder;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Label labelLogTip;
        private System.Windows.Forms.CheckedListBox clbLogFilter;
        private System.Windows.Forms.TabControl tabLogs;
        private System.Windows.Forms.TabPage tabSystem;
        private System.Windows.Forms.RichTextBox txtLogSystem;
        private System.Windows.Forms.TabPage tabDatabase;
        private System.Windows.Forms.RichTextBox txtLogDatabase;
        private System.Windows.Forms.TabPage tabPlc;
        private System.Windows.Forms.RichTextBox txtLogPlc;
        private System.Windows.Forms.TabPage tabTcp;
        private System.Windows.Forms.RichTextBox txtLogTcp;
        private System.Windows.Forms.TabPage tabMqtt;
        private System.Windows.Forms.RichTextBox txtLogMqtt;
        private System.Windows.Forms.TabPage tabHttp;
        private System.Windows.Forms.RichTextBox txtLogHttp;
        private System.Windows.Forms.TabPage tabComm;
        private System.Windows.Forms.RichTextBox txtLogComm;
        private System.Windows.Forms.TabPage tabDevice;
        private System.Windows.Forms.RichTextBox txtLogDevice;
        private System.Windows.Forms.TabPage tabPageLog;
        private System.Windows.Forms.RichTextBox txtLogPage;
        private System.Windows.Forms.TabPage tabProd;
        private System.Windows.Forms.RichTextBox txtLogProd;
        private System.Windows.Forms.TabPage tabSettings;
        private System.Windows.Forms.RichTextBox txtLogSettings;
    }
}
