using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Data.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;

namespace Helper
{
    /// <summary>
    /// PDF 渲染器：用 Windows 自带的 Windows.Data.Pdf 把页面渲染成位图，
    /// 不依赖 WPS / Adobe 的预览组件，避免 COM 组件缺失或位数不匹配。
    /// </summary>
    public sealed class PdfViewer : IDisposable
    {
        private PdfDocument _document;

        private PdfViewer()
        {
        }

        /// <summary>PDF 文件完整路径。</summary>
        public string FilePath { get; private set; }

        /// <summary>总页数。</summary>
        public int PageCount
        {
            get { return _document == null ? 0 : (int)_document.PageCount; }
        }

        /// <summary>打开 PDF，失败时抛出异常（消息可直接展示给用户）。</summary>
        public static async Task<PdfViewer> OpenAsync(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                throw new FileNotFoundException("找不到 PDF 文件：" + path);
            }

            StorageFile file = await StorageFile.GetFileFromPathAsync(path);
            PdfDocument document = await PdfDocument.LoadFromFileAsync(file);

            if (document == null || document.PageCount == 0)
            {
                throw new InvalidOperationException("这个 PDF 没有可显示的页面（可能已加密或损坏）。");
            }

            return new PdfViewer { _document = document, FilePath = path };
        }

        /// <summary>
        /// 渲染指定页（页码从 1 开始）。
        /// </summary>
        /// <param name="pageNumber">页码，从 1 开始。</param>
        /// <param name="targetWidth">目标像素宽度，0 表示按原始尺寸。</param>
        public async Task<Bitmap> RenderAsync(int pageNumber, int targetWidth)
        {
            if (_document == null)
            {
                throw new ObjectDisposedException("PdfViewer");
            }

            int index = pageNumber < 1 ? 1 : pageNumber;
            if (index > PageCount)
            {
                index = PageCount;
            }

            using (PdfPage page = _document.GetPage((uint)(index - 1)))
            {
                var options = new PdfPageRenderOptions();
                if (targetWidth > 0)
                {
                    options.DestinationWidth = (uint)targetWidth;
                }

                using (var stream = new InMemoryRandomAccessStream())
                {
                    await page.RenderToStreamAsync(stream, options);
                    stream.Seek(0);
                    using (Stream net = stream.AsStreamForRead())
                    using (Image image = Image.FromStream(net))
                    {
                        return new Bitmap(image);
                    }
                }
            }
        }

        public void Dispose()
        {
            _document = null;
        }
    }
}