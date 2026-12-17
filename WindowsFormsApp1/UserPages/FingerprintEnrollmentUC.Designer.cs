namespace WindowsFormsApp1.UserPages
{
    partial class FingerprintEnrollmentUC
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.gridFingerprints = new System.Windows.Forms.DataGridView();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.flowSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.labelKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.chkOnlyEnabled = new System.Windows.Forms.CheckBox();
            this.lblListSummary = new System.Windows.Forms.Label();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.tableDetail = new System.Windows.Forms.TableLayoutPanel();
            this.labelUserCaption = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.labelUserInfoCaption = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.labelFingerCaption = new System.Windows.Forms.Label();
            this.cboFinger = new System.Windows.Forms.ComboBox();
            this.labelRoleCaption = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.labelRemarkCaption = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.labelCaptureCaption = new System.Windows.Forms.Label();
            this.lblCapture = new System.Windows.Forms.Label();
            this.btnCapture = new System.Windows.Forms.Button();
            this.lblDetailHint = new System.Windows.Forms.Label();
            this.labelDetailTitle = new System.Windows.Forms.Label();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnEnroll = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnToggle = new System.Windows.Forms.Button();
            this.btnBind = new System.Windows.Forms.Button();
            this.btnVerify = new System.Windows.Forms.Button();
            this.lblDbState = new System.Windows.Forms.Label();
            this.panelLog = new System.Windows.Forms.Panel();
            this.gridLogs = new System.Windows.Forms.DataGridView();
            this.panelLogHeader = new System.Windows.Forms.Panel();
            this.flowLog = new System.Windows.Forms.FlowLayoutPanel();
            this.labelLogTitle = new System.Windows.Forms.Label();
            this.cboLogType = new System.Windows.Forms.ComboBox();
            this.chkOnlySelected = new System.Windows.Forms.CheckBox();
            this.btnLogRefresh = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFingerprints)).BeginInit();
            this.panelSearch.SuspendLayout();
            this.flowSearch.SuspendLayout();
            this.panelDetail.SuspendLayout();
            this.tableDetail.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.panelLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLogs)).BeginInit();
            this.panelLogHeader.SuspendLayout();
            this.flowLog.SuspendLayout();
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
            this.labelDescription.Text = "操作员指纹录入、删除与权限绑定：采集 3 次生成模板并绑定角色，指纹即可作为登录 / 授权凭证；下方为指纹档案操作日志。";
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
            this.labelTitle.Text = "指纹登记";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.splitMain);
            this.panelContent.Controls.Add(this.flowToolbar);
            this.panelContent.Controls.Add(this.panelLog);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // splitMain
            // 
            this.splitMain.BackColor = System.Drawing.Color.White;
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitMain.Location = new System.Drawing.Point(12, 58);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.gridFingerprints);
            this.splitMain.Panel1.Controls.Add(this.panelSearch);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.panelDetail);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.splitMain.Size = new System.Drawing.Size(1176, 314);
            this.splitMain.SplitterDistance = 778;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // gridFingerprints
            // 
            this.gridFingerprints.AllowUserToAddRows = false;
            this.gridFingerprints.AllowUserToDeleteRows = false;
            this.gridFingerprints.AllowUserToOrderColumns = true;
            this.gridFingerprints.AllowUserToResizeRows = false;
            this.gridFingerprints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridFingerprints.BackgroundColor = System.Drawing.Color.White;
            this.gridFingerprints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridFingerprints.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridFingerprints.ColumnHeadersHeight = 32;
            this.gridFingerprints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridFingerprints.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridFingerprints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFingerprints.EnableHeadersVisualStyles = false;
            this.gridFingerprints.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridFingerprints.Location = new System.Drawing.Point(0, 48);
            this.gridFingerprints.MultiSelect = false;
            this.gridFingerprints.Name = "gridFingerprints";
            this.gridFingerprints.ReadOnly = true;
            this.gridFingerprints.RowHeadersVisible = false;
            this.gridFingerprints.RowHeadersWidth = 62;
            this.gridFingerprints.RowTemplate.Height = 30;
            this.gridFingerprints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridFingerprints.Size = new System.Drawing.Size(774, 266);
            this.gridFingerprints.TabIndex = 1;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.flowSearch);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(774, 48);
            this.panelSearch.TabIndex = 0;
            // 
            // flowSearch
            // 
            this.flowSearch.AutoScroll = true;
            this.flowSearch.Controls.Add(this.labelKeyword);
            this.flowSearch.Controls.Add(this.txtKeyword);
            this.flowSearch.Controls.Add(this.chkOnlyEnabled);
            this.flowSearch.Controls.Add(this.lblListSummary);
            this.flowSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSearch.Location = new System.Drawing.Point(0, 0);
            this.flowSearch.Name = "flowSearch";
            this.flowSearch.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.flowSearch.Size = new System.Drawing.Size(774, 48);
            this.flowSearch.TabIndex = 0;
            // 
            // labelKeyword
            // 
            this.labelKeyword.AutoSize = true;
            this.labelKeyword.Location = new System.Drawing.Point(4, 15);
            this.labelKeyword.Margin = new System.Windows.Forms.Padding(4, 9, 4, 0);
            this.labelKeyword.Name = "labelKeyword";
            this.labelKeyword.Size = new System.Drawing.Size(82, 24);
            this.labelKeyword.TabIndex = 0;
            this.labelKeyword.Text = "关键字：";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(90, 12);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(200, 31);
            this.txtKeyword.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtKeyword, "按姓名 / 账号 / 工号模糊查询，回车即查询");
            // 
            // chkOnlyEnabled
            // 
            this.chkOnlyEnabled.AutoSize = true;
            this.chkOnlyEnabled.Location = new System.Drawing.Point(306, 16);
            this.chkOnlyEnabled.Margin = new System.Windows.Forms.Padding(16, 10, 0, 0);
            this.chkOnlyEnabled.Name = "chkOnlyEnabled";
            this.chkOnlyEnabled.Size = new System.Drawing.Size(126, 28);
            this.chkOnlyEnabled.TabIndex = 2;
            this.chkOnlyEnabled.Text = "仅显示启用";
            this.chkOnlyEnabled.UseVisualStyleBackColor = true;
            // 
            // lblListSummary
            // 
            this.lblListSummary.AutoSize = true;
            this.lblListSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.lblListSummary.Location = new System.Drawing.Point(448, 15);
            this.lblListSummary.Margin = new System.Windows.Forms.Padding(16, 9, 0, 0);
            this.lblListSummary.Name = "lblListSummary";
            this.lblListSummary.Size = new System.Drawing.Size(82, 24);
            this.lblListSummary.TabIndex = 3;
            this.lblListSummary.Text = "尚未查询";
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelDetail.Controls.Add(this.tableDetail);
            this.panelDetail.Controls.Add(this.labelDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Location = new System.Drawing.Point(4, 0);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.panelDetail.Size = new System.Drawing.Size(388, 314);
            this.panelDetail.TabIndex = 0;
            // 
            // tableDetail
            // 
            this.tableDetail.ColumnCount = 2;
            this.tableDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tableDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetail.Controls.Add(this.labelUserCaption, 0, 0);
            this.tableDetail.Controls.Add(this.cboUser, 1, 0);
            this.tableDetail.Controls.Add(this.labelUserInfoCaption, 0, 1);
            this.tableDetail.Controls.Add(this.lblUserInfo, 1, 1);
            this.tableDetail.Controls.Add(this.labelFingerCaption, 0, 2);
            this.tableDetail.Controls.Add(this.cboFinger, 1, 2);
            this.tableDetail.Controls.Add(this.labelRoleCaption, 0, 3);
            this.tableDetail.Controls.Add(this.cboRole, 1, 3);
            this.tableDetail.Controls.Add(this.labelRemarkCaption, 0, 4);
            this.tableDetail.Controls.Add(this.txtRemark, 1, 4);
            this.tableDetail.Controls.Add(this.labelCaptureCaption, 0, 5);
            this.tableDetail.Controls.Add(this.lblCapture, 1, 5);
            this.tableDetail.Controls.Add(this.btnCapture, 1, 6);
            this.tableDetail.Controls.Add(this.lblDetailHint, 1, 7);
            this.tableDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDetail.Location = new System.Drawing.Point(10, 32);
            this.tableDetail.Name = "tableDetail";
            this.tableDetail.RowCount = 8;
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetail.Size = new System.Drawing.Size(368, 276);
            this.tableDetail.TabIndex = 1;
            // 
            // labelUserCaption
            // 
            this.labelUserCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelUserCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.labelUserCaption.Location = new System.Drawing.Point(3, 0);
            this.labelUserCaption.Name = "labelUserCaption";
            this.labelUserCaption.Size = new System.Drawing.Size(70, 34);
            this.labelUserCaption.TabIndex = 0;
            this.labelUserCaption.Text = "操作员";
            this.labelUserCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboUser
            // 
            this.cboUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(76, 6);
            this.cboUser.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(292, 32);
            this.cboUser.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cboUser, "来自 tb_user 的启用账号；指纹登记必须挂到一个操作员账号上");
            // 
            // labelUserInfoCaption
            // 
            this.labelUserInfoCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelUserInfoCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.labelUserInfoCaption.Location = new System.Drawing.Point(3, 34);
            this.labelUserInfoCaption.Name = "labelUserInfoCaption";
            this.labelUserInfoCaption.Size = new System.Drawing.Size(70, 26);
            this.labelUserInfoCaption.TabIndex = 2;
            this.labelUserInfoCaption.Text = "账号/工号";
            this.labelUserInfoCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.AutoEllipsis = true;
            this.lblUserInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblUserInfo.Location = new System.Drawing.Point(79, 34);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(286, 26);
            this.lblUserInfo.TabIndex = 3;
            this.lblUserInfo.Text = "-";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelFingerCaption
            // 
            this.labelFingerCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelFingerCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.labelFingerCaption.Location = new System.Drawing.Point(3, 60);
            this.labelFingerCaption.Name = "labelFingerCaption";
            this.labelFingerCaption.Size = new System.Drawing.Size(70, 34);
            this.labelFingerCaption.TabIndex = 4;
            this.labelFingerCaption.Text = "手指";
            this.labelFingerCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboFinger
            // 
            this.cboFinger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboFinger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFinger.FormattingEnabled = true;
            this.cboFinger.Location = new System.Drawing.Point(76, 66);
            this.cboFinger.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboFinger.Name = "cboFinger";
            this.cboFinger.Size = new System.Drawing.Size(292, 32);
            this.cboFinger.TabIndex = 5;
            this.toolTip1.SetToolTip(this.cboFinger, "同一操作员的同一根手指只能登记一条，重复登记会覆盖旧模板");
            // 
            // labelRoleCaption
            // 
            this.labelRoleCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoleCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.labelRoleCaption.Location = new System.Drawing.Point(3, 94);
            this.labelRoleCaption.Name = "labelRoleCaption";
            this.labelRoleCaption.Size = new System.Drawing.Size(70, 34);
            this.labelRoleCaption.TabIndex = 6;
            this.labelRoleCaption.Text = "权限角色";
            this.labelRoleCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboRole
            // 
            this.cboRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.FormattingEnabled = true;
            this.cboRole.Location = new System.Drawing.Point(76, 100);
            this.cboRole.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(292, 32);
            this.cboRole.TabIndex = 7;
            this.toolTip1.SetToolTip(this.cboRole, "来自 tb_role；指纹识别通过后按该角色等级授权");
            // 
            // labelRemarkCaption
            // 
            this.labelRemarkCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRemarkCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.labelRemarkCaption.Location = new System.Drawing.Point(3, 128);
            this.labelRemarkCaption.Name = "labelRemarkCaption";
            this.labelRemarkCaption.Size = new System.Drawing.Size(70, 34);
            this.labelRemarkCaption.TabIndex = 8;
            this.labelRemarkCaption.Text = "备注";
            this.labelRemarkCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRemark
            // 
            this.txtRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemark.Location = new System.Drawing.Point(76, 134);
            this.txtRemark.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(292, 31);
            this.txtRemark.TabIndex = 9;
            // 
            // labelCaptureCaption
            // 
            this.labelCaptureCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCaptureCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.labelCaptureCaption.Location = new System.Drawing.Point(3, 162);
            this.labelCaptureCaption.Name = "labelCaptureCaption";
            this.labelCaptureCaption.Size = new System.Drawing.Size(70, 26);
            this.labelCaptureCaption.TabIndex = 10;
            this.labelCaptureCaption.Text = "采集状态";
            this.labelCaptureCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCapture
            // 
            this.lblCapture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblCapture.Location = new System.Drawing.Point(79, 162);
            this.lblCapture.Name = "lblCapture";
            this.lblCapture.Size = new System.Drawing.Size(286, 26);
            this.lblCapture.TabIndex = 11;
            this.lblCapture.Text = "未采集（需要 3 次按压）";
            this.lblCapture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCapture
            // 
            this.btnCapture.Location = new System.Drawing.Point(76, 194);
            this.btnCapture.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(144, 32);
            this.btnCapture.TabIndex = 12;
            this.btnCapture.Text = "采集指纹（3 次）";
            this.btnCapture.UseVisualStyleBackColor = true;
            // 
            // lblDetailHint
            // 
            this.tableDetail.SetColumnSpan(this.lblDetailHint, 2);
            this.lblDetailHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblDetailHint.Location = new System.Drawing.Point(3, 284);
            this.lblDetailHint.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblDetailHint.Name = "lblDetailHint";
            this.lblDetailHint.Size = new System.Drawing.Size(362, 44);
            this.lblDetailHint.TabIndex = 13;
            this.lblDetailHint.Text = "步骤：选操作员 → 选手指 → 采集 3 次 → 选角色\r\n再点上方“指纹登记”保存；双击左侧记录可载入原信息。";
            this.lblDetailHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelDetailTitle
            // 
            this.labelDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelDetailTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelDetailTitle.Location = new System.Drawing.Point(10, 6);
            this.labelDetailTitle.Name = "labelDetailTitle";
            this.labelDetailTitle.Size = new System.Drawing.Size(368, 26);
            this.labelDetailTitle.TabIndex = 0;
            this.labelDetailTitle.Text = "登记信息";
            this.labelDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowToolbar
            // 
            this.flowToolbar.BackColor = System.Drawing.Color.White;
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnEnroll);
            this.flowToolbar.Controls.Add(this.btnDelete);
            this.flowToolbar.Controls.Add(this.btnToggle);
            this.flowToolbar.Controls.Add(this.btnBind);
            this.flowToolbar.Controls.Add(this.btnVerify);
            this.flowToolbar.Controls.Add(this.lblDbState);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Location = new System.Drawing.Point(12, 12);
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flowToolbar.Size = new System.Drawing.Size(1176, 46);
            this.flowToolbar.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(0, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(88, 32);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnEnroll
            // 
            this.btnEnroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.btnEnroll.FlatAppearance.BorderSize = 0;
            this.btnEnroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnroll.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEnroll.ForeColor = System.Drawing.Color.White;
            this.btnEnroll.Location = new System.Drawing.Point(96, 4);
            this.btnEnroll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.Size = new System.Drawing.Size(104, 32);
            this.btnEnroll.TabIndex = 1;
            this.btnEnroll.Text = "指纹登记";
            this.btnEnroll.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(208, 4);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(104, 32);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "删除指纹";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnToggle
            // 
            this.btnToggle.Location = new System.Drawing.Point(320, 4);
            this.btnToggle.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(104, 32);
            this.btnToggle.TabIndex = 3;
            this.btnToggle.Text = "启用/停用";
            this.btnToggle.UseVisualStyleBackColor = true;
            // 
            // btnBind
            // 
            this.btnBind.Location = new System.Drawing.Point(432, 4);
            this.btnBind.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBind.Name = "btnBind";
            this.btnBind.Size = new System.Drawing.Size(104, 32);
            this.btnBind.TabIndex = 4;
            this.btnBind.Text = "绑定权限";
            this.btnBind.UseVisualStyleBackColor = true;
            // 
            // btnVerify
            // 
            this.btnVerify.Location = new System.Drawing.Point(544, 4);
            this.btnVerify.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(104, 32);
            this.btnVerify.TabIndex = 5;
            this.btnVerify.Text = "模拟识别";
            this.toolTip1.SetToolTip(this.btnVerify, "模拟一次指纹按压，校验模板并返回该指纹绑定的权限角色");
            this.btnVerify.UseVisualStyleBackColor = true;
            // 
            // lblDbState
            // 
            this.lblDbState.AutoSize = true;
            this.lblDbState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblDbState.Location = new System.Drawing.Point(663, 11);
            this.lblDbState.Margin = new System.Windows.Forms.Padding(7, 7, 0, 0);
            this.lblDbState.Name = "lblDbState";
            this.lblDbState.Size = new System.Drawing.Size(136, 24);
            this.lblDbState.TabIndex = 6;
            this.lblDbState.Text = "数据库：未连接";
            // 
            // panelLog
            // 
            this.panelLog.Controls.Add(this.gridLogs);
            this.panelLog.Controls.Add(this.panelLogHeader);
            this.panelLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelLog.Location = new System.Drawing.Point(12, 372);
            this.panelLog.Name = "panelLog";
            this.panelLog.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.panelLog.Size = new System.Drawing.Size(1176, 222);
            this.panelLog.TabIndex = 2;
            // 
            // gridLogs
            // 
            this.gridLogs.AllowUserToAddRows = false;
            this.gridLogs.AllowUserToDeleteRows = false;
            this.gridLogs.AllowUserToResizeRows = false;
            this.gridLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridLogs.BackgroundColor = System.Drawing.Color.White;
            this.gridLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridLogs.ColumnHeadersHeight = 30;
            this.gridLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridLogs.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLogs.EnableHeadersVisualStyles = false;
            this.gridLogs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridLogs.Location = new System.Drawing.Point(0, 42);
            this.gridLogs.MultiSelect = false;
            this.gridLogs.Name = "gridLogs";
            this.gridLogs.ReadOnly = true;
            this.gridLogs.RowHeadersVisible = false;
            this.gridLogs.RowHeadersWidth = 62;
            this.gridLogs.RowTemplate.Height = 26;
            this.gridLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridLogs.Size = new System.Drawing.Size(1176, 180);
            this.gridLogs.TabIndex = 1;
            // 
            // panelLogHeader
            // 
            this.panelLogHeader.Controls.Add(this.flowLog);
            this.panelLogHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogHeader.Location = new System.Drawing.Point(0, 6);
            this.panelLogHeader.Name = "panelLogHeader";
            this.panelLogHeader.Size = new System.Drawing.Size(1176, 36);
            this.panelLogHeader.TabIndex = 0;
            // 
            // flowLog
            // 
            this.flowLog.Controls.Add(this.labelLogTitle);
            this.flowLog.Controls.Add(this.cboLogType);
            this.flowLog.Controls.Add(this.chkOnlySelected);
            this.flowLog.Controls.Add(this.btnLogRefresh);
            this.flowLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLog.Location = new System.Drawing.Point(0, 0);
            this.flowLog.Name = "flowLog";
            this.flowLog.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.flowLog.Size = new System.Drawing.Size(1176, 36);
            this.flowLog.TabIndex = 0;
            // 
            // labelLogTitle
            // 
            this.labelLogTitle.AutoSize = true;
            this.labelLogTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelLogTitle.Location = new System.Drawing.Point(0, 9);
            this.labelLogTitle.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.labelLogTitle.Name = "labelLogTitle";
            this.labelLogTitle.Size = new System.Drawing.Size(84, 25);
            this.labelLogTitle.TabIndex = 0;
            this.labelLogTitle.Text = "操作日志";
            // 
            // cboLogType
            // 
            this.cboLogType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLogType.FormattingEnabled = true;
            this.cboLogType.Location = new System.Drawing.Point(94, 7);
            this.cboLogType.Margin = new System.Windows.Forms.Padding(2, 4, 8, 0);
            this.cboLogType.Name = "cboLogType";
            this.cboLogType.Size = new System.Drawing.Size(110, 32);
            this.cboLogType.TabIndex = 1;
            // 
            // chkOnlySelected
            // 
            this.chkOnlySelected.AutoSize = true;
            this.chkOnlySelected.Location = new System.Drawing.Point(215, 9);
            this.chkOnlySelected.Margin = new System.Windows.Forms.Padding(3, 6, 6, 0);
            this.chkOnlySelected.Name = "chkOnlySelected";
            this.chkOnlySelected.Size = new System.Drawing.Size(126, 28);
            this.chkOnlySelected.TabIndex = 2;
            this.chkOnlySelected.Text = "仅选中指纹";
            this.chkOnlySelected.UseVisualStyleBackColor = true;
            // 
            // btnLogRefresh
            // 
            this.btnLogRefresh.Location = new System.Drawing.Point(350, 7);
            this.btnLogRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 0, 0);
            this.btnLogRefresh.Name = "btnLogRefresh";
            this.btnLogRefresh.Size = new System.Drawing.Size(72, 28);
            this.btnLogRefresh.TabIndex = 3;
            this.btnLogRefresh.Text = "刷新";
            this.btnLogRefresh.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblHint);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(12, 594);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1176, 30);
            this.panelStatus.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(856, 30);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblHint.Location = new System.Drawing.Point(856, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(320, 30);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "0 条指纹 / 0 条启用";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FingerprintEnrollmentUC
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "FingerprintEnrollmentUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridFingerprints)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.flowSearch.ResumeLayout(false);
            this.flowSearch.PerformLayout();
            this.panelDetail.ResumeLayout(false);
            this.tableDetail.ResumeLayout(false);
            this.tableDetail.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.panelLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridLogs)).EndInit();
            this.panelLogHeader.ResumeLayout(false);
            this.flowLog.ResumeLayout(false);
            this.flowLog.PerformLayout();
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
        /// <summary>内容区（Dock=Fill）：业务控件加到这里</summary>
        private System.Windows.Forms.Panel panelContent;
        /// <summary>顶部工具栏：刷新 / 指纹登记 / 删除 / 启停 / 绑定权限 / 模拟识别</summary>
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnRefresh;
        /// <summary>指纹登记：采集 3 次并落库（工具栏主按钮）</summary>
        private System.Windows.Forms.Button btnEnroll;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Button btnBind;
        private System.Windows.Forms.Button btnVerify;
        /// <summary>数据库连接状态提示</summary>
        private System.Windows.Forms.Label lblDbState;
        /// <summary>左侧指纹档案 / 右侧登记信息 的左右分栏</summary>
        private System.Windows.Forms.SplitContainer splitMain;
        /// <summary>指纹档案表</summary>
        private System.Windows.Forms.DataGridView gridFingerprints;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.FlowLayoutPanel flowSearch;
        private System.Windows.Forms.Label labelKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.CheckBox chkOnlyEnabled;
        private System.Windows.Forms.Label lblListSummary;
        /// <summary>右侧登记信息容器</summary>
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label labelDetailTitle;
        /// <summary>登记表单：操作员 / 手指 / 权限角色 / 备注 / 采集状态</summary>
        private System.Windows.Forms.TableLayoutPanel tableDetail;
        private System.Windows.Forms.Label labelUserCaption;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Label labelUserInfoCaption;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label labelFingerCaption;
        private System.Windows.Forms.ComboBox cboFinger;
        private System.Windows.Forms.Label labelRoleCaption;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Label labelRemarkCaption;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label labelCaptureCaption;
        private System.Windows.Forms.Label lblCapture;
        private System.Windows.Forms.Button btnCapture;
        /// <summary>操作步骤提示</summary>
        private System.Windows.Forms.Label lblDetailHint;
        /// <summary>操作日志容器（底部通栏）</summary>
        private System.Windows.Forms.Panel panelLog;
        private System.Windows.Forms.DataGridView gridLogs;
        private System.Windows.Forms.Panel panelLogHeader;
        private System.Windows.Forms.FlowLayoutPanel flowLog;
        private System.Windows.Forms.Label labelLogTitle;
        private System.Windows.Forms.ComboBox cboLogType;
        private System.Windows.Forms.CheckBox chkOnlySelected;
        private System.Windows.Forms.Button btnLogRefresh;
        /// <summary>底部状态栏</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
