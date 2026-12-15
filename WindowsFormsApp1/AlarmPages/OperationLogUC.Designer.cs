namespace WindowsFormsApp1.AlarmPages
{
    partial class OperationLogUC
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理所有正在使用的资源。</summary>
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
        /// 设计器支持所需的方法 - 不要使用代码编辑器修改此方法的内容。
        /// 布局：标题栏(64) → 统计条(48) → 查询操作条(86) → 主体(左分类 / 右列表+详情) → 底部状态条(30)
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
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRange = new System.Windows.Forms.Label();
            this.cboRange = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSyncPlc = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.lblSrc = new System.Windows.Forms.Label();
            this.cboSource = new System.Windows.Forms.ComboBox();
            this.lblAct = new System.Windows.Forms.Label();
            this.cboAction = new System.Windows.Forms.ComboBox();
            this.lblUsr = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.lblGrpDim = new System.Windows.Forms.Label();
            this.cboGroup = new System.Windows.Forms.ComboBox();
            this.panelStats = new System.Windows.Forms.Panel();
            this.flowStats = new System.Windows.Forms.FlowLayoutPanel();
            this.lblToday = new System.Windows.Forms.Label();
            this.lblParam = new System.Windows.Forms.Label();
            this.lblRun = new System.Windows.Forms.Label();
            this.lblFail = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPlcState = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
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
            this.splitMain.Size = new System.Drawing.Size(1184, 468);
            this.splitMain.SplitterDistance = 246;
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
            this.panelGroup.Size = new System.Drawing.Size(246, 468);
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
            this.lstGroup.Size = new System.Drawing.Size(244, 438);
            this.lstGroup.TabIndex = 1;
            // 
            // panelGroupHead
            // 
            this.panelGroupHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.panelGroupHead.Controls.Add(this.lblGroupTitle);
            this.panelGroupHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGroupHead.Location = new System.Drawing.Point(1, 1);
            this.panelGroupHead.Name = "panelGroupHead";
            this.panelGroupHead.Size = new System.Drawing.Size(244, 28);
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
            this.lblGroupTitle.Size = new System.Drawing.Size(244, 28);
            this.lblGroupTitle.TabIndex = 0;
            this.lblGroupTitle.Text = "操作分类";
            this.lblGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelList
            // 
            this.panelList.Controls.Add(this.dgvLog);
            this.panelList.Controls.Add(this.panelDetail);
            this.panelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelList.Location = new System.Drawing.Point(0, 0);
            this.panelList.Name = "panelList";
            this.panelList.Size = new System.Drawing.Size(932, 468);
            this.panelList.TabIndex = 0;
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.AllowUserToResizeRows = false;
            this.dgvLog.BackgroundColor = System.Drawing.Color.White;
            this.dgvLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLog.ColumnHeadersHeight = 30;
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLog.Location = new System.Drawing.Point(0, 0);
            this.dgvLog.MultiSelect = true;
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.RowTemplate.Height = 28;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.Size = new System.Drawing.Size(932, 278);
            this.dgvLog.TabIndex = 0;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.panelDetail.Controls.Add(this.txtDetail);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDetail.Location = new System.Drawing.Point(0, 278);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(10, 4, 10, 6);
            this.panelDetail.Size = new System.Drawing.Size(932, 190);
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
            this.txtDetail.Size = new System.Drawing.Size(912, 154);
            this.txtDetail.TabIndex = 1;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(10, 4);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(912, 26);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "选中一条日志查看完整留痕（用户 / 模块 / 动作 / 内容 / 来源 IP）";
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
            this.flowFilter.Controls.Add(this.lblSrc);
            this.flowFilter.Controls.Add(this.cboSource);
            this.flowFilter.Controls.Add(this.lblAct);
            this.flowFilter.Controls.Add(this.cboAction);
            this.flowFilter.Controls.Add(this.lblUsr);
            this.flowFilter.Controls.Add(this.cboUser);
            this.flowFilter.Controls.Add(this.lblGrpDim);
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
            this.flowActions.Controls.Add(this.lblRange);
            this.flowActions.Controls.Add(this.cboRange);
            this.flowActions.Controls.Add(this.lblFrom);
            this.flowActions.Controls.Add(this.dtpStart);
            this.flowActions.Controls.Add(this.lblTo);
            this.flowActions.Controls.Add(this.dtpEnd);
            this.flowActions.Controls.Add(this.chkAuto);
            this.flowActions.Controls.Add(this.numInterval);
            this.flowActions.Controls.Add(this.btnRefresh);
            this.flowActions.Controls.Add(this.btnSyncPlc);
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
            this.txtFind.Size = new System.Drawing.Size(170, 25);
            this.txtFind.TabIndex = 1;
            // 
            // lblSrc
            // 
            this.lblSrc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblSrc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblSrc.Location = new System.Drawing.Point(220, 6);
            this.lblSrc.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblSrc.Name = "lblSrc";
            this.lblSrc.Size = new System.Drawing.Size(30, 26);
            this.lblSrc.TabIndex = 2;
            this.lblSrc.Text = "源";
            this.lblSrc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboSource
            // 
            this.cboSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSource.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboSource.Location = new System.Drawing.Point(256, 6);
            this.cboSource.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboSource.Name = "cboSource";
            this.cboSource.Size = new System.Drawing.Size(112, 25);
            this.cboSource.TabIndex = 3;
            // 
            // lblAct
            // 
            this.lblAct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblAct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblAct.Location = new System.Drawing.Point(376, 6);
            this.lblAct.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblAct.Name = "lblAct";
            this.lblAct.Size = new System.Drawing.Size(38, 26);
            this.lblAct.TabIndex = 4;
            this.lblAct.Text = "动作";
            this.lblAct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboAction
            // 
            this.cboAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAction.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboAction.Location = new System.Drawing.Point(418, 6);
            this.cboAction.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboAction.Name = "cboAction";
            this.cboAction.Size = new System.Drawing.Size(120, 25);
            this.cboAction.TabIndex = 5;
            // 
            // lblUsr
            // 
            this.lblUsr.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblUsr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblUsr.Location = new System.Drawing.Point(546, 6);
            this.lblUsr.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblUsr.Name = "lblUsr";
            this.lblUsr.Size = new System.Drawing.Size(38, 26);
            this.lblUsr.TabIndex = 6;
            this.lblUsr.Text = "用户";
            this.lblUsr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboUser
            // 
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboUser.Location = new System.Drawing.Point(588, 6);
            this.cboUser.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(130, 25);
            this.cboUser.TabIndex = 7;
            // 
            // lblGrpDim
            // 
            this.lblGrpDim.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGrpDim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblGrpDim.Location = new System.Drawing.Point(726, 6);
            this.lblGrpDim.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblGrpDim.Name = "lblGrpDim";
            this.lblGrpDim.Size = new System.Drawing.Size(38, 26);
            this.lblGrpDim.TabIndex = 8;
            this.lblGrpDim.Text = "分组";
            this.lblGrpDim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboGroup.Location = new System.Drawing.Point(768, 6);
            this.cboGroup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(120, 25);
            this.cboGroup.TabIndex = 9;
            // 
            // lblRange
            // 
            this.lblRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRange.Location = new System.Drawing.Point(2, 8);
            this.lblRange.Margin = new System.Windows.Forms.Padding(2, 8, 2, 4);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(38, 26);
            this.lblRange.TabIndex = 0;
            this.lblRange.Text = "时间";
            this.lblRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboRange
            // 
            this.cboRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRange.Location = new System.Drawing.Point(46, 8);
            this.cboRange.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.cboRange.Name = "cboRange";
            this.cboRange.Size = new System.Drawing.Size(104, 25);
            this.cboRange.TabIndex = 1;
            // 
            // lblFrom
            // 
            this.lblFrom.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFrom.Location = new System.Drawing.Point(156, 8);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(2, 8, 2, 4);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(26, 26);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "从";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpStart.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(190, 8);
            this.dtpStart.Margin = new System.Windows.Forms.Padding(6, 8, 4, 4);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.ShowUpDown = true;
            this.dtpStart.Size = new System.Drawing.Size(146, 25);
            this.dtpStart.TabIndex = 3;
            // 
            // lblTo
            // 
            this.lblTo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTo.Location = new System.Drawing.Point(342, 8);
            this.lblTo.Margin = new System.Windows.Forms.Padding(2, 8, 2, 4);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(26, 26);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "到";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpEnd.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(376, 8);
            this.dtpEnd.Margin = new System.Windows.Forms.Padding(6, 8, 10, 4);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.ShowUpDown = true;
            this.dtpEnd.Size = new System.Drawing.Size(146, 25);
            this.dtpEnd.TabIndex = 5;
            // 
            // chkAuto
            // 
            this.chkAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAuto.Location = new System.Drawing.Point(536, 8);
            this.chkAuto.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Size = new System.Drawing.Size(86, 24);
            this.chkAuto.TabIndex = 6;
            this.chkAuto.Text = "自动刷新";
            this.chkAuto.UseVisualStyleBackColor = true;
            // 
            // numInterval
            // 
            this.numInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numInterval.Location = new System.Drawing.Point(630, 8);
            this.numInterval.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.numInterval.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numInterval.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(58, 25);
            this.numInterval.TabIndex = 7;
            this.numInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInterval.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(696, 8);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 27);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "刷新查询";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnSyncPlc
            // 
            this.btnSyncPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSyncPlc.Location = new System.Drawing.Point(784, 8);
            this.btnSyncPlc.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnSyncPlc.Name = "btnSyncPlc";
            this.btnSyncPlc.Size = new System.Drawing.Size(112, 27);
            this.btnSyncPlc.TabIndex = 9;
            this.btnSyncPlc.Text = "读PLC记操作";
            this.btnSyncPlc.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            this.btnCopy.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCopy.Location = new System.Drawing.Point(904, 8);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(84, 27);
            this.btnCopy.TabIndex = 10;
            this.btnCopy.Text = "复制详情";
            this.btnCopy.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(996, 8);
            this.btnExport.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(84, 27);
            this.btnExport.TabIndex = 11;
            this.btnExport.Text = "导出CSV";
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
            this.flowStats.Controls.Add(this.lblToday);
            this.flowStats.Controls.Add(this.lblParam);
            this.flowStats.Controls.Add(this.lblRun);
            this.flowStats.Controls.Add(this.lblFail);
            this.flowStats.Controls.Add(this.lblLogin);
            this.flowStats.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowStats.Location = new System.Drawing.Point(8, 4);
            this.flowStats.Name = "flowStats";
            this.flowStats.Size = new System.Drawing.Size(820, 40);
            this.flowStats.TabIndex = 0;
            // 
            // lblToday
            // 
            this.lblToday.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(78)))), ((int)(((byte)(156)))));
            this.lblToday.Location = new System.Drawing.Point(4, 6);
            this.lblToday.Margin = new System.Windows.Forms.Padding(4, 6, 18, 4);
            this.lblToday.Name = "lblToday";
            this.lblToday.Size = new System.Drawing.Size(150, 26);
            this.lblToday.TabIndex = 0;
            this.lblToday.Text = "今日操作 0 条";
            this.lblToday.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblParam
            // 
            this.lblParam.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblParam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(122)))), ((int)(((byte)(0)))));
            this.lblParam.Location = new System.Drawing.Point(176, 6);
            this.lblParam.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblParam.Name = "lblParam";
            this.lblParam.Size = new System.Drawing.Size(124, 26);
            this.lblParam.TabIndex = 1;
            this.lblParam.Text = "参数修改 0";
            this.lblParam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRun
            // 
            this.lblRun.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblRun.Location = new System.Drawing.Point(318, 6);
            this.lblRun.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblRun.Name = "lblRun";
            this.lblRun.Size = new System.Drawing.Size(100, 26);
            this.lblRun.TabIndex = 2;
            this.lblRun.Text = "启停 0";
            this.lblRun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFail
            // 
            this.lblFail.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFail.Location = new System.Drawing.Point(436, 6);
            this.lblFail.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblFail.Name = "lblFail";
            this.lblFail.Size = new System.Drawing.Size(100, 26);
            this.lblFail.TabIndex = 3;
            this.lblFail.Text = "失败 0";
            this.lblFail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLogin
            // 
            this.lblLogin.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblLogin.Location = new System.Drawing.Point(554, 6);
            this.lblLogin.Margin = new System.Windows.Forms.Padding(4, 6, 14, 4);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(120, 26);
            this.lblLogin.TabIndex = 4;
            this.lblLogin.Text = "登录记录 0";
            this.lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.labelTitle.Text = "操作日志";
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
            this.labelDescription.Text = "用户登录 / 参数修改 / 启停等操作留痕：按时间、数据源、动作、用户过滤，左侧按动作 / 模块 / 用户分类，点行看完整明细，读 PLC 的 DB 块比对参数变化自动记一条";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerRefresh
            // 
            this.timerRefresh.Interval = 15000;
            // 
            // OperationLogUC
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
            this.Name = "OperationLogUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelBody.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelGroup.ResumeLayout(false);
            this.panelGroupHead.ResumeLayout(false);
            this.panelList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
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

        /// <summary>左右分栏：左=操作分类，右=日志列表 + 详情</summary>
        private System.Windows.Forms.SplitContainer splitMain;

        /// <summary>左：操作分类（按动作 / 模块 / 用户切换）</summary>
        private System.Windows.Forms.Panel panelGroup;
        private System.Windows.Forms.Panel panelGroupHead;
        private System.Windows.Forms.Label lblGroupTitle;
        private System.Windows.Forms.ListBox lstGroup;

        /// <summary>右：日志列表 + 详情</summary>
        private System.Windows.Forms.Panel panelList;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.TextBox txtDetail;

        /// <summary>查询与操作条</summary>
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Label lblSrc;
        private System.Windows.Forms.ComboBox cboSource;
        private System.Windows.Forms.Label lblAct;
        private System.Windows.Forms.ComboBox cboAction;
        private System.Windows.Forms.Label lblUsr;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Label lblGrpDim;
        private System.Windows.Forms.ComboBox cboGroup;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.ComboBox cboRange;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSyncPlc;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnExport;

        /// <summary>顶部统计条</summary>
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.FlowLayoutPanel flowStats;
        private System.Windows.Forms.Label lblToday;
        private System.Windows.Forms.Label lblParam;
        private System.Windows.Forms.Label lblRun;
        private System.Windows.Forms.Label lblFail;
        private System.Windows.Forms.Label lblLogin;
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
