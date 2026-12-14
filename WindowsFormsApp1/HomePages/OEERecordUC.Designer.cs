namespace WindowsFormsApp1.HomePages
{
    partial class OEERecordUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.gbCurrent = new System.Windows.Forms.GroupBox();
            this.gridCurrent = new System.Windows.Forms.DataGridView();
            this.gbHistory = new System.Windows.Forms.GroupBox();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRange = new System.Windows.Forms.Label();
            this.cboRange = new System.Windows.Forms.ComboBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.cboLevel = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.lblHistoryHint = new System.Windows.Forms.Label();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnGeneratePreset = new System.Windows.Forms.Button();
            this.btnReloadMap = new System.Windows.Forms.Button();
            this.btnOpenMap = new System.Windows.Forms.Button();
            this.btnOpenLog = new System.Windows.Forms.Button();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblPlcState = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblMapPath = new System.Windows.Forms.Label();
            this.lblLastRefresh = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.gbCurrent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCurrent)).BeginInit();
            this.gbHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.flowFilter.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.panelStatus.SuspendLayout();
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
            // labelDescription
            // 
            this.labelDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelDescription.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelDescription.Location = new System.Drawing.Point(16, 38);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(1168, 18);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "按周期扫描 PLC 状态 DB，异常自动记录（触发 / 恢复 / 确认）";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.labelTitle.Text = "设备报警记录";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.splitMain);
            this.panelContent.Controls.Add(this.flowToolbar);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 696);
            this.panelContent.TabIndex = 1;
            // 
            // splitMain
            // 
            this.splitMain.BackColor = System.Drawing.Color.White;
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(12, 58);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.gbCurrent);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.gbHistory);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.splitMain.Size = new System.Drawing.Size(1176, 608);
            this.splitMain.SplitterDistance = 300;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // gbCurrent
            // 
            this.gbCurrent.BackColor = System.Drawing.Color.White;
            this.gbCurrent.Controls.Add(this.gridCurrent);
            this.gbCurrent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCurrent.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbCurrent.Location = new System.Drawing.Point(0, 0);
            this.gbCurrent.Name = "gbCurrent";
            this.gbCurrent.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.gbCurrent.Size = new System.Drawing.Size(1176, 296);
            this.gbCurrent.TabIndex = 0;
            this.gbCurrent.TabStop = false;
            this.gbCurrent.Text = "当前报警（未恢复）";
            // 
            // gridCurrent
            // 
            this.gridCurrent.AllowUserToAddRows = false;
            this.gridCurrent.AllowUserToDeleteRows = false;
            this.gridCurrent.AllowUserToOrderColumns = true;
            this.gridCurrent.AllowUserToResizeRows = false;
            this.gridCurrent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridCurrent.BackgroundColor = System.Drawing.Color.White;
            this.gridCurrent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCurrent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridCurrent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridCurrent.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridCurrent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCurrent.EnableHeadersVisualStyles = false;
            this.gridCurrent.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridCurrent.Location = new System.Drawing.Point(10, 26);
            this.gridCurrent.MultiSelect = false;
            this.gridCurrent.Name = "gridCurrent";
            this.gridCurrent.ReadOnly = true;
            this.gridCurrent.RowHeadersVisible = false;
            this.gridCurrent.RowTemplate.Height = 28;
            this.gridCurrent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCurrent.Size = new System.Drawing.Size(1156, 260);
            this.gridCurrent.TabIndex = 0;
            // 
            // gbHistory
            // 
            this.gbHistory.BackColor = System.Drawing.Color.White;
            this.gbHistory.Controls.Add(this.gridHistory);
            this.gbHistory.Controls.Add(this.flowFilter);
            this.gbHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbHistory.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbHistory.Location = new System.Drawing.Point(0, 4);
            this.gbHistory.Name = "gbHistory";
            this.gbHistory.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.gbHistory.Size = new System.Drawing.Size(1176, 298);
            this.gbHistory.TabIndex = 0;
            this.gbHistory.TabStop = false;
            this.gbHistory.Text = "报警历史";
            // 
            // gridHistory
            // 
            this.gridHistory.AllowUserToAddRows = false;
            this.gridHistory.AllowUserToDeleteRows = false;
            this.gridHistory.AllowUserToOrderColumns = true;
            this.gridHistory.AllowUserToResizeRows = false;
            this.gridHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridHistory.BackgroundColor = System.Drawing.Color.White;
            this.gridHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridHistory.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.EnableHeadersVisualStyles = false;
            this.gridHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridHistory.Location = new System.Drawing.Point(10, 60);
            this.gridHistory.MultiSelect = false;
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.ReadOnly = true;
            this.gridHistory.RowHeadersVisible = false;
            this.gridHistory.RowTemplate.Height = 28;
            this.gridHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHistory.Size = new System.Drawing.Size(1156, 228);
            this.gridHistory.TabIndex = 1;
            // 
            // flowFilter
            // 
            this.flowFilter.BackColor = System.Drawing.Color.White;
            this.flowFilter.Controls.Add(this.lblRange);
            this.flowFilter.Controls.Add(this.cboRange);
            this.flowFilter.Controls.Add(this.lblLevel);
            this.flowFilter.Controls.Add(this.cboLevel);
            this.flowFilter.Controls.Add(this.lblStatus);
            this.flowFilter.Controls.Add(this.cboStatus);
            this.flowFilter.Controls.Add(this.btnQuery);
            this.flowFilter.Controls.Add(this.lblHistoryHint);
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowFilter.Location = new System.Drawing.Point(10, 26);
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Size = new System.Drawing.Size(1156, 34);
            this.flowFilter.TabIndex = 0;
            this.flowFilter.WrapContents = false;
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRange.Location = new System.Drawing.Point(0, 10);
            this.lblRange.Margin = new System.Windows.Forms.Padding(0, 10, 2, 0);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(44, 17);
            this.lblRange.TabIndex = 0;
            this.lblRange.Text = "时间：";
            // 
            // cboRange
            // 
            this.cboRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRange.FormattingEnabled = true;
            this.cboRange.Items.AddRange(new object[] {
            "今日",
            "近7天",
            "近30天",
            "全部"});
            this.cboRange.Location = new System.Drawing.Point(46, 6);
            this.cboRange.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.cboRange.Name = "cboRange";
            this.cboRange.Size = new System.Drawing.Size(92, 25);
            this.cboRange.TabIndex = 1;
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLevel.Location = new System.Drawing.Point(148, 10);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(0, 10, 2, 0);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(44, 17);
            this.lblLevel.TabIndex = 2;
            this.lblLevel.Text = "等级：";
            // 
            // cboLevel
            // 
            this.cboLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLevel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboLevel.FormattingEnabled = true;
            this.cboLevel.Items.AddRange(new object[] {
            "全部等级",
            "紧急停机",
            "故障",
            "警告",
            "提示"});
            this.cboLevel.Location = new System.Drawing.Point(194, 6);
            this.cboLevel.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.cboLevel.Name = "cboLevel";
            this.cboLevel.Size = new System.Drawing.Size(110, 25);
            this.cboLevel.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus.Location = new System.Drawing.Point(314, 10);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 10, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 17);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "状态：";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "全部状态",
            "未恢复",
            "已恢复",
            "已确认"});
            this.cboStatus.Location = new System.Drawing.Point(360, 6);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(110, 25);
            this.cboStatus.TabIndex = 5;
            // 
            // btnQuery
            // 
            this.btnQuery.AutoSize = true;
            this.btnQuery.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuery.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnQuery.Location = new System.Drawing.Point(480, 6);
            this.btnQuery.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnQuery.MinimumSize = new System.Drawing.Size(70, 25);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnQuery.Size = new System.Drawing.Size(70, 25);
            this.btnQuery.TabIndex = 6;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            // 
            // lblHistoryHint
            // 
            this.lblHistoryHint.AutoSize = true;
            this.lblHistoryHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHistoryHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblHistoryHint.Location = new System.Drawing.Point(566, 10);
            this.lblHistoryHint.Margin = new System.Windows.Forms.Padding(16, 10, 0, 0);
            this.lblHistoryHint.Name = "lblHistoryHint";
            this.lblHistoryHint.Size = new System.Drawing.Size(164, 17);
            this.lblHistoryHint.TabIndex = 7;
            this.lblHistoryHint.Text = "选中行后点「确认报警」，双击可看详情";
            // 
            // flowToolbar
            // 
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.White;
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnConfirm);
            this.flowToolbar.Controls.Add(this.btnGeneratePreset);
            this.flowToolbar.Controls.Add(this.btnReloadMap);
            this.flowToolbar.Controls.Add(this.btnOpenMap);
            this.flowToolbar.Controls.Add(this.btnOpenLog);
            this.flowToolbar.Controls.Add(this.chkAuto);
            this.flowToolbar.Controls.Add(this.lblInterval);
            this.flowToolbar.Controls.Add(this.numInterval);
            this.flowToolbar.Controls.Add(this.lblPlcState);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowToolbar.Location = new System.Drawing.Point(12, 12);
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flowToolbar.Size = new System.Drawing.Size(1176, 46);
            this.flowToolbar.TabIndex = 1;
            this.flowToolbar.WrapContents = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(0, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(88, 30);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnConfirm
            // 
            this.btnConfirm.AutoSize = true;
            this.btnConfirm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConfirm.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConfirm.Location = new System.Drawing.Point(96, 4);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnConfirm.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnConfirm.Size = new System.Drawing.Size(88, 30);
            this.btnConfirm.TabIndex = 1;
            this.btnConfirm.Text = "确认报警";
            this.btnConfirm.UseVisualStyleBackColor = true;
            // 
            // btnGeneratePreset
            // 
            this.btnGeneratePreset.AutoSize = true;
            this.btnGeneratePreset.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGeneratePreset.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnGeneratePreset.Location = new System.Drawing.Point(192, 4);
            this.btnGeneratePreset.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnGeneratePreset.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnGeneratePreset.Name = "btnGeneratePreset";
            this.btnGeneratePreset.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnGeneratePreset.Size = new System.Drawing.Size(88, 30);
            this.btnGeneratePreset.TabIndex = 2;
            this.btnGeneratePreset.Text = "生成预设";
            this.btnGeneratePreset.UseVisualStyleBackColor = true;
            // 
            // btnReloadMap
            // 
            this.btnReloadMap.AutoSize = true;
            this.btnReloadMap.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReloadMap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReloadMap.Location = new System.Drawing.Point(288, 4);
            this.btnReloadMap.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReloadMap.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnReloadMap.Name = "btnReloadMap";
            this.btnReloadMap.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnReloadMap.Size = new System.Drawing.Size(88, 30);
            this.btnReloadMap.TabIndex = 3;
            this.btnReloadMap.Text = "重载映射";
            this.btnReloadMap.UseVisualStyleBackColor = true;
            // 
            // btnOpenMap
            // 
            this.btnOpenMap.AutoSize = true;
            this.btnOpenMap.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOpenMap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenMap.Location = new System.Drawing.Point(384, 4);
            this.btnOpenMap.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnOpenMap.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnOpenMap.Name = "btnOpenMap";
            this.btnOpenMap.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnOpenMap.Size = new System.Drawing.Size(88, 30);
            this.btnOpenMap.TabIndex = 4;
            this.btnOpenMap.Text = "映射表";
            this.btnOpenMap.UseVisualStyleBackColor = true;
            // 
            // btnOpenLog
            // 
            this.btnOpenLog.AutoSize = true;
            this.btnOpenLog.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOpenLog.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenLog.Location = new System.Drawing.Point(480, 4);
            this.btnOpenLog.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnOpenLog.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnOpenLog.Name = "btnOpenLog";
            this.btnOpenLog.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnOpenLog.Size = new System.Drawing.Size(88, 30);
            this.btnOpenLog.TabIndex = 5;
            this.btnOpenLog.Text = "报警日志";
            this.btnOpenLog.UseVisualStyleBackColor = true;
            // 
            // chkAuto
            // 
            this.chkAuto.AutoSize = true;
            this.chkAuto.Checked = true;
            this.chkAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAuto.Location = new System.Drawing.Point(588, 11);
            this.chkAuto.Margin = new System.Windows.Forms.Padding(12, 7, 0, 0);
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Size = new System.Drawing.Size(76, 21);
            this.chkAuto.TabIndex = 6;
            this.chkAuto.Text = "自动扫描";
            this.chkAuto.UseVisualStyleBackColor = true;
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblInterval.Location = new System.Drawing.Point(680, 11);
            this.lblInterval.Margin = new System.Windows.Forms.Padding(16, 7, 4, 0);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(80, 17);
            this.lblInterval.TabIndex = 7;
            this.lblInterval.Text = "扫描周期(ms)";
            // 
            // numInterval
            // 
            this.numInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numInterval.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numInterval.Location = new System.Drawing.Point(764, 7);
            this.numInterval.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.numInterval.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(80, 23);
            this.numInterval.TabIndex = 8;
            this.numInterval.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lblPlcState
            // 
            this.lblPlcState.AutoSize = true;
            this.lblPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblPlcState.Location = new System.Drawing.Point(860, 11);
            this.lblPlcState.Margin = new System.Windows.Forms.Padding(16, 7, 0, 0);
            this.lblPlcState.Name = "lblPlcState";
            this.lblPlcState.Size = new System.Drawing.Size(86, 17);
            this.lblPlcState.TabIndex = 9;
            this.lblPlcState.Text = "PLC：未采集";
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.White;
            this.panelStatus.Controls.Add(this.lblSummary);
            this.panelStatus.Controls.Add(this.lblMapPath);
            this.panelStatus.Controls.Add(this.lblLastRefresh);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(12, 666);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.panelStatus.Size = new System.Drawing.Size(1176, 30);
            this.panelStatus.TabIndex = 2;
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummary.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblSummary.Location = new System.Drawing.Point(4, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(728, 30);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "就绪";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMapPath
            // 
            this.lblMapPath.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMapPath.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblMapPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblMapPath.Location = new System.Drawing.Point(732, 0);
            this.lblMapPath.Name = "lblMapPath";
            this.lblMapPath.Size = new System.Drawing.Size(270, 30);
            this.lblMapPath.TabIndex = 1;
            this.lblMapPath.Text = "映射表：AlarmMap.json";
            this.lblMapPath.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLastRefresh
            // 
            this.lblLastRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLastRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLastRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblLastRefresh.Location = new System.Drawing.Point(1002, 0);
            this.lblLastRefresh.Name = "lblLastRefresh";
            this.lblLastRefresh.Size = new System.Drawing.Size(170, 30);
            this.lblLastRefresh.TabIndex = 2;
            this.lblLastRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // OEERecordUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "OEERecordUC";
            this.Size = new System.Drawing.Size(1200, 760);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.gbCurrent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCurrent)).EndInit();
            this.gbHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        /// <summary>标题栏容器（Dock=Top）</summary>
        private System.Windows.Forms.Panel panelHeader;
        /// <summary>标题栏第一行：主标题</summary>
        private System.Windows.Forms.Label labelTitle;
        /// <summary>标题栏第二行：副标题</summary>
        private System.Windows.Forms.Label labelDescription;
        /// <summary>内容区（Dock=Fill）：工具条 + 上下两段列表 + 状态条</summary>
        private System.Windows.Forms.Panel panelContent;

        /// <summary>工具条：刷新 / 确认 / 生成预设 / 重载映射 / 打开映射表 / 打开日志 + 自动扫描 + 周期 + PLC 状态</summary>
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnGeneratePreset;
        private System.Windows.Forms.Button btnReloadMap;
        private System.Windows.Forms.Button btnOpenMap;
        private System.Windows.Forms.Button btnOpenLog;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Label lblPlcState;

        /// <summary>上下分栏：上=当前未恢复报警，下=报警历史</summary>
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.GroupBox gbCurrent;
        private System.Windows.Forms.DataGridView gridCurrent;
        private System.Windows.Forms.GroupBox gbHistory;
        private System.Windows.Forms.DataGridView gridHistory;

        /// <summary>历史列表筛选条：时间范围 / 等级 / 状态 + 查询</summary>
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.ComboBox cboRange;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ComboBox cboLevel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Label lblHistoryHint;

        /// <summary>底部状态条：汇总 / 映射表路径 / 最近刷新时间</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblMapPath;
        private System.Windows.Forms.Label lblLastRefresh;

        /// <summary>按钮悬浮提示</summary>
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
