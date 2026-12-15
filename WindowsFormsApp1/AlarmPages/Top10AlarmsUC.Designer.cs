namespace WindowsFormsApp1.AlarmPages
{
    partial class Top10AlarmsUC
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
        /// 布局：标题栏(64) → 统计条(48) → 查询操作条(86) → 主体(左 TOP10 排行 / 右 说明+历史) → 状态条(30)
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelBody = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lstTop = new System.Windows.Forms.ListBox();
            this.panelTopHead = new System.Windows.Forms.Panel();
            this.lblTopHead = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSyncPlc = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.lblRange = new System.Windows.Forms.Label();
            this.cboRange = new System.Windows.Forms.ComboBox();
            this.lblDevice = new System.Windows.Forms.Label();
            this.cboDevice = new System.Windows.Forms.ComboBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.cboLevel = new System.Windows.Forms.ComboBox();
            this.lblPart = new System.Windows.Forms.Label();
            this.cboPart = new System.Windows.Forms.ComboBox();
            this.lblRank = new System.Windows.Forms.Label();
            this.cboRank = new System.Windows.Forms.ComboBox();
            this.panelStats = new System.Windows.Forms.Panel();
            this.flowStats = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblKinds = new System.Windows.Forms.Label();
            this.lblTop1 = new System.Windows.Forms.Label();
            this.lblAvg = new System.Windows.Forms.Label();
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
            this.panelTop.SuspendLayout();
            this.panelTopHead.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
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
            this.splitMain.Panel1.Controls.Add(this.panelTop);
            this.splitMain.Panel2.Controls.Add(this.panelRight);
            this.splitMain.Size = new System.Drawing.Size(1184, 468);
            this.splitMain.SplitterDistance = 436;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelTop.Controls.Add(this.lstTop);
            this.panelTop.Controls.Add(this.panelTopHead);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(1);
            this.panelTop.Size = new System.Drawing.Size(436, 468);
            this.panelTop.TabIndex = 0;
            // 
            // lstTop
            // 
            this.lstTop.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstTop.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstTop.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lstTop.FormattingEnabled = true;
            this.lstTop.IntegralHeight = false;
            this.lstTop.ItemHeight = 52;
            this.lstTop.Location = new System.Drawing.Point(1, 29);
            this.lstTop.Name = "lstTop";
            this.lstTop.Size = new System.Drawing.Size(434, 438);
            this.lstTop.TabIndex = 1;
            // 
            // panelTopHead
            // 
            this.panelTopHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.panelTopHead.Controls.Add(this.lblTopHead);
            this.panelTopHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopHead.Location = new System.Drawing.Point(1, 1);
            this.panelTopHead.Name = "panelTopHead";
            this.panelTopHead.Size = new System.Drawing.Size(434, 28);
            this.panelTopHead.TabIndex = 0;
            // 
            // lblTopHead
            // 
            this.lblTopHead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTopHead.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTopHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblTopHead.Location = new System.Drawing.Point(0, 0);
            this.lblTopHead.Name = "lblTopHead";
            this.lblTopHead.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblTopHead.Size = new System.Drawing.Size(434, 28);
            this.lblTopHead.TabIndex = 0;
            this.lblTopHead.Text = "高频报警 TOP10（按发生次数）";
            this.lblTopHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.dgvHistory);
            this.panelRight.Controls.Add(this.panelDetail);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(742, 468);
            this.panelRight.TabIndex = 0;
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AllowUserToResizeRows = false;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistory.ColumnHeadersHeight = 30;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.Location = new System.Drawing.Point(0, 300);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.RowTemplate.Height = 28;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(742, 258);
            this.dgvHistory.TabIndex = 1;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.panelDetail.Controls.Add(this.txtDetail);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDetail.Location = new System.Drawing.Point(0, 0);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(10, 4, 10, 6);
            this.panelDetail.Size = new System.Drawing.Size(742, 300);
            this.panelDetail.TabIndex = 0;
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
            this.txtDetail.Size = new System.Drawing.Size(722, 264);
            this.txtDetail.TabIndex = 1;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(10, 4);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(722, 26);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "选中左侧一条高频报警，查看机台部位与处理说明";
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
            this.flowFilter.Controls.Add(this.lblRange);
            this.flowFilter.Controls.Add(this.cboRange);
            this.flowFilter.Controls.Add(this.lblDevice);
            this.flowFilter.Controls.Add(this.cboDevice);
            this.flowFilter.Controls.Add(this.lblLevel);
            this.flowFilter.Controls.Add(this.cboLevel);
            this.flowFilter.Controls.Add(this.lblPart);
            this.flowFilter.Controls.Add(this.cboPart);
            this.flowFilter.Controls.Add(this.lblRank);
            this.flowFilter.Controls.Add(this.cboRank);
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
            this.txtFind.Size = new System.Drawing.Size(150, 25);
            this.txtFind.TabIndex = 1;
            // 
            // lblRange
            // 
            this.lblRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblRange.Location = new System.Drawing.Point(200, 6);
            this.lblRange.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(38, 26);
            this.lblRange.TabIndex = 2;
            this.lblRange.Text = "区间";
            this.lblRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboRange
            // 
            this.cboRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRange.Location = new System.Drawing.Point(244, 6);
            this.cboRange.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboRange.Name = "cboRange";
            this.cboRange.Size = new System.Drawing.Size(110, 25);
            this.cboRange.TabIndex = 3;
            // 
            // lblDevice
            // 
            this.lblDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblDevice.Location = new System.Drawing.Point(358, 6);
            this.lblDevice.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(38, 26);
            this.lblDevice.TabIndex = 4;
            this.lblDevice.Text = "设备";
            this.lblDevice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboDevice
            // 
            this.cboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboDevice.Location = new System.Drawing.Point(402, 6);
            this.cboDevice.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboDevice.Name = "cboDevice";
            this.cboDevice.Size = new System.Drawing.Size(140, 25);
            this.cboDevice.TabIndex = 5;
            // 
            // lblLevel
            // 
            this.lblLevel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblLevel.Location = new System.Drawing.Point(546, 6);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(38, 26);
            this.lblLevel.TabIndex = 6;
            this.lblLevel.Text = "等级";
            this.lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboLevel
            // 
            this.cboLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLevel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboLevel.Location = new System.Drawing.Point(590, 6);
            this.cboLevel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboLevel.Name = "cboLevel";
            this.cboLevel.Size = new System.Drawing.Size(104, 25);
            this.cboLevel.TabIndex = 7;
            // 
            // lblPart
            // 
            this.lblPart.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblPart.Location = new System.Drawing.Point(698, 6);
            this.lblPart.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblPart.Name = "lblPart";
            this.lblPart.Size = new System.Drawing.Size(38, 26);
            this.lblPart.TabIndex = 8;
            this.lblPart.Text = "部位";
            this.lblPart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboPart
            // 
            this.cboPart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPart.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboPart.Location = new System.Drawing.Point(742, 6);
            this.cboPart.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboPart.Name = "cboPart";
            this.cboPart.Size = new System.Drawing.Size(130, 25);
            this.cboPart.TabIndex = 9;
            // 
            // lblRank
            // 
            this.lblRank.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRank.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblRank.Location = new System.Drawing.Point(876, 6);
            this.lblRank.Margin = new System.Windows.Forms.Padding(4, 6, 2, 4);
            this.lblRank.Name = "lblRank";
            this.lblRank.Size = new System.Drawing.Size(38, 26);
            this.lblRank.TabIndex = 10;
            this.lblRank.Text = "排序";
            this.lblRank.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboRank
            // 
            this.cboRank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRank.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRank.Location = new System.Drawing.Point(920, 6);
            this.cboRank.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboRank.Name = "cboRank";
            this.cboRank.Size = new System.Drawing.Size(116, 25);
            this.cboRank.TabIndex = 11;
            // 
            // chkAuto
            // 
            this.chkAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAuto.Location = new System.Drawing.Point(4, 8);
            this.chkAuto.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Size = new System.Drawing.Size(86, 24);
            this.chkAuto.TabIndex = 0;
            this.chkAuto.Text = "自动刷新";
            this.chkAuto.UseVisualStyleBackColor = true;
            // 
            // numInterval
            // 
            this.numInterval.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numInterval.Location = new System.Drawing.Point(98, 8);
            this.numInterval.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.numInterval.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numInterval.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(58, 25);
            this.numInterval.TabIndex = 1;
            this.numInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInterval.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(164, 8);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(88, 27);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "刷新排行";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnSyncPlc
            // 
            this.btnSyncPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSyncPlc.Location = new System.Drawing.Point(260, 8);
            this.btnSyncPlc.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnSyncPlc.Name = "btnSyncPlc";
            this.btnSyncPlc.Size = new System.Drawing.Size(118, 27);
            this.btnSyncPlc.TabIndex = 3;
            this.btnSyncPlc.Text = "读PLC生成报警";
            this.btnSyncPlc.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            this.btnCopy.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCopy.Location = new System.Drawing.Point(386, 8);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(88, 27);
            this.btnCopy.TabIndex = 4;
            this.btnCopy.Text = "复制榜单";
            this.btnCopy.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(482, 8);
            this.btnExport.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(88, 27);
            this.btnExport.TabIndex = 5;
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
            this.flowStats.Controls.Add(this.lblTotal);
            this.flowStats.Controls.Add(this.lblKinds);
            this.flowStats.Controls.Add(this.lblTop1);
            this.flowStats.Controls.Add(this.lblAvg);
            this.flowStats.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowStats.Location = new System.Drawing.Point(8, 4);
            this.flowStats.Name = "flowStats";
            this.flowStats.Size = new System.Drawing.Size(840, 40);
            this.flowStats.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTotal.Location = new System.Drawing.Point(4, 6);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 6, 18, 4);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(170, 26);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "区间报警 0 次";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKinds
            // 
            this.lblKinds.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKinds.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(78)))), ((int)(((byte)(156)))));
            this.lblKinds.Location = new System.Drawing.Point(196, 6);
            this.lblKinds.Margin = new System.Windows.Forms.Padding(4, 6, 16, 4);
            this.lblKinds.Name = "lblKinds";
            this.lblKinds.Size = new System.Drawing.Size(150, 26);
            this.lblKinds.TabIndex = 1;
            this.lblKinds.Text = "涉及报警码 0 种";
            this.lblKinds.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTop1
            // 
            this.lblTop1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTop1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(78)))), ((int)(((byte)(0)))));
            this.lblTop1.Location = new System.Drawing.Point(366, 6);
            this.lblTop1.Margin = new System.Windows.Forms.Padding(4, 6, 16, 4);
            this.lblTop1.Name = "lblTop1";
            this.lblTop1.Size = new System.Drawing.Size(300, 26);
            this.lblTop1.TabIndex = 2;
            this.lblTop1.Text = "最高频：—";
            this.lblTop1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAvg
            // 
            this.lblAvg.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblAvg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblAvg.Location = new System.Drawing.Point(686, 6);
            this.lblAvg.Margin = new System.Windows.Forms.Padding(4, 6, 16, 4);
            this.lblAvg.Name = "lblAvg";
            this.lblAvg.Size = new System.Drawing.Size(140, 26);
            this.lblAvg.TabIndex = 3;
            this.lblAvg.Text = "日均 0 次";
            this.lblAvg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.labelTitle.Text = "报警 TOP10";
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
            this.labelDescription.Text = "按发生次数（或累计时长）排序的高频报警，用来定位顽固故障：左边看排行，点一条看机台部位与处理说明，下面看该码全部历史";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerRefresh
            // 
            this.timerRefresh.Interval = 30000;
            // 
            // Top10AlarmsUC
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
            this.Name = "Top10AlarmsUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelBody.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTopHead.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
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

        /// <summary>主体（Dock=Fill）：左 TOP10 排行 + 右侧说明与历史</summary>
        private System.Windows.Forms.Panel panelBody;

        /// <summary>左右分栏：左=排行榜，右=处理说明 + 该码历史</summary>
        private System.Windows.Forms.SplitContainer splitMain;

        /// <summary>左：TOP10 排行榜</summary>
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelTopHead;
        private System.Windows.Forms.Label lblTopHead;
        private System.Windows.Forms.ListBox lstTop;

        /// <summary>右：处理说明（上）+ 历史记录（下）</summary>
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.TextBox txtDetail;
        private System.Windows.Forms.DataGridView dgvHistory;

        /// <summary>查询与操作条</summary>
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.ComboBox cboRange;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ComboBox cboLevel;
        private System.Windows.Forms.Label lblPart;
        private System.Windows.Forms.ComboBox cboPart;
        private System.Windows.Forms.Label lblRank;
        private System.Windows.Forms.ComboBox cboRank;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSyncPlc;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnExport;

        /// <summary>顶部统计条</summary>
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.FlowLayoutPanel flowStats;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblKinds;
        private System.Windows.Forms.Label lblTop1;
        private System.Windows.Forms.Label lblAvg;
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

