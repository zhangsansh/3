using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Helper
{
    /// <summary>
    /// 打印中心（打印预览窗体）：把「打印、打印预览、页面设置」合并到一个窗口，一个按钮就能打开。
    ///
    /// 界面在 PrintPreviewForm.Designer.cs 的 InitializeComponent 里定义：
    ///   顶部工具栏 —— 打印、页面设置、缩小、放大、整页、100%、上一页、下一页、页码、关闭；
    ///   中间区域 —— PrintPreviewControl 显示纸张预览；
    ///   底部提示 —— 常用操作说明。
    ///
    /// 操作习惯：
    /// · 滚轮翻页、Ctrl+滚轮缩放、双击在整页/100% 间切换；
    /// · PgUp/PgDn 翻页，Enter 打印，Esc 关闭；
    /// · 页面设置与所选打印机在窗口关闭后依然保留（由 PrintService 回写）。
    ///
    /// 本类只负责「预览 + 打印 + 页面设置」交互，内容怎么画由传入的 PrintDocument 决定
    /// （文本分页、图片等比缩放都在 PrintService 里）。
    /// </summary>
    public partial class PrintPreviewForm : Form
    {
        /// <summary>要预览/打印的文档，由调用方传入（PrintService 创建，含绘制逻辑）。</summary>
        private readonly PrintDocument _document;

        /// <summary>总页数，由 RefreshPageCount 空跑一遍算出来。</summary>
        private int _pageCount = 1;

        /// <summary>当前显示的第一页（0 起），翻页从这里加减。</summary>
        private int _startPage;

        /// <summary>打印中标记，避免重复点击「打印」弹出多个打印对话框。</summary>
        private bool _busy;

        /// <summary>
        /// 设计器专用构造函数：只为让 Visual Studio 能打开窗体设计视图，
        /// 运行时不会用它（此时没有待打印的文档）。
        /// </summary>
        public PrintPreviewForm()
        {
            InitializeComponent();
        }

        /// <summary>正式使用：传入待预览的文档和标题（标题显示在窗体标题栏）。</summary>
        /// <param name="document">含 PrintPage 绘制逻辑的打印文档。</param>
        /// <param name="title">标题，为空时显示「资料」。</param>
        public PrintPreviewForm(PrintDocument document, string title)
            : this()
        {
            _document = document;

            Text = "打印预览 - " + (string.IsNullOrEmpty(title) ? "资料" : title);
            tslHint.Text = "滚轮翻页 · Ctrl+滚轮缩放 · 双击切换整页/100% · Enter 打印 · Esc 关闭";

            // 把文档交给预览控件，控件会自己调用 PrintPage 渲染页面
            printPreviewControl1.Document = _document;

            // 先算一次总页数，用于「第 x / y 页」显示与翻页按钮可用状态
            RefreshPageCount();

            // 指定文档/翻页会让控件退出自动适应，这里重新打开「整页」，默认按窗口显示
            printPreviewControl1.AutoZoom = true;
            UpdatePageLabel();
        }

        /// <summary>预览窗口关闭后，外部可从这里取回用户最后使用的页面设置。</summary>
        public PageSettings ResultPageSettings
        {
            get { return _document == null ? null : _document.DefaultPageSettings; }
        }

        #region 工具栏：打印 / 页面设置

        /// <summary>「打印」按钮。</summary>
        private void tsbPrint_Click(object sender, EventArgs e)
        {
            DoPrint();
        }

        /// <summary>「页面设置」按钮。</summary>
        private void tsbPageSetup_Click(object sender, EventArgs e)
        {
            DoPageSetup();
        }

        /// <summary>「关闭」按钮。</summary>
        private void tsbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>打印流程：检查打印机 → 打印对话框 → 用真实打印控制器输出 → 关闭预览。</summary>
        private void DoPrint()
        {
            if (_busy || _document == null)
            {
                return;
            }

            try
            {
                _busy = true;

                // 本机没装打印机时给中文提示，避免弹英文的「未安装打印机」异常
                if (PrinterSettings.InstalledPrinters.Count == 0)
                {
                    MessageBox.Show(this,
                        "本机没有安装任何打印机，暂时无法打印。\r\n\r\n" +
                        "可以点「关闭」回到资料中心，用「导出」把内容保存成文件；\r\n" +
                        "或者安装打印机（含系统自带的「Microsoft Print to PDF」）后再打印。",
                        "没有可用的打印机", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new PrintDialog())
                {
                    dialog.Document = _document;
                    dialog.UseEXDialog = true;        // 使用系统的「打印」对话框
                    dialog.AllowSomePages = false;    // 整个文档一起打印

                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        // 预览阶段控件用的是预览控制器，正式打印前必须换回真实打印控制器，
                        // 否则会"打印"到预览里，纸上一片空白。
                        _document.PrintController = new PrintControllerWithStatusDialog(
                            new StandardPrintController(), "正在打印……");
                        _document.Print();
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "打印失败：\r\n" + ex.Message, "打印", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _busy = false;
            }
        }

        /// <summary>页面设置：直接改文档的 DefaultPageSettings，确定后重算页数并刷新预览。</summary>
        private void DoPageSetup()
        {
            if (_document == null)
            {
                return;
            }

            try
            {
                using (var dialog = new PageSetupDialog())
                {
                    dialog.Document = _document;
                    dialog.PageSettings = _document.DefaultPageSettings;
                    dialog.AllowMargins = true;
                    dialog.AllowOrientation = true;
                    dialog.AllowPaper = true;
                    dialog.AllowPrinter = true;

                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        _document.DefaultPageSettings = dialog.PageSettings;

                        // 纸张/边距变了，页数和排版都会变，需要重新计算
                        RefreshPageCount();
                        printPreviewControl1.InvalidatePreview();
                        UpdatePageLabel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "页面设置失败：\r\n" + ex.Message, "页面设置", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 用预览控制器空跑一遍文档，得到真实页数（不会输出到打印机）。
        /// 跑完把控制器还原，避免影响后续真正的打印。
        /// </summary>
        private void RefreshPageCount()
        {
            PrintController old = _document.PrintController;
            var counter = new PreviewPrintController();

            try
            {
                _document.PrintController = counter;
                _document.Print();

                PreviewPageInfo[] pages = counter.GetPreviewPageInfo();
                _pageCount = Math.Max(1, pages == null ? 1 : pages.Length);
            }
            catch
            {
                // 没有可用打印机等情况：至少显示 1 页，保证预览不报错
                _pageCount = 1;
            }
            finally
            {
                _document.PrintController = old;
            }

            // 页数变了就回到第一页
            _startPage = 0;
            printPreviewControl1.StartPage = 0;
        }

        #endregion

        #region 工具栏：缩放与翻页

        /// <summary>「缩小」按钮。</summary>
        private void tsbZoomOut_Click(object sender, EventArgs e)
        {
            ZoomBy(0.8);
        }

        /// <summary>「放大」按钮。</summary>
        private void tsbZoomIn_Click(object sender, EventArgs e)
        {
            ZoomBy(1.25);
        }

        /// <summary>「整页」按钮：交给控件自动适应窗口。</summary>
        private void tsbFit_Click(object sender, EventArgs e)
        {
            SetAutoZoom(true);
        }

        /// <summary>「100%」按钮：按实际大小显示。</summary>
        private void tsbActual_Click(object sender, EventArgs e)
        {
            SetZoom(1.0);
        }

        /// <summary>「上一页」按钮。</summary>
        private void tsbPrev_Click(object sender, EventArgs e)
        {
            MovePage(-1);
        }

        /// <summary>「下一页」按钮。</summary>
        private void tsbNext_Click(object sender, EventArgs e)
        {
            MovePage(1);
        }

        /// <summary>按倍数缩放；当前是「整页」模式时以 100% 为基准。</summary>
        private void ZoomBy(double factor)
        {
            double current = printPreviewControl1.AutoZoom ? 1.0 : printPreviewControl1.Zoom;
            SetZoom(current * factor);
        }

        /// <summary>按指定比例显示（同时关闭自动适应），比例限制在 20% ~ 400%。</summary>
        private void SetZoom(double zoom)
        {
            printPreviewControl1.AutoZoom = false;
            printPreviewControl1.Zoom = Math.Max(0.2, Math.Min(4.0, zoom));
            UpdatePageLabel();
        }

        /// <summary>开启/关闭「按窗口适应」。开启后控件自己算缩放比例。</summary>
        private void SetAutoZoom(bool on)
        {
            printPreviewControl1.AutoZoom = on;
            UpdatePageLabel();
        }

        /// <summary>翻页：startPage 是"显示的第一页"，只允许在 0 ~ 总页数-1 之间移动。</summary>
        private void MovePage(int delta)
        {
            int target = _startPage + delta;
            if (target < 0 || target >= _pageCount)
            {
                return;
            }

            _startPage = target;
            printPreviewControl1.StartPage = target;
            UpdatePageLabel();
        }

        /// <summary>刷新「第 x / y 页 · 缩放」文字，并同步翻页按钮的可用状态。</summary>
        private void UpdatePageLabel()
        {
            string zoomText = printPreviewControl1.AutoZoom
                ? "整页"
                : (int)Math.Round(printPreviewControl1.Zoom * 100) + "%";

            tslPage.Text = string.Format("第 {0} / {1} 页 · {2}", _startPage + 1, _pageCount, zoomText);
            tsbPrev.Enabled = _startPage > 0;
            tsbNext.Enabled = _startPage < _pageCount - 1;
        }

        #endregion

        #region 预览区交互

        /// <summary>预览区滚轮：直接滚 = 翻页；按住 Ctrl = 缩放。</summary>
        private void printPreviewControl1_MouseWheel(object sender, MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Control) == Keys.Control)
            {
                ZoomBy(e.Delta > 0 ? 1.25 : 0.8);
                return;
            }

            MovePage(e.Delta > 0 ? -1 : 1);
        }

        /// <summary>双击预览区：在「整页」和「100%」之间切换，看细节很快。</summary>
        private void printPreviewControl1_DoubleClick(object sender, EventArgs e)
        {
            if (printPreviewControl1.AutoZoom)
            {
                SetZoom(1.0);
            }
            else
            {
                SetAutoZoom(true);
            }
        }

        /// <summary>鼠标进入预览区时取得焦点，保证键盘快捷键可用。</summary>
        private void printPreviewControl1_MouseEnter(object sender, EventArgs e)
        {
            printPreviewControl1.Focus();
        }

        /// <summary>窗体级快捷键：Esc 关闭、PgUp/PgDn 翻页、Enter 打印、+/- 缩放。</summary>
        private void PrintPreviewForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    Close();
                    break;
                case Keys.PageUp:
                    MovePage(-1);
                    e.Handled = true;
                    break;
                case Keys.PageDown:
                    MovePage(1);
                    e.Handled = true;
                    break;
                case Keys.Enter:
                    DoPrint();
                    e.Handled = true;
                    break;
                case Keys.Oemplus:
                case Keys.Add:
                    ZoomBy(1.25);
                    break;
                case Keys.OemMinus:
                case Keys.Subtract:
                    ZoomBy(0.8);
                    break;
            }
        }

        #endregion

        /// <summary>
        /// 显示后把窗口夹到当前屏幕工作区内并居中：
        /// 高 DPI（150%）下设计尺寸会被放大、默认位置容易超出台面，
        /// 这里按真实尺寸校正一次；实在放不下就最大化，保证工具栏和底部提示都完整可见。
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Rectangle area = Screen.FromControl(this).WorkingArea;
            if (Width > area.Width - 20 || Height > area.Height - 20)
            {
                WindowState = FormWindowState.Maximized;
                return;
            }

            int width = Math.Min(Width, area.Width - 20);
            int height = Math.Min(Height, area.Height - 20);
            Bounds = new Rectangle(
                area.Left + (area.Width - width) / 2,
                area.Top + (area.Height - height) / 2,
                width,
                height);
        }
    }
}