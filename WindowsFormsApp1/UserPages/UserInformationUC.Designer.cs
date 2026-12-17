namespace WindowsFormsApp1.UserPages
{
    partial class UserInformationUC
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
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.panelLog = new System.Windows.Forms.Panel();
            this.gridLogs = new System.Windows.Forms.DataGridView();
            this.panelLogHeader = new System.Windows.Forms.Panel();
            this.flowLog = new System.Windows.Forms.FlowLayoutPanel();
            this.labelLogTitle = new System.Windows.Forms.Label();
            this.cboLogType = new System.Windows.Forms.ComboBox();
            this.btnLogRefresh = new System.Windows.Forms.Button();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.flowSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.labelKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.chkOnlyEnabled = new System.Windows.Forms.CheckBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.panelCard = new System.Windows.Forms.Panel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnToggle = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblDbState = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblSession = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            this.panelLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLogs)).BeginInit();
            this.panelLogHeader.SuspendLayout();
            this.flowLog.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.flowSearch.SuspendLayout();
            this.flowToolbar.SuspendLayout();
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
            this.labelDescription.Text = "按账号 / 姓名模糊查询 tb_user，查看工号、角色、状态与登录情况；支持用户注册、登录、编辑、重置密码，右侧以简历卡片展示完整档案。";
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
            this.labelTitle.Text = "用户信息";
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
            this.splitMain.Panel1.Controls.Add(this.gridUsers);
            this.splitMain.Panel1.Controls.Add(this.panelLog);
            this.splitMain.Panel1.Controls.Add(this.panelSearch);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.panelCard);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.splitMain.Size = new System.Drawing.Size(1176, 536);
            this.splitMain.SplitterDistance = 698;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // gridUsers
            // 
            this.gridUsers.AllowUserToAddRows = false;
            this.gridUsers.AllowUserToDeleteRows = false;
            this.gridUsers.AllowUserToOrderColumns = true;
            this.gridUsers.AllowUserToResizeRows = false;
            this.gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUsers.BackgroundColor = System.Drawing.Color.White;
            this.gridUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridUsers.ColumnHeadersHeight = 32;
            this.gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridUsers.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsers.EnableHeadersVisualStyles = false;
            this.gridUsers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridUsers.Location = new System.Drawing.Point(0, 46);
            this.gridUsers.MultiSelect = false;
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.ReadOnly = true;
            this.gridUsers.RowHeadersVisible = false;
            this.gridUsers.RowHeadersWidth = 62;
            this.gridUsers.RowTemplate.Height = 30;
            this.gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsers.Size = new System.Drawing.Size(694, 324);
            this.gridUsers.TabIndex = 1;
            // 
            // panelLog
            // 
            this.panelLog.Controls.Add(this.gridLogs);
            this.panelLog.Controls.Add(this.panelLogHeader);
            this.panelLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelLog.Location = new System.Drawing.Point(0, 370);
            this.panelLog.Name = "panelLog";
            this.panelLog.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.panelLog.Size = new System.Drawing.Size(694, 166);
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
            this.gridLogs.ColumnHeadersHeight = 28;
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
            this.gridLogs.Location = new System.Drawing.Point(0, 34);
            this.gridLogs.MultiSelect = false;
            this.gridLogs.Name = "gridLogs";
            this.gridLogs.ReadOnly = true;
            this.gridLogs.RowHeadersVisible = false;
            this.gridLogs.RowHeadersWidth = 62;
            this.gridLogs.RowTemplate.Height = 26;
            this.gridLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridLogs.Size = new System.Drawing.Size(694, 132);
            this.gridLogs.TabIndex = 1;
            // 
            // panelLogHeader
            // 
            this.panelLogHeader.Controls.Add(this.flowLog);
            this.panelLogHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogHeader.Location = new System.Drawing.Point(0, 4);
            this.panelLogHeader.Name = "panelLogHeader";
            this.panelLogHeader.Size = new System.Drawing.Size(694, 30);
            this.panelLogHeader.TabIndex = 0;
            // 
            // flowLog
            // 
            this.flowLog.Controls.Add(this.labelLogTitle);
            this.flowLog.Controls.Add(this.cboLogType);
            this.flowLog.Controls.Add(this.btnLogRefresh);
            this.flowLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLog.Location = new System.Drawing.Point(0, 0);
            this.flowLog.Name = "flowLog";
            this.flowLog.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.flowLog.Size = new System.Drawing.Size(694, 30);
            this.flowLog.TabIndex = 0;
            // 
            // labelLogTitle
            // 
            this.labelLogTitle.AutoSize = true;
            this.labelLogTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelLogTitle.Location = new System.Drawing.Point(0, 7);
            this.labelLogTitle.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            this.labelLogTitle.Name = "labelLogTitle";
            this.labelLogTitle.Size = new System.Drawing.Size(84, 25);
            this.labelLogTitle.TabIndex = 0;
            this.labelLogTitle.Text = "操作日志";
            // 
            // cboLogType
            // 
            this.cboLogType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLogType.FormattingEnabled = true;
            this.cboLogType.Location = new System.Drawing.Point(94, 5);
            this.cboLogType.Margin = new System.Windows.Forms.Padding(2, 3, 8, 0);
            this.cboLogType.Name = "cboLogType";
            this.cboLogType.Size = new System.Drawing.Size(110, 32);
            this.cboLogType.TabIndex = 1;
            // 
            // btnLogRefresh
            // 
            this.btnLogRefresh.Location = new System.Drawing.Point(215, 5);
            this.btnLogRefresh.Margin = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.btnLogRefresh.Name = "btnLogRefresh";
            this.btnLogRefresh.Size = new System.Drawing.Size(64, 26);
            this.btnLogRefresh.TabIndex = 2;
            this.btnLogRefresh.Text = "刷新";
            this.btnLogRefresh.UseVisualStyleBackColor = true;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.flowSearch);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(694, 46);
            this.panelSearch.TabIndex = 0;
            // 
            // flowSearch
            // 
            this.flowSearch.AutoScroll = true;
            this.flowSearch.Controls.Add(this.labelKeyword);
            this.flowSearch.Controls.Add(this.txtKeyword);
            this.flowSearch.Controls.Add(this.chkOnlyEnabled);
            this.flowSearch.Controls.Add(this.lblSummary);
            this.flowSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSearch.Location = new System.Drawing.Point(0, 0);
            this.flowSearch.Name = "flowSearch";
            this.flowSearch.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flowSearch.Size = new System.Drawing.Size(694, 46);
            this.flowSearch.TabIndex = 0;
            // 
            // labelKeyword
            // 
            this.labelKeyword.AutoSize = true;
            this.labelKeyword.Location = new System.Drawing.Point(4, 13);
            this.labelKeyword.Margin = new System.Windows.Forms.Padding(4, 9, 4, 0);
            this.labelKeyword.Name = "labelKeyword";
            this.labelKeyword.Size = new System.Drawing.Size(82, 24);
            this.labelKeyword.TabIndex = 0;
            this.labelKeyword.Text = "关键字：";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(90, 10);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(200, 31);
            this.txtKeyword.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtKeyword, "按账号 / 姓名 / 工号模糊查询，回车即查询");
            // 
            // chkOnlyEnabled
            // 
            this.chkOnlyEnabled.AutoSize = true;
            this.chkOnlyEnabled.Location = new System.Drawing.Point(306, 14);
            this.chkOnlyEnabled.Margin = new System.Windows.Forms.Padding(16, 10, 0, 0);
            this.chkOnlyEnabled.Name = "chkOnlyEnabled";
            this.chkOnlyEnabled.Size = new System.Drawing.Size(126, 28);
            this.chkOnlyEnabled.TabIndex = 2;
            this.chkOnlyEnabled.Text = "仅显示启用";
            this.chkOnlyEnabled.UseVisualStyleBackColor = true;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.lblSummary.Location = new System.Drawing.Point(448, 13);
            this.lblSummary.Margin = new System.Windows.Forms.Padding(16, 9, 0, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(82, 24);
            this.lblSummary.TabIndex = 3;
            this.lblSummary.Text = "尚未查询";
            // 
            // panelCard
            // 
            this.panelCard.AutoScroll = true;
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCard.Location = new System.Drawing.Point(4, 0);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(468, 536);
            this.panelCard.TabIndex = 0;
            // 
            // flowToolbar
            // 
            this.flowToolbar.BackColor = System.Drawing.Color.White;
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnRegister);
            this.flowToolbar.Controls.Add(this.btnLogin);
            this.flowToolbar.Controls.Add(this.btnLogout);
            this.flowToolbar.Controls.Add(this.btnEdit);
            this.flowToolbar.Controls.Add(this.btnResetPassword);
            this.flowToolbar.Controls.Add(this.btnToggle);
            this.flowToolbar.Controls.Add(this.btnDelete);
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
            this.btnRefresh.Size = new System.Drawing.Size(80, 32);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(88, 4);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(88, 32);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "用户注册";
            this.btnRegister.UseVisualStyleBackColor = false;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(184, 4);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(80, 32);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "用户登录";
            this.btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(272, 4);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(80, 32);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "退出登录";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(360, 4);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(80, 32);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "编辑资料";
            this.btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Location = new System.Drawing.Point(448, 4);
            this.btnResetPassword.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(88, 32);
            this.btnResetPassword.TabIndex = 5;
            this.btnResetPassword.Text = "重置密码";
            this.btnResetPassword.UseVisualStyleBackColor = true;
            // 
            // btnToggle
            // 
            this.btnToggle.Location = new System.Drawing.Point(544, 4);
            this.btnToggle.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(88, 32);
            this.btnToggle.TabIndex = 6;
            this.btnToggle.Text = "启用/停用";
            this.btnToggle.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(640, 4);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 32);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "删除用户";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblDbState
            // 
            this.lblDbState.AutoSize = true;
            this.lblDbState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblDbState.Location = new System.Drawing.Point(735, 11);
            this.lblDbState.Margin = new System.Windows.Forms.Padding(7, 7, 0, 0);
            this.lblDbState.Name = "lblDbState";
            this.lblDbState.Size = new System.Drawing.Size(136, 24);
            this.lblDbState.TabIndex = 8;
            this.lblDbState.Text = "数据库：未连接";
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblSession);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(12, 594);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1176, 30);
            this.panelStatus.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(816, 30);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSession
            // 
            this.lblSession.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSession.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblSession.Location = new System.Drawing.Point(816, 0);
            this.lblSession.Name = "lblSession";
            this.lblSession.Size = new System.Drawing.Size(360, 30);
            this.lblSession.TabIndex = 1;
            this.lblSession.Text = "当前未登录";
            this.lblSession.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // UserInformationUC
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "UserInformationUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            this.panelLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridLogs)).EndInit();
            this.panelLogHeader.ResumeLayout(false);
            this.flowLog.ResumeLayout(false);
            this.flowLog.PerformLayout();
            this.panelSearch.ResumeLayout(false);
            this.flowSearch.ResumeLayout(false);
            this.flowSearch.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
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
        /// <summary>顶部工具栏：刷新 / 注册 / 登录 / 退出 / 编辑 / 重置密码 / 启停 / 删除</summary>
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnRefresh;
        /// <summary>用户注册：新增 tb_user 账号（主按钮）</summary>
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Button btnDelete;
        /// <summary>数据库连接状态提示</summary>
        private System.Windows.Forms.Label lblDbState;
        /// <summary>左侧用户列表+日志 / 右侧简历卡片 的左右分栏</summary>
        private System.Windows.Forms.SplitContainer splitMain;
        /// <summary>用户列表（tb_user 左连 tb_role）</summary>
        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.FlowLayoutPanel flowSearch;
        private System.Windows.Forms.Label labelKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.CheckBox chkOnlyEnabled;
        private System.Windows.Forms.Label lblSummary;
        /// <summary>左侧底部：用户管理操作日志</summary>
        private System.Windows.Forms.Panel panelLog;
        private System.Windows.Forms.DataGridView gridLogs;
        private System.Windows.Forms.Panel panelLogHeader;
        private System.Windows.Forms.FlowLayoutPanel flowLog;
        private System.Windows.Forms.Label labelLogTitle;
        private System.Windows.Forms.ComboBox cboLogType;
        private System.Windows.Forms.Button btnLogRefresh;
        /// <summary>右侧简历卡片容器（运行期往里放卡片内容）</summary>
        private System.Windows.Forms.Panel panelCard;
        /// <summary>底部状态栏</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        /// <summary>当前登录会话提示（右侧）</summary>
        private System.Windows.Forms.Label lblSession;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
