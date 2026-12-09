namespace Helper
{
    partial class PrintPreviewForm
    {
        /// <summary>设计器容器（放组件用，本窗体只有控件，这里保留标准写法）。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>释放窗体占用的资源。</summary>
        /// <param name="disposing">true 表示同时释放托管资源。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 —— 不要用代码编辑器修改此方法的内容。
        /// 布局：顶部工具栏（打印 / 页面设置 / 缩放 / 翻页 / 关闭）、中间预览区、底部操作提示。
        /// </summary>
        private void InitializeComponent()
        {
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbPrint = new System.Windows.Forms.ToolStripButton();
            this.sepPrint = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPageSetup = new System.Windows.Forms.ToolStripButton();
            this.sepSetup = new System.Windows.Forms.ToolStripSeparator();
            this.tsbZoomOut = new System.Windows.Forms.ToolStripButton();
            this.tsbZoomIn = new System.Windows.Forms.ToolStripButton();
            this.tsbFit = new System.Windows.Forms.ToolStripButton();
            this.tsbActual = new System.Windows.Forms.ToolStripButton();
            this.sepZoom = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPrev = new System.Windows.Forms.ToolStripButton();
            this.tsbNext = new System.Windows.Forms.ToolStripButton();
            this.tslPage = new System.Windows.Forms.ToolStripLabel();
            this.sepClose = new System.Windows.Forms.ToolStripSeparator();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.printPreviewControl1 = new System.Windows.Forms.PrintPreviewControl();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tslHint = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbPrint,
            this.sepPrint,
            this.tsbPageSetup,
            this.sepSetup,
            this.tsbZoomOut,
            this.tsbZoomIn,
            this.tsbFit,
            this.tsbActual,
            this.sepZoom,
            this.tsbPrev,
            this.tsbNext,
            this.tslPage,
            this.sepClose,
            this.tsbClose});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(1104, 34);
            this.toolStrip1.TabIndex = 0;
            // 
            // tsbPrint
            // 
            this.tsbPrint.AutoSize = false;
            this.tsbPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPrint.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.tsbPrint.Name = "tsbPrint";
            this.tsbPrint.Size = new System.Drawing.Size(64, 30);
            this.tsbPrint.Text = "打印";
            this.tsbPrint.ToolTipText = "打印（Enter）";
            this.tsbPrint.Click += new System.EventHandler(this.tsbPrint_Click);
            // 
            // sepPrint
            // 
            this.sepPrint.Name = "sepPrint";
            this.sepPrint.Size = new System.Drawing.Size(6, 30);
            // 
            // tsbPageSetup
            // 
            this.tsbPageSetup.AutoSize = false;
            this.tsbPageSetup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPageSetup.Name = "tsbPageSetup";
            this.tsbPageSetup.Size = new System.Drawing.Size(92, 30);
            this.tsbPageSetup.Text = "页面设置";
            this.tsbPageSetup.ToolTipText = "纸张、方向、页边距（会保留到下次打印）";
            this.tsbPageSetup.Click += new System.EventHandler(this.tsbPageSetup_Click);
            // 
            // sepSetup
            // 
            this.sepSetup.Name = "sepSetup";
            this.sepSetup.Size = new System.Drawing.Size(6, 30);
            // 
            // tsbZoomOut
            // 
            this.tsbZoomOut.AutoSize = false;
            this.tsbZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbZoomOut.Name = "tsbZoomOut";
            this.tsbZoomOut.Size = new System.Drawing.Size(56, 30);
            this.tsbZoomOut.Text = "缩小";
            this.tsbZoomOut.ToolTipText = "缩小预览（Ctrl+滚轮）";
            this.tsbZoomOut.Click += new System.EventHandler(this.tsbZoomOut_Click);
            // 
            // tsbZoomIn
            // 
            this.tsbZoomIn.AutoSize = false;
            this.tsbZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbZoomIn.Name = "tsbZoomIn";
            this.tsbZoomIn.Size = new System.Drawing.Size(56, 30);
            this.tsbZoomIn.Text = "放大";
            this.tsbZoomIn.ToolTipText = "放大预览（Ctrl+滚轮）";
            this.tsbZoomIn.Click += new System.EventHandler(this.tsbZoomIn_Click);
            // 
            // tsbFit
            // 
            this.tsbFit.AutoSize = false;
            this.tsbFit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFit.Name = "tsbFit";
            this.tsbFit.Size = new System.Drawing.Size(56, 30);
            this.tsbFit.Text = "整页";
            this.tsbFit.ToolTipText = "按窗口显示整页（双击预览区也可切换）";
            this.tsbFit.Click += new System.EventHandler(this.tsbFit_Click);
            // 
            // tsbActual
            // 
            this.tsbActual.AutoSize = false;
            this.tsbActual.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbActual.Name = "tsbActual";
            this.tsbActual.Size = new System.Drawing.Size(62, 30);
            this.tsbActual.Text = "100%";
            this.tsbActual.ToolTipText = "按实际大小显示";
            this.tsbActual.Click += new System.EventHandler(this.tsbActual_Click);
            // 
            // sepZoom
            // 
            this.sepZoom.Name = "sepZoom";
            this.sepZoom.Size = new System.Drawing.Size(6, 30);
            // 
            // tsbPrev
            // 
            this.tsbPrev.AutoSize = false;
            this.tsbPrev.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPrev.Name = "tsbPrev";
            this.tsbPrev.Size = new System.Drawing.Size(70, 30);
            this.tsbPrev.Text = "上一页";
            this.tsbPrev.ToolTipText = "上一页（PgUp）";
            this.tsbPrev.Click += new System.EventHandler(this.tsbPrev_Click);
            // 
            // tsbNext
            // 
            this.tsbNext.AutoSize = false;
            this.tsbNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNext.Name = "tsbNext";
            this.tsbNext.Size = new System.Drawing.Size(70, 30);
            this.tsbNext.Text = "下一页";
            this.tsbNext.ToolTipText = "下一页（PgDn）";
            this.tsbNext.Click += new System.EventHandler(this.tsbNext_Click);
            // 
            // tslPage
            // 
            this.tslPage.AutoSize = false;
            this.tslPage.Name = "tslPage";
            this.tslPage.Size = new System.Drawing.Size(132, 29);
            this.tslPage.Text = "第 1 / 1 页";
            this.tslPage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sepClose
            // 
            this.sepClose.Name = "sepClose";
            this.sepClose.Size = new System.Drawing.Size(6, 30);
            // 
            // tsbClose
            // 
            this.tsbClose.AutoSize = false;
            this.tsbClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(56, 30);
            this.tsbClose.Text = "关闭";
            this.tsbClose.ToolTipText = "关闭预览（Esc）";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            // 
            // printPreviewControl1
            // 
            this.printPreviewControl1.AutoZoom = true;
            this.printPreviewControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.printPreviewControl1.Columns = 1;
            this.printPreviewControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.printPreviewControl1.Location = new System.Drawing.Point(0, 34);
            this.printPreviewControl1.Margin = new System.Windows.Forms.Padding(10);
            this.printPreviewControl1.Name = "printPreviewControl1";
            this.printPreviewControl1.Rows = 1;
            this.printPreviewControl1.Size = new System.Drawing.Size(1104, 688);
            this.printPreviewControl1.TabIndex = 1;
            this.printPreviewControl1.UseAntiAlias = true;
            this.printPreviewControl1.Zoom = 1D;
            this.printPreviewControl1.DoubleClick += new System.EventHandler(this.printPreviewControl1_DoubleClick);
            this.printPreviewControl1.MouseEnter += new System.EventHandler(this.printPreviewControl1_MouseEnter);
            this.printPreviewControl1.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.printPreviewControl1_MouseWheel);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslHint});
            this.statusStrip1.Location = new System.Drawing.Point(0, 722);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1104, 26);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 2;
            // 
            // tslHint
            // 
            this.tslHint.Name = "tslHint";
            this.tslHint.Size = new System.Drawing.Size(0, 20);
            this.tslHint.Text = "滚轮翻页 · Ctrl+滚轮缩放 · 双击切换整页/100% · Enter 打印 · Esc 关闭";
            // 
            // PrintPreviewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1104, 748);
            this.Controls.Add(this.printPreviewControl1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(720, 520);
            this.Name = "PrintPreviewForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "打印预览";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PrintPreviewForm_KeyDown);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbPrint;
        private System.Windows.Forms.ToolStripSeparator sepPrint;
        private System.Windows.Forms.ToolStripButton tsbPageSetup;
        private System.Windows.Forms.ToolStripSeparator sepSetup;
        private System.Windows.Forms.ToolStripButton tsbZoomOut;
        private System.Windows.Forms.ToolStripButton tsbZoomIn;
        private System.Windows.Forms.ToolStripButton tsbFit;
        private System.Windows.Forms.ToolStripButton tsbActual;
        private System.Windows.Forms.ToolStripSeparator sepZoom;
        private System.Windows.Forms.ToolStripButton tsbPrev;
        private System.Windows.Forms.ToolStripButton tsbNext;
        private System.Windows.Forms.ToolStripLabel tslPage;
        private System.Windows.Forms.ToolStripSeparator sepClose;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.PrintPreviewControl printPreviewControl1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslHint;
    }
}