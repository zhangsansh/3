using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 配件管控（首页「配件管控」按钮）：
    /// 登记机台用到的组件模块（焊枪、送丝机构、导电嘴、气路、水路、电缆…）及其品牌型号，
    /// 给每个模块配一个 PLC 计数地址，按周期读取实时计数并换算寿命剩余；需要时可以写 PLC
    /// （清零计数 / 写设定值），并记录更换动作。
    ///
    /// 代码分成两个文件：
    ///   - PartsControlUC.Designer.cs：页面骨架（标题栏、工具栏、左表右详情分栏、状态栏）；
    ///   - 本文件：右侧详情面板的动态搭建、模块增删改、落库、采集、写入、寿命判定与留痕。
    ///
    /// 数据落库：tb_part（一个设备一套模块台账），
    ///   名称 → module_name、类型 → module_type、品牌 → brand、型号 → model、
    ///   地址 → plc_address（+ data_type / read_write）、寿命 → service_life / used_count / unit。
    ///
    /// 寿命口径：已用计数优先取 PLC 实时读数（配了地址的模块），没有地址时用库里的 used_count；
    ///   剩余 = 寿命设定 − 已用；≤0 需更换、≤10% 临近更换。
    ///
    /// 地址写法与数据监控页一致（只支持 DB 区）：
    ///   DB103.DBW0 → Int / Word；DB103.DBD4 → Real / DInt / DWord；DB103.DBX0.1 → Bool；DB103.DBB8 → Byte。
    /// </summary>
    public partial class PartsControlUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类（Logs\Parts\yyyy-MM-dd.log）</summary>
        private const string LogCategory = "Parts";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "配件管控";

        /// <summary>时间格式，与各表字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>DB 地址解析：DB101.DBD4 / DB101.DBW2 / DB101.DBX0.1 / DB101.DBB12</summary>
        private static readonly Regex AddressRegex = new Regex(
            @"^DB(?<db>\d+)\s*\.\s*(?<kind>DBD|DBW|DBX|DBB)\s*(?<byte>\d+)(?:\s*\.\s*(?<bit>[0-7]))?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>数据类型候选（与 <see cref="PlcDataType"/> 成员名一致）</summary>
        private static readonly string[] DataTypeItems =
        {
            "Bool", "Int16", "Int32", "Float", "Double", "Byte", "Word", "DWord", "String"
        };

        /// <summary>读写属性候选</summary>
        private static readonly string[] AccessItems = { "只读", "只写", "读写" };

        /// <summary>模块类型候选（下拉可编辑，允许现场自己填）</summary>
        private static readonly string[] TypeItems =
        {
            "焊枪", "送丝机构", "易损件", "气路", "水路", "电气", "机器人", "其他"
        };

        /// <summary>常用品牌候选（下拉可编辑，库里用过的品牌会自动补进来）</summary>
        private static readonly string[] BrandItems =
        {
            "松下(Panasonic)", "福尼斯(Fronius)", "宾采尔(Binzel)", "林肯(Lincoln)", "伊萨(ESAB)",
            "欧地希(OTC)", "SMC", "Festo", "ABB", "KUKA", "特域(S&A)", "奥太(Aotai)", "通用(国产)"
        };

        /// <summary>计数单位候选</summary>
        private static readonly string[] UnitItems = { "次", "小时", "km", "米" };

        #endregion

        #region 字段

        /// <summary>采集定时器</summary>
        private readonly Timer _pollTimer = new Timer();

        /// <summary>是否有一轮采集正在跑</summary>
        private bool _reading;

        /// <summary>是否有未保存修改</summary>
        private bool _dirty;

        /// <summary>界面绑定期间置 true，屏蔽「改值 → 脏标记」</summary>
        private bool _binding;

        /// <summary>表结构自检过一次</summary>
        private bool _tablesReady;

        /// <summary>详情面板回填期间置 true，避免控件事件反向覆盖模型</summary>
        private bool _updatingDetail;

        /// <summary>运行设置（PLC 地址、DB 块号等）</summary>
        private RuntimeSettings _settings;

        /// <summary>当前设备下的模块（顺序与表格行一致）</summary>
        private readonly List<Part> _parts = new List<Part>();

        /// <summary>待删除的模块 Id（保存时统一删）</summary>
        private readonly List<int> _deletedIds = new List<int>();

        /// <summary>PLC 实时读数：模块 → 显示文本 / 数值</summary>
        private readonly Dictionary<Part, string> _liveText = new Dictionary<Part, string>();
        private readonly Dictionary<Part, double> _liveNumber = new Dictionary<Part, double>();

        #endregion

        #region 详情面板控件（在 BuildDetailPanel 里创建、LayoutDetail 里排布）

        private GroupBox gbBasic;
        private GroupBox gbIo;
        private GroupBox gbLife;
        private GroupBox gbRemark;

        private Label capCode, capName, capType, capBrand, capModel, capSpec;
        private Label capSerial, capPos, capDevice, capUnit;
        private Label capAddress, capDataType, capAccess, capReadValue, capWriteValue;
        private Label capServiceLife, capUsed, capRemain, capLastChange;

        private TextBox txtCode, txtName, txtModel, txtSpec, txtSerial, txtPos;
        private TextBox txtAddress, txtWriteValue, txtRemark;
        private ComboBox cboUnit, cboType, cboBrand, cboDataType, cboAccess;
        private NumericUpDown numServiceLife;
        private Label lblDevice, lblReadValue, lblUsed, lblRemain;
        private DateTimePicker dtpLastChange;

        private Button btnReadPart, btnWrite, btnResetCounter, btnChange;

        #endregion

        #region 内部类型

        /// <summary>解析出来的 PLC 目标</summary>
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

        /// <summary>一轮采集里单个模块的读取结果</summary>
        private sealed class ReadResult
        {
            public Part Part;
            public bool Success;
            public string Text;
            public double Number;
            public string Error;
        }

        #endregion

        #region 构造与生命周期

        public PartsControlUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：建列、搭右侧详情、读配置、加载模块（只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildColumns();
            BuildDetailPanel();
            ApplyDpiLayout();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                _settings = new RuntimeSettings();
                LogHelper.Warn("读取运行设置失败，按默认值工作：" + ex.Message, LogCategory);
            }

            toolTip1.SetToolTip(txtAddress,
                "DB 区地址：DB103.DBW0（Int/Word）/ DB103.DBD4（Real/DInt）/ DB103.DBX0.1（Bool）/ DB103.DBB8（Byte）");
            toolTip1.SetToolTip(btnResetCounter, "把 PLC 计数清零，并把本模块已用计数置 0（不改变上次更换日期）");
            toolTip1.SetToolTip(btnChange, "记录一次更换：计数清零 + 上次更换时间记为现在 + 写操作日志");

            _pollTimer.Interval = (int)numInterval.Value;
            _pollTimer.Tick += PollTimer_Tick;

            this.Disposed += PartsControlUC_Disposed;

            EnsureTables();
            LoadParts(true);
            BindDetail(CurrentPart());
            UpdatePlcState();
        }

        /// <summary>每次显示：刷 PLC 状态，有连接时顺手读一轮</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!IsLoaded) return;

            UpdatePlcState();

            if (S7PlcHelper.IsConnected() && !_dirty) PollOnce(false);
        }

        private void PartsControlUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                _pollTimer.Stop();
                _pollTimer.Dispose();
            }
            catch
            {
                // 页面销毁阶段的异常不再处理
            }
        }

        /// <summary>事件集中挂载（Designer 只负责布局）</summary>
        private void WireEvents()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnAddPart.Click += BtnAddPart_Click;
            btnDeletePart.Click += BtnDeletePart_Click;
            btnSave.Click += BtnSave_Click;
            btnReadOnce.Click += BtnReadOnce_Click;
            btnPreset.Click += BtnPreset_Click;

            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;

            gridParts.SelectionChanged += GridParts_SelectionChanged;
            // 代码里直接改 CurrentCell 时 SelectionChanged 不一定触发，再挂一个 CurrentCellChanged 双保险
            gridParts.CurrentCellChanged += GridParts_SelectionChanged;
            gridParts.CellValueChanged += GridParts_CellValueChanged;
            gridParts.CurrentCellDirtyStateChanged += GridParts_CurrentCellDirtyStateChanged;
            gridParts.DataError += GridParts_DataError;

            this.VisibleChanged += PartsControlUC_VisibleChanged;
            this.Resize += PartsControlUC_Resize;
        }

        private void PartsControlUC_Resize(object sender, EventArgs e)
        {
            LayoutResponsive();
        }

        private void PartsControlUC_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) _pollTimer.Stop();
            else if (chkAuto.Checked) _pollTimer.Start();
        }

        #endregion

        #region 界面构建

        /// <summary>建模块表列：启用 / 名称 / 类型 / 品牌 / 型号 / 地址 / 读数 / 剩余 / 状态 / 说明</summary>
        private void BuildColumns()
        {
            gridParts.Columns.Clear();

            DataGridViewCheckBoxColumn colEnable = new DataGridViewCheckBoxColumn();
            colEnable.Name = "colEnable";
            colEnable.HeaderText = "启用";
            colEnable.Width = Px(36);
            colEnable.SortMode = DataGridViewColumnSortMode.NotSortable;

            DataGridViewTextBoxColumn colName = TextColumn("colName", "模块名称", Px(112));
            DataGridViewTextBoxColumn colType = TextColumn("colType", "类型", Px(58));
            DataGridViewTextBoxColumn colBrand = TextColumn("colBrand", "品牌", Px(88));
            DataGridViewTextBoxColumn colAddress = TextColumn("colAddress", "PLC 地址", Px(92));

            DataGridViewTextBoxColumn colValue = TextColumn("colValue", "当前读数", Px(68));
            colValue.ReadOnly = true;
            colValue.DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
            colValue.DefaultCellStyle.Font = new Font(gridParts.Font, FontStyle.Bold);
            colValue.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            DataGridViewTextBoxColumn colRemain = TextColumn("colRemain", "剩余寿命", Px(72));
            colRemain.ReadOnly = true;
            colRemain.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            DataGridViewTextBoxColumn colStatus = TextColumn("colStatus", "状态", Px(70));
            colStatus.ReadOnly = true;
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colRemark = TextColumn("colRemark", "说明", Px(110));
            colRemark.ReadOnly = true;
            colRemark.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colRemark.MinimumWidth = Px(50);

            colAddress.ToolTipText = "模块计数所在的 DB 地址；填了地址就按 PLC 读数算寿命，留空则用已用计数";
            colStatus.ToolTipText = "正常 / 临近更换（剩余 ≤10%）/ 需更换（剩余 ≤0）";
            colType.ToolTipText = "焊枪、送丝机构、易损件、气路、水路、电气…";

            gridParts.Columns.AddRange(new DataGridViewColumn[]
            {
                colEnable, colName, colType, colBrand, colAddress,
                colValue, colRemain, colStatus, colRemark
            });
        }

        private static DataGridViewTextBoxColumn TextColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.Width = width;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            return col;
        }

        /// <summary>搭右侧详情：模块信息 / 采集与写入 / 寿命与更换 / 说明 四个分组</summary>
        private void BuildDetailPanel()
        {
            // ---------- 模块信息 ----------
            gbBasic = NewGroup("模块信息");
            capCode = NewCaption("模块编码", gbBasic);
            txtCode = NewText(gbBasic);
            capName = NewCaption("模块名称", gbBasic);
            txtName = NewText(gbBasic);
            capType = NewCaption("模块类型", gbBasic);
            cboType = NewCombo(gbBasic, TypeItems, true);
            capBrand = NewCaption("品牌", gbBasic);
            cboBrand = NewCombo(gbBasic, BrandItems, true);
            capModel = NewCaption("型号", gbBasic);
            txtModel = NewText(gbBasic);
            capSpec = NewCaption("规格", gbBasic);
            txtSpec = NewText(gbBasic);
            capSerial = NewCaption("序列号", gbBasic);
            txtSerial = NewText(gbBasic);
            capPos = NewCaption("安装位置", gbBasic);
            txtPos = NewText(gbBasic);
            capDevice = NewCaption("所属机台", gbBasic);
            lblDevice = NewReadOnlyLabel(gbBasic);
            capUnit = NewCaption("计数单位", gbBasic);
            cboUnit = NewCombo(gbBasic, UnitItems, true);

            // ---------- 采集与写入 ----------
            gbIo = NewGroup("采集与写入");
            capAddress = NewCaption("PLC 地址", gbIo);
            txtAddress = NewText(gbIo);
            capDataType = NewCaption("数据类型", gbIo);
            cboDataType = NewCombo(gbIo, DataTypeItems, false);
            capAccess = NewCaption("读写属性", gbIo);
            cboAccess = NewCombo(gbIo, AccessItems, false);
            capReadValue = NewCaption("当前读数", gbIo);
            lblReadValue = NewReadOnlyLabel(gbIo);
            lblReadValue.Font = new Font(this.Font, FontStyle.Bold);
            lblReadValue.ForeColor = Color.FromArgb(51, 112, 255);
            capWriteValue = NewCaption("写入值", gbIo);
            txtWriteValue = NewText(gbIo);

            btnReadPart = NewButton(gbIo, "读取此模块", false);
            btnWrite = NewButton(gbIo, "写入 PLC", true);
            btnResetCounter = NewButton(gbIo, "计数清零", false);

            // ---------- 寿命与更换 ----------
            gbLife = NewGroup("寿命与更换");
            capServiceLife = NewCaption("寿命设定", gbLife);
            numServiceLife = new NumericUpDown();
            numServiceLife.Font = this.Font;
            numServiceLife.Maximum = 100000000;
            numServiceLife.Increment = 100;
            numServiceLife.TextAlign = HorizontalAlignment.Right;
            numServiceLife.BorderStyle = BorderStyle.FixedSingle;
            gbLife.Controls.Add(numServiceLife);

            capUsed = NewCaption("已用计数", gbLife);
            lblUsed = NewReadOnlyLabel(gbLife);
            capRemain = NewCaption("剩余", gbLife);
            lblRemain = NewReadOnlyLabel(gbLife);
            lblRemain.Font = new Font(this.Font, FontStyle.Bold);

            capLastChange = NewCaption("上次更换", gbLife);
            dtpLastChange = new DateTimePicker();
            dtpLastChange.Font = this.Font;
            dtpLastChange.Format = DateTimePickerFormat.Custom;
            dtpLastChange.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpLastChange.ShowUpDown = true;
            gbLife.Controls.Add(dtpLastChange);

            btnChange = NewButton(gbLife, "记录更换", false);

            // ---------- 说明 ----------
            gbRemark = NewGroup("说明");
            txtRemark = new TextBox();
            txtRemark.Font = this.Font;
            txtRemark.Multiline = true;
            txtRemark.ScrollBars = ScrollBars.Vertical;
            txtRemark.BorderStyle = BorderStyle.FixedSingle;
            gbRemark.Controls.Add(txtRemark);

            // Dock=Top 的叠放顺序与添加顺序相反，最后加的显示在最上面
            panelDetail.Controls.Add(gbRemark);
            panelDetail.Controls.Add(gbLife);
            panelDetail.Controls.Add(gbIo);
            panelDetail.Controls.Add(gbBasic);

            // 给运行期创建的控件补上名字：便于自动化测试/排查时按名字查找
            gbBasic.Name = "gbBasic";
            gbIo.Name = "gbIo";
            gbLife.Name = "gbLife";
            gbRemark.Name = "gbRemark";
            txtCode.Name = "txtCode";
            txtName.Name = "txtName";
            cboType.Name = "cboType";
            cboBrand.Name = "cboBrand";
            txtModel.Name = "txtModel";
            txtSpec.Name = "txtSpec";
            txtSerial.Name = "txtSerial";
            txtPos.Name = "txtPos";
            cboUnit.Name = "cboUnit";
            lblDevice.Name = "lblDevice";
            txtAddress.Name = "txtAddress";
            cboDataType.Name = "cboDataType";
            cboAccess.Name = "cboAccess";
            lblReadValue.Name = "lblReadValue";
            txtWriteValue.Name = "txtWriteValue";
            numServiceLife.Name = "numServiceLife";
            lblUsed.Name = "lblUsed";
            lblRemain.Name = "lblRemain";
            dtpLastChange.Name = "dtpLastChange";
            txtRemark.Name = "txtRemark";
            btnReadPart.Name = "btnReadPart";
            btnWrite.Name = "btnWrite";
            btnResetCounter.Name = "btnResetCounter";
            btnChange.Name = "btnChange";

            // 详情输入变化 → 写回模型
            foreach (Control control in new Control[]
            {
                txtCode, txtName, cboType, cboBrand, txtModel, txtSpec, txtSerial, txtPos, cboUnit,
                txtAddress, txtRemark, txtWriteValue
            })
            {
                if (control is ComboBox) ((ComboBox)control).TextChanged += DetailInput_Changed;
                else control.TextChanged += DetailInput_Changed;
            }

            txtWriteValue.TextChanged -= DetailInput_Changed;   // 写入值是下发用，不进模型

            cboDataType.SelectedIndexChanged += DetailInput_Changed;
            cboAccess.SelectedIndexChanged += DetailInput_Changed;
            numServiceLife.ValueChanged += DetailInput_Changed;
            dtpLastChange.ValueChanged += DetailInput_Changed;

            btnReadPart.Click += BtnReadPart_Click;
            btnWrite.Click += BtnWrite_Click;
            btnResetCounter.Click += BtnResetCounter_Click;
            btnChange.Click += BtnChange_Click;
        }

        private GroupBox NewGroup(string text)
        {
            GroupBox box = new GroupBox();
            box.Text = text;
            box.Font = this.Font;
            box.ForeColor = Color.FromArgb(78, 82, 90);
            box.BackColor = Color.White;
            box.Dock = DockStyle.Top;
            box.Margin = new Padding(0);
            box.Padding = new Padding(Px(12), Px(24), Px(12), Px(8));
            return box;
        }

        private Label NewCaption(string text, Control parent)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = this.Font;
            label.ForeColor = Color.FromArgb(120, 124, 130);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.AutoSize = false;
            parent.Controls.Add(label);
            return label;
        }

        private Label NewReadOnlyLabel(Control parent)
        {
            Label label = new Label();
            label.Font = this.Font;
            label.ForeColor = Color.FromArgb(48, 49, 51);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.AutoSize = false;
            label.BackColor = Color.FromArgb(248, 249, 251);
            label.Text = "—";
            parent.Controls.Add(label);
            return label;
        }

        private TextBox NewText(Control parent)
        {
            TextBox box = new TextBox();
            box.Font = this.Font;
            box.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(box);
            return box;
        }

        private ComboBox NewCombo(Control parent, string[] items, bool editable)
        {
            ComboBox combo = new ComboBox();
            combo.Font = this.Font;
            combo.DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList;
            combo.Items.AddRange(items);
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
            parent.Controls.Add(combo);
            return combo;
        }

        private Button NewButton(Control parent, string text, bool primary)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = primary ? new Font(this.Font, FontStyle.Bold) : this.Font;
            button.UseVisualStyleBackColor = !primary;

            if (primary)
            {
                button.BackColor = Color.FromArgb(51, 112, 255);
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }

            parent.Controls.Add(button);
            return button;
        }

        /// <summary>按字体实测比例缩放（本机 DeviceDpi 恒为 96，但字体按 150% 渲染，只能用 Font.Height 推）</summary>
        private int Px(int value)
        {
            return (int)Math.Round(value * FontScale);
        }

        private float FontScale
        {
            get
            {
                float scale = this.Font.Height / 16f;
                if (scale < 1f) scale = 1f;
                if (scale > 2.5f) scale = 2.5f;
                return scale;
            }
        }

        /// <summary>固定尺寸控件按字体缩放，避免 150% 系统下按钮/标题被截断</summary>
        private void ApplyDpiLayout()
        {
            panelHeader.Height = Px(64);
            labelTitle.Height = Px(30);
            labelDescription.Height = Px(18);

            panelStatus.Height = Px(30);
            lblHint.Width = Px(320);

            btnSave.Width = TextRenderer.MeasureText("保存配置", btnSave.Font).Width + Px(28);
            btnSave.Height = Px(30);

            LayoutDetail();
            LayoutResponsive();
        }

        /// <summary>左右分栏比例：左表 62%，右边详情自适应；极端尺寸做 clamp，防止 SplitterDistance 抛异常</summary>
        private void LayoutResponsive()
        {
            if (splitMain.Width <= 0 || splitMain.Height <= 0) return;

            try
            {
                int desired = (int)(splitMain.Width * 0.62f);
                int min = Px(360);
                int max = splitMain.Width - Px(320);
                if (max < min) max = min;
                if (desired < min) desired = min;
                if (desired > max) desired = max;
                splitMain.SplitterDistance = desired;
            }
            catch (ArgumentOutOfRangeException)
            {
                // 尺寸还在初始化时忽略
            }

            LayoutDetail();
        }

        /// <summary>详情面板内各分组的行式排布（两列：标签 + 输入）</summary>
        private void LayoutDetail()
        {
            if (gbBasic == null) return;

            int pad = Px(14);
            int rowH = Px(30);
            int gap = Px(10);
            int labelW = Math.Max(Px(64), TextRenderer.MeasureText("安装位置", this.Font).Width + Px(8));

            LayoutGroup(gbBasic, pad, rowH, gap, labelW,
                new[] { capCode, capName, capType, capBrand, capModel, capSpec, capSerial, capPos, capDevice, capUnit },
                new Control[] { txtCode, txtName, cboType, cboBrand, txtModel, txtSpec, txtSerial, txtPos, lblDevice, cboUnit });

            int ioTop = LayoutGroup(gbIo, pad, rowH, gap, labelW,
                new[] { capAddress, capDataType, capAccess, capReadValue, capWriteValue },
                new Control[] { txtAddress, cboDataType, cboAccess, lblReadValue, txtWriteValue });

            // 三个按钮排在“写入值”下面一行
            int buttonH = Px(30);
            int buttonW = TextRenderer.MeasureText("读取此模块", this.Font).Width + Px(20);
            int x = pad;
            foreach (Button button in new[] { btnReadPart, btnWrite, btnResetCounter })
            {
                button.Size = new Size(buttonW, buttonH);
                button.Location = new Point(x, ioTop);
                x += buttonW + gap;
            }
            gbIo.Height = ioTop + buttonH + pad;

            int lifeTop = LayoutGroup(gbLife, pad, rowH, gap, labelW,
                new[] { capServiceLife, capUsed, capRemain, capLastChange },
                new Control[] { numServiceLife, lblUsed, lblRemain, dtpLastChange });

            btnChange.Size = new Size(TextRenderer.MeasureText("记录更换", this.Font).Width + Px(20), Px(30));
            btnChange.Location = new Point(pad, lifeTop);
            gbLife.Height = lifeTop + Px(30) + pad;

            gbRemark.Height = Px(120);
            txtRemark.Location = new Point(pad, Px(24));
            txtRemark.Size = new Size(Math.Max(Px(120), gbRemark.ClientSize.Width - pad * 2),
                Math.Max(Px(40), gbRemark.ClientSize.Height - Px(32)));
        }

        /// <summary>把一个分组按“两列成对”排好，返回最后一行的下一行 Y 坐标</summary>
        private int LayoutGroup(GroupBox group, int pad, int rowH, int gap, int labelW, Label[] captions, Control[] inputs)
        {
            int top = Px(26);
            int width = group.ClientSize.Width > Px(80) ? group.ClientSize.Width : panelDetail.ClientSize.Width - Px(20);
            if (width < Px(120)) width = Px(400);

            int inputW = Math.Max(Px(90), (width - pad * 2 - labelW * 2 - gap * 3) / 2);

            for (int i = 0; i < captions.Length && i < inputs.Length; i++)
            {
                int row = i / 2;
                int col = i % 2;
                int labelX = pad + col * (labelW + inputW + gap * 2);
                int y = top + row * rowH;

                captions[i].Location = new Point(labelX, y);
                captions[i].Size = new Size(labelW, Px(25));

                Control input = inputs[i];
                input.Location = new Point(labelX + labelW, y);
                input.Size = new Size(inputW, Px(25));
            }

            int rows = (captions.Length + 1) / 2;
            int bottom = top + rows * rowH;
            group.Height = bottom + pad;
            return bottom + Px(4);
        }

        #endregion

        #region 数据加载与保存

        /// <summary>按当前设备加载模块台账</summary>
        private void LoadParts(bool resetDirty)
        {
            if (!EnsureDb()) return;

            try
            {
                int deviceId = CurrentDeviceId();
                List<Part> list = FreeSQLHelper.GetList<Part>(p => p.DeviceId == deviceId, p => p.Id, true);

                _parts.Clear();
                _parts.AddRange(list);
                _deletedIds.Clear();
                _liveText.Clear();
                _liveNumber.Clear();

                if (resetDirty) _dirty = false;

                RebuildGridRows();
                RefreshBrandItems();

                if (_parts.Count == 0)
                {
                    SetStatus("当前设备还没有模块台账：可点“新增模块”逐个录入，或点“生成预设”按焊接机常见组件生成一套。", true);
                }
                else
                {
                    SetStatus(string.Format("已载入 {0} 个模块", _parts.Count), true);
                }

                BindDetail(CurrentPart());
                UpdateHint();
            }
            catch (Exception ex)
            {
                Error("加载模块台账失败：" + ex.Message);
                LogHelper.Error(ex, "加载模块台账失败", LogCategory);
            }
        }

        /// <summary>用 _parts 重建表格行（尽量保持原来的选中项）</summary>
        private void RebuildGridRows()
        {
            Part keep = CurrentPart();

            _binding = true;
            try
            {
                gridParts.Rows.Clear();

                foreach (Part part in _parts)
                {
                    int index = gridParts.Rows.Add();
                    DataGridViewRow row = gridParts.Rows[index];
                    row.Tag = part;
                    FillRow(row, part);
                }
            }
            finally
            {
                _binding = false;
            }

            if (keep != null)
            {
                int index = _parts.IndexOf(keep);
                if (index >= 0 && index < gridParts.Rows.Count)
                    gridParts.CurrentCell = gridParts.Rows[index].Cells[1];
            }
        }

        /// <summary>把模块数据填到表格行</summary>
        private void FillRow(DataGridViewRow row, Part part)
        {
            Color statusColor;

            row.Cells[0].Value = part.Enable;
            row.Cells[1].Value = part.ModuleName;
            row.Cells[2].Value = part.ModuleType;
            row.Cells[3].Value = part.Brand;
            row.Cells[4].Value = part.PlcAddress;
            row.Cells[5].Value = LiveText(part);
            row.Cells[6].Value = RemainText(part);
            row.Cells[7].Value = StatusText(part);
            row.Cells[7].Style.ForeColor = TryGetStatusColor(part, out statusColor)
                ? statusColor
                : Color.FromArgb(48, 49, 51);
            row.Cells[6].Style.ForeColor = row.Cells[7].Style.ForeColor;
            row.Cells[7].Style.Font = new Font(gridParts.Font, FontStyle.Bold);
            row.Cells[8].Value = part.Remark;
        }

        /// <summary>只刷新读数/剩余/状态三列（采集后调用，避免整表重建）</summary>
        private void RefreshLiveCells()
        {
            foreach (DataGridViewRow row in gridParts.Rows)
            {
                Part part = row.Tag as Part;
                if (part == null) continue;

                Color statusColor;
                bool hasColor = TryGetStatusColor(part, out statusColor);

                row.Cells[5].Value = LiveText(part);
                row.Cells[6].Value = RemainText(part);
                row.Cells[7].Value = StatusText(part);
                row.Cells[7].Style.ForeColor = hasColor ? statusColor : Color.FromArgb(48, 49, 51);
                row.Cells[6].Style.ForeColor = hasColor ? statusColor : Color.FromArgb(48, 49, 51);
                row.Cells[7].Style.Font = new Font(gridParts.Font, FontStyle.Bold);

                // 行底色：需更换淡红、临近更换淡橙、停用淡灰，其余保持默认
                string status = StatusText(part);
                if (!part.Enable) row.DefaultCellStyle.BackColor = Color.FromArgb(242, 243, 245);
                else if (status == "需更换") row.DefaultCellStyle.BackColor = Color.FromArgb(255, 236, 232);
                else if (status == "临近更换") row.DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 230);
                else row.DefaultCellStyle.BackColor = Color.Empty;
            }

            UpdateHint();
            UpdateDetailLiveValues();
        }

        /// <summary>保存：校验 + 对账（Id&gt;0 更新，Id=0 插入，删掉的统一删）</summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;
            if (!ValidateParts()) return;

            try
            {
                string now = DateTime.Now.ToString(TimeFormat);
                int insert = 0, update = 0;

                foreach (Part part in _parts)
                {
                    part.DeviceId = CurrentDeviceId();
                    part.UpdateTime = now;
                    if (string.IsNullOrEmpty(part.CreateTime)) part.CreateTime = now;
                    if (part.ScaleFactor == 0 && part.OffsetValue == 0) part.ScaleFactor = 1;

                    if (part.Id > 0)
                    {
                        FreeSQLHelper.Update(part);
                        update++;
                    }
                    else
                    {
                        part.Id = (int)FreeSQLHelper.InsertAndGetId(part);
                        insert++;
                    }
                }

                foreach (int id in _deletedIds)
                    FreeSQLHelper.DeleteById<Part>(id);

                _deletedIds.Clear();

                LoadParts(true);

                SetStatus(string.Format("已保存：新增 {0} 条、更新 {1} 条", insert, update), true);
                _dirty = false;
                UpdateHint();
                WriteOperateLog("保存配置", string.Format("模块台账保存（新增 {0}、更新 {1}）", insert, update), 0, true);
                LogHelper.Info(string.Format("配件台账保存完成：新增 {0} 条，更新 {1} 条", insert, update), LogCategory);
            }
            catch (Exception ex)
            {
                Error("保存失败：" + ex.Message);
                LogHelper.Error(ex, "保存配件台账失败", LogCategory);
                WriteOperateLog("保存配置", "保存失败：" + ex.Message, 0, false);
            }
        }

        /// <summary>必填、唯一性与地址格式校验</summary>
        private bool ValidateParts()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Part part in _parts)
            {
                part.ModuleName = (part.ModuleName ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(part.ModuleName))
                {
                    Warn("有模块名称为空，请填写后再保存（名称是台账的唯一标识）。");
                    return false;
                }

                if (!names.Add(part.ModuleName))
                {
                    Warn("模块名称重复：" + part.ModuleName + "\r\n同一设备下名称必须唯一，请改名后再保存。");
                    return false;
                }

                if (!string.IsNullOrEmpty(part.PlcAddress))
                {
                    PlcTarget target;
                    if (!TryParseAddress(part.PlcAddress, out target))
                    {
                        Warn(string.Format("模块「{0}」的 PLC 地址格式不对：{1}\r\n正确写法：DB103.DBW0 / DB103.DBD4 / DB103.DBX0.1 / DB103.DBB8",
                            part.ModuleName, part.PlcAddress));
                        return false;
                    }

                    PlcDataType dataType = (PlcDataType)part.DataType;
                    if (!TypeMatchesKind(dataType, target.Kind))
                    {
                        Warn(string.Format("模块「{0}」的类型与地址宽度不匹配：{1} 不能按 {2} 读。\r\n{3}",
                            part.ModuleName, target.Text, EnumText.ToText(dataType), KindHint(target.Kind)));
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>新增一个空模块并选中它</summary>
        private void BtnAddPart_Click(object sender, EventArgs e)
        {
            Part part = Part.CreateNew(CurrentDeviceId(), NextModuleName());
            _parts.Add(part);
            _dirty = true;

            RebuildGridRows();

            int index = _parts.IndexOf(part);
            if (index >= 0 && index < gridParts.Rows.Count)
                gridParts.CurrentCell = gridParts.Rows[index].Cells[1];

            BindDetail(part);
            if (txtName.CanFocus) { txtName.Focus(); txtName.SelectAll(); }

            SetStatus("已新增模块，填好名称/品牌/型号后点“保存配置”。", true);
            UpdateHint();
        }

        /// <summary>生成不重复的默认模块名：新模块1、新模块2…</summary>
        private string NextModuleName()
        {
            int index = 1;
            while (_parts.Any(p => string.Equals(p.ModuleName, "新模块" + index, StringComparison.OrdinalIgnoreCase)))
                index++;

            return "新模块" + index;
        }

        /// <summary>删除选中模块（库里有的，保存时才真删）</summary>
        private void BtnDeletePart_Click(object sender, EventArgs e)
        {
            Part part = CurrentPart();
            if (part == null)
            {
                Warn("请先在列表里选中要删除的模块。");
                return;
            }

            if (MessageBox.Show(this, string.Format("确定删除模块「{0}」吗？\r\n\r\n点“保存配置”后才会从数据库删除。", part.ModuleName),
                    "删除模块", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (part.Id > 0) _deletedIds.Add(part.Id);

            _parts.Remove(part);
            _liveText.Remove(part);
            _liveNumber.Remove(part);
            _dirty = true;

            RebuildGridRows();
            BindDetail(CurrentPart());
            UpdateHint();

            SetStatus("已删除模块「" + part.ModuleName + "」，点“保存配置”生效。", true);
            WriteOperateLog("删除模块", "删除模块：" + part.ModuleName, part.Id, true);
        }

        /// <summary>刷新：有未保存修改先确认</summary>
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (_dirty && !ConfirmDiscard("当前有未保存的修改，刷新会丢弃这些修改。\r\n\r\n继续刷新吗？")) return;

            LoadParts(true);
            if (S7PlcHelper.IsConnected()) PollOnce(false);
            UpdatePlcState();
        }

        /// <summary>把库里用过的品牌补进品牌下拉，避免每次手打</summary>
        private void RefreshBrandItems()
        {
            string text = cboBrand.Text;
            List<string> items = new List<string>(BrandItems);

            try
            {
                foreach (Part part in FreeSQLHelper.GetList<Part>())
                {
                    string brand = (part.Brand ?? string.Empty).Trim();
                    if (brand.Length > 0 && !items.Contains(brand)) items.Add(brand);
                }
            }
            catch
            {
                // 查库失败就用预置品牌，不影响编辑
            }

            _binding = true;
            try
            {
                cboBrand.Items.Clear();
                cboBrand.Items.AddRange(items.ToArray());
                cboBrand.Text = text;
            }
            finally
            {
                _binding = false;
            }
        }

        #endregion

        #region 详情面板绑定

        /// <summary>当前选中的模块</summary>
        private Part CurrentPart()
        {
            DataGridViewRow row = gridParts.CurrentRow;
            return row == null ? null : row.Tag as Part;
        }

        private void GridParts_SelectionChanged(object sender, EventArgs e)
        {
            if (_updatingDetail) return;

            try
            {
                _updatingDetail = true;
                BindDetail(CurrentPart());
            }
            catch (Exception ex)
            {
                LogHelper.Warn("刷新模块详情失败：" + ex.Message, LogCategory);
            }
            finally
            {
                _updatingDetail = false;
            }
        }

        /// <summary>把模块数据回填到右侧控件</summary>
        private void BindDetail(Part part)
        {
            bool has = part != null;
            SetDetailEnabled(has);

            _binding = true;
            try
            {
                if (!has)
                {
                    txtCode.Text = string.Empty;
                    txtName.Text = string.Empty;
                    txtModel.Text = string.Empty;
                    txtSpec.Text = string.Empty;
                    txtSerial.Text = string.Empty;
                    txtPos.Text = string.Empty;
                    cboUnit.Text = string.Empty;
                    txtAddress.Text = string.Empty;
                    txtWriteValue.Text = string.Empty;
                    txtRemark.Text = string.Empty;
                    lblDevice.Text = "—";
                    lblReadValue.Text = "—";
                    lblUsed.Text = "—";
                    lblRemain.Text = "—";
                    cboType.Text = string.Empty;
                    cboBrand.Text = string.Empty;
                    numServiceLife.Value = 0;
                    dtpLastChange.Value = DateTime.Now;
                    return;
                }

                txtCode.Text = part.ModuleCode;
                txtName.Text = part.ModuleName;
                cboType.Text = part.ModuleType;
                cboBrand.Text = part.Brand;
                txtModel.Text = part.Model;
                txtSpec.Text = part.Spec;
                txtSerial.Text = part.SerialNo;
                txtPos.Text = part.Position;
                cboUnit.Text = string.IsNullOrEmpty(part.Unit) ? "次" : part.Unit;
                lblDevice.Text = DeviceName(part.DeviceId);

                txtAddress.Text = part.PlcAddress;

                string typeText = DataTypeName((PlcDataType)part.DataType);
                cboDataType.SelectedItem = typeText;
                if (cboDataType.SelectedIndex < 0) cboDataType.Text = typeText;

                string accessText = EnumText.ToText((PointAccess)part.ReadWrite);
                cboAccess.SelectedItem = accessText;
                if (cboAccess.SelectedIndex < 0) cboAccess.Text = accessText;

                decimal life = part.ServiceLife;
                if (life < numServiceLife.Minimum) life = numServiceLife.Minimum;
                if (life > numServiceLife.Maximum) life = numServiceLife.Maximum;
                numServiceLife.Value = life;

                dtpLastChange.Value = ParseTime(part.LastChangeTime);
                txtRemark.Text = part.Remark;

                UpdateDetailLiveValues();
            }
            finally
            {
                _binding = false;
            }
        }

        /// <summary>详情面板可用性（没选中模块时全部禁用）</summary>
        private void SetDetailEnabled(bool enabled)
        {
            foreach (Control control in new Control[]
            {
                txtCode, txtName, cboType, cboBrand, txtModel, txtSpec, txtSerial, txtPos, cboUnit,
                txtAddress, cboDataType, cboAccess, txtWriteValue, numServiceLife, dtpLastChange, txtRemark,
                btnReadPart, btnWrite, btnResetCounter, btnChange
            })
            {
                control.Enabled = enabled;
            }
        }

        /// <summary>刷新详情里的“当前读数 / 已用 / 剩余”三处只读文本</summary>
        private void UpdateDetailLiveValues()
        {
            Part part = CurrentPart();
            if (part == null || lblReadValue == null) return;

            bool wasBinding = _binding;
            _binding = true;
            try
            {
                Color color;

                lblReadValue.Text = LiveText(part);
                lblUsed.Text = string.Format("{0} {1}", UsedCount(part), string.IsNullOrEmpty(part.Unit) ? "次" : part.Unit);
                lblRemain.Text = RemainText(part);
                lblRemain.ForeColor = TryGetStatusColor(part, out color) ? color : Color.FromArgb(48, 49, 51);
            }
            finally
            {
                _binding = wasBinding;
            }
        }

        /// <summary>详情输入变化 → 写回模型 + 同步表格行</summary>
        private void DetailInput_Changed(object sender, EventArgs e)
        {
            if (_binding || _updatingDetail) return;

            Part part = CurrentPart();
            if (part == null) return;

            part.ModuleCode = Trim(txtCode.Text);
            part.ModuleName = Trim(txtName.Text);
            part.ModuleType = Trim(cboType.Text);

            string brand = Trim(cboBrand.Text);
            if (brand != part.Brand)
            {
                part.Brand = brand;

                // 新品牌记进下拉，下次直接选
                _binding = true;
                try
                {
                    if (brand.Length > 0 && !cboBrand.Items.Contains(brand)) cboBrand.Items.Add(brand);
                }
                finally
                {
                    _binding = false;
                }
            }

            part.Model = Trim(txtModel.Text);
            part.Spec = Trim(txtSpec.Text);
            part.SerialNo = Trim(txtSerial.Text);
            part.Position = Trim(txtPos.Text);
            part.Unit = Trim(cboUnit.Text);
            part.PlcAddress = Trim(txtAddress.Text);
            part.Remark = Trim(txtRemark.Text);
            part.ServiceLife = (int)numServiceLife.Value;
            part.LastChangeTime = dtpLastChange.Value.ToString(TimeFormat);

            PlcDataType dataType;
            part.DataType = TryParseDataType(cboDataType.Text, out dataType) ? (int)dataType : part.DataType;
            part.ReadWrite = (int)ParseAccess(cboAccess.Text);

            // 同步表格行
            DataGridViewRow row = gridParts.CurrentRow;
            if (row != null && ReferenceEquals(row.Tag, part))
            {
                Color statusColor;

                _binding = true;
                try
                {
                    row.Cells[1].Value = part.ModuleName;
                    row.Cells[2].Value = part.ModuleType;
                    row.Cells[3].Value = part.Brand;
                    row.Cells[4].Value = part.PlcAddress;
                    row.Cells[5].Value = LiveText(part);
                    row.Cells[6].Value = RemainText(part);
                    row.Cells[7].Value = StatusText(part);
                    row.Cells[7].Style.ForeColor = TryGetStatusColor(part, out statusColor)
                        ? statusColor
                        : Color.FromArgb(48, 49, 51);
                    row.Cells[8].Value = part.Remark;
                }
                finally
                {
                    _binding = false;
                }
            }

            _dirty = true;
            UpdateHint();
        }

        /// <summary>表格里勾启用（只允许改这一列）</summary>
        private void GridParts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_binding || e.RowIndex < 0 || e.ColumnIndex != 0) return;

            Part part = gridParts.Rows[e.RowIndex].Tag as Part;
            if (part == null) return;

            part.Enable = Convert.ToBoolean(gridParts.Rows[e.RowIndex].Cells[0].Value ?? false);
            _dirty = true;
            UpdateHint();
        }

        /// <summary>复选框改完立刻提交，不用等离开单元格</summary>
        private void GridParts_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gridParts.IsCurrentCellDirty && gridParts.CurrentCell is DataGridViewCheckBoxCell)
                gridParts.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void GridParts_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        #endregion

        #region 采集

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                if (!S7PlcHelper.IsConnected())
                    SetStatus("PLC 未连接：自动监控已开启，连上后自动开始读取。", false);

                _pollTimer.Interval = (int)numInterval.Value;
                _pollTimer.Start();
                PollOnce(false);
            }
            else
            {
                _pollTimer.Stop();
                SetStatus("自动监控已停止。", true);
            }
        }

        private void NumInterval_ValueChanged(object sender, EventArgs e)
        {
            _pollTimer.Interval = (int)numInterval.Value;
        }

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            PollOnce(false);
        }

        private void BtnReadOnce_Click(object sender, EventArgs e)
        {
            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法读取。请先在主界面连接 PLC。");
                return;
            }

            PollOnce(true);
        }

        /// <summary>读一轮所有启用且配了地址的模块</summary>
        private void PollOnce(bool manual)
        {
            if (_reading) return;

            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                if (manual) Warn("PLC 未连接，无法读取。请先在主界面连接 PLC。");
                return;
            }

            List<Part> targets = _parts.Where(p => p.Enable && !string.IsNullOrWhiteSpace(p.PlcAddress)).ToList();
            if (targets.Count == 0)
            {
                if (manual) SetStatus("没有启用且配置了 PLC 地址的模块，读取跳过。", true);
                return;
            }

            _reading = true;

            Task.Run(() =>
            {
                List<ReadResult> results = new List<ReadResult>(targets.Count);

                foreach (Part part in targets)
                {
                    ReadResult result = new ReadResult { Part = part };

                    try
                    {
                        PlcTarget target;
                        if (!TryParseAddress(part.PlcAddress, out target))
                        {
                            result.Error = "地址格式错误";
                        }
                        else
                        {
                            string text;
                            double number;
                            string error;

                            if (TryReadRaw(target, (PlcDataType)part.DataType, out text, out number, out error))
                            {
                                result.Success = true;
                                result.Number = ApplyScale(number, part);
                                result.Text = FormatNumber(result.Number);
                            }
                            else
                            {
                                result.Error = error;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Error = ex.Message;
                    }

                    results.Add(result);
                }

                SafeInvoke(() => ApplyReadResults(results, manual));
            });
        }

        /// <summary>回到 UI 线程刷结果</summary>
        private void ApplyReadResults(List<ReadResult> results, bool manual)
        {
            _reading = false;

            int ok = 0;
            List<string> errors = new List<string>();

            foreach (ReadResult result in results)
            {
                if (result.Success)
                {
                    ok++;
                    _liveText[result.Part] = result.Text;
                    _liveNumber[result.Part] = result.Number;
                }
                else
                {
                    _liveText[result.Part] = "读取失败";
                    _liveNumber.Remove(result.Part);
                    errors.Add(string.Format("{0}：{1}", result.Part.ModuleName, result.Error));
                }
            }

            RefreshLiveCells();

            string summary = string.Format("读取完成：{0}/{1} 个模块成功（{2}）",
                ok, results.Count, DateTime.Now.ToString("HH:mm:ss"));
            SetStatus(summary, ok == results.Count);

            if (errors.Count > 0)
            {
                LogHelper.Warn(summary + "\r\n" + string.Join("\r\n", errors.ToArray()), LogCategory);

                if (manual)
                {
                    MessageBox.Show(this, "以下模块读取失败：\r\n\r\n" + string.Join("\r\n", errors.ToArray()),
                        "读取结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>读取单个模块（详情面板按钮）：等同立即读取一轮</summary>
        private void BtnReadPart_Click(object sender, EventArgs e)
        {
            Part part = CurrentPart();
            if (part == null) return;

            if (string.IsNullOrWhiteSpace(part.PlcAddress))
            {
                Warn("该模块还没配置 PLC 地址，无法读取。");
                return;
            }

            BtnReadOnce_Click(sender, e);
        }

        #endregion

        #region 写入与更换

        /// <summary>写 PLC：把“写入值”写到该模块地址</summary>
        private void BtnWrite_Click(object sender, EventArgs e)
        {
            Part part = CurrentPart();
            if (part == null)
            {
                Warn("请先选中一个模块。");
                return;
            }

            if (string.IsNullOrWhiteSpace(part.PlcAddress))
            {
                Warn("该模块还没配置 PLC 地址，无法写入。");
                return;
            }

            PointAccess access = (PointAccess)part.ReadWrite;
            if (access == PointAccess.Read)
            {
                Warn("该模块的读写属性是“只读”，不允许写入。\r\n请在右侧把读写属性改为“只写/读写”。");
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法写入。请先在主界面连接 PLC。");
                return;
            }

            PlcTarget target;
            if (!TryParseAddress(part.PlcAddress, out target))
            {
                Warn("PLC 地址格式不对：" + part.PlcAddress);
                return;
            }

            string input = (txtWriteValue.Text ?? string.Empty).Trim();
            if (input.Length == 0)
            {
                Warn("请先填写要写入的值。");
                return;
            }

            if (MessageBox.Show(this, string.Format("确定把 {0} 写成 {1} 吗？\r\n\r\n模块：{2}（{3}）",
                    target.Text, input, part.ModuleName, part.Brand),
                    "写入 PLC", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string error;
                if (!TryWriteValue(part, target, (PlcDataType)part.DataType, input, out error))
                {
                    Error("写入失败：" + error);
                    LogHelper.Warn(string.Format("模块 {0} 写入 {1}={2} 失败：{3}",
                        part.ModuleName, target.Text, input, error), LogCategory);
                    WriteOperateLog("写入 PLC", string.Format("{0} ← {1} 失败：{2}", target.Text, input, error), part.Id, false);
                    return;
                }

                SetStatus(string.Format("已写入 {0} = {1}（{2}）", target.Text, input, DateTime.Now.ToString("HH:mm:ss")), true);
                LogHelper.Info(string.Format("模块 {0} 写入 {1} = {2}", part.ModuleName, target.Text, input), LogCategory);
                WriteOperateLog("写入 PLC", string.Format("{0}（{1}）← {2}", part.ModuleName, target.Text, input), part.Id, true);

                // 写后回读一次，让界面显示真值
                PollOnce(false);
            }
            catch (Exception ex)
            {
                Error("写入异常：" + ex.Message);
                LogHelper.Error(ex, "写入配件计数失败", LogCategory);
            }
        }

        /// <summary>计数清零（不改更换日期）</summary>
        private void BtnResetCounter_Click(object sender, EventArgs e)
        {
            Part part = CurrentPart();
            if (part == null)
            {
                Warn("请先选中一个模块。");
                return;
            }

            string tail = string.IsNullOrWhiteSpace(part.PlcAddress)
                ? "该模块没有 PLC 地址，只清库里的已用计数。"
                : "同时会把 PLC 地址 " + part.PlcAddress + " 写 0（PLC 未连接时只清库里的计数）。";

            if (MessageBox.Show(this, string.Format("确定把模块「{0}」的计数清零吗？\r\n\r\n{1}", part.ModuleName, tail),
                    "计数清零", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ClearCounter(part, false);
        }

        /// <summary>记录一次更换：计数清零 + 上次更换时间 = 现在</summary>
        private void BtnChange_Click(object sender, EventArgs e)
        {
            Part part = CurrentPart();
            if (part == null)
            {
                Warn("请先选中一个模块。");
                return;
            }

            if (MessageBox.Show(this, string.Format("确认更换了模块「{0}」吗？\r\n\r\n将清零计数，并把上次更换时间记为现在。", part.ModuleName),
                    "记录更换", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ClearCounter(part, true);
        }

        /// <summary>清零计数（markChange=true 时同时更新更换时间并留痕）</summary>
        private void ClearCounter(Part part, bool markChange)
        {
            string note = string.Empty;

            if (!string.IsNullOrWhiteSpace(part.PlcAddress))
            {
                PlcTarget target;
                if (TryParseAddress(part.PlcAddress, out target))
                {
                    if (!S7PlcHelper.IsConnected())
                    {
                        note = "（PLC 未连接，只清了库里的计数）";
                    }
                    else
                    {
                        try
                        {
                            string error;
                            if (!TryWriteValue(part, target, (PlcDataType)part.DataType, "0", out error))
                                note = "（PLC 清零失败：" + error + "）";
                        }
                        catch (Exception ex)
                        {
                            note = "（PLC 清零异常：" + ex.Message + "）";
                        }
                    }
                }
            }

            part.UsedCount = 0;
            _liveNumber.Remove(part);
            _liveText[part] = "0";

            if (markChange)
            {
                part.LastChangeTime = DateTime.Now.ToString(TimeFormat);
                dtpLastChange.Value = DateTime.Now;
            }

            _dirty = true;

            if (part.Id > 0)
            {
                try
                {
                    part.UpdateTime = DateTime.Now.ToString(TimeFormat);
                    FreeSQLHelper.Update(part);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("清零后写库失败：" + ex.Message, LogCategory);
                }
            }

            RefreshLiveCells();

            string action = markChange ? "记录更换" : "计数清零";
            SetStatus(string.Format("{0}：{1} {2}", action, part.ModuleName, note), note.Length == 0);
            WriteOperateLog(action, string.Format("{0}（{1}）{2}", part.ModuleName, part.PlcAddress, note), part.Id, note.Length == 0);
            LogHelper.Info(string.Format("{0}：{1} {2}", action, part.ModuleName, note), LogCategory);
        }

        #endregion

        #region 生成预设

        /// <summary>按焊接机常见组件生成一套台账（地址用 DB103，现场按实际地址核对）</summary>
        private void BtnPreset_Click(object sender, EventArgs e)
        {
            if (_parts.Count > 0)
            {
                DialogResult choice = MessageBox.Show(this,
                    "当前已有模块台账。\r\n\r\n选“是”= 追加到现有台账后面；选“否”= 清空后重新生成；选“取消”= 放弃。",
                    "生成预设", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (choice == DialogResult.Cancel) return;

                if (choice == DialogResult.No)
                {
                    foreach (Part old in _parts)
                        if (old.Id > 0) _deletedIds.Add(old.Id);

                    _parts.Clear();
                    _liveText.Clear();
                    _liveNumber.Clear();
                }
            }

            int deviceId = CurrentDeviceId();
            string now = DateTime.Now.ToString(TimeFormat);
            int added = 0;

            foreach (Part part in BuildPreset(deviceId, now))
            {
                // 追加时跳过同名，避免唯一性冲突
                if (_parts.Any(p => string.Equals(p.ModuleName, part.ModuleName, StringComparison.OrdinalIgnoreCase)))
                    continue;

                _parts.Add(part);
                added++;
            }

            _dirty = true;
            RebuildGridRows();
            BindDetail(CurrentPart());
            UpdateHint();

            SetStatus(string.Format("已生成 {0} 个预设模块（地址按「部件寿命」DB 块号的默认布局），核对地址与寿命后点“保存配置”。", added), true);
            WriteOperateLog("生成预设", string.Format("生成 {0} 个焊接机常用组件预设", added), 0, true);
        }

        /// <summary>
        /// 预设清单：名称 / 类型 / 品牌 / 型号 / 规格 / 地址后缀 / 寿命 / 单位 / 安装位置 / 说明
        /// 地址前缀的 DB 号取「设置 → 通讯设置 → PLC → DB 块号 → 部件寿命」（默认 103），
        /// 这样改配置里一处，预设与 tb_plc_point 里的部件寿命点位就能一起对上。
        /// </summary>
        private static List<Part> BuildPreset(int deviceId, string now)
        {
            List<Part> list = new List<Part>();

            int dbNo = 103;
            try
            {
                RuntimeSettings settings = RuntimeSettings.Load();
                if (settings != null && settings.DbPartLife > 0) dbNo = settings.DbPartLife;
            }
            catch
            {
                // 配置读不到就用默认 DB103，不影响生成
            }

            Action<string, string, string, string, string, string, int, string, string, string> add =
                (name, type, brand, model, spec, address, life, unit, position, remark) =>
                {
                    Part part = Part.CreateNew(deviceId, name);
                    part.ModuleCode = "P" + (list.Count + 1).ToString("00");
                    part.ModuleType = type;
                    part.Brand = brand;
                    part.Model = model;
                    part.Spec = spec;
                    part.PlcAddress = "DB" + dbNo + "." + address;
                    part.ServiceLife = life;
                    part.Unit = unit;
                    part.Position = position;
                    part.Remark = remark;
                    part.CreateTime = now;
                    part.UpdateTime = now;

                    list.Add(part);
                };

            add("焊枪总成", "焊枪", "松下(Panasonic)", "YT-35CS4", "350A 空冷", "DBW0", 200000, "次", "机器人 J6 法兰", "按打弧次数计寿命");
            add("导电嘴", "易损件", "松下(Panasonic)", "TET02014", "φ1.2 M8", "DBW2", 3000, "次", "焊枪前端", "磨损超差会导致电弧不稳");
            add("保护嘴（喷嘴）", "易损件", "松下(Panasonic)", "TETB2020", "φ16 铬锆铜", "DBW4", 5000, "次", "焊枪前端", "飞溅堆积要清理，变形即换");
            add("送丝轮", "送丝机构", "福尼斯(Fronius)", "44.0001.4158", "φ1.2 V 型", "DBW6", 20000, "次", "送丝机内", "打滑会造成送丝不稳");
            add("送丝软管", "送丝机构", "宾采尔(Binzel)", "145.0384.5", "3m 钢衬", "DBW8", 2000, "次", "送丝机→焊枪", "堵丝、抖动时优先检查");
            add("送丝电机", "送丝机构", "松下(Panasonic)", "M91Z60GK4", "60W 直流", "DBW10", 500000, "次", "送丝机内", "按运行次数计");
            add("保护气流量计", "气路", "SMC", "PF2A710-04", "0~50L/min", "DBW12", 1000000, "次", "气路面板", "读数漂移需标定");
            add("气路电磁阀", "气路", "Festo", "VUVG-L10", "DC24V", "DBW14", 500000, "次", "气路面板", "按动作次数计寿命");
            add("冷却水箱", "水路", "特域(S&A)", "CW-5200", "5.2kW 制冷", "DBW16", 20000, "小时", "机台旁", "按运行小时数计");
            add("水流开关", "水路", "SMC", "PF3W504", "1~10L/min", "DBW18", 200000, "次", "回水管路", "流量异常立即停机");
            add("接地电缆", "电气", "宾采尔(Binzel)", "500A 接地线", "35mm² 3m", "DBW20", 100000, "次", "工件夹具侧", "接触不良会引起偏弧");
            add("二次焊接电缆", "电气", "林肯(Lincoln)", "K1780", "600A 5m", "DBW22", 100000, "次", "焊机→送丝机", "检查绝缘与接头");

            return list;
        }

        #endregion

        #region 寿命计算与显示

        /// <summary>显示用读数文本</summary>
        private string LiveText(Part part)
        {
            string text;
            if (_liveText.TryGetValue(part, out text)) return text;

            return string.IsNullOrWhiteSpace(part.PlcAddress) ? "—" : "未读";
        }

        /// <summary>已用计数：有 PLC 读数就用读数，否则用库里的 used_count</summary>
        private int UsedCount(Part part)
        {
            double number;
            if (_liveNumber.TryGetValue(part, out number))
                return (int)Math.Round(number);

            return part.UsedCount;
        }

        /// <summary>剩余寿命文本</summary>
        private string RemainText(Part part)
        {
            if (part.ServiceLife <= 0) return "—";

            int remain = part.ServiceLife - UsedCount(part);
            string number = Math.Abs(remain) >= 100000
                ? (remain / 10000.0).ToString("0.#", CultureInfo.CurrentCulture) + "万"  // 大数压缩，避免列宽截断
                : remain.ToString(CultureInfo.CurrentCulture);

            return number + (string.IsNullOrEmpty(part.Unit) ? string.Empty : " " + part.Unit);
        }

        /// <summary>状态文本</summary>
        private string StatusText(Part part)
        {
            if (!part.Enable) return "停用";
            if (part.ServiceLife <= 0) return "不跟踪";

            int remain = part.ServiceLife - UsedCount(part);
            if (remain <= 0) return "需更换";
            if (remain <= part.ServiceLife / 10.0) return "临近更换";

            return "正常";
        }

        /// <summary>状态颜色：正常绿、临近橙、需更换红、停用灰</summary>
        private bool TryGetStatusColor(Part part, out Color color)
        {
            color = Color.FromArgb(144, 147, 153);

            if (!part.Enable) return true;
            if (part.ServiceLife <= 0) return true;

            int remain = part.ServiceLife - UsedCount(part);

            if (remain <= 0) { color = Color.FromArgb(192, 0, 0); return true; }
            if (remain <= part.ServiceLife / 10.0) { color = Color.FromArgb(214, 128, 0); return true; }

            color = Color.FromArgb(22, 128, 61);
            return true;
        }

        /// <summary>工程量换算：显示 = 原始 × 系数 + 偏移</summary>
        private static double ApplyScale(double raw, Part part)
        {
            double scale = part.ScaleFactor;
            if (Math.Abs(scale) < double.Epsilon) scale = 1;

            return raw * scale + part.OffsetValue;
        }

        private static string FormatNumber(double value)
        {
            if (Math.Abs(value - Math.Round(value)) < 0.0001)
                return ((long)Math.Round(value)).ToString(CultureInfo.CurrentCulture);

            return value.ToString("0.###", CultureInfo.CurrentCulture);
        }

        #endregion

        #region PLC 读写底层

        /// <summary>按类型从 PLC 读原始值</summary>
        private static bool TryReadRaw(PlcTarget target, PlcDataType dataType, out string text, out double number,
            out string error)
        {
            text = string.Empty;
            number = 0;
            error = string.Empty;

            try
            {
                switch (dataType)
                {
                    case PlcDataType.Bool:
                    {
                        bool value = S7PlcHelper.ReadDbBit(target.Db, target.ByteOffset, (byte)target.BitOffset);
                        number = value ? 1 : 0;
                        text = value ? "1" : "0";
                        return true;
                    }
                    case PlcDataType.Byte:
                    {
                        byte[] bytes = S7PlcHelper.ReadDbBytes(target.Db, target.ByteOffset, 1);
                        if (bytes == null || bytes.Length < 1) { error = "读取为空"; return false; }
                        number = bytes[0];
                        text = bytes[0].ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Word:
                    {
                        byte[] bytes = ReadBigEndian(target, 2, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToUInt16(bytes, 0);
                        text = ((ushort)number).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Int16:
                    {
                        short value = S7PlcHelper.ReadDbInt16(target.Db, target.ByteOffset);
                        number = value;
                        text = value.ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Int32:
                    {
                        byte[] bytes = ReadBigEndian(target, 4, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToInt32(bytes, 0);
                        text = ((int)number).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.DWord:
                    {
                        byte[] bytes = ReadBigEndian(target, 4, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToUInt32(bytes, 0);
                        text = ((uint)number).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Float:
                    {
                        float value = S7PlcHelper.ReadDbReal(target.Db, target.ByteOffset);
                        if (float.IsNaN(value) || float.IsInfinity(value)) { error = "浮点值无效"; return false; }
                        number = value;
                        text = value.ToString("0.###", CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.Double:
                    {
                        byte[] bytes = ReadBigEndian(target, 8, out error);
                        if (bytes == null) return false;
                        number = BitConverter.ToDouble(bytes, 0);
                        text = number.ToString("0.###", CultureInfo.CurrentCulture);
                        return true;
                    }
                    case PlcDataType.String:
                    {
                        string value = S7PlcHelper.ReadDbString(target.Db, target.ByteOffset);
                        text = value ?? string.Empty;
                        return true;
                    }
                    default:
                        error = "不支持的类型";
                        return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>写一个值到 PLC（按类型分发）</summary>
        private static bool TryWriteValue(Part part, PlcTarget target, PlcDataType dataType, string input, out string error)
        {
            error = string.Empty;

            try
            {
                switch (dataType)
                {
                    case PlcDataType.Bool:
                    {
                        bool value;
                        if (!TryParseBool(input, out value)) { error = "Bool 只接受 1/0、true/false、开/关"; return false; }
                        return S7PlcHelper.WriteDbBit(target.Db, target.ByteOffset, (byte)target.BitOffset, value);
                    }
                    case PlcDataType.Byte:
                    {
                        byte value;
                        if (!byte.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                        { error = "Byte 取值范围 0~255"; return false; }
                        return S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, new[] { value });
                    }
                    case PlcDataType.Word:
                    {
                        ushort value;
                        if (!ushort.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                        { error = "Word 取值范围 0~65535"; return false; }
                        byte[] bytes = BitConverter.GetBytes(value);
                        Array.Reverse(bytes);
                        return S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, bytes);
                    }
                    case PlcDataType.Int16:
                    {
                        short value;
                        if (!short.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                        { error = "Int 取值范围 -32768~32767"; return false; }
                        return S7PlcHelper.WriteDbInt16(target.Db, target.ByteOffset, value);
                    }
                    case PlcDataType.Int32:
                    {
                        int value;
                        if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                        { error = "DInt 超出取值范围"; return false; }
                        byte[] bytes = BitConverter.GetBytes(value);
                        Array.Reverse(bytes);
                        return S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, bytes);
                    }
                    case PlcDataType.DWord:
                    {
                        uint value;
                        if (!uint.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                        { error = "DWord 超出取值范围"; return false; }
                        byte[] bytes = BitConverter.GetBytes(value);
                        Array.Reverse(bytes);
                        return S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, bytes);
                    }
                    case PlcDataType.Float:
                    {
                        double raw;
                        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out raw))
                        { error = "Real 需要填数字"; return false; }
                        return S7PlcHelper.WriteDbReal(target.Db, target.ByteOffset, (float)raw);
                    }
                    case PlcDataType.Double:
                    {
                        double raw;
                        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out raw))
                        { error = "LReal 需要填数字"; return false; }
                        byte[] bytes = BitConverter.GetBytes(raw);
                        Array.Reverse(bytes);
                        return S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, bytes);
                    }
                    case PlcDataType.String:
                    {
                        return S7PlcHelper.WriteDbString(target.Db, target.ByteOffset, input);
                    }
                    default:
                        error = "不支持的类型";
                        return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>读 2/4/8 字节并转成小端（S7 是大端）</summary>
        private static byte[] ReadBigEndian(PlcTarget target, int length, out string error)
        {
            error = string.Empty;

            byte[] bytes = S7PlcHelper.ReadDbBytes(target.Db, target.ByteOffset, length);
            if (bytes == null || bytes.Length < length)
            {
                error = "读取长度不足";
                return null;
            }

            byte[] copy = new byte[length];
            Array.Copy(bytes, copy, length);
            Array.Reverse(copy);
            return copy;
        }

        private static bool TryParseBool(string text, out bool value)
        {
            value = false;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string s = text.Trim();

            if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase) || s == "开" || s == "是")
            {
                value = true;
                return true;
            }

            if (s == "0" || s.Equals("false", StringComparison.OrdinalIgnoreCase) || s == "关" || s == "否")
            {
                value = false;
                return true;
            }

            return false;
        }

        #endregion

        #region 地址与类型解析

        /// <summary>解析 DB 地址</summary>
        private static bool TryParseAddress(string text, out PlcTarget target)
        {
            target = null;
            if (string.IsNullOrWhiteSpace(text)) return false;

            Match match = AddressRegex.Match(text.Trim());
            if (!match.Success) return false;

            target = new PlcTarget();
            target.Db = int.Parse(match.Groups["db"].Value, CultureInfo.InvariantCulture);
            target.Kind = match.Groups["kind"].Value.ToUpperInvariant();
            target.ByteOffset = int.Parse(match.Groups["byte"].Value, CultureInfo.InvariantCulture);

            if (match.Groups["bit"].Success)
                target.BitOffset = int.Parse(match.Groups["bit"].Value, CultureInfo.InvariantCulture);

            return true;
        }

        private static bool TryParseDataType(string text, out PlcDataType dataType)
        {
            dataType = PlcDataType.Int16;
            if (string.IsNullOrWhiteSpace(text)) return false;

            if (Enum.TryParse(text.Trim(), true, out dataType)) return true;

            // 兼容现场写 Int / DInt / Real 的习惯
            string s = text.Trim().ToUpperInvariant();
            if (s == "INT") { dataType = PlcDataType.Int16; return true; }
            if (s == "DINT") { dataType = PlcDataType.Int32; return true; }
            if (s == "REAL") { dataType = PlcDataType.Float; return true; }
            if (s == "LREAL") { dataType = PlcDataType.Double; return true; }

            return false;
        }

        private static string DataTypeName(PlcDataType dataType)
        {
            return dataType.ToString();
        }

        /// <summary>类型与地址宽度是否匹配</summary>
        private static bool TypeMatchesKind(PlcDataType dataType, string kind)
        {
            switch (kind)
            {
                case "DBX": return dataType == PlcDataType.Bool;
                case "DBB": return dataType == PlcDataType.Byte;
                case "DBW": return dataType == PlcDataType.Int16 || dataType == PlcDataType.Word;
                default:
                    return dataType != PlcDataType.Bool && dataType != PlcDataType.Byte
                           && dataType != PlcDataType.Int16 && dataType != PlcDataType.Word;
            }
        }

        private static string KindHint(string kind)
        {
            switch (kind)
            {
                case "DBX": return "DBX 只能配 Bool。";
                case "DBB": return "DBB 只能配 Byte。";
                case "DBW": return "DBW 只能配 Int16 / Word。";
                default: return "DBD 可配 Int32 / DWord / Float / Double / String。";
            }
        }

        private static PointAccess ParseAccess(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return PointAccess.ReadWrite;

            string s = text.Trim();
            if (s == "只读") return PointAccess.Read;
            if (s == "只写") return PointAccess.Write;
            if (s == "读写") return PointAccess.ReadWrite;

            PointAccess access;
            return Enum.TryParse(s, true, out access) ? access : PointAccess.ReadWrite;
        }

        #endregion

        #region 通用辅助

        private static string Trim(string text)
        {
            return text == null ? string.Empty : text.Trim();
        }

        private static DateTime ParseTime(string text)
        {
            DateTime value;
            if (!string.IsNullOrWhiteSpace(text) &&
                DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value))
                return value;

            return DateTime.Now;
        }

        /// <summary>数据库是否可用</summary>
        private bool EnsureDb()
        {
            if (FreeSQLHelper.IsInitialized) return true;

            SetStatus("数据库未就绪：请检查设置页“数据库”配置后重启程序", false);
            return false;
        }

        /// <summary>只在 tb_part 不存在时建表，已有表不动</summary>
        private void EnsureTables()
        {
            if (_tablesReady || !FreeSQLHelper.IsInitialized) return;
            _tablesReady = true;

            try
            {
                FreeSQLHelper.EnsureTable<Part>();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("配件表结构自检失败（若表已存在可忽略）：" + ex.Message, LogCategory);
            }
        }

        /// <summary>刷 PLC 连接提示</summary>
        private void UpdatePlcState()
        {
            bool connected = S7PlcHelper.IsConnected();
            lblPlcState.Text = connected ? "PLC：已连接" : "PLC：未连接";
            lblPlcState.ForeColor = connected ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        /// <summary>底部右侧统计</summary>
        private void UpdateHint()
        {
            int total = _parts.Count;
            int enabled = _parts.Count(p => p.Enable);
            string text = string.Format("{0} 个模块 / {1} 个启用", total, enabled);

            if (_dirty) text += " · 有未保存修改";

            lblHint.Text = text;
            lblHint.ForeColor = _dirty ? Color.FromArgb(214, 128, 0) : Color.FromArgb(144, 147, 153);
        }

        private bool ConfirmDiscard(string message)
        {
            return MessageBox.Show(this, message, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        /// <summary>当前设备 Id（取主窗体的 CurrentDevice，取不到按 0 处理）</summary>
        private int CurrentDeviceId()
        {
            try
            {
                MainForm main = this.FindForm() as MainForm;
                if (main != null && main.CurrentDevice != null) return main.CurrentDevice.Id;
            }
            catch
            {
                // 独立打开页面（设计器/测试）时忽略
            }

            return 0;
        }

        /// <summary>设备名（取设备台账，取不到就显示编号）</summary>
        private string DeviceName(int deviceId)
        {
            if (!FreeSQLHelper.IsInitialized) return deviceId == 0 ? "未绑定" : "设备 #" + deviceId;

            try
            {
                Device device = FreeSQLHelper.GetById<Device>(deviceId);
                if (device != null && !string.IsNullOrWhiteSpace(device.DeviceName)) return device.DeviceName;
            }
            catch
            {
                // 查不到就退回编号显示
            }

            return deviceId == 0 ? "未绑定" : "设备 #" + deviceId;
        }

        /// <summary>操作日志留痕</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return;

                OperateLog log = new OperateLog
                {
                    Module = ModuleName,
                    Action = action,
                    Content = Truncate(content, 500),
                    TargetId = targetId,
                    Result = result,
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                };

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写操作日志失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>后台线程回 UI 的安全调用</summary>
        private void SafeInvoke(Action action)
        {
            if (action == null) return;

            try
            {
                if (IsDisposed || Disposing)
                {
                    _reading = false;
                    return;
                }

                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch
            {
                _reading = false;
            }
        }

        private void SetStatus(string text, bool ok)
        {
            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            SetStatus(message, false);
            MessageBox.Show(this, message, "出错", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}

