namespace WindowsFormsApp1.OperationPages
{
    partial class WeldingMachineUC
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelParts = new System.Windows.Forms.Panel();
            this.panelSide = new System.Windows.Forms.Panel();
            this.labelAlarmTitle = new System.Windows.Forms.Label();
            this.listAlarm = new System.Windows.Forms.ListBox();
            this.labelRecordTitle = new System.Windows.Forms.Label();
            this.listRecord = new System.Windows.Forms.ListBox();
            this.txtRecordDetail = new System.Windows.Forms.TextBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.labelHint = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelPlcState = new System.Windows.Forms.Label();
            this.labelMode = new System.Windows.Forms.Label();
            this.labelEstop = new System.Windows.Forms.Label();
            this.labelDoor = new System.Windows.Forms.Label();
            this.labelAir = new System.Windows.Forms.Label();
            this.labelPower = new System.Windows.Forms.Label();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonStopAll = new System.Windows.Forms.Button();
            this.buttonAlarmReset = new System.Windows.Forms.Button();
            this.timerPoll = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelSide.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.panelTop.SuspendLayout();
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
            this.labelDescription.Text = "焊接机模组：整机手动操作（加热 / 加压 / 焊接动作），按 DB109 状态做互锁与报警记录";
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
            this.labelTitle.Text = "焊接机模组";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelMain);
            this.panelContent.Controls.Add(this.panelFooter);
            this.panelContent.Controls.Add(this.panelTop);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.labelPlcState);
            this.panelTop.Controls.Add(this.labelMode);
            this.panelTop.Controls.Add(this.labelEstop);
            this.panelTop.Controls.Add(this.labelDoor);
            this.panelTop.Controls.Add(this.labelAir);
            this.panelTop.Controls.Add(this.labelPower);
            this.panelTop.Controls.Add(this.buttonRefresh);
            this.panelTop.Controls.Add(this.buttonStopAll);
            this.panelTop.Controls.Add(this.buttonAlarmReset);
            this.panelTop.AutoScroll = true;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(12, 8);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1176, 64);
            this.panelTop.TabIndex = 0;
            // 
            // labelPlcState
            // 
            this.labelPlcState.AutoSize = false;
            this.labelPlcState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.labelPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelPlcState.Location = new System.Drawing.Point(0, 20);
            this.labelPlcState.Name = "labelPlcState";
            this.labelPlcState.Size = new System.Drawing.Size(150, 26);
            this.labelPlcState.TabIndex = 0;
            this.labelPlcState.Text = "PLC 未连接";
            this.labelPlcState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelMode
            // 
            this.labelMode.AutoSize = false;
            this.labelMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.labelMode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelMode.Location = new System.Drawing.Point(158, 20);
            this.labelMode.Name = "labelMode";
            this.labelMode.Size = new System.Drawing.Size(130, 26);
            this.labelMode.TabIndex = 1;
            this.labelMode.Text = "模式 —";
            this.labelMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelEstop
            // 
            this.labelEstop.AutoSize = false;
            this.labelEstop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.labelEstop.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelEstop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelEstop.Location = new System.Drawing.Point(296, 20);
            this.labelEstop.Name = "labelEstop";
            this.labelEstop.Size = new System.Drawing.Size(140, 26);
            this.labelEstop.TabIndex = 2;
            this.labelEstop.Text = "急停 —";
            this.labelEstop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDoor
            // 
            this.labelDoor.AutoSize = false;
            this.labelDoor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.labelDoor.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelDoor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelDoor.Location = new System.Drawing.Point(444, 20);
            this.labelDoor.Name = "labelDoor";
            this.labelDoor.Size = new System.Drawing.Size(150, 26);
            this.labelDoor.TabIndex = 3;
            this.labelDoor.Text = "安全门 —";
            this.labelDoor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelAir
            // 
            this.labelAir.AutoSize = false;
            this.labelAir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.labelAir.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelAir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelAir.Location = new System.Drawing.Point(602, 20);
            this.labelAir.Name = "labelAir";
            this.labelAir.Size = new System.Drawing.Size(140, 26);
            this.labelAir.TabIndex = 4;
            this.labelAir.Text = "气源 —";
            this.labelAir.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelPower
            // 
            this.labelPower.AutoSize = false;
            this.labelPower.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.labelPower.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPower.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelPower.Location = new System.Drawing.Point(750, 20);
            this.labelPower.Name = "labelPower";
            this.labelPower.Size = new System.Drawing.Size(140, 26);
            this.labelPower.TabIndex = 5;
            this.labelPower.Text = "焊机电源 —";
            this.labelPower.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(211)))), ((int)(((byte)(219)))));
            this.buttonRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(91)))), ((int)(((byte)(99)))));
            this.buttonRefresh.Location = new System.Drawing.Point(896, 17);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(88, 32);
            this.buttonRefresh.TabIndex = 6;
            this.buttonRefresh.Text = "刷新状态";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // buttonStopAll
            // 
            this.buttonStopAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonStopAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.buttonStopAll.FlatAppearance.BorderSize = 0;
            this.buttonStopAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStopAll.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonStopAll.ForeColor = System.Drawing.Color.White;
            this.buttonStopAll.Location = new System.Drawing.Point(992, 17);
            this.buttonStopAll.Name = "buttonStopAll";
            this.buttonStopAll.Size = new System.Drawing.Size(84, 32);
            this.buttonStopAll.TabIndex = 7;
            this.buttonStopAll.Text = "整机停止";
            this.buttonStopAll.UseVisualStyleBackColor = false;
            this.buttonStopAll.Click += new System.EventHandler(this.buttonStopAll_Click);
            // 
            // buttonAlarmReset
            // 
            this.buttonAlarmReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAlarmReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.buttonAlarmReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAlarmReset.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonAlarmReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.buttonAlarmReset.Location = new System.Drawing.Point(1084, 17);
            this.buttonAlarmReset.Name = "buttonAlarmReset";
            this.buttonAlarmReset.Size = new System.Drawing.Size(92, 32);
            this.buttonAlarmReset.TabIndex = 8;
            this.buttonAlarmReset.Text = "复位报警";
            this.buttonAlarmReset.UseVisualStyleBackColor = true;
            this.buttonAlarmReset.Click += new System.EventHandler(this.buttonAlarmReset_Click);
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelParts);
            this.panelMain.Controls.Add(this.panelSide);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(12, 72);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1176, 512);
            this.panelMain.TabIndex = 1;
            // 
            // panelParts
            // 
            this.panelParts.AutoScroll = true;
            this.panelParts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelParts.Location = new System.Drawing.Point(0, 0);
            this.panelParts.Name = "panelParts";
            this.panelParts.Size = new System.Drawing.Size(804, 512);
            this.panelParts.TabIndex = 0;
            // 
            // panelSide
            // 
            this.panelSide.Controls.Add(this.labelAlarmTitle);
            this.panelSide.Controls.Add(this.listAlarm);
            this.panelSide.Controls.Add(this.labelRecordTitle);
            this.panelSide.Controls.Add(this.listRecord);
            this.panelSide.Controls.Add(this.txtRecordDetail);
            this.panelSide.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSide.Location = new System.Drawing.Point(804, 0);
            this.panelSide.Name = "panelSide";
            this.panelSide.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelSide.Size = new System.Drawing.Size(372, 512);
            this.panelSide.TabIndex = 1;
            // 
            // labelAlarmTitle
            // 
            this.labelAlarmTitle.AutoSize = false;
            this.labelAlarmTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelAlarmTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelAlarmTitle.Location = new System.Drawing.Point(12, 0);
            this.labelAlarmTitle.Name = "labelAlarmTitle";
            this.labelAlarmTitle.Size = new System.Drawing.Size(360, 26);
            this.labelAlarmTitle.TabIndex = 0;
            this.labelAlarmTitle.Text = "当前报警（0 条）";
            this.labelAlarmTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listAlarm
            // 
            this.listAlarm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listAlarm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listAlarm.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listAlarm.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listAlarm.FormattingEnabled = true;
            this.listAlarm.ItemHeight = 36;
            this.listAlarm.Location = new System.Drawing.Point(12, 28);
            this.listAlarm.Name = "listAlarm";
            this.listAlarm.Size = new System.Drawing.Size(360, 146);
            this.listAlarm.TabIndex = 1;
            this.listAlarm.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listAlarm_DrawItem);
            // 
            // labelRecordTitle
            // 
            this.labelRecordTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelRecordTitle.AutoSize = false;
            this.labelRecordTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelRecordTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelRecordTitle.Location = new System.Drawing.Point(12, 182);
            this.labelRecordTitle.Name = "labelRecordTitle";
            this.labelRecordTitle.Size = new System.Drawing.Size(360, 26);
            this.labelRecordTitle.TabIndex = 2;
            this.labelRecordTitle.Text = "操作 / 报警记录（最近 200 条）";
            this.labelRecordTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listRecord
            // 
            this.listRecord.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listRecord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listRecord.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listRecord.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listRecord.FormattingEnabled = true;
            this.listRecord.ItemHeight = 34;
            this.listRecord.Location = new System.Drawing.Point(12, 210);
            this.listRecord.Name = "listRecord";
            this.listRecord.Size = new System.Drawing.Size(360, 172);
            this.listRecord.TabIndex = 3;
            this.listRecord.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listRecord_DrawItem);
            this.listRecord.SelectedIndexChanged += new System.EventHandler(this.listRecord_SelectedIndexChanged);
            // 
            // txtRecordDetail
            // 
            this.txtRecordDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecordDetail.BackColor = System.Drawing.Color.White;
            this.txtRecordDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRecordDetail.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtRecordDetail.Location = new System.Drawing.Point(12, 392);
            this.txtRecordDetail.Multiline = true;
            this.txtRecordDetail.Name = "txtRecordDetail";
            this.txtRecordDetail.ReadOnly = true;
            this.txtRecordDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRecordDetail.Size = new System.Drawing.Size(360, 116);
            this.txtRecordDetail.TabIndex = 4;
            this.txtRecordDetail.WordWrap = true;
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
            this.labelHint.AutoSize = false;
            this.labelHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(134)))), ((int)(((byte)(140)))));
            this.labelHint.Location = new System.Drawing.Point(0, 10);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(1170, 24);
            this.labelHint.TabIndex = 0;
            this.labelHint.Text = "提示：所有按钮均为手动脉冲指令（200ms），互锁不满足时按钮置灰。";
            this.labelHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerPoll
            // 
            this.timerPoll.Interval = 500;
            this.timerPoll.Tick += new System.EventHandler(this.timerPoll_Tick);
            // 
            // WeldingMachineUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "WeldingMachineUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelSide.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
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
        /// <summary>内容区（Dock=Fill）</summary>
        private System.Windows.Forms.Panel panelContent;

        /// <summary>顶部整机状态条：PLC/模式/急停/安全门/气源/焊机电源 + 刷新、整机停止、复位报警</summary>
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelPlcState;
        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.Label labelEstop;
        private System.Windows.Forms.Label labelDoor;
        private System.Windows.Forms.Label labelAir;
        private System.Windows.Forms.Label labelPower;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonStopAll;
        private System.Windows.Forms.Button buttonAlarmReset;

        /// <summary>主区：左侧各部位卡片（代码创建），右侧报警与记录</summary>
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelParts;
        private System.Windows.Forms.Panel panelSide;
        private System.Windows.Forms.Label labelAlarmTitle;
        private System.Windows.Forms.ListBox listAlarm;
        private System.Windows.Forms.Label labelRecordTitle;
        private System.Windows.Forms.ListBox listRecord;
        private System.Windows.Forms.TextBox txtRecordDetail;

        /// <summary>底部提示条</summary>
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label labelHint;

        /// <summary>状态轮询定时器（500ms，读 DB109）</summary>
        private System.Windows.Forms.Timer timerPoll;
    }
}
