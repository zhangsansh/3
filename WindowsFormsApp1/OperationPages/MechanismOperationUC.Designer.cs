namespace WindowsFormsApp1.OperationPages
{
    partial class MechanismOperationUC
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
            if (disposing)
            {
                // 采集定时器由逻辑代码创建，不挂在 components 里，这里单独收尾
                if (_pollTimer != null)
                {
                    try { _pollTimer.Stop(); _pollTimer.Dispose(); }
                    catch { /* 释放失败不影响页面销毁 */ }
                    _pollTimer = null;
                }

                if (components != null)
                {
                    components.Dispose();
                }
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
            this.panelModules = new System.Windows.Forms.Panel();
            this.flowModules = new System.Windows.Forms.FlowLayoutPanel();
            this.labelModulesTitle = new System.Windows.Forms.Label();
            this.panelRecord = new System.Windows.Forms.Panel();
            this.listBoxRecords = new System.Windows.Forms.ListBox();
            this.labelRecordTitle = new System.Windows.Forms.Label();
            this.panelInterlock = new System.Windows.Forms.Panel();
            this.flowInterlock = new System.Windows.Forms.FlowLayoutPanel();
            this.labelInterlockTip = new System.Windows.Forms.Label();
            this.labelInterlockTitle = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelAirState = new System.Windows.Forms.Label();
            this.labelServoState = new System.Windows.Forms.Label();
            this.labelEstopState = new System.Windows.Forms.Label();
            this.labelWorkMode = new System.Windows.Forms.Label();
            this.labelPlcState = new System.Windows.Forms.Label();
            this.numStepDistance = new System.Windows.Forms.NumericUpDown();
            this.labelStepCaption = new System.Windows.Forms.Label();
            this.buttonAlarmReset = new System.Windows.Forms.Button();
            this.buttonStopAll = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelModules.SuspendLayout();
            this.panelRecord.SuspendLayout();
            this.panelInterlock.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStepDistance)).BeginInit();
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
            this.labelDescription.Text = "机构点动、单步、回原点等手动动作与互锁提示；按部位分区操作，报警自动落库";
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
            this.labelTitle.Text = "机构模组操作";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelModules);
            this.panelContent.Controls.Add(this.panelRecord);
            this.panelContent.Controls.Add(this.panelInterlock);
            this.panelContent.Controls.Add(this.panelTop);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelModules
            // 
            this.panelModules.BackColor = System.Drawing.Color.White;
            this.panelModules.Controls.Add(this.flowModules);
            this.panelModules.Controls.Add(this.labelModulesTitle);
            this.panelModules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelModules.Location = new System.Drawing.Point(12, 68);
            this.panelModules.Name = "panelModules";
            this.panelModules.Padding = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.panelModules.Size = new System.Drawing.Size(876, 400);
            this.panelModules.TabIndex = 3;
            // 
            // flowModules
            // 
            this.flowModules.AutoScroll = true;
            this.flowModules.BackColor = System.Drawing.Color.White;
            this.flowModules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowModules.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowModules.Location = new System.Drawing.Point(0, 28);
            this.flowModules.Name = "flowModules";
            this.flowModules.Size = new System.Drawing.Size(864, 368);
            this.flowModules.TabIndex = 1;
            this.flowModules.WrapContents = true;
            // 
            // labelModulesTitle
            // 
            this.labelModulesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelModulesTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelModulesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelModulesTitle.Location = new System.Drawing.Point(0, 0);
            this.labelModulesTitle.Name = "labelModulesTitle";
            this.labelModulesTitle.Size = new System.Drawing.Size(864, 28);
            this.labelModulesTitle.TabIndex = 0;
            this.labelModulesTitle.Text = "机构部位（点动为“按住动作、松开即停”；单步/回原点只对所在部位下发）";
            this.labelModulesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRecord
            // 
            this.panelRecord.BackColor = System.Drawing.Color.White;
            this.panelRecord.Controls.Add(this.listBoxRecords);
            this.panelRecord.Controls.Add(this.labelRecordTitle);
            this.panelRecord.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRecord.Location = new System.Drawing.Point(12, 468);
            this.panelRecord.Name = "panelRecord";
            this.panelRecord.Padding = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.panelRecord.Size = new System.Drawing.Size(876, 156);
            this.panelRecord.TabIndex = 2;
            // 
            // listBoxRecords
            // 
            this.listBoxRecords.BackColor = System.Drawing.Color.White;
            this.listBoxRecords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxRecords.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listBoxRecords.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listBoxRecords.FormattingEnabled = true;
            this.listBoxRecords.IntegralHeight = false;
            this.listBoxRecords.ItemHeight = 24;
            this.listBoxRecords.Location = new System.Drawing.Point(0, 32);
            this.listBoxRecords.Name = "listBoxRecords";
            this.listBoxRecords.Size = new System.Drawing.Size(864, 124);
            this.listBoxRecords.TabIndex = 1;
            this.listBoxRecords.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listBoxRecords_DrawItem);
            // 
            // labelRecordTitle
            // 
            this.labelRecordTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelRecordTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelRecordTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelRecordTitle.Location = new System.Drawing.Point(0, 4);
            this.labelRecordTitle.Name = "labelRecordTitle";
            this.labelRecordTitle.Size = new System.Drawing.Size(864, 28);
            this.labelRecordTitle.TabIndex = 0;
            this.labelRecordTitle.Text = "机构报警与操作记录（报警写 tb_alarm，动作写 tb_operate_log，最近 300 条）";
            this.labelRecordTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelInterlock
            // 
            this.panelInterlock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelInterlock.Controls.Add(this.flowInterlock);
            this.panelInterlock.Controls.Add(this.labelInterlockTip);
            this.panelInterlock.Controls.Add(this.labelInterlockTitle);
            this.panelInterlock.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelInterlock.Location = new System.Drawing.Point(888, 68);
            this.panelInterlock.Name = "panelInterlock";
            this.panelInterlock.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelInterlock.Size = new System.Drawing.Size(300, 556);
            this.panelInterlock.TabIndex = 1;
            // 
            // flowInterlock
            // 
            this.flowInterlock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.flowInterlock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowInterlock.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowInterlock.Location = new System.Drawing.Point(12, 28);
            this.flowInterlock.Name = "flowInterlock";
            this.flowInterlock.Size = new System.Drawing.Size(288, 460);
            this.flowInterlock.TabIndex = 1;
            this.flowInterlock.WrapContents = false;
            // 
            // labelInterlockTip
            // 
            this.labelInterlockTip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.labelInterlockTip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelInterlockTip.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelInterlockTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelInterlockTip.Location = new System.Drawing.Point(12, 488);
            this.labelInterlockTip.Name = "labelInterlockTip";
            this.labelInterlockTip.Padding = new System.Windows.Forms.Padding(8);
            this.labelInterlockTip.Size = new System.Drawing.Size(288, 68);
            this.labelInterlockTip.TabIndex = 2;
            this.labelInterlockTip.Text = "等待 PLC 状态…";
            // 
            // labelInterlockTitle
            // 
            this.labelInterlockTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelInterlockTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelInterlockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelInterlockTitle.Location = new System.Drawing.Point(12, 0);
            this.labelInterlockTitle.Name = "labelInterlockTitle";
            this.labelInterlockTitle.Size = new System.Drawing.Size(288, 28);
            this.labelInterlockTitle.TabIndex = 0;
            this.labelInterlockTitle.Text = "互锁状态（未满足禁止手动动作）";
            this.labelInterlockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.labelAirState);
            this.panelTop.Controls.Add(this.labelServoState);
            this.panelTop.Controls.Add(this.labelEstopState);
            this.panelTop.Controls.Add(this.labelWorkMode);
            this.panelTop.Controls.Add(this.labelPlcState);
            this.panelTop.Controls.Add(this.numStepDistance);
            this.panelTop.Controls.Add(this.labelStepCaption);
            this.panelTop.Controls.Add(this.buttonAlarmReset);
            this.panelTop.Controls.Add(this.buttonStopAll);
            this.panelTop.Controls.Add(this.buttonRefresh);
            this.panelTop.AutoScroll = true;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(12, 12);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1176, 56);
            this.panelTop.TabIndex = 0;
            // 
            // labelAirState
            // 
            this.labelAirState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAirState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelAirState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelAirState.Location = new System.Drawing.Point(1056, 10);
            this.labelAirState.Name = "labelAirState";
            this.labelAirState.Size = new System.Drawing.Size(120, 32);
            this.labelAirState.TabIndex = 9;
            this.labelAirState.Text = "● 气压：未知";
            this.labelAirState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelServoState
            // 
            this.labelServoState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelServoState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelServoState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelServoState.Location = new System.Drawing.Point(932, 10);
            this.labelServoState.Name = "labelServoState";
            this.labelServoState.Size = new System.Drawing.Size(120, 32);
            this.labelServoState.TabIndex = 8;
            this.labelServoState.Text = "● 伺服：未知";
            this.labelServoState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelEstopState
            // 
            this.labelEstopState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelEstopState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelEstopState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelEstopState.Location = new System.Drawing.Point(808, 10);
            this.labelEstopState.Name = "labelEstopState";
            this.labelEstopState.Size = new System.Drawing.Size(120, 32);
            this.labelEstopState.TabIndex = 7;
            this.labelEstopState.Text = "● 急停：未知";
            this.labelEstopState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelWorkMode
            // 
            this.labelWorkMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelWorkMode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelWorkMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelWorkMode.Location = new System.Drawing.Point(684, 10);
            this.labelWorkMode.Name = "labelWorkMode";
            this.labelWorkMode.Size = new System.Drawing.Size(120, 32);
            this.labelWorkMode.TabIndex = 6;
            this.labelWorkMode.Text = "● 模式：未知";
            this.labelWorkMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPlcState
            // 
            this.labelPlcState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelPlcState.Location = new System.Drawing.Point(560, 10);
            this.labelPlcState.Name = "labelPlcState";
            this.labelPlcState.Size = new System.Drawing.Size(120, 32);
            this.labelPlcState.TabIndex = 5;
            this.labelPlcState.Text = "● PLC：未连接";
            this.labelPlcState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numStepDistance
            // 
            this.numStepDistance.DecimalPlaces = 1;
            this.numStepDistance.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numStepDistance.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numStepDistance.Location = new System.Drawing.Point(412, 14);
            this.numStepDistance.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numStepDistance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numStepDistance.Name = "numStepDistance";
            this.numStepDistance.Size = new System.Drawing.Size(72, 23);
            this.numStepDistance.TabIndex = 4;
            this.numStepDistance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numStepDistance.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // labelStepCaption
            // 
            this.labelStepCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelStepCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.labelStepCaption.Location = new System.Drawing.Point(306, 10);
            this.labelStepCaption.Name = "labelStepCaption";
            this.labelStepCaption.Size = new System.Drawing.Size(100, 32);
            this.labelStepCaption.TabIndex = 3;
            this.labelStepCaption.Text = "单步距离(mm)";
            this.labelStepCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonAlarmReset
            // 
            this.buttonAlarmReset.BackColor = System.Drawing.Color.White;
            this.buttonAlarmReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonAlarmReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAlarmReset.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonAlarmReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.buttonAlarmReset.Location = new System.Drawing.Point(200, 10);
            this.buttonAlarmReset.Name = "buttonAlarmReset";
            this.buttonAlarmReset.Size = new System.Drawing.Size(96, 32);
            this.buttonAlarmReset.TabIndex = 2;
            this.buttonAlarmReset.Text = "报警复位";
            this.buttonAlarmReset.UseVisualStyleBackColor = false;
            this.buttonAlarmReset.Click += new System.EventHandler(this.buttonAlarmReset_Click);
            // 
            // buttonStopAll
            // 
            this.buttonStopAll.BackColor = System.Drawing.Color.White;
            this.buttonStopAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonStopAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStopAll.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonStopAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.buttonStopAll.Location = new System.Drawing.Point(96, 10);
            this.buttonStopAll.Name = "buttonStopAll";
            this.buttonStopAll.Size = new System.Drawing.Size(96, 32);
            this.buttonStopAll.TabIndex = 1;
            this.buttonStopAll.Text = "全部停止";
            this.buttonStopAll.UseVisualStyleBackColor = false;
            this.buttonStopAll.Click += new System.EventHandler(this.buttonStopAll_Click);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.BackColor = System.Drawing.Color.White;
            this.buttonRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.buttonRefresh.Location = new System.Drawing.Point(0, 10);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(88, 32);
            this.buttonRefresh.TabIndex = 0;
            this.buttonRefresh.Text = "刷新状态";
            this.buttonRefresh.UseVisualStyleBackColor = false;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // MechanismOperationUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "MechanismOperationUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelModules.ResumeLayout(false);
            this.panelRecord.ResumeLayout(false);
            this.panelInterlock.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numStepDistance)).EndInit();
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

        /// <summary>顶部工具条：PLC/模式/急停/伺服/气压状态 + 单步距离 + 刷新/停止/复位</summary>
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelPlcState;
        private System.Windows.Forms.Label labelWorkMode;
        private System.Windows.Forms.Label labelEstopState;
        private System.Windows.Forms.Label labelServoState;
        private System.Windows.Forms.Label labelAirState;
        private System.Windows.Forms.Label labelStepCaption;
        private System.Windows.Forms.NumericUpDown numStepDistance;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonStopAll;
        private System.Windows.Forms.Button buttonAlarmReset;

        /// <summary>右侧互锁面板：状态项动态生成，底部是“允许/禁止”结论</summary>
        private System.Windows.Forms.Panel panelInterlock;
        private System.Windows.Forms.Label labelInterlockTitle;
        private System.Windows.Forms.FlowLayoutPanel flowInterlock;
        private System.Windows.Forms.Label labelInterlockTip;

        /// <summary>中间机构部位区：每个部位一张卡片，卡片由逻辑代码按定义生成</summary>
        private System.Windows.Forms.Panel panelModules;
        private System.Windows.Forms.Label labelModulesTitle;
        private System.Windows.Forms.FlowLayoutPanel flowModules;

        /// <summary>底部记录区：报警 + 操作留痕（非表格，自绘列表）</summary>
        private System.Windows.Forms.Panel panelRecord;
        private System.Windows.Forms.Label labelRecordTitle;
        private System.Windows.Forms.ListBox listBoxRecords;

        /// <summary>界面提示（按钮说明、地址含义）</summary>
        private System.Windows.Forms.ToolTip toolTipMain;
    }
}
