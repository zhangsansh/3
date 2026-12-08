using System;
using System.Collections.Generic;
using System.IO;

namespace Helper
{
    /// <summary>资料类型。</summary>
    public enum DocumentKind
    {
        Text,
        Pdf,
        Word,
        Image,
        Other
    }

    /// <summary>一条资料记录（文件）。</summary>
    public class DocumentItem
    {
        public string Name { get; set; }

        public string FullPath { get; set; }

        public DocumentKind Kind { get; set; }

        public long Size { get; set; }

        public DateTime Modified { get; set; }

        public string KindText
        {
            get { return DocumentCatalog.KindText(Kind); }
        }

        public string SizeText
        {
            get { return DocumentCatalog.FormatSize(Size); }
        }
    }

    /// <summary>
    /// 资料目录扫描：把某个目录下的文件读成 DocumentItem 列表，并按类型分类。
    /// </summary>
    public static class DocumentCatalog
    {
        /// <summary>默认资料目录：程序目录下的 File 文件夹。</summary>
        public static string DefaultRoot
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "File"); }
        }

        /// <summary>递归扫描目录，按 "文档 → 图片 → 其他"、再按名称排序返回。</summary>
        public static List<DocumentItem> Scan(string root)
        {
            var list = new List<DocumentItem>();
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
            {
                return list;
            }

            foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                var info = new FileInfo(file);
                list.Add(new DocumentItem
                {
                    Name = Path.GetFileName(file),
                    FullPath = file,
                    Kind = DetectKind(file),
                    Size = info.Length,
                    Modified = info.LastWriteTime
                });
            }

            list.Sort(delegate (DocumentItem a, DocumentItem b)
            {
                int ka = KindOrder(a.Kind);
                int kb = KindOrder(b.Kind);
                if (ka != kb)
                {
                    return ka.CompareTo(kb);
                }
                return string.Compare(a.Name, b.Name, StringComparison.CurrentCulture);
            });

            return list;
        }

        private static int KindOrder(DocumentKind kind)
        {
            switch (kind)
            {
                case DocumentKind.Text: return 0;
                case DocumentKind.Word: return 1;
                case DocumentKind.Pdf: return 2;
                case DocumentKind.Image: return 3;
                default: return 4;
            }
        }

        /// <summary>按扩展名判断资料类型。</summary>
        public static DocumentKind DetectKind(string path)
        {
            string ext = (Path.GetExtension(path) ?? string.Empty).ToLowerInvariant();

            switch (ext)
            {
                case ".txt":
                case ".md":
                case ".log":
                case ".csv":
                case ".ini":
                case ".json":
                case ".xml":
                case ".cs":
                case ".py":
                    return DocumentKind.Text;

                case ".pdf":
                    return DocumentKind.Pdf;

                case ".doc":
                case ".docx":
                case ".rtf":
                    return DocumentKind.Word;

                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".bmp":
                case ".gif":
                case ".tif":
                case ".tiff":
                case ".ico":
                case ".webp":
                    return DocumentKind.Image;

                default:
                    return DocumentKind.Other;
            }
        }

        public static string KindText(DocumentKind kind)
        {
            switch (kind)
            {
                case DocumentKind.Text: return "文本";
                case DocumentKind.Pdf: return "PDF";
                case DocumentKind.Word: return "Word";
                case DocumentKind.Image: return "图片";
                default: return "其他";
            }
        }

        /// <summary>把字节数格式化成 KB / MB。</summary>
        public static string FormatSize(long bytes)
        {
            if (bytes < 1024)
            {
                return bytes + " B";
            }
            if (bytes < 1024 * 1024)
            {
                return (bytes / 1024.0).ToString("0.0") + " KB";
            }
            return (bytes / 1024.0 / 1024.0).ToString("0.0") + " MB";
        }
    }
}