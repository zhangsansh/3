namespace WindowsFormsApp1.AlarmPages
{
    partial class CurrentAlarmUC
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
            this.panelBody = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.panelGroup = new System.Windows.Forms.Panel();
            this.lstGroup = new System.Windows.Forms.ListBox();
            this.panelGroupHead = new System.Windows.Forms.Panel();
            this.lblGroupTitle = new System.Windows.Forms.Label();
            this.panelList = new System.Windows.Forms.Panel();
            this.dgvAlarm = new System.Windows.Forms.DataGridView();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.cboLevel = new System.Windows.Forms.ComboBox();
            this.cboDevice = new System.Windows.Forms.ComboBox();
            this.cboGroup = new System.Windows.Forms.ComboBox();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnReadPlc = new System.Windows.Forms.Button();
            this.btnAck = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblPlcState = new System.Windows.Forms.Label();
            this.flowStats = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblEmergency = new System.Windows.Forms.Label();
            this.lblFault = new System.Windows.Forms.Label();
            this.lblWarning = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblState = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.timerRefresh = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.panelGroup.SuspendLayout();
            this.panelGroupHead.SuspendLayout();
            this.panelList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarm)).BeginInit();
            this.panelDetail.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.flowFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.panelStats.SuspendLayout();
            this.flowStats.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.splitMain);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 198);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
            this.panelBody.Size = new System.Drawing.Size(1200, 472);
            this.panelBody.TabIndex = 2;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(8, 4);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.panelGroup);
            this.splitMain.Panel2.Controls.Add(this.panelList);
            this.splitMain.Size = new System.Drawing.Size(1184, 476);
            this.splitMain.SplitterDistance = 268;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // panelGroup
            // 
            this.panelGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelGroup.Controls.Add(this.lstGroup);
            this.panelGroup.Controls.Add(this.panelGroupHead);
            this.panelGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGroup.Location = new System.Drawing.Point(0, 0);
            this.panelGroup.Name = "panelGroup";
            this.panelGroup.Padding = new System.Windows.Forms.Padding(1);
            this.panelGroup.Size = new System.Drawing.Size(268, 476);
            this.panelGroup.TabIndex = 0;
            // 
            // lstGroup
            // 
            this.lstGroup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstGroup.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstGroup.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lstGroup.FormattingEnabled = true;
            this.lstGroup.IntegralHeight = false;
            this.lstGroup.ItemHeight = 26;
            this.lstGroup.Location = new System.Drawing.Point(1, 29);
            this.lstGroup.Name = "lstGroup";
            this.lstGroup.Size = new System.Drawing.Size(266, 446);
            this.lstGroup.TabIndex = 1;
            // 
            // panelGroupHead
            // 
            this.panelGroupHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.panelGroupHead.Controls.Add(this.lblGroupTitle);
            this.panelGroupHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGroupHead.Location = new System.Drawing.Point(1, 1);
            this.panelGroupHead.Name = "panelGroupHead";
            this.panelGroupHead.Size = new System.Drawing.Size(266, 28);
            this.panelGroupHead.TabIndex = 0;
            // 
            // lblGroupTitle
            // 
            this.lblGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGroupTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGroupTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblGroupTitle.Location = new System.Drawing.Point(0, 0);
            this.lblGroupTitle.Name = "lblGroupTitle";
            this.lblGroupTitle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblGroupTitle.Size = new System.Drawing.Size(266, 28);
            this.lblGroupTitle.TabIndex = 0;
            this.lblGroupTitle.Text = "报警分类";
            this.lblGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelList
            // 
            this.panelList.Controls.Add(this.dgvAlarm);
            this.panelList.Controls.Add(this.panelDetail);
            this.panelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelList.Location = new System.Drawing.Point(0, 0);
            this.panelList.Name = "panelList";
            this.panelList.Size = new System.Drawing.Size(910, 476);
            this.panelList.TabIndex = 0;
            // 
            // dgvAlarm
            // 
            this.dgvAlarm.AllowUserToAddRows = false;
            this.dgvAlarm.AllowUserToDeleteRows = false;
            this.dgvAlarm.AllowUserToResizeRows = false;
            this.dgvAlarm.BackgroundColor = System.Drawing.Color.White;
            this.dgvAlarm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAlarm.ColumnHeadersHeight = 30;
            this.dgvAlarm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAlarm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAlarm.Location = new System.Drawing.Point(0, 0);
            this.dgvAlarm.MultiSelect = true;
            this.dgvAlarm.Name = "dgvAlarm";
            this.dgvAlarm.ReadOnly = true;
            this.dgvAlarm.RowHeadersVisible = false;
            this.dgvAlarm.RowTemplate.Height = 28;
            this.dgvAlarm.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlarm.Size = new System.Drawing.Size(910, 286);
            this.dgvAlarm.TabIndex = 0;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.panelDetail.Controls.Add(this.txtDetail);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDetail.Location = new System.Drawing.Point(0, 286);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(10, 4, 10, 6);
            this.panelDetail.Size = new System.Drawing.Size(910, 190);
            this.panelDetail.TabIndex = 1;
            // 
            // txtDetail
            // 
            this.txtDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.txtDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDetail.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtDetail.Location = new System.Drawing.Point(10, 30);
            this.txtDetail.Multiline = true;
            this.txtDetail.Name = "txtDetail";
            this.txtDetail.ReadOnly = true;
            this.txtDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetail.Size = new System.Drawing.Size(890, 154);
            this.txtDetail.TabIndex = 1;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(10, 4);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(890, 26);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "选中一条报警查看机台部位与处理说明";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelFilter.Controls.Add(this.flowActions);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 112);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(8, 4, 8, 2);
            this.panelFilter.Size = new System.Drawing.Size(1200, 86);
            this.panelFilter.TabIndex = 1;
            // 
            // flowFilter
            // 
            this.flowFilter.Controls.Add(this.lblFind);
            this.flowFilter.Controls.Add(this.txtFind);
            this.flowFilter.Controls.Add(this.cboLevel);
            this.flowFilter.Controls.Add(this.cboDevice);
            this.flowFilter.Controls.Add(this.cboGroup);
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Location = new System.Drawing.Point(8, 4);
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Size = new System.Drawing.Size(1184, 34);
            this.flowFilter.TabIndex = 0;
            this.flowFilter.WrapContents = false;
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.chkAuto);
            this.flowActions.Controls.Add(this.numInterval);
            this.flowActions.Controls.Add(this.btnRefresh);
            this.flowActions.Controls.Add(this.btnReadPlc);
            this.flowActions.Controls.Add(this.btnAck);
            this.flowActions.Controls.Add(this.btnCopy);
            this.flowActions.Controls.Add(this.btnExport);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowActions.Location = new System.Drawing.Point(8, 38);
            this.flowActions.Name = "flowActions";
            this.flowActions.Size = new System.Drawing.Size(1184, 46);
            this.flowActions.TabIndex = 1;
            this.flowActions.WrapContents = false;
            // 
            // lblFind
            // 
            this.lblFind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFind.Location = new System.Drawing.Point(2, 6);
            this.lblFind.Margin = new System.Windows.Forms.Padding(2, 6, 2, 4);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(38, 26);
            this.lblFind.TabIndex = 0;
            this.lblFind.Text = "查找";
            this.lblFind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFind
            // 
            this.txtFind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtFind.Location = new System.Drawing.Point(46, 6);
            this.txtFind.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(150, 25);
            this.txtFind.TabIndex = 1;
            // 
            // cboLevel
            // 
            this.cboLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLevel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboLevel.Location = new System.Drawing.Point(204, 6);
            this.cboLevel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboLevel.Name = "cboLevel";
            this.cboLevel.Size = new System.Drawing.Size(104, 25);
            this.cboLevel.TabIndex = 2;
            // 
            // cboDevice
            // 
            this.cboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboDevice.Location = new System.Drawing.Point(316, 6);
            this.cboDevice.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboDevice.Name = "cboDevice";
            this.cboDevice.Size = new System.Drawing.Size(150, 25);
            this.cboDevice.TabIndex = 3;
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboGroup.Location = new System.Drawing.Point(474, 6);
            this.cboGroup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(130, 25);
            this.cboGroup.TabIndex = 4;
            // 
            // chkAuto
            // 
            this.chkAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAuto.Location = new System.Drawing.Point(4, 41);
            this.chkAuto.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Size = new System.Drawing.Size(86, 24);
            this.chkAuto.TabIndex = 5;
            this.chkAuto.Text = "自动刷新";
            this.chkAuto.UseVisualStyleBackColor = true;
            // 
            // numInterval
            // 
            this.numInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numInterval.Location = new System.Drawing.Point(98, 41);
            this.numInterval.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.numInterval.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numInterval.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(62, 25);
            this.numInterval.TabIndex = 6;
            this.numInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInterval.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(168, 41);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(78, 27);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "刷新列表";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnReadPlc
            // 
            this.btnReadPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReadPlc.Location = new System.Drawing.Point(254, 41);
            this.btnReadPlc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.btnReadPlc.Name = "btnReadPlc";
            this.btnReadPlc.Size = new System.Drawing.Size(118, 27);
            this.btnReadPlc.TabIndex = 8;
            this.btnReadPlc.Text = "读PLC生成报警";
            this.btnReadPlc.UseVisualStyleBackColor = true;
            // 
            // btnAck
            // 
            this.btnAck.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAck.Location = new System.Drawing.Point(380, 41);
            this.btnAck.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.btnAck.Name = "btnAck";
            this.btnAck.Size = new System.Drawing.Size(92, 27);
            this.btnAck.TabIndex = 9;
            this.btnAck.Text = "确认闭环";
            this.btnAck.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            this.btnCopy.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCopy.Location = new System.Drawing.Point(480, 41);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(92, 27);
            this.btnCopy.TabIndex = 10;
            this.btnCopy.Text = "复制详情";
            this.btnCopy.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(580, 41);
            this.btnExport.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(92, 27);
            this.btnExport.TabIndex = 11;
            this.btnExport.Text = "导出清单";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.White;
            this.panelStats.Controls.Add(this.flowStats);
            this.panelStats.Controls.Add(this.lblPlcState);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 64);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.panelStats.Size = new System.Drawing.Size(1200, 48);
            this.panelStats.TabIndex = 0;
            // 
            // lblPlcState
            // 
            this.lblPlcState.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblPlcState.Location = new System.Drawing.Point(852, 4);
            this.lblPlcState.Name = "lblPlcState";
            this.lblPlcState.Size = new System.Drawing.Size(340, 40);
            this.lblPlcState.TabIndex = 1;
            this.lblPlcState.Text = "PLC：未连接";
            this.lblPlcState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowStats
            // 
            this.flowStats.Controls.Add(this.lblTotal);
            this.flowStats.Controls.Add(this.lblEmergency);
            this.flowStats.Controls.Add(this.lblFault);
            this.flowStats.Controls.Add(this.lblWarning);
            this.flowStats.Controls.Add(this.lblInfo);
            this.flowStats.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowStats.Location = new System.Drawing.Point(8, 4);
            this.flowStats.Name = "flowStats";
            this.flowStats.Size = new System.Drawing.Size(820, 40);
            this.flowStats.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTotal.Location = new System.Drawing.Point(4, 6);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 6, 18, 4);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(150, 26);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "未恢复 0 条";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEmergency
            // 
            this.lblEmergency.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblEmergency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblEmergency.Location = new System.Drawing.Point(176, 6);
            this.lblEmergency.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblEmergency.Name = "lblEmergency";
            this.lblEmergency.Size = new System.Drawing.Size(124, 26);
            this.lblEmergency.TabIndex = 1;
            this.lblEmergency.Text = "紧急停机 0";
            this.lblEmergency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFault
            // 
            this.lblFault.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFault.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(78)))), ((int)(((byte)(0)))));
            this.lblFault.Location = new System.Drawing.Point(318, 6);
            this.lblFault.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblFault.Name = "lblFault";
            this.lblFault.Size = new System.Drawing.Size(96, 26);
            this.lblFault.TabIndex = 2;
            this.lblFault.Text = "故障 0";
            this.lblFault.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWarning
            // 
            this.lblWarning.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(122)))), ((int)(((byte)(0)))));
            this.lblWarning.Location = new System.Drawing.Point(432, 6);
            this.lblWarning.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(96, 26);
            this.lblWarning.TabIndex = 3;
            this.lblWarning.Text = "警告 0";
            this.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(78)))), ((int)(((byte)(156)))));
            this.lblInfo.Location = new System.Drawing.Point(546, 6);
            this.lblInfo.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(96, 26);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "提示 0";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblSummary);
            this.panelStatus.Controls.Add(this.lblState);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 670);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.panelStatus.Size = new System.Drawing.Size(1200, 30);
            this.panelStatus.TabIndex = 3;
            // 
            // lblState
            // 
            this.lblState.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblState.Location = new System.Drawing.Point(8, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(520, 30);
            this.lblState.TabIndex = 0;
            this.lblState.Text = "就绪";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummary.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblSummary.Location = new System.Drawing.Point(528, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(664, 30);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "—";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.panelHeader.TabIndex = 4;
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
            this.labelTitle.Text = "当前报警";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.labelDescription.Text = "未恢复的实时报警：左边按部位 / 等级 / 设备分类，点报警看机台部位与处理说明，读 PLC 的 DB 块自动生成与恢复记录，选中可确认闭环";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerRefresh
            // 
            this.timerRefresh.Interval = 5000;
            // 
            // CurrentAlarmUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelStatus);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "CurrentAlarmUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelBody.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelGroup.ResumeLayout(false);
            this.panelGroupHead.ResumeLayout(false);
            this.panelList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarm)).EndInit();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.flowActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.flowStats.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        /// <summary>主内容区（Dock=Fill）：左分类 + 右列表 / 详情</summary>
        private System.Windows.Forms.Panel panelBody;

        /// <summary>左右分栏：左=报警分类，右=未恢复列表 + 详情</summary>
        private System.Windows.Forms.SplitContainer splitMain;

        /// <summary>左：报警分类列表（按部位 / 等级 / 设备切换）</summary>
        private System.Windows.Forms.Panel panelGroup;
        private System.Windows.Forms.Panel panelGroupHead;
        private System.Windows.Forms.Label lblGroupTitle;
        private System.Windows.Forms.ListBox lstGroup;

        /// <summary>右：列表 + 详情</summary>
        private System.Windows.Forms.Panel panelList;
        private System.Windows.Forms.DataGridView dgvAlarm;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.TextBox txtDetail;

        /// <summary>查询与操作条</summary>
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.ComboBox cboLevel;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.ComboBox cboGroup;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnReadPlc;
        private System.Windows.Forms.Button btnAck;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnExport;

        /// <summary>顶部统计条</summary>
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.FlowLayoutPanel flowStats;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblEmergency;
        private System.Windows.Forms.Label lblFault;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblPlcState;

        /// <summary>底部状态条</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblSummary;

        /// <summary>标题栏</summary>
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDescription;

        /// <summary>自动刷新定时器</summary>
        private System.Windows.Forms.Timer timerRefresh;

        /// <summary>控件提示</summary>
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
