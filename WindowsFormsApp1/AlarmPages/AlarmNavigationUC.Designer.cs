namespace WindowsFormsApp1.AlarmPages
{
    partial class AlarmNavigationUC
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
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelDescription = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.treeNav = new System.Windows.Forms.TreeView();
            this.panelLeftFoot = new System.Windows.Forms.Panel();
            this.lblPartInfo = new System.Windows.Forms.Label();
            this.panelFind = new System.Windows.Forms.Panel();
            this.flowFind = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.cboLevel = new System.Windows.Forms.ComboBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnExpand = new System.Windows.Forms.Button();
            this.btnCollapse = new System.Windows.Forms.Button();
            this.tabDetail = new System.Windows.Forms.TabControl();
            this.tabGuide = new System.Windows.Forms.TabPage();
            this.txtGuide = new System.Windows.Forms.RichTextBox();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblHistTip = new System.Windows.Forms.Label();
            this.panelDetailHead = new System.Windows.Forms.Panel();
            this.panelHeadText = new System.Windows.Forms.Panel();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblDetailTags = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnNote = new System.Windows.Forms.Button();
            this.btnReadPlc = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblState = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.panelLeftFoot.SuspendLayout();
            this.panelFind.SuspendLayout();
            this.flowFind.SuspendLayout();
            this.tabDetail.SuspendLayout();
            this.tabGuide.SuspendLayout();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.panelDetailHead.SuspendLayout();
            this.panelHeadText.SuspendLayout();
            this.flowActions.SuspendLayout();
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
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTitle.Location = new System.Drawing.Point(16, 8);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1168, 30);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "报警导航";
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
            this.labelDescription.Text = "按「设备部位 → 分类 → 报警码」三级查找处理说明：左边逐级展开，右边看现象、处理步骤与历史记录，可读 PLC 实时状态生成报警记录";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.splitMain);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 64);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.panelMain.Size = new System.Drawing.Size(1200, 636);
            this.panelMain.TabIndex = 1;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(8, 8);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.treeNav);
            this.splitMain.Panel1.Controls.Add(this.panelLeftFoot);
            this.splitMain.Panel1.Controls.Add(this.panelFind);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(0);
            this.splitMain.Panel2.Controls.Add(this.tabDetail);
            this.splitMain.Panel2.Controls.Add(this.panelDetailHead);
            this.splitMain.Panel2.Controls.Add(this.panelStatus);
            this.splitMain.Size = new System.Drawing.Size(1184, 624);
            this.splitMain.SplitterDistance = 380;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // treeNav
            // 
            this.treeNav.BackColor = System.Drawing.Color.White;
            this.treeNav.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeNav.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.treeNav.FullRowSelect = true;
            this.treeNav.HideSelection = false;
            this.treeNav.ItemHeight = 26;
            this.treeNav.Location = new System.Drawing.Point(0, 96);
            this.treeNav.Name = "treeNav";
            this.treeNav.ShowLines = false;
            this.treeNav.Size = new System.Drawing.Size(380, 498);
            this.treeNav.TabIndex = 1;
            // 
            // panelLeftFoot
            // 
            this.panelLeftFoot.Controls.Add(this.lblPartInfo);
            this.panelLeftFoot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelLeftFoot.Location = new System.Drawing.Point(0, 594);
            this.panelLeftFoot.Name = "panelLeftFoot";
            this.panelLeftFoot.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.panelLeftFoot.Size = new System.Drawing.Size(380, 30);
            this.panelLeftFoot.TabIndex = 2;
            // 
            // lblPartInfo
            // 
            this.lblPartInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPartInfo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPartInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblPartInfo.Location = new System.Drawing.Point(8, 0);
            this.lblPartInfo.Name = "lblPartInfo";
            this.lblPartInfo.Size = new System.Drawing.Size(364, 30);
            this.lblPartInfo.TabIndex = 0;
            this.lblPartInfo.Text = "—";
            this.lblPartInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelFind
            // 
            this.panelFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelFind.Controls.Add(this.flowFind);
            this.panelFind.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFind.Location = new System.Drawing.Point(0, 0);
            this.panelFind.Name = "panelFind";
            this.panelFind.Padding = new System.Windows.Forms.Padding(4, 4, 4, 2);
            this.panelFind.Size = new System.Drawing.Size(380, 96);
            this.panelFind.TabIndex = 0;
            // 
            // flowFind
            // 
            this.flowFind.Controls.Add(this.lblFind);
            this.flowFind.Controls.Add(this.txtFind);
            this.flowFind.Controls.Add(this.cboLevel);
            this.flowFind.Controls.Add(this.cboStatus);
            this.flowFind.Controls.Add(this.btnExpand);
            this.flowFind.Controls.Add(this.btnCollapse);
            this.flowFind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFind.Location = new System.Drawing.Point(4, 4);
            this.flowFind.Name = "flowFind";
            this.flowFind.Size = new System.Drawing.Size(372, 90);
            this.flowFind.TabIndex = 0;
            this.flowFind.WrapContents = true;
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
            this.txtFind.Size = new System.Drawing.Size(196, 25);
            this.txtFind.TabIndex = 1;
            // 
            // cboLevel
            // 
            this.cboLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLevel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboLevel.Location = new System.Drawing.Point(250, 6);
            this.cboLevel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.cboLevel.Name = "cboLevel";
            this.cboLevel.Size = new System.Drawing.Size(108, 25);
            this.cboLevel.TabIndex = 2;
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboStatus.Location = new System.Drawing.Point(4, 41);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(150, 25);
            this.cboStatus.TabIndex = 3;
            // 
            // btnExpand
            // 
            this.btnExpand.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExpand.Location = new System.Drawing.Point(162, 41);
            this.btnExpand.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExpand.Name = "btnExpand";
            this.btnExpand.Size = new System.Drawing.Size(72, 27);
            this.btnExpand.TabIndex = 4;
            this.btnExpand.Text = "全部展开";
            this.btnExpand.UseVisualStyleBackColor = true;
            // 
            // btnCollapse
            // 
            this.btnCollapse.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCollapse.Location = new System.Drawing.Point(242, 41);
            this.btnCollapse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCollapse.Name = "btnCollapse";
            this.btnCollapse.Size = new System.Drawing.Size(72, 27);
            this.btnCollapse.TabIndex = 5;
            this.btnCollapse.Text = "全部折叠";
            this.btnCollapse.UseVisualStyleBackColor = true;
            // 
            // tabDetail
            // 
            this.tabDetail.Controls.Add(this.tabGuide);
            this.tabDetail.Controls.Add(this.tabHistory);
            this.tabDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDetail.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tabDetail.Location = new System.Drawing.Point(0, 96);
            this.tabDetail.Name = "tabDetail";
            this.tabDetail.SelectedIndex = 0;
            this.tabDetail.Size = new System.Drawing.Size(798, 498);
            this.tabDetail.TabIndex = 1;
            // 
            // tabGuide
            // 
            this.tabGuide.BackColor = System.Drawing.Color.White;
            this.tabGuide.Controls.Add(this.txtGuide);
            this.tabGuide.Location = new System.Drawing.Point(4, 26);
            this.tabGuide.Name = "tabGuide";
            this.tabGuide.Padding = new System.Windows.Forms.Padding(8);
            this.tabGuide.Size = new System.Drawing.Size(790, 468);
            this.tabGuide.TabIndex = 0;
            this.tabGuide.Text = "处理说明";
            // 
            // txtGuide
            // 
            this.txtGuide.BackColor = System.Drawing.Color.White;
            this.txtGuide.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGuide.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtGuide.Location = new System.Drawing.Point(8, 8);
            this.txtGuide.Name = "txtGuide";
            this.txtGuide.ReadOnly = true;
            this.txtGuide.Size = new System.Drawing.Size(774, 452);
            this.txtGuide.TabIndex = 0;
            this.txtGuide.Text = "";
            // 
            // tabHistory
            // 
            this.tabHistory.Controls.Add(this.dgvHistory);
            this.tabHistory.Controls.Add(this.lblHistTip);
            this.tabHistory.Location = new System.Drawing.Point(4, 26);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Padding = new System.Windows.Forms.Padding(8);
            this.tabHistory.Size = new System.Drawing.Size(790, 468);
            this.tabHistory.TabIndex = 1;
            this.tabHistory.Text = "历史记录";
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
            this.dgvHistory.Location = new System.Drawing.Point(8, 8);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.RowTemplate.Height = 26;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(774, 426);
            this.dgvHistory.TabIndex = 0;
            // 
            // lblHistTip
            // 
            this.lblHistTip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHistTip.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHistTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblHistTip.Location = new System.Drawing.Point(8, 434);
            this.lblHistTip.Name = "lblHistTip";
            this.lblHistTip.Size = new System.Drawing.Size(774, 26);
            this.lblHistTip.TabIndex = 1;
            this.lblHistTip.Text = "选中一条未闭环记录后点右上「确认闭环」即完成处理留痕";
            this.lblHistTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelDetailHead
            // 
            this.panelDetailHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelDetailHead.Controls.Add(this.panelHeadText);
            this.panelDetailHead.Controls.Add(this.flowActions);
            this.panelDetailHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDetailHead.Location = new System.Drawing.Point(0, 0);
            this.panelDetailHead.Name = "panelDetailHead";
            this.panelDetailHead.Padding = new System.Windows.Forms.Padding(12, 6, 8, 6);
            this.panelDetailHead.Size = new System.Drawing.Size(798, 96);
            this.panelDetailHead.TabIndex = 0;
            // 
            // panelHeadText
            // 
            this.panelHeadText.Controls.Add(this.lblDetailTags);
            this.panelHeadText.Controls.Add(this.lblDetailTitle);
            this.panelHeadText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeadText.Location = new System.Drawing.Point(12, 6);
            this.panelHeadText.Name = "panelHeadText";
            this.panelHeadText.Size = new System.Drawing.Size(354, 84);
            this.panelHeadText.TabIndex = 0;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(354, 30);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "请在左侧选择报警码";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDetailTags
            // 
            this.lblDetailTags.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailTags.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTags.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblDetailTags.Location = new System.Drawing.Point(0, 30);
            this.lblDetailTags.Name = "lblDetailTags";
            this.lblDetailTags.Size = new System.Drawing.Size(354, 54);
            this.lblDetailTags.TabIndex = 1;
            this.lblDetailTags.Text = "—";
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.btnCopy);
            this.flowActions.Controls.Add(this.btnNote);
            this.flowActions.Controls.Add(this.btnReadPlc);
            this.flowActions.Controls.Add(this.btnReload);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowActions.Location = new System.Drawing.Point(366, 6);
            this.flowActions.Name = "flowActions";
            this.flowActions.Size = new System.Drawing.Size(424, 84);
            this.flowActions.TabIndex = 1;
            this.flowActions.WrapContents = false;
            // 
            // btnCopy
            // 
            this.btnCopy.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCopy.Location = new System.Drawing.Point(332, 4);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(92, 28);
            this.btnCopy.TabIndex = 0;
            this.btnCopy.Text = "复制说明";
            this.btnCopy.UseVisualStyleBackColor = true;
            // 
            // btnNote
            // 
            this.btnNote.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNote.Location = new System.Drawing.Point(236, 4);
            this.btnNote.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.btnNote.Name = "btnNote";
            this.btnNote.Size = new System.Drawing.Size(92, 28);
            this.btnNote.TabIndex = 1;
            this.btnNote.Text = "确认闭环";
            this.btnNote.UseVisualStyleBackColor = true;
            // 
            // btnReadPlc
            // 
            this.btnReadPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReadPlc.Location = new System.Drawing.Point(110, 4);
            this.btnReadPlc.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.btnReadPlc.Name = "btnReadPlc";
            this.btnReadPlc.Size = new System.Drawing.Size(122, 28);
            this.btnReadPlc.TabIndex = 2;
            this.btnReadPlc.Text = "读PLC并生成";
            this.btnReadPlc.UseVisualStyleBackColor = true;
            // 
            // btnReload
            // 
            this.btnReload.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReload.Location = new System.Drawing.Point(4, 4);
            this.btnReload.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(102, 28);
            this.btnReload.TabIndex = 3;
            this.btnReload.Text = "重载映射表";
            this.btnReload.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblState);
            this.panelStatus.Controls.Add(this.lblSummary);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 594);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.panelStatus.Size = new System.Drawing.Size(798, 30);
            this.panelStatus.TabIndex = 2;
            // 
            // lblState
            // 
            this.lblState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(98)))), ((int)(((byte)(102)))));
            this.lblState.Location = new System.Drawing.Point(8, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(330, 30);
            this.lblState.TabIndex = 0;
            this.lblState.Text = "就绪";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSummary.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblSummary.Location = new System.Drawing.Point(338, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(452, 30);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "—";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AlarmNavigationUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "AlarmNavigationUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelLeftFoot.ResumeLayout(false);
            this.panelFind.ResumeLayout(false);
            this.flowFind.ResumeLayout(false);
            this.flowFind.PerformLayout();
            this.tabDetail.ResumeLayout(false);
            this.tabGuide.ResumeLayout(false);
            this.tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.panelDetailHead.ResumeLayout(false);
            this.panelHeadText.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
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

        /// <summary>主内容区（Dock=Fill）：左右分栏</summary>
        private System.Windows.Forms.Panel panelMain;

        /// <summary>左右分栏：左=报警分类树，右=处理说明 / 历史记录</summary>
        private System.Windows.Forms.SplitContainer splitMain;

        /// <summary>左：查找条件区（查找框 + 等级 / 状态过滤 + 展开折叠）</summary>
        private System.Windows.Forms.Panel panelFind;
        private System.Windows.Forms.FlowLayoutPanel flowFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.ComboBox cboLevel;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnExpand;
        private System.Windows.Forms.Button btnCollapse;

        /// <summary>左：多级分类树（部位 → 报警码）</summary>
        private System.Windows.Forms.TreeView treeNav;

        /// <summary>左页脚：条目统计</summary>
        private System.Windows.Forms.Panel panelLeftFoot;
        private System.Windows.Forms.Label lblPartInfo;

        /// <summary>右：详情标题区（标题 + 标签 + 操作按钮）</summary>
        private System.Windows.Forms.Panel panelDetailHead;
        private System.Windows.Forms.Panel panelHeadText;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailTags;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnNote;
        private System.Windows.Forms.Button btnReadPlc;
        private System.Windows.Forms.Button btnReload;

        /// <summary>右：说明 / 历史页签</summary>
        private System.Windows.Forms.TabControl tabDetail;
        private System.Windows.Forms.TabPage tabGuide;
        private System.Windows.Forms.RichTextBox txtGuide;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblHistTip;

        /// <summary>右页脚：状态 + 汇总</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblSummary;

        /// <summary>按钮提示</summary>
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
