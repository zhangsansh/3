using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entity;
using Helper;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 参数管控页：配方工艺参数的查看与下发前修正。
    ///
    /// 界面分三块：
    ///   左：配方列表（编码/名称/版本/状态/是否默认）；
    ///   右上：当前选中配方的参数表——主参数（tb_recipe 的固定列）与扩展参数（tb_recipe_param 键值行）
    ///         放在同一张表里编辑，操作员不用记哪项存在哪张表；
    ///   右下：保存（写回数据库）、设为启用、新增/删除扩展参数。
    ///
    /// 主参数是"通用工艺量"（电流/电压/速度/气流量…），扩展参数是型号私有量（比如某台焊机的
    /// 特殊补偿系数），两者保存路径不同，但界面上统一成"参数名 + 参数值 + 单位"。
    /// </summary>
    public class ParamControlUC : HomePageBase
    {
        #region 主参数定义（顺序即界面顺序）

        /// <summary>主参数描述：Key 对应 Recipe 的属性，Name 是界面中文名</summary>
        private class ParamDef
        {
            public string Key { get; private set; }
            public string Name { get; private set; }
            public string Unit { get; private set; }

            public ParamDef(string key, string name, string unit)
            {
                Key = key;
                Name = name;
                Unit = unit;
            }
        }

        private static readonly ParamDef[] MainParams = new ParamDef[]
        {
            new ParamDef("WeldCurrent",    "焊接电流",   "A"),
            new ParamDef("WeldVoltage",    "电弧电压",   "V"),
            new ParamDef("WeldSpeed",      "焊接速度",   "mm/min"),
            new ParamDef("WireFeedSpeed",  "送丝速度",   "m/min"),
            new ParamDef("WireDiameter",   "焊丝直径",   "mm"),
            new ParamDef("GasFlow",        "保护气流量", "L/min"),
            new ParamDef("PreHeatTime",    "预热时间",   "ms"),
            new ParamDef("WeldTime",       "焊接时长",   "s"),
            new ParamDef("PostFlowTime",   "滞后送气",   "s"),
            new ParamDef("PeakCurrent",    "峰值电流",   "A"),
            new ParamDef("BaseCurrent",    "基值电流",   "A"),
            new ParamDef("PulseFreq",      "脉冲频率",   "Hz"),
            new ParamDef("PulseDuty",      "脉冲占空比", "%"),
            new ParamDef("ArcLength",      "弧长修正",   "%")
        };

        #endregion

        #region 字段

        private readonly DataGridView _gridRecipes;
        private readonly DataGridView _gridParams;
        private readonly Label _lblRecipeCount;
        private readonly Label _lblEnabledCount;
        private readonly Label _lblParamCount;
        private readonly Label _lblCurrent;

        private readonly List<Recipe> _recipes = new List<Recipe>();
        private readonly List<ParamRow> _params = new List<ParamRow>();

        /// <summary>当前选中的配方</summary>
        private Recipe _selected;

        #endregion

        public ParamControlUC()
            : base("参数管控", "配方主参数 / 扩展参数的查看与保存，避免参数错配导致批量废件")
        {
            // ---------- 工具栏 ----------
            AddToolButton("刷新配方", 88, false, (s, e) => LoadRecipes());
            AddToolButton("保存参数", 88, true, (s, e) => SaveParams());
            AddToolButton("设为启用", 88, false, (s, e) => EnableSelected());
            AddToolButton("新增扩展参数", 110, false, (s, e) => AddExtraParam());
            AddToolButton("删除扩展参数", 110, false, (s, e) => RemoveExtraParam());

            // ---------- 主体：KPI + 左右分栏 ----------
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("配方总数", out _lblRecipeCount),
                PageUi.KpiCard("已启用配方", out _lblEnabledCount),
                PageUi.KpiCard("当前配方参数项", out _lblParamCount));

            TableLayoutPanel split = new TableLayoutPanel();
            split.Dock = DockStyle.Fill;
            split.BackColor = Color.Transparent;
            split.ColumnCount = 2;
            split.RowCount = 1;
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 左：配方列表
            Panel leftCard = PageUi.Card();
            leftCard.Dock = DockStyle.Fill;
            leftCard.Margin = new Padding(0, 0, 12, 0);
            leftCard.Padding = new Padding(10, 8, 10, 10);

            Label leftTitle = new Label();
            leftTitle.Text = "配方列表";
            leftTitle.Dock = DockStyle.Top;
            leftTitle.Height = 28;
            leftTitle.TextAlign = ContentAlignment.MiddleLeft;
            leftTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            leftTitle.ForeColor = PageUi.TextColor;
            leftTitle.BackColor = Color.Transparent;

            _gridRecipes = PageUi.Grid();
            PageUi.AddColumn(_gridRecipes, "code", "编码", 66);
            PageUi.AddColumn(_gridRecipes, "name", "名称", 80);
            PageUi.AddColumn(_gridRecipes, "version", "版本", 56, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(_gridRecipes, "status", "状态", 46, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(_gridRecipes, "isDefault", "默认", 44, DataGridViewContentAlignment.MiddleCenter);
            _gridRecipes.SelectionChanged += GridRecipes_SelectionChanged;

            leftCard.Controls.Add(_gridRecipes);
            leftCard.Controls.Add(leftTitle);

            // 右：参数明细
            Panel rightCard = PageUi.Card();
            rightCard.Dock = DockStyle.Fill;
            rightCard.Margin = new Padding(0);
            rightCard.Padding = new Padding(10, 8, 10, 10);

            Label rightTitle = new Label();
            rightTitle.Text = "配方参数（参数值列可直接编辑）";
            rightTitle.Dock = DockStyle.Top;
            rightTitle.Height = 28;
            rightTitle.TextAlign = ContentAlignment.MiddleLeft;
            rightTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            rightTitle.ForeColor = PageUi.TextColor;
            rightTitle.BackColor = Color.Transparent;

            _lblCurrent = new Label();
            _lblCurrent.Dock = DockStyle.Top;
            _lblCurrent.Height = 26;
            _lblCurrent.TextAlign = ContentAlignment.MiddleLeft;
            _lblCurrent.Font = new Font("微软雅黑", 9F);
            _lblCurrent.ForeColor = PageUi.SubColor;
            _lblCurrent.BackColor = Color.Transparent;
            _lblCurrent.Text = "未选择配方";

            _gridParams = PageUi.Grid();
            _gridParams.ReadOnly = false;
            _gridParams.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            _gridParams.AutoGenerateColumns = false;

            AddParamColumn("name", "参数名", "Name", 90, true);
            AddParamColumn("value", "参数值", "Value", 60, false);
            AddParamColumn("unit", "单位", "Unit", 45, true);
            AddParamColumn("type", "类型", "TypeText", 45, true);
            AddParamColumn("remark", "说明", "Remark", 120, true);
            _gridParams.DataError += (s, e) => { e.ThrowException = false; e.Cancel = true; };

            rightCard.Controls.Add(_gridParams);
            rightCard.Controls.Add(_lblCurrent);
            rightCard.Controls.Add(rightTitle);

            split.Controls.Add(leftCard, 0, 0);
            split.Controls.Add(rightCard, 1, 0);

            layout.Controls.Add(kpi, 0, 0);
            layout.Controls.Add(split, 0, 1);
            Body.Controls.Add(layout);
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            LoadRecipes();
        }

        protected override void OnPageVisible()
        {
            // 切回来时配方可能被别处改过，重新拉一次；保留当前选中的配方 Id
            LoadRecipes();
        }

        #endregion

        #region 配方列表

        private void LoadRecipes()
        {
            Guard("加载配方列表", () =>
            {
                if (!RequireDb()) return;

                int keepId = _selected == null ? 0 : _selected.Id;

                _recipes.Clear();
                _recipes.AddRange(FreeSQLHelper.GetList<Recipe>(null, r => r.Id));

                _gridRecipes.SuspendLayout();
                _gridRecipes.Rows.Clear();
                foreach (Recipe r in _recipes)
                {
                    int index = _gridRecipes.Rows.Add(
                        r.RecipeCode,
                        r.RecipeName,
                        "V" + r.Version,
                        r.Status.ToText(),
                        r.IsDefault ? "★" : "");
                    // 行 Tag 记下配方 Id，避免依赖行号（排序/刷新后会错位）
                    _gridRecipes.Rows[index].Tag = r.Id;
                    if (r.Status == RecipeStatus.Disabled)
                        _gridRecipes.Rows[index].DefaultCellStyle.ForeColor = PageUi.SubColor;
                }
                _gridRecipes.ResumeLayout();

                _lblRecipeCount.Text = _recipes.Count.ToString();
                _lblEnabledCount.Text = _recipes.Count(r => r.Status == RecipeStatus.Enabled).ToString();

                // 恢复选中项
                if (_recipes.Count == 0)
                {
                    _selected = null;
                    _params.Clear();
                    _gridParams.DataSource = new BindingList<ParamRow>(_params);
                    _lblCurrent.Text = "数据库里还没有配方";
                    _lblParamCount.Text = "0";
                    SetStatus("未找到配方，请先在【配方管理】中建立配方。", true);
                    return;
                }

                int targetRow = 0;
                if (keepId > 0)
                {
                    for (int i = 0; i < _gridRecipes.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(_gridRecipes.Rows[i].Tag) == keepId) { targetRow = i; break; }
                    }
                }

                _gridRecipes.CurrentCell = _gridRecipes.Rows[targetRow].Cells[0];
                LoadParams(_recipes[targetRow]);
                SetStatus("共 " + _recipes.Count + " 个配方。");
            });
        }

        private void GridRecipes_SelectionChanged(object sender, EventArgs e)
        {
            if (_gridRecipes.CurrentRow == null) return;
            int id = Convert.ToInt32(_gridRecipes.CurrentRow.Tag);
            Recipe recipe = _recipes.FirstOrDefault(r => r.Id == id);
            if (recipe == null || recipe == _selected) return;

            LoadParams(recipe);
        }

        #endregion

        #region 参数明细

        private void LoadParams(Recipe recipe)
        {
            _selected = recipe;
            if (recipe == null) return;

            Guard("加载配方参数", () =>
            {
                _params.Clear();

                foreach (ParamDef def in MainParams)
                {
                    double? value = GetMainValue(recipe, def.Key);
                    ParamRow row = new ParamRow();
                    row.Key = def.Key;
                    row.Name = def.Name;
                    row.Unit = def.Unit;
                    row.Value = value.HasValue ? value.Value.ToString("0.####") : "";
                    row.IsMain = true;
                    row.Remark = "";
                    _params.Add(row);
                }

                List<RecipeParam> extras = FreeSQLHelper.GetList<RecipeParam>(
                    p => p.RecipeId == recipe.Id, p => p.SortNo);
                foreach (RecipeParam p in extras)
                {
                    ParamRow row = new ParamRow();
                    row.Key = p.ParamKey;
                    row.Name = p.ParamName;
                    row.Unit = p.Unit;
                    row.Value = p.ParamValue;
                    row.IsMain = false;
                    row.Id = p.Id;
                    row.Remark = p.Remark;
                    _params.Add(row);
                }

                _gridParams.DataSource = new BindingList<ParamRow>(_params);

                _lblCurrent.Text = string.Format("{0} {1}　版本 V{2}　状态 {3}　焊接方式 {4}",
                    recipe.RecipeCode, recipe.RecipeName, recipe.Version, recipe.Status.ToText(),
                    WeldModeText(recipe.WeldMode));
                _lblParamCount.Text = _params.Count.ToString();
            });
        }

        /// <summary>焊接方式的中文名（WeldMethod 在 EnumText.ToText 里没有映射，这里补一个）</summary>
        private static string WeldModeText(WeldMethod mode)
        {
            switch (mode)
            {
                case WeldMethod.MigMag: return "MIG/MAG";
                case WeldMethod.Tig: return "TIG";
                case WeldMethod.Laser: return "激光焊";
                case WeldMethod.Spot: return "电阻点焊";
                case WeldMethod.Saw: return "埋弧焊";
                default: return mode.ToString();
            }
        }

        /// <summary>按 Key 取 Recipe 上的主参数值（新增主参数时只改 MainParams 与这里两处）</summary>
        private static double? GetMainValue(Recipe r, string key)
        {
            switch (key)
            {
                case "WeldCurrent": return r.WeldCurrent;
                case "WeldVoltage": return r.WeldVoltage;
                case "WeldSpeed": return r.WeldSpeed;
                case "WireFeedSpeed": return r.WireFeedSpeed;
                case "WireDiameter": return r.WireDiameter;
                case "GasFlow": return r.GasFlow;
                case "PreHeatTime": return r.PreHeatTime;
                case "WeldTime": return r.WeldTime;
                case "PostFlowTime": return r.PostFlowTime;
                case "PeakCurrent": return r.PeakCurrent;
                case "BaseCurrent": return r.BaseCurrent;
                case "PulseFreq": return r.PulseFreq;
                case "PulseDuty": return r.PulseDuty;
                case "ArcLength": return r.ArcLength;
                default: return null;
            }
        }

        /// <summary>把界面上的值写回 Recipe；空字符串表示"不设置该参数"（落库为 NULL）</summary>
        private static bool SetMainValue(Recipe r, string key, string text)
        {
            double parsed;
            double? value = null;
            if (!string.IsNullOrWhiteSpace(text))
            {
                if (!double.TryParse(text.Trim(), out parsed))
                    return false;   // 非法数字由调用方报错，避免把脏数据写进配方
                value = parsed;
            }

            switch (key)
            {
                case "WeldCurrent": r.WeldCurrent = value; break;
                case "WeldVoltage": r.WeldVoltage = value; break;
                case "WeldSpeed": r.WeldSpeed = value; break;
                case "WireFeedSpeed": r.WireFeedSpeed = value; break;
                case "WireDiameter": r.WireDiameter = value; break;
                case "GasFlow": r.GasFlow = value; break;
                case "PreHeatTime": r.PreHeatTime = value; break;
                case "WeldTime": r.WeldTime = value; break;
                case "PostFlowTime": r.PostFlowTime = value; break;
                case "PeakCurrent": r.PeakCurrent = value; break;
                case "BaseCurrent": r.BaseCurrent = value; break;
                case "PulseFreq": r.PulseFreq = value; break;
                case "PulseDuty": r.PulseDuty = value; break;
                case "ArcLength": r.ArcLength = value; break;
                default: return false;
            }
            return true;
        }

        private void SaveParams()
        {
            if (_selected == null)
            {
                SetStatus("请先在左侧选择一个配方。", true);
                return;
            }

            Guard("保存配方参数", () =>
            {
                if (!RequireDb()) return;

                _gridParams.EndEdit();

                Recipe recipe = _selected;
                List<string> errors = new List<string>();

                foreach (ParamRow row in _params)
                {
                    if (row.IsMain)
                    {
                        if (!SetMainValue(recipe, row.Key, row.Value))
                            errors.Add(row.Name + "：\"" + row.Value + "\" 不是有效数字");
                    }
                    else
                    {
                        // 扩展参数只更新值，避免整行回写把别的字段（排序号等）覆盖掉
                        if (row.Id > 0)
                            FreeSQLHelper.UpdateField<RecipeParam, string>(
                                p => p.Id == row.Id, p => p.ParamValue, row.Value);
                    }
                }

                if (errors.Count > 0)
                {
                    SetStatus("有 " + errors.Count + " 项参数格式不正确，未保存：" + string.Join("；", errors), true);
                    return;
                }

                recipe.UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                FreeSQLHelper.Update(recipe);

                LogHelper.Info(string.Format("配方参数已保存：{0} {1}", recipe.RecipeCode, recipe.RecipeName), "Database");
                SetStatus("已保存配方「" + recipe.RecipeCode + " " + recipe.RecipeName + "」的参数（" + _params.Count + " 项）。");
            });
        }

        private void EnableSelected()
        {
            if (_selected == null)
            {
                SetStatus("请先在左侧选择一个配方。", true);
                return;
            }

            if (MessageBox.Show(this, "把配方「" + _selected.RecipeCode + " " + _selected.RecipeName + "」设为启用状态？",
                    "启用配方", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Guard("启用配方", () =>
            {
                if (!RequireDb()) return;

                FreeSQLHelper.UpdateField<Recipe, RecipeStatus>(r => r.Id == _selected.Id, r => r.Status, RecipeStatus.Enabled);
                _selected.Status = RecipeStatus.Enabled;

                LogHelper.Info("配方已启用：" + _selected.RecipeCode, "Database");
                SetStatus("配方「" + _selected.RecipeCode + "」已设为启用。");
                LoadRecipes();
            });
        }

        private void AddExtraParam()
        {
            if (_selected == null)
            {
                SetStatus("请先在左侧选择一个配方。", true);
                return;
            }

            string key, name, unit, value;
            if (!PromptExtraParam(out key, out name, out unit, out value)) return;

            Guard("新增扩展参数", () =>
            {
                if (!RequireDb()) return;

                RecipeParam param = new RecipeParam();
                param.RecipeId = _selected.Id;
                param.ParamKey = key;
                param.ParamName = name;
                param.ParamValue = value;
                param.Unit = unit;
                param.SortNo = FreeSQLHelper.Count<RecipeParam>(p => p.RecipeId == _selected.Id) > 0
                    ? (int)FreeSQLHelper.Count<RecipeParam>(p => p.RecipeId == _selected.Id) + 1
                    : 1;
                param.Remark = "界面新增";
                param.CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                FreeSQLHelper.Insert(param);

                SetStatus("已新增扩展参数「" + name + "」。");
                LoadParams(_selected);
            });
        }

        private void RemoveExtraParam()
        {
            if (_gridParams.CurrentRow == null)
            {
                SetStatus("请先在参数表里选中要删除的行。", true);
                return;
            }

            ParamRow row = _gridParams.CurrentRow.DataBoundItem as ParamRow;
            if (row == null) return;

            if (row.IsMain)
            {
                SetStatus("主参数是配方固定列，不能删除；如需清空请把参数值改成空。", true);
                return;
            }

            if (MessageBox.Show(this, "确定删除扩展参数「" + row.Name + "」？", "删除确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Guard("删除扩展参数", () =>
            {
                if (!RequireDb()) return;

                FreeSQLHelper.DeleteById<RecipeParam>(row.Id);
                SetStatus("已删除扩展参数「" + row.Name + "」。");
                LoadParams(_selected);
            });
        }

        /// <summary>
        /// 新增扩展参数的小弹窗：4 个输入框（键名/显示名/单位/初始值）。
        /// 参数只加 4 个，单独做个 Form 类比引 Microsoft.VisualBasic 交互框更可控（能校验必填）。
        /// </summary>
        private bool PromptExtraParam(out string key, out string name, out string unit, out string value)
        {
            key = name = unit = value = "";

            using (Form form = new Form())
            {
                form.Text = "新增扩展参数";
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ClientSize = new Size(360, 232);
                form.Font = PageUi.BodyFont;

                TableLayoutPanel panel = new TableLayoutPanel();
                panel.Dock = DockStyle.Fill;
                panel.Padding = new Padding(16, 12, 16, 12);
                panel.ColumnCount = 2;
                panel.RowCount = 5;
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                for (int i = 0; i < 5; i++) panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

                TextBox txtKey = new TextBox { Dock = DockStyle.Fill, Font = PageUi.BodyFont };
                TextBox txtName = new TextBox { Dock = DockStyle.Fill, Font = PageUi.BodyFont };
                TextBox txtUnit = new TextBox { Dock = DockStyle.Fill, Font = PageUi.BodyFont };
                TextBox txtValue = new TextBox { Dock = DockStyle.Fill, Font = PageUi.BodyFont };

                panel.Controls.Add(PageUi.Caption("参数键名"), 0, 0);
                panel.Controls.Add(txtKey, 1, 0);
                panel.Controls.Add(PageUi.Caption("显示名称"), 0, 1);
                panel.Controls.Add(txtName, 1, 1);
                panel.Controls.Add(PageUi.Caption("单位"), 0, 2);
                panel.Controls.Add(txtUnit, 1, 2);
                panel.Controls.Add(PageUi.Caption("初始值"), 0, 3);
                panel.Controls.Add(txtValue, 1, 3);

                FlowLayoutPanel buttons = new FlowLayoutPanel();
                buttons.Dock = DockStyle.Fill;
                buttons.FlowDirection = FlowDirection.RightToLeft;

                Button ok = PageUi.FlatButton("确定", 80, true);
                ok.DialogResult = DialogResult.OK;
                Button cancel = PageUi.FlatButton("取消", 80, false);
                cancel.DialogResult = DialogResult.Cancel;

                buttons.Controls.Add(ok);
                buttons.Controls.Add(cancel);
                panel.Controls.Add(buttons, 0, 4);
                panel.SetColumnSpan(buttons, 2);

                form.Controls.Add(panel);
                form.AcceptButton = ok;
                form.CancelButton = cancel;

                // 必填校验：键名/显示名不能为空，否则取消提交
                ok.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtKey.Text) || string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show(form, "参数键名与显示名称不能为空。", "提示",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        form.DialogResult = DialogResult.None;
                    }
                };

                if (form.ShowDialog(this) != DialogResult.OK) return false;

                key = txtKey.Text.Trim();
                name = txtName.Text.Trim();
                unit = txtUnit.Text.Trim();
                value = txtValue.Text.Trim();
                return true;
            }
        }

        #endregion

        #region 表格列

        private void AddParamColumn(string name, string header, string property, int weight, bool readOnly)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.DataPropertyName = property;
            col.FillWeight = Math.Max(20, weight);
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.ReadOnly = readOnly;
            _gridParams.Columns.Add(col);
        }

        #endregion

        #region 数据模型

        /// <summary>参数表的一行：既可能是主参数，也可能是扩展参数</summary>
        public class ParamRow
        {
            /// <summary>主参数：Recipe 的属性名；扩展参数：tb_recipe_param.param_key</summary>
            public string Key { get; set; }

            public string Name { get; set; }
            public string Value { get; set; }
            public string Unit { get; set; }

            /// <summary>true = 主参数（写回 tb_recipe 列），false = 扩展参数（写回 tb_recipe_param）</summary>
            public bool IsMain { get; set; }

            /// <summary>扩展参数的主键；主参数为 0</summary>
            public int Id { get; set; }

            public string Remark { get; set; }

            /// <summary>界面显示的类型列</summary>
            public string TypeText
            {
                get { return IsMain ? "主参数" : "扩展"; }
            }
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ParamControlUC
            // 
            this.Name = "ParamControlUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}