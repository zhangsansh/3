using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Helper.Config;
using Newtonsoft.Json.Linq;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// HomePages 下所有功能页共用的配色、字体与控件工厂。
    ///
    /// 为什么单独抽一个类：7 个页面如果各写各的颜色和按钮样式，
    /// 以后调一次主题就要改 7 个文件。这里集中一处，主页面（HomePageUC）
    /// 用的也是同一套色值，切换页面时视觉不会跳。
    /// </summary>
    public static class PageUi
    {
        #region 配色（与 HomePageUC 保持一致）

        public static readonly Color PageBg = Color.FromArgb(245, 247, 250);
        public static readonly Color CardBg = Color.White;
        public static readonly Color TextColor = Color.FromArgb(38, 50, 66);
        public static readonly Color SubColor = Color.FromArgb(122, 134, 150);
        public static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        public static readonly Color Accent = Color.FromArgb(0, 122, 204);
        public static readonly Color AccentLight = Color.FromArgb(232, 243, 252);
        public static readonly Color OkColor = Color.FromArgb(46, 168, 92);
        public static readonly Color WarnColor = Color.FromArgb(230, 145, 40);
        public static readonly Color ErrorColor = Color.FromArgb(214, 64, 64);
        public static readonly Color AltRow = Color.FromArgb(250, 252, 254);

        public static readonly Font TitleFont = new Font("微软雅黑", 20F, FontStyle.Bold);
        public static readonly Font SubFont = new Font("微软雅黑", 9F);
        public static readonly Font BodyFont = new Font("微软雅黑", 9F);
        public static readonly Font ValueFont = new Font("微软雅黑", 17F, FontStyle.Bold);
        public static readonly Font GridFont = new Font("微软雅黑", 9F);

        #endregion

        #region 控件工厂

        /// <summary>标题（页面顶部大字）</summary>
        public static Label Title(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = TitleFont,
                ForeColor = TextColor,
                Location = new Point(0, 0)
            };
        }

        /// <summary>副标题（标题下面一行灰色说明）</summary>
        public static Label Subtitle(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = SubFont,
                ForeColor = SubColor,
                Location = new Point(5, 47)
            };
        }

        /// <summary>白底带 1px 描边的卡片面板（Toolbar/KPI/明细区都用它）</summary>
        public static Panel Card()
        {
            Panel p = new Panel();
            p.BackColor = CardBg;
            p.Paint += Card_Paint;
            return p;
        }

        private static void Card_Paint(object sender, PaintEventArgs e)
        {
            Control c = sender as Control;
            if (c == null) return;
            using (Pen pen = new Pen(LineColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
            }
        }

        /// <summary>
        /// 扁平按钮：主按钮蓝底白字，次按钮白底灰边。
        /// 与 HomePageUC.CreateFlatButton 的观感一致。
        /// </summary>
        public static Button FlatButton(string text, int width, bool primary)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = width;
            btn.Height = 30;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = BodyFont;
            btn.Cursor = Cursors.Hand;
            btn.Margin = new Padding(0, 0, 8, 0);
            btn.UseVisualStyleBackColor = false;

            if (primary)
            {
                btn.BackColor = Accent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Accent;
            }
            else
            {
                btn.BackColor = CardBg;
                btn.ForeColor = TextColor;
                btn.FlatAppearance.BorderColor = LineColor;
            }
            return btn;
        }

        /// <summary>KPI 卡片：上面小字标题，下面大号数值，返回卡片本身并输出数值 Label</summary>
        public static Panel KpiCard(string caption, out Label valueLabel)
        {
            Panel card = Card();
            card.Size = new Size(206, 86);
            card.Margin = new Padding(0, 0, 12, 0);

            Label cap = new Label();
            cap.Text = caption;
            cap.AutoSize = true;
            cap.Font = SubFont;
            cap.ForeColor = SubColor;
            cap.Location = new Point(14, 10);
            cap.BackColor = Color.Transparent;

            valueLabel = new Label();
            valueLabel.Text = "--";
            valueLabel.AutoSize = true;
            valueLabel.Font = ValueFont;
            valueLabel.ForeColor = TextColor;
            valueLabel.Location = new Point(12, 34);
            valueLabel.BackColor = Color.Transparent;

            card.Controls.Add(cap);
            card.Controls.Add(valueLabel);
            return card;
        }

        /// <summary>
        /// KPI 行容器：把若干张 KPI 卡等宽铺满整行（用 TableLayoutPanel 而不是 FlowLayoutPanel，
        /// 窗口拉宽时卡片跟着变宽，右侧不会留一条空白）。
        /// </summary>
        public static TableLayoutPanel KpiRow(params Panel[] cards)
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.BackColor = Color.Transparent;
            table.Margin = new Padding(0);
            table.ColumnCount = Math.Max(1, cards.Length);
            table.RowCount = 1;
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            for (int i = 0; i < cards.Length; i++)
            {
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cards.Length));
                cards[i].Dock = DockStyle.Fill;
                cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 12, 0);
                table.Controls.Add(cards[i], i, 0);
            }
            return table;
        }

        /// <summary>表单前的小标签（"开始" "设备" 之类）</summary>
        public static Label Caption(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = BodyFont;
            lbl.ForeColor = SubColor;
            lbl.Margin = new Padding(0, 8, 6, 0);
            return lbl;
        }

        /// <summary>
        /// 统一风格的表格：整行选中、隔行底色、禁止用户新增行。
        /// 所有列由调用方用 AddColumn 添加，避免自动生成列出现英文名。
        /// </summary>
        public static DataGridView Grid()
        {
            DataGridView g = new DataGridView();
            g.Dock = DockStyle.Fill;
            g.BackgroundColor = CardBg;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = LineColor;
            g.Font = GridFont;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoGenerateColumns = false;
            g.ColumnHeadersHeight = 34;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 30;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
            g.ColumnHeadersDefaultCellStyle.ForeColor = SubColor;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 249, 252);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            g.DefaultCellStyle.BackColor = CardBg;
            g.DefaultCellStyle.ForeColor = TextColor;
            g.DefaultCellStyle.SelectionBackColor = AccentLight;
            g.DefaultCellStyle.SelectionForeColor = TextColor;
            g.AlternatingRowsDefaultCellStyle.BackColor = AltRow;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            return g;
        }

        /// <summary>给表格加一列，weight 为占宽比例（最小值 20，避免太窄看不清）</summary>
        public static void AddColumn(DataGridView grid, string name, string header, int weight,
            DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.FillWeight = Math.Max(20, weight);
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.DefaultCellStyle.Alignment = align;
            grid.Columns.Add(col);
        }

        /// <summary>
        /// 把表格内容导出为 CSV（UTF-8 带 BOM，Excel 打开不乱码）。
        /// 返回 true 表示已写盘；用户取消或没有数据返回 false。
        /// </summary>
        public static bool ExportCsv(DataGridView grid, string suggestFileName, IWin32Window owner)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show(owner, "没有可导出的数据。", "导出", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV 文件(*.csv)|*.csv";
                dlg.FileName = suggestFileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (dlg.ShowDialog(owner) != DialogResult.OK) return false;

                StringBuilder sb = new StringBuilder();

                // 表头
                string[] headers = new string[grid.Columns.Count];
                for (int i = 0; i < grid.Columns.Count; i++)
                    headers[i] = Escape(grid.Columns[i].HeaderText);
                sb.AppendLine(string.Join(",", headers));

                // 数据行（只导出可见行，列隐藏的场景不导出）
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    string[] cells = new string[grid.Columns.Count];
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        object v = row.Cells[i].Value;
                        cells[i] = Escape(v == null ? "" : v.ToString());
                    }
                    sb.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                return true;
            }
        }

        /// <summary>CSV 转义：含逗号、引号、换行时用双引号包住，内部引号翻倍</summary>
        private static string Escape(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.IndexOfAny(new char[] { ',', '"', '\r', '\n' }) < 0) return text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region 配置读取（带兜底默认值）

        /// <summary>从 SettingsConfig.json 读一个 double，读不到就用默认值（配置文件被手工改坏也不至于崩）</summary>
        public static double GetConfigDouble(string path, double defaultValue)
        {
            try
            {
                JToken token = SettingsConfigHelper.GetValue(path);
                if (token == null || token.Type == JTokenType.Null) return defaultValue;
                double value;
                if (double.TryParse(token.ToString(), out value) && value > 0) return value;
            }
            catch (Exception)
            {
                // 配置缺失不是致命错误，静默用默认值
            }
            return defaultValue;
        }

        /// <summary>从 SettingsConfig.json 读一个字符串</summary>
        public static string GetConfigString(string path, string defaultValue)
        {
            try
            {
                JToken token = SettingsConfigHelper.GetValue(path);
                if (token == null || token.Type == JTokenType.Null) return defaultValue;
                string s = token.ToString();
                return string.IsNullOrEmpty(s) ? defaultValue : s;
            }
            catch (Exception)
            {
                return defaultValue;
            }
        }

        #endregion
    }
}