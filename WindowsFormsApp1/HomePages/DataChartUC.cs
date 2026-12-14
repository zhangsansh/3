using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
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
    /// 数据监控（首页「数据图表」按钮）：
    /// 把机台要看的 PLC 数据点配置化——名称 + DB 地址 + 类型 + 读写属性，
    /// 页面按周期读取并显示当前值，选中的点位画最近趋势曲线，需要时可以把值写回 PLC。
    ///
    /// 代码分成两个文件：
    ///   - DataChartUC.Designer.cs：控件声明 / 位置 / 属性（VS 设计器可直接拖）；
    ///   - 本文件：点位增删改、落库、采集、曲线绘制、写入与留痕。
    ///
    /// 数据落库：tb_plc_point（一个设备一份点表），字段与界面列的对应关系：
    ///   名称 → point_name、地址 → address（同时解析出 db_no / byte_offset / bit_offset）、
    ///   类型 → data_type、读写 → read_write、单位 → unit、说明 → remark、启用 → enable。
    ///
    /// 地址写法（只支持 DB 区，M/I/Q 需另外扩展 S7PlcHelper）：
    ///   DB101.DBD4   → Real / DInt / DWord，按 4 字节
    ///   DB101.DBW2   → Int / Word，按 2 字节
    ///   DB101.DBX0.1 → Bool，第 0 字节第 1 位
    ///   DB101.DBB12  → Byte，单字节
    ///
    /// 工程量换算沿用点位表里的 ScaleFactor / OffsetValue：
    ///   显示值 = 原始值 × 系数 + 偏移；写入时按反函数还原成原始值。
    ///
    /// 采集使用 System.Windows.Forms.Timer 触发、Task.Run 里读写（S7 通讯是阻塞的），
    /// 结果回到 UI 线程刷到表格；同一时刻只允许一轮采集（_reading 互斥），避免周期短时堆任务。
    /// </summary>
    public partial class DataChartUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类（Logs\Data\yyyy-MM-dd.log）</summary>
        private const string LogCategory = "Data";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "数据监控";

        /// <summary>时间格式，与各表字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>趋势曲线每个点位保留的样本数</summary>
        private const int MaxSamples = 300;

        /// <summary>DB 地址解析：DB101.DBD4 / DB101.DBW2 / DB101.DBX0.1 / DB101.DBB12</summary>
        private static readonly Regex AddressRegex = new Regex(
            @"^DB(?<db>\d+)\s*\.\s*(?<kind>DBD|DBW|DBX|DBB)\s*(?<byte>\d+)(?:\s*\.\s*(?<bit>[0-7]))?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>类型下拉的候选（与 <see cref="PlcDataType"/> 的成员名一致，保存时用 Enum.TryParse 还原）</summary>
        private static readonly string[] DataTypeItems =
        {
            "Bool", "Int16", "Int32", "Float", "Double", "Byte", "Word", "DWord", "String"
        };

        /// <summary>读写下拉的候选</summary>
        private static readonly string[] AccessItems = { "只读", "只写", "读写" };

        #endregion

        #region 字段

        /// <summary>采集定时器</summary>
        private readonly Timer _pollTimer = new Timer();

        /// <summary>是否有一轮采集正在跑（后台线程读 PLC，界面线程刷新）</summary>
        private bool _reading;

        /// <summary>配置是否有未保存修改</summary>
        private bool _dirty;

        /// <summary>界面绑定期间置 true，屏蔽「改值 → 脏标记」</summary>
        private bool _binding;

        /// <summary>运行设置（DB 块号、PLC IP 等）</summary>
        private RuntimeSettings _settings;

        /// <summary>点位历史样本：键 = 点位名称（同设备内业务上唯一）</summary>
        private readonly Dictionary<string, List<Sample>> _history = new Dictionary<string, List<Sample>>();

        /// <summary>表结构同步过一次</summary>
        private bool _tablesReady;

        /// <summary>是否有未保存的点位配置</summary>
        private bool _configDirty;

        /// <summary>趋势曲线用的字体（缓存，避免每次 Paint 都 new Font）</summary>
        private Font _axisFont;
        private Font _valueFont;
        private Font _emptyFont;

        /// <summary>防止 SelectionChanged / CurrentCellChanged 重复处理</summary>
        private bool _updatingPanel;

        /// <summary>一条趋势样本</summary>
        private struct Sample
        {
            public DateTime Time;
            public double Value;
            public string Text;
        }

        #endregion

        #region 内部类型

        /// <summary>解析出来的读写下发目标</summary>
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

        /// <summary>采集结果</summary>
        private sealed class ReadResult
        {
            public DataGridViewRow Row;
            public PlcPoint Point;
            public bool Success;
            public string Text;
            public double Number;
            public string Error;
        }

        #endregion

        #region 构造与生命周期

        public DataChartUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：建表头、读配置、缩放、加载点位（只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildColumns();
            ApplyDpiLayout();

            try
            {
                _settings = RuntimeSettings.Load();
            }
            catch (Exception ex)
            {
                _settings = new RuntimeSettings();
                LogHelper.Warn("读取运行设置失败，按默认地址工作：" + ex.Message, LogCategory);
            }

            // 曲线画在普通 Panel 上，开双缓冲减少闪烁
            EnableDoubleBuffer(chartCanvas);
            chartCanvas.Paint += ChartCanvas_Paint;
            chartCanvas.Resize += ChartCanvas_Paint_Invalidate;

            _axisFont = new Font("微软雅黑", 8F);
            _valueFont = new Font("微软雅黑", 8.5F, FontStyle.Bold);
            _emptyFont = new Font("微软雅黑", 9F);

            _pollTimer.Interval = (int)numInterval.Value;
            _pollTimer.Tick += PollTimer_Tick;

            this.Disposed += DataChartUC_Disposed;

            EnsureTables();
            LoadPoints(true);
            UpdatePlcState();
        }

        /// <summary>每次显示：刷 PLC 连接状态，顺带读一次（有连接时）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!IsLoaded) return;

            UpdatePlcState();

            if (S7PlcHelper.IsConnected() && !_dirty) PollOnce(false);
        }

        private void DataChartUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                _pollTimer.Stop();
                _pollTimer.Dispose();

                if (_axisFont != null) _axisFont.Dispose();
                if (_valueFont != null) _valueFont.Dispose();
                if (_emptyFont != null) _emptyFont.Dispose();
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
            btnAddPoint.Click += BtnAddPoint_Click;
            btnDeletePoint.Click += BtnDeletePoint_Click;
            btnSave.Click += BtnSave_Click;
            btnReadOnce.Click += BtnReadOnce_Click;
            btnPreset.Click += BtnPreset_Click;
            btnWrite.Click += BtnWrite_Click;

            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;

            gridPoints.SelectionChanged += GridPoints_SelectionChanged;
            // 代码里直接改 CurrentCell 时 SelectionChanged 不一定触发，再挂一个 CurrentCellChanged 双保险
            gridPoints.CurrentCellChanged += GridPoints_SelectionChanged;
            gridPoints.CellValueChanged += GridPoints_CellValueChanged;
            gridPoints.CurrentCellDirtyStateChanged += GridPoints_CurrentCellDirtyStateChanged;
            gridPoints.DataError += GridPoints_DataError;

            // 页面隐藏时停止采集，避免后台偷偷读 PLC
            this.VisibleChanged += DataChartUC_VisibleChanged;

            // 窗口拖动缩放时保持表格与曲线的比例
            this.Resize += DataChartUC_Resize;
        }

        private void DataChartUC_Resize(object sender, EventArgs e)
        {
            LayoutResponsive();
        }

        private void DataChartUC_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) _pollTimer.Stop();
            else if (chkAuto.Checked) _pollTimer.Start();
        }

        #endregion

        #region 界面构建

        /// <summary>建点位表列：启用 / 名称 / 地址 / 类型 / 单位 / 读写 / 当前值 / 读取时间 / 说明</summary>
        private void BuildColumns()
        {
            gridPoints.Columns.Clear();

            DataGridViewCheckBoxColumn colEnable = new DataGridViewCheckBoxColumn();
            colEnable.Name = "colEnable";
            colEnable.HeaderText = "启用";
            colEnable.Width = Px(52);
            colEnable.SortMode = DataGridViewColumnSortMode.NotSortable;

            DataGridViewTextBoxColumn colName = TextColumn("colName", "名称", Px(160));
            DataGridViewTextBoxColumn colAddress = TextColumn("colAddress", "PLC 地址", Px(150));

            DataGridViewComboBoxColumn colType = new DataGridViewComboBoxColumn();
            colType.Name = "colType";
            colType.HeaderText = "类型";
            colType.Width = Px(90);
            colType.FlatStyle = FlatStyle.Flat;
            colType.Items.AddRange(DataTypeItems);
            colType.SortMode = DataGridViewColumnSortMode.NotSortable;

            DataGridViewTextBoxColumn colUnit = TextColumn("colUnit", "单位", Px(70));

            DataGridViewComboBoxColumn colAccess = new DataGridViewComboBoxColumn();
            colAccess.Name = "colAccess";
            colAccess.HeaderText = "读写";
            colAccess.Width = Px(80);
            colAccess.FlatStyle = FlatStyle.Flat;
            colAccess.Items.AddRange(AccessItems);
            colAccess.SortMode = DataGridViewColumnSortMode.NotSortable;

            DataGridViewTextBoxColumn colValue = TextColumn("colValue", "当前值", Px(120));
            colValue.ReadOnly = true;
            colValue.DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
            colValue.DefaultCellStyle.Font = new Font(gridPoints.Font, FontStyle.Bold);
            colValue.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            DataGridViewTextBoxColumn colTime = TextColumn("colTime", "读取时间", Px(150));
            colTime.ReadOnly = true;
            colTime.DefaultCellStyle.ForeColor = Color.FromArgb(140, 144, 150);

            DataGridViewTextBoxColumn colRemark = TextColumn("colRemark", "说明", Px(160));
            colRemark.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colRemark.MinimumWidth = Px(100);

            colAddress.ToolTipText = "DB 区地址：DB101.DBD4（Real/DInt）/ DB101.DBW2（Int/Word）/ DB101.DBX0.1（Bool）/ DB101.DBB12（Byte）";
            colType.ToolTipText = "按 S7 类型选择：Bool 开关量、Int16 整数、Float 实数、String 文本…";
            colAccess.ToolTipText = "只读=仅采集显示；只写/读写=允许在下方写入 PLC";

            gridPoints.Columns.AddRange(new DataGridViewColumn[]
            {
                colEnable, colName, colAddress, colType, colUnit, colAccess, colValue, colTime, colRemark
            });

            gridPoints.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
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

        /// <summary>按字体实测比例缩放固定尺寸，避免系统缩放后标题/工具栏被截断</summary>
        private void ApplyDpiLayout()
        {
            panelHeader.Height = Px(64);
            labelTitle.Height = Px(30);
            labelDescription.Height = Px(18);

            panelStatus.Height = Px(30);
            lblHint.Width = Px(320);

            btnSave.Size = new Size(TextRenderer.MeasureText("保存配置", btnSave.Font).Width + Px(24), Px(30));
            btnWrite.Size = new Size(TextRenderer.MeasureText("写入 PLC", btnWrite.Font).Width + Px(24), Px(32));

            panelWrite.Height = Px(46);

            // 写入条从右往左排：写入按钮 → 值输入框 → “写入值：”，左边留给点位说明
            int margin = Px(6);
            int width = panelWrite.Width;

            btnWrite.Location = new Point(width - btnWrite.Width - margin, Px(6));

            txtWriteValue.Size = new Size(Px(140), Px(25));
            txtWriteValue.Location = new Point(btnWrite.Left - txtWriteValue.Width - Px(8), Px(10));

            lblWriteValue.Width = TextRenderer.MeasureText("写入值：", lblWriteValue.Font).Width + Px(2);
            lblWriteValue.Location = new Point(txtWriteValue.Left - lblWriteValue.Width, Px(10));

            lblWritePoint.Width = Math.Max(Px(100), lblWriteValue.Left - Px(10));

            lblChartTitle.Height = Px(26);
            splitMain.SplitterDistance = Math.Max(Px(180), splitMain.Height * 55 / 100);

            LayoutResponsive();
        }

        /// <summary>窗口尺寸变化时保持「表格 55% / 曲线 45%」的比例</summary>
        private void LayoutResponsive()
        {
            if (splitMain.Height <= Px(200)) return;

            int distance = splitMain.Height * 55 / 100;
            if (Math.Abs(splitMain.SplitterDistance - distance) > Px(10))
            {
                try
                {
                    splitMain.SplitterDistance = distance;
                }
                catch (ArgumentOutOfRangeException)
                {
                    // 极端尺寸（最小化/还原瞬间）下忽略，下次 Resize 再算
                }
            }
        }

        /// <summary>给原生 Panel 开双缓冲（属性是 protected，只能反射设置）</summary>
        private static void EnableDoubleBuffer(Control control)
        {
            try
            {
                PropertyInfo property = typeof(Panel).GetProperty("DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (property != null) property.SetValue(control, true, null);
            }
            catch
            {
                // 反射失败就让它闪一点，不影响功能
            }
        }

        private void ChartCanvas_Paint_Invalidate(object sender, EventArgs e)
        {
            chartCanvas.Invalidate();
        }

        #endregion

        #region 点位加载与保存

        /// <summary>从 tb_plc_point 读当前设备的点表并铺到表格</summary>
        private void LoadPoints(bool resetHistory)
        {
            if (!EnsureDb())
            {
                SetStatus("数据库未就绪，点位配置不可用", false);
                return;
            }

            List<PlcPoint> points = new List<PlcPoint>();
            try
            {
                int deviceId = CurrentDeviceId();
                points = FreeSQLHelper.GetList<PlcPoint>(p => p.DeviceId == deviceId, p => p.Id, true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载点位失败", LogCategory);
                SetStatus("加载点位失败：" + ex.Message, false);
            }

            if (resetHistory) _history.Clear();

            _binding = true;
            try
            {
                gridPoints.Rows.Clear();

                foreach (PlcPoint point in points)
                {
                    int index = gridPoints.Rows.Add(
                        point.Enable,
                        point.PointName,
                        string.IsNullOrEmpty(point.Address) ? BuildAddress(point) : point.Address,
                        DataTypeName(point),
                        point.Unit,
                        AccessText((PointAccess)point.ReadWrite),
                        string.Empty,
                        string.Empty,
                        point.Remark);

                    gridPoints.Rows[index].Tag = point;
                }
            }
            finally
            {
                _binding = false;
            }

            _dirty = false;
            _configDirty = false;
            UpdateHint();
            UpdateWritePanel();
            chartCanvas.Invalidate();

            SetStatus(points.Count == 0
                ? "还没有点位配置：可点“新增点位”手工添加，或点“生成预设”按默认 DB 布局生成一份。"
                : string.Format("已载入 {0} 个点位", points.Count), true);
        }

        /// <summary>保存表格里的点位配置（新增/更新/删除一次对齐数据库）</summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            gridPoints.EndEdit();

            List<PlcPoint> points;
            string error;
            if (!CollectPoints(out points, out error))
            {
                Warn(error);
                return;
            }

            int deviceId = CurrentDeviceId();
            try
            {
                List<PlcPoint> existed = FreeSQLHelper.GetList<PlcPoint>(p => p.DeviceId == deviceId);
                HashSet<int> keepIds = new HashSet<int>(points.Where(p => p.Id > 0).Select(p => p.Id));

                // 表里已经不存在的点位：删除
                foreach (PlcPoint old in existed)
                {
                    if (keepIds.Contains(old.Id)) continue;
                    FreeSQLHelper.Delete<PlcPoint>(p => p.Id == old.Id);
                }

                string now = DateTime.Now.ToString(TimeFormat);

                foreach (PlcPoint point in points)
                {
                    point.DeviceId = deviceId;
                    point.CreateTime = string.IsNullOrEmpty(point.CreateTime) ? now : point.CreateTime;

                    if (point.Id > 0) FreeSQLHelper.Update(point);
                    else FreeSQLHelper.Insert(point);
                }

                _dirty = false;
                _configDirty = false;

                int count = points.Count;
                WriteOperateLog("修改", string.Format("保存点位配置：共 {0} 个点位（设备 {1}）", count, deviceId), 0, true);
                LogHelper.Info(string.Format("保存点位配置 {0} 个（设备 {1}）", count, deviceId), LogCategory);

                LoadPoints(false);
                SetStatus(string.Format("点位配置已保存，共 {0} 个", count), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "保存点位配置失败", LogCategory);
                WriteOperateLog("修改", "保存点位配置失败：" + ex.Message, 0, false);
                Error("保存失败：" + ex.Message);
            }
        }

        /// <summary>把表格内容收集成实体；地址/类型非法时返回 false 并给出原因</summary>
        private bool CollectPoints(out List<PlcPoint> points, out string error)
        {
            points = new List<PlcPoint>();
            error = string.Empty;
            List<string> errors = new List<string>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataGridViewRow row in gridPoints.Rows)
            {
                if (row.IsNewRow) continue;

                string name = CellText(row.Cells[1]);
                string address = CellText(row.Cells[2]);
                string typeText = CellText(row.Cells[3]);
                string accessText = CellText(row.Cells[5]);

                if (name.Length == 0 && address.Length == 0) continue;   // 整行空白直接忽略

                int line = row.Index + 1;

                if (name.Length == 0)
                {
                    errors.Add("第 " + line + " 行：名称不能为空");
                    continue;
                }

                if (!names.Add(name))
                {
                    errors.Add("第 " + line + " 行：名称「" + name + "」重复");
                    continue;
                }

                PlcTarget target;
                if (!TryParseAddress(address, out target))
                {
                    errors.Add("第 " + line + " 行：地址「" + address + "」格式不对，示例 DB101.DBD4 / DB101.DBW2 / DB101.DBX0.1");
                    continue;
                }

                PlcDataType dataType;
                if (!TryParseDataType(typeText, out dataType))
                {
                    errors.Add("第 " + line + " 行：类型「" + typeText + "」不支持");
                    continue;
                }

                if (!TypeMatchesKind(dataType, target.Kind))
                {
                    errors.Add(string.Format("第 {0} 行：类型 {1} 与地址 {2} 不匹配（{3}）",
                        line, typeText, target.Text, KindHint(target.Kind)));
                    continue;
                }

                PlcPoint point = row.Tag as PlcPoint ?? new PlcPoint();
                point.PointName = name;
                point.PointCode = string.IsNullOrEmpty(point.PointCode) ? "P" + line.ToString("000") : point.PointCode;
                point.AreaType = (int)PlcArea.Db;
                point.Address = address.ToUpperInvariant();
                point.DbNo = target.Db;
                point.ByteOffset = target.ByteOffset;
                point.BitOffset = target.BitOffset;
                point.DataType = (int)dataType;
                point.ReadWrite = (int)ParseAccess(accessText);
                point.Unit = CellText(row.Cells[4]);
                point.Remark = CellText(row.Cells[8]);
                point.Enable = row.Cells[0].Value != null && Convert.ToBoolean(row.Cells[0].Value);

                // 系数/偏移不在界面里编辑，沿用库里的值；新点位按 1 / 0
                if (point.ScaleFactor == 0 && point.OffsetValue == 0) point.ScaleFactor = 1;

                points.Add(point);
            }

            if (errors.Count > 0)
            {
                error = "点位配置有问题：\r\n\r\n" + string.Join("\r\n", errors.ToArray());
                return false;
            }

            return true;
        }

        /// <summary>新增一行空点位（默认只读 Real，地址留空等用户填）</summary>
        private void BtnAddPoint_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            _binding = true;
            int index;
            try
            {
                index = gridPoints.Rows.Add(true, "新点位" + (gridPoints.Rows.Count + 1).ToString("00"),
                    "DB101.DBD0", "Float", string.Empty, "只读", string.Empty, string.Empty, string.Empty);
            }
            finally
            {
                _binding = false;
            }

            gridPoints.CurrentCell = gridPoints.Rows[index].Cells[1];
            gridPoints.BeginEdit(true);

            _dirty = true;
            _configDirty = true;
            UpdateHint();
            SetStatus("已新增一行，填好名称与地址后记得点“保存配置”。", true);
        }

        /// <summary>删除选中点位（保存后才真正从库中移除）</summary>
        private void BtnDeletePoint_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = gridPoints.CurrentRow;
            if (row == null || row.IsNewRow) return;

            string name = CellText(row.Cells[1]);
            if (MessageBox.Show(this, string.Format("确定删除点位「{0}」吗？点“保存配置”后才生效。", name),
                    "删除点位", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            _binding = true;
            try
            {
                gridPoints.Rows.Remove(row);
            }
            finally
            {
                _binding = false;
            }

            _dirty = true;
            _configDirty = true;
            UpdateHint();
            UpdateWritePanel();
            SetStatus("已删除点位「" + name + "」，点“保存配置”写入数据库。", true);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (_configDirty && !ConfirmDiscard("有未保存的点位配置，刷新会丢弃这些修改。确定继续吗？")) return;

            LoadPoints(true);
            UpdatePlcState();
        }

        #endregion

        #region 采集

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                _pollTimer.Interval = (int)numInterval.Value;
                _pollTimer.Start();

                if (!S7PlcHelper.IsConnected())
                {
                    SetStatus("自动监控已开启，但 PLC 未连接；连上后会自动开始读取。", false);
                }
                else
                {
                    SetStatus("自动监控已开启，周期 " + numInterval.Value + "ms", true);
                }
            }
            else
            {
                _pollTimer.Stop();
                SetStatus("自动监控已关闭", true);
            }
        }

        private void NumInterval_ValueChanged(object sender, EventArgs e)
        {
            _pollTimer.Interval = (int)numInterval.Value;
        }

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible) return;
            if (!chkAuto.Checked) return;

            UpdatePlcState();
            PollOnce(false);
        }

        /// <summary>立即读取一次（手动按钮）</summary>
        private void BtnReadOnce_Click(object sender, EventArgs e)
        {
            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法读取。请先在通讯设置里确认 IP / 机架 / 槽号，或启动采集。");
                UpdatePlcState();
                return;
            }

            PollOnce(true);
        }

        /// <summary>
        /// 读取一轮：先把要读的行快照下来，后台线程逐点读，回到 UI 线程刷值与曲线。
        /// </summary>
        private void PollOnce(bool manual)
        {
            if (_reading) return;

            List<DataGridViewRow> rows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in gridPoints.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells[0].Value == null || !Convert.ToBoolean(row.Cells[0].Value)) continue;
                rows.Add(row);
            }

            if (rows.Count == 0)
            {
                if (manual) SetStatus("没有启用的点位可读，先在表格里勾选“启用”。", false);
                return;
            }

            _reading = true;
            if (manual) SetStatus("正在读取 " + rows.Count + " 个点位…", true);

            Task.Run(() =>
            {
                List<ReadResult> results = new List<ReadResult>(rows.Count);

                foreach (DataGridViewRow row in rows)
                {
                    ReadResult result = new ReadResult { Row = row, Point = row.Tag as PlcPoint };
                    try
                    {
                        ReadPoint(row, result);
                    }
                    catch (Exception ex)
                    {
                        result.Success = false;
                        result.Error = ex.Message;
                    }
                    results.Add(result);
                }

                SafeInvoke(() => ApplyResults(results, manual));
            });
        }

        /// <summary>在后台线程上读一个点位（不要碰界面控件）</summary>
        private void ReadPoint(DataGridViewRow row, ReadResult result)
        {
            string address = CellText(row.Cells[2]);
            string typeText = CellText(row.Cells[3]);

            PlcTarget target;
            if (!TryParseAddress(address, out target))
            {
                result.Success = false;
                result.Error = "地址格式不对";
                return;
            }

            PlcDataType dataType;
            if (!TryParseDataType(typeText, out dataType))
            {
                result.Success = false;
                result.Error = "类型不支持";
                return;
            }

            PlcPoint point = result.Point;
            double scale = point == null || point.ScaleFactor == 0 ? 1 : point.ScaleFactor;
            double offset = point == null ? 0 : point.OffsetValue;

            string text;
            double number;
            if (!TryReadRaw(target, dataType, out text, out number, out string error))
            {
                result.Success = false;
                result.Error = error;
                return;
            }

            // 工程量换算：只有数值型才换算，String 原样显示
            if (dataType != PlcDataType.String && (scale != 1 || offset != 0))
            {
                number = number * scale + offset;
                text = number.ToString("0.###", CultureInfo.CurrentCulture);
            }

            result.Success = true;
            result.Text = text;
            result.Number = number;
        }

        /// <summary>回 UI 线程刷新表格、曲线与状态</summary>
        private void ApplyResults(List<ReadResult> results, bool manual)
        {
            if (IsDisposed || !IsHandleCreated) return;

            _reading = false;

            int ok = 0;
            int fail = 0;
            StringBuilder errors = new StringBuilder();
            string now = DateTime.Now.ToString("HH:mm:ss");

            try
            {
                gridPoints.SuspendLayout();

                foreach (ReadResult result in results)
                {
                    if (result.Row == null || result.Row.DataGridView == null) continue;

                    if (!result.Success)
                    {
                        fail++;
                        if (errors.Length < 300)
                        {
                            errors.AppendLine(string.Format("· {0}：{1}", CellText(result.Row.Cells[1]), result.Error));
                        }
                        if (result.Row.Cells[6].Value == null || CellText(result.Row.Cells[6]).Length == 0)
                        {
                            result.Row.Cells[6].Value = "读取失败";
                            result.Row.Cells[6].Style.ForeColor = Color.FromArgb(192, 0, 0);
                        }
                        continue;
                    }

                    ok++;
                    result.Row.Cells[6].Value = result.Text;
                    result.Row.Cells[6].Style.ForeColor = Color.FromArgb(32, 36, 44);
                    result.Row.Cells[7].Value = now;

                    // 记趋势（String 不画线）
                    PlcDataType dataType;
                    if (result.Point != null && TryParseDataType(CellText(result.Row.Cells[3]), out dataType) &&
                        dataType == PlcDataType.String)
                    {
                        continue;
                    }

                    string key = CellText(result.Row.Cells[1]);
                    List<Sample> list;
                    if (!_history.TryGetValue(key, out list))
                    {
                        list = new List<Sample>(MaxSamples);
                        _history[key] = list;
                    }

                    list.Add(new Sample { Time = DateTime.Now, Value = result.Number, Text = result.Text });
                    if (list.Count > MaxSamples) list.RemoveRange(0, list.Count - MaxSamples);
                }
            }
            finally
            {
                gridPoints.ResumeLayout();
            }

            UpdatePlcState();
            chartCanvas.Invalidate();

            string summary = string.Format("读取完成：成功 {0} 个，失败 {1} 个（{2}）", ok, fail, now);
            SetStatus(summary, fail == 0);

            if (fail > 0)
            {
                LogHelper.Warn(summary + "\r\n" + errors, LogCategory);
                if (manual)
                {
                    MessageBox.Show(this, "部分点位读取失败：\r\n\r\n" + errors, "读取结果",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>按类型从 PLC 读原始值（后台线程调用）</summary>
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

        /// <summary>读 2/4/8 字节并转成小端（S7 是大端，BitConverter 默认小端）</summary>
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
            Array.Reverse(copy);    // 大端 → 小端
            return copy;
        }

        #endregion

        #region 写入

        /// <summary>写入选中点位（需要“只写 / 读写”属性）</summary>
        private void BtnWrite_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = gridPoints.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                Warn("请先在表格里选中要写入的点位。");
                return;
            }

            string name = CellText(row.Cells[1]);
            string address = CellText(row.Cells[2]);
            string typeText = CellText(row.Cells[3]);

            PointAccess access = ParseAccess(CellText(row.Cells[5]));
            if (access == PointAccess.Read)
            {
                Warn("点位「" + name + "」是只读的，如需写入请把“读写”改成只写或读写并保存配置。");
                return;
            }

            PlcTarget target;
            if (!TryParseAddress(address, out target))
            {
                Warn("地址「" + address + "」格式不对，无法写入。");
                return;
            }

            PlcDataType dataType;
            if (!TryParseDataType(typeText, out dataType))
            {
                Warn("类型「" + typeText + "」不支持，无法写入。");
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                Warn("PLC 未连接，无法写入。");
                UpdatePlcState();
                return;
            }

            string input = (txtWriteValue.Text ?? string.Empty).Trim();
            if (input.Length == 0)
            {
                Warn("请填写要写入的值。");
                txtWriteValue.Focus();
                return;
            }

            if (MessageBox.Show(this, string.Format("确定把「{0}」({1}) 写入 {2}？\r\n写入值：{3}",
                    name, typeText, target.Text, input),
                "写入确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
            {
                return;
            }

            string error;
            bool success = TryWriteValue(row, target, dataType, input, out error);

            if (success)
            {
                WriteOperateLog("下发", string.Format("写入点位 {0}（{1}）= {2}", name, target.Text, input), 0, true);
                LogHelper.Info(string.Format("写入点位 {0} {1} = {2}", name, target.Text, input), LogCategory);
                SetStatus(string.Format("已写入 {0} = {1}", name, input), true);

                // 写完立刻回读一次，确认真的落到了 PLC
                if (S7PlcHelper.IsConnected()) PollOnce(false);
            }
            else
            {
                WriteOperateLog("下发", string.Format("写入点位 {0}（{1}）失败：{2}", name, target.Text, error), 0, false);
                LogHelper.Warn(string.Format("写入点位 {0} {1} 失败：{2}", name, target.Text, error), LogCategory);
                SetStatus("写入失败：" + error, false);
                Error("写入失败：" + error);
            }
        }

        /// <summary>按类型写值：界面输入的文本 → 原始值（含反算系数）</summary>
        private static bool TryWriteValue(DataGridViewRow row, PlcTarget target, PlcDataType dataType, string input,
            out string error)
        {
            error = string.Empty;

            PlcPoint point = row.Tag as PlcPoint;
            double scale = point == null || point.ScaleFactor == 0 ? 1 : point.ScaleFactor;
            double offset = point == null ? 0 : point.OffsetValue;

            try
            {
                switch (dataType)
                {
                    case PlcDataType.Bool:
                    {
                        bool value;
                        if (!TryParseBool(input, out value))
                        {
                            error = "开关量请填 1/0 或 true/false";
                            return false;
                        }
                        if (!S7PlcHelper.WriteDbBit(target.Db, target.ByteOffset, (byte)target.BitOffset, value))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.Byte:
                    {
                        byte value;
                        if (!byte.TryParse(ToRawText(input, scale, offset, false), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out value))
                        {
                            error = "不是合法字节（0~255）";
                            return false;
                        }
                        if (!S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, new[] { value }))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.Word:
                    {
                        ushort value;
                        if (!ushort.TryParse(ToRawText(input, scale, offset, false), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out value))
                        {
                            error = "不是合法的 0~65535 整数";
                            return false;
                        }
                        if (!S7PlcHelper.WriteDbInt16(target.Db, target.ByteOffset, unchecked((short)value)))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.Int16:
                    {
                        short value;
                        if (!short.TryParse(ToRawText(input, scale, offset, false), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out value))
                        {
                            error = "不是合法整数（-32768~32767）";
                            return false;
                        }
                        if (!S7PlcHelper.WriteDbInt16(target.Db, target.ByteOffset, value))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.Int32:
                    case PlcDataType.DWord:
                    {
                        double raw = ToRawDouble(input, scale, offset, out error);
                        if (double.IsNaN(raw)) return false;

                        long value = (long)Math.Round(raw);
                        byte[] bytes = BitConverter.GetBytes(value);
                        if (dataType == PlcDataType.DWord) bytes = BitConverter.GetBytes((uint)raw);
                        else bytes = BitConverter.GetBytes((int)value);

                        Array.Reverse(bytes);
                        if (!S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, bytes))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.Float:
                    {
                        double raw = ToRawDouble(input, scale, offset, out error);
                        if (double.IsNaN(raw)) return false;

                        if (!S7PlcHelper.WriteDbReal(target.Db, target.ByteOffset, (float)raw))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.Double:
                    {
                        double raw = ToRawDouble(input, scale, offset, out error);
                        if (double.IsNaN(raw)) return false;

                        byte[] bytes = BitConverter.GetBytes(raw);
                        Array.Reverse(bytes);
                        if (!S7PlcHelper.WriteDbBytes(target.Db, target.ByteOffset, bytes))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
                        return true;
                    }
                    case PlcDataType.String:
                    {
                        if (!S7PlcHelper.WriteDbString(target.Db, target.ByteOffset, input))
                        {
                            error = "PLC 写入返回失败";
                            return false;
                        }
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

        /// <summary>界面值 → 原始值的文本形式（整数类型用）</summary>
        private static string ToRawText(string input, double scale, double offset, bool allowDecimal)
        {
            double raw;
            string error;
            if (!TryToRawDouble(input, scale, offset, out raw, out error)) return input;

            if (allowDecimal) return raw.ToString("0.###", CultureInfo.InvariantCulture);
            return Math.Round(raw).ToString("0", CultureInfo.InvariantCulture);
        }

        private static double ToRawDouble(string input, double scale, double offset, out string error)
        {
            double raw;
            if (!TryToRawDouble(input, scale, offset, out raw, out error))
            {
                return double.NaN;
            }
            return raw;
        }

        private static bool TryToRawDouble(string input, double scale, double offset, out double raw, out string error)
        {
            raw = 0;
            error = string.Empty;

            double engineering;
            if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out engineering))
            {
                // 兼容中文区域下的逗号小数点写法
                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out engineering))
                {
                    error = "不是合法数值";
                    return false;
                }
            }

            raw = (engineering - offset) / (scale == 0 ? 1 : scale);
            return true;
        }

        private static bool TryParseBool(string text, out bool value)
        {
            value = false;
            string t = (text ?? string.Empty).Trim();
            if (t == "1") { value = true; return true; }
            if (t == "0") { value = false; return true; }
            return bool.TryParse(t, out value);
        }

        #endregion

        #region 生成预设

        /// <summary>按默认 DB 布局生成一份点位表（DB100 控制 / DB101 状态 / DB102 工艺参数）</summary>
        private void BtnPreset_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            int dbRead = _settings == null ? 101 : _settings.DbReadStatus;
            int dbWrite = _settings == null ? 100 : _settings.DbWriteControl;
            int dbParam = _settings == null ? 102 : _settings.DbProcessParam;

            int dbPart = _settings == null ? 103 : _settings.DbPartLife;

            List<PlcPoint> preset = BuildPreset(dbRead, dbWrite, dbParam, dbPart);

            if (gridPoints.Rows.Count > 0)
            {
                DialogResult result = MessageBox.Show(this,
                    string.Format("当前已有 {0} 个点位。\r\n\r\n是：把预设追加到现有配置后面\r\n否：先用预设覆盖（保存后生效）\r\n取消：什么都不做",
                        gridPoints.Rows.Count),
                    "生成预设", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Cancel) return;

                if (result == DialogResult.No)
                {
                    _binding = true;
                    try
                    {
                        gridPoints.Rows.Clear();
                    }
                    finally
                    {
                        _binding = false;
                    }
                }
            }

            _binding = true;
            try
            {
                foreach (PlcPoint point in preset)
                {
                    int index = gridPoints.Rows.Add(
                        point.Enable, point.PointName, point.Address, DataTypeName(point),
                        point.Unit, AccessText((PointAccess)point.ReadWrite), string.Empty, string.Empty, point.Remark);

                    gridPoints.Rows[index].Tag = point;
                }
            }
            finally
            {
                _binding = false;
            }

            _dirty = true;
            _configDirty = true;
            UpdateHint();

            SetStatus(string.Format("已生成 {0} 个预设点位（读状态 DB{1} / 写控制 DB{2} / 工艺参数 DB{3} / 部件寿命 DB{4}），核对地址后点“保存配置”。",
                preset.Count, dbRead, dbWrite, dbParam, dbPart), true);

            WriteOperateLog("新增", string.Format("生成预设点位 {0} 个", preset.Count), 0, true);
        }

        /// <summary>
        /// 预设点位定义：与 05_plc_points.sql、AlarmMap.json 同一套布局
        /// （状态位 + 实测值 + 产量 + 部件寿命 + 写控制 + 工艺参数），现场如不一致直接在表里改。
        /// </summary>
        private static List<PlcPoint> BuildPreset(int dbRead, int dbWrite, int dbParam, int dbPart)
        {
            List<PlcPoint> list = new List<PlcPoint>();
            string now = DateTime.Now.ToString(TimeFormat);

            Action<string, string, PlcDataType, PointAccess, string, string, string> add =
                (name, address, type, access, unit, group, remark) =>
                {
                    PlcPoint point = new PlcPoint
                    {
                        PointName = name,
                        PointCode = "P" + (list.Count + 1).ToString("000"),
                        AreaType = (int)PlcArea.Db,
                        Address = address,
                        DataType = (int)type,
                        ReadWrite = (int)access,
                        Unit = unit,
                        GroupName = group,
                        ScaleFactor = 1,
                        OffsetValue = 0,
                        Enable = true,
                        Remark = remark,
                        CreateTime = now
                    };

                    PlcTarget target;
                    if (TryParseAddress(address, out target))
                    {
                        point.DbNo = target.Db;
                        point.ByteOffset = target.ByteOffset;
                        point.BitOffset = target.BitOffset;
                    }

                    list.Add(point);
                };

            // ① 状态位（读状态 DB，byte0~1）：与 AlarmMap.json 的 14 条报警逐位对齐，
            //    改这里之前先改 AlarmMap.json，否则报警页会读到错位
            add("急停按钮按下", string.Format("DB{0}.DBX0.0", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM001 紧急停机");
            add("安全门/光栅", string.Format("DB{0}.DBX0.1", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM002 紧急停机");
            add("焊接电源过流", string.Format("DB{0}.DBX0.2", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM003 故障");
            add("冷却水流量低", string.Format("DB{0}.DBX0.3", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM004 警告");
            add("保护气压力低", string.Format("DB{0}.DBX0.4", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM005 警告");
            add("送丝异常", string.Format("DB{0}.DBX0.5", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM006 故障");
            add("焊枪碰撞", string.Format("DB{0}.DBX0.6", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM007 警告");
            add("焊丝用完", string.Format("DB{0}.DBX0.7", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM008 警告");
            add("机台气压不足", string.Format("DB{0}.DBX1.0", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM009 警告");
            add("伺服滑台未就绪", string.Format("DB{0}.DBX1.1", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM010 警告");
            add("节拍超时", string.Format("DB{0}.DBX1.2", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM011 警告");
            add("焊机通讯断线", string.Format("DB{0}.DBX1.3", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "ALM012 故障");
            add("设备运行中", string.Format("DB{0}.DBX1.4", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "时间明细/OEE 的运行判据");
            add("设备待机", string.Format("DB{0}.DBX1.5", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "上电但未焊接");
            add("故障停机", string.Format("DB{0}.DBX1.6", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "任一三级以上报警置位");
            add("参数下发完成", string.Format("DB{0}.DBX1.7", dbRead), PlcDataType.Bool, PointAccess.Read, "", "状态位", "PLC 校验完参数后回 1");

            // ② 实测值与产量（读状态 DB，byte2 起）：注意 byte2 是 Int16 电流、byte4 是 Real 水温，
            //    与 AlarmMap 里 ALM101 / ALM102 用的是同一地址，不要挪动
            add("实测电流", string.Format("DB{0}.DBW2", dbRead), PlcDataType.Int16, PointAccess.Read, "A", "实测值", "ALM101 按 420 判上限");
            add("冷却水温", string.Format("DB{0}.DBD4", dbRead), PlcDataType.Float, PointAccess.Read, "℃", "实测值", "ALM102 按 60℃ 判上限");
            add("实测电压", string.Format("DB{0}.DBD8", dbRead), PlcDataType.Float, PointAccess.Read, "V", "实测值", "");
            add("送丝速度", string.Format("DB{0}.DBD12", dbRead), PlcDataType.Float, PointAccess.Read, "m/min", "实测值", "");
            add("焊接速度", string.Format("DB{0}.DBD16", dbRead), PlcDataType.Float, PointAccess.Read, "mm/min", "实测值", "机器人行走速度");
            add("保护气流量", string.Format("DB{0}.DBD20", dbRead), PlcDataType.Float, PointAccess.Read, "L/min", "实测值", "");
            add("热输入", string.Format("DB{0}.DBD24", dbRead), PlcDataType.Float, PointAccess.Read, "kJ/mm", "实测值", "PLC 按 Q=60·K·U·I/v 算好下发");

            // ③ 产量计数（读状态 DB，byte28 起，DInt）
            add("当班合格数", string.Format("DB{0}.DBD28", dbRead), PlcDataType.Int32, PointAccess.Read, "件", "产量计数", "班次开始清零");
            add("当班不良数", string.Format("DB{0}.DBD32", dbRead), PlcDataType.Int32, PointAccess.Read, "件", "产量计数", "");
            add("累计打弧次数", string.Format("DB{0}.DBD36", dbRead), PlcDataType.Int32, PointAccess.Read, "次", "产量计数", "用于部件寿命与 OEE 折算");
            add("当前程序号", string.Format("DB{0}.DBW40", dbRead), PlcDataType.Int16, PointAccess.Read, "", "产量计数", "PLC 当前选中的焊接程序号");
            add("当前报警代码", string.Format("DB{0}.DBW42", dbRead), PlcDataType.Int16, PointAccess.Read, "", "产量计数", "0 表示无报警");
            add("报警字", string.Format("DB{0}.DBW44", dbRead), PlcDataType.Word, PointAccess.Read, "", "产量计数", "与 AlarmMap 的位映射互为校验");

            // ④ 部件寿命计数（部件寿命 DB）：与「部件管理」生成的 12 个模块地址一一对应
            add("焊枪总成", string.Format("DB{0}.DBW0", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "按打弧次数计");
            add("导电嘴", string.Format("DB{0}.DBW2", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("保护嘴（喷嘴）", string.Format("DB{0}.DBW4", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("送丝轮", string.Format("DB{0}.DBW6", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("送丝软管", string.Format("DB{0}.DBW8", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("送丝电机", string.Format("DB{0}.DBW10", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("保护气流量计", string.Format("DB{0}.DBW12", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("气路电磁阀", string.Format("DB{0}.DBW14", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("冷却水箱", string.Format("DB{0}.DBW16", dbPart), PlcDataType.Int16, PointAccess.Read, "小时", "部件寿命", "按运行小时数计");
            add("水流开关", string.Format("DB{0}.DBW18", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("接地电缆", string.Format("DB{0}.DBW20", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");
            add("二次焊接电缆", string.Format("DB{0}.DBW22", dbPart), PlcDataType.Int16, PointAccess.Read, "次", "部件寿命", "");

            // ⑤ 写控制（写控制 DB，上位机 → PLC）
            add("启动焊接", string.Format("DB{0}.DBX0.0", dbWrite), PlcDataType.Bool, PointAccess.Write, "", "写控制", "脉冲 200ms");
            add("停止焊接", string.Format("DB{0}.DBX0.1", dbWrite), PlcDataType.Bool, PointAccess.Write, "", "写控制", "脉冲 200ms");
            add("急停复位", string.Format("DB{0}.DBX0.2", dbWrite), PlcDataType.Bool, PointAccess.Write, "", "写控制", "");
            add("参数下发请求", string.Format("DB{0}.DBX0.3", dbWrite), PlcDataType.Bool, PointAccess.Write, "", "写控制", "置 1 让 PLC 重新读取工艺参数");
            add("清报警", string.Format("DB{0}.DBX0.4", dbWrite), PlcDataType.Bool, PointAccess.Write, "", "写控制", "");
            add("目标程序号", string.Format("DB{0}.DBW2", dbWrite), PlcDataType.Int16, PointAccess.Write, "", "写控制", "切换焊接程序");
            add("设定电流", string.Format("DB{0}.DBD4", dbWrite), PlcDataType.Float, PointAccess.Write, "A", "写控制", "");
            add("设定电压", string.Format("DB{0}.DBD8", dbWrite), PlcDataType.Float, PointAccess.Write, "V", "写控制", "");
            add("设定送丝速度", string.Format("DB{0}.DBD12", dbWrite), PlcDataType.Float, PointAccess.Write, "m/min", "写控制", "");
            add("设定焊接速度", string.Format("DB{0}.DBD16", dbWrite), PlcDataType.Float, PointAccess.Write, "mm/min", "写控制", "");
            add("设定气流量", string.Format("DB{0}.DBD20", dbWrite), PlcDataType.Float, PointAccess.Write, "L/min", "写控制", "");
            add("设定节拍", string.Format("DB{0}.DBD24", dbWrite), PlcDataType.Float, PointAccess.Write, "s", "写控制", "");

            // ⑥ 工艺参数（工艺参数 DB，配方下发写这里）
            add("配方号", string.Format("DB{0}.DBW0", dbParam), PlcDataType.Int16, PointAccess.ReadWrite, "", "工艺参数", "与 tb_recipe.id 对应");
            add("配方版本", string.Format("DB{0}.DBW2", dbParam), PlcDataType.Int16, PointAccess.ReadWrite, "", "工艺参数", "");
            add("工艺电流", string.Format("DB{0}.DBD4", dbParam), PlcDataType.Float, PointAccess.ReadWrite, "A", "工艺参数", "");
            add("工艺电压", string.Format("DB{0}.DBD8", dbParam), PlcDataType.Float, PointAccess.ReadWrite, "V", "工艺参数", "");
            add("工艺送丝速度", string.Format("DB{0}.DBD12", dbParam), PlcDataType.Float, PointAccess.ReadWrite, "m/min", "工艺参数", "");
            add("工艺焊接速度", string.Format("DB{0}.DBD16", dbParam), PlcDataType.Float, PointAccess.ReadWrite, "mm/min", "工艺参数", "");
            add("工艺气流量", string.Format("DB{0}.DBD20", dbParam), PlcDataType.Float, PointAccess.ReadWrite, "L/min", "工艺参数", "");

            return list;
        }

        #endregion

        #region 趋势曲线

        /// <summary>表格选中变化：更新曲线标题、写入区，并重画</summary>
        private void GridPoints_SelectionChanged(object sender, EventArgs e)
        {
            if (_updatingPanel) return;   // 两个事件会重复进来，做个互斥

            try
            {
                _updatingPanel = true;
                UpdateWritePanel();
                chartCanvas.Invalidate();
            }
            catch (Exception ex)
            {
                LogHelper.Warn(LogCategory, "更新曲线标题失败：" + ex.Message);
            }
            finally
            {
                _updatingPanel = false;
            }
        }

        private void UpdateWritePanel()
        {
            DataGridViewRow row = gridPoints.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                lblWritePoint.Text = "写入对象：（未选择点位）";
                btnWrite.Enabled = false;
                return;
            }

            string name = CellText(row.Cells[1]);
            string address = CellText(row.Cells[2]);
            string typeText = CellText(row.Cells[3]);
            PointAccess access = ParseAccess(CellText(row.Cells[5]));

            btnWrite.Enabled = access != PointAccess.Read && S7PlcHelper.IsConnected();

            lblWritePoint.Text = string.Format("写入对象：{0}   {1}   {2}   {3}", name, address, typeText,
                access == PointAccess.Read ? "（只读，不可写）" : "（可写）");

            string unit = CellText(row.Cells[4]);
            string place = string.IsNullOrEmpty(address) ? "地址未填" : address;
            if (!string.IsNullOrEmpty(unit)) place = place + " " + unit;

            lblChartTitle.Text = string.Format("趋势：{0}（{1}）最近 {2} 点",
                string.IsNullOrEmpty(name) ? "未命名" : name, place, MaxSamples);
        }

        /// <summary>画曲线：坐标轴 + 网格 + 折线 + 首末时间</summary>
        private void ChartCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = chartCanvas.ClientRectangle;
            if (bounds.Width < Px(80) || bounds.Height < Px(60)) return;

            g.Clear(Color.White);

            DataGridViewRow row = gridPoints.CurrentRow;
            string key = row == null || row.IsNewRow ? string.Empty : CellText(row.Cells[1]);

            List<Sample> samples = null;
            if (!string.IsNullOrEmpty(key)) _history.TryGetValue(key, out samples);

            int left = Px(56);
            int right = Px(12);
            int top = Px(10);
            int bottom = Px(20);

            Rectangle plot = new Rectangle(left, top, bounds.Width - left - right, bounds.Height - top - bottom);

            // 边框 + 网格
            using (Pen border = new Pen(Color.FromArgb(214, 218, 224)))
            using (Pen grid = new Pen(Color.FromArgb(236, 238, 241)))
            {
                g.DrawRectangle(border, plot);

                for (int i = 1; i < 4; i++)
                {
                    int y = plot.Top + plot.Height * i / 4;
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                }
            }

            if (samples == null || samples.Count == 0)
            {
                TextRenderer.DrawText(g, string.IsNullOrEmpty(key) ? "选择上方点位查看趋势" : "暂无数据，等待采集…",
                    _emptyFont ?? this.Font, plot, Color.FromArgb(160, 164, 170),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            double min = samples[0].Value;
            double max = samples[0].Value;
            foreach (Sample sample in samples)
            {
                if (sample.Value < min) min = sample.Value;
                if (sample.Value > max) max = sample.Value;
            }

            if (Math.Abs(max - min) < 0.0001)
            {
                double span = Math.Abs(max) < 1 ? 1 : Math.Abs(max) * 0.1;
                min -= span;
                max += span;
            }
            else
            {
                double span = (max - min) * 0.1;
                min -= span;
                max += span;
            }

            // Y 轴刻度（4 段）
            for (int i = 0; i <= 4; i++)
            {
                double value = max - (max - min) * i / 4.0;
                int y = plot.Top + plot.Height * i / 4;
                string text = value.ToString(Math.Abs(max - min) < 5 ? "0.###" : "0.##", CultureInfo.CurrentCulture);
                TextRenderer.DrawText(g, text, _axisFont ?? this.Font,
                    new Rectangle(0, y - Px(9), left - Px(6), Px(18)), Color.FromArgb(130, 134, 140),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            // 折线
            using (Pen line = new Pen(Color.FromArgb(51, 112, 255), Px(2) * 0.9f))
            using (Brush dot = new SolidBrush(Color.FromArgb(51, 112, 255)))
            {
                PointF[] points = new PointF[samples.Count];
                for (int i = 0; i < samples.Count; i++)
                {
                    float x = samples.Count == 1
                        ? plot.Left + plot.Width / 2f
                        : plot.Left + plot.Width * i / (float)(samples.Count - 1);
                    float ratio = (float)((samples[i].Value - min) / (max - min));
                    float y = plot.Bottom - plot.Height * ratio;
                    points[i] = new PointF(x, y);
                }

                if (points.Length > 1) g.DrawLines(line, points);

                Sample last = samples[samples.Count - 1];
                PointF lastPoint = points[points.Length - 1];
                g.FillEllipse(dot, lastPoint.X - Px(3), lastPoint.Y - Px(3), Px(6), Px(6));

                // 当前值 + 时间标签
                string current = string.Format("{0}   最新 {1}   样本 {2}",
                    key, string.IsNullOrEmpty(last.Text) ? last.Value.ToString("0.###") : last.Text, samples.Count);
                TextRenderer.DrawText(g, current, _valueFont ?? this.Font,
                    new Rectangle(plot.Left + Px(6), plot.Top - Px(1), plot.Width - Px(12), Px(18)),
                    Color.FromArgb(51, 112, 255), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            // X 轴时间（首 / 中 / 末）
            string first = samples[0].Time.ToString("HH:mm:ss");
            string middle = samples[samples.Count / 2].Time.ToString("HH:mm:ss");
            string lastTime = samples[samples.Count - 1].Time.ToString("HH:mm:ss");

            TextRenderer.DrawText(g, first, _axisFont ?? this.Font,
                new Rectangle(plot.Left, plot.Bottom + Px(2), Px(70), Px(16)),
                Color.FromArgb(150, 154, 160), TextFormatFlags.Left);
            TextRenderer.DrawText(g, middle, _axisFont ?? this.Font,
                new Rectangle(plot.Left + plot.Width / 2 - Px(35), plot.Bottom + Px(2), Px(70), Px(16)),
                Color.FromArgb(150, 154, 160), TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(g, lastTime, _axisFont ?? this.Font,
                new Rectangle(plot.Right - Px(70), plot.Bottom + Px(2), Px(70), Px(16)),
                Color.FromArgb(150, 154, 160), TextFormatFlags.Right);
        }

        #endregion

        #region 表格事件

        private void GridPoints_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // 复选框/下拉框改动立刻提交，避免“改了没保存”的错觉
            if (gridPoints.IsCurrentCellDirty && gridPoints.CurrentCell is DataGridViewCheckBoxCell)
            {
                gridPoints.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
            else if (gridPoints.IsCurrentCellDirty && gridPoints.CurrentCell is DataGridViewComboBoxCell)
            {
                gridPoints.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void GridPoints_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_binding || e.RowIndex < 0) return;

            _dirty = true;
            _configDirty = true;
            UpdateHint();

            // 名称改了，曲线标题也要跟着变
            if (e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 3 || e.ColumnIndex == 4)
            {
                UpdateWritePanel();
            }
        }

        private void GridPoints_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // 下拉列收到非法文本时不让它弹系统错误框，交给保存时的校验
            e.ThrowException = false;
        }

        #endregion

        #region 辅助

        /// <summary>解析 DB 地址</summary>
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

        private static string BuildAddress(PlcPoint point)
        {
            if (point == null) return string.Empty;

            PlcDataType type;
            try
            {
                type = (PlcDataType)point.DataType;
            }
            catch
            {
                type = PlcDataType.Int16;
            }

            switch (type)
            {
                case PlcDataType.Bool:
                    return string.Format("DB{0}.DBX{1}.{2}", point.DbNo, point.ByteOffset, point.BitOffset);
                case PlcDataType.Byte:
                    return string.Format("DB{0}.DBB{1}", point.DbNo, point.ByteOffset);
                case PlcDataType.Int16:
                case PlcDataType.Word:
                    return string.Format("DB{0}.DBW{1}", point.DbNo, point.ByteOffset);
                default:
                    return string.Format("DB{0}.DBD{1}", point.DbNo, point.ByteOffset);
            }
        }

        private static bool TryParseDataType(string text, out PlcDataType dataType)
        {
            dataType = PlcDataType.Int16;
            if (string.IsNullOrEmpty(text)) return false;

            return Enum.TryParse(text.Trim(), true, out dataType) && Enum.IsDefined(typeof(PlcDataType), dataType);
        }

        /// <summary>类型下拉的显示文本（枚举名）</summary>
        private static string DataTypeName(PlcPoint point)
        {
            try
            {
                return ((PlcDataType)point.DataType).ToString();
            }
            catch
            {
                return PlcDataType.Int16.ToString();
            }
        }

        /// <summary>地址宽度与类型是否匹配，防止把 Real 配成 DBW 这类低级错误</summary>
        private static bool TypeMatchesKind(PlcDataType dataType, string kind)
        {
            switch (dataType)
            {
                case PlcDataType.Bool:
                    return kind == "DBX";
                case PlcDataType.Byte:
                    return kind == "DBB";
                case PlcDataType.Int16:
                case PlcDataType.Word:
                    return kind == "DBW";
                default:
                    return kind == "DBD";
            }
        }

        private static string KindHint(string kind)
        {
            switch (kind)
            {
                case "DBX": return "DBX 只能配 Bool";
                case "DBB": return "DBB 只能配 Byte";
                case "DBW": return "DBW 只能配 Int16 / Word";
                default: return "DBD 只能配 Int32 / DWord / Float / Double / String";
            }
        }

        private static string AccessText(PointAccess access)
        {
            if (access == PointAccess.Write) return "只写";
            if (access == PointAccess.ReadWrite) return "读写";
            return "只读";
        }

        private static PointAccess ParseAccess(string text)
        {
            string t = (text ?? string.Empty).Trim();
            if (t == "只写") return PointAccess.Write;
            if (t == "读写") return PointAccess.ReadWrite;
            return PointAccess.Read;
        }

        /// <summary>数据库可用性</summary>
        private bool EnsureDb()
        {
            if (FreeSQLHelper.IsInitialized) return true;

            SetStatus("数据库未就绪：请检查设置页“数据库”配置后重启程序", false);
            return false;
        }

        /// <summary>
        /// 补齐点位表：只在 tb_plc_point 不存在时新建，已有表不动
        /// （SyncStructure 会重建结构有差异的表，SQLite 重建要先删旧表，容易被视图依赖卡住）
        /// </summary>
        private void EnsureTables()
        {
            if (_tablesReady || !FreeSQLHelper.IsInitialized) return;
            _tablesReady = true;

            try
            {
                FreeSQLHelper.EnsureTable<PlcPoint>();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("点位表结构自检失败（若表已存在可忽略）：" + ex.Message, LogCategory);
            }
        }

        /// <summary>刷 PLC 连接提示与写入按钮可用性</summary>
        private void UpdatePlcState()
        {
            bool connected = S7PlcHelper.IsConnected();

            lblPlcState.Text = connected ? "PLC：已连接" : "PLC：未连接";
            lblPlcState.ForeColor = connected ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);

            DataGridViewRow row = gridPoints.CurrentRow;
            bool writable = row != null && !row.IsNewRow && ParseAccess(CellText(row.Cells[5])) != PointAccess.Read;
            btnWrite.Enabled = connected && writable;
        }

        private void UpdateHint()
        {
            int total = gridPoints.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);
            int enabled = gridPoints.Rows.Cast<DataGridViewRow>()
                .Count(r => !r.IsNewRow && r.Cells[0].Value != null && Convert.ToBoolean(r.Cells[0].Value));

            lblHint.Text = string.Format("{0} 个点 / {1} 个启用{2}", total, enabled, _dirty ? " · 有未保存修改" : string.Empty);
            lblHint.ForeColor = _dirty ? Color.FromArgb(192, 0, 0) : Color.FromArgb(144, 147, 153);
        }

        private bool ConfirmDiscard(string message)
        {
            return MessageBox.Show(this, message, "未保存提醒", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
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

        /// <summary>写操作日志（tb_operate_log），失败只记本地日志</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return;

                FreeSQLHelper.Insert(new OperateLog
                {
                    UserName = Environment.UserName,
                    Module = ModuleName,
                    Action = action,
                    Content = Truncate(content, 500),
                    TargetId = targetId,
                    Result = result,
                    IpAddress = _settings == null ? null : _settings.PlcIp,
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                });
            }
            catch (Exception ex)
            {
                LogHelper.Warn("写操作日志失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>跨线程回 UI（页面可能已被销毁，这里全部兜住）</summary>
        private void SafeInvoke(Action action)
        {
            try
            {
                if (IsDisposed || !IsHandleCreated) return;

                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("刷新采集结果失败：" + ex.Message, LogCategory);
            }
        }

        private void SetStatus(string text, bool ok)
        {
            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        private static string CellText(DataGridViewCell cell)
        {
            if (cell == null || cell.Value == null) return string.Empty;
            return cell.Value.ToString().Trim();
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
        /// 界面缩放系数：9pt 微软雅黑在 96dpi 下 Font.Height 约 16px。
        /// 用实测字体高度反推，比 DeviceDpi 稳（有些机器只放大字体、DeviceDpi 仍是 96）。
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

        private void Error(string message)
        {
            MessageBox.Show(this, message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion
    }
}
