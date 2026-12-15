namespace WindowsFormsApp1.OperationPages
{
    partial class PressureCurveUC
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
                if (_captureTimer != null)
                {
                    try { _captureTimer.Stop(); _captureTimer.Dispose(); }
                    catch { /* 释放失败不影响页面销毁 */ }
                    _captureTimer = null;
                }

                // 离屏缓冲是逻辑代码申请的，这里一并释放
                if (_buffer != null)
                {
                    try { _buffer.Dispose(); }
                    catch { /* 忽略 */ }
                    _buffer = null;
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelChart = new System.Windows.Forms.Panel();
            this.panelCanvas = new System.Windows.Forms.Panel();
            this.labelChartTip = new System.Windows.Forms.Label();
            this.labelChartTitle = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.labelHint = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.listHistory = new System.Windows.Forms.ListBox();
            this.panelHistoryButtons = new System.Windows.Forms.Panel();
            this.buttonDeleteHistory = new System.Windows.Forms.Button();
            this.checkBoxOverlay = new System.Windows.Forms.CheckBox();
            this.labelHistoryTitle = new System.Windows.Forms.Label();
            this.panelMetrics = new System.Windows.Forms.Panel();
            this.labelOverValue = new System.Windows.Forms.Label();
            this.labelOverCaption = new System.Windows.Forms.Label();
            this.labelCountValue = new System.Windows.Forms.Label();
            this.labelCountCaption = new System.Windows.Forms.Label();
            this.labelMinValue = new System.Windows.Forms.Label();
            this.labelMinCaption = new System.Windows.Forms.Label();
            this.labelAvgValue = new System.Windows.Forms.Label();
            this.labelAvgCaption = new System.Windows.Forms.Label();
            this.labelMaxValue = new System.Windows.Forms.Label();
            this.labelMaxCaption = new System.Windows.Forms.Label();
            this.labelSetValue = new System.Windows.Forms.Label();
            this.labelSetCaption = new System.Windows.Forms.Label();
            this.panelValue = new System.Windows.Forms.Panel();
            this.labelPressureValue = new System.Windows.Forms.Label();
            this.labelPressureCaption = new System.Windows.Forms.Label();
            this.labelStatsTitle = new System.Windows.Forms.Label();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.labelPlcState = new System.Windows.Forms.Label();
            this.labelCaptureState = new System.Windows.Forms.Label();
            this.checkBoxAuto = new System.Windows.Forms.CheckBox();
            this.buttonRefreshHistory = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonStop = new System.Windows.Forms.Button();
            this.buttonStart = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelChart.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.panelHistoryButtons.SuspendLayout();
            this.panelMetrics.SuspendLayout();
            this.panelValue.SuspendLayout();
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
            this.labelDescription.Text = "焊接压力实时曲线与历史曲线对比查看：实时采集 PLC 压力采样块，保存后写入数据库供追溯";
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
            this.labelTitle.Text = "压力曲线操作";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelChart);
            this.panelContent.Controls.Add(this.panelFooter);
            this.panelContent.Controls.Add(this.panelStats);
            this.panelContent.Controls.Add(this.panelToolbar);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelChart
            // 
            this.panelChart.BackColor = System.Drawing.Color.White;
            this.panelChart.Controls.Add(this.panelCanvas);
            this.panelChart.Controls.Add(this.labelChartTip);
            this.panelChart.Controls.Add(this.labelChartTitle);
            this.panelChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChart.Location = new System.Drawing.Point(12, 72);
            this.panelChart.Name = "panelChart";
            this.panelChart.Size = new System.Drawing.Size(872, 508);
            this.panelChart.TabIndex = 3;
            // 
            // panelCanvas
            // 
            this.panelCanvas.BackColor = System.Drawing.Color.White;
            this.panelCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanvas.Location = new System.Drawing.Point(0, 30);
            this.panelCanvas.Name = "panelCanvas";
            this.panelCanvas.Size = new System.Drawing.Size(872, 456);
            this.panelCanvas.TabIndex = 1;
            this.panelCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCanvas_Paint);
            this.panelCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelCanvas_MouseMove);
            this.panelCanvas.MouseLeave += new System.EventHandler(this.panelCanvas_MouseLeave);
            // 
            // labelChartTip
            // 
            this.labelChartTip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelChartTip.Font = new System.Drawing.Font("微软雅黑", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelChartTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(154)))), ((int)(((byte)(160)))));
            this.labelChartTip.Location = new System.Drawing.Point(0, 486);
            this.labelChartTip.Name = "labelChartTip";
            this.labelChartTip.Padding = new System.Windows.Forms.Padding(4, 2, 0, 0);
            this.labelChartTip.Size = new System.Drawing.Size(872, 22);
            this.labelChartTip.TabIndex = 2;
            this.labelChartTip.Text = "X 轴按采样进度 0~100% 归一，便于不同时长的曲线比形状；Y 轴为压力 MPa，鼠标移入可看逐点数值";
            // 
            // labelChartTitle
            // 
            this.labelChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelChartTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelChartTitle.Location = new System.Drawing.Point(0, 0);
            this.labelChartTitle.Name = "labelChartTitle";
            this.labelChartTitle.Size = new System.Drawing.Size(872, 30);
            this.labelChartTitle.TabIndex = 0;
            this.labelChartTitle.Text = "压力曲线（蓝色＝实时，橙色虚线＝历史对比）";
            this.labelChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelFooter.Controls.Add(this.labelHint);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(12, 580);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1176, 44);
            this.panelFooter.TabIndex = 2;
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
            this.labelHint.Text = "提示：接好 PLC 压力采样块后点「开始采集」；勾选自动跟随时，压紧循环开始会自动采、泄压后自动存。";
            this.labelHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.panelStats.Controls.Add(this.listHistory);
            this.panelStats.Controls.Add(this.panelHistoryButtons);
            this.panelStats.Controls.Add(this.labelHistoryTitle);
            this.panelStats.Controls.Add(this.panelMetrics);
            this.panelStats.Controls.Add(this.panelValue);
            this.panelStats.Controls.Add(this.labelStatsTitle);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelStats.Location = new System.Drawing.Point(888, 72);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.panelStats.Size = new System.Drawing.Size(304, 508);
            this.panelStats.TabIndex = 1;
            // 
            // listHistory
            // 
            this.listHistory.BackColor = System.Drawing.Color.White;
            this.listHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listHistory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listHistory.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listHistory.FormattingEnabled = true;
            this.listHistory.IntegralHeight = false;
            this.listHistory.ItemHeight = 34;
            this.listHistory.Location = new System.Drawing.Point(12, 330);
            this.listHistory.Name = "listHistory";
            this.listHistory.Size = new System.Drawing.Size(280, 126);
            this.listHistory.TabIndex = 4;
            this.listHistory.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listHistory_DrawItem);
            this.listHistory.SelectedIndexChanged += new System.EventHandler(this.listHistory_SelectedIndexChanged);
            // 
            // panelHistoryButtons
            // 
            this.panelHistoryButtons.BackColor = System.Drawing.Color.Transparent;
            this.panelHistoryButtons.Controls.Add(this.buttonDeleteHistory);
            this.panelHistoryButtons.Controls.Add(this.checkBoxOverlay);
            this.panelHistoryButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelHistoryButtons.Location = new System.Drawing.Point(12, 456);
            this.panelHistoryButtons.Name = "panelHistoryButtons";
            this.panelHistoryButtons.Size = new System.Drawing.Size(280, 42);
            this.panelHistoryButtons.TabIndex = 5;
            // 
            // buttonDeleteHistory
            // 
            this.buttonDeleteHistory.BackColor = System.Drawing.Color.White;
            this.buttonDeleteHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonDeleteHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteHistory.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonDeleteHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.buttonDeleteHistory.Location = new System.Drawing.Point(164, 8);
            this.buttonDeleteHistory.Name = "buttonDeleteHistory";
            this.buttonDeleteHistory.Size = new System.Drawing.Size(116, 28);
            this.buttonDeleteHistory.TabIndex = 1;
            this.buttonDeleteHistory.Text = "删除选中";
            this.buttonDeleteHistory.UseVisualStyleBackColor = false;
            this.buttonDeleteHistory.Click += new System.EventHandler(this.buttonDeleteHistory_Click);
            // 
            // checkBoxOverlay
            // 
            this.checkBoxOverlay.Checked = true;
            this.checkBoxOverlay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxOverlay.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBoxOverlay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.checkBoxOverlay.Location = new System.Drawing.Point(0, 11);
            this.checkBoxOverlay.Name = "checkBoxOverlay";
            this.checkBoxOverlay.Size = new System.Drawing.Size(140, 22);
            this.checkBoxOverlay.TabIndex = 0;
            this.checkBoxOverlay.Text = "叠加历史曲线";
            this.checkBoxOverlay.UseVisualStyleBackColor = true;
            this.checkBoxOverlay.CheckedChanged += new System.EventHandler(this.checkBoxOverlay_CheckedChanged);
            // 
            // labelHistoryTitle
            // 
            this.labelHistoryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelHistoryTitle.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelHistoryTitle.Location = new System.Drawing.Point(12, 304);
            this.labelHistoryTitle.Name = "labelHistoryTitle";
            this.labelHistoryTitle.Size = new System.Drawing.Size(280, 26);
            this.labelHistoryTitle.TabIndex = 3;
            this.labelHistoryTitle.Text = "历史曲线（选中即对比）";
            this.labelHistoryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelMetrics
            // 
            this.panelMetrics.BackColor = System.Drawing.Color.Transparent;
            this.panelMetrics.Controls.Add(this.labelOverValue);
            this.panelMetrics.Controls.Add(this.labelOverCaption);
            this.panelMetrics.Controls.Add(this.labelCountValue);
            this.panelMetrics.Controls.Add(this.labelCountCaption);
            this.panelMetrics.Controls.Add(this.labelMinValue);
            this.panelMetrics.Controls.Add(this.labelMinCaption);
            this.panelMetrics.Controls.Add(this.labelAvgValue);
            this.panelMetrics.Controls.Add(this.labelAvgCaption);
            this.panelMetrics.Controls.Add(this.labelMaxValue);
            this.panelMetrics.Controls.Add(this.labelMaxCaption);
            this.panelMetrics.Controls.Add(this.labelSetValue);
            this.panelMetrics.Controls.Add(this.labelSetCaption);
            this.panelMetrics.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMetrics.Location = new System.Drawing.Point(12, 132);
            this.panelMetrics.Name = "panelMetrics";
            this.panelMetrics.Size = new System.Drawing.Size(280, 172);
            this.panelMetrics.TabIndex = 2;
            // 
            // 统计行：6 行 × 28px，左边名称、右边数值
            // 
            this.labelSetCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelSetCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelSetCaption.Location = new System.Drawing.Point(0, 4);
            this.labelSetCaption.Name = "labelSetCaption";
            this.labelSetCaption.Size = new System.Drawing.Size(110, 24);
            this.labelSetCaption.TabIndex = 0;
            this.labelSetCaption.Text = "设定压力";
            this.labelSetCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            this.labelSetValue.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelSetValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelSetValue.Location = new System.Drawing.Point(108, 4);
            this.labelSetValue.Name = "labelSetValue";
            this.labelSetValue.Size = new System.Drawing.Size(170, 24);
            this.labelSetValue.TabIndex = 1;
            this.labelSetValue.Text = "—";
            this.labelSetValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.labelMaxCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelMaxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelMaxCaption.Location = new System.Drawing.Point(0, 32);
            this.labelMaxCaption.Name = "labelMaxCaption";
            this.labelMaxCaption.Size = new System.Drawing.Size(110, 24);
            this.labelMaxCaption.TabIndex = 2;
            this.labelMaxCaption.Text = "峰值压力";
            this.labelMaxCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            this.labelMaxValue.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelMaxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.labelMaxValue.Location = new System.Drawing.Point(108, 32);
            this.labelMaxValue.Name = "labelMaxValue";
            this.labelMaxValue.Size = new System.Drawing.Size(170, 24);
            this.labelMaxValue.TabIndex = 3;
            this.labelMaxValue.Text = "—";
            this.labelMaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.labelAvgCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelAvgCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelAvgCaption.Location = new System.Drawing.Point(0, 60);
            this.labelAvgCaption.Name = "labelAvgCaption";
            this.labelAvgCaption.Size = new System.Drawing.Size(110, 24);
            this.labelAvgCaption.TabIndex = 4;
            this.labelAvgCaption.Text = "平均压力";
            this.labelAvgCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            this.labelAvgValue.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelAvgValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelAvgValue.Location = new System.Drawing.Point(108, 60);
            this.labelAvgValue.Name = "labelAvgValue";
            this.labelAvgValue.Size = new System.Drawing.Size(170, 24);
            this.labelAvgValue.TabIndex = 5;
            this.labelAvgValue.Text = "—";
            this.labelAvgValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.labelMinCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelMinCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelMinCaption.Location = new System.Drawing.Point(0, 88);
            this.labelMinCaption.Name = "labelMinCaption";
            this.labelMinCaption.Size = new System.Drawing.Size(110, 24);
            this.labelMinCaption.TabIndex = 6;
            this.labelMinCaption.Text = "最低压力";
            this.labelMinCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            this.labelMinValue.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelMinValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelMinValue.Location = new System.Drawing.Point(108, 88);
            this.labelMinValue.Name = "labelMinValue";
            this.labelMinValue.Size = new System.Drawing.Size(170, 24);
            this.labelMinValue.TabIndex = 7;
            this.labelMinValue.Text = "—";
            this.labelMinValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.labelCountCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelCountCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelCountCaption.Location = new System.Drawing.Point(0, 116);
            this.labelCountCaption.Name = "labelCountCaption";
            this.labelCountCaption.Size = new System.Drawing.Size(110, 24);
            this.labelCountCaption.TabIndex = 8;
            this.labelCountCaption.Text = "采样点数";
            this.labelCountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            this.labelCountValue.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelCountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelCountValue.Location = new System.Drawing.Point(108, 116);
            this.labelCountValue.Name = "labelCountValue";
            this.labelCountValue.Size = new System.Drawing.Size(170, 24);
            this.labelCountValue.TabIndex = 9;
            this.labelCountValue.Text = "0";
            this.labelCountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.labelOverCaption.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOverCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this.labelOverCaption.Location = new System.Drawing.Point(0, 144);
            this.labelOverCaption.Name = "labelOverCaption";
            this.labelOverCaption.Size = new System.Drawing.Size(110, 24);
            this.labelOverCaption.TabIndex = 10;
            this.labelOverCaption.Text = "超限次数";
            this.labelOverCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            this.labelOverValue.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelOverValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.labelOverValue.Location = new System.Drawing.Point(108, 144);
            this.labelOverValue.Name = "labelOverValue";
            this.labelOverValue.Size = new System.Drawing.Size(170, 24);
            this.labelOverValue.TabIndex = 11;
            this.labelOverValue.Text = "0";
            this.labelOverValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelValue
            // 
            this.panelValue.BackColor = System.Drawing.Color.White;
            this.panelValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelValue.Controls.Add(this.labelPressureValue);
            this.panelValue.Controls.Add(this.labelPressureCaption);
            this.panelValue.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelValue.Location = new System.Drawing.Point(12, 36);
            this.panelValue.Name = "panelValue";
            this.panelValue.Size = new System.Drawing.Size(280, 96);
            this.panelValue.TabIndex = 1;
            // 
            // labelPressureValue
            // 
            this.labelPressureValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelPressureValue.Font = new System.Drawing.Font("微软雅黑", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPressureValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.labelPressureValue.Location = new System.Drawing.Point(0, 0);
            this.labelPressureValue.Name = "labelPressureValue";
            this.labelPressureValue.Size = new System.Drawing.Size(278, 76);
            this.labelPressureValue.TabIndex = 0;
            this.labelPressureValue.Text = "— MPa";
            this.labelPressureValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelPressureCaption
            // 
            this.labelPressureCaption.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelPressureCaption.Font = new System.Drawing.Font("微软雅黑", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPressureCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(154)))), ((int)(((byte)(160)))));
            this.labelPressureCaption.Location = new System.Drawing.Point(0, 76);
            this.labelPressureCaption.Name = "labelPressureCaption";
            this.labelPressureCaption.Size = new System.Drawing.Size(278, 18);
            this.labelPressureCaption.TabIndex = 1;
            this.labelPressureCaption.Text = "当前焊接压力 MPa";
            this.labelPressureCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatsTitle
            // 
            this.labelStatsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelStatsTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelStatsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.labelStatsTitle.Location = new System.Drawing.Point(12, 10);
            this.labelStatsTitle.Name = "labelStatsTitle";
            this.labelStatsTitle.Size = new System.Drawing.Size(280, 26);
            this.labelStatsTitle.TabIndex = 0;
            this.labelStatsTitle.Text = "实时统计";
            this.labelStatsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelToolbar
            // 
            this.panelToolbar.BackColor = System.Drawing.Color.White;
            this.panelToolbar.Controls.Add(this.labelPlcState);
            this.panelToolbar.Controls.Add(this.labelCaptureState);
            this.panelToolbar.Controls.Add(this.checkBoxAuto);
            this.panelToolbar.Controls.Add(this.buttonRefreshHistory);
            this.panelToolbar.Controls.Add(this.buttonClear);
            this.panelToolbar.Controls.Add(this.buttonStop);
            this.panelToolbar.Controls.Add(this.buttonStart);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(12, 12);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1176, 60);
            this.panelToolbar.TabIndex = 0;
            // 
            // buttonStart
            // 
            this.buttonStart.BackColor = System.Drawing.Color.White;
            this.buttonStart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStart.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.buttonStart.Location = new System.Drawing.Point(0, 13);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(104, 34);
            this.buttonStart.TabIndex = 0;
            this.buttonStart.Text = "开始采集";
            this.buttonStart.UseVisualStyleBackColor = false;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // buttonStop
            // 
            this.buttonStop.BackColor = System.Drawing.Color.White;
            this.buttonStop.Enabled = false;
            this.buttonStop.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStop.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(57)))), ((int)(((byte)(45)))));
            this.buttonStop.Location = new System.Drawing.Point(112, 13);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(112, 34);
            this.buttonStop.TabIndex = 1;
            this.buttonStop.Text = "停止并保存";
            this.buttonStop.UseVisualStyleBackColor = false;
            this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.BackColor = System.Drawing.Color.White;
            this.buttonClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonClear.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.buttonClear.Location = new System.Drawing.Point(232, 13);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(80, 34);
            this.buttonClear.TabIndex = 2;
            this.buttonClear.Text = "清空";
            this.buttonClear.UseVisualStyleBackColor = false;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonRefreshHistory
            // 
            this.buttonRefreshHistory.BackColor = System.Drawing.Color.White;
            this.buttonRefreshHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(220)))));
            this.buttonRefreshHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRefreshHistory.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonRefreshHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.buttonRefreshHistory.Location = new System.Drawing.Point(318, 13);
            this.buttonRefreshHistory.Name = "buttonRefreshHistory";
            this.buttonRefreshHistory.Size = new System.Drawing.Size(96, 34);
            this.buttonRefreshHistory.TabIndex = 3;
            this.buttonRefreshHistory.Text = "刷新历史";
            this.buttonRefreshHistory.UseVisualStyleBackColor = false;
            this.buttonRefreshHistory.Click += new System.EventHandler(this.buttonRefreshHistory_Click);
            // 
            // checkBoxAuto
            // 
            this.checkBoxAuto.Checked = true;
            this.checkBoxAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBoxAuto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.checkBoxAuto.Location = new System.Drawing.Point(428, 20);
            this.checkBoxAuto.Name = "checkBoxAuto";
            this.checkBoxAuto.Size = new System.Drawing.Size(170, 22);
            this.checkBoxAuto.TabIndex = 4;
            this.checkBoxAuto.Text = "自动跟随压紧循环";
            this.checkBoxAuto.UseVisualStyleBackColor = true;
            // 
            // labelCaptureState
            // 
            this.labelCaptureState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelCaptureState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelCaptureState.Location = new System.Drawing.Point(606, 13);
            this.labelCaptureState.Name = "labelCaptureState";
            this.labelCaptureState.Size = new System.Drawing.Size(230, 34);
            this.labelCaptureState.TabIndex = 5;
            this.labelCaptureState.Text = "● 未采集";
            this.labelCaptureState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPlcState
            // 
            this.labelPlcState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(163)))), ((int)(((byte)(171)))));
            this.labelPlcState.Location = new System.Drawing.Point(986, 13);
            this.labelPlcState.Name = "labelPlcState";
            this.labelPlcState.Size = new System.Drawing.Size(190, 34);
            this.labelPlcState.TabIndex = 6;
            this.labelPlcState.Text = "● PLC：未连接";
            this.labelPlcState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PressureCurveUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "PressureCurveUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelChart.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelStats.ResumeLayout(false);
            this.panelHistoryButtons.ResumeLayout(false);
            this.panelMetrics.ResumeLayout(false);
            this.panelValue.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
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

        /// <summary>顶部工具条：开始/停止/清空/刷新 + 自动跟随 + 状态</summary>
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonRefreshHistory;
        private System.Windows.Forms.CheckBox checkBoxAuto;
        private System.Windows.Forms.Label labelCaptureState;
        private System.Windows.Forms.Label labelPlcState;

        /// <summary>中间曲线区：标题 + 自绘画布 + 坐标说明</summary>
        private System.Windows.Forms.Panel panelChart;
        private System.Windows.Forms.Label labelChartTitle;
        private System.Windows.Forms.Panel panelCanvas;
        private System.Windows.Forms.Label labelChartTip;

        /// <summary>右侧统计与历史列表</summary>
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label labelStatsTitle;
        private System.Windows.Forms.Panel panelValue;
        private System.Windows.Forms.Label labelPressureValue;
        private System.Windows.Forms.Label labelPressureCaption;
        private System.Windows.Forms.Panel panelMetrics;
        private System.Windows.Forms.Label labelSetCaption;
        private System.Windows.Forms.Label labelSetValue;
        private System.Windows.Forms.Label labelMaxCaption;
        private System.Windows.Forms.Label labelMaxValue;
        private System.Windows.Forms.Label labelAvgCaption;
        private System.Windows.Forms.Label labelAvgValue;
        private System.Windows.Forms.Label labelMinCaption;
        private System.Windows.Forms.Label labelMinValue;
        private System.Windows.Forms.Label labelCountCaption;
        private System.Windows.Forms.Label labelCountValue;
        private System.Windows.Forms.Label labelOverCaption;
        private System.Windows.Forms.Label labelOverValue;
        private System.Windows.Forms.Label labelHistoryTitle;
        private System.Windows.Forms.ListBox listHistory;
        private System.Windows.Forms.Panel panelHistoryButtons;
        private System.Windows.Forms.CheckBox checkBoxOverlay;
        private System.Windows.Forms.Button buttonDeleteHistory;

        /// <summary>底部提示条：保存结果、对比结论</summary>
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label labelHint;
    }
}
