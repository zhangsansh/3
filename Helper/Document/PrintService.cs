using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Helper
{
    /// <summary>
    /// 打印服务：文本分页打印、图片等比打印、打印预览、页面设置，以及调用系统程序打印 PDF/Word。
    /// 一个实例对应一份页面设置，页面设置改过之后后续打印都会沿用。
    /// </summary>
    public class PrintService : IDisposable
    {
        private readonly PageSettings _pageSettings = new PageSettings();
        private readonly Font _bodyFont = new Font("微软雅黑", 10.5f);
        private readonly Font _headFont = new Font("微软雅黑", 8.5f);

        private string _title = string.Empty;
        private string _text;
        private Image _image;
        private List<string> _lines;
        private int _pageIndex;
        private int _totalPages;
        private int _linesPerPage;

        /// <summary>页面设置（纸张、方向、页边距）。</summary>
        public PageSettings PageSettings
        {
            get { return _pageSettings; }
        }

        #region 打印中心（打印 + 预览 + 页面设置 合一）

        /// <summary>
        /// 打开「打印中心」：预览、打印、页面设置都在同一个窗口里完成。
        /// 窗口关闭后把用户改过的纸张、方向、边距、打印机回写到本实例，下一次打印继续沿用。
        /// </summary>
        public void ShowPrintCenter(string title, string text, IWin32Window owner)
        {
            using (PrintDocument doc = CreateTextDocument(title, text))
            using (var form = new PrintPreviewForm(doc, title))
            {
                form.ShowDialog(owner);
                SyncFromDocument(doc);
            }
        }

        /// <summary>图片版打印中心，用法同文本版。</summary>
        public void ShowPrintCenter(string title, Image image, IWin32Window owner)
        {
            using (PrintDocument doc = CreateImageDocument(title, image))
            using (var form = new PrintPreviewForm(doc, title))
            {
                form.ShowDialog(owner);
                SyncFromDocument(doc);
            }
        }

        /// <summary>把用户最后使用的页面设置记下来，下次打印沿用。</summary>
        private void SyncFromDocument(PrintDocument doc)
        {
            PageSettings source = doc.DefaultPageSettings;
            _pageSettings.Margins = new Margins(
                source.Margins.Left, source.Margins.Right, source.Margins.Top, source.Margins.Bottom);
            _pageSettings.Landscape = source.Landscape;
            if (source.PaperSize != null)
            {
                _pageSettings.PaperSize = source.PaperSize;
            }
            if (source.PrinterSettings != null && source.PrinterSettings.IsValid)
            {
                _pageSettings.PrinterSettings = source.PrinterSettings;
            }
        }

        #endregion

        #region 文本

        public void PrintText(string title, string text, IWin32Window owner)
        {
            using (PrintDocument doc = CreateTextDocument(title, text))
            using (var dialog = new PrintDialog())
            {
                dialog.Document = doc;
                dialog.UseEXDialog = true;
                if (dialog.ShowDialog(owner) == DialogResult.OK)
                {
                    doc.Print();
                }
            }
        }

        public void PreviewText(string title, string text, IWin32Window owner)
        {
            using (PrintDocument doc = CreateTextDocument(title, text))
            {
                ShowPreview(doc, "打印预览 - " + title, owner);
            }
        }

        #endregion

        #region 图片

        public void PrintImage(string title, Image image, IWin32Window owner)
        {
            using (PrintDocument doc = CreateImageDocument(title, image))
            using (var dialog = new PrintDialog())
            {
                dialog.Document = doc;
                dialog.UseEXDialog = true;
                if (dialog.ShowDialog(owner) == DialogResult.OK)
                {
                    doc.Print();
                }
            }
        }

        public void PreviewImage(string title, Image image, IWin32Window owner)
        {
            using (PrintDocument doc = CreateImageDocument(title, image))
            {
                ShowPreview(doc, "打印预览 - " + title, owner);
            }
        }

        #endregion

        #region 页面设置 / 预览窗口

        /// <summary>弹出页面设置对话框，返回是否点了确定。</summary>
        public bool ShowPageSetup(IWin32Window owner)
        {
            using (PrintDocument doc = CreateDocument("页面设置"))
            using (var dialog = new PageSetupDialog())
            {
                dialog.Document = doc;
                dialog.PageSettings = _pageSettings;
                bool ok = dialog.ShowDialog(owner) == DialogResult.OK;
                if (ok)
                {
                    ApplyPageSettings(doc);
                }
                return ok;
            }
        }

        private static void ShowPreview(PrintDocument doc, string title, IWin32Window owner)
        {
            using (var dialog = new PrintPreviewDialog())
            {
                dialog.Document = doc;
                dialog.Text = title;
                dialog.WindowState = FormWindowState.Maximized;
                dialog.ShowDialog(owner);
            }
        }

        #endregion

        #region 交给系统程序打印（PDF / Word）

        /// <summary>用文件关联程序的 print 动作打印，失败时返回 false。</summary>
        public static bool PrintByShell(string path, out string error)
        {
            error = null;
            try
            {
                var info = new ProcessStartInfo(path);
                info.Verb = "print";
                info.UseShellExecute = true;
                info.CreateNoWindow = true;

                using (Process process = Process.Start(info))
                {
                    if (process != null)
                    {
                        process.WaitForInputIdle(3000);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        #endregion

        #region 内部：创建打印文档

        private PrintDocument CreateDocument(string title)
        {
            var doc = new PrintDocument();
            doc.DocumentName = title;
            ApplyPageSettings(doc);
            return doc;
        }

        private void ApplyPageSettings(PrintDocument doc)
        {
            PageSettings target = doc.DefaultPageSettings;
            target.Margins = new Margins(
                _pageSettings.Margins.Left,
                _pageSettings.Margins.Right,
                _pageSettings.Margins.Top,
                _pageSettings.Margins.Bottom);
            target.Landscape = _pageSettings.Landscape;
            if (_pageSettings.PaperSize != null && _pageSettings.PaperSize.Kind != PaperKind.Custom)
            {
                target.PaperSize = _pageSettings.PaperSize;
            }
            if (_pageSettings.PrinterSettings != null && _pageSettings.PrinterSettings.IsValid)
            {
                target.PrinterSettings.PrinterName = _pageSettings.PrinterSettings.PrinterName;
            }
        }

        private PrintDocument CreateTextDocument(string title, string text)
        {
            PrintDocument doc = CreateDocument(title);
            _title = title ?? string.Empty;
            _text = text ?? string.Empty;
            _image = null;
            _lines = null;
            _pageIndex = 0;
            _totalPages = 0;
            _linesPerPage = 0;

            doc.BeginPrint += Text_BeginPrint;
            doc.PrintPage += Text_PrintPage;
            return doc;
        }

        private PrintDocument CreateImageDocument(string title, Image image)
        {
            PrintDocument doc = CreateDocument(title);
            _title = title ?? string.Empty;
            _image = image;
            _text = null;
            _lines = null;
            _pageIndex = 0;

            doc.BeginPrint += Image_BeginPrint;
            doc.PrintPage += Image_PrintPage;
            return doc;
        }

        #endregion

        #region 内部：文本分页

        private void Text_BeginPrint(object sender, PrintEventArgs e)
        {
            _lines = null;
            _pageIndex = 0;
            _totalPages = 0;
            _linesPerPage = 0;
        }

        private void Text_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle bounds = e.MarginBounds;

            if (_lines == null)
            {
                _lines = WrapLines(g, _bodyFont, _text, bounds.Width);
                float lineHeight = _bodyFont.GetHeight(g) + 2f;
                _linesPerPage = Math.Max(1, (int)(bounds.Height / lineHeight) - 2);
                _totalPages = Math.Max(1, (int)Math.Ceiling(_lines.Count / (double)_linesPerPage));
            }

            float bodyLineHeight = _bodyFont.GetHeight(g) + 2f;

            DrawHeader(g, bounds);

            float y = bounds.Top + 6;
            int start = _pageIndex * _linesPerPage;
            int end = Math.Min(start + _linesPerPage, _lines.Count);
            for (int i = start; i < end; i++)
            {
                g.DrawString(_lines[i], _bodyFont, Brushes.Black, bounds.Left, y);
                y += bodyLineHeight;
            }

            string footer = string.Format("第 {0} / {1} 页", _pageIndex + 1, _totalPages);
            using (var footerBrush = new SolidBrush(Color.Gray))
            {
                SizeF size = g.MeasureString(footer, _headFont);
                g.DrawString(footer, _headFont, footerBrush, bounds.Right - size.Width, bounds.Bottom + 6);
            }

            _pageIndex++;
            e.HasMorePages = _pageIndex < _totalPages;
        }

        private void DrawHeader(Graphics g, Rectangle bounds)
        {
            float headHeight = _headFont.GetHeight(g);
            using (var headBrush = new SolidBrush(Color.Gray))
            {
                g.DrawString(_title, _headFont, headBrush, bounds.Left, bounds.Top - headHeight - 4);
            }
            g.DrawLine(Pens.LightGray, bounds.Left, bounds.Top - 3, bounds.Right, bounds.Top - 3);
        }

        /// <summary>按可用宽度把文本折成行（二分查找断点，长行也不慢）。</summary>
        private static List<string> WrapLines(Graphics g, Font font, string text, float width)
        {
            var result = new List<string>();
            if (text == null)
            {
                return result;
            }

            string[] rawLines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            foreach (string raw in rawLines)
            {
                string line = raw.Replace("\t", "    ");
                if (line.Length == 0)
                {
                    result.Add(string.Empty);
                    continue;
                }

                int index = 0;
                while (index < line.Length)
                {
                    int take = Math.Min(line.Length - index, 200);
                    if (g.MeasureString(line.Substring(index, take), font).Width > width)
                    {
                        int low = 1;
                        int high = take;
                        while (low < high)
                        {
                            int mid = (low + high + 1) / 2;
                            if (g.MeasureString(line.Substring(index, mid), font).Width <= width)
                            {
                                low = mid;
                            }
                            else
                            {
                                high = mid - 1;
                            }
                        }
                        take = Math.Max(1, low);
                    }

                    result.Add(line.Substring(index, take));
                    index += take;
                }
            }

            return result;
        }

        #endregion

        #region 内部：图片打印

        private void Image_BeginPrint(object sender, PrintEventArgs e)
        {
            _pageIndex = 0;
        }

        private void Image_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_image == null)
            {
                e.HasMorePages = false;
                return;
            }

            Rectangle bounds = e.MarginBounds;
            DrawHeader(e.Graphics, bounds);

            float scale = Math.Min(
                (float)bounds.Width / _image.Width,
                (float)bounds.Height / _image.Height);
            int drawWidth = Math.Max(1, (int)(_image.Width * scale));
            int drawHeight = Math.Max(1, (int)(_image.Height * scale));
            int x = bounds.Left + (bounds.Width - drawWidth) / 2;
            int y = bounds.Top + (bounds.Height - drawHeight) / 2;

            e.Graphics.DrawImage(_image, new Rectangle(x, y, drawWidth, drawHeight));

            _pageIndex++;
            e.HasMorePages = false;
        }

        #endregion

        public void Dispose()
        {
            _bodyFont.Dispose();
            _headFont.Dispose();
        }
    }
}