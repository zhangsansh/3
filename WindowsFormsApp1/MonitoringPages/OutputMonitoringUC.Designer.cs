namespace WindowsFormsApp1.MonitoringPages
{
    partial class OutputMonitoringUC
    {
        /// <summary>设计器容器：承载 timerRefresh 等非可视组件</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理正在使用的资源</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改此方法的内容。
        ///
        /// 布局结构（全部基础控件，无表格、无自绘）：
        ///   panelHeader    顶部标题栏（labelTitle / labelDescription）
        ///   panelContent
        ///     ├ tableKpi     5 张 KPI 卡片（panelKpi1..5）
        ///     ├ panelToolbar 搜索 / 分组 / 状态筛选 + 采集设置 + 操作按钮
        ///     └ splitContent 左：点位卡片容器 flowCards；右：运行日志 listViewLog
        ///   panelStatus    底部状态栏（lblStatus / lblHint）
        ///
        /// 说明：具体点位的卡片（名称标签、状态灯、监控开关按钮）不在这里静态摆放，
        ///       由 OutputMonitoringUC.cs 里的 PointCard 按 tb_plc_point 的记录动态生成，
        ///       这样点位增减、换 PLC 都不用改设计器。
        ///       本文件不挂任何事件，事件统一在 OutputMonitoringUC.cs 的 WireEvents() 里挂，
        ///       避免设计器与逻辑文件互相引用造成「未包含 xxx 的定义」。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.splitContent = new System.Windows.Forms.SplitContainer();
            this.panelCards = new System.Windows.Forms.Panel();
            this.flowCards = new System.Windows.Forms.FlowLayoutPanel();
            this.panelCardsHeader = new System.Windows.Forms.Panel();
            this.lblCardsHint = new System.Windows.Forms.Label();
            this.lblCardsTitle = new System.Windows.Forms.Label();
            this.panelLog = new System.Windows.Forms.Panel();
            this.listViewLog = new System.Windows.Forms.ListView();
            this.colLogTime = new System.Windows.Forms.ColumnHeader();
            this.colLogLevel = new System.Windows.Forms.ColumnHeader();
            this.colLogMessage = new System.Windows.Forms.ColumnHeader();
            this.panelLogHeader = new System.Windows.Forms.Panel();
            this.flowLogActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnExportLog = new System.Windows.Forms.Button();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.lblGroup = new System.Windows.Forms.Label();
            this.cboGroup = new System.Windows.Forms.ComboBox();
            this.lblState = new System.Windows.Forms.Label();
            this.cboState = new System.Windows.Forms.ComboBox();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblIntervalUnit = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnAllMonitor = new System.Windows.Forms.Button();
            this.btnAllPause = new System.Windows.Forms.Button();
            this.tableKpi = new System.Windows.Forms.TableLayoutPanel();
            this.panelKpi1 = new System.Windows.Forms.Panel();
            this.lblKpiValue1 = new System.Windows.Forms.Label();
            this.lblKpiCaption1 = new System.Windows.Forms.Label();
            this.panelKpi2 = new System.Windows.Forms.Panel();
            this.lblKpiValue2 = new System.Windows.Forms.Label();
            this.lblKpiCaption2 = new System.Windows.Forms.Label();
            this.panelKpi3 = new System.Windows.Forms.Panel();
            this.lblKpiValue3 = new System.Windows.Forms.Label();
            this.lblKpiCaption3 = new System.Windows.Forms.Label();
            this.panelKpi4 = new System.Windows.Forms.Panel();
            this.lblKpiValue4 = new System.Windows.Forms.Label();
            this.lblKpiCaption4 = new System.Windows.Forms.Label();
            this.panelKpi5 = new System.Windows.Forms.Panel();
            this.lblKpiValue5 = new System.Windows.Forms.Label();
            this.lblKpiCaption5 = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.timerRefresh = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContent)).BeginInit();
            this.splitContent.Panel1.SuspendLayout();
            this.splitContent.Panel2.SuspendLayout();
            this.splitContent.SuspendLayout();
            this.panelCards.SuspendLayout();
            this.panelCardsHeader.SuspendLayout();
            this.panelLog.SuspendLayout();
            this.panelLogHeader.SuspendLayout();
            this.flowLogActions.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.tableKpi.SuspendLayout();
            this.panelKpi1.SuspendLayout();
            this.panelKpi2.SuspendLayout();
            this.panelKpi3.SuspendLayout();
            this.panelKpi4.SuspendLayout();
            this.panelKpi5.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.labelDescription);
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 62);
            this.panelHeader.TabIndex = 0;
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(142)))));
            this.labelDescription.Location = new System.Drawing.Point(18, 38);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(604, 17);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "PLC 输出点位 / 执行机构实时动作状态：绿色正常、红色异常；每个信号一张卡片，按钮可单独开关监控";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTitle.Location = new System.Drawing.Point(16, 8);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(88, 25);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "输出监控";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelContent.Controls.Add(this.splitContent);
            this.panelContent.Controls.Add(this.panelToolbar);
            this.panelContent.Controls.Add(this.tableKpi);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 62);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 610);
            this.panelContent.TabIndex = 1;
            // 
            // splitContent
            // 
            this.splitContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContent.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContent.Location = new System.Drawing.Point(12, 142);
            this.splitContent.Name = "splitContent";
            // 
            // splitContent.Panel1
            // 
            this.splitContent.Panel1.Controls.Add(this.panelCards);
            this.splitContent.Panel1MinSize = 420;
            // 
            // splitContent.Panel2
            // 
            this.splitContent.Panel2.Controls.Add(this.panelLog);
            this.splitContent.Panel2MinSize = 300;
            this.splitContent.Size = new System.Drawing.Size(1176, 456);
            this.splitContent.SplitterDistance = 800;
            this.splitContent.SplitterWidth = 10;
            this.splitContent.TabIndex = 2;
            // 
            // panelCards
            // 
            this.panelCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelCards.Controls.Add(this.flowCards);
            this.panelCards.Controls.Add(this.panelCardsHeader);
            this.panelCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCards.Location = new System.Drawing.Point(0, 0);
            this.panelCards.Name = "panelCards";
            this.panelCards.Size = new System.Drawing.Size(800, 456);
            this.panelCards.TabIndex = 0;
            // 
            // flowCards
            // 
            this.flowCards.AutoScroll = true;
            this.flowCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCards.Location = new System.Drawing.Point(0, 34);
            this.flowCards.Name = "flowCards";
            this.flowCards.Padding = new System.Windows.Forms.Padding(4, 2, 4, 4);
            this.flowCards.Size = new System.Drawing.Size(800, 422);
            this.flowCards.TabIndex = 1;
            // 
            // panelCardsHeader
            // 
            this.panelCardsHeader.Controls.Add(this.lblCardsHint);
            this.panelCardsHeader.Controls.Add(this.lblCardsTitle);
            this.panelCardsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCardsHeader.Location = new System.Drawing.Point(0, 0);
            this.panelCardsHeader.Name = "panelCardsHeader";
            this.panelCardsHeader.Size = new System.Drawing.Size(800, 34);
            this.panelCardsHeader.TabIndex = 0;
            // 
            // lblCardsHint
            // 
            this.lblCardsHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCardsHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblCardsHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(154)))), ((int)(((byte)(160)))));
            this.lblCardsHint.Location = new System.Drawing.Point(300, 8);
            this.lblCardsHint.Name = "lblCardsHint";
            this.lblCardsHint.Size = new System.Drawing.Size(494, 18);
            this.lblCardsHint.TabIndex = 1;
            this.lblCardsHint.Text = "绿=动作中/正常　红=异常　灰=未动作/已暂停　｜　点卡片右上角按钮可暂停或恢复该路采集";
            this.lblCardsHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCardsTitle
            // 
            this.lblCardsTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblCardsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblCardsTitle.Location = new System.Drawing.Point(4, 6);
            this.lblCardsTitle.Name = "lblCardsTitle";
            this.lblCardsTitle.Size = new System.Drawing.Size(220, 22);
            this.lblCardsTitle.TabIndex = 0;
            this.lblCardsTitle.Text = "输出点位监控面板";
            this.lblCardsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelLog
            // 
            this.panelLog.BackColor = System.Drawing.Color.White;
            this.panelLog.Controls.Add(this.listViewLog);
            this.panelLog.Controls.Add(this.panelLogHeader);
            this.panelLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLog.Location = new System.Drawing.Point(0, 0);
            this.panelLog.Name = "panelLog";
            this.panelLog.Size = new System.Drawing.Size(366, 456);
            this.panelLog.TabIndex = 0;
            // 
            // listViewLog
            // 
            this.listViewLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colLogTime,
            this.colLogLevel,
            this.colLogMessage});
            this.listViewLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewLog.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listViewLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(50)))), ((int)(((byte)(54)))));
            this.listViewLog.FullRowSelect = true;
            this.listViewLog.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewLog.HideSelection = false;
            this.listViewLog.Location = new System.Drawing.Point(0, 34);
            this.listViewLog.MultiSelect = false;
            this.listViewLog.Name = "listViewLog";
            this.listViewLog.Size = new System.Drawing.Size(366, 422);
            this.listViewLog.TabIndex = 1;
            this.listViewLog.UseCompatibleStateImageBehavior = false;
            this.listViewLog.View = System.Windows.Forms.View.Details;
            // 
            // colLogTime
            // 
            this.colLogTime.Text = "时间";
            this.colLogTime.Width = 62;
            // 
            // colLogLevel
            // 
            this.colLogLevel.Text = "级别";
            this.colLogLevel.Width = 48;
            // 
            // colLogMessage
            // 
            this.colLogMessage.Text = "内容";
            this.colLogMessage.Width = 250;
            // 
            // panelLogHeader
            // 
            this.panelLogHeader.Controls.Add(this.flowLogActions);
            this.panelLogHeader.Controls.Add(this.lblLogTitle);
            this.panelLogHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogHeader.Location = new System.Drawing.Point(0, 0);
            this.panelLogHeader.Name = "panelLogHeader";
            this.panelLogHeader.Size = new System.Drawing.Size(366, 34);
            this.panelLogHeader.TabIndex = 0;
            // 
            // flowLogActions
            // 
            this.flowLogActions.Controls.Add(this.btnClearLog);
            this.flowLogActions.Controls.Add(this.btnExportLog);
            this.flowLogActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowLogActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLogActions.Location = new System.Drawing.Point(188, 0);
            this.flowLogActions.Margin = new System.Windows.Forms.Padding(0);
            this.flowLogActions.Name = "flowLogActions";
            this.flowLogActions.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.flowLogActions.Size = new System.Drawing.Size(178, 34);
            this.flowLogActions.TabIndex = 1;
            this.flowLogActions.WrapContents = false;
            // 
            // btnClearLog
            // 
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnClearLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(225)))), ((int)(((byte)(230)))));
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClearLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.btnClearLog.Location = new System.Drawing.Point(108, 5);
            this.btnClearLog.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(64, 24);
            this.btnClearLog.TabIndex = 0;
            this.btnClearLog.Text = "清空";
            this.btnClearLog.UseVisualStyleBackColor = false;
            // 
            // btnExportLog
            // 
            this.btnExportLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnExportLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(225)))), ((int)(((byte)(230)))));
            this.btnExportLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportLog.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExportLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.btnExportLog.Location = new System.Drawing.Point(30, 5);
            this.btnExportLog.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnExportLog.Name = "btnExportLog";
            this.btnExportLog.Size = new System.Drawing.Size(72, 24);
            this.btnExportLog.TabIndex = 1;
            this.btnExportLog.Text = "导出日志";
            this.btnExportLog.UseVisualStyleBackColor = false;
            // 
            // lblLogTitle
            // 
            this.lblLogTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblLogTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblLogTitle.Location = new System.Drawing.Point(0, 0);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(160, 34);
            this.lblLogTitle.TabIndex = 0;
            this.lblLogTitle.Text = "运行日志";
            this.lblLogTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelToolbar
            // 
            this.panelToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelToolbar.Controls.Add(this.flowToolbar);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(12, 96);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1176, 46);
            this.panelToolbar.TabIndex = 1;
            // 
            // flowToolbar
            // 
            this.flowToolbar.Controls.Add(this.lblKeyword);
            this.flowToolbar.Controls.Add(this.txtKeyword);
            this.flowToolbar.Controls.Add(this.lblGroup);
            this.flowToolbar.Controls.Add(this.cboGroup);
            this.flowToolbar.Controls.Add(this.lblState);
            this.flowToolbar.Controls.Add(this.cboState);
            this.flowToolbar.Controls.Add(this.chkAuto);
            this.flowToolbar.Controls.Add(this.lblInterval);
            this.flowToolbar.Controls.Add(this.numInterval);
            this.flowToolbar.Controls.Add(this.lblIntervalUnit);
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnReload);
            this.flowToolbar.Controls.Add(this.btnAllMonitor);
            this.flowToolbar.Controls.Add(this.btnAllPause);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowToolbar.Location = new System.Drawing.Point(0, 0);
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(2, 8, 0, 0);
            this.flowToolbar.Size = new System.Drawing.Size(1176, 46);
            this.flowToolbar.TabIndex = 0;
            this.flowToolbar.WrapContents = false;
            // 
            // lblKeyword
            // 
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKeyword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.lblKeyword.Location = new System.Drawing.Point(2, 16);
            this.lblKeyword.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(32, 17);
            this.lblKeyword.TabIndex = 0;
            this.lblKeyword.Text = "搜索";
            // 
            // txtKeyword
            // 
            this.txtKeyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKeyword.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtKeyword.Location = new System.Drawing.Point(38, 8);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(150, 23);
            this.txtKeyword.TabIndex = 1;
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.lblGroup.Location = new System.Drawing.Point(198, 16);
            this.lblGroup.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(32, 17);
            this.lblGroup.TabIndex = 2;
            this.lblGroup.Text = "分组";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboGroup.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(234, 8);
            this.cboGroup.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(118, 25);
            this.cboGroup.TabIndex = 3;
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.lblState.Location = new System.Drawing.Point(362, 16);
            this.lblState.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(32, 17);
            this.lblState.TabIndex = 4;
            this.lblState.Text = "状态";
            // 
            // cboState
            // 
            this.cboState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboState.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboState.FormattingEnabled = true;
            this.cboState.Location = new System.Drawing.Point(398, 8);
            this.cboState.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboState.Name = "cboState";
            this.cboState.Size = new System.Drawing.Size(108, 25);
            this.cboState.TabIndex = 5;
            // 
            // chkAuto
            // 
            this.chkAuto.AutoSize = true;
            this.chkAuto.Checked = true;
            this.chkAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAuto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(66)))), ((int)(((byte)(72)))));
            this.chkAuto.Location = new System.Drawing.Point(516, 15);
            this.chkAuto.Margin = new System.Windows.Forms.Padding(0, 7, 10, 0);
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Size = new System.Drawing.Size(75, 21);
            this.chkAuto.TabIndex = 6;
            this.chkAuto.Text = "自动采集";
            this.chkAuto.UseVisualStyleBackColor = true;
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblInterval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.lblInterval.Location = new System.Drawing.Point(601, 16);
            this.lblInterval.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(32, 17);
            this.lblInterval.TabIndex = 7;
            this.lblInterval.Text = "周期";
            // 
            // numInterval
            // 
            this.numInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numInterval.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numInterval.Location = new System.Drawing.Point(637, 9);
            this.numInterval.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.numInterval.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(62, 23);
            this.numInterval.TabIndex = 8;
            this.numInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInterval.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lblIntervalUnit
            // 
            this.lblIntervalUnit.AutoSize = true;
            this.lblIntervalUnit.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblIntervalUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(154)))), ((int)(((byte)(160)))));
            this.lblIntervalUnit.Location = new System.Drawing.Point(703, 16);
            this.lblIntervalUnit.Margin = new System.Windows.Forms.Padding(0, 8, 14, 0);
            this.lblIntervalUnit.Name = "lblIntervalUnit";
            this.lblIntervalUnit.Size = new System.Drawing.Size(22, 17);
            this.lblIntervalUnit.TabIndex = 9;
            this.lblIntervalUnit.Text = "ms";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(739, 8);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(84, 28);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "立即刷新";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnReload
            // 
            this.btnReload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnReload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.btnReload.Location = new System.Drawing.Point(831, 8);
            this.btnReload.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(88, 28);
            this.btnReload.TabIndex = 11;
            this.btnReload.Text = "重新载入";
            this.btnReload.UseVisualStyleBackColor = false;
            // 
            // btnAllMonitor
            // 
            this.btnAllMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnAllMonitor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.btnAllMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllMonitor.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAllMonitor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.btnAllMonitor.Location = new System.Drawing.Point(927, 8);
            this.btnAllMonitor.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAllMonitor.Name = "btnAllMonitor";
            this.btnAllMonitor.Size = new System.Drawing.Size(84, 28);
            this.btnAllMonitor.TabIndex = 12;
            this.btnAllMonitor.Text = "全部监控";
            this.btnAllMonitor.UseVisualStyleBackColor = false;
            // 
            // btnAllPause
            // 
            this.btnAllPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnAllPause.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.btnAllPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllPause.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAllPause.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(105)))));
            this.btnAllPause.Location = new System.Drawing.Point(1019, 8);
            this.btnAllPause.Margin = new System.Windows.Forms.Padding(0);
            this.btnAllPause.Name = "btnAllPause";
            this.btnAllPause.Size = new System.Drawing.Size(84, 28);
            this.btnAllPause.TabIndex = 13;
            this.btnAllPause.Text = "全部暂停";
            this.btnAllPause.UseVisualStyleBackColor = false;
            // 
            // tableKpi
            // 
            this.tableKpi.ColumnCount = 5;
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.Controls.Add(this.panelKpi1, 0, 0);
            this.tableKpi.Controls.Add(this.panelKpi2, 1, 0);
            this.tableKpi.Controls.Add(this.panelKpi3, 2, 0);
            this.tableKpi.Controls.Add(this.panelKpi4, 3, 0);
            this.tableKpi.Controls.Add(this.panelKpi5, 4, 0);
            this.tableKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableKpi.Location = new System.Drawing.Point(12, 12);
            this.tableKpi.Name = "tableKpi";
            this.tableKpi.RowCount = 1;
            this.tableKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableKpi.Size = new System.Drawing.Size(1176, 84);
            this.tableKpi.TabIndex = 0;
            // 
            // panelKpi1
            // 
            this.panelKpi1.BackColor = System.Drawing.Color.White;
            this.panelKpi1.Controls.Add(this.lblKpiValue1);
            this.panelKpi1.Controls.Add(this.lblKpiCaption1);
            this.panelKpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi1.Location = new System.Drawing.Point(0, 0);
            this.panelKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelKpi1.Name = "panelKpi1";
            this.panelKpi1.Size = new System.Drawing.Size(225, 84);
            this.panelKpi1.TabIndex = 0;
            // 
            // lblKpiValue1
            // 
            this.lblKpiValue1.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblKpiValue1.Location = new System.Drawing.Point(12, 32);
            this.lblKpiValue1.Name = "lblKpiValue1";
            this.lblKpiValue1.Size = new System.Drawing.Size(200, 38);
            this.lblKpiValue1.TabIndex = 1;
            this.lblKpiValue1.Text = "-";
            this.lblKpiValue1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiCaption1
            // 
            this.lblKpiCaption1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.lblKpiCaption1.Location = new System.Drawing.Point(12, 10);
            this.lblKpiCaption1.Name = "lblKpiCaption1";
            this.lblKpiCaption1.Size = new System.Drawing.Size(200, 18);
            this.lblKpiCaption1.TabIndex = 0;
            this.lblKpiCaption1.Text = "点位总数";
            this.lblKpiCaption1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi2
            // 
            this.panelKpi2.BackColor = System.Drawing.Color.White;
            this.panelKpi2.Controls.Add(this.lblKpiValue2);
            this.panelKpi2.Controls.Add(this.lblKpiCaption2);
            this.panelKpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi2.Location = new System.Drawing.Point(235, 0);
            this.panelKpi2.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelKpi2.Name = "panelKpi2";
            this.panelKpi2.Size = new System.Drawing.Size(225, 84);
            this.panelKpi2.TabIndex = 1;
            // 
            // lblKpiValue2
            // 
            this.lblKpiValue2.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblKpiValue2.Location = new System.Drawing.Point(12, 32);
            this.lblKpiValue2.Name = "lblKpiValue2";
            this.lblKpiValue2.Size = new System.Drawing.Size(200, 38);
            this.lblKpiValue2.TabIndex = 1;
            this.lblKpiValue2.Text = "-";
            this.lblKpiValue2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiCaption2
            // 
            this.lblKpiCaption2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.lblKpiCaption2.Location = new System.Drawing.Point(12, 10);
            this.lblKpiCaption2.Name = "lblKpiCaption2";
            this.lblKpiCaption2.Size = new System.Drawing.Size(200, 18);
            this.lblKpiCaption2.TabIndex = 0;
            this.lblKpiCaption2.Text = "监控中";
            this.lblKpiCaption2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi3
            // 
            this.panelKpi3.BackColor = System.Drawing.Color.White;
            this.panelKpi3.Controls.Add(this.lblKpiValue3);
            this.panelKpi3.Controls.Add(this.lblKpiCaption3);
            this.panelKpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi3.Location = new System.Drawing.Point(470, 0);
            this.panelKpi3.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelKpi3.Name = "panelKpi3";
            this.panelKpi3.Size = new System.Drawing.Size(225, 84);
            this.panelKpi3.TabIndex = 2;
            // 
            // lblKpiValue3
            // 
            this.lblKpiValue3.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblKpiValue3.Location = new System.Drawing.Point(12, 32);
            this.lblKpiValue3.Name = "lblKpiValue3";
            this.lblKpiValue3.Size = new System.Drawing.Size(200, 38);
            this.lblKpiValue3.TabIndex = 1;
            this.lblKpiValue3.Text = "-";
            this.lblKpiValue3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiCaption3
            // 
            this.lblKpiCaption3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.lblKpiCaption3.Location = new System.Drawing.Point(12, 10);
            this.lblKpiCaption3.Name = "lblKpiCaption3";
            this.lblKpiCaption3.Size = new System.Drawing.Size(200, 18);
            this.lblKpiCaption3.TabIndex = 0;
            this.lblKpiCaption3.Text = "正常";
            this.lblKpiCaption3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi4
            // 
            this.panelKpi4.BackColor = System.Drawing.Color.White;
            this.panelKpi4.Controls.Add(this.lblKpiValue4);
            this.panelKpi4.Controls.Add(this.lblKpiCaption4);
            this.panelKpi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi4.Location = new System.Drawing.Point(705, 0);
            this.panelKpi4.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelKpi4.Name = "panelKpi4";
            this.panelKpi4.Size = new System.Drawing.Size(225, 84);
            this.panelKpi4.TabIndex = 3;
            // 
            // lblKpiValue4
            // 
            this.lblKpiValue4.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.lblKpiValue4.Location = new System.Drawing.Point(12, 32);
            this.lblKpiValue4.Name = "lblKpiValue4";
            this.lblKpiValue4.Size = new System.Drawing.Size(200, 38);
            this.lblKpiValue4.TabIndex = 1;
            this.lblKpiValue4.Text = "-";
            this.lblKpiValue4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiCaption4
            // 
            this.lblKpiCaption4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.lblKpiCaption4.Location = new System.Drawing.Point(12, 10);
            this.lblKpiCaption4.Name = "lblKpiCaption4";
            this.lblKpiCaption4.Size = new System.Drawing.Size(200, 18);
            this.lblKpiCaption4.TabIndex = 0;
            this.lblKpiCaption4.Text = "异常";
            this.lblKpiCaption4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi5
            // 
            this.panelKpi5.BackColor = System.Drawing.Color.White;
            this.panelKpi5.Controls.Add(this.lblKpiValue5);
            this.panelKpi5.Controls.Add(this.lblKpiCaption5);
            this.panelKpi5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi5.Location = new System.Drawing.Point(940, 0);
            this.panelKpi5.Margin = new System.Windows.Forms.Padding(0);
            this.panelKpi5.Name = "panelKpi5";
            this.panelKpi5.Size = new System.Drawing.Size(236, 84);
            this.panelKpi5.TabIndex = 4;
            // 
            // lblKpiValue5
            // 
            this.lblKpiValue5.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.lblKpiValue5.Location = new System.Drawing.Point(12, 32);
            this.lblKpiValue5.Name = "lblKpiValue5";
            this.lblKpiValue5.Size = new System.Drawing.Size(210, 38);
            this.lblKpiValue5.TabIndex = 1;
            this.lblKpiValue5.Text = "-";
            this.lblKpiValue5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiCaption5
            // 
            this.lblKpiCaption5.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.lblKpiCaption5.Location = new System.Drawing.Point(12, 10);
            this.lblKpiCaption5.Name = "lblKpiCaption5";
            this.lblKpiCaption5.Size = new System.Drawing.Size(210, 18);
            this.lblKpiCaption5.TabIndex = 0;
            this.lblKpiCaption5.Text = "今日事件（数据库）";
            this.lblKpiCaption5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.White;
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblHint);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 672);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1200, 28);
            this.panelStatus.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(826, 28);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "等待采集";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(154)))), ((int)(((byte)(160)))));
            this.lblHint.Location = new System.Drawing.Point(826, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.lblHint.Size = new System.Drawing.Size(374, 28);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "事件日志表 tb_monitor_output_log";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerRefresh
            // 
            this.timerRefresh.Interval = 1000;
            // 
            // OutputMonitoringUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelStatus);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "OutputMonitoringUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.splitContent.Panel1.ResumeLayout(false);
            this.splitContent.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContent)).EndInit();
            this.splitContent.ResumeLayout(false);
            this.panelCards.ResumeLayout(false);
            this.panelCardsHeader.ResumeLayout(false);
            this.panelLog.ResumeLayout(false);
            this.panelLogHeader.ResumeLayout(false);
            this.flowLogActions.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.tableKpi.ResumeLayout(false);
            this.panelKpi1.ResumeLayout(false);
            this.panelKpi2.ResumeLayout(false);
            this.panelKpi3.ResumeLayout(false);
            this.panelKpi4.ResumeLayout(false);
            this.panelKpi5.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.TableLayoutPanel tableKpi;
        private System.Windows.Forms.Panel panelKpi1;
        private System.Windows.Forms.Label lblKpiCaption1;
        private System.Windows.Forms.Label lblKpiValue1;
        private System.Windows.Forms.Panel panelKpi2;
        private System.Windows.Forms.Label lblKpiCaption2;
        private System.Windows.Forms.Label lblKpiValue2;
        private System.Windows.Forms.Panel panelKpi3;
        private System.Windows.Forms.Label lblKpiCaption3;
        private System.Windows.Forms.Label lblKpiValue3;
        private System.Windows.Forms.Panel panelKpi4;
        private System.Windows.Forms.Label lblKpiCaption4;
        private System.Windows.Forms.Label lblKpiValue4;
        private System.Windows.Forms.Panel panelKpi5;
        private System.Windows.Forms.Label lblKpiCaption5;
        private System.Windows.Forms.Label lblKpiValue5;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.ComboBox cboGroup;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.ComboBox cboState;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Label lblIntervalUnit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAllMonitor;
        private System.Windows.Forms.Button btnAllPause;
        private System.Windows.Forms.SplitContainer splitContent;
        private System.Windows.Forms.Panel panelCards;
        private System.Windows.Forms.Panel panelCardsHeader;
        private System.Windows.Forms.Label lblCardsTitle;
        private System.Windows.Forms.Label lblCardsHint;
        private System.Windows.Forms.FlowLayoutPanel flowCards;
        private System.Windows.Forms.Panel panelLog;
        private System.Windows.Forms.Panel panelLogHeader;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.FlowLayoutPanel flowLogActions;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnExportLog;
        private System.Windows.Forms.ListView listViewLog;
        private System.Windows.Forms.ColumnHeader colLogTime;
        private System.Windows.Forms.ColumnHeader colLogLevel;
        private System.Windows.Forms.ColumnHeader colLogMessage;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Timer timerRefresh;
    }
}
