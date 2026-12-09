using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 配件管控页：焊枪易损件/耗材的台账管理。
    ///
    /// 为什么不用数据库：这类台账是"设备管理"数据，跟着工控机走，
    /// 换一台电脑/重装数据库时最容易被清空，而现场又必须查得到上一次换导电嘴的时间。
    /// 所以落成本地 JSON（程序目录下 SpareParts.json），随程序一起拷走即可。
    ///
    /// 管控逻辑：
    ///   1）库存 &lt;= 安全库存  → 状态显示「需补货」，行标橙；
    ///   2）已用次数 &gt;= 寿命上限（寿命上限 &gt; 0 时生效）→ 状态显示「需更换」，行标红；
    ///   3）其余正常。
    /// 表格直接就地编辑（双击单元格改数），改完点「保存台账」写盘。
    /// </summary>
    public class SparePartUC : HomePageBase
    {
        #region 字段

        private readonly DataGridView _grid;
        private readonly Label _lblKinds;
        private readonly Label _lblLowStock;
        private readonly Label _lblLifeEnd;
        private readonly CheckBox _chkWarnOnly;

        /// <summary>内存台账（BindingList 才能让表格增删行时自动同步）</summary>
        private readonly BindingList<SparePart> _items = new BindingList<SparePart>();

        /// <summary>是否有未保存的修改</summary>
        private bool _dirty;

        /// <summary>台账文件：程序目录下 SpareParts.json</summary>
        private static string DataFile
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SpareParts.json"); }
        }

        #endregion

        public SparePartUC()
            : base("配件管控", "易损件与耗材台账：库存预警 / 寿命计数 / 本地持久化")
        {
            // ---------- 工具栏 ----------
            AddToolButton("新增配件", 88, true, (s, e) => AddItem());
            AddToolButton("删除选中", 88, false, (s, e) => RemoveSelected());
            AddToolButton("保存台账", 88, true, (s, e) => SaveToFile(true));
            AddToolButton("重新载入", 88, false, (s, e) => { LoadFromFile(); RefreshKpi(); });
            AddToolButton("恢复默认", 88, false, (s, e) => ResetToDefault());

            _chkWarnOnly = new CheckBox();
            _chkWarnOnly.Text = "只看预警项";
            _chkWarnOnly.AutoSize = true;
            _chkWarnOnly.Font = PageUi.BodyFont;
            _chkWarnOnly.ForeColor = PageUi.TextColor;
            _chkWarnOnly.Margin = new Padding(12, 8, 0, 0);
            _chkWarnOnly.CheckedChanged += (s, e) => ApplyFilter();
            Toolbar.Controls.Add(_chkWarnOnly);

            // ---------- 主体 ----------
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("配件种类", out _lblKinds),
                PageUi.KpiCard("低于安全库存", out _lblLowStock),
                PageUi.KpiCard("达到寿命需更换", out _lblLifeEnd));

            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);
            gridCard.Padding = new Padding(10, 8, 10, 10);

            _grid = PageUi.Grid();
            _grid.ReadOnly = false;                  // 允许就地编辑
            _grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            _grid.AutoGenerateColumns = false;
            _grid.DataSource = _items;
            _grid.DataError += Grid_DataError;
            _grid.CellEndEdit += Grid_CellEndEdit;

            AddBoundColumn("name", "名称", "Name", 80, false);
            AddBoundColumn("model", "型号规格", "Model", 80, false);
            AddBoundColumn("location", "存放位置", "Location", 60, false);
            AddBoundColumn("unit", "单位", "Unit", 34, false);
            AddBoundColumn("stock", "库存", "Stock", 40, false, DataGridViewContentAlignment.MiddleRight);
            AddBoundColumn("safety", "安全库存", "SafetyStock", 46, false, DataGridViewContentAlignment.MiddleRight);
            AddBoundColumn("life", "寿命上限(次)", "LifeLimit", 55, false, DataGridViewContentAlignment.MiddleRight);
            AddBoundColumn("used", "已用次数", "UsedCount", 46, false, DataGridViewContentAlignment.MiddleRight);
            AddBoundColumn("status", "状态", "StatusText", 60, true);
            AddBoundColumn("remark", "备注", "Remark", 100, false);
            AddBoundColumn("update", "更新时间", "UpdateTime", 80, true);

            gridCard.Controls.Add(_grid);

            layout.Controls.Add(kpi, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);
            Body.Controls.Add(layout);
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            LoadFromFile();
            RefreshKpi();
        }

        protected override void OnPageVisible()
        {
            RefreshKpi();
        }

        #endregion

        #region 表格列

        private void AddBoundColumn(string name, string header, string property, int weight,
            bool readOnly, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.DataPropertyName = property;
            col.FillWeight = Math.Max(20, weight);
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.ReadOnly = readOnly;
            col.DefaultCellStyle.Alignment = align;
            _grid.Columns.Add(col);
        }

        #endregion

        #region 台账读写

        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(DataFile))
                {
                    string json = File.ReadAllText(DataFile, Encoding.UTF8);
                    List<SparePart> list = JsonConvert.DeserializeObject<List<SparePart>>(json);
                    _items.RaiseListChangedEvents = false;
                    _items.Clear();
                    if (list != null)
                    {
                        foreach (SparePart p in list) _items.Add(p);
                    }
                    _items.RaiseListChangedEvents = true;
                    _items.ResetBindings();

                    _dirty = false;
                    ApplyFilter();
                    SetStatus("已载入台账 " + Path.GetFileName(DataFile) + "（" + _items.Count + " 项），文件位于程序目录。");
                    return;
                }

                // 首次运行：给一份常见的焊机易损件清单，省得空表不知道填什么
                ResetToDefault();
                SetStatus("首次运行，已生成默认配件清单并写入 SpareParts.json。");
            }
            catch (Exception ex)
            {
                Helper.LogHelper.Error(ex, "读取配件台账失败", "System");
                SetStatus("读取台账失败：" + ex.Message, true);
            }
        }

        /// <summary>保存到 JSON；showMessage = true 时在状态栏提示成功</summary>
        private bool SaveToFile(bool showMessage)
        {
            try
            {
                // 结束正在编辑的单元格，否则最后一格的修改会丢
                _grid.EndEdit();

                foreach (SparePart p in _items)
                {
                    if (string.IsNullOrWhiteSpace(p.Name))
                        throw new InvalidOperationException("存在未填写名称的配件行，请先补全或删除该行。");
                }

                List<SparePart> list = _items.ToList();
                string json = JsonConvert.SerializeObject(list, Formatting.Indented);
                File.WriteAllText(DataFile, json, new UTF8Encoding(false));

                _dirty = false;
                if (showMessage) SetStatus("台账已保存到程序目录下的 " + Path.GetFileName(DataFile) + "。");
                return true;
            }
            catch (Exception ex)
            {
                Helper.LogHelper.Error(ex, "保存配件台账失败", "System");
                SetStatus("保存失败：" + ex.Message, true);
                return false;
            }
        }

        private void ResetToDefault()
        {
            if (_dirty)
            {
                DialogResult result = MessageBox.Show(this,
                    "当前有未保存的修改，恢复默认清单会覆盖它们。是否继续？",
                    "恢复默认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;
            }

            _items.RaiseListChangedEvents = false;
            _items.Clear();
            _items.Add(NewPart("导电嘴", "M8×1.2 / 1.2mm", "焊枪柜 A1", "个", 20, 8, 8000, 0, "每 8000 次或出现粘丝即更换"));
            _items.Add(NewPart("保护嘴", "Φ16 气冷", "焊枪柜 A2", "个", 15, 6, 5000, 0, "飞溅堵塞影响保护气"));
            _items.Add(NewPart("绝缘套", "Φ12", "焊枪柜 A3", "个", 10, 5, 4000, 0, "破损会导致枪体带电"));
            _items.Add(NewPart("送丝轮", "1.2/1.6 双槽", "送丝机构", "套", 4, 2, 0, 0, "0 表示不按次数管控"));
            _items.Add(NewPart("导丝管", "3m 石墨", "送丝机构", "根", 3, 2, 0, 0, "送丝不畅先查导丝管"));
            _items.Add(NewPart("焊丝", "ER50-6 Φ1.2", "焊材架", "kg", 120, 50, 0, 0, "按库存 kg 管理"));
            _items.Add(NewPart("保护气", "Ar 80% + CO2 20%", "气瓶区", "瓶", 3, 2, 0, 0, "低于 2 瓶需提前叫气"));
            _items.RaiseListChangedEvents = true;
            _items.ResetBindings();

            _dirty = true;
            ApplyFilter();
            RefreshKpi();
            SaveToFile(false);
            SetStatus("已恢复默认清单并写入台账文件。");
        }

        private static SparePart NewPart(string name, string model, string location, string unit,
            double stock, double safety, int lifeLimit, int used, string remark)
        {
            return new SparePart
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = name,
                Model = model,
                Location = location,
                Unit = unit,
                Stock = stock,
                SafetyStock = safety,
                LifeLimit = lifeLimit,
                UsedCount = used,
                Remark = remark,
                UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };
        }

        #endregion

        #region 增删改

        private void AddItem()
        {
            SparePart part = new SparePart
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = "新配件",
                Unit = "个",
                Stock = 0,
                SafetyStock = 0,
                LifeLimit = 0,
                UsedCount = 0,
                UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            _items.Add(part);
            _dirty = true;

            // 重新绑定一次（可能正开着「只看预警项」，新行不该凭空出现），再定位到最后一行
            ApplyFilter();
            int rowIndex = _grid.Rows.Count - 1;
            if (rowIndex >= 0)
            {
                _grid.CurrentCell = _grid.Rows[rowIndex].Cells["name"];
                _grid.BeginEdit(true);
            }

            RefreshKpi();
            SetStatus("已新增一行，填写内容后点「保存台账」。");
        }

        private void RemoveSelected()
        {
            if (_grid.CurrentRow == null)
            {
                SetStatus("请先选中要删除的配件行。", true);
                return;
            }

            SparePart part = _grid.CurrentRow.DataBoundItem as SparePart;
            if (part == null) return;

            if (MessageBox.Show(this, "确定删除配件「" + part.Name + "」？", "删除确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _items.Remove(part);
            _dirty = true;
            RefreshKpi();
            SetStatus("已删除「" + part.Name + "」，记得点「保存台账」。");
        }

        private void Grid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // 输入了非数字（比如把"10个"填进库存列）：提示后丢弃这次输入，不让程序抛异常
            SetStatus("第 " + (e.RowIndex + 1) + " 行第 " + (e.ColumnIndex + 1) + " 列格式不正确，请输入数字。", true);
            e.ThrowException = false;
            e.Cancel = true;
        }

        private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SparePart part = _grid.Rows[e.RowIndex].DataBoundItem as SparePart;
            if (part == null) return;

            if (part.Stock < 0) part.Stock = 0;
            if (part.SafetyStock < 0) part.SafetyStock = 0;
            if (part.LifeLimit < 0) part.LifeLimit = 0;
            if (part.UsedCount < 0) part.UsedCount = 0;

            part.UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            _dirty = true;

            _grid.InvalidateRow(e.RowIndex);
            RefreshKpi();
        }

        #endregion

        #region 筛选与统计

        private void ApplyFilter()
        {
            // BindingList 本身不支持过滤，这里按条件挑出子集重新绑定：
            // 列表里放的是同一批 SparePart 对象引用，所以在表格里改数值仍然改的是 _items 里的对象，
            // 保存时不会丢修改。
            List<SparePart> view = _chkWarnOnly.Checked
                ? _items.Where(p => p.IsWarning).ToList()
                : _items.ToList();

            _grid.DataSource = new BindingList<SparePart>(view);
        }

        private void RefreshKpi()
        {
            int kinds = _items.Count;
            int lowStock = _items.Count(p => p.IsLowStock);
            int lifeEnd = _items.Count(p => p.IsLifeEnd);

            _lblKinds.Text = kinds.ToString();
            _lblLowStock.Text = lowStock.ToString();
            _lblLowStock.ForeColor = lowStock == 0 ? PageUi.OkColor : PageUi.WarnColor;
            _lblLifeEnd.Text = lifeEnd.ToString();
            _lblLifeEnd.ForeColor = lifeEnd == 0 ? PageUi.OkColor : PageUi.ErrorColor;

            // 行底色：寿命到期红、库存不足橙，方便一眼扫出要处理的
            foreach (DataGridViewRow row in _grid.Rows)
            {
                SparePart part = row.DataBoundItem as SparePart;
                if (part == null) continue;

                if (part.IsLifeEnd) row.DefaultCellStyle.ForeColor = PageUi.ErrorColor;
                else if (part.IsLowStock) row.DefaultCellStyle.ForeColor = PageUi.WarnColor;
                else row.DefaultCellStyle.ForeColor = PageUi.TextColor;
            }
        }

        #endregion

        #region 数据模型

        /// <summary>
        /// 单个配件的台账数据。属性名就是 JSON 字段名，改动会破坏已有台账文件，慎改。
        /// </summary>
        public class SparePart
        {
            /// <summary>唯一标识（GUID），删除/排序都靠它，不看名称</summary>
            public string Id { get; set; }

            public string Name { get; set; }
            public string Model { get; set; }
            public string Location { get; set; }
            public string Unit { get; set; }

            /// <summary>当前库存（焊丝这类用 kg，可以是小数）</summary>
            public double Stock { get; set; }

            /// <summary>安全库存：低于它就要补货</summary>
            public double SafetyStock { get; set; }

            /// <summary>寿命上限（使用次数），0 表示不按次数管控</summary>
            public int LifeLimit { get; set; }

            /// <summary>已使用次数</summary>
            public int UsedCount { get; set; }

            public string Remark { get; set; }
            public string UpdateTime { get; set; }

            /// <summary>库存不足</summary>
            [JsonIgnore]
            public bool IsLowStock
            {
                get { return Stock <= SafetyStock; }
            }

            /// <summary>达到寿命上限（未设置上限时永远 false）</summary>
            [JsonIgnore]
            public bool IsLifeEnd
            {
                get { return LifeLimit > 0 && UsedCount >= LifeLimit; }
            }

            /// <summary>是否需要关注（用于"只看预警项"筛选）</summary>
            [JsonIgnore]
            public bool IsWarning
            {
                get { return IsLowStock || IsLifeEnd; }
            }

            /// <summary>表格里显示的状态文字</summary>
            [JsonIgnore]
            public string StatusText
            {
                get
                {
                    if (IsLifeEnd) return "需更换";
                    if (IsLowStock) return "需补货";
                    return "正常";
                }
            }
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // SparePartUC
            // 
            this.Name = "SparePartUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}