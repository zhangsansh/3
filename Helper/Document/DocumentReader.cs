using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace Helper
{
    /// <summary>
    /// 文档内容读取：纯文本按编码自动识别，Word（.docx）按压缩包结构提取正文。
    /// </summary>
    public static class DocumentReader
    {
        /// <summary>
        /// 读取文本文件，自动处理 UTF8（带/不带 BOM）与 GBK。
        /// </summary>
        public static string ReadText(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);

            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            {
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            }

            try
            {
                var strict = new UTF8Encoding(false, true);
                return strict.GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding(936).GetString(bytes);
            }
        }

        /// <summary>
        /// 从 .docx 中提取正文（段落、制表符、换行）。
        /// 扫描件、旧版 .doc 会返回空字符串，由调用方提示。
        /// </summary>
        public static string ReadWord(string path)
        {
            string ext = (Path.GetExtension(path) ?? string.Empty).ToLowerInvariant();
            if (ext != ".docx")
            {
                return string.Empty;
            }

            try
            {
                using (var zip = ZipFile.OpenRead(path))
                {
                    var entry = zip.GetEntry("word/document.xml");
                    if (entry == null)
                    {
                        return string.Empty;
                    }

                    using (Stream stream = entry.Open())
                    {
                        XDocument doc = XDocument.Load(stream);
                        XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                        var builder = new StringBuilder();

                        foreach (XElement paragraph in doc.Descendants(w + "p"))
                        {
                            foreach (XElement node in paragraph.Descendants())
                            {
                                if (node.Name == w + "t")
                                {
                                    builder.Append(node.Value);
                                }
                                else if (node.Name == w + "tab")
                                {
                                    builder.Append('\t');
                                }
                                else if (node.Name == w + "br")
                                {
                                    builder.Append('\n');
                                }
                            }
                            builder.Append('\n');
                        }

                        return builder.ToString().TrimEnd('\n');
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 按类型读取可显示的文字：文本读原文，Word 读提取结果，其余返回空串。
        /// </summary>
        public static string ReadPreviewText(string path, DocumentKind kind)
        {
            switch (kind)
            {
                case DocumentKind.Text:
                    return ReadText(path);
                case DocumentKind.Word:
                    return ReadWord(path);
                default:
                    return string.Empty;
            }
        }
    }
}