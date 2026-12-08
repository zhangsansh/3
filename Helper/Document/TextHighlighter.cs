using System.Drawing;
using System.Windows.Forms;

namespace Helper
{
    /// <summary>
    /// 文本框查找高亮：把命中的文字染成指定底色，并定位到第一处。
    /// </summary>
    public static class TextHighlighter
    {
        /// <summary>
        /// 清掉上一次的高亮，再把所有命中项高亮，返回命中数量。
        /// </summary>
        public static int HighlightAll(RichTextBox box, string term, Color color)
        {
            if (box == null || string.IsNullOrEmpty(term))
            {
                return 0;
            }

            RichTextBoxFinds options = RichTextBoxFinds.None;

            // 先清空上一轮的高亮
            ClearHighlight(box);

            int count = 0;
            int start = 0;
            int firstIndex = -1;

            while (start < box.TextLength)
            {
                int index = box.Find(term, start, options);
                if (index < 0)
                {
                    break;
                }

                if (firstIndex < 0)
                {
                    firstIndex = index;
                }

                box.Select(index, term.Length);
                box.SelectionBackColor = color;
                start = index + term.Length;
                count++;

                if (count > 2000)
                {
                    break;
                }
            }

            if (firstIndex >= 0)
            {
                box.Select(firstIndex, term.Length);
                box.ScrollToCaret();
                box.HideSelection = false;
            }
            else
            {
                box.Select(0, 0);
            }

            return count;
        }

        /// <summary>去掉所有高亮底色（正文恢复白底）。</summary>
        public static void ClearHighlight(RichTextBox box)
        {
            if (box == null)
            {
                return;
            }

            int start = box.SelectionStart;
            int length = box.SelectionLength;

            box.SelectAll();
            box.SelectionBackColor = Color.White;
            box.Select(start, length);
        }
    }
}