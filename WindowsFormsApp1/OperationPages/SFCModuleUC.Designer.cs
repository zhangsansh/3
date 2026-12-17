namespace WindowsFormsApp1.OperationPages
{
    partial class SFCModuleUC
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelMessages = new System.Windows.Forms.Panel();
            this.listMessage = new System.Windows.Forms.ListBox();
            this.labelMessageTitle = new System.Windows.Forms.Label();
            this.panelResult = new System.Windows.Forms.Panel();
            this.txtRaw = new System.Windows.Forms.TextBox();
            this.labelResultMessage = new System.Windows.Forms.Label();
            this.labelResultTime = new System.Windows.Forms.Label();
            this.labelResultElapsed = new System.Windows.Forms.Label();
            this.labelResultCode = new System.Windows.Forms.Label();
            this.labelResultType = new System.Windows.Forms.Label();
            this.labelResultBig = new System.Windows.Forms.Label();
            this.labelResultCaption = new System.Windows.Forms.Label();
            this.panelOrder = new System.Windows.Forms.Panel();
            this.listOrder = new System.Windows.Forms.ListBox();
            this.labelOrderListTitle = new System.Windows.Forms.Label();
            this.panelOrderButtons = new System.Windows.Forms.Panel();
            this.buttonReloadOrder = new System.Windows.Forms.Button();
            this.panelOrderBody = new System.Windows.Forms.Panel();
            this.labelOrderSource = new System.Windows.Forms.Label();
            this.labelOrderStatus = new System.Windows.Forms.Label();
            this.progressBarOrder = new System.Windows.Forms.ProgressBar();
            this.labelOrderQty = new System.Windows.Forms.Label();
            this.labelOrderProduct = new System.Windows.Forms.Label();
            this.labelOrderNo = new System.Windows.Forms.Label();
            this.labelOrderTitle = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.labelHint = new System.Windows.Forms.Label();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.labelConn = new System.Windows.Forms.Label();
            this.checkBoxMock = new System.Windows.Forms.CheckBox();
            this.buttonQuerySn = new System.Windows.Forms.Button();
            this.buttonPullOrder = new System.Windows.Forms.Button();
            this.comboResult = new System.Windows.Forms.ComboBox();
            this.buttonTrackOut = new System.Windows.Forms.Button();
            this.buttonTrackIn = new System.Windows.Forms.Button();
            this.txtSn = new System.Windows.Forms.TextBox();
            this.labelSn = new System.Windows.Forms.Label();
            this.txtWorkOrder = new System.Windows.Forms.TextBox();
            this.labelWorkOrder = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelMessages.SuspendLayout();
            this.panelResult.SuspendLayout();
            this.panelOrder.SuspendLayout();
            this.panelOrderButtons.SuspendLayout();
            this.panelOrderBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.panelToolbar.SuspendLayout();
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
            this.labelDescription.Text = "SFC 模组：与 SFC / MES 交互工单与过站报文，逐条回显结果并落库；报文原文、结果码、耗时全部留痕";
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
            this.labelTitle.Text = "SFC模组";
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
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.panelMessages);
            this.panelMain.Controls.Add(this.panelResult);
            this.panelMain.Controls.Add(this.panelOrder);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(12, 72);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1176, 508);
            this.panelMain.TabIndex = 2;
            // 
            // panelMessages
            // 
            this.panelMessages.BackColor = System.Drawing.Color.White;
            this.panelMessages.Controls.Add(this.listMessage);
            this.panelMessages.Controls.Add(this.labelMessageTitle);
            this.panelMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMessages.Location = new System.Drawing.Point(340, 236);
            this.panelMessages.Name = "panelMessages";
            this.panelMessages.Size = new System.Drawing.Size(836, 272);
            this.panelMessages.TabIndex = 2;
            // 
            // listMessage
            // 
            this.listMessage.BackColor = System.Drawing.Color.White;
            this.listMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listMessage.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listMessage.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listMessage.FormattingEnabled = true;
            this.listMessage.IntegralHeight = false;
            this.listMessage.ItemHeight = 42;
            this.listMessage.Location = new System.Drawing.Point(0, 28);
            this.listMessage.Name = "listMessage";
            this.listMessage.Size = new System.Drawing.Size(836, 244);
            this.listMessage.TabIndex = 1;
            this.listMessage.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listMessage_DrawItem);
            this.listMessage.SelectedIndexChanged += new System.EventHandler(this.listMessage_SelectedIndexChanged);
            // 
            // labelMessageTitle
            // 
            this.labelMessageTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelMessageTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelMessageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelMessageTitle.Location = new System.Drawing.Point(0, 0);
            this.labelMessageTitle.Name = "labelMessageTitle";
            this.labelMessageTitle.Size = new System.Drawing.Size(836, 28);
            this.labelMessageTitle.TabIndex = 0;
            this.labelMessageTitle.Text = "报文流水（最近 200 条，选中查看请求/应答原文）";
            this.labelMessageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelResult
            // 
            this.panelResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelResult.Controls.Add(this.txtRaw);
            this.panelResult.Controls.Add(this.labelResultMessage);
            this.panelResult.Controls.Add(this.labelResultTime);
            this.panelResult.Controls.Add(this.labelResultElapsed);
            this.panelResult.Controls.Add(this.labelResultCode);
            this.panelResult.Controls.Add(this.labelResultType);
            this.panelResult.Controls.Add(this.labelResultBig);
            this.panelResult.Controls.Add(this.labelResultCaption);
            this.panelResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelResult.Location = new System.Drawing.Point(340, 0);
            this.panelResult.Name = "panelResult";
            this.panelResult.Size = new System.Drawing.Size(836, 236);
            this.panelResult.TabIndex = 1;
            // 
            // txtRaw
            // 
            this.txtRaw.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right))));
            this.txtRaw.BackColor = System.Drawing.Color.White;
            this.txtRaw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRaw.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtRaw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(96)))), ((int)(((byte)(106)))));
            this.txtRaw.Location = new System.Drawing.Point(508, 30);
            this.txtRaw.Multiline = true;
            this.txtRaw.Name = "txtRaw";
            this.txtRaw.ReadOnly = true;
            this.txtRaw.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtRaw.Size = new System.Drawing.Size(316, 192);
            this.txtRaw.TabIndex = 7;
            this.txtRaw.WordWrap = false;
            // 
            // labelResultMessage
            // 
            this.labelResultMessage.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultMessage.AutoSize = false;
            this.labelResultMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(88)))), ((int)(((byte)(98)))));
            this.labelResultMessage.Location = new System.Drawing.Point(12, 148);
            this.labelResultMessage.Name = "labelResultMessage";
            this.labelResultMessage.Size = new System.Drawing.Size(486, 84);
            this.labelResultMessage.TabIndex = 6;
            this.labelResultMessage.Text = "等待报文…";
            // 
            // labelResultTime
            // 
            this.labelResultTime.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelResultTime.Location = new System.Drawing.Point(186, 112);
            this.labelResultTime.Name = "labelResultTime";
            this.labelResultTime.Size = new System.Drawing.Size(312, 22);
            this.labelResultTime.TabIndex = 5;
            this.labelResultTime.Text = "时间：—";
            // 
            // labelResultElapsed
            // 
            this.labelResultElapsed.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultElapsed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelResultElapsed.Location = new System.Drawing.Point(186, 88);
            this.labelResultElapsed.Name = "labelResultElapsed";
            this.labelResultElapsed.Size = new System.Drawing.Size(312, 22);
            this.labelResultElapsed.TabIndex = 4;
            this.labelResultElapsed.Text = "耗时：— ms";
            // 
            // labelResultCode
            // 
            this.labelResultCode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelResultCode.Location = new System.Drawing.Point(186, 64);
            this.labelResultCode.Name = "labelResultCode";
            this.labelResultCode.Size = new System.Drawing.Size(312, 22);
            this.labelResultCode.TabIndex = 3;
            this.labelResultCode.Text = "返回码：—";
            // 
            // labelResultType
            // 
            this.labelResultType.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelResultType.Location = new System.Drawing.Point(186, 40);
            this.labelResultType.Name = "labelResultType";
            this.labelResultType.Size = new System.Drawing.Size(312, 22);
            this.labelResultType.TabIndex = 2;
            this.labelResultType.Text = "类型：—";
            // 
            // labelResultBig
            // 
            this.labelResultBig.Font = new System.Drawing.Font("微软雅黑", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultBig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelResultBig.Location = new System.Drawing.Point(12, 40);
            this.labelResultBig.Name = "labelResultBig";
            this.labelResultBig.Size = new System.Drawing.Size(160, 60);
            this.labelResultBig.TabIndex = 1;
            this.labelResultBig.Text = "—";
            this.labelResultBig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelResultCaption
            // 
            this.labelResultCaption.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelResultCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelResultCaption.Location = new System.Drawing.Point(12, 8);
            this.labelResultCaption.Name = "labelResultCaption";
            this.labelResultCaption.Size = new System.Drawing.Size(300, 24);
            this.labelResultCaption.TabIndex = 0;
            this.labelResultCaption.Text = "最近一次报文结果";
            this.labelResultCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelOrder
            // 
            this.panelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelOrder.Controls.Add(this.listOrder);
            this.panelOrder.Controls.Add(this.labelOrderListTitle);
            this.panelOrder.Controls.Add(this.panelOrderButtons);
            this.panelOrder.Controls.Add(this.panelOrderBody);
            this.panelOrder.Controls.Add(this.labelOrderTitle);
            this.panelOrder.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelOrder.Location = new System.Drawing.Point(0, 0);
            this.panelOrder.Name = "panelOrder";
            this.panelOrder.Padding = new System.Windows.Forms.Padding(12, 0, 12, 10);
            this.panelOrder.Size = new System.Drawing.Size(340, 508);
            this.panelOrder.TabIndex = 0;
            // 
            // listOrder
            // 
            this.listOrder.BackColor = System.Drawing.Color.White;
            this.listOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listOrder.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listOrder.FormattingEnabled = true;
            this.listOrder.IntegralHeight = false;
            this.listOrder.ItemHeight = 34;
            this.listOrder.Location = new System.Drawing.Point(12, 232);
            this.listOrder.Name = "listOrder";
            this.listOrder.Size = new System.Drawing.Size(316, 226);
            this.listOrder.TabIndex = 3;
            this.listOrder.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listOrder_DrawItem);
            this.listOrder.SelectedIndexChanged += new System.EventHandler(this.listOrder_SelectedIndexChanged);
            // 
            // labelOrderListTitle
            // 
            this.labelOrderListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelOrderListTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelOrderListTitle.Location = new System.Drawing.Point(12, 208);
            this.labelOrderListTitle.Name = "labelOrderListTitle";
            this.labelOrderListTitle.Size = new System.Drawing.Size(316, 24);
            this.labelOrderListTitle.TabIndex = 2;
            this.labelOrderListTitle.Text = "工单列表（近 30 条，选中即载入）";
            this.labelOrderListTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelOrderButtons
            // 
            this.panelOrderButtons.Controls.Add(this.buttonReloadOrder);
            this.panelOrderButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelOrderButtons.Location = new System.Drawing.Point(12, 458);
            this.panelOrderButtons.Name = "panelOrderButtons";
            this.panelOrderButtons.Size = new System.Drawing.Size(316, 40);
            this.panelOrderButtons.TabIndex = 4;
            // 
            // buttonReloadOrder
            // 
            this.buttonReloadOrder.BackColor = System.Drawing.Color.White;
            this.buttonReloadOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonReloadOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReloadOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonReloadOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.buttonReloadOrder.Location = new System.Drawing.Point(0, 6);
            this.buttonReloadOrder.Name = "buttonReloadOrder";
            this.buttonReloadOrder.Size = new System.Drawing.Size(316, 30);
            this.buttonReloadOrder.TabIndex = 0;
            this.buttonReloadOrder.Text = "刷新工单列表（读数据库）";
            this.buttonReloadOrder.UseVisualStyleBackColor = false;
            this.buttonReloadOrder.Click += new System.EventHandler(this.buttonReloadOrder_Click);
            // 
            // panelOrderBody
            // 
            this.panelOrderBody.BackColor = System.Drawing.Color.White;
            this.panelOrderBody.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOrderBody.Controls.Add(this.labelOrderSource);
            this.panelOrderBody.Controls.Add(this.labelOrderStatus);
            this.panelOrderBody.Controls.Add(this.progressBarOrder);
            this.panelOrderBody.Controls.Add(this.labelOrderQty);
            this.panelOrderBody.Controls.Add(this.labelOrderProduct);
            this.panelOrderBody.Controls.Add(this.labelOrderNo);
            this.panelOrderBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOrderBody.Location = new System.Drawing.Point(12, 28);
            this.panelOrderBody.Name = "panelOrderBody";
            this.panelOrderBody.Size = new System.Drawing.Size(316, 180);
            this.panelOrderBody.TabIndex = 1;
            // 
            // labelOrderSource
            // 
            this.labelOrderSource.Font = new System.Drawing.Font("微软雅黑", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderSource.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelOrderSource.Location = new System.Drawing.Point(10, 152);
            this.labelOrderSource.Name = "labelOrderSource";
            this.labelOrderSource.Size = new System.Drawing.Size(294, 20);
            this.labelOrderSource.TabIndex = 5;
            this.labelOrderSource.Text = "来源：—";
            // 
            // labelOrderStatus
            // 
            this.labelOrderStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(88)))), ((int)(((byte)(98)))));
            this.labelOrderStatus.Location = new System.Drawing.Point(10, 126);
            this.labelOrderStatus.Name = "labelOrderStatus";
            this.labelOrderStatus.Size = new System.Drawing.Size(294, 22);
            this.labelOrderStatus.TabIndex = 4;
            this.labelOrderStatus.Text = "状态：—";
            // 
            // progressBarOrder
            // 
            this.progressBarOrder.Location = new System.Drawing.Point(10, 100);
            this.progressBarOrder.Name = "progressBarOrder";
            this.progressBarOrder.Size = new System.Drawing.Size(294, 14);
            this.progressBarOrder.TabIndex = 3;
            // 
            // labelOrderQty
            // 
            this.labelOrderQty.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(88)))), ((int)(((byte)(98)))));
            this.labelOrderQty.Location = new System.Drawing.Point(10, 74);
            this.labelOrderQty.Name = "labelOrderQty";
            this.labelOrderQty.Size = new System.Drawing.Size(294, 22);
            this.labelOrderQty.TabIndex = 2;
            this.labelOrderQty.Text = "计划 — / 完成 — / OK — / NG —";
            // 
            // labelOrderProduct
            // 
            this.labelOrderProduct.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(88)))), ((int)(((byte)(98)))));
            this.labelOrderProduct.Location = new System.Drawing.Point(10, 46);
            this.labelOrderProduct.Name = "labelOrderProduct";
            this.labelOrderProduct.Size = new System.Drawing.Size(294, 22);
            this.labelOrderProduct.TabIndex = 1;
            this.labelOrderProduct.Text = "产品：—";
            // 
            // labelOrderNo
            // 
            this.labelOrderNo.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelOrderNo.Location = new System.Drawing.Point(10, 10);
            this.labelOrderNo.Name = "labelOrderNo";
            this.labelOrderNo.Size = new System.Drawing.Size(294, 30);
            this.labelOrderNo.TabIndex = 0;
            this.labelOrderNo.Text = "—";
            this.labelOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelOrderTitle
            // 
            this.labelOrderTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelOrderTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOrderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelOrderTitle.Location = new System.Drawing.Point(12, 0);
            this.labelOrderTitle.Name = "labelOrderTitle";
            this.labelOrderTitle.Size = new System.Drawing.Size(316, 28);
            this.labelOrderTitle.TabIndex = 0;
            this.labelOrderTitle.Text = "当前工单";
            this.labelOrderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelFooter.Controls.Add(this.labelHint);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(12, 580);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1176, 44);
            this.panelFooter.TabIndex = 1;
            // 
            // labelHint
            // 
            this.labelHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelHint.Location = new System.Drawing.Point(0, 0);
            this.labelHint.Name = "labelHint";
            this.labelHint.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.labelHint.Size = new System.Drawing.Size(1176, 44);
            this.labelHint.TabIndex = 0;
            this.labelHint.Text = "提示：先在 SettingsConfig.json 的「SFC模组」里填服务地址与站别/线别；没有接口时勾选「本地模拟」先跑通界面与落库。";
            this.labelHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelToolbar
            // 
            this.panelToolbar.BackColor = System.Drawing.Color.White;
            this.panelToolbar.Controls.Add(this.labelConn);
            this.panelToolbar.Controls.Add(this.checkBoxMock);
            this.panelToolbar.Controls.Add(this.buttonQuerySn);
            this.panelToolbar.Controls.Add(this.buttonPullOrder);
            this.panelToolbar.Controls.Add(this.comboResult);
            this.panelToolbar.Controls.Add(this.buttonTrackOut);
            this.panelToolbar.Controls.Add(this.buttonTrackIn);
            this.panelToolbar.Controls.Add(this.txtSn);
            this.panelToolbar.Controls.Add(this.labelSn);
            this.panelToolbar.Controls.Add(this.txtWorkOrder);
            this.panelToolbar.Controls.Add(this.labelWorkOrder);
            this.panelToolbar.AutoScroll = true;
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(12, 12);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1176, 60);
            this.panelToolbar.TabIndex = 0;
            // 
            // labelConn
            // 
            this.labelConn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelConn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelConn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelConn.Location = new System.Drawing.Point(1052, 16);
            this.labelConn.Name = "labelConn";
            this.labelConn.Size = new System.Drawing.Size(112, 26);
            this.labelConn.TabIndex = 10;
            this.labelConn.Text = "● 未配置 MES";
            this.labelConn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // checkBoxMock
            // 
            this.checkBoxMock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBoxMock.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBoxMock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.checkBoxMock.Location = new System.Drawing.Point(948, 19);
            this.checkBoxMock.Name = "checkBoxMock";
            this.checkBoxMock.Size = new System.Drawing.Size(92, 22);
            this.checkBoxMock.TabIndex = 9;
            this.checkBoxMock.Text = "本地模拟";
            this.checkBoxMock.UseVisualStyleBackColor = true;
            this.checkBoxMock.CheckedChanged += new System.EventHandler(this.checkBoxMock_CheckedChanged);
            // 
            // buttonQuerySn
            // 
            this.buttonQuerySn.BackColor = System.Drawing.Color.White;
            this.buttonQuerySn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonQuerySn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuerySn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonQuerySn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.buttonQuerySn.Location = new System.Drawing.Point(846, 14);
            this.buttonQuerySn.Name = "buttonQuerySn";
            this.buttonQuerySn.Size = new System.Drawing.Size(96, 32);
            this.buttonQuerySn.TabIndex = 8;
            this.buttonQuerySn.Text = "查询 SN";
            this.buttonQuerySn.UseVisualStyleBackColor = false;
            this.buttonQuerySn.Click += new System.EventHandler(this.buttonQuerySn_Click);
            // 
            // buttonPullOrder
            // 
            this.buttonPullOrder.BackColor = System.Drawing.Color.White;
            this.buttonPullOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonPullOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPullOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonPullOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.buttonPullOrder.Location = new System.Drawing.Point(742, 14);
            this.buttonPullOrder.Name = "buttonPullOrder";
            this.buttonPullOrder.Size = new System.Drawing.Size(96, 32);
            this.buttonPullOrder.TabIndex = 7;
            this.buttonPullOrder.Text = "拉取工单";
            this.buttonPullOrder.UseVisualStyleBackColor = false;
            this.buttonPullOrder.Click += new System.EventHandler(this.buttonPullOrder_Click);
            // 
            // comboResult
            // 
            this.comboResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboResult.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboResult.FormattingEnabled = true;
            this.comboResult.Items.AddRange(new object[] {
            "OK",
            "NG"});
            this.comboResult.Location = new System.Drawing.Point(664, 18);
            this.comboResult.Name = "comboResult";
            this.comboResult.Size = new System.Drawing.Size(64, 25);
            this.comboResult.TabIndex = 6;
            // 
            // buttonTrackOut
            // 
            this.buttonTrackOut.BackColor = System.Drawing.Color.White;
            this.buttonTrackOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonTrackOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTrackOut.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonTrackOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.buttonTrackOut.Location = new System.Drawing.Point(572, 14);
            this.buttonTrackOut.Name = "buttonTrackOut";
            this.buttonTrackOut.Size = new System.Drawing.Size(84, 32);
            this.buttonTrackOut.TabIndex = 5;
            this.buttonTrackOut.Text = "出站";
            this.buttonTrackOut.UseVisualStyleBackColor = false;
            this.buttonTrackOut.Click += new System.EventHandler(this.buttonTrackOut_Click);
            // 
            // buttonTrackIn
            // 
            this.buttonTrackIn.BackColor = System.Drawing.Color.White;
            this.buttonTrackIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonTrackIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTrackIn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonTrackIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.buttonTrackIn.Location = new System.Drawing.Point(484, 14);
            this.buttonTrackIn.Name = "buttonTrackIn";
            this.buttonTrackIn.Size = new System.Drawing.Size(84, 32);
            this.buttonTrackIn.TabIndex = 4;
            this.buttonTrackIn.Text = "进站";
            this.buttonTrackIn.UseVisualStyleBackColor = false;
            this.buttonTrackIn.Click += new System.EventHandler(this.buttonTrackIn_Click);
            // 
            // txtSn
            // 
            this.txtSn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtSn.Location = new System.Drawing.Point(292, 18);
            this.txtSn.Name = "txtSn";
            this.txtSn.Size = new System.Drawing.Size(182, 25);
            this.txtSn.TabIndex = 3;
            this.txtSn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSn_KeyDown);
            // 
            // labelSn
            // 
            this.labelSn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelSn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(88)))), ((int)(((byte)(98)))));
            this.labelSn.Location = new System.Drawing.Point(232, 18);
            this.labelSn.Name = "labelSn";
            this.labelSn.Size = new System.Drawing.Size(56, 26);
            this.labelSn.TabIndex = 2;
            this.labelSn.Text = "产品SN";
            this.labelSn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtWorkOrder
            // 
            this.txtWorkOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWorkOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtWorkOrder.Location = new System.Drawing.Point(66, 18);
            this.txtWorkOrder.Name = "txtWorkOrder";
            this.txtWorkOrder.Size = new System.Drawing.Size(160, 25);
            this.txtWorkOrder.TabIndex = 1;
            // 
            // labelWorkOrder
            // 
            this.labelWorkOrder.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelWorkOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(88)))), ((int)(((byte)(98)))));
            this.labelWorkOrder.Location = new System.Drawing.Point(0, 18);
            this.labelWorkOrder.Name = "labelWorkOrder";
            this.labelWorkOrder.Size = new System.Drawing.Size(60, 26);
            this.labelWorkOrder.TabIndex = 0;
            this.labelWorkOrder.Text = "工单号";
            this.labelWorkOrder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SFCModuleUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "SFCModuleUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelMessages.ResumeLayout(false);
            this.panelResult.ResumeLayout(false);
            this.panelResult.PerformLayout();
            this.panelOrder.ResumeLayout(false);
            this.panelOrderButtons.ResumeLayout(false);
            this.panelOrderBody.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        /// <summary>标题栏容器（Dock=Top）</summary>
        private System.Windows.Forms.Panel panelHeader;
        /// <summary>标题栏第一行：主标题</summary>
        private System.Windows.Forms.Label labelTitle;
        /// <summary>标题栏第二行：副标题</summary>
        private System.Windows.Forms.Label labelDescription;
        /// <summary>内容区（Dock=Fill）</summary>
        private System.Windows.Forms.Panel panelContent;

        /// <summary>顶部工具条：工单号 / 产品SN / 进站 / 出站 / 拉取工单 / 查询SN / 本地模拟</summary>
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Label labelWorkOrder;
        private System.Windows.Forms.TextBox txtWorkOrder;
        private System.Windows.Forms.Label labelSn;
        private System.Windows.Forms.TextBox txtSn;
        private System.Windows.Forms.Button buttonTrackIn;
        private System.Windows.Forms.Button buttonTrackOut;
        private System.Windows.Forms.ComboBox comboResult;
        private System.Windows.Forms.Button buttonPullOrder;
        private System.Windows.Forms.Button buttonQuerySn;
        private System.Windows.Forms.CheckBox checkBoxMock;
        private System.Windows.Forms.Label labelConn;

        /// <summary>主区：左侧工单、右上结果回显、右下报文流水</summary>
        private System.Windows.Forms.Panel panelMain;

        /// <summary>左：当前工单卡片 + 工单列表</summary>
        private System.Windows.Forms.Panel panelOrder;
        private System.Windows.Forms.Label labelOrderTitle;
        private System.Windows.Forms.Panel panelOrderBody;
        private System.Windows.Forms.Label labelOrderNo;
        private System.Windows.Forms.Label labelOrderProduct;
        private System.Windows.Forms.Label labelOrderQty;
        private System.Windows.Forms.ProgressBar progressBarOrder;
        private System.Windows.Forms.Label labelOrderStatus;
        private System.Windows.Forms.Label labelOrderSource;
        private System.Windows.Forms.Label labelOrderListTitle;
        private System.Windows.Forms.ListBox listOrder;
        private System.Windows.Forms.Panel panelOrderButtons;
        private System.Windows.Forms.Button buttonReloadOrder;

        /// <summary>右上：最近一次报文结果 + 原始 JSON</summary>
        private System.Windows.Forms.Panel panelResult;
        private System.Windows.Forms.Label labelResultCaption;
        private System.Windows.Forms.Label labelResultBig;
        private System.Windows.Forms.Label labelResultType;
        private System.Windows.Forms.Label labelResultCode;
        private System.Windows.Forms.Label labelResultElapsed;
        private System.Windows.Forms.Label labelResultTime;
        private System.Windows.Forms.Label labelResultMessage;
        private System.Windows.Forms.TextBox txtRaw;

        /// <summary>右下：报文流水</summary>
        private System.Windows.Forms.Panel panelMessages;
        private System.Windows.Forms.Label labelMessageTitle;
        private System.Windows.Forms.ListBox listMessage;

        /// <summary>底部提示条</summary>
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label labelHint;
    }
}


