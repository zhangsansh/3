using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Helper;

namespace WindowsFormsApp1.IntroductionPages
{
    /// <summary>
    /// 资料中心（普通页面）：
    /// 1. 左侧 splitContainer1.Panel1 —— 标题、项目简介按钮、搜索框、文件列表（File 目录下的文档与图片）、底部统计；
    /// 2. 右侧 splitContainer1.Panel2 —— 工具栏、查看区（文字 / 图片 / PDF / 提示文字）、状态栏；
    /// 3. 工具栏提供打开、打印/预览（打印中心）、缩放、查找、复制、导出、刷新；
    /// 4. 左侧「项目简介」按钮在右侧显示项目简介、功能模块、版本与支持的功能。
    ///
    /// 说明：扫描目录、读取文档、打印、PDF 渲染等具体逻辑都写在 Helper 项目的 Document 帮助类里，
    /// 本类只负责界面事件与视图切换，方便单独维护和复用。
    /// </summary>
    public partial class IntroductionPageUC : UserControl
    {
        // ---------- 目录数据 ----------

        /// <summary>当前扫描到的全部文件（未过滤）。</summary>
        private List<DocumentItem> _items = new List<DocumentItem>();

        /// <summary>右侧当前正在显示的文件；显示项目简介时为 null。</summary>
        private DocumentItem _current;

        /// <summary>右侧当前显示的是不是「项目简介」（影响打印标题、导出文件名）。</summary>
        private bool _showingIntro;

        /// <summary>正在重建列表：此时要屏蔽 SelectedIndexChanged，避免逐行选中触发反复加载。</summary>
        private bool _rebuilding;

        // ---------- 图片/PDF 视图状态 ----------

        /// <summary>当前显示的位图（普通图片，或 PDF 渲染出来的某一页）。</summary>
        private Image _currentImage;

        /// <summary>当前缩放比例，1 = 原始大小。</summary>
        private float _zoom = 1f;

        /// <summary>是否处于「适应窗口」模式：容器大小变化时自动重新计算缩放。</summary>
        private bool _fitMode = true;

        /// <summary>是否正在拖动平移。</summary>
        private bool _panning;

        /// <summary>拖动开始时的鼠标屏幕坐标。</summary>
        private Point _panStartCursor;

        /// <summary>拖动开始时的滚动条位置。</summary>
        private Point _panStartScroll;

        // ---------- PDF 状态 ----------

        /// <summary>打开的 PDF 文档；非 PDF 时为 null（也用来判断当前是不是 PDF 模式）。</summary>
        private PdfViewer _pdfDocument;

        /// <summary>PDF 对应的列表项，用于状态栏显示文件名。</summary>
        private DocumentItem _pdfItem;

        /// <summary>PDF 当前页码，从 1 开始。</summary>
        private int _pdfPage = 1;

        /// <summary>正在渲染某一页：期间忽略翻页请求，避免并发渲染。</summary>
        private bool _rendering;

        /// <summary>打印服务（保存页面设置，多次打印沿用）。</summary>
        private readonly PrintService _printer = new PrintService();

        /// <summary>构造：初始化控件 → 绑定事件 → 扫描目录。</summary>
        public IntroductionPageUC()
        {
            LogHelper.Info("[资料中心] 开始构造");
            InitializeComponent();
            HookEvents();
            ReloadCatalog();
            LogHelper.Info("[资料中心] 构造完成");
        }

        #region 事件绑定

