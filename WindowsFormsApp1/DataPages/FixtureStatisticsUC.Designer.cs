namespace WindowsFormsApp1.DataPages
{
    partial class FixtureStatisticsUC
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
            this.panelDetail = new System.Windows.Forms.Panel();
            this.gridDetail = new System.Windows.Forms.DataGridView();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.panelRepair = new System.Windows.Forms.Panel();
            this.gridRepair = new System.Windows.Forms.DataGridView();
            this.lblRepairTitle = new System.Windows.Forms.Label();
            this.tableCharts = new System.Windows.Forms.TableLayoutPanel();
            this.panelChartUse = new System.Windows.Forms.Panel();
            this.canvasUse = new System.Windows.Forms.Panel();
            this.lblChartUseTitle = new System.Windows.Forms.Label();
            this.panelChartLife = new System.Windows.Forms.Panel();
            this.canvasLife = new System.Windows.Forms.Panel();
            this.lblChartLifeTitle = new System.Windows.Forms.Label();
            this.panelChartShare = new System.Windows.Forms.Panel();
            this.canvasShare = new System.Windows.Forms.Panel();
            this.lblChartShareTitle = new System.Windows.Forms.Label();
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
            this.lblFixture = new System.Windows.Forms.Label();
            this.cboFixture = new System.Windows.Forms.ComboBox();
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
            this.panelBottom.SuspendLayout();
            this.panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).BeginInit();
            this.panelRepair.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRepair)).BeginInit();
            this.tableCharts.SuspendLayout();
            this.panelChartUse.SuspendLayout();
            this.panelChartLife.SuspendLayout();
            this.panelChartShare.SuspendLayout();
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
            this.labelTitle.Text = "治具统计";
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
            this.labelDescription.Text = "治具使用次数、寿命余量与维修记录：按小时统计，白班 / 夜班分色对比";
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
            this.panelBottom.Controls.Add(this.panelDetail);
            this.panelBottom.Controls.Add(this.panelRepair);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBottom.Location = new System.Drawing.Point(12, 352);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1176, 244);
            this.panelBottom.TabIndex = 4;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.gridDetail);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Location = new System.Drawing.Point(0, 0);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Size = new System.Drawing.Size(786, 244);
            this.panelDetail.TabIndex = 0;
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
            this.gridDetail.Size = new System.Drawing.Size(786, 220);
            this.gridDetail.TabIndex = 0;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(786, 24);
            this.lblDetailTitle.TabIndex = 1;
            this.lblDetailTitle.Text = "小时明细（使用次数 / 累计消耗 / 寿命余量）";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRepair
            // 
            this.panelRepair.BackColor = System.Drawing.Color.White;
            this.panelRepair.Controls.Add(this.gridRepair);
            this.panelRepair.Controls.Add(this.lblRepairTitle);
            this.panelRepair.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRepair.Location = new System.Drawing.Point(796, 0);
            this.panelRepair.Name = "panelRepair";
            this.panelRepair.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panelRepair.Size = new System.Drawing.Size(380, 244);
            this.panelRepair.TabIndex = 1;
            // 
            // gridRepair
            // 
            this.gridRepair.AllowUserToAddRows = false;
            this.gridRepair.AllowUserToDeleteRows = false;
            this.gridRepair.AllowUserToResizeRows = false;
            this.gridRepair.BackgroundColor = System.Drawing.Color.White;
            this.gridRepair.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridRepair.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridRepair.ColumnHeadersHeight = 32;
            this.gridRepair.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridRepair.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridRepair.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRepair.EnableHeadersVisualStyles = false;
            this.gridRepair.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridRepair.Location = new System.Drawing.Point(10, 24);
            this.gridRepair.MultiSelect = false;
            this.gridRepair.Name = "gridRepair";
            this.gridRepair.ReadOnly = true;
            this.gridRepair.RowHeadersVisible = false;
            this.gridRepair.RowTemplate.Height = 28;
            this.gridRepair.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRepair.Size = new System.Drawing.Size(370, 220);
            this.gridRepair.TabIndex = 0;
            // 
            // lblRepairTitle
            // 
            this.lblRepairTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRepairTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRepairTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblRepairTitle.Location = new System.Drawing.Point(10, 0);
            this.lblRepairTitle.Name = "lblRepairTitle";
            this.lblRepairTitle.Size = new System.Drawing.Size(370, 24);
            this.lblRepairTitle.TabIndex = 1;
            this.lblRepairTitle.Text = "维修记录";
            this.lblRepairTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableCharts
            // 
            this.tableCharts.ColumnCount = 3;
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableCharts.Controls.Add(this.panelChartUse, 0, 0);
            this.tableCharts.Controls.Add(this.panelChartLife, 1, 0);
            this.tableCharts.Controls.Add(this.panelChartShare, 2, 0);
            this.tableCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableCharts.Location = new System.Drawing.Point(12, 140);
            this.tableCharts.Name = "tableCharts";
            this.tableCharts.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableCharts.RowCount = 1;
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCharts.Size = new System.Drawing.Size(1176, 212);
            this.tableCharts.TabIndex = 2;
            // 
            // panelChartUse
            // 
            this.panelChartUse.BackColor = System.Drawing.Color.White;
            this.panelChartUse.Controls.Add(this.canvasUse);
            this.panelChartUse.Controls.Add(this.lblChartUseTitle);
            this.panelChartUse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartUse.Location = new System.Drawing.Point(0, 4);
            this.panelChartUse.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelChartUse.Name = "panelChartUse";
            this.panelChartUse.Size = new System.Drawing.Size(460, 206);
            this.panelChartUse.TabIndex = 0;
            // 
            // canvasUse
            // 
            this.canvasUse.BackColor = System.Drawing.Color.White;
            this.canvasUse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasUse.Location = new System.Drawing.Point(0, 24);
            this.canvasUse.Name = "canvasUse";
            this.canvasUse.Size = new System.Drawing.Size(460, 182);
            this.canvasUse.TabIndex = 1;
            // 
            // lblChartUseTitle
            // 
            this.lblChartUseTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartUseTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartUseTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartUseTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartUseTitle.Name = "lblChartUseTitle";
            this.lblChartUseTitle.Size = new System.Drawing.Size(460, 24);
            this.lblChartUseTitle.TabIndex = 0;
            this.lblChartUseTitle.Text = "每小时使用次数（柱状图，次）";
            this.lblChartUseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelChartLife
            // 
            this.panelChartLife.BackColor = System.Drawing.Color.White;
            this.panelChartLife.Controls.Add(this.canvasLife);
            this.panelChartLife.Controls.Add(this.lblChartLifeTitle);
            this.panelChartLife.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartLife.Location = new System.Drawing.Point(470, 4);
            this.panelChartLife.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelChartLife.Name = "panelChartLife";
            this.panelChartLife.Size = new System.Drawing.Size(437, 206);
            this.panelChartLife.TabIndex = 1;
            // 
            // canvasLife
            // 
            this.canvasLife.BackColor = System.Drawing.Color.White;
            this.canvasLife.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasLife.Location = new System.Drawing.Point(0, 24);
            this.canvasLife.Name = "canvasLife";
            this.canvasLife.Size = new System.Drawing.Size(437, 182);
            this.canvasLife.TabIndex = 1;
            // 
            // lblChartLifeTitle
            // 
            this.lblChartLifeTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartLifeTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartLifeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartLifeTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartLifeTitle.Name = "lblChartLifeTitle";
            this.lblChartLifeTitle.Size = new System.Drawing.Size(437, 24);
            this.lblChartLifeTitle.TabIndex = 0;
            this.lblChartLifeTitle.Text = "累计使用次数 / 寿命余量（折线图）";
            this.lblChartLifeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelChartShare
            // 
            this.panelChartShare.BackColor = System.Drawing.Color.White;
            this.panelChartShare.Controls.Add(this.canvasShare);
            this.panelChartShare.Controls.Add(this.lblChartShareTitle);
            this.panelChartShare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartShare.Location = new System.Drawing.Point(917, 4);
            this.panelChartShare.Margin = new System.Windows.Forms.Padding(0);
            this.panelChartShare.Name = "panelChartShare";
            this.panelChartShare.Size = new System.Drawing.Size(259, 206);
            this.panelChartShare.TabIndex = 2;
            // 
            // canvasShare
            // 
            this.canvasShare.BackColor = System.Drawing.Color.White;
            this.canvasShare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasShare.Location = new System.Drawing.Point(0, 24);
            this.canvasShare.Name = "canvasShare";
            this.canvasShare.Size = new System.Drawing.Size(259, 182);
            this.canvasShare.TabIndex = 1;
            // 
            // lblChartShareTitle
            // 
            this.lblChartShareTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartShareTitle.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblChartShareTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblChartShareTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartShareTitle.Name = "lblChartShareTitle";
            this.lblChartShareTitle.Size = new System.Drawing.Size(259, 24);
            this.lblChartShareTitle.TabIndex = 0;
            this.lblChartShareTitle.Text = "各治具使用占比（饼图）";
            this.lblChartShareTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.lblKpiCaption1.Text = "当日使用次数（次）";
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
            this.lblKpiCaption2.Text = "累计消耗 / 寿命上限（万次）";
            this.lblKpiCaption2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue2
            // 
            this.lblKpiValue2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue2.Font = new System.Drawing.Font("微软雅黑", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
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
            this.lblKpiCaption3.Text = "寿命余量（剩余次数）";
            this.lblKpiCaption3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue3
            // 
            this.lblKpiValue3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue3.Font = new System.Drawing.Font("微软雅黑", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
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
            this.lblKpiCaption4.Text = "维修次数 / 停机（分）";
            this.lblKpiCaption4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiValue4
            // 
            this.lblKpiValue4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiValue4.Font = new System.Drawing.Font("微软雅黑", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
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
            this.lblKpiCaption5.Text = "预计可用天数（按当日节拍）";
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
            this.flowFilter.Controls.Add(this.lblFixture);
            this.flowFilter.Controls.Add(this.cboFixture);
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
            this.flowFilter.WrapContents = false;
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
            this.dtpDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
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
            // lblFixture
            // 
            this.lblFixture.AutoSize = true;
            this.lblFixture.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblFixture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblFixture.Location = new System.Drawing.Point(346, 10);
            this.lblFixture.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblFixture.Name = "lblFixture";
            this.lblFixture.Size = new System.Drawing.Size(32, 17);
            this.lblFixture.TabIndex = 4;
            this.lblFixture.Text = "治具";
            // 
            // cboFixture
            // 
            this.cboFixture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFixture.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboFixture.FormattingEnabled = true;
            this.cboFixture.Location = new System.Drawing.Point(382, 7);
            this.cboFixture.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.cboFixture.Name = "cboFixture";
            this.cboFixture.Size = new System.Drawing.Size(160, 25);
            this.cboFixture.TabIndex = 5;
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblShift.Location = new System.Drawing.Point(550, 10);
            this.lblShift.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(32, 17);
            this.lblShift.TabIndex = 6;
            this.lblShift.Text = "班次";
            // 
            // cboShift
            // 
            this.cboShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShift.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboShift.FormattingEnabled = true;
            this.cboShift.Location = new System.Drawing.Point(586, 7);
            this.cboShift.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.cboShift.Name = "cboShift";
            this.cboShift.Size = new System.Drawing.Size(96, 25);
            this.cboShift.TabIndex = 7;
            // 
            // btnQuery
            // 
            this.btnQuery.AutoSize = true;
            this.btnQuery.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuery.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnQuery.Location = new System.Drawing.Point(690, 6);
            this.btnQuery.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
            this.btnQuery.MinimumSize = new System.Drawing.Size(76, 28);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnQuery.Size = new System.Drawing.Size(76, 28);
            this.btnQuery.TabIndex = 8;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRefresh.Location = new System.Drawing.Point(774, 6);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(76, 28);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(76, 28);
            this.btnRefresh.TabIndex = 9;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnDemo
            // 
            this.btnDemo.AutoSize = true;
            this.btnDemo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDemo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDemo.Location = new System.Drawing.Point(858, 6);
            this.btnDemo.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
            this.btnDemo.MinimumSize = new System.Drawing.Size(96, 28);
            this.btnDemo.Name = "btnDemo";
            this.btnDemo.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnDemo.Size = new System.Drawing.Size(96, 28);
            this.btnDemo.TabIndex = 10;
            this.btnDemo.Text = "生成演示数据";
            this.btnDemo.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.AutoSize = true;
            this.btnExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(962, 6);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.btnExport.MinimumSize = new System.Drawing.Size(76, 28);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(76, 28);
            this.btnExport.TabIndex = 11;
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
            // FixtureStatisticsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "FixtureStatisticsUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).EndInit();
            this.panelRepair.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRepair)).EndInit();
            this.tableCharts.ResumeLayout(false);
            this.panelChartUse.ResumeLayout(false);
            this.panelChartLife.ResumeLayout(false);
            this.panelChartShare.ResumeLayout(false);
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
        /// <summary>筛选条：日期 / 机台 / 治具 / 班次 + 操作按钮</summary>
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Label lblFixture;
        private System.Windows.Forms.ComboBox cboFixture;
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
        /// <summary>图表区：使用次数柱状图 / 累计与寿命折线图 / 各治具占比饼图</summary>
        private System.Windows.Forms.TableLayoutPanel tableCharts;
        private System.Windows.Forms.Panel panelChartUse;
        private System.Windows.Forms.Label lblChartUseTitle;
        private System.Windows.Forms.Panel canvasUse;
        private System.Windows.Forms.Panel panelChartLife;
        private System.Windows.Forms.Label lblChartLifeTitle;
        private System.Windows.Forms.Panel canvasLife;
        private System.Windows.Forms.Panel panelChartShare;
        private System.Windows.Forms.Label lblChartShareTitle;
        private System.Windows.Forms.Panel canvasShare;
        /// <summary>底部：左侧 24 小时明细，右侧维修记录</summary>
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.DataGridView gridDetail;
        private System.Windows.Forms.Panel panelRepair;
        private System.Windows.Forms.Label lblRepairTitle;
        private System.Windows.Forms.DataGridView gridRepair;
        /// <summary>状态条</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
