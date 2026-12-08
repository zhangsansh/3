using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Helper;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 资料中心（普通页面）：左侧列出 File 目录下的文档与图片，点击在右侧查看；
    /// 工具栏提供打开、打印、预览、页面设置、缩放、查找、复制、导出、刷新；
    /// 左侧「项目简介」按钮在右侧显示项目简介、功能、版本与支持的功能。
    /// 具体逻辑全部在 Helper 项目的 Document 帮助类中，本类只做界面调用。
    /// </summary>
    public partial class IntroductionPageUC : UserControl
    {
        private List<DocumentItem> _items = new List<DocumentItem>();
        private DocumentItem _current;
        private bool _showingIntro;
        private bool _rebuilding;

        private Image _currentImage;
        private float _zoom = 1f;
        private bool _fitMode = true;
        private bool _panning;
        private Point _panStartCursor;
        private Point _panStartScroll;

        private PdfViewer _pdfDocument;
        private DocumentItem _pdfItem;
        private int _pdfPage = 1;
        private bool _rendering;
        private readonly PrintService _printer = new PrintService();

        public IntroductionPageUC()
        {
            LogHelper.Info("[资料中心] 开始构造");
            InitializeComponent();
            HookEvents();
            ReloadCatalog();
            LogHelper.Info("[资料中心] 构造完成");
        }

        #region 事件绑定

        private void HookEvents()
        {
            lblSearchTip.BringToFront();
            btnProjectIntro.Click += (s, e) => ShowProjectIntro();
            txtSearch.TextChanged += (s, e) => OnSearchChanged();
            listView1.SelectedIndexChanged += (s, e) => OnListItemSelected();
            listView1.MouseDoubleClick += (s, e) => OpenExternal();

            tsbOpen.Click += (s, e) => OpenExternal();
            tsbPrint.Click += (s, e) => DoPrint();
            tsbPreview.Click += (s, e) => DoPreview();
            tsbPageSetup.Click += (s, e) => DoPageSetup();
            tsbZoomIn.Click += (s, e) => ZoomBy(1.25f);
            tsbZoomOut.Click += (s, e) => ZoomBy(0.8f);
            tsbFit.Click += (s, e) => FitImage();
            tsbActual.Click += (s, e) => SetZoom(1f, false);
            tsbPrev.Click += (s, e) => StepItemOrPage(-1);
            tsbNext.Click += (s, e) => StepItemOrPage(1);
            tsbFind.Click += (s, e) => RunFind();
            tstbFind.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    RunFind();
                }
            };
            tsbCopy.Click += (s, e) => CopyCurrent();
            tsbExport.Click += (s, e) => ExportCurrent();
            tsbRefresh.Click += (s, e) => ReloadCatalog();

            pictureBox1.MouseWheel += Picture_MouseWheel;
            pictureBox1.MouseDown += Picture_MouseDown;
            pictureBox1.MouseMove += Picture_MouseMove;
            pictureBox1.MouseUp += Picture_MouseUp;
            pictureBox1.DoubleClick += (s, e) => FitImage();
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

        /// <summary>重新扫描 File 目录并刷新列表。</summary>
        private void ReloadCatalog()
        {
            string root = DocumentCatalog.DefaultRoot;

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
            FillList(txtSearch.Text);
            SetStatus("资料目录：" + root);
        }

        private void OnSearchChanged()
        {
            lblSearchTip.Visible = txtSearch.Text.Length == 0 && !txtSearch.Focused;
            FillList(txtSearch.Text);
        }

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
                var row = new ListViewItem(item.Name);
                row.SubItems.Add(item.KindText);
                row.SubItems.Add(item.SizeText);
                row.SubItems.Add(item.Modified.ToString("yyyy-MM-dd HH:mm"));
                row.Tag = item;
                row.ToolTipText = item.FullPath;
                listView1.Items.Add(row);
            }

            listView1.EndUpdate();
            _rebuilding = false;

            int docs = _items.Count(i => i.Kind != DocumentKind.Image);
            int images = _items.Count(i => i.Kind == DocumentKind.Image);
            lblCount.Text = string.Format("共 {0} 个文件（文档 {1} · 图片 {2}）", _items.Count, docs, images);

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

        private void OnListItemSelected()
        {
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
            if (_pdfDocument != null && panelImage.Visible)
            {
                StepPage(delta);
                return;
            }
            MoveSelection(delta);
        }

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
            listView1.EnsureVisible(index);
        }

        #endregion

        #region 显示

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

        private void ShowTextItem(DocumentItem item)
        {
            string text = DocumentReader.ReadPreviewText(item.FullPath, item.Kind);

            if (string.IsNullOrEmpty(text))
            {
                string hint = item.Kind == DocumentKind.Word
                    ? "这篇 Word 无法提取文字（可能是旧版 .doc 或扫描件），请点「打开」用 Word 查看原件。"
                    : "文件内容为空，或编码无法识别。";
                ShowMessage(hint + "\r\n\r\n" + item.Name);
                SetStatus(item.Name + " · " + item.SizeText);
                return;
            }

            if (item.Kind == DocumentKind.Word)
            {
                text = "※ 以下文字由 Word 文档提取，版式以原文档为准，需要原样查看请点「打开」。\r\n\r\n" + text;
            }

            ShowText(text);
            SetStatus(item.Name + " · " + item.SizeText + " · " + item.Modified.ToString("yyyy-MM-dd HH:mm"));
        }

        private void ShowProjectIntro()
        {
            _current = null;
            _showingIntro = true;
            ShowText(ProjectIntro.BuildText());
            SetStatus("项目简介 · 焊接机上位机系统 v" + ProjectIntro.Version);
        }

        private void ShowText(string text)
        {
            ClosePdf();
            CloseImage();
            panelImage.Visible = false;
            panelPdf.Visible = false;
            lblInfo.Visible = false;

            richTextBox1.Text = text;
            richTextBox1.Select(0, 0);
            richTextBox1.ScrollToCaret();
            panelText.Visible = true;
        }

        private void ShowImage(DocumentItem item)
        {
            ClosePdf();
            panelText.Visible = false;
            panelPdf.Visible = false;
            lblInfo.Visible = false;

            CloseImage();

            using (var stream = new FileStream(item.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image source = Image.FromStream(stream))
            {
                _currentImage = new Bitmap(source);
            }

            pictureBox1.Image = _currentImage;
            panelImage.Visible = true;
            _fitMode = true;
            FitImage();

            SetStatus(item.Name + " · " + _currentImage.Width + " × " + _currentImage.Height + " px · 滚轮缩放，拖动平移");
        }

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
            _pdfItem = item;
            SetStatus(item.Name + " · " + item.SizeText + " · 正在渲染 PDF……");

            try
            {
                LogHelper.Info("[资料中心] 渲染 PDF：" + item.FullPath);
                _pdfDocument = await PdfViewer.OpenAsync(item.FullPath);
                SyncPageButtons();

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

        /// <summary>PDF 模式下翻页。</summary>
        private async void StepPage(int delta)
        {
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

        private void ClosePdf()
        {
            if (_pdfDocument != null)
            {
                try { _pdfDocument.Dispose(); }
                catch { }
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

        private void CloseImage()
        {
            if (_currentImage != null)
            {
                pictureBox1.Image = null;
                _currentImage.Dispose();
                _currentImage = null;
            }
        }

        private void SetStatus(string fileInfo, string zoomInfo = null)
        {
            tslFile.Text = fileInfo ?? string.Empty;
            tslZoom.Text = zoomInfo ?? string.Empty;
        }

        #endregion

        #region 图片缩放与平移

        private void FitImage()
        {
            if (_currentImage == null)
            {
                return;
            }

            Size area = panelImage.ClientSize;
            if (area.Width <= 20 || area.Height <= 20)
            {
                return;
            }

            float scale = Math.Min((float)area.Width / _currentImage.Width, (float)area.Height / _currentImage.Height);
            if (scale > 1f)
            {
                scale = 1f;
            }

            SetZoom(scale, true);
        }

        private void ZoomBy(float factor)
        {
            if (_currentImage == null)
            {
                return;
            }
            SetZoom(_zoom * factor, false);
        }

        private void SetZoom(float zoom, bool fitMode)
        {
            if (_currentImage == null)
            {
                return;
            }

            _zoom = Math.Max(0.1f, Math.Min(8f, zoom));
            _fitMode = fitMode;
            LayoutImage();
        }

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

        private void Picture_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_currentImage == null)
            {
                return;
            }

            SetZoom(e.Delta > 0 ? _zoom * 1.1f : _zoom / 1.1f, false);
            if (e is HandledMouseEventArgs)
            {
                ((HandledMouseEventArgs)e).Handled = true;
            }
        }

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

        private void Picture_MouseUp(object sender, MouseEventArgs e)
        {
            _panning = false;
            pictureBox1.Cursor = Cursors.Default;
        }

        #endregion

        #region 工具栏功能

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

        private void DoPrint()
        {
            try
            {
                if (panelText.Visible)
                {
                    _printer.PrintText(_showingIntro ? "项目简介" : CurrentName(), richTextBox1.Text, this);
                    return;
                }

                if (panelImage.Visible && _currentImage != null)
                {
                    _printer.PrintImage(CurrentName(), _currentImage, this);
                    return;
                }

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

        private void DoPreview()
        {
            try
            {
                if (panelText.Visible)
                {
                    _printer.PreviewText(_showingIntro ? "项目简介" : CurrentName(), richTextBox1.Text, this);
                    return;
                }

                if (panelImage.Visible && _currentImage != null)
                {
                    _printer.PreviewImage(CurrentName(), _currentImage, this);
                    return;
                }

                if (_current != null)
                {
                    MessageBox.Show(this, "该类型没有内嵌预览，请点「打印」由系统程序处理。", "预览", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "预览失败：\r\n" + ex.Message, "预览", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DoPageSetup()
        {
            try
            {
                _printer.ShowPageSetup(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "页面设置失败：\r\n" + ex.Message, "页面设置", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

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
            SetStatus(count > 0
                ? string.Format("已高亮 {0} 处「{1}」", count, term)
                : string.Format("没有找到「{0}」", term), tslZoom.Text);
        }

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

        private void ExportCurrent()
        {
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

        private string CurrentName()
        {
            return _current != null ? _current.Name : "资料";
        }

        #endregion

        #region 快捷键

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool inEditor = txtSearch.Focused || tstbFind.Focused;

            switch (keyData)
            {
                case Keys.Control | Keys.P:
                    DoPrint();
                    return true;
                case Keys.Control | Keys.Shift | Keys.P:
                    DoPreview();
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