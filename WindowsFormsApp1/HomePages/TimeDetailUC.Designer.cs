namespace WindowsFormsApp1.HomePages
{
    partial class TimeDetailUC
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.gridSegments = new System.Windows.Forms.DataGridView();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.panelRatioBlock = new System.Windows.Forms.Panel();
            this.flowRatioLegend = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRunLegend = new System.Windows.Forms.Label();
            this.lblStandbyLegend = new System.Windows.Forms.Label();
            this.lblFaultLegend = new System.Windows.Forms.Label();
            this.panelRatioBar = new System.Windows.Forms.Panel();
            this.panelRunBar = new System.Windows.Forms.Panel();
            this.panelStandbyBar = new System.Windows.Forms.Panel();
            this.panelFaultBar = new System.Windows.Forms.Panel();
            this.panelKpi = new System.Windows.Forms.Panel();
            this.tableKpi = new System.Windows.Forms.TableLayoutPanel();
            this.panelKpi1 = new System.Windows.Forms.Panel();
            this.lblKpiValue1 = new System.Windows.Forms.Label();
            this.lblKpiCaption1 = new System.Windows.Forms.Label();
            this.panelKpi2 = new System.Windows.Forms.Panel();
            this.lblKpiValue2 = new System.Windows.Forms.Label();
            this.lblKpiCaption2 = new System.Windows.Forms.Label();
            this.panelKpi3 = new System.Windows.Forms.Panel();
            this.lblKpiValue3 = new System.Windows.Forms.Label();
            this.lblKpiCaption3 = new System.Windows.Forms.Label();
            this.panelKpi4 = new System.Windows.Forms.Panel();
            this.lblKpiValue4 = new System.Windows.Forms.Label();
            this.lblKpiCaption4 = new System.Windows.Forms.Label();
            this.panelKpi5 = new System.Windows.Forms.Panel();
            this.lblKpiValue5 = new System.Windows.Forms.Label();
            this.lblKpiCaption5 = new System.Windows.Forms.Label();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnYesterday = new System.Windows.Forms.Button();
            this.btnWeek = new System.Windows.Forms.Button();
            this.lblShift = new System.Windows.Forms.Label();
            this.cboShift = new System.Windows.Forms.ComboBox();
            this.lblKind = new System.Windows.Forms.Label();
            this.cboKind = new System.Windows.Forms.ComboBox();
            this.lblGap = new System.Windows.Forms.Label();
            this.numGap = new System.Windows.Forms.NumericUpDown();
            this.lblGapUnit = new System.Windows.Forms.Label();
            this.lblDataState = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSegments)).BeginInit();
            this.panelRatioBlock.SuspendLayout();
            this.flowRatioLegend.SuspendLayout();
            this.panelRatioBar.SuspendLayout();
            this.panelKpi.SuspendLayout();
            this.tableKpi.SuspendLayout();
            this.panelKpi1.SuspendLayout();
            this.panelKpi2.SuspendLayout();
            this.panelKpi3.SuspendLayout();
            this.panelKpi4.SuspendLayout();
            this.panelKpi5.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGap)).BeginInit();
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
            this.labelTitle.Text = "时间明细";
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
            this.labelDescription.Text = "设备运行、待机、故障停机的时段清单与时长统计：按班次计划时间核算开动率，逐段可追溯";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.gridSegments);
            this.panelContent.Controls.Add(this.lblGridTitle);
            this.panelContent.Controls.Add(this.panelRatioBlock);
            this.panelContent.Controls.Add(this.panelKpi);
            this.panelContent.Controls.Add(this.flowToolbar);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // flowToolbar
            // 
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.White;
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.btnToday);
            this.flowToolbar.Controls.Add(this.btnYesterday);
            this.flowToolbar.Controls.Add(this.btnWeek);
            this.flowToolbar.Controls.Add(this.lblShift);
            this.flowToolbar.Controls.Add(this.cboShift);
            this.flowToolbar.Controls.Add(this.lblKind);
            this.flowToolbar.Controls.Add(this.cboKind);
            this.flowToolbar.Controls.Add(this.lblGap);
            this.flowToolbar.Controls.Add(this.numGap);
            this.flowToolbar.Controls.Add(this.lblGapUnit);
            this.flowToolbar.Controls.Add(this.lblDataState);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowToolbar.Location = new System.Drawing.Point(12, 12);
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flowToolbar.Size = new System.Drawing.Size(1176, 46);
            this.flowToolbar.TabIndex = 0;
            this.flowToolbar.WrapContents = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(0, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(80, 30);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.AutoSize = true;
            this.btnExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(88, 4);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnExport.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(88, 30);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "导出CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblFrom.Location = new System.Drawing.Point(188, 9);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(32, 17);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "起始";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(224, 8);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(108, 25);
            this.dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblTo.Location = new System.Drawing.Point(342, 9);
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(32, 17);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "结束";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(378, 8);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(108, 25);
            this.dtpTo.TabIndex = 5;
            // 
            // btnToday
            // 
            this.btnToday.AutoSize = true;
            this.btnToday.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnToday.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnToday.Location = new System.Drawing.Point(496, 4);
            this.btnToday.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnToday.MinimumSize = new System.Drawing.Size(56, 30);
            this.btnToday.Name = "btnToday";
            this.btnToday.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnToday.Size = new System.Drawing.Size(56, 30);
            this.btnToday.TabIndex = 6;
            this.btnToday.Text = "今天";
            this.btnToday.UseVisualStyleBackColor = true;
            // 
            // btnYesterday
            // 
            this.btnYesterday.AutoSize = true;
            this.btnYesterday.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnYesterday.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnYesterday.Location = new System.Drawing.Point(558, 4);
            this.btnYesterday.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnYesterday.MinimumSize = new System.Drawing.Size(56, 30);
            this.btnYesterday.Name = "btnYesterday";
            this.btnYesterday.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnYesterday.Size = new System.Drawing.Size(56, 30);
            this.btnYesterday.TabIndex = 7;
            this.btnYesterday.Text = "昨天";
            this.btnYesterday.UseVisualStyleBackColor = true;
            // 
            // btnWeek
            // 
            this.btnWeek.AutoSize = true;
            this.btnWeek.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnWeek.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnWeek.Location = new System.Drawing.Point(620, 4);
            this.btnWeek.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnWeek.MinimumSize = new System.Drawing.Size(64, 30);
            this.btnWeek.Name = "btnWeek";
            this.btnWeek.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnWeek.Size = new System.Drawing.Size(64, 30);
            this.btnWeek.TabIndex = 8;
            this.btnWeek.Text = "近7天";
            this.btnWeek.UseVisualStyleBackColor = true;
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblShift.Location = new System.Drawing.Point(696, 9);
            this.lblShift.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(32, 17);
            this.lblShift.TabIndex = 9;
            this.lblShift.Text = "班次";
            // 
            // cboShift
            // 
            this.cboShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShift.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboShift.FormattingEnabled = true;
            this.cboShift.Items.AddRange(new object[] {
            "全部班次"});
            this.cboShift.Location = new System.Drawing.Point(732, 8);
            this.cboShift.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.cboShift.Name = "cboShift";
            this.cboShift.Size = new System.Drawing.Size(116, 25);
            this.cboShift.TabIndex = 10;
            // 
            // lblKind
            // 
            this.lblKind.AutoSize = true;
            this.lblKind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblKind.Location = new System.Drawing.Point(860, 9);
            this.lblKind.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblKind.Name = "lblKind";
            this.lblKind.Size = new System.Drawing.Size(32, 17);
            this.lblKind.TabIndex = 11;
            this.lblKind.Text = "状态";
            // 
            // cboKind
            // 
            this.cboKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKind.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboKind.FormattingEnabled = true;
            this.cboKind.Items.AddRange(new object[] {
            "全部状态",
            "运行",
            "待机",
            "故障停机"});
            this.cboKind.Location = new System.Drawing.Point(896, 8);
            this.cboKind.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.cboKind.Name = "cboKind";
            this.cboKind.Size = new System.Drawing.Size(104, 25);
            this.cboKind.TabIndex = 12;
            // 
            // lblGap
            // 
            this.lblGap.AutoSize = true;
            this.lblGap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblGap.Location = new System.Drawing.Point(1012, 9);
            this.lblGap.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblGap.Name = "lblGap";
            this.lblGap.Size = new System.Drawing.Size(56, 17);
            this.lblGap.TabIndex = 13;
            this.lblGap.Text = "合并间隔";
            // 
            // numGap
            // 
            this.numGap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numGap.Location = new System.Drawing.Point(1072, 8);
            this.numGap.Margin = new System.Windows.Forms.Padding(0, 4, 4, 0);
            this.numGap.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numGap.Name = "numGap";
            this.numGap.Size = new System.Drawing.Size(60, 23);
            this.numGap.TabIndex = 14;
            this.numGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numGap.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // lblGapUnit
            // 
            this.lblGapUnit.AutoSize = true;
            this.lblGapUnit.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGapUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblGapUnit.Location = new System.Drawing.Point(1136, 9);
            this.lblGapUnit.Margin = new System.Windows.Forms.Padding(0, 5, 12, 0);
            this.lblGapUnit.Name = "lblGapUnit";
            this.lblGapUnit.Size = new System.Drawing.Size(30, 17);
            this.lblGapUnit.TabIndex = 15;
            this.lblGapUnit.Text = "秒";
            // 
            // lblDataState
            // 
            this.lblDataState.AutoSize = true;
            this.lblDataState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDataState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblDataState.Location = new System.Drawing.Point(3, 33);
            this.lblDataState.Margin = new System.Windows.Forms.Padding(3, 4, 0, 0);
            this.lblDataState.Name = "lblDataState";
            this.lblDataState.Size = new System.Drawing.Size(70, 17);
            this.lblDataState.TabIndex = 16;
            this.lblDataState.Text = "尚未统计";
            // 
            // panelKpi
            // 
            this.panelKpi.BackColor = System.Drawing.Color.White;
            this.panelKpi.Controls.Add(this.tableKpi);
            this.panelKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKpi.Location = new System.Drawing.Point(12, 104);
            this.panelKpi.Name = "panelKpi";
            this.panelKpi.Size = new System.Drawing.Size(1176, 92);
            this.panelKpi.TabIndex = 1;
            // 
            // tableKpi
            // 
            this.tableKpi.ColumnCount = 5;
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableKpi.Controls.Add(this.panelKpi1, 0, 0);
            this.tableKpi.Controls.Add(this.panelKpi2, 1, 0);
            this.tableKpi.Controls.Add(this.panelKpi3, 2, 0);
            this.tableKpi.Controls.Add(this.panelKpi4, 3, 0);
            this.tableKpi.Controls.Add(this.panelKpi5, 4, 0);
            this.tableKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableKpi.Location = new System.Drawing.Point(0, 0);
            this.tableKpi.Name = "tableKpi";
            this.tableKpi.RowCount = 1;
            this.tableKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableKpi.Size = new System.Drawing.Size(1176, 92);
            this.tableKpi.TabIndex = 0;
            // 
            // panelKpi1
            // 
            this.panelKpi1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelKpi1.Controls.Add(this.lblKpiValue1);
            this.panelKpi1.Controls.Add(this.lblKpiCaption1);
            this.panelKpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi1.Location = new System.Drawing.Point(0, 0);
            this.panelKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelKpi1.Name = "panelKpi1";
            this.panelKpi1.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelKpi1.Size = new System.Drawing.Size(227, 92);
            this.panelKpi1.TabIndex = 0;
            // 
            // lblKpiCaption1
            // 
            this.lblKpiCaption1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiCaption1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblKpiCaption1.Location = new System.Drawing.Point(12, 8);
            this.lblKpiCaption1.Name = "lblKpiCaption1";
            this.lblKpiCaption1.Size = new System.Drawing.Size(203, 20);
            this.lblKpiCaption1.TabIndex = 0;
            this.lblKpiCaption1.Text = "计划时间（班次）";
            this.lblKpiCaption1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue1
            // 
            this.lblKpiValue1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue1.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblKpiValue1.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue1.Name = "lblKpiValue1";
            this.lblKpiValue1.Size = new System.Drawing.Size(203, 56);
            this.lblKpiValue1.TabIndex = 1;
            this.lblKpiValue1.Text = "-";
            this.lblKpiValue1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi2
            // 
            this.panelKpi2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelKpi2.Controls.Add(this.lblKpiValue2);
            this.panelKpi2.Controls.Add(this.lblKpiCaption2);
            this.panelKpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi2.Location = new System.Drawing.Point(235, 0);
            this.panelKpi2.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelKpi2.Name = "panelKpi2";
            this.panelKpi2.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelKpi2.Size = new System.Drawing.Size(227, 92);
            this.panelKpi2.TabIndex = 1;
            // 
            // lblKpiCaption2
            // 
            this.lblKpiCaption2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiCaption2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblKpiCaption2.Location = new System.Drawing.Point(12, 8);
            this.lblKpiCaption2.Name = "lblKpiCaption2";
            this.lblKpiCaption2.Size = new System.Drawing.Size(203, 20);
            this.lblKpiCaption2.TabIndex = 0;
            this.lblKpiCaption2.Text = "运行时长";
            this.lblKpiCaption2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue2
            // 
            this.lblKpiValue2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue2.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblKpiValue2.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue2.Name = "lblKpiValue2";
            this.lblKpiValue2.Size = new System.Drawing.Size(203, 56);
            this.lblKpiValue2.TabIndex = 1;
            this.lblKpiValue2.Text = "-";
            this.lblKpiValue2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi3
            // 
            this.panelKpi3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelKpi3.Controls.Add(this.lblKpiValue3);
            this.panelKpi3.Controls.Add(this.lblKpiCaption3);
            this.panelKpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi3.Location = new System.Drawing.Point(470, 0);
            this.panelKpi3.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelKpi3.Name = "panelKpi3";
            this.panelKpi3.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelKpi3.Size = new System.Drawing.Size(227, 92);
            this.panelKpi3.TabIndex = 2;
            // 
            // lblKpiCaption3
            // 
            this.lblKpiCaption3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiCaption3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblKpiCaption3.Location = new System.Drawing.Point(12, 8);
            this.lblKpiCaption3.Name = "lblKpiCaption3";
            this.lblKpiCaption3.Size = new System.Drawing.Size(203, 20);
            this.lblKpiCaption3.TabIndex = 0;
            this.lblKpiCaption3.Text = "待机时长";
            this.lblKpiCaption3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue3
            // 
            this.lblKpiValue3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue3.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(138)))), ((int)(((byte)(0)))));
            this.lblKpiValue3.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue3.Name = "lblKpiValue3";
            this.lblKpiValue3.Size = new System.Drawing.Size(203, 56);
            this.lblKpiValue3.TabIndex = 1;
            this.lblKpiValue3.Text = "-";
            this.lblKpiValue3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi4
            // 
            this.panelKpi4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelKpi4.Controls.Add(this.lblKpiValue4);
            this.panelKpi4.Controls.Add(this.lblKpiCaption4);
            this.panelKpi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi4.Location = new System.Drawing.Point(705, 0);
            this.panelKpi4.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelKpi4.Name = "panelKpi4";
            this.panelKpi4.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelKpi4.Size = new System.Drawing.Size(227, 92);
            this.panelKpi4.TabIndex = 3;
            // 
            // lblKpiCaption4
            // 
            this.lblKpiCaption4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiCaption4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblKpiCaption4.Location = new System.Drawing.Point(12, 8);
            this.lblKpiCaption4.Name = "lblKpiCaption4";
            this.lblKpiCaption4.Size = new System.Drawing.Size(203, 20);
            this.lblKpiCaption4.TabIndex = 0;
            this.lblKpiCaption4.Text = "故障停机";
            this.lblKpiCaption4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue4
            // 
            this.lblKpiValue4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue4.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblKpiValue4.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue4.Name = "lblKpiValue4";
            this.lblKpiValue4.Size = new System.Drawing.Size(203, 56);
            this.lblKpiValue4.TabIndex = 1;
            this.lblKpiValue4.Text = "-";
            this.lblKpiValue4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi5
            // 
            this.panelKpi5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelKpi5.Controls.Add(this.lblKpiValue5);
            this.panelKpi5.Controls.Add(this.lblKpiCaption5);
            this.panelKpi5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpi5.Location = new System.Drawing.Point(940, 0);
            this.panelKpi5.Margin = new System.Windows.Forms.Padding(0);
            this.panelKpi5.Name = "panelKpi5";
            this.panelKpi5.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelKpi5.Size = new System.Drawing.Size(236, 92);
            this.panelKpi5.TabIndex = 4;
            // 
            // lblKpiCaption5
            // 
            this.lblKpiCaption5.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiCaption5.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiCaption5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblKpiCaption5.Location = new System.Drawing.Point(12, 8);
            this.lblKpiCaption5.Name = "lblKpiCaption5";
            this.lblKpiCaption5.Size = new System.Drawing.Size(212, 20);
            this.lblKpiCaption5.TabIndex = 0;
            this.lblKpiCaption5.Text = "时间开动率";
            this.lblKpiCaption5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue5
            // 
            this.lblKpiValue5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue5.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.lblKpiValue5.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue5.Name = "lblKpiValue5";
            this.lblKpiValue5.Size = new System.Drawing.Size(212, 56);
            this.lblKpiValue5.TabIndex = 1;
            this.lblKpiValue5.Text = "-";
            this.lblKpiValue5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRatioBlock
            // 
            this.panelRatioBlock.BackColor = System.Drawing.Color.White;
            this.panelRatioBlock.Controls.Add(this.flowRatioLegend);
            this.panelRatioBlock.Controls.Add(this.panelRatioBar);
            this.panelRatioBlock.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRatioBlock.Location = new System.Drawing.Point(12, 196);
            this.panelRatioBlock.Name = "panelRatioBlock";
            this.panelRatioBlock.Size = new System.Drawing.Size(1176, 58);
            this.panelRatioBlock.TabIndex = 2;
            // 
            // panelRatioBar
            // 
            this.panelRatioBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.panelRatioBar.Controls.Add(this.panelFaultBar);
            this.panelRatioBar.Controls.Add(this.panelStandbyBar);
            this.panelRatioBar.Controls.Add(this.panelRunBar);
            this.panelRatioBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRatioBar.Location = new System.Drawing.Point(0, 0);
            this.panelRatioBar.Name = "panelRatioBar";
            this.panelRatioBar.Size = new System.Drawing.Size(1176, 22);
            this.panelRatioBar.TabIndex = 0;
            // 
            // panelRunBar
            // 
            this.panelRunBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.panelRunBar.Location = new System.Drawing.Point(0, 0);
            this.panelRunBar.Name = "panelRunBar";
            this.panelRunBar.Size = new System.Drawing.Size(300, 22);
            this.panelRunBar.TabIndex = 0;
            // 
            // panelStandbyBar
            // 
            this.panelStandbyBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(138)))), ((int)(((byte)(0)))));
            this.panelStandbyBar.Location = new System.Drawing.Point(300, 0);
            this.panelStandbyBar.Name = "panelStandbyBar";
            this.panelStandbyBar.Size = new System.Drawing.Size(300, 22);
            this.panelStandbyBar.TabIndex = 1;
            // 
            // panelFaultBar
            // 
            this.panelFaultBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panelFaultBar.Location = new System.Drawing.Point(600, 0);
            this.panelFaultBar.Name = "panelFaultBar";
            this.panelFaultBar.Size = new System.Drawing.Size(300, 22);
            this.panelFaultBar.TabIndex = 2;
            // 
            // flowRatioLegend
            // 
            this.flowRatioLegend.Controls.Add(this.lblRunLegend);
            this.flowRatioLegend.Controls.Add(this.lblStandbyLegend);
            this.flowRatioLegend.Controls.Add(this.lblFaultLegend);
            this.flowRatioLegend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRatioLegend.Location = new System.Drawing.Point(0, 22);
            this.flowRatioLegend.Name = "flowRatioLegend";
            this.flowRatioLegend.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowRatioLegend.Size = new System.Drawing.Size(1176, 36);
            this.flowRatioLegend.TabIndex = 1;
            this.flowRatioLegend.WrapContents = false;
            // 
            // lblRunLegend
            // 
            this.lblRunLegend.AutoSize = true;
            this.lblRunLegend.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRunLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblRunLegend.Location = new System.Drawing.Point(0, 4);
            this.lblRunLegend.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.lblRunLegend.Name = "lblRunLegend";
            this.lblRunLegend.Size = new System.Drawing.Size(160, 17);
            this.lblRunLegend.TabIndex = 0;
            this.lblRunLegend.Text = "■ 运行 —";
            // 
            // lblStandbyLegend
            // 
            this.lblStandbyLegend.AutoSize = true;
            this.lblStandbyLegend.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStandbyLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(138)))), ((int)(((byte)(0)))));
            this.lblStandbyLegend.Location = new System.Drawing.Point(184, 4);
            this.lblStandbyLegend.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.lblStandbyLegend.Name = "lblStandbyLegend";
            this.lblStandbyLegend.Size = new System.Drawing.Size(160, 17);
            this.lblStandbyLegend.TabIndex = 1;
            this.lblStandbyLegend.Text = "■ 待机 —";
            // 
            // lblFaultLegend
            // 
            this.lblFaultLegend.AutoSize = true;
            this.lblFaultLegend.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFaultLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFaultLegend.Location = new System.Drawing.Point(368, 4);
            this.lblFaultLegend.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.lblFaultLegend.Name = "lblFaultLegend";
            this.lblFaultLegend.Size = new System.Drawing.Size(160, 17);
            this.lblFaultLegend.TabIndex = 2;
            this.lblFaultLegend.Text = "■ 故障停机 —";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblGridTitle.Location = new System.Drawing.Point(12, 254);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(1176, 24);
            this.lblGridTitle.TabIndex = 3;
            this.lblGridTitle.Text = "时段清单（双击某段看明细）";
            this.lblGridTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gridSegments
            // 
            this.gridSegments.AllowUserToAddRows = false;
            this.gridSegments.AllowUserToDeleteRows = false;
            this.gridSegments.AllowUserToResizeRows = false;
            this.gridSegments.BackgroundColor = System.Drawing.Color.White;
            this.gridSegments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridSegments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridSegments.ColumnHeadersHeight = 32;
            this.gridSegments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridSegments.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridSegments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSegments.EnableHeadersVisualStyles = false;
            this.gridSegments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridSegments.Location = new System.Drawing.Point(12, 278);
            this.gridSegments.MultiSelect = false;
            this.gridSegments.Name = "gridSegments";
            this.gridSegments.ReadOnly = true;
            this.gridSegments.RowHeadersVisible = false;
            this.gridSegments.RowTemplate.Height = 28;
            this.gridSegments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSegments.Size = new System.Drawing.Size(1176, 316);
            this.gridSegments.TabIndex = 4;
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.White;
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblHint);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(12, 594);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.panelStatus.Size = new System.Drawing.Size(1176, 30);
            this.panelStatus.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblStatus.Location = new System.Drawing.Point(4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(848, 30);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblHint.Location = new System.Drawing.Point(852, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(320, 30);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "0 段 / 计划 0:00:00";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TimeDetailUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "TimeDetailUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSegments)).EndInit();
            this.panelRatioBlock.ResumeLayout(false);
            this.flowRatioLegend.ResumeLayout(false);
            this.flowRatioLegend.PerformLayout();
            this.panelRatioBar.ResumeLayout(false);
            this.panelKpi.ResumeLayout(false);
            this.tableKpi.ResumeLayout(false);
            this.panelKpi1.ResumeLayout(false);
            this.panelKpi2.ResumeLayout(false);
            this.panelKpi3.ResumeLayout(false);
            this.panelKpi4.ResumeLayout(false);
            this.panelKpi5.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGap)).EndInit();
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
        /// <summary>内容区（Dock=Fill）</summary>
        private System.Windows.Forms.Panel panelContent;
        /// <summary>工具栏：刷新 / 导出 / 日期范围 / 快捷区间 / 班次 / 状态 / 合并间隔</summary>
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnYesterday;
        private System.Windows.Forms.Button btnWeek;
        private System.Windows.Forms.Label lblShift;
        private System.Windows.Forms.ComboBox cboShift;
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.ComboBox cboKind;
        private System.Windows.Forms.Label lblGap;
        private System.Windows.Forms.NumericUpDown numGap;
        private System.Windows.Forms.Label lblGapUnit;
        /// <summary>数据来源提示（读取的库 / 记录条数）</summary>
        private System.Windows.Forms.Label lblDataState;
        /// <summary>指标卡片区：计划 / 运行 / 待机 / 故障 / 开动率</summary>
        private System.Windows.Forms.Panel panelKpi;
        private System.Windows.Forms.TableLayoutPanel tableKpi;
        private System.Windows.Forms.Panel panelKpi1;
        private System.Windows.Forms.Label lblKpiCaption1;
        private System.Windows.Forms.Label lblKpiValue1;
        private System.Windows.Forms.Panel panelKpi2;
        private System.Windows.Forms.Label lblKpiCaption2;
        private System.Windows.Forms.Label lblKpiValue2;
        private System.Windows.Forms.Panel panelKpi3;
        private System.Windows.Forms.Label lblKpiCaption3;
        private System.Windows.Forms.Label lblKpiValue3;
        private System.Windows.Forms.Panel panelKpi4;
        private System.Windows.Forms.Label lblKpiCaption4;
        private System.Windows.Forms.Label lblKpiValue4;
        private System.Windows.Forms.Panel panelKpi5;
        private System.Windows.Forms.Label lblKpiCaption5;
        private System.Windows.Forms.Label lblKpiValue5;
        /// <summary>占比条：运行 / 待机 / 故障 三段按比例铺开</summary>
        private System.Windows.Forms.Panel panelRatioBlock;
        private System.Windows.Forms.Panel panelRatioBar;
        private System.Windows.Forms.Panel panelRunBar;
        private System.Windows.Forms.Panel panelStandbyBar;
        private System.Windows.Forms.Panel panelFaultBar;
        private System.Windows.Forms.FlowLayoutPanel flowRatioLegend;
        private System.Windows.Forms.Label lblRunLegend;
        private System.Windows.Forms.Label lblStandbyLegend;
        private System.Windows.Forms.Label lblFaultLegend;
        /// <summary>清单标题</summary>
        private System.Windows.Forms.Label lblGridTitle;
        /// <summary>时段清单表</summary>
        private System.Windows.Forms.DataGridView gridSegments;
        /// <summary>底部状态栏</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
