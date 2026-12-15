namespace WindowsFormsApp1.AlarmPages
{
    partial class AlarmHistoryUC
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
            this.tabLog = new System.Windows.Forms.TabControl();
            this.tabPageTable = new System.Windows.Forms.TabPage();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.tabPageText = new System.Windows.Forms.TabPage();
            this.txtLogText = new System.Windows.Forms.RichTextBox();
            this.panelFind = new System.Windows.Forms.Panel();
            this.flowFind = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.btnFindPrev = new System.Windows.Forms.Button();
            this.btnFindNext = new System.Windows.Forms.Button();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.flowDetail = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAck = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblState = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblPlcState = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblRange = new System.Windows.Forms.Label();
            this.cboRange = new System.Windows.Forms.ComboBox();
            this.lblDevice = new System.Windows.Forms.Label();
            this.cboDevice = new System.Windows.Forms.ComboBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.cboLevel = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnSyncPlc = new System.Windows.Forms.Button();
            this.chkWatch = new System.Windows.Forms.CheckBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.tabPageTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.tabPageText.SuspendLayout();
            this.panelFind.SuspendLayout();
            this.flowFind.SuspendLayout();
            this.panelDetail.SuspendLayout();
            this.flowDetail.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.flowStatus.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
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
            this.panelHeader.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.panelHeader.Size = new System.Drawing.Size(1200, 64);
            this.panelHeader.TabIndex = 0;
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
            this.labelTitle.Text = "报警历史";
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
            this.labelDescription.Text = "报警历史：按时间 / 设备 / 报警码查询历史报警记录，可按日志表格或日志文本查看、查找、导出；PLC 报警点触发时自动生成记录（tb_alarm）。";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.tabLog);
            this.panelContent.Controls.Add(this.panelDetail);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Controls.Add(this.panelFilter);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(16);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(16, 16);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.panelFilter.Size = new System.Drawing.Size(1168, 88);
            this.panelFilter.TabIndex = 0;
            // 
            // flowFilter
            // 
            // 查询条件统一放在流式布局里：窗口缩放、字体放大时控件按行折行，不会互相压住
            this.flowFilter.AutoScroll = true;
            this.flowFilter.Controls.Add(this.lblTime);
            this.flowFilter.Controls.Add(this.dtpFrom);
            this.flowFilter.Controls.Add(this.lblTo);
            this.flowFilter.Controls.Add(this.dtpTo);
            this.flowFilter.Controls.Add(this.lblRange);
            this.flowFilter.Controls.Add(this.cboRange);
            this.flowFilter.Controls.Add(this.lblDevice);
            this.flowFilter.Controls.Add(this.cboDevice);
            this.flowFilter.Controls.Add(this.lblCode);
            this.flowFilter.Controls.Add(this.txtCode);
            this.flowFilter.Controls.Add(this.lblLevel);
            this.flowFilter.Controls.Add(this.cboLevel);
            this.flowFilter.Controls.Add(this.lblStatus);
            this.flowFilter.Controls.Add(this.cboStatus);
            this.flowFilter.Controls.Add(this.btnQuery);
            this.flowFilter.Controls.Add(this.btnReset);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.Controls.Add(this.btnSyncPlc);
            this.flowFilter.Controls.Add(this.chkWatch);
            this.flowFilter.Controls.Add(this.lblInterval);
            this.flowFilter.Controls.Add(this.numInterval);
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFilter.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowFilter.Location = new System.Drawing.Point(0, 0);
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Size = new System.Drawing.Size(1168, 82);
            this.flowFilter.TabIndex = 0;
            this.flowFilter.WrapContents = true;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(4, 11);
            this.lblTime.Margin = new System.Windows.Forms.Padding(2, 11, 2, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(44, 18);
            this.lblTime.TabIndex = 0;
            this.lblTime.Text = "时间：";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(52, 6);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ShowUpDown = true;
            this.dtpFrom.Size = new System.Drawing.Size(156, 25);
            this.dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(214, 11);
            this.lblTo.Margin = new System.Windows.Forms.Padding(6, 11, 2, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(20, 18);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "至";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(236, 6);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ShowUpDown = true;
            this.dtpTo.Size = new System.Drawing.Size(156, 25);
            this.dtpTo.TabIndex = 3;
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Location = new System.Drawing.Point(408, 11);
            this.lblRange.Margin = new System.Windows.Forms.Padding(16, 11, 2, 0);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(44, 18);
            this.lblRange.TabIndex = 4;
            this.lblRange.Text = "范围：";
            // 
            // cboRange
            // 
            this.cboRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRange.FormattingEnabled = true;
            this.cboRange.Location = new System.Drawing.Point(454, 6);
            this.cboRange.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboRange.Name = "cboRange";
            this.cboRange.Size = new System.Drawing.Size(104, 26);
            this.cboRange.TabIndex = 5;
            // 
            // lblDevice
            // 
            this.lblDevice.AutoSize = true;
            this.lblDevice.Location = new System.Drawing.Point(574, 11);
            this.lblDevice.Margin = new System.Windows.Forms.Padding(16, 11, 2, 0);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(44, 18);
            this.lblDevice.TabIndex = 6;
            this.lblDevice.Text = "设备：";
            // 
            // cboDevice
            // 
            this.cboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDevice.FormattingEnabled = true;
            this.cboDevice.Location = new System.Drawing.Point(620, 6);
            this.cboDevice.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboDevice.Name = "cboDevice";
            this.cboDevice.Size = new System.Drawing.Size(160, 26);
            this.cboDevice.TabIndex = 7;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(796, 11);
            this.lblCode.Margin = new System.Windows.Forms.Padding(16, 11, 2, 0);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(56, 18);
            this.lblCode.TabIndex = 8;
            this.lblCode.Text = "报警码：";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(854, 6);
            this.txtCode.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(150, 25);
            this.txtCode.TabIndex = 9;
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(4, 50);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(2, 11, 2, 0);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(44, 18);
            this.lblLevel.TabIndex = 10;
            this.lblLevel.Text = "等级：";
            // 
            // cboLevel
            // 
            this.cboLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLevel.FormattingEnabled = true;
            this.cboLevel.Location = new System.Drawing.Point(50, 45);
            this.cboLevel.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboLevel.Name = "cboLevel";
            this.cboLevel.Size = new System.Drawing.Size(108, 26);
            this.cboLevel.TabIndex = 11;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(170, 50);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(12, 11, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 18);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "状态：";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(216, 45);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(108, 26);
            this.cboStatus.TabIndex = 13;
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(340, 43);
            this.btnQuery.Margin = new System.Windows.Forms.Padding(16, 4, 0, 0);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(78, 30);
            this.btnQuery.TabIndex = 14;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(426, 43);
            this.btnReset.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(78, 30);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "重置";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(512, 43);
            this.btnExport.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(92, 30);
            this.btnExport.TabIndex = 16;
            this.btnExport.Text = "导出日志";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // btnSyncPlc
            // 
            this.btnSyncPlc.Location = new System.Drawing.Point(612, 43);
            this.btnSyncPlc.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.btnSyncPlc.Name = "btnSyncPlc";
            this.btnSyncPlc.Size = new System.Drawing.Size(116, 30);
            this.btnSyncPlc.TabIndex = 17;
            this.btnSyncPlc.Text = "读取PLC报警";
            this.btnSyncPlc.UseVisualStyleBackColor = true;
            // 
            // chkWatch
            // 
            this.chkWatch.AutoSize = true;
            this.chkWatch.Location = new System.Drawing.Point(744, 48);
            this.chkWatch.Margin = new System.Windows.Forms.Padding(16, 9, 0, 0);
            this.chkWatch.Name = "chkWatch";
            this.chkWatch.Size = new System.Drawing.Size(87, 22);
            this.chkWatch.TabIndex = 18;
            this.chkWatch.Text = "实时监视";
            this.chkWatch.UseVisualStyleBackColor = true;
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(843, 50);
            this.lblInterval.Margin = new System.Windows.Forms.Padding(12, 11, 2, 0);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(64, 18);
            this.lblInterval.TabIndex = 19;
            this.lblInterval.Text = "间隔(秒)";
            // 
            // numInterval
            // 
            this.numInterval.Location = new System.Drawing.Point(909, 45);
            this.numInterval.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.numInterval.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(62, 25);
            this.numInterval.TabIndex = 20;
            this.numInterval.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // tabLog
            // 
            this.tabLog.Controls.Add(this.tabPageTable);
            this.tabLog.Controls.Add(this.tabPageText);
            this.tabLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLog.Location = new System.Drawing.Point(16, 104);
            this.tabLog.Name = "tabLog";
            this.tabLog.SelectedIndex = 0;
            this.tabLog.Size = new System.Drawing.Size(1168, 300);
            this.tabLog.TabIndex = 1;
            // 
            // tabPageTable
            // 
            this.tabPageTable.Controls.Add(this.dgvLog);
            this.tabPageTable.Location = new System.Drawing.Point(4, 26);
            this.tabPageTable.Name = "tabPageTable";
            this.tabPageTable.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTable.Size = new System.Drawing.Size(1160, 270);
            this.tabPageTable.TabIndex = 0;
            this.tabPageTable.Text = "日志表格";
            this.tabPageTable.UseVisualStyleBackColor = true;
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.AllowUserToResizeRows = false;
            this.dgvLog.AutoGenerateColumns = false;
            this.dgvLog.BackgroundColor = System.Drawing.Color.White;
            this.dgvLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLog.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvLog.Location = new System.Drawing.Point(3, 3);
            this.dgvLog.MultiSelect = false;
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.RowTemplate.Height = 28;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.Size = new System.Drawing.Size(1154, 264);
            this.dgvLog.TabIndex = 0;
            // 
            // tabPageText
            // 
            this.tabPageText.Controls.Add(this.txtLogText);
            this.tabPageText.Controls.Add(this.panelFind);
            this.tabPageText.Location = new System.Drawing.Point(4, 26);
            this.tabPageText.Name = "tabPageText";
            this.tabPageText.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageText.Size = new System.Drawing.Size(1160, 270);
            this.tabPageText.TabIndex = 1;
            this.tabPageText.Text = "日志文本";
            this.tabPageText.UseVisualStyleBackColor = true;
            // 
            // panelFind
            // 
            this.panelFind.Controls.Add(this.flowFind);
            this.panelFind.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFind.Location = new System.Drawing.Point(3, 3);
            this.panelFind.Name = "panelFind";
            this.panelFind.Size = new System.Drawing.Size(1154, 38);
            this.panelFind.TabIndex = 0;
            // 
            // flowFind
            // 
            this.flowFind.Controls.Add(this.lblFind);
            this.flowFind.Controls.Add(this.txtFind);
            this.flowFind.Controls.Add(this.btnFindPrev);
            this.flowFind.Controls.Add(this.btnFindNext);
            this.flowFind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFind.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowFind.Location = new System.Drawing.Point(0, 0);
            this.flowFind.Name = "flowFind";
            this.flowFind.Size = new System.Drawing.Size(1154, 38);
            this.flowFind.TabIndex = 0;
            this.flowFind.WrapContents = false;
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(2, 11);
            this.lblFind.Margin = new System.Windows.Forms.Padding(2, 11, 2, 0);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(44, 18);
            this.lblFind.TabIndex = 0;
            this.lblFind.Text = "查找：";
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(50, 6);
            this.txtFind.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(220, 25);
            this.txtFind.TabIndex = 1;
            // 
            // btnFindPrev
            // 
            this.btnFindPrev.Location = new System.Drawing.Point(282, 6);
            this.btnFindPrev.Margin = new System.Windows.Forms.Padding(12, 6, 0, 0);
            this.btnFindPrev.Name = "btnFindPrev";
            this.btnFindPrev.Size = new System.Drawing.Size(74, 28);
            this.btnFindPrev.TabIndex = 2;
            this.btnFindPrev.Text = "上一个";
            this.btnFindPrev.UseVisualStyleBackColor = true;
            // 
            // btnFindNext
            // 
            this.btnFindNext.Location = new System.Drawing.Point(364, 6);
            this.btnFindNext.Margin = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.btnFindNext.Name = "btnFindNext";
            this.btnFindNext.Size = new System.Drawing.Size(74, 28);
            this.btnFindNext.TabIndex = 3;
            this.btnFindNext.Text = "下一个";
            this.btnFindNext.UseVisualStyleBackColor = true;
            // 
            // txtLogText
            // 
            this.txtLogText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.txtLogText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogText.DetectUrls = false;
            this.txtLogText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogText.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogText.Location = new System.Drawing.Point(3, 41);
            this.txtLogText.Name = "txtLogText";
            this.txtLogText.ReadOnly = true;
            this.txtLogText.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.txtLogText.Size = new System.Drawing.Size(1154, 226);
            this.txtLogText.TabIndex = 1;
            this.txtLogText.Text = "";
            this.txtLogText.WordWrap = false;
            // 
            // panelDetail
            // 
            this.panelDetail.Controls.Add(this.txtDetail);
            this.panelDetail.Controls.Add(this.flowDetail);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDetail.Location = new System.Drawing.Point(16, 404);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.panelDetail.Size = new System.Drawing.Size(1168, 168);
            this.panelDetail.TabIndex = 2;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(0, 6);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(1168, 22);
            this.lblDetailTitle.TabIndex = 2;
            this.lblDetailTitle.Text = "报警详情（在日志表格里选中一条记录即可查看完整字段）";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDetail
            // 
            this.txtDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDetail.Location = new System.Drawing.Point(0, 28);
            this.txtDetail.Multiline = true;
            this.txtDetail.Name = "txtDetail";
            this.txtDetail.ReadOnly = true;
            this.txtDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetail.Size = new System.Drawing.Size(1044, 140);
            this.txtDetail.TabIndex = 0;
            // 
            // flowDetail
            // 
            this.flowDetail.Controls.Add(this.btnAck);
            this.flowDetail.Controls.Add(this.btnCopy);
            this.flowDetail.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowDetail.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDetail.Location = new System.Drawing.Point(1044, 28);
            this.flowDetail.Name = "flowDetail";
            this.flowDetail.Size = new System.Drawing.Size(124, 140);
            this.flowDetail.TabIndex = 1;
            this.flowDetail.WrapContents = false;
            // 
            // btnAck
            // 
            this.btnAck.Location = new System.Drawing.Point(4, 4);
            this.btnAck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.btnAck.Name = "btnAck";
            this.btnAck.Size = new System.Drawing.Size(114, 32);
            this.btnAck.TabIndex = 0;
            this.btnAck.Text = "确认闭环";
            this.btnAck.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(4, 44);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(114, 32);
            this.btnCopy.TabIndex = 1;
            this.btnCopy.Text = "复制详情";
            this.btnCopy.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblState);
            this.panelStatus.Controls.Add(this.flowStatus);
            this.panelStatus.Controls.Add(this.lblSummary);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(16, 572);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1168, 32);
            this.panelStatus.TabIndex = 3;
            // 
            // lblState
            // 
            this.lblState.AutoSize = false;
            this.lblState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblState.Location = new System.Drawing.Point(0, 0);
            this.lblState.Name = "lblState";
            this.lblState.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblState.Size = new System.Drawing.Size(600, 32);
            this.lblState.TabIndex = 2;
            this.lblState.Text = "就绪";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.lblSummary.Location = new System.Drawing.Point(0, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.lblSummary.Size = new System.Drawing.Size(68, 26);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "尚未查询";
            // 
            // flowStatus
            // 
            this.flowStatus.Controls.Add(this.btnNext);
            this.flowStatus.Controls.Add(this.lblPage);
            this.flowStatus.Controls.Add(this.btnPrev);
            this.flowStatus.Controls.Add(this.lblPlcState);
            this.flowStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowStatus.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowStatus.Location = new System.Drawing.Point(748, 0);
            this.flowStatus.Name = "flowStatus";
            this.flowStatus.Size = new System.Drawing.Size(420, 32);
            this.flowStatus.TabIndex = 1;
            this.flowStatus.WrapContents = false;
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(338, 3);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(78, 26);
            this.btnNext.TabIndex = 0;
            this.btnNext.Text = "下一页";
            this.btnNext.UseVisualStyleBackColor = true;
            // 
            // lblPage
            // 
            this.lblPage.AutoSize = true;
            this.lblPage.Location = new System.Drawing.Point(262, 8);
            this.lblPage.Margin = new System.Windows.Forms.Padding(6, 8, 6, 0);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(66, 18);
            this.lblPage.TabIndex = 1;
            this.lblPage.Text = "第 1 / 1 页";
            // 
            // btnPrev
            // 
            this.btnPrev.Location = new System.Drawing.Point(180, 3);
            this.btnPrev.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(78, 26);
            this.btnPrev.TabIndex = 2;
            this.btnPrev.Text = "上一页";
            this.btnPrev.UseVisualStyleBackColor = true;
            // 
            // lblPlcState
            // 
            this.lblPlcState.AutoSize = true;
            this.lblPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPlcState.Location = new System.Drawing.Point(92, 8);
            this.lblPlcState.Margin = new System.Windows.Forms.Padding(6, 8, 8, 0);
            this.lblPlcState.Name = "lblPlcState";
            this.lblPlcState.Size = new System.Drawing.Size(76, 18);
            this.lblPlcState.TabIndex = 3;
            this.lblPlcState.Text = "PLC：未连接";
            // 
            // AlarmHistoryUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "AlarmHistoryUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.tabLog.ResumeLayout(false);
            this.tabPageTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.tabPageText.ResumeLayout(false);
            this.panelFind.ResumeLayout(false);
            this.flowFind.ResumeLayout(false);
            this.flowFind.PerformLayout();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            this.flowDetail.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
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
        /// <summary>查询条件区（Dock=Top）</summary>
        private System.Windows.Forms.Panel panelFilter;
        /// <summary>查询条件流式布局：每行放不下自动折行</summary>
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Label lblTime;
        /// <summary>起始时间（含）</summary>
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        /// <summary>结束时间（含）</summary>
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblRange;
        /// <summary>快捷时间范围：今日 / 近7天 / 近30天 / 全部 / 自定义</summary>
        private System.Windows.Forms.ComboBox cboRange;
        private System.Windows.Forms.Label lblDevice;
        /// <summary>设备筛选：全部设备 + tb_device 台账</summary>
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Label lblCode;
        /// <summary>报警码 / 报警名称关键字，模糊匹配</summary>
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblLevel;
        /// <summary>报警等级筛选</summary>
        private System.Windows.Forms.ComboBox cboLevel;
        private System.Windows.Forms.Label lblStatus;
        /// <summary>处理状态筛选</summary>
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnReset;
        /// <summary>导出当前查询结果为 CSV 日志</summary>
        private System.Windows.Forms.Button btnExport;
        /// <summary>读一轮 PLC 报警点，按触发 / 恢复写报警记录</summary>
        private System.Windows.Forms.Button btnSyncPlc;
        /// <summary>实时监视：定时读 PLC 报警点并刷新列表</summary>
        private System.Windows.Forms.CheckBox chkWatch;
        private System.Windows.Forms.Label lblInterval;
        /// <summary>监视间隔（秒）</summary>
        private System.Windows.Forms.NumericUpDown numInterval;
        /// <summary>日志视图：表格 / 文本两个页签</summary>
        private System.Windows.Forms.TabControl tabLog;
        private System.Windows.Forms.TabPage tabPageTable;
        /// <summary>日志表格：一行一条报警记录</summary>
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.TabPage tabPageText;
        /// <summary>日志文本：按日志行格式展示，支持查找</summary>
        private System.Windows.Forms.RichTextBox txtLogText;
        private System.Windows.Forms.Panel panelFind;
        private System.Windows.Forms.FlowLayoutPanel flowFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Button btnFindPrev;
        private System.Windows.Forms.Button btnFindNext;
        /// <summary>报警详情区（Dock=Bottom）</summary>
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        /// <summary>选中记录的完整字段</summary>
        private System.Windows.Forms.TextBox txtDetail;
        private System.Windows.Forms.FlowLayoutPanel flowDetail;
        /// <summary>把选中记录标记为已确认</summary>
        private System.Windows.Forms.Button btnAck;
        private System.Windows.Forms.Button btnCopy;
        /// <summary>底部状态条：汇总 / 临时状态 / 翻页 / PLC 连接状态</summary>
        private System.Windows.Forms.Panel panelStatus;
        /// <summary>查询结果汇总（共 N 条 / 本页 M 条）</summary>
        private System.Windows.Forms.Label lblSummary;
        /// <summary>临时状态文字：查询、同步、复制、查找等操作结果</summary>
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPlcState;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
