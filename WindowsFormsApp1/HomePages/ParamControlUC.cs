using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 参数管控页：按产品维护「工艺参数（配方）」与「机台运行参数」。
    ///
    /// 代码分成两个文件：
    ///   - ParamControlUC.Designer.cs：只有控件声明 / 位置 / 属性，VS 设计器可直接拖；
    ///   - 本文件：数据绑定、校验、落库、PLC 下发与回读、变更留痕。
    ///
    /// 页面结构（从上到下）：
    ///   标题栏 → 工具条（刷新/新建/另存新版本/设为默认/对比默认/删除/从 PLC 读取/下发到 PLC）
    ///   → 左侧「产品 + 配方列表」/ 右侧「工艺参数表单 + 机台运行参数键值表 + 保存」
    ///   → 底部状态条。
    ///
    /// 数据落库：
    ///   tb_product（产品）→ 下拉框；tb_recipe（配方主表，通用工艺参数固化为列）
    ///   → 左侧列表 + 右侧工艺参数表单；tb_recipe_param（配方私有键值参数）
    ///   → 右侧「机台运行参数」表格；tb_operate_log → 新增/修改/删除/下发留痕。
    ///
    /// 机台运行参数的 PLC 地址存在 tb_recipe_param.remark 的固定前缀里，格式：
    ///   "PLC=DB102.DBD60 | 送丝提前量说明"
    ///   地址支持 DB102.DBD4（Real）/ DB102.DBW10（Int16）/ DB102.DBX12.3（Bool）/ DB102.DBB20（Byte），
    ///   不填地址则只入库、不下发。
    ///
    /// 工艺参数在「工艺参数 DB」（通讯设置.通讯设置.PLC.DB块号.工艺参数，默认 DB102）中的固定布局：
    ///   0/4/8/12/16/20/24/28/32/36/40/44/48/52 依次为 14 个 Real：
    ///   电流、电压、速度、送丝速度、焊丝直径、气流量、预热、焊接时长、滞后送气、峰值、基值、脉冲频率、占空比、弧长修正；
    ///   56 = 焊接方式（Int16，<see cref="WeldMethod"/>）；60 = 气体类型（String[20]）。
    ///   改 DB 布局时只需改本文件的 <see cref="ProcessOffsets"/> 与两个偏移常量。
    ///
    /// 约定：数值框填 0 表示「未设置」（落库为 NULL，下发时跳过），避免把 0 A 之类误写进 PLC。
    /// </summary>
    public partial class ParamControlUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类（Logs\Param\yyyy-MM-dd.log）</summary>
        private const string LogCategory = "Param";

        /// <summary>时间格式，与 Entity 里各表的字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "参数管控";

        /// <summary>机台参数备注里 PLC 地址的固定前缀</summary>
        private const string AddressPrefix = "PLC=";

        /// <summary>地址与备注文本之间的分隔符</summary>
        private const string RemarkSeparator = " | ";

        /// <summary>工艺参数在工艺参数 DB 内的固定偏移（Real，每项 4 字节），顺序与 <see cref="_numericFields"/> 一致</summary>
        private static readonly int[] ProcessOffsets = { 0, 4, 8, 12, 16, 20, 24, 28, 32, 36, 40, 44, 48, 52 };

        /// <summary>焊接方式（Int16）的偏移</summary>
        private const int OffsetWeldMode = 56;

        /// <summary>气体类型（String[20]）的偏移</summary>
        private const int OffsetGasType = 60;

        /// <summary>PLC 地址解析：DB102.DBD4 / DB102.DBW10 / DB102.DBX12.3 / DB102.DBB20</summary>
        private static readonly Regex AddressRegex = new Regex(
            @"^DB(?<db>\d+)\s*\.\s*(?<kind>DBD|DBW|DBX|DBB)\s*(?<byte>\d+)(?:\s*\.\s*(?<bit>[0-7]))?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        #endregion

        #region 字段

        /// <summary>当前产品的配方列表（与 gridRecipes 行一一对应，行 Tag 指回对象）</summary>
        private readonly List<Recipe> _recipes = new List<Recipe>();

        /// <summary>14 个数值工艺参数：控件 + 取值/赋值委托</summary>
        private readonly List<NumericField> _numericFields = new List<NumericField>();

        /// <summary>正在编辑的配方；Id=0 表示「新建未保存」，null 表示没有选中</summary>
        private Recipe _editingRecipe;

        /// <summary>绑定数据到界面期间置 true，用于屏蔽「值变化 → 脏标记」等事件</summary>
        private bool _binding;

        /// <summary>界面上的参数是否已被改动（切换配方时提示放弃）</summary>
        private bool _dirty;

        /// <summary>运行参数（缓存，避免 RuntimeSettings.Load 反复读 JSON）</summary>
        private RuntimeSettings _settings;

        /// <summary>表结构已同步过一次</summary>
        private bool _tablesReady;

        /// <summary>配方编码 / 名称输入框（放在 tableProcess 第 1 行，Designer 里只搭表格骨架）</summary>
        private TextBox _txtRecipeCode;
        private TextBox _txtRecipeName;

        /// <summary>焊接方式 / 气体类型</summary>
        private ComboBox _cboWeldMode;
        private ComboBox _cboGasType;

        #endregion

        #region 内部类型

        /// <summary>数值工艺参数定义：标题 + 单位 + 从配方取值 / 写回配方</summary>
        private sealed class NumericFieldDef
        {
            public string Caption;
            public string Unit;
            public Func<Recipe, double?> Getter;
            public Action<Recipe, double?> Setter;
        }

        /// <summary>界面上的一个数值参数控件</summary>
        private sealed class NumericField
        {
            public string Caption;
            public string Unit;
            public NumericUpDown Editor;
            public Func<Recipe, double?> Getter;
            public Action<Recipe, double?> Setter;

            /// <summary>读取界面值：0 视为未设置（返回 null）</summary>
            public double? Value
            {
                get { return Editor.Value == 0m ? (double?)null : (double)Editor.Value; }
            }
        }

        /// <summary>下拉框项：枚举值 + 中文文本</summary>
        private sealed class EnumItem
        {
            public readonly int Value;
            public readonly string Text;

            public EnumItem(int value, string text)
            {
                Value = value;
                Text = text;
            }

            public override string ToString()
            {
                return Text;
            }
        }

        /// <summary>PLC 写入目标：DB 块号 + 字节偏移（+ 位偏移）+ 数据类型</summary>
        private sealed class PlcTarget
        {
            public int Db;
            public int ByteOffset;
            public int BitOffset;
            public string Kind;      // DBD / DBW / DBX / DBB

            public string Text
            {
                get
                {
                    return Kind == "DBX"
                        ? string.Format("DB{0}.DBX{1}.{2}", Db, ByteOffset, BitOffset)
                        : string.Format("DB{0}.{1}{2}", Db, Kind, ByteOffset);
                }
            }
        }

        #endregion

        #region 构造与生命周期

        public ParamControlUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：建控件、建表头、读配置、加载数据（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            // 先建控件（标签/数值框），再按实测文字宽度做 DPI 适配，顺序不能倒
            BuildProcessEditor();
            BuildRecipeColumns();
            BuildParamColumns();
            ApplyDpiLayout();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                _settings = new RuntimeSettings();
                LogHelper.Warn("读取运行设置失败，按默认 DB 块号工作：" + ex.Message, LogCategory);
            }

            EnsureTables();
            RefreshAll(true);
        }

        /// <summary>每次显示：重新查一遍产品与配方（别人可能刚改过）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (IsLoaded) RefreshAll(false);
        }

        /// <summary>统一挂事件：Designer 只负责布局，事件在这里集中管理</summary>
        private void WireEvents()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnNewRecipe.Click += BtnNewRecipe_Click;
            btnNewVersion.Click += BtnNewVersion_Click;
            btnSetDefault.Click += BtnSetDefault_Click;
            btnCompare.Click += BtnCompare_Click;
            btnDelete.Click += BtnDelete_Click;
            btnReadPlc.Click += BtnReadPlc_Click;
            btnWritePlc.Click += BtnWritePlc_Click;

            btnSave.Click += BtnSave_Click;
            btnAddProduct.Click += BtnAddProduct_Click;
            btnAddParam.Click += BtnAddParam_Click;
            btnDelParam.Click += BtnDelParam_Click;

            cboProduct.SelectedIndexChanged += CboProduct_SelectedIndexChanged;
            gridRecipes.SelectionChanged += GridRecipes_SelectionChanged;
            gridParam.CellValueChanged += GridParam_CellValueChanged;
            gridParam.RowsAdded += GridParam_RowsChanged;
            gridParam.UserDeletingRow += GridParam_UserDeletingRow;

            // 窗口拖动缩放时重排左右分栏
            this.Resize += ParamControlUC_Resize;
        }

        private void ParamControlUC_Resize(object sender, EventArgs e)
        {
            LayoutResponsive();
        }

        #endregion

        #region 界面构建

        /// <summary>按 DPI / 字体缩放固定高度与固定宽度，避免标题、状态条、标签被截断</summary>
        private void ApplyDpiLayout()
        {
            panelHeader.Height = Px(64);
            labelTitle.Height = Px(30);
            labelDescription.Height = Px(18);

            panelProduct.Height = Px(40);
            labelProduct.Width = TextRenderer.MeasureText("产品：", labelProduct.Font).Width + Px(6);
            cboProduct.Location = new Point(labelProduct.Width + Px(2), cboProduct.Location.Y);
            btnAddProduct.Size = new Size(
                TextRenderer.MeasureText("新增产品", btnAddProduct.Font).Width + Px(18), Px(28));

            panelStatus.Height = Px(30);
            lblDataHint.Width = Px(320);

            panelSave.Height = Px(40);
            btnSave.Size = new Size(Px(120), Px(34));

            gbMachine.Height = Px(150);
            flowParamButtons.Height = Px(34);
            btnAddParam.Size = new Size(TextRenderer.MeasureText("增加一行", btnAddParam.Font).Width + Px(16), Px(28));
            btnDelParam.Size = new Size(TextRenderer.MeasureText("删除选中行", btnDelParam.Font).Width + Px(16), Px(28));

            // 行高：按数值框实际高度 + 上下留白，避免固定 34 被放大后表单项被压在一起
            int rowHeight = Px(30);
            foreach (NumericField field in _numericFields)
            {
                int need = field.Editor.PreferredSize.Height + Px(4);
                if (need > rowHeight) rowHeight = need;
            }
            for (int i = 0; i < tableProcess.RowStyles.Count; i++)
            {
                tableProcess.RowStyles[i].Height = rowHeight;
            }
            tableProcess.Height = rowHeight * tableProcess.RowCount;

            FitProcessColumns();
            LayoutResponsive();
        }

        /// <summary>
        /// 窗口变大变小时重排左右分栏与下半区高度：
        /// 左列表固定不超过 Px(424)，右侧至少留 Px(430)；机台参数区高度不超过可用高度的 1/3。
        /// </summary>
        private void LayoutResponsive()
        {
            int width = splitMain.Width;
            if (width <= Px(240)) return;   // 还没完成布局，先不折腾

            int desired = Px(424);
            int rightMin = Px(430);
            int max = width - rightMin;
            int distance = desired;

            if (max < Px(240))
            {
                // 窗口太窄：左右各占一半，避免右侧被完全挤掉
                distance = Math.Max(Px(180), width / 3);
            }
            else if (distance > max)
            {
                distance = max;
            }

            if (distance > 0 && Math.Abs(splitMain.SplitterDistance - distance) > Px(6))
            {
                try
                {
                    splitMain.SplitterDistance = Math.Min(distance, width - Px(120));
                }
                catch (ArgumentOutOfRangeException)
                {
                    // 窗口还在极端尺寸（最小化/还原瞬间），下一轮 Resize 会再算
                }
            }

            int available = splitMain.Height;
            int machine = Px(150);
            if (available > 0)
            {
                int cap = Math.Max(Px(110), available / 3);
                if (machine > cap) machine = cap;
            }
            if (gbMachine.Height != machine) gbMachine.Height = machine;
        }

        /// <summary>标签列宽按最长标签的实测宽度算，避免中文标签或单位被截断</summary>
        private void FitProcessColumns()
        {
            int left = 0;
            int right = 0;

            foreach (Control control in tableProcess.Controls)
            {
                Label label = control as Label;
                if (label == null) continue;

                int width = TextRenderer.MeasureText(label.Text, label.Font).Width + Px(10);
                int column = tableProcess.GetColumn(label);
                if (column == 0 && width > left) left = width;
                if (column == 2 && width > right) right = width;
            }

            if (left > 0) tableProcess.ColumnStyles[0].Width = Math.Max(Px(96), left);
            if (right > 0) tableProcess.ColumnStyles[2].Width = Math.Max(Px(96), right);
        }

        /// <summary>
        /// 搭建「工艺参数」编辑区：配方编码/名称、焊接方式/气体类型、14 个数值参数。
        /// 表格行列骨架在 Designer 的 tableProcess 里，这里只往单元格里填控件。
        /// </summary>
        private void BuildProcessEditor()
        {
            tableProcess.SuspendLayout();
            tableProcess.Controls.Clear();
            _numericFields.Clear();

            // 第 1 行：配方编码 / 配方名称
            _txtRecipeCode = CreateEditorText("配方编码，如 R-1001");
            _txtRecipeName = CreateEditorText("配方名称，如 Q235 直缝焊");
            AddCellLabel(0, 0, "配方编码");
            tableProcess.Controls.Add(_txtRecipeCode, 1, 0);
            AddCellLabel(0, 2, "配方名称");
            tableProcess.Controls.Add(_txtRecipeName, 3, 0);

            // 第 2 行：焊接方式 / 气体类型
            _cboWeldMode = CreateEditorCombo(true);
            _cboGasType = CreateEditorCombo(false);
            foreach (WeldMethod method in Enum.GetValues(typeof(WeldMethod)))
            {
                _cboWeldMode.Items.Add(new EnumItem((int)method, WeldModeText(method)));
            }
            _cboGasType.Items.AddRange(new object[] { "Ar", "CO2", "Ar+CO2", "Ar+He", "无" });

            AddCellLabel(1, 0, "焊接方式");
            tableProcess.Controls.Add(_cboWeldMode, 1, 1);
            AddCellLabel(1, 2, "气体类型");
            tableProcess.Controls.Add(_cboGasType, 3, 1);

            // 第 3 行起：14 个数值参数，两列并排
            NumericFieldDef[] defs =
            {
                new NumericFieldDef { Caption = "焊接电流", Unit = "A",      Getter = r => r.WeldCurrent,   Setter = (r, v) => r.WeldCurrent = v },
                new NumericFieldDef { Caption = "电弧电压", Unit = "V",      Getter = r => r.WeldVoltage,   Setter = (r, v) => r.WeldVoltage = v },
                new NumericFieldDef { Caption = "焊接速度", Unit = "mm/min", Getter = r => r.WeldSpeed,     Setter = (r, v) => r.WeldSpeed = v },
                new NumericFieldDef { Caption = "送丝速度", Unit = "m/min",  Getter = r => r.WireFeedSpeed, Setter = (r, v) => r.WireFeedSpeed = v },
                new NumericFieldDef { Caption = "焊丝直径", Unit = "mm",     Getter = r => r.WireDiameter,  Setter = (r, v) => r.WireDiameter = v },
                new NumericFieldDef { Caption = "保护气流量", Unit = "L/min", Getter = r => r.GasFlow,      Setter = (r, v) => r.GasFlow = v },
                new NumericFieldDef { Caption = "预热时间", Unit = "ms",     Getter = r => r.PreHeatTime,   Setter = (r, v) => r.PreHeatTime = v },
                new NumericFieldDef { Caption = "焊接时长", Unit = "s",      Getter = r => r.WeldTime,      Setter = (r, v) => r.WeldTime = v },
                new NumericFieldDef { Caption = "滞后送气", Unit = "s",      Getter = r => r.PostFlowTime,  Setter = (r, v) => r.PostFlowTime = v },
                new NumericFieldDef { Caption = "峰值电流", Unit = "A",      Getter = r => r.PeakCurrent,   Setter = (r, v) => r.PeakCurrent = v },
                new NumericFieldDef { Caption = "基值电流", Unit = "A",      Getter = r => r.BaseCurrent,   Setter = (r, v) => r.BaseCurrent = v },
                new NumericFieldDef { Caption = "脉冲频率", Unit = "Hz",     Getter = r => r.PulseFreq,     Setter = (r, v) => r.PulseFreq = v },
                new NumericFieldDef { Caption = "脉冲占空比", Unit = "%",    Getter = r => r.PulseDuty,     Setter = (r, v) => r.PulseDuty = v },
                new NumericFieldDef { Caption = "弧长修正", Unit = "%",      Getter = r => r.ArcLength,     Setter = (r, v) => r.ArcLength = v }
            };

            for (int i = 0; i < defs.Length; i++)
            {
                int row = 2 + i / 2;          // 第 3 行开始
                int labelCol = (i % 2) * 2;   // 0 或 2
                NumericUpDown editor = CreateEditorNumber(defs[i].Caption, defs[i].Unit);

                AddCellLabel(row, labelCol, defs[i].Caption);
                tableProcess.Controls.Add(editor, labelCol + 1, row);

                _numericFields.Add(new NumericField
                {
                    Caption = defs[i].Caption,
                    Unit = defs[i].Unit,
                    Editor = editor,
                    Getter = defs[i].Getter,
                    Setter = defs[i].Setter
                });
            }

            tableProcess.ResumeLayout();
            tableProcess.Height = Px(34) * tableProcess.RowCount;
        }

        /// <summary>配方列表列：编码 / 名称 / 版本 / 状态 / 默认 / 更新时间</summary>
        private void BuildRecipeColumns()
        {
            gridRecipes.Columns.Clear();

            gridRecipes.Columns.Add(CreateTextColumn("colCode", "编码", 22F));
            gridRecipes.Columns.Add(CreateTextColumn("colName", "配方名称", 22F));
            gridRecipes.Columns.Add(CreateTextColumn("colVersion", "版本", 10F));
            gridRecipes.Columns.Add(CreateTextColumn("colStatus", "状态", 11F));
            gridRecipes.Columns.Add(CreateTextColumn("colDefault", "默认", 9F));
            gridRecipes.Columns.Add(CreateTextColumn("colUpdate", "更新时间", 26F));
        }

        /// <summary>机台运行参数列：键 / 名称 / 值 / 单位 / PLC 地址 / 说明（均可编辑）</summary>
        private void BuildParamColumns()
        {
            gridParam.Columns.Clear();

            DataGridViewTextBoxColumn colKey = CreateTextColumn("colKey", "参数键", 0F);
            colKey.Width = Px(130);
            DataGridViewTextBoxColumn colName = CreateTextColumn("colName", "参数名", 0F);
            colName.Width = Px(130);
            DataGridViewTextBoxColumn colValue = CreateTextColumn("colValue", "参数值", 0F);
            colValue.Width = Px(90);
            DataGridViewTextBoxColumn colUnit = CreateTextColumn("colUnit", "单位", 0F);
            colUnit.Width = Px(64);
            DataGridViewTextBoxColumn colAddress = CreateTextColumn("colAddress", "PLC 地址", 0F);
            colAddress.Width = Px(128);
            DataGridViewTextBoxColumn colRemark = CreateTextColumn("colRemark", "说明", 0F);
            colRemark.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colRemark.MinimumWidth = Px(80);

            colAddress.ToolTipText = "形如 DB102.DBD60（Real）/ DB102.DBW10（Int16）/ DB102.DBX12.3（Bool），留空则只入库不下发";
            colKey.ToolTipText = "配方内唯一，用于程序按名称取参数，如 PreheatDelay";

            gridParam.Columns.AddRange(new DataGridViewColumn[]
            {
                colKey, colName, colValue, colUnit, colAddress, colRemark
            });
            gridParam.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        }

        private static DataGridViewTextBoxColumn CreateTextColumn(string name, string header, float fillWeight)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.ReadOnly = false;
            if (fillWeight > 0f)
            {
                col.FillWeight = fillWeight;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            return col;
        }

        private Label AddCellLabel(int row, int column, string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleRight;
            label.ForeColor = Color.FromArgb(78, 82, 90);
            label.Font = new Font("微软雅黑", 9F);

            // 数值参数把单位挂在标签上，省一列宽度
            if (!string.IsNullOrEmpty(text))
            {
                string unit = GetUnitOf(text);
                if (!string.IsNullOrEmpty(unit)) label.Text = text + "(" + unit + ")";
            }

            tableProcess.Controls.Add(label, column, row);
            return label;
        }

        /// <summary>标签上要显示的单位：从已登记的数值参数定义里查（未登记返回空）</summary>
        private string GetUnitOf(string caption)
        {
            return _fieldUnits.ContainsKey(caption) ? _fieldUnits[caption] : string.Empty;
        }

        /// <summary>数值参数标题 → 单位（用于标签显示）</summary>
        private readonly Dictionary<string, string> _fieldUnits = new Dictionary<string, string>();

        private TextBox CreateEditorText(string hint)
        {
            TextBox box = new TextBox();
            box.Font = new Font("微软雅黑", 9F);
            box.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            box.Margin = new Padding(6, 6, 6, 4);
            toolTip1.SetToolTip(box, hint);

            box.TextChanged += EditorChanged;
            return box;
        }

        private ComboBox CreateEditorCombo(bool dropDownList)
        {
            ComboBox combo = new ComboBox();
            combo.Font = new Font("微软雅黑", 9F);
            combo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo.Margin = new Padding(6, 5, 6, 4);
            combo.DropDownStyle = dropDownList ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;

            combo.SelectedIndexChanged += EditorChanged;
            combo.TextChanged += EditorChanged;
            return combo;
        }

        private NumericUpDown CreateEditorNumber(string caption, string unit)
        {
            _fieldUnits[caption] = unit;

            NumericUpDown num = new NumericUpDown();
            num.Font = new Font("微软雅黑", 9F);
            num.DecimalPlaces = 2;
            num.Minimum = -1000000m;
            num.Maximum = 1000000m;
            num.Increment = 1m;
            num.TextAlign = HorizontalAlignment.Right;
            num.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            num.Margin = new Padding(6, 5, 6, 4);
            toolTip1.SetToolTip(num, caption + "（" + unit + "），填 0 表示未设置");

            num.ValueChanged += EditorChanged;
            return num;
        }

        /// <summary>界面任意参数被改动 → 打脏标记</summary>
        private void EditorChanged(object sender, EventArgs e)
        {
            if (_binding) return;

            _dirty = true;
            UpdateEditState();
        }

        #endregion

        #region 数据加载

        /// <summary>刷新产品下拉 + 配方列表</summary>
        /// <param name="reloadProducts">true 同时重读产品（首次进入/新增产品后）</param>
        private void RefreshAll(bool reloadProducts)
        {
            if (!EnsureDb())
            {
                SetStatus("数据库未就绪，参数管控不可用", false);
                UpdateDataHint();
                return;
            }

            if (reloadProducts) LoadProducts();
            LoadRecipes();
            UpdateDataHint();
        }

        /// <summary>加载产品到下拉框，尽量保留原选中项</summary>
        private void LoadProducts()
        {
            int selectedId = 0;
            Product selected = cboProduct.SelectedItem as Product;
            if (selected != null) selectedId = selected.Id;

            List<Product> products = new List<Product>();
            try
            {
                products = FreeSQLHelper.GetList<Product>(null, p => p.ProductCode, true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载产品失败", LogCategory);
                SetStatus("加载产品失败：" + ex.Message, false);
            }

            _binding = true;
            try
            {
                cboProduct.DataSource = null;
                cboProduct.DisplayMember = "ProductName";
                cboProduct.ValueMember = "Id";
                cboProduct.DataSource = products;

                if (selectedId > 0)
                {
                    for (int i = 0; i < products.Count; i++)
                    {
                        if (products[i].Id == selectedId)
                        {
                            cboProduct.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            finally
            {
                _binding = false;
            }
        }

        /// <summary>按当前产品加载配方，尽量保留原选中配方</summary>
        private void LoadRecipes()
        {
            int selectedId = _editingRecipe == null ? 0 : _editingRecipe.Id;

            _recipes.Clear();
            gridRecipes.Rows.Clear();

            Product product = cboProduct.SelectedItem as Product;
            if (product == null)
            {
                BindRecipeToEditor(null);
                SetStatus("还没有产品档案，请先点“新增产品”。", false);
                return;
            }

            List<Recipe> list = new List<Recipe>();
            try
            {
                list = FreeSQLHelper.GetList<Recipe>(r => r.ProductId == product.Id, r => r.Version, false);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载配方失败", LogCategory);
                SetStatus("加载配方失败：" + ex.Message, false);
                return;
            }

            // 默认配方排最前，其余按编码 + 版本倒序
            list.Sort(delegate(Recipe a, Recipe b)
            {
                int cmp = b.IsDefault.CompareTo(a.IsDefault);
                if (cmp != 0) return cmp;
                cmp = string.Compare(a.RecipeCode, b.RecipeCode, StringComparison.OrdinalIgnoreCase);
                if (cmp != 0) return cmp;
                return b.Version.CompareTo(a.Version);
            });

            _binding = true;
            try
            {
                foreach (Recipe recipe in list)
                {
                    int index = gridRecipes.Rows.Add(
                        recipe.RecipeCode,
                        recipe.RecipeName,
                        "v" + recipe.Version,
                        recipe.Status.ToText(),
                        recipe.IsDefault ? "默认" : string.Empty,
                        string.IsNullOrEmpty(recipe.UpdateTime) ? recipe.CreateTime : recipe.UpdateTime);

                    DataGridViewRow row = gridRecipes.Rows[index];
                    row.Tag = recipe;

                    if (recipe.Status == RecipeStatus.Disabled)
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 154, 160);
                    if (recipe.IsDefault)
                        row.DefaultCellStyle.Font = new Font(gridRecipes.Font, FontStyle.Bold);

                    _recipes.Add(recipe);
                }
            }
            finally
            {
                _binding = false;
            }

            // 恢复选中：优先原配方，其次默认配方，再退第一条
            int targetRow = FindRecipeRow(selectedId);
            if (targetRow < 0) targetRow = FindDefaultRow();
            if (targetRow < 0 && gridRecipes.Rows.Count > 0) targetRow = 0;

            if (targetRow >= 0)
            {
                // 选中动作会触发 SelectionChanged，这里先屏蔽，选完再显式绑定一次，避免重复加载
                _binding = true;
                try
                {
                    gridRecipes.CurrentCell = gridRecipes.Rows[targetRow].Cells[0];
                    gridRecipes.Rows[targetRow].Selected = true;
                }
                finally
                {
                    _binding = false;
                }

                BindRecipeToEditor(gridRecipes.Rows[targetRow].Tag as Recipe);
            }
            else
            {
                BindRecipeToEditor(null);
                SetStatus("产品「" + product.ProductName + "」下还没有配方，点“新建配方”开始录入。", false);
            }
        }

        private int FindRecipeRow(int recipeId)
        {
            if (recipeId <= 0) return -1;
            for (int i = 0; i < gridRecipes.Rows.Count; i++)
            {
                Recipe r = gridRecipes.Rows[i].Tag as Recipe;
                if (r != null && r.Id == recipeId) return i;
            }
            return -1;
        }

        private int FindDefaultRow()
        {
            for (int i = 0; i < gridRecipes.Rows.Count; i++)
            {
                Recipe r = gridRecipes.Rows[i].Tag as Recipe;
                if (r != null && r.IsDefault) return i;
            }
            return -1;
        }

        /// <summary>把配方铺到右侧编辑区；传 null 表示清空（无选中）</summary>
        private void BindRecipeToEditor(Recipe recipe)
        {
            _binding = true;
            _dirty = false;
            try
            {
                _editingRecipe = recipe;
                bool has = recipe != null;

                _txtRecipeCode.Text = has ? recipe.RecipeCode : string.Empty;
                _txtRecipeName.Text = has ? recipe.RecipeName : string.Empty;

                _cboWeldMode.SelectedIndex = -1;
                if (has)
                {
                    int modeValue = (int)recipe.WeldMode;
                    if (modeValue > 0) _cboWeldMode.SelectedIndex = FindEnumItem(_cboWeldMode, modeValue);
                }

                _cboGasType.Text = has ? recipe.GasType : string.Empty;

                foreach (NumericField field in _numericFields)
                {
                    double? value = has ? field.Getter(recipe) : null;
                    field.Editor.Value = ToEditorValue(field.Editor, value);
                }

                LoadParamRows(recipe);

                gridParam.Enabled = has;
                _txtRecipeCode.Enabled = true;
                _txtRecipeName.Enabled = true;
            }
            finally
            {
                _binding = false;
            }

            UpdateEditState();
        }

        /// <summary>把机台参数（tb_recipe_param）铺到表格</summary>
        private void LoadParamRows(Recipe recipe)
        {
            gridParam.Rows.Clear();
            if (recipe == null) return;

            List<RecipeParam> list = new List<RecipeParam>();
            try
            {
                if (recipe.Id > 0)
                {
                    list = FreeSQLHelper.GetList<RecipeParam>(p => p.RecipeId == recipe.Id, p => p.SortNo, true);
                }
                else if (recipe.Params != null)
                {
                    list = new List<RecipeParam>(recipe.Params);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载配方机台参数失败", LogCategory);
            }

            foreach (RecipeParam param in list)
            {
                string address;
                string remark;
                SplitRemark(param.Remark, out address, out remark);

                gridParam.Rows.Add(param.ParamKey, param.ParamName, param.ParamValue, param.Unit, address, remark);
            }
        }

        public void CboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_binding) return;
            if (_dirty && !ConfirmDiscard()) { LoadRecipes(); return; }

            LoadRecipes();
        }

        public void GridRecipes_SelectionChanged(object sender, EventArgs e)
        {
            if (_binding) return;

            DataGridViewRow row = gridRecipes.CurrentRow;
            if (row == null) return;

            Recipe recipe = row.Tag as Recipe;
            if (recipe == null || ReferenceEquals(recipe, _editingRecipe)) return;

            if (_dirty && !ConfirmDiscard())
            {
                // 用户选择不放弃：把选中项挪回原配方
                int index = FindRecipeRow(_editingRecipe == null ? 0 : _editingRecipe.Id);
                if (index >= 0)
                {
                    _binding = true;
                    try
                    {
                        gridRecipes.CurrentCell = gridRecipes.Rows[index].Cells[0];
                    }
                    finally
                    {
                        _binding = false;
                    }
                }
                return;
            }

            BindRecipeToEditor(recipe);
            SetStatus(string.Format("已载入配方 {0} v{1}", recipe.RecipeCode, recipe.Version), true);
        }

        #endregion

        #region 保存 / 新建 / 版本 / 删除

        /// <summary>保存当前编辑内容：新配方走插入，老配方走更新，并写变更留痕</summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            Product product = cboProduct.SelectedItem as Product;
            if (product == null)
            {
                Warn("请先在左上角选择产品。");
                return;
            }

            if (!EnsureDb()) return;
            if (_editingRecipe == null)
            {
                Warn("当前没有正在编辑的配方，请先“新建配方”或在左侧选择一条。");
                return;
            }

            string code = Trim(_txtRecipeCode.Text);
            string name = Trim(_txtRecipeName.Text);

            if (code.Length == 0)
            {
                Warn("请填写配方编码。");
                _txtRecipeCode.Focus();
                return;
            }

            if (name.Length == 0)
            {
                Warn("请填写配方名称。");
                _txtRecipeName.Focus();
                return;
            }

            if (!Regex.IsMatch(code, @"^[A-Za-z0-9\-_]+$"))
            {
                Warn("配方编码只能包含字母、数字、短横线或下划线。");
                _txtRecipeCode.Focus();
                return;
            }

            bool isNew = _editingRecipe.Id <= 0;
            int selfId = _editingRecipe.Id;
            int version = _editingRecipe.Version > 0 ? _editingRecipe.Version : 1;

            if (FreeSQLHelper.Exists<Recipe>(r => r.RecipeCode == code && r.Version == version && r.Id != selfId))
            {
                Warn(string.Format("配方「{0}」的 v{1} 已存在，请改编码或用“另存新版本”。", code, version));
                return;
            }

            // 差异对比要在覆盖字段之前算
            Dictionary<string, string> before = isNew ? null : SnapshotRecipe(_editingRecipe);

            try
            {
                if (isNew) _editingRecipe.Version = version;
                _editingRecipe.ProductId = product.Id;
                _editingRecipe.DeviceId = CurrentDeviceId();
                if (isNew)
                {
                    _editingRecipe.Status = RecipeStatus.Enabled;
                    _editingRecipe.IsDefault = !HasDriverRecipe(product.Id);
                    _editingRecipe.Creator = Environment.UserName;
                    _editingRecipe.CreateTime = DateTime.Now.ToString(TimeFormat);
                }

                ApplyEditorTo(_editingRecipe, code, name);

                if (isNew)
                {
                    _editingRecipe.UpdateTime = DateTime.Now.ToString(TimeFormat);
                    _editingRecipe.Id = (int)FreeSQLHelper.InsertAndGetId(_editingRecipe);
                }
                else
                {
                    _editingRecipe.UpdateTime = DateTime.Now.ToString(TimeFormat);
                    FreeSQLHelper.Update(_editingRecipe);
                }

                SaveParamRows(_editingRecipe.Id);

                // 配方对象重新读一遍，保证界面显示的和库里一致（参数 Id / SortNo 等）
                int newId = _editingRecipe.Id;
                _editingRecipe = FreeSQLHelper.GetById<Recipe>(newId) ?? _editingRecipe;
                _editingRecipe.Params = FreeSQLHelper.GetList<RecipeParam>(p => p.RecipeId == newId, p => p.SortNo, true);

                string diff = before == null
                    ? "新增配方 " + _editingRecipe.RecipeCode + " v" + _editingRecipe.Version
                    : BuildDiffText(before, SnapshotRecipe(_editingRecipe));
                WriteOperateLog(isNew ? "新增" : "修改", string.Format("配方 {0} v{1}：{2}",
                    _editingRecipe.RecipeCode, _editingRecipe.Version,
                    diff.Length == 0 ? "无字段变化（仅更新参数明细）" : diff),
                    _editingRecipe.Id, true);

                LoadRecipes();
                SetStatus(string.Format("已保存配方 {0} v{1}", _editingRecipe.RecipeCode, _editingRecipe.Version), true);
                LogHelper.Info(string.Format("保存配方 {0} v{1}，{2}", _editingRecipe.RecipeCode, _editingRecipe.Version, diff),
                    LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "保存配方失败", LogCategory);
                WriteOperateLog(isNew ? "新增" : "修改", "保存配方失败：" + ex.Message,
                    _editingRecipe == null ? 0 : _editingRecipe.Id, false);
                Error("保存失败：" + ex.Message);
            }
        }

        /// <summary>新建配方：清空编辑区，编码给个不重复的建议值</summary>
        private void BtnNewRecipe_Click(object sender, EventArgs e)
        {
            Product product = cboProduct.SelectedItem as Product;
            if (product == null)
            {
                Warn("请先选择产品。");
                return;
            }

            if (_dirty && !ConfirmDiscard()) return;

            Recipe recipe = new Recipe
            {
                Id = 0,
                ProductId = product.Id,
                Version = 1,
                WeldMode = WeldMethod.MigMag,
                Status = RecipeStatus.Enabled,
                IsDefault = false,
                RecipeCode = BuildNextCode(product),
                RecipeName = product.ProductName + " 焊接配方",
                CreateTime = DateTime.Now.ToString(TimeFormat)
            };

            _binding = true;
            try
            {
                gridRecipes.ClearSelection();
                gridRecipes.CurrentCell = null;
            }
            finally
            {
                _binding = false;
            }

            BindRecipeToEditor(recipe);
            _dirty = true;
            UpdateEditState();

            SetStatus("已新建（未保存）配方，填好参数后点“保存参数”。", true);
            _txtRecipeName.Focus();
            _txtRecipeName.SelectAll();
        }

        /// <summary>另存新版本：同编码版本 +1，状态置草稿，不影响原版本</summary>
        private void BtnNewVersion_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Product product = cboProduct.SelectedItem as Product;
            if (product == null || _editingRecipe == null || _editingRecipe.Id <= 0)
            {
                Warn("请先在左侧选择要升版的配方。");
                return;
            }

            string code = Trim(_txtRecipeCode.Text);
            string name = Trim(_txtRecipeName.Text);
            if (code.Length == 0 || name.Length == 0)
            {
                Warn("配方编码和名称不能为空。");
                return;
            }

            int nextVersion = NextVersion(product.Id, code);

            Recipe copy = new Recipe
            {
                ProductId = product.Id,
                DeviceId = CurrentDeviceId(),
                RecipeCode = code,
                RecipeName = name,
                Version = nextVersion,
                Status = RecipeStatus.Draft,
                IsDefault = false,
                Creator = Environment.UserName,
                CreateTime = DateTime.Now.ToString(TimeFormat),
                UpdateTime = DateTime.Now.ToString(TimeFormat)
            };

            ApplyEditorTo(copy, code, name);

            try
            {
                copy.Id = (int)FreeSQLHelper.InsertAndGetId(copy);

                // 参数明细整份复制，新版本继续在同一份数据上微调
                foreach (RecipeParam param in CollectParamRows())
                {
                    param.Id = 0;
                    param.RecipeId = copy.Id;
                    param.CreateTime = DateTime.Now.ToString(TimeFormat);
                    FreeSQLHelper.Insert(param);
                }

                WriteOperateLog("新增", string.Format("配方 {0} 另存为新版本 v{1}（源 v{2}）",
                    code, nextVersion, _editingRecipe.Version), copy.Id, true);

                // 升版后直接切到新版本上继续编辑（LoadRecipes 会按 _editingRecipe.Id 恢复选中）
                _editingRecipe = FreeSQLHelper.GetById<Recipe>(copy.Id) ?? copy;
                _dirty = false;

                LoadRecipes();
                SetStatus(string.Format("已生成 {0} v{1}（草稿），可直接修改后保存。", code, nextVersion), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "另存新版本失败", LogCategory);
                Error("另存新版本失败：" + ex.Message);
            }
        }

        /// <summary>设为默认：同产品下其它配方取消默认</summary>
        private void BtnSetDefault_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Recipe recipe = _editingRecipe;
            if (recipe == null || recipe.Id <= 0)
            {
                Warn("请先在左侧选择要设为默认的配方。");
                return;
            }

            if (recipe.IsDefault)
            {
                Info("该配方已经是默认配方。");
                return;
            }

            if (_dirty && !ConfirmDiscard()) return;

            try
            {
                string now = DateTime.Now.ToString(TimeFormat);

                // 同产品其它配方取消默认（逐条更新，避免整体覆盖把编码/名称等必填列写空）
                if (recipe.ProductId.HasValue)
                {
                    List<Recipe> others = FreeSQLHelper.GetList<Recipe>(r => r.ProductId == recipe.ProductId.Value && r.IsDefault);
                    foreach (Recipe other in others)
                    {
                        if (other.Id == recipe.Id) continue;
                        other.IsDefault = false;
                        other.UpdateTime = now;
                        FreeSQLHelper.Update(other);
                    }
                }

                recipe.IsDefault = true;
                recipe.Status = RecipeStatus.Enabled;
                recipe.UpdateTime = now;
                FreeSQLHelper.Update(recipe);

                WriteOperateLog("修改", string.Format("配方 {0} v{1} 设为默认", recipe.RecipeCode, recipe.Version),
                    recipe.Id, true);

                LoadRecipes();
                SetStatus(string.Format("{0} v{1} 已设为默认配方", recipe.RecipeCode, recipe.Version), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "设为默认失败", LogCategory);
                Error("设为默认失败：" + ex.Message);
            }
        }

        /// <summary>删除配方（连同参数明细），默认配方禁止删除</summary>
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Recipe recipe = _editingRecipe;
            if (recipe == null || recipe.Id <= 0)
            {
                Warn("请先在左侧选择要删除的配方。");
                return;
            }

            if (recipe.IsDefault)
            {
                Warn("默认配方不能删除，请先把别的版本设为默认。");
                return;
            }

            if (MessageBox.Show(this, string.Format("确定删除配方「{0}」v{1} 及其参数明细吗？此操作不可恢复。",
                    recipe.RecipeCode, recipe.Version),
                "删除配方", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                FreeSQLHelper.Delete<RecipeParam>(p => p.RecipeId == recipe.Id);
                FreeSQLHelper.Delete<Recipe>(r => r.Id == recipe.Id);

                WriteOperateLog("删除", string.Format("删除配方 {0} v{1}", recipe.RecipeCode, recipe.Version),
                    recipe.Id, true);

                _editingRecipe = null;
                _dirty = false;
                LoadRecipes();
                SetStatus("已删除配方 " + recipe.RecipeCode, true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "删除配方失败", LogCategory);
                Error("删除失败：" + ex.Message);
            }
        }

        /// <summary>对比默认配方：逐字段列出差异（界面当前值参与比较，未保存也能看）</summary>
        private void BtnCompare_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Product product = cboProduct.SelectedItem as Product;
            if (product == null || _editingRecipe == null)
            {
                Warn("请先选择产品与配方。");
                return;
            }

            Recipe baseline = null;
            try
            {
                baseline = FreeSQLHelper.GetList<Recipe>(r => r.ProductId == product.Id && r.IsDefault).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取默认配方失败", LogCategory);
            }

            if (baseline == null)
            {
                Warn("该产品还没有默认配方，先在左侧把某条配方设为默认再对比。");
                return;
            }

            if (baseline.Id == _editingRecipe.Id)
            {
                Info("当前配方就是默认配方，无需对比。");
                return;
            }

            baseline.Params = FreeSQLHelper.GetList<RecipeParam>(p => p.RecipeId == baseline.Id, p => p.SortNo, true);

            Recipe current = new Recipe { Params = CollectParamRows() };
            ApplyEditorTo(current, Trim(_txtRecipeCode.Text), Trim(_txtRecipeName.Text));

            string diff = BuildDiffText(SnapshotRecipe(baseline), SnapshotRecipe(current));

            if (diff.Length == 0)
            {
                Info(string.Format("与默认配方 v{0} 完全一致。", baseline.Version));
                return;
            }

            MessageBox.Show(this,
                string.Format("默认配方：{0} v{1}\r\n对比对象：{2} v{3}\r\n\r\n差异（默认 → 当前）：\r\n{4}",
                    baseline.RecipeCode, baseline.Version,
                    _editingRecipe.RecipeCode, _editingRecipe.Version,
                    diff.Replace("；", "；\r\n")),
                "配方对比", MessageBoxButtons.OK, MessageBoxIcon.Information);

            SetStatus("已与默认配方比对，差异 " + diff.Split('；').Length + " 处", true);
        }

        /// <summary>新增产品：复用产品档案编辑窗</summary>
        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            try
            {
                Product created = ProductEditForm.ShowEdit(this, null);
                if (created == null) return;

                FreeSQLHelper.InsertAndGetId(created);

                LoadProducts();

                // 选中新产品
                for (int i = 0; i < cboProduct.Items.Count; i++)
                {
                    Product p = cboProduct.Items[i] as Product;
                    if (p != null && p.Id == created.Id)
                    {
                        cboProduct.SelectedIndex = i;
                        break;
                    }
                }

                LoadRecipes();
                SetStatus("已新增产品：" + created.ProductName + "（" + created.ProductCode + "）", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "新增产品失败", LogCategory);
                Error("新增产品失败：" + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (_dirty && !ConfirmDiscard()) return;

            RefreshAll(true);
            SetStatus("已刷新产品与配方列表", true);
        }

        #endregion

        #region 机台参数表格

        private void BtnAddParam_Click(object sender, EventArgs e)
        {
            if (_editingRecipe == null)
            {
                Warn("请先选择或新建配方。");
                return;
            }

            int index = gridParam.Rows.Add("P" + (gridParam.Rows.Count + 1).ToString("000"), string.Empty, string.Empty,
                string.Empty, string.Empty, string.Empty);
            gridParam.CurrentCell = gridParam.Rows[index].Cells[1];
            gridParam.BeginEdit(true);

            _dirty = true;
            UpdateEditState();
        }

        private void BtnDelParam_Click(object sender, EventArgs e)
        {
            if (gridParam.CurrentRow == null) return;

            gridParam.Rows.Remove(gridParam.CurrentRow);
            _dirty = true;
            UpdateEditState();
        }

        private void GridParam_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_binding) return;

            _dirty = true;
            UpdateEditState();
        }

        private void GridParam_RowsChanged(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (_binding) return;

            _dirty = true;
            UpdateEditState();
        }

        private void GridParam_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (_binding) return;

            _dirty = true;
            UpdateEditState();
        }

        #endregion

        #region PLC 下发 / 回读

        /// <summary>下发到 PLC：14 个 Real + 焊接方式 + 气体类型 + 带地址的机台参数</summary>
        private void BtnWritePlc_Click(object sender, EventArgs e)
        {
            if (_editingRecipe == null)
            {
                Warn("请先选择或新建配方。");
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法下发。请先在通讯设置里确认 IP / 机架 / 槽号，或先启动采集。");
                return;
            }

            int db = _settings == null ? 102 : _settings.DbProcessParam;
            if (MessageBox.Show(this, string.Format(
                    "确定把当前配方「{0} v{1}」下发到 PLC 吗？\r\n工艺参数 DB：DB{2}（{3} ~ {4} 字节）。",
                    Trim(_txtRecipeCode.Text), _editingRecipe.Version, db, OffsetWeldMode, OffsetGasType + 22),
                "下发确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            int ok = 0;
            int fail = 0;
            StringBuilder detail = new StringBuilder();

            // 1) 14 个 Real
            for (int i = 0; i < _numericFields.Count && i < ProcessOffsets.Length; i++)
            {
                NumericField field = _numericFields[i];
                double? value = field.Value;
                if (!value.HasValue) continue;   // 0 = 未设置，不下发

                int offset = ProcessOffsets[i];
                try
                {
                    if (S7PlcHelper.WriteDbReal(db, offset, (float)value.Value))
                        ok++;
                    else
                    {
                        fail++;
                        detail.AppendLine(string.Format("· {0}（DB{1}.DBD{2}）写入返回失败", field.Caption, db, offset));
                    }
                }
                catch (Exception ex)
                {
                    fail++;
                    detail.AppendLine(string.Format("· {0}（DB{1}.DBD{2}）异常：{3}", field.Caption, db, offset, ex.Message));
                }
            }

            // 2) 焊接方式（Int16）
            EnumItem mode = _cboWeldMode.SelectedItem as EnumItem;
            if (mode != null)
            {
                try
                {
                    if (S7PlcHelper.WriteDbInt16(db, OffsetWeldMode, (short)mode.Value)) ok++;
                    else { fail++; detail.AppendLine("· 焊接方式（DBW" + OffsetWeldMode + "）写入返回失败"); }
                }
                catch (Exception ex)
                {
                    fail++;
                    detail.AppendLine("· 焊接方式写入异常：" + ex.Message);
                }
            }

            // 3) 气体类型（String[20]）
            string gas = Trim(_cboGasType.Text);
            if (gas.Length > 0)
            {
                try
                {
                    if (S7PlcHelper.WriteDbString(db, OffsetGasType, gas)) ok++;
                    else { fail++; detail.AppendLine("· 气体类型（DBB" + OffsetGasType + "）写入返回失败"); }
                }
                catch (Exception ex)
                {
                    fail++;
                    detail.AppendLine("· 气体类型写入异常（确认 DB 长度 ≥ " + (OffsetGasType + 22) + " 字节）：" + ex.Message);
                }
            }

            // 4) 机台运行参数：只写填了 PLC 地址的行
            foreach (RecipeParam param in CollectParamRows())
            {
                string address;
                string remark;
                SplitRemark(param.Remark, out address, out remark);

                PlcTarget target;
                if (!TryParseAddress(address, out target)) continue;

                string error;
                if (TryWriteValue(target, param.ParamValue, out error))
                    ok++;
                else
                {
                    fail++;
                    detail.AppendLine(string.Format("· 参数[{0}] {1}：{2}", param.ParamName, target.Text, error));
                }
            }

            string summary = string.Format("下发完成：成功 {0} 项，失败 {1} 项（DB{2}）", ok, fail, db);
            SetStatus(summary, fail == 0);
            LogHelper.Info(summary + (detail.Length > 0 ? "\r\n" + detail : string.Empty), LogCategory);
            WriteOperateLog("下发", Truncate(summary + " 配方 " + Trim(_txtRecipeCode.Text) + " v" + _editingRecipe.Version
                + (detail.Length > 0 ? "；失败明细：" + detail.ToString().Replace("\r\n", " ") : string.Empty), 480),
                _editingRecipe.Id, fail == 0);

            if (fail > 0)
            {
                MessageBox.Show(this, "部分参数下发失败：\r\n\r\n" + detail, "下发结果",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>从 PLC 回读工艺参数，覆盖界面（只改界面，不自动落库）</summary>
        private void BtnReadPlc_Click(object sender, EventArgs e)
        {
            if (_editingRecipe == null)
            {
                Warn("请先选择或新建配方。");
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法读取。");
                return;
            }

            int db = _settings == null ? 102 : _settings.DbProcessParam;
            int ok = 0;
            int fail = 0;
            StringBuilder detail = new StringBuilder();

            _binding = true;    // 回读不属于用户编辑，不置脏
            try
            {
                for (int i = 0; i < _numericFields.Count && i < ProcessOffsets.Length; i++)
                {
                    NumericField field = _numericFields[i];
                    int offset = ProcessOffsets[i];
                    try
                    {
                        float value = S7PlcHelper.ReadDbReal(db, offset);
                        field.Editor.Value = ToEditorValue(field.Editor, value);
                        ok++;
                    }
                    catch (Exception ex)
                    {
                        fail++;
                        detail.AppendLine(string.Format("· {0}（DB{1}.DBD{2}）：{3}", field.Caption, db, offset, ex.Message));
                    }
                }

                try
                {
                    short mode = S7PlcHelper.ReadDbInt16(db, OffsetWeldMode);
                    int index = FindEnumItem(_cboWeldMode, mode);
                    if (index >= 0) _cboWeldMode.SelectedIndex = index;
                    ok++;
                }
                catch (Exception ex)
                {
                    fail++;
                    detail.AppendLine("· 焊接方式：" + ex.Message);
                }

                try
                {
                    string gas = S7PlcHelper.ReadDbString(db, OffsetGasType);
                    if (!string.IsNullOrEmpty(gas)) _cboGasType.Text = gas;
                    ok++;
                }
                catch (Exception ex)
                {
                    fail++;
                    detail.AppendLine("· 气体类型：" + ex.Message);
                }

                // 机台参数按各自地址回读
                gridParam.EndEdit();
                foreach (DataGridViewRow row in gridParam.Rows)
                {
                    if (row.IsNewRow) continue;

                    PlcTarget target;
                    if (!TryParseAddress(CellText(row.Cells[4]), out target)) continue;

                    string value;
                    string error;
                    if (TryReadValue(target, out value, out error))
                    {
                        row.Cells[2].Value = value;
                        ok++;
                    }
                    else
                    {
                        fail++;
                        detail.AppendLine(string.Format("· 参数[{0}] {1}：{2}", CellText(row.Cells[1]), target.Text, error));
                    }
                }
            }
            finally
            {
                _binding = false;
            }

            string summary = string.Format("已从 PLC 读取：成功 {0} 项，失败 {1} 项（DB{2}）", ok, fail, db);
            SetStatus(summary, fail == 0);
            _dirty = true;
            UpdateEditState();
            LogHelper.Info(summary, LogCategory);

            if (fail > 0)
            {
                MessageBox.Show(this, "部分参数读取失败：\r\n\r\n" + detail, "读取结果",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Info("回读完成。界面值来自 PLC，如要固化为新的配方内容，请点“保存参数”。");
            }
        }

        /// <summary>解析 PLC 地址文本</summary>
        private static bool TryParseAddress(string text, out PlcTarget target)
        {
            target = null;
            if (string.IsNullOrEmpty(text)) return false;

            Match match = AddressRegex.Match(text.Trim());
            if (!match.Success) return false;

            target = new PlcTarget
            {
                Db = int.Parse(match.Groups["db"].Value),
                Kind = match.Groups["kind"].Value.ToUpperInvariant(),
                ByteOffset = int.Parse(match.Groups["byte"].Value),
                BitOffset = match.Groups["bit"].Success ? int.Parse(match.Groups["bit"].Value) : 0
            };
            return true;
        }

        /// <summary>按地址类型写一个值，值来自表格里的字符串</summary>
        private static bool TryWriteValue(PlcTarget target, string valueText, out string error)
        {
            error = string.Empty;
            string text = (valueText ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                error = "参数值为空";
                return false;
            }

            try
            {
                switch (target.Kind)
                {
                    case "DBD":
                    {
                        double value;
                        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                        {
                            error = "不是合法数值";
                            return false;
                        }
                        return S7PlcHelper.WriteDbReal(target.Db, target.ByteOffset, (float)value);
                    }
                    case "DBW":
                    {
                        short value;
                        if (!short.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                        {
                            error = "不是合法整数（-32768~32767）";
                            return false;
                        }
                        return S7PlcHelper.WriteDbInt16(target.Db, target.ByteOffset, value);
                    }
                    case "DBX":
                    {
                        bool value;
                        if (!TryParseBool(text, out value))
                        {
                            error = "布尔值请填 1/0 或 true/false";
                            return false;
                        }
                        return S7PlcHelper.WriteDbBit(target.Db, target.ByteOffset, (byte)target.BitOffset, value);
                    }
                    case "DBB":
                    {
                        byte value;
                        if (!byte.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                        {
                            error = "不是合法字节（0~255）";
                            return false;
                        }
                        return S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, new[] { value });
                    }
                    default:
                        error = "不支持的地址类型";
                        return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>按地址类型读一个值（返回界面显示用的文本）</summary>
        private static bool TryReadValue(PlcTarget target, out string value, out string error)
        {
            value = string.Empty;
            error = string.Empty;

            try
            {
                switch (target.Kind)
                {
                    case "DBD":
                        value = S7PlcHelper.ReadDbReal(target.Db, target.ByteOffset).ToString("0.###", CultureInfo.InvariantCulture);
                        return true;
                    case "DBW":
                        value = S7PlcHelper.ReadDbInt16(target.Db, target.ByteOffset).ToString(CultureInfo.InvariantCulture);
                        return true;
                    case "DBX":
                        value = S7PlcHelper.ReadDbBit(target.Db, target.ByteOffset, (byte)target.BitOffset) ? "1" : "0";
                        return true;
                    case "DBB":
                    {
                        byte[] bytes = S7PlcHelper.ReadDbBytes(target.Db, target.ByteOffset, 1);
                        if (bytes == null || bytes.Length == 0)
                        {
                            error = "读取为空";
                            return false;
                        }
                        value = bytes[0].ToString(CultureInfo.InvariantCulture);
                        return true;
                    }
                    default:
                        error = "不支持的地址类型";
                        return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool TryParseBool(string text, out bool value)
        {
            value = false;
            if (text == "1") { value = true; return true; }
            if (text == "0") { value = false; return true; }
            return bool.TryParse(text, out value);
        }

        #endregion

        #region 数据装配与差异

        /// <summary>把界面内容写到配方对象（不含 Id / 版本 / 状态等主键与版本字段）</summary>
        private void ApplyEditorTo(Recipe recipe, string code, string name)
        {
            if (recipe == null) return;

            recipe.RecipeCode = code;
            recipe.RecipeName = name;
            recipe.GasType = Trim(_cboGasType.Text);

            EnumItem mode = _cboWeldMode.SelectedItem as EnumItem;
            recipe.WeldMode = mode == null ? WeldMethod.MigMag : (WeldMethod)mode.Value;

            foreach (NumericField field in _numericFields)
            {
                field.Setter(recipe, field.Value);
            }
        }

        /// <summary>收集表格里的机台参数（会先提交单元格编辑）</summary>
        private List<RecipeParam> CollectParamRows()
        {
            gridParam.EndEdit();

            List<RecipeParam> list = new List<RecipeParam>();
            int sort = 1;

            foreach (DataGridViewRow row in gridParam.Rows)
            {
                if (row.IsNewRow) continue;

                string key = CellText(row.Cells[0]);
                string name = CellText(row.Cells[1]);
                string value = CellText(row.Cells[2]);
                string unit = CellText(row.Cells[3]);
                string address = CellText(row.Cells[4]);
                string remark = CellText(row.Cells[5]);

                if (key.Length == 0 && name.Length == 0 && value.Length == 0) continue;
                if (key.Length == 0) key = "P" + sort.ToString("000");

                string trimmedAddress = address;
                PlcTarget target;
                if (trimmedAddress.Length > 0 && !TryParseAddress(trimmedAddress, out target))
                {
                    // 地址写错不阻断保存，但要去掉前缀只留文本，避免脏数据进库
                    remark = string.IsNullOrEmpty(remark) ? "地址写法无效：" + trimmedAddress : trimmedAddress + " " + remark;
                    trimmedAddress = string.Empty;
                }

                list.Add(new RecipeParam
                {
                    ParamKey = key,
                    ParamName = name.Length == 0 ? key : name,
                    ParamValue = value,
                    Unit = unit,
                    SortNo = sort++,
                    Remark = BuildRemark(trimmedAddress, remark),
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                });
            }

            return list;
        }

        /// <summary>整表重写机台参数：先删后插，顺序以界面为准</summary>
        private void SaveParamRows(int recipeId)
        {
            FreeSQLHelper.Delete<RecipeParam>(p => p.RecipeId == recipeId);

            foreach (RecipeParam param in CollectParamRows())
            {
                param.Id = 0;
                param.RecipeId = recipeId;
                FreeSQLHelper.Insert(param);
            }
        }

        /// <summary>把 remark 拆成「PLC 地址 + 备注文本」</summary>
        private static void SplitRemark(string remark, out string address, out string text)
        {
            address = string.Empty;
            text = remark ?? string.Empty;

            if (text.StartsWith(AddressPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string body = text.Substring(AddressPrefix.Length);
                int index = body.IndexOf(RemarkSeparator, StringComparison.Ordinal);
                if (index >= 0)
                {
                    address = body.Substring(0, index).Trim();
                    text = body.Substring(index + RemarkSeparator.Length).Trim();
                }
                else
                {
                    address = body.Trim();
                    text = string.Empty;
                }
            }
        }

        /// <summary>把「PLC 地址 + 备注文本」合成 remark（地址为空就只存文本）</summary>
        private static string BuildRemark(string address, string text)
        {
            string remark = (text ?? string.Empty).Trim();
            string addr = (address ?? string.Empty).Trim();

            if (addr.Length == 0) return remark.Length == 0 ? null : Truncate(remark, 200);

            string combined = AddressPrefix + addr + (remark.Length == 0 ? string.Empty : RemarkSeparator + remark);
            return Truncate(combined, 200);
        }

        /// <summary>配方快照：字段名 → 文本值（数值统一按 0.### 显示，null 显示为“未设置”）</summary>
        private static Dictionary<string, string> SnapshotRecipe(Recipe recipe)
        {
            Dictionary<string, string> map = new Dictionary<string, string>();
            if (recipe == null) return map;

            map["焊接方式"] = ((int)recipe.WeldMode) > 0 ? WeldModeText(recipe.WeldMode) : "未设置";
            map["气体类型"] = string.IsNullOrEmpty(recipe.GasType) ? "未设置" : recipe.GasType;

            map["焊接电流"] = FormatNumber(recipe.WeldCurrent);
            map["电弧电压"] = FormatNumber(recipe.WeldVoltage);
            map["焊接速度"] = FormatNumber(recipe.WeldSpeed);
            map["送丝速度"] = FormatNumber(recipe.WireFeedSpeed);
            map["焊丝直径"] = FormatNumber(recipe.WireDiameter);
            map["保护气流量"] = FormatNumber(recipe.GasFlow);
            map["预热时间"] = FormatNumber(recipe.PreHeatTime);
            map["焊接时长"] = FormatNumber(recipe.WeldTime);
            map["滞后送气"] = FormatNumber(recipe.PostFlowTime);
            map["峰值电流"] = FormatNumber(recipe.PeakCurrent);
            map["基值电流"] = FormatNumber(recipe.BaseCurrent);
            map["脉冲频率"] = FormatNumber(recipe.PulseFreq);
            map["脉冲占空比"] = FormatNumber(recipe.PulseDuty);
            map["弧长修正"] = FormatNumber(recipe.ArcLength);

            if (recipe.Params != null)
            {
                foreach (RecipeParam param in recipe.Params)
                {
                    string key = "参数[" + (string.IsNullOrEmpty(param.ParamName) ? param.ParamKey : param.ParamName) + "]";
                    string value = (param.ParamValue ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(param.Unit)) value = value + " " + param.Unit;
                    map[key] = value.Length == 0 ? "未设置" : value;
                }
            }

            return map;
        }

        private static string FormatNumber(double? value)
        {
            return value.HasValue ? value.Value.ToString("0.###", CultureInfo.CurrentCulture) : "未设置";
        }

        /// <summary>两个快照的差异文本：「字段 A → B；…」，最多列 20 条</summary>
        private static string BuildDiffText(Dictionary<string, string> before, Dictionary<string, string> after)
        {
            StringBuilder builder = new StringBuilder();
            int count = 0;

            foreach (KeyValuePair<string, string> pair in after)
            {
                string oldValue;
                if (!before.TryGetValue(pair.Key, out oldValue)) oldValue = "（无）";
                if (string.Equals(oldValue, pair.Value, StringComparison.Ordinal)) continue;

                if (count >= 20)
                {
                    builder.Append("…");
                    break;
                }

                builder.AppendFormat("{0} {1} → {2}；", pair.Key, oldValue, pair.Value);
                count++;
            }

            return Truncate(builder.ToString(), 400);
        }

        #endregion

        #region 变更留痕 / 辅助

        /// <summary>写操作日志（tb_operate_log），失败只记本地日志、不影响主流程</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return;

                OperateLog log = new OperateLog
                {
                    UserName = Environment.UserName,
                    Module = ModuleName,
                    Action = action,
                    Content = Truncate(content, 500),
                    TargetId = targetId,
                    Result = result,
                    IpAddress = _settings == null ? null : _settings.PlcIp,
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                };

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写操作日志失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>数据库连接是否可用</summary>
        private bool EnsureDb()
        {
            if (FreeSQLHelper.IsInitialized) return true;

            SetStatus("数据库未就绪：请检查设置页“数据库”配置后重启程序", false);
            return false;
        }

        /// <summary>
        /// 首次加载时补齐用到的表（Sqlite 首次部署自动同步结构没打开时，这里兜一次），
        /// 同步失败只记日志，后续查询会各自报错，不影响页面打开。
        /// </summary>
        private void EnsureTables()
        {
            if (_tablesReady || !FreeSQLHelper.IsInitialized) return;
            _tablesReady = true;

            try
            {
                FreeSQLHelper.Instance.CodeFirst.SyncStructure<Product>();
                FreeSQLHelper.Instance.CodeFirst.SyncStructure<Recipe>();
                FreeSQLHelper.Instance.CodeFirst.SyncStructure<RecipeParam>();
                FreeSQLHelper.Instance.CodeFirst.SyncStructure<OperateLog>();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("参数管控表结构同步失败（若表已存在可忽略）：" + ex.Message, LogCategory);
            }
        }

        /// <summary>状态条提示：ok=true 绿色，false 红色</summary>
        private void SetStatus(string text, bool ok)
        {
            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        /// <summary>右侧数据来源提示：当前产品 / 配方数量 / 数据库状态</summary>
        private void UpdateDataHint()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                lblDataHint.Text = "数据库未连接";
                lblDataHint.ForeColor = Color.FromArgb(192, 0, 0);
                return;
            }

            Product product = cboProduct.SelectedItem as Product;
            lblDataHint.ForeColor = Color.FromArgb(144, 147, 153);
            lblDataHint.Text = product == null
                ? "无产品档案"
                : string.Format("{0} · 配方 {1} 条", product.ProductCode, _recipes.Count);
        }

        /// <summary>按钮可用状态 + 编辑区提示</summary>
        private void UpdateEditState()
        {
            bool hasProduct = cboProduct.SelectedItem != null;
            bool hasRecipe = _editingRecipe != null;
            bool saved = hasRecipe && _editingRecipe.Id > 0;

            btnSave.Enabled = hasProduct && hasRecipe;
            btnNewRecipe.Enabled = hasProduct;
            btnAddParam.Enabled = hasRecipe;
            btnDelParam.Enabled = hasRecipe;
            gridParam.Enabled = hasRecipe;

            btnNewVersion.Enabled = saved;
            btnSetDefault.Enabled = saved;
            btnCompare.Enabled = saved;
            btnDelete.Enabled = saved;
            btnWritePlc.Enabled = saved;
            btnReadPlc.Enabled = saved;

            if (!hasRecipe)
            {
                lblEditHint.Text = "未选择配方：请在左侧选择配方，或点“新建配方”。";
                lblEditHint.ForeColor = Color.FromArgb(144, 147, 153);
                return;
            }

            string state = saved
                ? string.Format("正在编辑 {0} v{1}（{2}）", _editingRecipe.RecipeCode, _editingRecipe.Version,
                    _editingRecipe.IsDefault ? "默认配方" : _editingRecipe.Status.ToText())
                : "新建配方（未保存）";

            lblEditHint.Text = _dirty ? state + " · 有未保存修改" : state;
            lblEditHint.ForeColor = _dirty ? Color.FromArgb(192, 0, 0) : Color.FromArgb(100, 104, 112);
        }

        /// <summary>有改动时确认放弃</summary>
        private bool ConfirmDiscard()
        {
            return MessageBox.Show(this, "当前参数有未保存的修改，切换后将丢失。确定继续吗？", "未保存提醒",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>当前设备台账 ID（MainForm 未就绪或没有台账时为 0）</summary>
        private int CurrentDeviceId()
        {
            try
            {
                MainForm host = FindForm() as MainForm;
                if (host == null || host.CurrentDevice == null) return 0;
                return host.CurrentDevice.Id;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>该产品是否已有默认配方</summary>
        private static bool HasDriverRecipe(int productId)
        {
            try
            {
                return FreeSQLHelper.Exists<Recipe>(r => r.ProductId == productId && r.IsDefault);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>同产品同编码的下一个版本号</summary>
        private static int NextVersion(int productId, string code)
        {
            try
            {
                List<Recipe> list = FreeSQLHelper.GetList<Recipe>(r => r.ProductId == productId && r.RecipeCode == code);
                int max = 0;
                foreach (Recipe r in list)
                {
                    if (r.Version > max) max = r.Version;
                }
                return max + 1;
            }
            catch
            {
                return 1;
            }
        }

        /// <summary>给新配方一个不重复的编码：产品编码 + “-R” + 两位序号</summary>
        private static string BuildNextCode(Product product)
        {
            string prefix = (product.ProductCode ?? "P") + "-R";

            try
            {
                List<Recipe> list = FreeSQLHelper.GetList<Recipe>(r => r.ProductId == product.Id);
                int max = 0;
                foreach (Recipe r in list)
                {
                    if (r.RecipeCode == null || !r.RecipeCode.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;

                    int number;
                    if (int.TryParse(r.RecipeCode.Substring(prefix.Length).TrimStart('-'), out number) && number > max)
                        max = number;
                }
                return prefix + (max + 1).ToString("00");
            }
            catch
            {
                return prefix + "01";
            }
        }

        private int FindEnumItem(ComboBox combo, int value)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                EnumItem item = combo.Items[i] as EnumItem;
                if (item != null && item.Value == value) return i;
            }
            return -1;
        }

        /// <summary>double → NumericUpDown 合法值（null 记 0，越界夹到区间内）</summary>
        private static decimal ToEditorValue(NumericUpDown editor, double? value)
        {
            if (!value.HasValue) return 0m;

            decimal d;
            try
            {
                d = (decimal)value.Value;
            }
            catch
            {
                d = 0m;
            }

            if (d < editor.Minimum) return editor.Minimum;
            if (d > editor.Maximum) return editor.Maximum;
            return d;
        }

        /// <summary>焊接方式中文名（Enums.ToText 未覆盖 WeldMethod，这里单独映射）</summary>
        private static string WeldModeText(WeldMethod method)
        {
            switch (method)
            {
                case WeldMethod.MigMag: return "MIG/MAG 熔化极";
                case WeldMethod.Tig: return "TIG 氩弧焊";
                case WeldMethod.Laser: return "激光焊";
                case WeldMethod.Spot: return "电阻点焊";
                case WeldMethod.Saw: return "埋弧焊";
                default: return method.ToString();
            }
        }

        /// <summary>取单元格文本（null 安全），避免与 Control.Text 冲突所以叫 CellText</summary>
        private static string CellText(DataGridViewCell cell)
        {
            if (cell == null || cell.Value == null) return string.Empty;
            return cell.Value.ToString().Trim();
        }

        private static string Trim(string value)
        {
            return value == null ? string.Empty : value.Trim();
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 1) + "…";
        }

        private int Px(int value)
        {
            return (int)Math.Round(value * FontScale);
        }

        /// <summary>
        /// 界面缩放系数：9pt 微软雅黑在 96dpi 下 Font.Height 约 16px，
        /// 用实测高度反推（部分机器上系统缩放只放大字体、DeviceDpi 仍是 96，用 DeviceDpi 会算不准）。
        /// </summary>
        private float FontScale
        {
            get
            {
                float scale = Font.Height / 16f;
                if (scale < 1f) scale = 1f;
                if (scale > 2.5f) scale = 2.5f;
                return scale;
            }
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Info(string message)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Error(string message)
        {
            MessageBox.Show(this, message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion
    }
}
