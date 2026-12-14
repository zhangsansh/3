namespace WindowsFormsApp1.DataPages
{
    partial class HistoricalStatisticsUC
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
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelDaily = new System.Windows.Forms.Panel();
            this.gridDaily = new System.Windows.Forms.DataGridView();
            this.lblDailyTitle = new System.Windows.Forms.Label();
            this.panelHourly = new System.Windows.Forms.Panel();
            this.gridHourly = new System.Windows.Forms.DataGridView();
            this.lblHourlyTitle = new System.Windows.Forms.Label();
            this.tableCharts = new System.Windows.Forms.TableLayoutPanel();
            this.panelChartOutput = new System.Windows.Forms.Panel();
            this.canvasOutput = new System.Windows.Forms.Panel();
            this.lblChartOutputTitle = new System.Windows.Forms.Label();
            this.panelChartRate = new System.Windows.Forms.Panel();
            this.canvasRate = new System.Windows.Forms.Panel();
            this.lblChartRateTitle = new System.Windows.Forms.Label();
            this.panelChartShift = new System.Windows.Forms.Panel();
            this.canvasShift = new System.Windows.Forms.Panel();
            this.lblChartShiftTitle = new System.Windows.Forms.Label();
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
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRange = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblDevice = new System.Windows.Forms.Label();
            this.cboDevice = new System.Windows.Forms.ComboBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDemo = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.panelDaily.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDaily)).BeginInit();
            this.panelHourly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHourly)).BeginInit();
            this.tableCharts.SuspendLayout();
            this.panelChartOutput.SuspendLayout();
            this.panelChartRate.SuspendLayout();
            this.panelChartShift.SuspendLayout();
            this.tableKpi.SuspendLayout();
            this.panelKpi1.SuspendLayout();
            this.panelKpi2.SuspendLayout();
            this.panelKpi3.SuspendLayout();
            this.panelKpi4.SuspendLayout();
            this.panelKpi5.SuspendLayout();
            this.flowFilter.SuspendLayout();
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
            this.labelTitle.Text = "历史统计";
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
            this.labelDescription.Text = "跨日期区间汇总对比：产量、良率、OEE，按日趋势 + 单日逐小时明细，白班 / 夜班分色";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelBottom);
            this.panelContent.Controls.Add(this.tableCharts);
            this.panelContent.Controls.Add(this.tableKpi);
            this.panelContent.Controls.Add(this.flowFilter);
            this.panelContent.Controls.Add(this.panelStatus);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 64);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(1200, 636);
            this.panelContent.TabIndex = 1;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.White;
            this.panelBottom.Controls.Add(this.panelDaily);
            this.panelBottom.Controls.Add(this.panelHourly);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBottom.Location = new System.Drawing.Point(12, 352);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1176, 244);
            this.panelBottom.TabIndex = 4;
            // 
            // panelDaily
            // 
            this.panelDaily.BackColor = System.Drawing.Color.White;
            this.panelDaily.Controls.Add(this.gridDaily);
            this.panelDaily.Controls.Add(this.lblDailyTitle);
            this.panelDaily.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDaily.Location = new System.Drawing.Point(0, 0);
            this.panelDaily.Name = "panelDaily";
            this.panelDaily.Size = new System.Drawing.Size(786, 244);
            this.panelDaily.TabIndex = 0;
            // 
            // gridDaily
            // 
            this.gridDaily.AllowUserToAddRows = false;
            this.gridDaily.AllowUserToDeleteRows = false;
            this.gridDaily.AllowUserToResizeRows = false;
            this.gridDaily.BackgroundColor = System.Drawing.Color.White;
            this.gridDaily.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridDaily.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridDaily.ColumnHeadersHeight = 32;
            this.gridDaily.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridDaily.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridDaily.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDaily.EnableHeadersVisualStyles = false;
            this.gridDaily.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridDaily.Location = new System.Drawing.Point(0, 24);
            this.gridDaily.MultiSelect = false;
            this.gridDaily.Name = "gridDaily";
            this.gridDaily.ReadOnly = true;
            this.gridDaily.RowHeadersVisible = false;
            this.gridDaily.RowTemplate.Height = 26;
            this.gridDaily.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDaily.Size = new System.Drawing.Size(786, 220);
            this.gridDaily.TabIndex = 0;
            // 
            // lblDailyTitle
            // 
            this.lblDailyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDailyTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDailyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblDailyTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDailyTitle.Name = "lblDailyTitle";
            this.lblDailyTitle.Size = new System.Drawing.Size(786, 24);
            this.lblDailyTitle.TabIndex = 1;
            this.lblDailyTitle.Text = "按日汇总（选中一行查看该日逐小时明细）";
            this.lblDailyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelHourly
            // 
            this.panelHourly.BackColor = System.Drawing.Color.White;
            this.panelHourly.Controls.Add(this.gridHourly);
            this.panelHourly.Controls.Add(this.lblHourlyTitle);
            this.panelHourly.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelHourly.Location = new System.Drawing.Point(796, 0);
            this.panelHourly.Name = "panelHourly";
            this.panelHourly.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panelHourly.Size = new System.Drawing.Size(380, 244);
            this.panelHourly.TabIndex = 1;
            // 
            // gridHourly
            // 
            this.gridHourly.AllowUserToAddRows = false;
            this.gridHourly.AllowUserToDeleteRows = false;
            this.gridHourly.AllowUserToResizeRows = false;
            this.gridHourly.BackgroundColor = System.Drawing.Color.White;
            this.gridHourly.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridHourly.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridHourly.ColumnHeadersHeight = 32;
            this.gridHourly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridHourly.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridHourly.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHourly.EnableHeadersVisualStyles = false;
            this.gridHourly.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridHourly.Location = new System.Drawing.Point(10, 24);
            this.gridHourly.MultiSelect = false;
            this.gridHourly.Name = "gridHourly";
            this.gridHourly.ReadOnly = true;
            this.gridHourly.RowHeadersVisible = false;
            this.gridHourly.RowTemplate.Height = 28;
            this.gridHourly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHourly.Size = new System.Drawing.Size(370, 220);
            this.gridHourly.TabIndex = 0;
            // 
            // lblHourlyTitle
            // 
            this.lblHourlyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHourlyTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHourlyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblHourlyTitle.Location = new System.Drawing.Point(10, 0);
            this.lblHourlyTitle.Name = "lblHourlyTitle";
            this.lblHourlyTitle.Size = new System.Drawing.Size(370, 24);
            this.lblHourlyTitle.TabIndex = 1;
            this.lblHourlyTitle.Text = "小时明细";
            this.lblHourlyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableCharts
            // 
            this.tableCharts.ColumnCount = 3;
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableCharts.Controls.Add(this.panelChartOutput, 0, 0);
            this.tableCharts.Controls.Add(this.panelChartRate, 1, 0);
            this.tableCharts.Controls.Add(this.panelChartShift, 2, 0);
            this.tableCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableCharts.Location = new System.Drawing.Point(12, 140);
            this.tableCharts.Name = "tableCharts";
            this.tableCharts.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableCharts.RowCount = 1;
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCharts.Size = new System.Drawing.Size(1176, 212);
            this.tableCharts.TabIndex = 2;
            // 
            // panelChartOutput
            // 
            this.panelChartOutput.BackColor = System.Drawing.Color.White;
            this.panelChartOutput.Controls.Add(this.canvasOutput);
            this.panelChartOutput.Controls.Add(this.lblChartOutputTitle);
            this.panelChartOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartOutput.Location = new System.Drawing.Point(0, 4);
            this.panelChartOutput.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelChartOutput.Name = "panelChartOutput";
            this.panelChartOutput.Size = new System.Drawing.Size(483, 206);
            this.panelChartOutput.TabIndex = 0;
            // 
            // canvasOutput
            // 
            this.canvasOutput.BackColor = System.Drawing.Color.White;
            this.canvasOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasOutput.Location = new System.Drawing.Point(0, 24);
            this.canvasOutput.Name = "canvasOutput";
            this.canvasOutput.Size = new System.Drawing.Size(483, 182);
            this.canvasOutput.TabIndex = 1;
            // 
            // lblChartOutputTitle
            // 
            this.lblChartOutputTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartOutputTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartOutputTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartOutputTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartOutputTitle.Name = "lblChartOutputTitle";
            this.lblChartOutputTitle.Size = new System.Drawing.Size(483, 24);
            this.lblChartOutputTitle.TabIndex = 0;
            this.lblChartOutputTitle.Text = "每日产量（堆叠柱状图，白班 + 夜班，件）";
            this.lblChartOutputTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelChartRate
            // 
            this.panelChartRate.BackColor = System.Drawing.Color.White;
            this.panelChartRate.Controls.Add(this.canvasRate);
            this.panelChartRate.Controls.Add(this.lblChartRateTitle);
            this.panelChartRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartRate.Location = new System.Drawing.Point(493, 4);
            this.panelChartRate.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelChartRate.Name = "panelChartRate";
            this.panelChartRate.Size = new System.Drawing.Size(437, 206);
            this.panelChartRate.TabIndex = 1;
            // 
            // canvasRate
            // 
            this.canvasRate.BackColor = System.Drawing.Color.White;
            this.canvasRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasRate.Location = new System.Drawing.Point(0, 24);
            this.canvasRate.Name = "canvasRate";
            this.canvasRate.Size = new System.Drawing.Size(437, 182);
            this.canvasRate.TabIndex = 1;
            // 
            // lblChartRateTitle
            // 
            this.lblChartRateTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartRateTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartRateTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartRateTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartRateTitle.Name = "lblChartRateTitle";
            this.lblChartRateTitle.Size = new System.Drawing.Size(437, 24);
            this.lblChartRateTitle.TabIndex = 0;
            this.lblChartRateTitle.Text = "良率 / OEE 趋势（折线图，%）";
            this.lblChartRateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelChartShift
            // 
            this.panelChartShift.BackColor = System.Drawing.Color.White;
            this.panelChartShift.Controls.Add(this.canvasShift);
            this.panelChartShift.Controls.Add(this.lblChartShiftTitle);
            this.panelChartShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartShift.Location = new System.Drawing.Point(940, 4);
            this.panelChartShift.Margin = new System.Windows.Forms.Padding(0);
            this.panelChartShift.Name = "panelChartShift";
            this.panelChartShift.Size = new System.Drawing.Size(236, 206);
            this.panelChartShift.TabIndex = 2;
            // 
            // canvasShift
            // 
            this.canvasShift.BackColor = System.Drawing.Color.White;
            this.canvasShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasShift.Location = new System.Drawing.Point(0, 24);
            this.canvasShift.Name = "canvasShift";
            this.canvasShift.Size = new System.Drawing.Size(236, 182);
            this.canvasShift.TabIndex = 1;
            // 
            // lblChartShiftTitle
            // 
            this.lblChartShiftTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartShiftTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartShiftTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartShiftTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartShiftTitle.Name = "lblChartShiftTitle";
            this.lblChartShiftTitle.Size = new System.Drawing.Size(236, 24);
            this.lblChartShiftTitle.TabIndex = 0;
            this.lblChartShiftTitle.Text = "白夜班产量占比（饼图）";
            this.lblChartShiftTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.tableKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableKpi.Location = new System.Drawing.Point(12, 58);
            this.tableKpi.Name = "tableKpi";
            this.tableKpi.RowCount = 1;
            this.tableKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableKpi.Size = new System.Drawing.Size(1176, 82);
            this.tableKpi.TabIndex = 1;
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
            this.panelKpi1.Size = new System.Drawing.Size(227, 82);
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
            this.lblKpiCaption1.Text = "区间总产量（件）";
            this.lblKpiCaption1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue1
            // 
            this.lblKpiValue1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue1.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.lblKpiValue1.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue1.Name = "lblKpiValue1";
            this.lblKpiValue1.Size = new System.Drawing.Size(203, 46);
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
            this.panelKpi2.Size = new System.Drawing.Size(227, 82);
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
            this.lblKpiCaption2.Text = "日均产量（件/天）";
            this.lblKpiCaption2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue2
            // 
            this.lblKpiValue2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue2.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.lblKpiValue2.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue2.Name = "lblKpiValue2";
            this.lblKpiValue2.Size = new System.Drawing.Size(203, 46);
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
            this.panelKpi3.Size = new System.Drawing.Size(227, 82);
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
            this.lblKpiCaption3.Text = "区间良率（%）";
            this.lblKpiCaption3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue3
            // 
            this.lblKpiValue3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue3.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblKpiValue3.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue3.Name = "lblKpiValue3";
            this.lblKpiValue3.Size = new System.Drawing.Size(203, 46);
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
            this.panelKpi4.Size = new System.Drawing.Size(227, 82);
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
            this.lblKpiCaption4.Text = "区间 OEE（%，产量加权）";
            this.lblKpiCaption4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue4
            // 
            this.lblKpiValue4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue4.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.lblKpiValue4.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue4.Name = "lblKpiValue4";
            this.lblKpiValue4.Size = new System.Drawing.Size(203, 46);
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
            this.panelKpi5.Size = new System.Drawing.Size(236, 82);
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
            this.lblKpiCaption5.Text = "最好 / 最差日良率";
            this.lblKpiCaption5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue5
            // 
            this.lblKpiValue5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(63)))), ((int)(((byte)(209)))));
            this.lblKpiValue5.Location = new System.Drawing.Point(12, 28);
            this.lblKpiValue5.Name = "lblKpiValue5";
            this.lblKpiValue5.Size = new System.Drawing.Size(212, 46);
            this.lblKpiValue5.TabIndex = 1;
            this.lblKpiValue5.Text = "-";
            this.lblKpiValue5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowFilter
            // 
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.BackColor = System.Drawing.Color.White;
            this.flowFilter.Controls.Add(this.lblRange);
            this.flowFilter.Controls.Add(this.dtpFrom);
            this.flowFilter.Controls.Add(this.lblTo);
            this.flowFilter.Controls.Add(this.dtpTo);
            this.flowFilter.Controls.Add(this.lblDevice);
            this.flowFilter.Controls.Add(this.cboDevice);
            this.flowFilter.Controls.Add(this.btnQuery);
            this.flowFilter.Controls.Add(this.btnRefresh);
            this.flowFilter.Controls.Add(this.btnDemo);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Location = new System.Drawing.Point(12, 12);
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.flowFilter.Size = new System.Drawing.Size(1176, 46);
            this.flowFilter.TabIndex = 0;
            this.flowFilter.WrapContents = false;
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblRange.Location = new System.Drawing.Point(0, 10);
            this.lblRange.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(56, 17);
            this.lblRange.TabIndex = 0;
            this.lblRange.Text = "统计区间";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(60, 7);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(104, 25);
            this.dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblTo.Location = new System.Drawing.Point(168, 10);
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(16, 17);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "至";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(188, 7);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(104, 25);
            this.dtpTo.TabIndex = 3;
            // 
            // lblDevice
            // 
            this.lblDevice.AutoSize = true;
            this.lblDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblDevice.Location = new System.Drawing.Point(300, 10);
            this.lblDevice.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(32, 17);
            this.lblDevice.TabIndex = 4;
            this.lblDevice.Text = "机台";
            // 
            // cboDevice
            // 
            this.cboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboDevice.FormattingEnabled = true;
            this.cboDevice.Location = new System.Drawing.Point(336, 7);
            this.cboDevice.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.cboDevice.Name = "cboDevice";
            this.cboDevice.Size = new System.Drawing.Size(130, 25);
            this.cboDevice.TabIndex = 5;
            // 
            // btnQuery
            // 
            this.btnQuery.AutoSize = true;
            this.btnQuery.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuery.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnQuery.Location = new System.Drawing.Point(474, 6);
            this.btnQuery.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
            this.btnQuery.MinimumSize = new System.Drawing.Size(76, 28);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnQuery.Size = new System.Drawing.Size(76, 28);
            this.btnQuery.TabIndex = 6;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(558, 6);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(76, 28);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(76, 28);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnDemo
            // 
            this.btnDemo.AutoSize = true;
            this.btnDemo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDemo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDemo.Location = new System.Drawing.Point(642, 6);
            this.btnDemo.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
            this.btnDemo.MinimumSize = new System.Drawing.Size(96, 28);
            this.btnDemo.Name = "btnDemo";
            this.btnDemo.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnDemo.Size = new System.Drawing.Size(96, 28);
            this.btnDemo.TabIndex = 8;
            this.btnDemo.Text = "生成演示数据";
            this.btnDemo.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.AutoSize = true;
            this.btnExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(746, 6);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.btnExport.MinimumSize = new System.Drawing.Size(76, 28);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(76, 28);
            this.btnExport.TabIndex = 9;
            this.btnExport.Text = "导出CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.White;
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblHint);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(12, 596);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1176, 28);
            this.panelStatus.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(114)))), ((int)(((byte)(122)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(816, 28);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "等待查询";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(164)))), ((int)(((byte)(170)))));
            this.lblHint.Location = new System.Drawing.Point(816, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(360, 28);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "白班 08:00-19:59 ／ 夜班 20:00-07:59";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // HistoricalStatisticsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "HistoricalStatisticsUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelDaily.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDaily)).EndInit();
            this.panelHourly.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHourly)).EndInit();
            this.tableCharts.ResumeLayout(false);
            this.panelChartOutput.ResumeLayout(false);
            this.panelChartRate.ResumeLayout(false);
            this.panelChartShift.ResumeLayout(false);
            this.tableKpi.ResumeLayout(false);
            this.panelKpi1.ResumeLayout(false);
            this.panelKpi2.ResumeLayout(false);
            this.panelKpi3.ResumeLayout(false);
            this.panelKpi4.ResumeLayout(false);
            this.panelKpi5.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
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
        /// <summary>筛选条：日期区间 / 机台 + 操作按钮</summary>
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDemo;
        private System.Windows.Forms.Button btnExport;
        /// <summary>KPI 卡片区（5 列等高）</summary>
        private System.Windows.Forms.TableLayoutPanel tableKpi;
        private System.Windows.Forms.Panel panelKpi1;
        private System.Windows.Forms.Label lblKpiValue1;
        private System.Windows.Forms.Label lblKpiCaption1;
        private System.Windows.Forms.Panel panelKpi2;
        private System.Windows.Forms.Label lblKpiValue2;
        private System.Windows.Forms.Label lblKpiCaption2;
        private System.Windows.Forms.Panel panelKpi3;
        private System.Windows.Forms.Label lblKpiValue3;
        private System.Windows.Forms.Label lblKpiCaption3;
        private System.Windows.Forms.Panel panelKpi4;
        private System.Windows.Forms.Label lblKpiValue4;
        private System.Windows.Forms.Label lblKpiCaption4;
        private System.Windows.Forms.Panel panelKpi5;
        private System.Windows.Forms.Label lblKpiValue5;
        private System.Windows.Forms.Label lblKpiCaption5;
        /// <summary>图表区：每日产量堆叠柱 / 良率与 OEE 折线 / 白夜班占比饼图</summary>
        private System.Windows.Forms.TableLayoutPanel tableCharts;
        private System.Windows.Forms.Panel panelChartOutput;
        private System.Windows.Forms.Label lblChartOutputTitle;
        private System.Windows.Forms.Panel canvasOutput;
        private System.Windows.Forms.Panel panelChartRate;
        private System.Windows.Forms.Label lblChartRateTitle;
        private System.Windows.Forms.Panel canvasRate;
        private System.Windows.Forms.Panel panelChartShift;
        private System.Windows.Forms.Label lblChartShiftTitle;
        private System.Windows.Forms.Panel canvasShift;
        /// <summary>底部：左侧按日汇总，右侧选中日的逐小时明细</summary>
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelDaily;
        private System.Windows.Forms.Label lblDailyTitle;
        private System.Windows.Forms.DataGridView gridDaily;
        private System.Windows.Forms.Panel panelHourly;
        private System.Windows.Forms.Label lblHourlyTitle;
        private System.Windows.Forms.DataGridView gridHourly;
        /// <summary>状态条</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
