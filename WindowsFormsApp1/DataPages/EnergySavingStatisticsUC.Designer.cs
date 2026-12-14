namespace WindowsFormsApp1.DataPages
{
    partial class EnergySavingStatisticsUC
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
            this.panelDetail = new System.Windows.Forms.Panel();
            this.gridDetail = new System.Windows.Forms.DataGridView();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.tableCharts = new System.Windows.Forms.TableLayoutPanel();
            this.panelChartPower = new System.Windows.Forms.Panel();
            this.canvasPower = new System.Windows.Forms.Panel();
            this.lblChartPowerTitle = new System.Windows.Forms.Label();
            this.panelChartAir = new System.Windows.Forms.Panel();
            this.canvasAir = new System.Windows.Forms.Panel();
            this.lblChartAirTitle = new System.Windows.Forms.Label();
            this.panelChartMeasure = new System.Windows.Forms.Panel();
            this.canvasMeasure = new System.Windows.Forms.Panel();
            this.lblChartMeasureTitle = new System.Windows.Forms.Label();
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
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDevice = new System.Windows.Forms.Label();
            this.cboDevice = new System.Windows.Forms.ComboBox();
            this.lblShift = new System.Windows.Forms.Label();
            this.cboShift = new System.Windows.Forms.ComboBox();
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
            this.panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).BeginInit();
            this.tableCharts.SuspendLayout();
            this.panelChartPower.SuspendLayout();
            this.panelChartAir.SuspendLayout();
            this.panelChartMeasure.SuspendLayout();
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
            this.labelTitle.Text = "节能统计";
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
            this.labelDescription.Text = "待机断电、气电消耗与节能措施成效：按小时统计，白班 / 夜班分色对比";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelDetail);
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
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.gridDetail);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Location = new System.Drawing.Point(12, 352);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Size = new System.Drawing.Size(1176, 244);
            this.panelDetail.TabIndex = 4;
            // 
            // gridDetail
            // 
            this.gridDetail.AllowUserToAddRows = false;
            this.gridDetail.AllowUserToDeleteRows = false;
            this.gridDetail.AllowUserToResizeRows = false;
            this.gridDetail.BackgroundColor = System.Drawing.Color.White;
            this.gridDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridDetail.ColumnHeadersHeight = 32;
            this.gridDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridDetail.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetail.EnableHeadersVisualStyles = false;
            this.gridDetail.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridDetail.Location = new System.Drawing.Point(0, 24);
            this.gridDetail.MultiSelect = false;
            this.gridDetail.Name = "gridDetail";
            this.gridDetail.ReadOnly = true;
            this.gridDetail.RowHeadersVisible = false;
            this.gridDetail.RowTemplate.Height = 28;
            this.gridDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetail.Size = new System.Drawing.Size(1176, 220);
            this.gridDetail.TabIndex = 0;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(1176, 24);
            this.lblDetailTitle.TabIndex = 1;
            this.lblDetailTitle.Text = "小时明细（电耗 / 气耗 / 待机 / 节能措施）";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableCharts
            // 
            this.tableCharts.ColumnCount = 3;
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableCharts.Controls.Add(this.panelChartPower, 0, 0);
            this.tableCharts.Controls.Add(this.panelChartAir, 1, 0);
            this.tableCharts.Controls.Add(this.panelChartMeasure, 2, 0);
            this.tableCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableCharts.Location = new System.Drawing.Point(12, 140);
            this.tableCharts.Name = "tableCharts";
            this.tableCharts.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableCharts.RowCount = 1;
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCharts.Size = new System.Drawing.Size(1176, 212);
            this.tableCharts.TabIndex = 2;
            // 
            // panelChartPower
            // 
            this.panelChartPower.BackColor = System.Drawing.Color.White;
            this.panelChartPower.Controls.Add(this.canvasPower);
            this.panelChartPower.Controls.Add(this.lblChartPowerTitle);
            this.panelChartPower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartPower.Location = new System.Drawing.Point(0, 4);
            this.panelChartPower.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelChartPower.Name = "panelChartPower";
            this.panelChartPower.Size = new System.Drawing.Size(460, 206);
            this.panelChartPower.TabIndex = 0;
            // 
            // canvasPower
            // 
            this.canvasPower.BackColor = System.Drawing.Color.White;
            this.canvasPower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPower.Location = new System.Drawing.Point(0, 24);
            this.canvasPower.Name = "canvasPower";
            this.canvasPower.Size = new System.Drawing.Size(460, 182);
            this.canvasPower.TabIndex = 1;
            // 
            // lblChartPowerTitle
            // 
            this.lblChartPowerTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartPowerTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartPowerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartPowerTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartPowerTitle.Name = "lblChartPowerTitle";
            this.lblChartPowerTitle.Size = new System.Drawing.Size(460, 24);
            this.lblChartPowerTitle.TabIndex = 0;
            this.lblChartPowerTitle.Text = "每小时电耗（柱状图，kWh）";
            this.lblChartPowerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelChartAir
            // 
            this.panelChartAir.BackColor = System.Drawing.Color.White;
            this.panelChartAir.Controls.Add(this.canvasAir);
            this.panelChartAir.Controls.Add(this.lblChartAirTitle);
            this.panelChartAir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartAir.Location = new System.Drawing.Point(470, 4);
            this.panelChartAir.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelChartAir.Name = "panelChartAir";
            this.panelChartAir.Size = new System.Drawing.Size(437, 206);
            this.panelChartAir.TabIndex = 1;
            // 
            // canvasAir
            // 
            this.canvasAir.BackColor = System.Drawing.Color.White;
            this.canvasAir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasAir.Location = new System.Drawing.Point(0, 24);
            this.canvasAir.Name = "canvasAir";
            this.canvasAir.Size = new System.Drawing.Size(437, 182);
            this.canvasAir.TabIndex = 1;
            // 
            // lblChartAirTitle
            // 
            this.lblChartAirTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartAirTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartAirTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartAirTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartAirTitle.Name = "lblChartAirTitle";
            this.lblChartAirTitle.Size = new System.Drawing.Size(437, 24);
            this.lblChartAirTitle.TabIndex = 0;
            this.lblChartAirTitle.Text = "每小时气耗 / 待机时长（折线图）";
            this.lblChartAirTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelChartMeasure
            // 
            this.panelChartMeasure.BackColor = System.Drawing.Color.White;
            this.panelChartMeasure.Controls.Add(this.canvasMeasure);
            this.panelChartMeasure.Controls.Add(this.lblChartMeasureTitle);
            this.panelChartMeasure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartMeasure.Location = new System.Drawing.Point(917, 4);
            this.panelChartMeasure.Margin = new System.Windows.Forms.Padding(0);
            this.panelChartMeasure.Name = "panelChartMeasure";
            this.panelChartMeasure.Size = new System.Drawing.Size(259, 206);
            this.panelChartMeasure.TabIndex = 2;
            // 
            // canvasMeasure
            // 
            this.canvasMeasure.BackColor = System.Drawing.Color.White;
            this.canvasMeasure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasMeasure.Location = new System.Drawing.Point(0, 24);
            this.canvasMeasure.Name = "canvasMeasure";
            this.canvasMeasure.Size = new System.Drawing.Size(259, 182);
            this.canvasMeasure.TabIndex = 1;
            // 
            // lblChartMeasureTitle
            // 
            this.lblChartMeasureTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartMeasureTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartMeasureTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartMeasureTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartMeasureTitle.Name = "lblChartMeasureTitle";
            this.lblChartMeasureTitle.Size = new System.Drawing.Size(259, 24);
            this.lblChartMeasureTitle.TabIndex = 0;
            this.lblChartMeasureTitle.Text = "节能措施节电构成（饼图）";
            this.lblChartMeasureTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.lblKpiCaption1.Text = "当日电耗（kWh）";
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
            this.lblKpiCaption2.Text = "当日气耗（m³）";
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
            this.lblKpiCaption3.Text = "待机时长 / 待机耗电";
            this.lblKpiCaption3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue3
            // 
            this.lblKpiValue3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue3.Font = new System.Drawing.Font("微软雅黑", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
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
            this.lblKpiCaption4.Text = "节能电量（较基准，kWh）";
            this.lblKpiCaption4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue4
            // 
            this.lblKpiValue4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue4.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKpiValue4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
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
            this.lblKpiCaption5.Text = "节能率 / 生效措施数";
            this.lblKpiCaption5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue5
            // 
            this.lblKpiValue5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue5.Font = new System.Drawing.Font("微软雅黑", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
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
            this.flowFilter.Controls.Add(this.lblDate);
            this.flowFilter.Controls.Add(this.dtpDate);
            this.flowFilter.Controls.Add(this.lblDevice);
            this.flowFilter.Controls.Add(this.cboDevice);
            this.flowFilter.Controls.Add(this.lblShift);
            this.flowFilter.Controls.Add(this.cboShift);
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
            this.flowFilter.WrapContents = true;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblDate.Location = new System.Drawing.Point(0, 10);
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(56, 17);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "统计日期";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDate.Location = new System.Drawing.Point(60, 7);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(104, 25);
            this.dtpDate.TabIndex = 1;
            // 
            // lblDevice
            // 
            this.lblDevice.AutoSize = true;
            this.lblDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblDevice.Location = new System.Drawing.Point(172, 10);
            this.lblDevice.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(32, 17);
            this.lblDevice.TabIndex = 2;
            this.lblDevice.Text = "机台";
            // 
            // cboDevice
            // 
            this.cboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDevice.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboDevice.FormattingEnabled = true;
            this.cboDevice.Location = new System.Drawing.Point(208, 7);
            this.cboDevice.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.cboDevice.Name = "cboDevice";
            this.cboDevice.Size = new System.Drawing.Size(130, 25);
            this.cboDevice.TabIndex = 3;
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblShift.Location = new System.Drawing.Point(346, 10);
            this.lblShift.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(32, 17);
            this.lblShift.TabIndex = 4;
            this.lblShift.Text = "班次";
            // 
            // cboShift
            // 
            this.cboShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShift.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboShift.FormattingEnabled = true;
            this.cboShift.Location = new System.Drawing.Point(382, 7);
            this.cboShift.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.cboShift.Name = "cboShift";
            this.cboShift.Size = new System.Drawing.Size(96, 25);
            this.cboShift.TabIndex = 5;
            // 
            // btnQuery
            // 
            this.btnQuery.AutoSize = true;
            this.btnQuery.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuery.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnQuery.Location = new System.Drawing.Point(486, 6);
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
            this.btnRefresh.Location = new System.Drawing.Point(570, 6);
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
            this.btnDemo.Location = new System.Drawing.Point(654, 6);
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
            this.btnExport.Location = new System.Drawing.Point(758, 6);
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
            // EnergySavingStatisticsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "EnergySavingStatisticsUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).EndInit();
            this.tableCharts.ResumeLayout(false);
            this.panelChartPower.ResumeLayout(false);
            this.panelChartAir.ResumeLayout(false);
            this.panelChartMeasure.ResumeLayout(false);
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
        /// <summary>筛选条：日期 / 机台 / 班次 + 操作按钮</summary>
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Label lblShift;
        private System.Windows.Forms.ComboBox cboShift;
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
        /// <summary>图表区：电耗柱状图 / 气耗与待机折线图 / 措施饼图</summary>
        private System.Windows.Forms.TableLayoutPanel tableCharts;
        private System.Windows.Forms.Panel panelChartPower;
        private System.Windows.Forms.Label lblChartPowerTitle;
        private System.Windows.Forms.Panel canvasPower;
        private System.Windows.Forms.Panel panelChartAir;
        private System.Windows.Forms.Label lblChartAirTitle;
        private System.Windows.Forms.Panel canvasAir;
        private System.Windows.Forms.Panel panelChartMeasure;
        private System.Windows.Forms.Label lblChartMeasureTitle;
        private System.Windows.Forms.Panel canvasMeasure;
        /// <summary>明细区：24 小时明细表</summary>
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.DataGridView gridDetail;
        /// <summary>状态条</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