        /// <summary>
        /// 统一在这里绑定控件事件，Designer 里不再挂事件，方便查看全部交互入口。
        /// </summary>
        private void HookEvents()
        {
            // 搜索框的提示文字要浮在输入框上面
            lblSearchTip.BringToFront();

            btnProjectIntro.Click += (s, e) => ShowProjectIntro();            // 项目简介
            txtSearch.TextChanged += (s, e) => OnSearchChanged();             // 关键字过滤
            listView1.SelectedIndexChanged += (s, e) => OnListItemSelected(); // 选中文件 → 右侧显示
            listView1.MouseDoubleClick += (s, e) => OpenExternal();           // 双击用系统程序打开

            // 工具栏
            tsbOpen.Click += (s, e) => OpenExternal();
            // 打印、打印预览、页面设置已合并成一个「打印」按钮 → 打开打印中心
            tsbPrint.Click += (s, e) => DoPrint();
            tsbZoomIn.Click += (s, e) => ZoomBy(1.25f);       // 放大
            tsbZoomOut.Click += (s, e) => ZoomBy(0.8f);       // 缩小
            tsbFit.Click += (s, e) => FitImage();             // 适应窗口
            tsbActual.Click += (s, e) => SetZoom(1f, false);  // 1:1
            tsbPrev.Click += (s, e) => StepItemOrPage(-1);    // 上一项 / 上一页
            tsbNext.Click += (s, e) => StepItemOrPage(1);     // 下一项 / 下一页
            tsbFind.Click += (s, e) => RunFind();             // 查找高亮

            // 查找框里按回车直接查找
            tstbFind.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    RunFind();
                }
            };

            tsbCopy.Click += (s, e) => CopyCurrent();       // 复制正文 / 路径
            tsbExport.Click += (s, e) => ExportCurrent();   // 导出图片 / 文本
            tsbRefresh.Click += (s, e) => ReloadCatalog();  // 重新扫描目录

            // 图片：滚轮缩放、左键拖动平移、双击适应窗口
            pictureBox1.MouseWheel += Picture_MouseWheel;
            pictureBox1.MouseDown += Picture_MouseDown;
            pictureBox1.MouseMove += Picture_MouseMove;
            pictureBox1.MouseUp += Picture_MouseUp;
            pictureBox1.DoubleClick += (s, e) => FitImage();

