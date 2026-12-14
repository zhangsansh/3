namespace WindowsFormsApp1.HomePages
{
    partial class PHMRecordUC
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
            this.gridHealth = new System.Windows.Forms.DataGridView();
            this.lblHealthTitle = new System.Windows.Forms.Label();
            this.gridWarn = new System.Windows.Forms.DataGridView();
            this.lblWarnTitle = new System.Windows.Forms.Label();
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
            this.btnReadPlc = new System.Windows.Forms.Button();
            this.btnGenerateWarn = new System.Windows.Forms.Button();
            this.btnConfirmWarn = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblRange = new System.Windows.Forms.Label();
            this.cboRange = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.chkAbnormalOnly = new System.Windows.Forms.CheckBox();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.numAuto = new System.Windows.Forms.NumericUpDown();
            this.lblAutoUnit = new System.Windows.Forms.Label();
            this.lblPlcState = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHealth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridWarn)).BeginInit();
            this.panelKpi.SuspendLayout();
            this.tableKpi.SuspendLayout();
            this.panelKpi1.SuspendLayout();
            this.panelKpi2.SuspendLayout();
            this.panelKpi3.SuspendLayout();
            this.panelKpi4.SuspendLayout();
            this.panelKpi5.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAuto)).BeginInit();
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
            this.labelTitle.Text = "PHM记录";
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
            this.labelDescription.Text = "关键部件健康度与预警历史：按寿命计数算健康度，超阈值生成预警，形成可追溯的预测性维护台账";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.splitMain);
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
            // splitMain
            // 
            this.splitMain.BackColor = System.Drawing.Color.White;
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(12, 150);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.gridHealth);
            this.splitMain.Panel1.Controls.Add(this.lblHealthTitle);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.gridWarn);
            this.splitMain.Panel2.Controls.Add(this.lblWarnTitle);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.splitMain.Size = new System.Drawing.Size(1176, 444);
            this.splitMain.SplitterDistance = 240;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 2;
            // 
            // gridHealth
            // 
            this.gridHealth.AllowUserToAddRows = false;
            this.gridHealth.AllowUserToDeleteRows = false;
            this.gridHealth.AllowUserToResizeRows = false;
            this.gridHealth.BackgroundColor = System.Drawing.Color.White;
            this.gridHealth.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridHealth.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridHealth.ColumnHeadersHeight = 32;
            this.gridHealth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridHealth.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridHealth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHealth.EnableHeadersVisualStyles = false;
            this.gridHealth.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridHealth.Location = new System.Drawing.Point(0, 24);
            this.gridHealth.MultiSelect = false;
            this.gridHealth.Name = "gridHealth";
            this.gridHealth.ReadOnly = true;
            this.gridHealth.RowHeadersVisible = false;
            this.gridHealth.RowTemplate.Height = 30;
            this.gridHealth.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHealth.Size = new System.Drawing.Size(1176, 212);
            this.gridHealth.TabIndex = 0;
            // 
            // lblHealthTitle
            // 
            this.lblHealthTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHealthTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHealthTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblHealthTitle.Location = new System.Drawing.Point(0, 0);
            this.lblHealthTitle.Name = "lblHealthTitle";
            this.lblHealthTitle.Size = new System.Drawing.Size(1176, 24);
            this.lblHealthTitle.TabIndex = 1;
            this.lblHealthTitle.Text = "关键部件健康度";
            this.lblHealthTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gridWarn
            // 
            this.gridWarn.AllowUserToAddRows = false;
            this.gridWarn.AllowUserToDeleteRows = false;
            this.gridWarn.AllowUserToResizeRows = false;
            this.gridWarn.BackgroundColor = System.Drawing.Color.White;
            this.gridWarn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridWarn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridWarn.ColumnHeadersHeight = 32;
            this.gridWarn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.gridWarn.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridWarn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridWarn.EnableHeadersVisualStyles = false;
            this.gridWarn.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(241)))));
            this.gridWarn.Location = new System.Drawing.Point(0, 28);
            this.gridWarn.MultiSelect = false;
            this.gridWarn.Name = "gridWarn";
            this.gridWarn.ReadOnly = true;
            this.gridWarn.RowHeadersVisible = false;
            this.gridWarn.RowTemplate.Height = 30;
            this.gridWarn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridWarn.Size = new System.Drawing.Size(1176, 172);
            this.gridWarn.TabIndex = 0;
            // 
            // lblWarnTitle
            // 
            this.lblWarnTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWarnTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblWarnTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            this.lblWarnTitle.Location = new System.Drawing.Point(0, 4);
            this.lblWarnTitle.Name = "lblWarnTitle";
            this.lblWarnTitle.Size = new System.Drawing.Size(1176, 24);
            this.lblWarnTitle.TabIndex = 1;
            this.lblWarnTitle.Text = "预警历史（双击上方部件可只看该部件）";
            this.lblWarnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKpi
            // 
            this.panelKpi.BackColor = System.Drawing.Color.White;
            this.panelKpi.Controls.Add(this.tableKpi);
            this.panelKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKpi.Location = new System.Drawing.Point(12, 58);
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
            this.lblKpiCaption1.Text = "在监控部件";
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
            this.lblKpiCaption2.Text = "平均健康度";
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
            this.lblKpiCaption3.Text = "临近更换";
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
            this.lblKpiCaption4.Text = "需更换";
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
            this.lblKpiCaption5.Text = "筛选内预警";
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
            // flowToolbar
            // 
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.White;
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnReadPlc);
            this.flowToolbar.Controls.Add(this.btnGenerateWarn);
            this.flowToolbar.Controls.Add(this.btnConfirmWarn);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.flowToolbar.Controls.Add(this.lblRange);
            this.flowToolbar.Controls.Add(this.cboRange);
            this.flowToolbar.Controls.Add(this.lblType);
            this.flowToolbar.Controls.Add(this.cboType);
            this.flowToolbar.Controls.Add(this.chkAbnormalOnly);
            this.flowToolbar.Controls.Add(this.chkAuto);
            this.flowToolbar.Controls.Add(this.numAuto);
            this.flowToolbar.Controls.Add(this.lblAutoUnit);
            this.flowToolbar.Controls.Add(this.lblPlcState);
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
            // btnReadPlc
            // 
            this.btnReadPlc.AutoSize = true;
            this.btnReadPlc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReadPlc.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReadPlc.Location = new System.Drawing.Point(88, 4);
            this.btnReadPlc.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReadPlc.MinimumSize = new System.Drawing.Size(104, 30);
            this.btnReadPlc.Name = "btnReadPlc";
            this.btnReadPlc.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnReadPlc.Size = new System.Drawing.Size(104, 30);
            this.btnReadPlc.TabIndex = 1;
            this.btnReadPlc.Text = "读取PLC计数";
            this.btnReadPlc.UseVisualStyleBackColor = true;
            // 
            // btnGenerateWarn
            // 
            this.btnGenerateWarn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(112)))), ((int)(((byte)(255)))));
            this.btnGenerateWarn.FlatAppearance.BorderSize = 0;
            this.btnGenerateWarn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateWarn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnGenerateWarn.ForeColor = System.Drawing.Color.White;
            this.btnGenerateWarn.Location = new System.Drawing.Point(200, 4);
            this.btnGenerateWarn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnGenerateWarn.Name = "btnGenerateWarn";
            this.btnGenerateWarn.Size = new System.Drawing.Size(92, 30);
            this.btnGenerateWarn.TabIndex = 2;
            this.btnGenerateWarn.Text = "生成预警";
            this.btnGenerateWarn.UseVisualStyleBackColor = false;
            // 
            // btnConfirmWarn
            // 
            this.btnConfirmWarn.AutoSize = true;
            this.btnConfirmWarn.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConfirmWarn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConfirmWarn.Location = new System.Drawing.Point(300, 4);
            this.btnConfirmWarn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnConfirmWarn.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnConfirmWarn.Name = "btnConfirmWarn";
            this.btnConfirmWarn.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnConfirmWarn.Size = new System.Drawing.Size(88, 30);
            this.btnConfirmWarn.TabIndex = 3;
            this.btnConfirmWarn.Text = "确认预警";
            this.btnConfirmWarn.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.AutoSize = true;
            this.btnExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(396, 4);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnExport.MinimumSize = new System.Drawing.Size(88, 30);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(88, 30);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "导出CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblRange.Location = new System.Drawing.Point(496, 9);
            this.lblRange.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(32, 17);
            this.lblRange.TabIndex = 5;
            this.lblRange.Text = "时间";
            // 
            // cboRange
            // 
            this.cboRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRange.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboRange.FormattingEnabled = true;
            this.cboRange.Items.AddRange(new object[] {
            "近7天",
            "近30天",
            "近90天",
            "全部"});
            this.cboRange.Location = new System.Drawing.Point(532, 8);
            this.cboRange.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.cboRange.Name = "cboRange";
            this.cboRange.Size = new System.Drawing.Size(88, 25);
            this.cboRange.TabIndex = 6;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(82)))), ((int)(((byte)(90)))));
            this.lblType.Location = new System.Drawing.Point(632, 9);
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(32, 17);
            this.lblType.TabIndex = 7;
            this.lblType.Text = "类型";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboType.FormattingEnabled = true;
            this.cboType.Items.AddRange(new object[] {
            "全部类型"});
            this.cboType.Location = new System.Drawing.Point(668, 8);
            this.cboType.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(104, 25);
            this.cboType.TabIndex = 8;
            // 
            // chkAbnormalOnly
            // 
            this.chkAbnormalOnly.AutoSize = true;
            this.chkAbnormalOnly.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAbnormalOnly.Location = new System.Drawing.Point(784, 10);
            this.chkAbnormalOnly.Margin = new System.Windows.Forms.Padding(0, 6, 12, 0);
            this.chkAbnormalOnly.Name = "chkAbnormalOnly";
            this.chkAbnormalOnly.Size = new System.Drawing.Size(99, 21);
            this.chkAbnormalOnly.TabIndex = 9;
            this.chkAbnormalOnly.Text = "只看异常部件";
            this.chkAbnormalOnly.UseVisualStyleBackColor = true;
            // 
            // chkAuto
            // 
            this.chkAuto.AutoSize = true;
            this.chkAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.chkAuto.Location = new System.Drawing.Point(895, 10);
            this.chkAuto.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Size = new System.Drawing.Size(75, 21);
            this.chkAuto.TabIndex = 10;
            this.chkAuto.Text = "自动刷新";
            this.chkAuto.UseVisualStyleBackColor = true;
            // 
            // numAuto
            // 
            this.numAuto.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numAuto.Location = new System.Drawing.Point(976, 8);
            this.numAuto.Margin = new System.Windows.Forms.Padding(0, 4, 4, 0);
            this.numAuto.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numAuto.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numAuto.Name = "numAuto";
            this.numAuto.Size = new System.Drawing.Size(64, 23);
            this.numAuto.TabIndex = 11;
            this.numAuto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numAuto.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblAutoUnit
            // 
            this.lblAutoUnit.AutoSize = true;
            this.lblAutoUnit.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblAutoUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblAutoUnit.Location = new System.Drawing.Point(1044, 9);
            this.lblAutoUnit.Margin = new System.Windows.Forms.Padding(0, 5, 12, 0);
            this.lblAutoUnit.Name = "lblAutoUnit";
            this.lblAutoUnit.Size = new System.Drawing.Size(30, 17);
            this.lblAutoUnit.TabIndex = 12;
            this.lblAutoUnit.Text = "秒";
            // 
            // lblPlcState
            // 
            this.lblPlcState.AutoSize = true;
            this.lblPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPlcState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.lblPlcState.Location = new System.Drawing.Point(1086, 9);
            this.lblPlcState.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblPlcState.Name = "lblPlcState";
            this.lblPlcState.Size = new System.Drawing.Size(88, 17);
            this.lblPlcState.TabIndex = 13;
            this.lblPlcState.Text = "PLC：未连接";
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
            this.panelStatus.TabIndex = 3;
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
            this.lblHint.Text = "0 个部件 / 0 条预警";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PHMRecordUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "PHMRecordUC";
            this.Size = new System.Drawing.Size(1200, 700);
            this.panelHeader.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHealth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridWarn)).EndInit();
            this.panelKpi.ResumeLayout(false);
            this.tableKpi.ResumeLayout(false);
            this.panelKpi1.ResumeLayout(false);
            this.panelKpi2.ResumeLayout(false);
            this.panelKpi3.ResumeLayout(false);
            this.panelKpi4.ResumeLayout(false);
            this.panelKpi5.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAuto)).EndInit();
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
        /// <summary>工具栏：刷新 / 读 PLC / 生成预警 / 确认 / 导出 / 筛选 / 自动刷新</summary>
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnReadPlc;
        private System.Windows.Forms.Button btnGenerateWarn;
        private System.Windows.Forms.Button btnConfirmWarn;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.ComboBox cboRange;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.CheckBox chkAbnormalOnly;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.NumericUpDown numAuto;
        private System.Windows.Forms.Label lblAutoUnit;
        /// <summary>PLC 连接状态提示</summary>
        private System.Windows.Forms.Label lblPlcState;
        /// <summary>指标卡片区（Dock=Top）：5 个关键数字</summary>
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
        /// <summary>上下分栏：上 = 关键部件健康度，下 = 预警历史</summary>
        private System.Windows.Forms.SplitContainer splitMain;
        /// <summary>关键部件健康度表</summary>
        private System.Windows.Forms.DataGridView gridHealth;
        private System.Windows.Forms.Label lblHealthTitle;
        /// <summary>预警历史表（含 PHM 生成的预警与设备报警）</summary>
        private System.Windows.Forms.DataGridView gridWarn;
        private System.Windows.Forms.Label lblWarnTitle;
        /// <summary>底部状态栏</summary>
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
