namespace WindowsFormsApp1.OperationPages
{
    partial class TraceUC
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
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.labelTraceCode = new System.Windows.Forms.Label();
            this.txtTraceCode = new System.Windows.Forms.TextBox();
            this.labelSn = new System.Windows.Forms.Label();
            this.txtSn = new System.Windows.Forms.TextBox();
            this.labelWorkOrder = new System.Windows.Forms.Label();
            this.txtWorkOrder = new System.Windows.Forms.TextBox();
            this.labelOuterCode = new System.Windows.Forms.Label();
            this.txtOuterCode = new System.Windows.Forms.TextBox();
            this.labelBatch = new System.Windows.Forms.Label();
            this.txtBatch = new System.Windows.Forms.TextBox();
            this.buttonBind = new System.Windows.Forms.Button();
            this.buttonUnbind = new System.Windows.Forms.Button();
            this.buttonUpload = new System.Windows.Forms.Button();
            this.buttonQuery = new System.Windows.Forms.Button();
            this.buttonReloadTrace = new System.Windows.Forms.Button();
            this.checkBoxMock = new System.Windows.Forms.CheckBox();
            this.checkBoxPlc = new System.Windows.Forms.CheckBox();
            this.labelConn = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelLogs = new System.Windows.Forms.Panel();
            this.listLog = new System.Windows.Forms.ListBox();
            this.labelLogTitle = new System.Windows.Forms.Label();
            this.panelResult = new System.Windows.Forms.Panel();
            this.labelResultCaption = new System.Windows.Forms.Label();
            this.labelResultBig = new System.Windows.Forms.Label();
            this.labelResultType = new System.Windows.Forms.Label();
            this.labelResultCode = new System.Windows.Forms.Label();
            this.labelResultTime = new System.Windows.Forms.Label();
            this.labelResultMessage = new System.Windows.Forms.Label();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.panelTrace = new System.Windows.Forms.Panel();
            this.labelTraceCardTitle = new System.Windows.Forms.Label();
            this.panelTraceCard = new System.Windows.Forms.Panel();
            this.labelTraceNo = new System.Windows.Forms.Label();
            this.labelTraceProduct = new System.Windows.Forms.Label();
            this.labelTraceOrder = new System.Windows.Forms.Label();
            this.labelTraceBind = new System.Windows.Forms.Label();
            this.labelTraceStatus = new System.Windows.Forms.Label();
            this.labelTraceUpload = new System.Windows.Forms.Label();
            this.labelTraceWeld = new System.Windows.Forms.Label();
            this.labelTraceOuter = new System.Windows.Forms.Label();
            this.labelTraceListTitle = new System.Windows.Forms.Label();
            this.listTrace = new System.Windows.Forms.ListBox();
            this.buttonReloadList = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.labelHint = new System.Windows.Forms.Label();
            this.timerPlc = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelLogs.SuspendLayout();
            this.panelResult.SuspendLayout();
            this.panelTrace.SuspendLayout();
            this.panelTraceCard.SuspendLayout();
            this.panelFooter.SuspendLayout();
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
            this.labelDescription.Text = "Trace 模组：追溯码绑定、上传与追溯查询，绑定 / 上传 / 查询全部落库留痕";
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
            this.labelTitle.Text = "Trace模组";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelMain);
            this.panelContent.Controls.Add(this.panelFooter);
            this.panelContent.Controls.Add(this.panelToolbar);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12, 12, 12, 8);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelToolbar
            // 
            this.panelToolbar.Controls.Add(this.labelTraceCode);
            this.panelToolbar.Controls.Add(this.txtTraceCode);
            this.panelToolbar.Controls.Add(this.labelSn);
            this.panelToolbar.Controls.Add(this.txtSn);
            this.panelToolbar.Controls.Add(this.labelWorkOrder);
            this.panelToolbar.Controls.Add(this.txtWorkOrder);
            this.panelToolbar.Controls.Add(this.labelOuterCode);
            this.panelToolbar.Controls.Add(this.txtOuterCode);
            this.panelToolbar.Controls.Add(this.labelBatch);
            this.panelToolbar.Controls.Add(this.txtBatch);
            this.panelToolbar.Controls.Add(this.buttonBind);
            this.panelToolbar.Controls.Add(this.buttonUnbind);
            this.panelToolbar.Controls.Add(this.buttonUpload);
            this.panelToolbar.Controls.Add(this.buttonQuery);
            this.panelToolbar.Controls.Add(this.buttonReloadTrace);
            this.panelToolbar.Controls.Add(this.checkBoxMock);
            this.panelToolbar.Controls.Add(this.checkBoxPlc);
            this.panelToolbar.Controls.Add(this.labelConn);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(12, 12);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1176, 96);
            this.panelToolbar.TabIndex = 0;
            // 
            // labelTraceCode
            // 
            this.labelTraceCode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.labelTraceCode.Location = new System.Drawing.Point(0, 14);
            this.labelTraceCode.Name = "labelTraceCode";
            this.labelTraceCode.Size = new System.Drawing.Size(56, 22);
            this.labelTraceCode.TabIndex = 0;
            this.labelTraceCode.Text = "追溯码";
            this.labelTraceCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTraceCode
            // 
            this.txtTraceCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTraceCode.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtTraceCode.Location = new System.Drawing.Point(58, 10);
            this.txtTraceCode.Name = "txtTraceCode";
            this.txtTraceCode.Size = new System.Drawing.Size(238, 30);
            this.txtTraceCode.TabIndex = 1;
            // 
            // labelSn
            // 
            this.labelSn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelSn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.labelSn.Location = new System.Drawing.Point(310, 14);
            this.labelSn.Name = "labelSn";
            this.labelSn.Size = new System.Drawing.Size(60, 22);
            this.labelSn.TabIndex = 2;
            this.labelSn.Text = "产品SN";
            this.labelSn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSn
            // 
            this.txtSn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSn.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtSn.Location = new System.Drawing.Point(372, 10);
            this.txtSn.Name = "txtSn";
            this.txtSn.Size = new System.Drawing.Size(194, 30);
            this.txtSn.TabIndex = 3;
            // 
            // labelWorkOrder
            // 
            this.labelWorkOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelWorkOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.labelWorkOrder.Location = new System.Drawing.Point(580, 14);
            this.labelWorkOrder.Name = "labelWorkOrder";
            this.labelWorkOrder.Size = new System.Drawing.Size(40, 22);
            this.labelWorkOrder.TabIndex = 4;
            this.labelWorkOrder.Text = "工单";
            this.labelWorkOrder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtWorkOrder
            // 
            this.txtWorkOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWorkOrder.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtWorkOrder.Location = new System.Drawing.Point(622, 10);
            this.txtWorkOrder.Name = "txtWorkOrder";
            this.txtWorkOrder.Size = new System.Drawing.Size(170, 30);
            this.txtWorkOrder.TabIndex = 5;
            // 
            // labelOuterCode
            // 
            this.labelOuterCode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOuterCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.labelOuterCode.Location = new System.Drawing.Point(806, 14);
            this.labelOuterCode.Name = "labelOuterCode";
            this.labelOuterCode.Size = new System.Drawing.Size(40, 22);
            this.labelOuterCode.TabIndex = 6;
            this.labelOuterCode.Text = "箱码";
            this.labelOuterCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtOuterCode
            // 
            this.txtOuterCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOuterCode.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtOuterCode.Location = new System.Drawing.Point(848, 10);
            this.txtOuterCode.Name = "txtOuterCode";
            this.txtOuterCode.Size = new System.Drawing.Size(148, 30);
            this.txtOuterCode.TabIndex = 7;
            // 
            // labelBatch
            // 
            this.labelBatch.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelBatch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.labelBatch.Location = new System.Drawing.Point(1008, 14);
            this.labelBatch.Name = "labelBatch";
            this.labelBatch.Size = new System.Drawing.Size(40, 22);
            this.labelBatch.TabIndex = 8;
            this.labelBatch.Text = "批次";
            this.labelBatch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtBatch
            // 
            this.txtBatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBatch.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtBatch.Location = new System.Drawing.Point(1050, 10);
            this.txtBatch.Name = "txtBatch";
            this.txtBatch.Size = new System.Drawing.Size(124, 30);
            this.txtBatch.TabIndex = 9;
            // 
            // buttonBind
            // 
            this.buttonBind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.buttonBind.FlatAppearance.BorderSize = 0;
            this.buttonBind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonBind.ForeColor = System.Drawing.Color.White;
            this.buttonBind.Location = new System.Drawing.Point(0, 54);
            this.buttonBind.Name = "buttonBind";
            this.buttonBind.Size = new System.Drawing.Size(96, 34);
            this.buttonBind.TabIndex = 10;
            this.buttonBind.Text = "绑定追溯码";
            this.buttonBind.UseVisualStyleBackColor = false;
            this.buttonBind.Click += new System.EventHandler(this.buttonBind_Click);
            // 
            // buttonUnbind
            // 
            this.buttonUnbind.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(211)))), ((int)(((byte)(219)))));
            this.buttonUnbind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUnbind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonUnbind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.buttonUnbind.Location = new System.Drawing.Point(104, 54);
            this.buttonUnbind.Name = "buttonUnbind";
            this.buttonUnbind.Size = new System.Drawing.Size(78, 34);
            this.buttonUnbind.TabIndex = 11;
            this.buttonUnbind.Text = "解绑";
            this.buttonUnbind.UseVisualStyleBackColor = true;
            this.buttonUnbind.Click += new System.EventHandler(this.buttonUnbind_Click);
            // 
            // buttonUpload
            // 
            this.buttonUpload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(211)))), ((int)(((byte)(219)))));
            this.buttonUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUpload.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonUpload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.buttonUpload.Location = new System.Drawing.Point(190, 54);
            this.buttonUpload.Name = "buttonUpload";
            this.buttonUpload.Size = new System.Drawing.Size(96, 34);
            this.buttonUpload.TabIndex = 12;
            this.buttonUpload.Text = "上传追溯";
            this.buttonUpload.UseVisualStyleBackColor = true;
            this.buttonUpload.Click += new System.EventHandler(this.buttonUpload_Click);
            // 
            // buttonQuery
            // 
            this.buttonQuery.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(211)))), ((int)(((byte)(219)))));
            this.buttonQuery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuery.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonQuery.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.buttonQuery.Location = new System.Drawing.Point(294, 54);
            this.buttonQuery.Name = "buttonQuery";
            this.buttonQuery.Size = new System.Drawing.Size(96, 34);
            this.buttonQuery.TabIndex = 13;
            this.buttonQuery.Text = "追溯查询";
            this.buttonQuery.UseVisualStyleBackColor = true;
            this.buttonQuery.Click += new System.EventHandler(this.buttonQuery_Click);
            // 
            // buttonReloadTrace
            // 
            this.buttonReloadTrace.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(211)))), ((int)(((byte)(219)))));
            this.buttonReloadTrace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReloadTrace.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonReloadTrace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.buttonReloadTrace.Location = new System.Drawing.Point(398, 54);
            this.buttonReloadTrace.Name = "buttonReloadTrace";
            this.buttonReloadTrace.Size = new System.Drawing.Size(120, 34);
            this.buttonReloadTrace.TabIndex = 14;
            this.buttonReloadTrace.Text = "刷新绑定列表";
            this.buttonReloadTrace.UseVisualStyleBackColor = true;
            this.buttonReloadTrace.Click += new System.EventHandler(this.buttonReloadTrace_Click);
            // 
            // checkBoxMock
            // 
            this.checkBoxMock.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBoxMock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.checkBoxMock.Location = new System.Drawing.Point(534, 60);
            this.checkBoxMock.Name = "checkBoxMock";
            this.checkBoxMock.Size = new System.Drawing.Size(104, 24);
            this.checkBoxMock.TabIndex = 15;
            this.checkBoxMock.Text = "本地模拟";
            this.checkBoxMock.UseVisualStyleBackColor = true;
            this.checkBoxMock.CheckedChanged += new System.EventHandler(this.checkBoxMock_CheckedChanged);
            // 
            // checkBoxPlc
            // 
            this.checkBoxPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBoxPlc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.checkBoxPlc.Location = new System.Drawing.Point(646, 60);
            this.checkBoxPlc.Name = "checkBoxPlc";
            this.checkBoxPlc.Size = new System.Drawing.Size(150, 24);
            this.checkBoxPlc.TabIndex = 16;
            this.checkBoxPlc.Text = "PLC联动（DB107）";
            this.checkBoxPlc.UseVisualStyleBackColor = true;
            this.checkBoxPlc.CheckedChanged += new System.EventHandler(this.checkBoxPlc_CheckedChanged);
            // 
            // labelConn
            // 
            this.labelConn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelConn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelConn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelConn.Location = new System.Drawing.Point(872, 60);
            this.labelConn.AutoSize = false;
            this.labelConn.Name = "labelConn";
            this.labelConn.Size = new System.Drawing.Size(304, 24);
            this.labelConn.TabIndex = 17;
            this.labelConn.Text = "● 未配置";
            this.labelConn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelLogs);
            this.panelMain.Controls.Add(this.panelResult);
            this.panelMain.Controls.Add(this.panelTrace);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(12, 108);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1176, 476);
            this.panelMain.TabIndex = 1;
            // 
            // panelLogs
            // 
            this.panelLogs.Controls.Add(this.listLog);
            this.panelLogs.Controls.Add(this.labelLogTitle);
            this.panelLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLogs.Location = new System.Drawing.Point(380, 236);
            this.panelLogs.Name = "panelLogs";
            this.panelLogs.Size = new System.Drawing.Size(796, 240);
            this.panelLogs.TabIndex = 2;
            // 
            // listLog
            // 
            this.listLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listLog.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listLog.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listLog.FormattingEnabled = true;
            this.listLog.ItemHeight = 40;
            this.listLog.Location = new System.Drawing.Point(0, 30);
            this.listLog.Name = "listLog";
            this.listLog.Size = new System.Drawing.Size(796, 210);
            this.listLog.TabIndex = 1;
            this.listLog.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listLog_DrawItem);
            this.listLog.SelectedIndexChanged += new System.EventHandler(this.listLog_SelectedIndexChanged);
            // 
            // labelLogTitle
            // 
            this.labelLogTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelLogTitle.Location = new System.Drawing.Point(0, 0);
            this.labelLogTitle.AutoSize = false;
            this.labelLogTitle.Name = "labelLogTitle";
            this.labelLogTitle.Size = new System.Drawing.Size(796, 26);
            this.labelLogTitle.TabIndex = 0;
            this.labelLogTitle.Text = "操作流水（最近 200 条）";
            this.labelLogTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelResult
            // 
            this.panelResult.Controls.Add(this.labelResultCaption);
            this.panelResult.Controls.Add(this.labelResultBig);
            this.panelResult.Controls.Add(this.labelResultType);
            this.panelResult.Controls.Add(this.labelResultCode);
            this.panelResult.Controls.Add(this.labelResultTime);
            this.panelResult.Controls.Add(this.labelResultMessage);
            this.panelResult.Controls.Add(this.txtDetail);
            this.panelResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelResult.Location = new System.Drawing.Point(380, 0);
            this.panelResult.Name = "panelResult";
            this.panelResult.Size = new System.Drawing.Size(796, 236);
            this.panelResult.TabIndex = 1;
            // 
            // labelResultCaption
            // 
            this.labelResultCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelResultCaption.Location = new System.Drawing.Point(0, 0);
            this.labelResultCaption.Name = "labelResultCaption";
            this.labelResultCaption.Size = new System.Drawing.Size(300, 26);
            this.labelResultCaption.TabIndex = 0;
            this.labelResultCaption.Text = "最近一次操作结果";
            this.labelResultCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelResultBig
            // 
            this.labelResultBig.Font = new System.Drawing.Font("微软雅黑", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultBig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.labelResultBig.Location = new System.Drawing.Point(0, 30);
            this.labelResultBig.Name = "labelResultBig";
            this.labelResultBig.Size = new System.Drawing.Size(290, 56);
            this.labelResultBig.TabIndex = 1;
            this.labelResultBig.Text = "—";
            this.labelResultBig.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelResultType
            // 
            this.labelResultType.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelResultType.Location = new System.Drawing.Point(300, 34);
            this.labelResultType.Name = "labelResultType";
            this.labelResultType.Size = new System.Drawing.Size(490, 20);
            this.labelResultType.TabIndex = 2;
            this.labelResultType.Text = "动作：—";
            // 
            // labelResultCode
            // 
            this.labelResultCode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelResultCode.Location = new System.Drawing.Point(300, 56);
            this.labelResultCode.Name = "labelResultCode";
            this.labelResultCode.Size = new System.Drawing.Size(490, 20);
            this.labelResultCode.TabIndex = 3;
            this.labelResultCode.Text = "返回码：—";
            // 
            // labelResultTime
            // 
            this.labelResultTime.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelResultTime.Location = new System.Drawing.Point(300, 78);
            this.labelResultTime.Name = "labelResultTime";
            this.labelResultTime.Size = new System.Drawing.Size(490, 20);
            this.labelResultTime.TabIndex = 4;
            this.labelResultTime.Text = "时间：—";
            // 
            // labelResultMessage
            // 
            this.labelResultMessage.AutoSize = false;
            this.labelResultMessage.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelResultMessage.Location = new System.Drawing.Point(0, 100);
            this.labelResultMessage.Name = "labelResultMessage";
            this.labelResultMessage.Size = new System.Drawing.Size(790, 58);
            this.labelResultMessage.TabIndex = 5;
            this.labelResultMessage.Text = "操作提示会显示在这里。";
            // 
            // txtDetail
            // 
            this.txtDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDetail.BackColor = System.Drawing.Color.White;
            this.txtDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDetail.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtDetail.Location = new System.Drawing.Point(0, 162);
            this.txtDetail.Multiline = true;
            this.txtDetail.Name = "txtDetail";
            this.txtDetail.ReadOnly = true;
            this.txtDetail.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDetail.Size = new System.Drawing.Size(790, 68);
            this.txtDetail.TabIndex = 6;
            this.txtDetail.WordWrap = false;
            // 
            // panelTrace
            // 
            this.panelTrace.Controls.Add(this.labelTraceCardTitle);
            this.panelTrace.Controls.Add(this.panelTraceCard);
            this.panelTrace.Controls.Add(this.labelTraceListTitle);
            this.panelTrace.Controls.Add(this.listTrace);
            this.panelTrace.Controls.Add(this.buttonReloadList);
            this.panelTrace.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTrace.Location = new System.Drawing.Point(0, 0);
            this.panelTrace.Name = "panelTrace";
            this.panelTrace.Padding = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.panelTrace.Size = new System.Drawing.Size(380, 476);
            this.panelTrace.TabIndex = 0;
            // 
            // labelTraceCardTitle
            // 
            this.labelTraceCardTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceCardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTraceCardTitle.Location = new System.Drawing.Point(0, 0);
            this.labelTraceCardTitle.Name = "labelTraceCardTitle";
            this.labelTraceCardTitle.Size = new System.Drawing.Size(356, 26);
            this.labelTraceCardTitle.TabIndex = 0;
            this.labelTraceCardTitle.Text = "当前追溯码";
            this.labelTraceCardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTraceCard
            // 
            this.panelTraceCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.panelTraceCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTraceCard.Controls.Add(this.labelTraceNo);
            this.panelTraceCard.Controls.Add(this.labelTraceProduct);
            this.panelTraceCard.Controls.Add(this.labelTraceOrder);
            this.panelTraceCard.Controls.Add(this.labelTraceBind);
            this.panelTraceCard.Controls.Add(this.labelTraceStatus);
            this.panelTraceCard.Controls.Add(this.labelTraceUpload);
            this.panelTraceCard.Controls.Add(this.labelTraceWeld);
            this.panelTraceCard.Controls.Add(this.labelTraceOuter);
            this.panelTraceCard.Location = new System.Drawing.Point(0, 28);
            this.panelTraceCard.Name = "panelTraceCard";
            this.panelTraceCard.Size = new System.Drawing.Size(352, 214);
            this.panelTraceCard.TabIndex = 1;
            // 
            // labelTraceNo
            // 
            this.labelTraceNo.AutoSize = false;
            this.labelTraceNo.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTraceNo.Location = new System.Drawing.Point(10, 8);
            this.labelTraceNo.Name = "labelTraceNo";
            this.labelTraceNo.Size = new System.Drawing.Size(330, 32);
            this.labelTraceNo.TabIndex = 0;
            this.labelTraceNo.Text = "—";
            this.labelTraceNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelTraceProduct
            // 
            this.labelTraceProduct.AutoSize = false;
            this.labelTraceProduct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelTraceProduct.Location = new System.Drawing.Point(10, 44);
            this.labelTraceProduct.Name = "labelTraceProduct";
            this.labelTraceProduct.Size = new System.Drawing.Size(330, 20);
            this.labelTraceProduct.TabIndex = 1;
            this.labelTraceProduct.Text = "产品：—";
            // 
            // labelTraceOrder
            // 
            this.labelTraceOrder.AutoSize = false;
            this.labelTraceOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelTraceOrder.Location = new System.Drawing.Point(10, 66);
            this.labelTraceOrder.Name = "labelTraceOrder";
            this.labelTraceOrder.Size = new System.Drawing.Size(330, 20);
            this.labelTraceOrder.TabIndex = 2;
            this.labelTraceOrder.Text = "工单：—";
            // 
            // labelTraceBind
            // 
            this.labelTraceBind.AutoSize = false;
            this.labelTraceBind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceBind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelTraceBind.Location = new System.Drawing.Point(10, 88);
            this.labelTraceBind.Name = "labelTraceBind";
            this.labelTraceBind.Size = new System.Drawing.Size(330, 20);
            this.labelTraceBind.TabIndex = 3;
            this.labelTraceBind.Text = "绑定：—";
            // 
            // labelTraceStatus
            // 
            this.labelTraceStatus.AutoSize = false;
            this.labelTraceStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.labelTraceStatus.Location = new System.Drawing.Point(10, 110);
            this.labelTraceStatus.Name = "labelTraceStatus";
            this.labelTraceStatus.Size = new System.Drawing.Size(330, 20);
            this.labelTraceStatus.TabIndex = 4;
            this.labelTraceStatus.Text = "状态：—";
            // 
            // labelTraceUpload
            // 
            this.labelTraceUpload.AutoSize = false;
            this.labelTraceUpload.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceUpload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelTraceUpload.Location = new System.Drawing.Point(10, 132);
            this.labelTraceUpload.Name = "labelTraceUpload";
            this.labelTraceUpload.Size = new System.Drawing.Size(330, 20);
            this.labelTraceUpload.TabIndex = 5;
            this.labelTraceUpload.Text = "上传：—";
            // 
            // labelTraceWeld
            // 
            this.labelTraceWeld.AutoSize = false;
            this.labelTraceWeld.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceWeld.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.labelTraceWeld.Location = new System.Drawing.Point(10, 154);
            this.labelTraceWeld.Name = "labelTraceWeld";
            this.labelTraceWeld.Size = new System.Drawing.Size(330, 20);
            this.labelTraceWeld.TabIndex = 6;
            this.labelTraceWeld.Text = "焊接记录：—";
            // 
            // labelTraceOuter
            // 
            this.labelTraceOuter.AutoSize = false;
            this.labelTraceOuter.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceOuter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelTraceOuter.Location = new System.Drawing.Point(10, 176);
            this.labelTraceOuter.Name = "labelTraceOuter";
            this.labelTraceOuter.Size = new System.Drawing.Size(330, 20);
            this.labelTraceOuter.TabIndex = 7;
            this.labelTraceOuter.Text = "箱码：—";
            // 
            // labelTraceListTitle
            // 
            this.labelTraceListTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelTraceListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelTraceListTitle.Location = new System.Drawing.Point(0, 248);
            this.labelTraceListTitle.AutoSize = false;
            this.labelTraceListTitle.Name = "labelTraceListTitle";
            this.labelTraceListTitle.Size = new System.Drawing.Size(356, 26);
            this.labelTraceListTitle.TabIndex = 2;
            this.labelTraceListTitle.Text = "最近绑定（最近 30 条，点击载入）";
            this.labelTraceListTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listTrace
            // 
            this.listTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listTrace.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listTrace.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listTrace.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listTrace.FormattingEnabled = true;
            this.listTrace.ItemHeight = 36;
            this.listTrace.Location = new System.Drawing.Point(0, 276);
            this.listTrace.Name = "listTrace";
            this.listTrace.Size = new System.Drawing.Size(356, 146);
            this.listTrace.TabIndex = 3;
            this.listTrace.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listTrace_DrawItem);
            this.listTrace.SelectedIndexChanged += new System.EventHandler(this.listTrace_SelectedIndexChanged);
            // 
            // buttonReloadList
            // 
            this.buttonReloadList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonReloadList.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(211)))), ((int)(((byte)(219)))));
            this.buttonReloadList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReloadList.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonReloadList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.buttonReloadList.Location = new System.Drawing.Point(0, 430);
            this.buttonReloadList.Name = "buttonReloadList";
            this.buttonReloadList.Size = new System.Drawing.Size(356, 34);
            this.buttonReloadList.TabIndex = 4;
            this.buttonReloadList.Text = "刷新绑定列表（读数据库）";
            this.buttonReloadList.UseVisualStyleBackColor = true;
            this.buttonReloadList.Click += new System.EventHandler(this.buttonReloadList_Click);
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.labelHint);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(12, 584);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1176, 44);
            this.panelFooter.TabIndex = 2;
            // 
            // labelHint
            // 
            this.labelHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelHint.Location = new System.Drawing.Point(0, 10);
            this.labelHint.AutoSize = false;
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(1170, 24);
            this.labelHint.TabIndex = 0;
            this.labelHint.Text = "提示：追溯码与产品 SN 必填；上传接口未配置时自动走本地模拟。";
            this.labelHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerPlc
            // 
            this.timerPlc.Interval = 300;
            this.timerPlc.Tick += new System.EventHandler(this.timerPlc_Tick);
            // 
            // TraceUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "TraceUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelLogs.ResumeLayout(false);
            this.panelResult.ResumeLayout(false);
            this.panelResult.PerformLayout();
            this.panelTrace.ResumeLayout(false);
            this.panelTraceCard.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        /// <summary>标题栏容器（Dock=Top）</summary>
        private System.Windows.Forms.Panel panelHeader;
        /// <summary>标题栏第一行：主标题</summary>
        private System.Windows.Forms.Label labelTitle;
        /// <summary>标题栏第二行：副标题</summary>
        private System.Windows.Forms.Label labelDescription;
        /// <summary>内容区（Dock=Fill）：业务控件都在这里</summary>
        private System.Windows.Forms.Panel panelContent;

        /// <summary>工具条：追溯码 / 产品SN / 工单 / 箱码 / 批次 + 动作按钮 + 模拟与 PLC 开关</summary>
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Label labelTraceCode;
        private System.Windows.Forms.TextBox txtTraceCode;
        private System.Windows.Forms.Label labelSn;
        private System.Windows.Forms.TextBox txtSn;
        private System.Windows.Forms.Label labelWorkOrder;
        private System.Windows.Forms.TextBox txtWorkOrder;
        private System.Windows.Forms.Label labelOuterCode;
        private System.Windows.Forms.TextBox txtOuterCode;
        private System.Windows.Forms.Label labelBatch;
        private System.Windows.Forms.TextBox txtBatch;
        private System.Windows.Forms.Button buttonBind;
        private System.Windows.Forms.Button buttonUnbind;
        private System.Windows.Forms.Button buttonUpload;
        private System.Windows.Forms.Button buttonQuery;
        private System.Windows.Forms.Button buttonReloadTrace;
        private System.Windows.Forms.CheckBox checkBoxMock;
        private System.Windows.Forms.CheckBox checkBoxPlc;
        private System.Windows.Forms.Label labelConn;

        /// <summary>主区：左侧追溯码卡片与列表，右侧结果与操作流水</summary>
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTrace;
        private System.Windows.Forms.Label labelTraceCardTitle;
        private System.Windows.Forms.Panel panelTraceCard;
        private System.Windows.Forms.Label labelTraceNo;
        private System.Windows.Forms.Label labelTraceProduct;
        private System.Windows.Forms.Label labelTraceOrder;
        private System.Windows.Forms.Label labelTraceBind;
        private System.Windows.Forms.Label labelTraceStatus;
        private System.Windows.Forms.Label labelTraceUpload;
        private System.Windows.Forms.Label labelTraceWeld;
        private System.Windows.Forms.Label labelTraceOuter;
        private System.Windows.Forms.Label labelTraceListTitle;
        private System.Windows.Forms.ListBox listTrace;
        private System.Windows.Forms.Button buttonReloadList;

        private System.Windows.Forms.Panel panelResult;
        private System.Windows.Forms.Label labelResultCaption;
        private System.Windows.Forms.Label labelResultBig;
        private System.Windows.Forms.Label labelResultType;
        private System.Windows.Forms.Label labelResultCode;
        private System.Windows.Forms.Label labelResultTime;
        private System.Windows.Forms.Label labelResultMessage;
        private System.Windows.Forms.TextBox txtDetail;

        private System.Windows.Forms.Panel panelLogs;
        private System.Windows.Forms.Label labelLogTitle;
        private System.Windows.Forms.ListBox listLog;

        /// <summary>底部提示条</summary>
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label labelHint;

        /// <summary>PLC 追溯交互区轮询定时器（DB107）</summary>
        private System.Windows.Forms.Timer timerPlc;
    }
}