            // 容器大小变化时，如果处于「适应窗口」模式就重新排版
            panelImage.Resize += (s, e) =>
            {
                if (_fitMode)
                {
                    FitImage();
                }
            };
        }

        #endregion

        #region 目录与列表

        /// <summary>重新扫描 File 目录并刷新列表（工具栏「刷新」、F5、构造时调用）。</summary>
        private void ReloadCatalog()
        {
            string root = DocumentCatalog.DefaultRoot;

            // 目录不存在时给出明确提示，而不是显示空白
            if (!Directory.Exists(root))
            {
                _items = new List<DocumentItem>();
                FillList(string.Empty);
                ShowMessage("未找到资料目录：\r\n" + root + "\r\n\r\n请把文档或图片放入该目录后点工具栏「刷新」。");
                SetStatus("目录不存在：" + root);
                return;
            }

            _items = DocumentCatalog.Scan(root);
            LogHelper.Info("[资料中心] 扫描到 " + _items.Count + " 个文件：" + root);

            FillList(txtSearch.Text);   // 刷新时保留当前搜索关键字
            SetStatus("资料目录：" + root);
        }

        /// <summary>搜索框内容变化：切换提示文字显示状态，并按关键字过滤列表。</summary>
        private void OnSearchChanged()
        {
            // 空且没焦点时才显示"输入名称筛选..."的提示
            lblSearchTip.Visible = txtSearch.Text.Length == 0 && !txtSearch.Focused;
            FillList(txtSearch.Text);
        }

        /// <summary>
        /// 按关键字填充列表：名称包含关键字的才显示（不区分大小写）；
        /// 填充期间用 _rebuilding 屏蔽选中事件，结束时统一处理空结果提示。
        /// </summary>
        private void FillList(string keyword)
        {
            _rebuilding = true;
            listView1.BeginUpdate();
            listView1.Items.Clear();

            string key = (keyword ?? string.Empty).Trim();
            List<DocumentItem> shown = key.Length == 0
                ? _items
                : _items.Where(i => i.Name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            foreach (DocumentItem item in shown)
            {
                // 一行四列：名称 / 类型 / 大小 / 修改时间；整条数据挂到 Tag 上
                var row = new ListViewItem(item.Name);
                row.SubItems.Add(item.KindText);
                row.SubItems.Add(item.SizeText);
                row.SubItems.Add(item.Modified.ToString("yyyy-MM-dd HH:mm"));
                row.Tag = item;
                row.ToolTipText = item.FullPath;   // 鼠标悬停显示完整路径
                listView1.Items.Add(row);
            }

            listView1.EndUpdate();
            _rebuilding = false;

            // 底部统计：文档（非图片）+ 图片
            int docs = _items.Count(i => i.Kind != DocumentKind.Image);
            int images = _items.Count(i => i.Kind == DocumentKind.Image);
            lblCount.Text = string.Format("共 {0} 个文件（文档 {1} · 图片 {2}）", _items.Count, docs, images);

            // 有结果时默认选中第一行；无结果时按情况提示
            if (shown.Count > 0)
            {
                if (listView1.SelectedItems.Count == 0 && listView1.Items.Count > 0)
                {
                    listView1.Items[0].Selected = true;
                }
            }
            else if (key.Length > 0)
            {
                ShowMessage("没有匹配的文件：「" + key + "」");
            }
            else
            {
                ShowMessage("该目录下没有可显示的文档或图片。");
            }
        }

        /// <summary>列表选中项变化：取出 Tag 里的文件信息，交给 ShowItem 分派显示。</summary>
        private void OnListItemSelected()
        {
            // 重建列表过程中的选中事件要忽略
            if (_rebuilding || listView1.SelectedItems.Count == 0)
            {
                return;
            }

            var item = listView1.SelectedItems[0].Tag as DocumentItem;
            LogHelper.Info("[资料中心] 选中：" + (item == null ? "null" : item.Name));
            if (item != null)
            {
                ShowItem(item);
            }
        }

        /// <summary>PDF 模式下翻页，其他模式切换左侧条目。</summary>
        private void StepItemOrPage(int delta)
        {
            // PDF 正在显示时，「上一项/下一项」理解为上一页/下一页
            if (_pdfDocument != null && panelImage.Visible)
            {
                StepPage(delta);
                return;
            }
            MoveSelection(delta);
        }

        /// <summary>切换左侧列表的选中项（会连带触发 SelectedIndexChanged 完成右侧刷新）。</summary>
        private void MoveSelection(int delta)
        {
            if (listView1.Items.Count == 0)
            {
                return;
            }

            int index = listView1.SelectedIndices.Count > 0 ? listView1.SelectedIndices[0] : 0;
            index = Math.Max(0, Math.Min(listView1.Items.Count - 1, index + delta));
            listView1.Items[index].Selected = true;
            listView1.Items[index].Focused = true;
            listView1.EnsureVisible(index);   // 滚动到可见位置
        }

        #endregion

        #region 显示

        /// <summary>按文件类型分派到对应的显示方法：图片 / PDF / 文本（Word）/ 其它。</summary>
        private void ShowItem(DocumentItem item)
        {
            _current = item;
            _showingIntro = false;

            try
            {
                switch (item.Kind)
                {
                    case DocumentKind.Image:
                        ShowImage(item);
                        break;
                    case DocumentKind.Pdf:
                        ShowPdf(item);
                        break;
                    case DocumentKind.Text:
                    case DocumentKind.Word:
                        ShowTextItem(item);
                        break;
                    default:
                        // 不支持内嵌查看的类型，提示改用系统程序打开
                        ShowMessage("该类型的文件暂不支持内嵌查看：\r\n" + item.Name + "\r\n\r\n可以点工具栏「打开」用系统程序查看。");
                        SetStatus(item.Name + " · " + item.SizeText);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("打开失败：" + ex.Message + "\r\n\r\n" + item.FullPath);
                SetStatus("打开失败：" + item.Name);
            }
        }

        /// <summary>显示文本类文件（.txt / .docx 提取正文），提取不到时提示用原程序打开。</summary>
        private void ShowTextItem(DocumentItem item)
        {
            string text = DocumentReader.ReadPreviewText(item.FullPath, item.Kind);

            if (string.IsNullOrEmpty(text))
            {
                // 旧版 .doc、扫描件、加密文档都可能提取不到文字
                string hint = item.Kind == DocumentKind.Word
                    ? "这篇 Word 无法提取文字（可能是旧版 .doc 或扫描件），请点「打开」用 Word 查看原件。"
                    : "文件内容为空，或编码无法识别。";
                ShowMessage(hint + "\r\n\r\n" + item.Name);
                SetStatus(item.Name + " · " + item.SizeText);
                return;
            }

            // Word 提取的是纯文字，版式会丢失，这里加一句说明
            if (item.Kind == DocumentKind.Word)
            {
                text = "※ 以下文字由 Word 文档提取，版式以原文档为准，需要原样查看请点「打开」。\r\n\r\n" + text;
            }

            ShowText(text);
            SetStatus(item.Name + " · " + item.SizeText + " · " + item.Modified.ToString("yyyy-MM-dd HH:mm"));
        }

        /// <summary>显示项目简介：功能模块、版本、支持的功能等（文本来自 Helper.ProjectIntro）。</summary>
        private void ShowProjectIntro()
        {
            _current = null;          // 简介不对应具体文件
            _showingIntro = true;
            ShowText(ProjectIntro.BuildText());
            SetStatus("项目简介 · 焊接机上位机系统 v" + ProjectIntro.Version);
        }

        /// <summary>切换到文本视图：关闭 PDF/图片占用的资源，把文字塞进 RichTextBox。</summary>
        private void ShowText(string text)
        {
            ClosePdf();
            CloseImage();
            panelImage.Visible = false;
            panelPdf.Visible = false;
            lblInfo.Visible = false;

            richTextBox1.Text = text;
            richTextBox1.Select(0, 0);
            richTextBox1.ScrollToCaret();   // 回到开头
            panelText.Visible = true;
        }

        /// <summary>显示图片：读成内存位图（不锁文件），默认适应窗口。</summary>
        private void ShowImage(DocumentItem item)
        {
            ClosePdf();
            panelText.Visible = false;
            panelPdf.Visible = false;
            lblInfo.Visible = false;

            CloseImage();

            // 用 FileShare.ReadWrite 打开，图片被其它程序占用时也能读
            using (var stream = new FileStream(item.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image source = Image.FromStream(stream))
            {
                // 复制一份，避免流关闭后图片不可用
                _currentImage = new Bitmap(source);
            }

            pictureBox1.Image = _currentImage;
            panelImage.Visible = true;
            _fitMode = true;
            FitImage();

            SetStatus(item.Name + " · " + _currentImage.Width + " × " + _currentImage.Height + " px · 滚轮缩放，拖动平移");
        }

        /// <summary>
        /// 显示 PDF：用 Helper.PdfViewer（WinRT Windows.Data.Pdf）把第 1 页渲染成位图，
        /// 之后复用图片的缩放/平移/翻页逻辑。渲染期间先显示"正在渲染 PDF……"。
        /// 渲染失败时提示并用系统默认程序打开，避免整个文件打不开。
        /// </summary>
        private async void ShowPdf(DocumentItem item)
        {
            CloseImage();
            ClosePdf();

            panelText.Visible = false;
            panelImage.Visible = false;
            lblInfo.Visible = false;

            _pdfItem = item;
            _pdfPage = 1;
            _rendering = true;
            ShowMessage("正在渲染 PDF……\r\n" + item.Name);
            SetStatus(item.Name + " · " + item.SizeText + " · 正在渲染 PDF……");

            try
            {
                LogHelper.Info("[资料中心] 渲染 PDF：" + item.FullPath);

                _pdfDocument = await PdfViewer.OpenAsync(item.FullPath);
                SyncPageButtons();   // 打开成功后按钮改成「上一页/下一页」

                Bitmap page = await RenderPageAsync(_pdfPage);
                _rendering = false;

                _currentImage = page;
                pictureBox1.Image = page;
                lblInfo.Visible = false;
                panelImage.Visible = true;
                _fitMode = true;
                FitImage();

                SetStatus(item.Name + " · " + item.SizeText + " · 第 " + _pdfPage + " / " + _pdfDocument.PageCount + " 页");
            }
            catch (Exception ex)
            {
                _rendering = false;
                LogHelper.Warn("[资料中心] PDF 渲染失败：" + ex.Message);
                ClosePdf();

                ShowMessage("无法显示这个 PDF：\r\n" + ex.Message + "\r\n\r\n可以点工具栏「打开」用系统程序查看。");
                SetStatus(item.Name + " · " + item.SizeText + " · 渲染失败");

                // 内嵌渲染失败时，问一下是否改用系统 PDF 程序打开
                DialogResult choice = MessageBox.Show(this,
                    "无法在页面内显示这个 PDF：\r\n" + ex.Message + "\r\n\r\n是否用系统默认程序打开？",
                    "PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (choice == DialogResult.Yes)
                {
                    OpenExternal();
                }
            }
        }

        /// <summary>按窗口宽度的两倍渲染一页，保证放大后依然清晰。</summary>
        private System.Threading.Tasks.Task<Bitmap> RenderPageAsync(int pageNumber)
        {
            int width = Math.Max(800, panelImage.ClientSize.Width * 2);
            return _pdfDocument.RenderAsync(pageNumber, width);
        }

        /// <summary>PDF 模式下翻页：渲染目标页并替换 pictureBox1 的位图。</summary>
        private async void StepPage(int delta)
        {
            // 没打开 PDF、正在渲染、或当前不是图片视图时不处理
            if (_pdfDocument == null || _rendering || !panelImage.Visible)
            {
                return;
            }

            int target = _pdfPage + delta;
            if (target < 1 || target > _pdfDocument.PageCount)
            {
                SetStatus(target < 1 ? "已经是第一页" : "已经是最后一页");
                return;
            }

            _rendering = true;
            SetStatus("正在渲染第 " + target + " 页……");

            try
            {
                Bitmap page = await RenderPageAsync(target);
                _pdfPage = target;

                // 换页前释放上一页的位图，避免内存越用越大
                if (_currentImage != null)
                {
                    pictureBox1.Image = null;
                    _currentImage.Dispose();
                }

                _currentImage = page;
                pictureBox1.Image = page;
                _fitMode = true;
                FitImage();
                SetStatus((_pdfItem != null ? _pdfItem.Name : "PDF") + " · 第 " + _pdfPage + " / " + _pdfDocument.PageCount + " 页");
            }
            catch (Exception ex)
            {
                SetStatus("第 " + target + " 页渲染失败：" + ex.Message);
            }
            finally
            {
                _rendering = false;
            }
        }

        /// <summary>在右侧显示一段提示文字（不支持的类型、空目录、渲染失败等场景）。</summary>
        private void ShowMessage(string message)
        {
            ClosePdf();
            CloseImage();
            panelText.Visible = false;
            panelImage.Visible = false;
            panelPdf.Visible = false;
            lblInfo.Text = message;
            lblInfo.Visible = true;
        }

        /// <summary>关闭 PDF 文档并释放资源，同时把翻页按钮恢复成「上一项/下一项」。</summary>
        private void ClosePdf()
        {
            if (_pdfDocument != null)
            {
                try { _pdfDocument.Dispose(); }
                catch { }   // 释放失败不影响界面
                _pdfDocument = null;
            }
            _pdfItem = null;
            _pdfPage = 1;
            SyncPageButtons();
        }

        /// <summary>PDF 模式下把「上一项/下一项」改成「上一页/下一页」。</summary>
        private void SyncPageButtons()
        {
            bool isPdf = _pdfDocument != null;
            tsbPrev.Text = isPdf ? "上一页" : "上一项";
            tsbNext.Text = isPdf ? "下一页" : "下一项";
            tsbPrev.ToolTipText = isPdf ? "上一页（←）" : "上一份资料（←）";
            tsbNext.ToolTipText = isPdf ? "下一页（→）" : "下一份资料（→）";
        }

        /// <summary>释放当前显示的位图（图片或 PDF 页）。</summary>
        private void CloseImage()
        {
            if (_currentImage != null)
            {
                pictureBox1.Image = null;
                _currentImage.Dispose();
                _currentImage = null;
            }
        }

        /// <summary>写状态栏：左边文件名信息，右边缩放比例（可选）。</summary>
        private void SetStatus(string fileInfo, string zoomInfo = null)
        {
            tslFile.Text = fileInfo ?? string.Empty;
            tslZoom.Text = zoomInfo ?? string.Empty;
        }

        #endregion

        #region 图片缩放与平移

        /// <summary>适应窗口：按容器可用区域等比缩放，最大不超过 100%（小图不放大）。</summary>
        private void FitImage()
        {
            if (_currentImage == null)
            {
                return;
            }

            Size area = panelImage.ClientSize;
            if (area.Width <= 20 || area.Height <= 20)
            {
                return;   // 容器还没布局好，等 Resize 再算
            }

            float scale = Math.Min((float)area.Width / _currentImage.Width, (float)area.Height / _currentImage.Height);
            if (scale > 1f)
            {
                scale = 1f;
            }

            SetZoom(scale, true);
        }

        /// <summary>按倍数缩放（工具栏放大/缩小按钮）。</summary>
        private void ZoomBy(float factor)
        {
            if (_currentImage == null)
            {
                return;
            }
            SetZoom(_zoom * factor, false);
        }

        /// <summary>设置缩放比例并重新排版；fitMode 表示这次缩放是否属于「适应窗口」。</summary>
        private void SetZoom(float zoom, bool fitMode)
        {
            if (_currentImage == null)
            {
                return;
            }

            // 限制在 10% ~ 800%，避免缩到看不见或撑爆内存
            _zoom = Math.Max(0.1f, Math.Min(8f, zoom));
            _fitMode = fitMode;
            LayoutImage();
        }

        /// <summary>按当前缩放比设置 pictureBox1 的尺寸并居中显示（超出容器时由 AutoScroll 提供滚动）。</summary>
        private void LayoutImage()
        {
            if (_currentImage == null)
            {
                return;
            }

            int width = Math.Max(1, (int)Math.Round(_currentImage.Width * _zoom));
            int height = Math.Max(1, (int)Math.Round(_currentImage.Height * _zoom));

            pictureBox1.Size = new Size(width, height);
            pictureBox1.Location = new Point(
                Math.Max(0, (panelImage.ClientSize.Width - width) / 2),
                Math.Max(0, (panelImage.ClientSize.Height - height) / 2));

            tslZoom.Text = ((int)Math.Round(_zoom * 100)) + "%";
        }

        /// <summary>图片上滚动滚轮：放大 / 缩小（每次 10%）。</summary>
        private void Picture_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_currentImage == null)
            {
                return;
            }

            SetZoom(e.Delta > 0 ? _zoom * 1.1f : _zoom / 1.1f, false);

            // 标记已处理，避免容器再滚动一次
            if (e is HandledMouseEventArgs)
            {
                ((HandledMouseEventArgs)e).Handled = true;
            }
        }

        /// <summary>左键按下：记录起点，进入拖动平移状态。</summary>
        private void Picture_MouseDown(object sender, MouseEventArgs e)
        {
            if (_currentImage == null || e.Button != MouseButtons.Left)
            {
                return;
            }

            _panning = true;
            _panStartCursor = Cursor.Position;
            _panStartScroll = panelImage.AutoScrollPosition;
            pictureBox1.Cursor = Cursors.Hand;
        }

        /// <summary>拖动中：按鼠标位移反向调整滚动位置，实现"抓住图片拖"的效果。</summary>
        private void Picture_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_panning)
            {
                return;
            }

            Point now = Cursor.Position;
            int x = Math.Max(0, _panStartScroll.X - (now.X - _panStartCursor.X));
            int y = Math.Max(0, _panStartScroll.Y - (now.Y - _panStartCursor.Y));
            panelImage.AutoScrollPosition = new Point(x, y);
        }

        /// <summary>松开鼠标：结束平移，恢复默认光标。</summary>
        private void Picture_MouseUp(object sender, MouseEventArgs e)
        {
            _panning = false;
            pictureBox1.Cursor = Cursors.Default;
        }

        #endregion

        #region 工具栏功能

        /// <summary>用系统默认程序打开当前文件（工具栏「打开」、双击列表项、Ctrl+O）。</summary>
        private void OpenExternal()
        {
            if (_current == null || !File.Exists(_current.FullPath))
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(_current.FullPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "无法打开该文件：\r\n" + ex.Message, "打开", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 打印（统一入口）：文本、图片、PDF 都走这里。
        /// 文本与图片直接打开「打印中心」——预览、打印、页面设置都在同一个窗口里；
        /// PDF 因为是逐页渲染的图片，先问一下是只打当前页（可预览），还是交给系统程序打整份文件。
        /// </summary>
        private void DoPrint()
        {
            try
            {
                // 1. 文本（Word 提取正文、项目简介）
                if (panelText.Visible)
                {
                    _printer.ShowPrintCenter(_showingIntro ? "项目简介" : CurrentName(), richTextBox1.Text, this);
                    return;
                }

                // 2. 图片 / PDF 当前页
                if (panelImage.Visible && _currentImage != null)
                {
                    // PDF 只能拿到"当前页"的位图，整份打印需要交给系统程序
                    if (_pdfDocument != null)
                    {
                        DialogResult choice = MessageBox.Show(this,
                            string.Format("这是一个 PDF（共 {0} 页）。要如何打印？\r\n\r\n", _pdfDocument.PageCount) +
                            string.Format("「是」打印当前第 {0} 页，可先预览；\r\n", _pdfPage) +
                            "「否」调用系统 PDF 程序打印整份文件；\r\n" +
                            "「取消」不打印。",
                            "打印 PDF", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                        if (choice == DialogResult.Cancel)
                        {
                            return;
                        }

                        if (choice == DialogResult.No)
                        {
                            PrintByShell();
                            return;
                        }
                    }

                    _printer.ShowPrintCenter(CurrentName(), _currentImage, this);
                    return;
                }

                // 3. 其它类型（如 .docx/.txt 没有内嵌预览）交给系统程序打印
                if (_current != null)
                {
                    PrintByShell();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "打印失败：\r\n" + ex.Message, "打印", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>调用文件关联程序的 print 动作打印（PDF / Word 原件）。</summary>
        private void PrintByShell()
        {
            if (_current == null)
            {
                return;
            }

            string error;
            if (!PrintService.PrintByShell(_current.FullPath, out error))
            {
                MessageBox.Show(this, "无法调用系统打印：" + error + "\r\n\r\n可以点「打开」后在原程序中打印。", "打印", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>在文字视图中查找关键字并高亮全部匹配项（仅文字视图有效）。</summary>
        private void RunFind()
        {
            string term = (tstbFind.Text ?? string.Empty).Trim();
            if (term.Length == 0)
            {
                tstbFind.Focus();
                return;
            }

            if (!panelText.Visible)
            {
                MessageBox.Show(this, "查找只在文字内容上有效，请先选择文档或项目简介。", "查找", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int count = TextHighlighter.HighlightAll(richTextBox1, term, Color.Yellow);

            // 状态栏反馈命中数量，第二个参数沿用当前缩放文字
            SetStatus(count > 0
                ? string.Format("已高亮 {0} 处「{1}」", count, term)
                : string.Format("没有找到「{0}」", term), tslZoom.Text);
        }

        /// <summary>
        /// 复制：文字视图复制选中的文字（没选中则复制全部）；
        /// 其它视图复制当前文件的完整路径，方便贴到资源管理器或别处。
        /// </summary>
        private void CopyCurrent()
        {
            try
            {
                if (panelText.Visible && richTextBox1.TextLength > 0)
                {
                    string text = richTextBox1.SelectionLength > 0 ? richTextBox1.SelectedText : richTextBox1.Text;
                    Clipboard.SetText(text);
                    SetStatus("已复制 " + text.Length + " 个字符");
                    return;
                }

                if (_current != null)
                {
                    Clipboard.SetText(_current.FullPath);
                    SetStatus("已复制路径：" + _current.FullPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "复制失败：\r\n" + ex.Message, "复制", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 导出：图片视图导出 PNG/JPEG（PDF 导出当前页）；
        /// 文字视图导出 UTF-8 文本。
        /// </summary>
        private void ExportCurrent()
        {
            // 1. 图片 / PDF 当前页 → 图片文件
            if (panelImage.Visible && _currentImage != null)
            {
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "PNG 图片|*.png|JPEG 图片|*.jpg";
                    dialog.FileName = Path.GetFileNameWithoutExtension(CurrentName());
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    try
                    {
                        // 按选择的筛选器决定格式
                        ImageFormat format = dialog.FilterIndex == 2 ? System.Drawing.Imaging.ImageFormat.Jpeg : System.Drawing.Imaging.ImageFormat.Png;
                        using (Image copy = (Image)_currentImage.Clone())
                        {
                            copy.Save(dialog.FileName, format);
                        }
                        SetStatus("已导出图片：" + dialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "导出失败：\r\n" + ex.Message, "导出", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                return;
            }

            // 2. 文字 → .txt
            if (panelText.Visible && richTextBox1.TextLength > 0)
            {
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "文本文件|*.txt";
                    dialog.FileName = (_showingIntro ? "项目简介" : Path.GetFileNameWithoutExtension(CurrentName())) + ".txt";
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    try
                    {
                        File.WriteAllText(dialog.FileName, richTextBox1.Text, System.Text.Encoding.UTF8);
                        SetStatus("已导出文本：" + dialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "导出失败：\r\n" + ex.Message, "导出", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        /// <summary>取当前文件名，用于打印标题、导出默认文件名；显示项目简介时退化为"资料"。</summary>
        private string CurrentName()
        {
            return _current != null ? _current.Name : "资料";
        }

        #endregion

        #region 快捷键

        /// <summary>
        /// 页面级快捷键：
        /// Ctrl+P / Ctrl+Shift+P 打印中心，Ctrl+O 打开，Ctrl+F 查找，F5 刷新，
        /// 文字视图外按 ←/→ 切换上一项/下一项（PDF 时即上一页/下一页）。
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 输入框里按方向键要移动光标，不能拦截
            bool inEditor = txtSearch.Focused || tstbFind.Focused;

            switch (keyData)
            {
                case Keys.Control | Keys.P:
                case Keys.Control | Keys.Shift | Keys.P:
                    // 打印、预览、页面设置都在打印中心里，两个快捷键都直接打开它
                    DoPrint();
                    return true;
                case Keys.Control | Keys.O:
                    OpenExternal();
                    return true;
                case Keys.Control | Keys.F:
                    tstbFind.Focus();
                    tstbFind.SelectAll();
                    return true;
                case Keys.F5:
                    ReloadCatalog();
                    return true;
                case Keys.Left:
                    if (!inEditor) { StepItemOrPage(-1); return true; }
                    break;
                case Keys.Right:
                    if (!inEditor) { StepItemOrPage(1); return true; }
                    break;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion
    }
}