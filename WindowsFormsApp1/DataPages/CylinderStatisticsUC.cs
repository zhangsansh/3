using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.DataPages
{
    /// <summary>
    /// 气缸统计（数据统计页的“气缸统计”按钮）：
    /// 按机台统计气缸的动作次数、故障次数与保养周期，按小时显示，白班 / 夜班分色对比。
    ///
    /// 页面构成（全部控件在 CylinderStatisticsUC.Designer.cs 里声明）：
    ///   1）筛选条：统计日期 / 机台 / 气缸 / 班次 + 查询、刷新、保养设置、生成演示数据、导出 CSVSV；
    ///   2）KPI 卡片：当日动作次数、当日故障次数 / 停机分钟、白班动作、夜班动作、待保养气缸 / 参统计气缸；
    ///   3）图表区：每小时动作次数（柱状图）、每小时故障次数 / 停机时长（双轴折线图）、白夜班占比（环形饼图）；
    ///   4）明细区：每支气缸一行的当日汇总 + 保养周期健康度；
    ///   5）状态条：统计口径与数据来源提示。
    ///
    /// 数据来源（优先级从高到低）：
    ///   1）tb_cylinder_record：机台按小时落库的气缸记录（device_code / cylinder_code / record_time /
    ///      action_count / fault_count / down_minutes），表存在且有当天数据就用它；
    ///   2）预设演示数据：没有落库数据时，按「机台 + 气缸 + 日期」做稳定种子生成 24 小时数据，
    ///      同一天反复进入页面结果一致，便于演示与联调；点「生成演示数据」可强制重建当天预设。
    ///
    /// 保养口径：
    ///   保养周期按“动作次数”计（界面以万次显示），自「最近保养日期」起把每天的动作次数累加，
    ///   剩余 = 周期 - 累计；剩余 ≤0 为「待保养」，健康度 ≤15% 为「临近保养」。
    ///   保养周期 / 保养日期 / 备注存在 tb_cylinder_maint（首次进入自动建表，失败只记日志不影响页面）。
    ///
    /// 班次口径：白班 08:00-19:59，夜班 20:00-07:59（统计日期按自然日切分）。
    ///   班次筛选只改变 KPI / 明细的汇总口径，图表始终保留 24 小时对比，非当前班次的柱子画成灰色。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进入要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class CylinderStatisticsUC : SubPageBase
    {
        #region 常量

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\Cylinder）</summary>
        private const string LogCategory = "Cylinder";

        /// <summary>一天 24 个小时</summary>
        private const int HoursPerDay = 24;

        /// <summary>白班起始小时（含）：08:00</summary>
        private const int DayShiftStartHour = 8;

        /// <summary>白班结束小时（含）：19:59</summary>
        private const int DayShiftEndHour = 19;

        /// <summary>累计动作次数最多回溯多少天（防止保养日期填得很早时循环过大）</summary>
        private const int MaxTraceBackDays = 120;

        /// <summary>气缸保养设置表</summary>
        private const string MaintainTableName = "tb_cylinder_maint";

        /// <summary>气缸按小时记录表（存在则优先用真实数据）</summary>
        private const string RecordTableName = "tb_cylinder_record";

        /// <summary>班次筛选：全部</summary>
        private const int ShiftAll = 0;

        /// <summary>班次筛选：白班</summary>
        private const int ShiftDay = 1;

        /// <summary>班次筛选：夜班</summary>
        private const int ShiftNight = 2;

        /// <summary>时间格式，与各表字符串时间列一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        // 图表边距（绘图和鼠标悬停共用，保证取到同一个小格）
        private const int ChartLeft = 46;
        private const int ChartRight = 12;
        private const int ChartTop = 26;
        private const int ChartBottom = 22;

        // 图表配色
        private static readonly Color DayColor = Color.FromArgb(51, 112, 255);      // 白班：蓝
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);    // 夜班：紫
        private static readonly Color DimColor = Color.FromArgb(226, 229, 235);     // 被筛掉的班次：浅灰
        private static readonly Color FaultColor = Color.FromArgb(227, 77, 89);     // 故障次数：红
        private static readonly Color DownColor = Color.FromArgb(245, 158, 11);     // 停机分钟：橙
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);
        private static readonly Color StateOk = Color.FromArgb(22, 128, 61);
        private static readonly Color StateWarn = Color.FromArgb(200, 120, 0);
        private static readonly Color StateBad = Color.FromArgb(200, 40, 40);

        #endregion

        #region 内部类型

        /// <summary>机台下拉项：显示名称，值带机台编码</summary>
        private sealed class DeviceItem
        {
            public DeviceItem(string code, string name)
            {
                Code = code;
                Name = name;
            }

            public string Code { get; private set; }
            public string Name { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>气缸下拉项：Cylinder 为 null 表示“全部气缸”</summary>
        private sealed class CylinderItem
        {
            public CylinderItem(CylinderInfo cylinder)
            {
                Cylinder = cylinder;
            }

            public CylinderInfo Cylinder { get; private set; }

            public override string ToString()
            {
                return Cylinder == null ? "全部气缸" : Cylinder.Name;
            }
        }

        /// <summary>气缸台账（机台内的气缸定义，预设生成与保养基线都挂在它上面）</summary>
        private sealed class CylinderInfo
        {
            public string Code;
            public string Name;
            public string Station;

            /// <summary>预设生成用的基准动作次数 / 小时</summary>
            public int BaseHourlyActions;

            /// <summary>保养周期（动作次数）</summary>
            public int CycleActions;

            /// <summary>最近保养日期</summary>
            public DateTime LastMaintDate;

            /// <summary>保养备注</summary>
            public string Remark;
        }

        /// <summary>一个小时的统计点</summary>
        private sealed class HourPoint
        {
            public int Hour;
            public bool IsDayShift;
            public int Actions;
            public int Faults;
            public int DownMinutes;
        }

        /// <summary>一支气缸当日的汇总（明细表一行）</summary>
        private sealed class CylinderSummary
        {
            public CylinderInfo Cylinder;
            public int Actions;
            public int Faults;
            public int DownMinutes;
            public int DayActions;
            public int NightActions;

            /// <summary>自最近保养以来累计动作次数</summary>
            public long SinceMaintActions;

            /// <summary>距离下次保养还差多少动作次数（可为负）</summary>
            public long RemainingActions;

            /// <summary>保养健康度 0~100</summary>
            public double HealthPercent;

            /// <summary>状态文字：正常 / 临近保养 / 待保养</summary>
            public string State;
        }

        /// <summary>保养设置（持久化到 tb_cylinder_maint）</summary>
        private sealed class MaintSetting
        {
            public int CycleActions;
            public DateTime LastMaintDate;
            public string Remark;
        }

        #endregion

        #region 字段

        /// <summary>机台列表（优先 tb_device，库不可用时用演示机台）</summary>
        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>当前机台的气缸台账</summary>
        private readonly List<CylinderInfo> _cylinders = new List<CylinderInfo>();

        /// <summary>每小时统计数据缓存：key = 机台|气缸|yyyyMMdd</summary>
        private readonly Dictionary<string, HourPoint[]> _pointCache = new Dictionary<string, HourPoint[]>();

        /// <summary>某天是否已确定数据来源：key = 机台|yyyyMMdd，value = true 表示来自数据库</summary>
        private readonly Dictionary<string, bool> _daySource = new Dictionary<string, bool>();

        /// <summary>保养设置缓存：key = 机台|气缸</summary>
        private readonly Dictionary<string, MaintSetting> _maint = new Dictionary<string, MaintSetting>();

        /// <summary>当日汇总（顺序与明细表一致）</summary>
        private readonly List<CylinderSummary> _summaries = new List<CylinderSummary>();

        /// <summary>图表用的 24 小时聚合数据（按当前气缸范围）</summary>
        private readonly HourPoint[] _hourly = new HourPoint[HoursPerDay];

        /// <summary>图表字体缓存（窗体销毁时释放，避免每次重绘都新建 GDI 句柄）</summary>
        private Font _axisFont;
        private Font _legendFont;
        private Font _emptyFont;
        private Font _centerFont;
        private Font _stateFont;

        /// <summary>柱状图上当前鼠标所在小时，-1 表示不在柱子上</summary>
        private int _hoverHour = -1;

        /// <summary>程序内部改下拉框时置 true，屏蔽联动查询</summary>
        private bool _suppressEvents;

        /// <summary>查询重入保护</summary>
        private bool _querying;

        /// <summary>保养设置是否已从库里读过（库晚于页面初始化时下次再试）</summary>
        private bool _maintLoaded;

        /// <summary>保养表是否已确认存在</summary>
        private bool _maintTableReady;

        /// <summary>当天数据是否来自数据库（只用于状态条提示）</summary>
        private bool _todayFromDatabase;

        #endregion

        #region 构造与生命周期

        public CylinderStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 7.5F);
            _legendFont = new Font("微软雅黑", 8F);
            _emptyFont = new Font("微软雅黑", 9F);
            _centerFont = new Font("微软雅黑", 11F, FontStyle.Bold);
            _stateFont = new Font("微软雅黑", 9F, FontStyle.Bold);

            dtpDate.Value = DateTime.Today;

            // 班次下拉：索引即枚举值（0 全部 / 1 白班 / 2 夜班），具体时间写在下方提示条
            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = ShiftAll;

            InitHourlyArray();

            // 图表是自绘的，开双缓冲减少闪烁
            EnableDoubleBuffer(canvasAction);
            EnableDoubleBuffer(canvasFault);
            EnableDoubleBuffer(canvasShift);

            canvasAction.Paint += CanvasAction_Paint;
            canvasFault.Paint += CanvasFault_Paint;
            canvasShift.Paint += CanvasShift_Paint;
            canvasAction.MouseMove += CanvasAction_MouseMove;
            canvasAction.MouseLeave += CanvasAction_MouseLeave;

            // 事件统一在这里绑定，设计器里不再双击生成同名事件，避免挂两次
            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnMaintain.Click += OnMaintainClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            dtpDate.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnDeviceChanged;
            cboCylinder.SelectedIndexChanged += OnFilterChanged;
            cboShift.SelectedIndexChanged += OnFilterChanged;
            gridDetail.CellDoubleClick += GridDetail_CellDoubleClick;

            toolTip1.SetToolTip(btnDemo, "按当前日期重建这台设备的预设演示数据（24 小时 × 每支气缸）");
            toolTip1.SetToolTip(btnMaintain, "设置保养周期 / 登记本次保养，保存到 tb_cylinder_maint");
            toolTip1.SetToolTip(btnExport, "导出当天的每小时数据和每支气缸的汇总");
            toolTip1.SetToolTip(cboShift, "白班 08:00-19:59 / 夜班 20:00-07:59；只影响 KPI 与明细的汇总口径，图表保留 24 小时对比");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表列、装机台、读保养设置（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildDetailColumns();
            LoadDevices();
            EnsureMaintenanceLoaded();
            LoadCylinders();

            LogHelper.Info("气缸统计页初始化完成：" + _devices.Count + " 台设备", PageLogCategory);
        }

        /// <summary>每次进入本页：读一次保养设置（库可能比页面晚就绪）并刷新统计</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            EnsureMaintenanceLoaded();
            QueryData();
        }

        private void OnPageDisposed(object sender, EventArgs e)
        {
            if (_axisFont != null) { _axisFont.Dispose(); _axisFont = null; }
            if (_legendFont != null) { _legendFont.Dispose(); _legendFont = null; }
            if (_emptyFont != null) { _emptyFont.Dispose(); _emptyFont = null; }
            if (_centerFont != null) { _centerFont.Dispose(); _centerFont = null; }
            if (_stateFont != null) { _stateFont.Dispose(); _stateFont = null; }
        }

        #endregion

        #region 初始化：表格列、机台、气缸、保养设置

        /// <summary>明细表列：13 列，全部 Fill 自适应，数字列右对齐便于比较</summary>
        private void BuildDetailColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddDetailColumn("colCode", "气缸编号", 90, DataGridViewContentAlignment.MiddleLeft);
            AddDetailColumn("colName", "气缸名称", 150, DataGridViewContentAlignment.MiddleLeft);
            AddDetailColumn("colStation", "安装位置", 110, DataGridViewContentAlignment.MiddleLeft);
            AddDetailColumn("colActions", "动作次数", 90, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colFaults", "故障次数", 80, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colDown", "停机(分)", 80, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colMtbf", "平均无故障(次)", 120, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colCycle", "保养周期(万次)", 120, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colUsed", "自保养累计(万次)", 130, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colRemain", "剩余(万次)", 100, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colHealth", "健康度", 80, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colLast", "最近保养", 100, DataGridViewContentAlignment.MiddleCenter);
            AddDetailColumn("colState", "状态", 90, DataGridViewContentAlignment.MiddleCenter);
        }

        private void AddDetailColumn(string name, string header, int weight, DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.DefaultCellStyle.Alignment = align;
            gridDetail.Columns.Add(column);
        }

        /// <summary>机台下拉：优先 tb_device 的启用设备，库不可用 / 没有记录时用演示机台</summary>
        private void LoadDevices()
        {
            _devices.Clear();

            if (FreeSQLHelper.IsInitialized)
            {
                try
                {
                    List<Device> list = FreeSQLHelper.GetList<Device>(d => d.Enable, d => d.Id);
                    if (list != null)
                    {
                        foreach (Device device in list)
                        {
                            string code = string.IsNullOrWhiteSpace(device.DeviceCode)
                                ? "DEV-" + device.Id
                                : device.DeviceCode.Trim();
                            string name = string.IsNullOrWhiteSpace(device.DeviceName)
                                ? code
                                : device.DeviceName.Trim();
                            _devices.Add(new DeviceItem(code, name));
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取设备台账失败，改用演示机台：" + ex.Message, LogCategory);
                }
            }

            if (_devices.Count == 0)
            {
                _devices.Add(new DeviceItem("WELD-01", "焊接机-01"));
                _devices.Add(new DeviceItem("WELD-02", "焊接机-02"));
                _devices.Add(new DeviceItem("WELD-03", "焊接机-03"));
            }

            _suppressEvents = true;
            cboDevice.Items.Clear();
            foreach (DeviceItem item in _devices)
            {
                cboDevice.Items.Add(item);
            }
            cboDevice.SelectedIndex = 0;
            _suppressEvents = false;
        }

        /// <summary>
        /// 按当前机台重建气缸台账。
        /// 气缸定义目前是内置的典型焊接机气路（上料 / 焊头 / 送丝 / 防护 / 打标），
        /// 真实项目里把这里换成读 tb_cylinder 台账即可，后续逻辑不用改。
        /// </summary>
        private void LoadCylinders()
        {
            _cylinders.Clear();

            DateTime today = DateTime.Today;
            _cylinders.Add(CreateCylinder("CYL-01", "上电极压紧气缸", "焊头工位", 520, 500000, today.AddDays(-6)));
            _cylinders.Add(CreateCylinder("CYL-02", "下电极顶升气缸", "焊头工位", 470, 450000, today.AddDays(-15)));
            _cylinders.Add(CreateCylinder("CYL-03", "工件定位气缸", "上料工位", 610, 600000, today.AddDays(-23)));
            _cylinders.Add(CreateCylinder("CYL-04", "送丝压紧气缸", "送丝机构", 380, 400000, today.AddDays(-31)));
            _cylinders.Add(CreateCylinder("CYL-05", "防护门升降气缸", "安全防护", 260, 300000, today.AddDays(-46)));
            _cylinders.Add(CreateCylinder("CYL-06", "打标顶升气缸", "打标工位", 330, 350000, today.AddDays(-58)));

            ApplyMaintenanceToCylinders();

            _suppressEvents = true;
            cboCylinder.Items.Clear();
            cboCylinder.Items.Add(new CylinderItem(null));
            foreach (CylinderInfo cylinder in _cylinders)
            {
                cboCylinder.Items.Add(new CylinderItem(cylinder));
            }
            cboCylinder.SelectedIndex = 0;
            _suppressEvents = false;
        }

        private static CylinderInfo CreateCylinder(string code, string name, string station,
            int baseHourlyActions, int cycleActions, DateTime lastMaintDate)
        {
            CylinderInfo cylinder = new CylinderInfo();
            cylinder.Code = code;
            cylinder.Name = name;
            cylinder.Station = station;
            cylinder.BaseHourlyActions = baseHourlyActions;
            cylinder.CycleActions = cycleActions;
            cylinder.LastMaintDate = lastMaintDate.Date;
            cylinder.Remark = string.Empty;
            return cylinder;
        }

        /// <summary>把保养设置（库里的）覆盖到气缸台账上；没有设置的保留内置默认值</summary>
        private void ApplyMaintenanceToCylinders()
        {
            string deviceCode = SelectedDeviceCode;
            if (string.IsNullOrEmpty(deviceCode)) return;

            foreach (CylinderInfo cylinder in _cylinders)
            {
                MaintSetting setting;
                if (!_maint.TryGetValue(MaintKey(deviceCode, cylinder.Code), out setting)) continue;

                if (setting.CycleActions > 0) cylinder.CycleActions = setting.CycleActions;
                cylinder.LastMaintDate = setting.LastMaintDate.Date;
                cylinder.Remark = setting.Remark ?? string.Empty;
            }
        }

        /// <summary>从 tb_cylinder_maint 读保养设置（只读一次，库里没有表也不会抛到界面上）</summary>
        private void EnsureMaintenanceLoaded()
        {
            if (_maintLoaded || !FreeSQLHelper.IsInitialized) return;

            _maintLoaded = true;

            try
            {
                EnsureMaintainTable();
                if (!_maintTableReady) return;

                DataTable table = FreeSQLHelper.QueryTable(
                    "SELECT device_code, cylinder_code, cycle_actions, last_maint_time, remark FROM " + MaintainTableName);

                if (table == null) return;

                foreach (DataRow row in table.Rows)
                {
                    string deviceCode = ToText(row["device_code"]);
                    string cylinderCode = ToText(row["cylinder_code"]);
                    if (deviceCode.Length == 0 || cylinderCode.Length == 0) continue;

                    MaintSetting setting = new MaintSetting();
                    setting.CycleActions = ToInt(row["cycle_actions"]);
                    setting.LastMaintDate = ParseDate(ToText(row["last_maint_time"]));
                    setting.Remark = ToText(row["remark"]);

                    _maint[MaintKey(deviceCode, cylinderCode)] = setting;
                }

                LogHelper.Info("气缸保养设置载入 " + _maint.Count + " 条", LogCategory);

                // 库可能比页面晚就绪：读到设置后再覆盖一次气缸台账
                ApplyMaintenanceToCylinders();
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取气缸保养设置失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>保养表不存在就建（只建缺失的表，已存在不动）</summary>
        private void EnsureMaintainTable()
        {
            if (_maintTableReady || !FreeSQLHelper.IsInitialized) return;

            try
            {
                FreeSQLHelper.ExecuteSql(
                    "CREATE TABLE IF NOT EXISTS " + MaintainTableName + " (" +
                    " id INTEGER PRIMARY KEY AUTOINCREMENT," +
                    " device_code TEXT NOT NULL," +
                    " cylinder_code TEXT NOT NULL," +
                    " cycle_actions INTEGER NOT NULL DEFAULT 0," +
                    " last_maint_time TEXT NOT NULL," +
                    " remark TEXT)");

                _maintTableReady = true;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("创建气缸保养表失败（保养设置将只在本次运行内生效）：" + ex.Message, LogCategory);
            }
        }

        #endregion

        #region 事件

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryData();
        }

        /// <summary>刷新：按当前条件重新统计（不动预设数据）</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            QueryData();
            lblStatus.Text = "已刷新 · " + lblStatus.Text;
        }

        /// <summary>筛选条件变化：页面可见时才重算，避免隐藏状态下白跑</summary>
        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || !Visible) return;
            QueryData();
        }

        /// <summary>切换机台：气缸台账、保养设置、图表全部跟着换</summary>
        private void OnDeviceChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;

            LoadCylinders();
            QueryData();
        }

        /// <summary>双击明细行 = 对这支气缸做保养设置</summary>
        private void GridDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            OnMaintainClick(sender, EventArgs.Empty);
        }

        #endregion

        #region 查询流程

        /// <summary>一次完整刷新：取数 → 汇总 → KPI / 表格 / 图表 / 状态条</summary>
        private void QueryData()
        {
            if (_querying || IsDisposed) return;

            _querying = true;
            try
            {
                if (cboDevice.SelectedItem == null)
                {
                    ClearView("请先在「系统设置 → 设备台账」中配置机台");
                    return;
                }

                DateTime date = dtpDate.Value.Date;
                LoadHourData(date);

                BuildSummaries(date);
                BuildHourlySeries(date);
                UpdateKpi(date);
                BindDetail();
                InvalidateCharts();
                UpdateStatus(date);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "气缸统计刷新失败", LogCategory);
                lblStatus.Text = "统计失败：" + ex.Message;
            }
            finally
            {
                _querying = false;
            }
        }

        /// <summary>确定这一天的数据来源：有 tb_cylinder_record 当天数据就用库，否则用预设</summary>
        private void LoadHourData(DateTime date)
        {
            string dayKey = SelectedDeviceCode + "|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

            bool fromDatabase;
            if (_daySource.TryGetValue(dayKey, out fromDatabase))
            {
                _todayFromDatabase = fromDatabase;
                return;
            }

            fromDatabase = TryLoadDatabaseDay(date);
            _daySource[dayKey] = fromDatabase;
            _todayFromDatabase = fromDatabase;

            if (fromDatabase)
            {
                LogHelper.Info(string.Format("气缸统计：{0} {1:yyyy-MM-dd} 使用 {2} 数据",
                    SelectedDeviceCode, date, RecordTableName), LogCategory);
            }
        }

        /// <summary>
        /// 尝试读 tb_cylinder_record 当天数据，按气缸 + 小时聚合。
        /// 表不存在 / 没数据 / 查询异常都返回 false，由调用方回落到预设数据。
        /// </summary>
        private bool TryLoadDatabaseDay(DateTime date)
        {
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                if (!FreeSQLHelper.TableExists(RecordTableName)) return false;

                const string sql =
                    "SELECT cylinder_code AS cyl_code, " +
                    "       CAST(substr(record_time, 12, 2) AS INTEGER) AS hour_index, " +
                    "       SUM(action_count) AS sum_actions, " +
                    "       SUM(fault_count) AS sum_faults, " +
                    "       SUM(down_minutes) AS sum_down " +
                    "FROM " + RecordTableName + " " +
                    "WHERE device_code = @device " +
                    "  AND record_time >= @startTime AND record_time <= @endTime " +
                    "GROUP BY cylinder_code, hour_index";

                DataTable table = FreeSQLHelper.QueryTable(sql, new
                {
                    device = SelectedDeviceCode,
                    startTime = date.ToString("yyyy-MM-dd 00:00:00", CultureInfo.InvariantCulture),
                    endTime = date.ToString("yyyy-MM-dd 23:59:59", CultureInfo.InvariantCulture)
                });

                if (table == null || table.Rows.Count == 0) return false;

                foreach (DataRow row in table.Rows)
                {
                    string cylinderCode = ToText(row["cyl_code"]);
                    if (cylinderCode.Length == 0) continue;

                    int hour = ToInt(row["hour_index"]);
                    if (hour < 0 || hour >= HoursPerDay) continue;

                    CylinderInfo cylinder = EnsureCylinder(cylinderCode);
                    HourPoint[] points = GetOrCreatePoints(cylinder, date);

                    points[hour].Actions += ToInt(row["sum_actions"]);
                    points[hour].Faults += ToInt(row["sum_faults"]);
                    points[hour].DownMinutes += ToInt(row["sum_down"]);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取 " + RecordTableName + " 失败，改用预设数据：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>库里出现台账里没有的气缸编号时，补一支“只读”气缸（名称沿用编号）</summary>
        private CylinderInfo EnsureCylinder(string cylinderCode)
        {
            foreach (CylinderInfo cylinder in _cylinders)
            {
                if (string.Equals(cylinder.Code, cylinderCode, StringComparison.OrdinalIgnoreCase))
                    return cylinder;
            }

            CylinderInfo created = CreateCylinder(cylinderCode, cylinderCode, "（库内记录）",
                0, 500000, DateTime.Today);
            _cylinders.Add(created);

            // 下拉框同步补一项，保持与台账一致
            _suppressEvents = true;
            cboCylinder.Items.Add(new CylinderItem(created));
            _suppressEvents = false;

            return created;
        }

        /// <summary>取某支气缸某天的 24 个小时点：先查缓存，没有就按预设生成</summary>
        private HourPoint[] GetPoints(CylinderInfo cylinder, DateTime date)
        {
            string key = PointKey(cylinder.Code, date);

            HourPoint[] points;
            if (_pointCache.TryGetValue(key, out points)) return points;

            points = BuildPresetDay(cylinder, date);
            _pointCache[key] = points;
            return points;
        }

        private HourPoint[] GetOrCreatePoints(CylinderInfo cylinder, DateTime date)
        {
            string key = PointKey(cylinder.Code, date);

            HourPoint[] points;
            if (_pointCache.TryGetValue(key, out points)) return points;

            points = CreateEmptyDay();
            _pointCache[key] = points;
            return points;
        }

        private HourPoint[] CreateEmptyDay()
        {
            HourPoint[] points = new HourPoint[HoursPerDay];
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                points[hour] = new HourPoint();
                points[hour].Hour = hour;
                points[hour].IsDayShift = IsDayShiftHour(hour);
            }
            return points;
        }

        /// <summary>按当前筛选口径汇总每支气缸（明细表一行一条）</summary>
        private void BuildSummaries(DateTime date)
        {
            _summaries.Clear();

            int shift = SelectedShift;

            foreach (CylinderInfo cylinder in _cylinders)
            {
                HourPoint[] points = GetPoints(cylinder, date);

                CylinderSummary summary = new CylinderSummary();
                summary.Cylinder = cylinder;

                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    HourPoint point = points[hour];
                    if (point == null) continue;

                    if (point.IsDayShift) summary.DayActions += point.Actions;
                    else summary.NightActions += point.Actions;

                    if (!ShiftAllows(shift, point.IsDayShift)) continue;

                    summary.Actions += point.Actions;
                    summary.Faults += point.Faults;
                    summary.DownMinutes += point.DownMinutes;
                }

                summary.SinceMaintActions = TotalActionsSinceMaintenance(cylinder, date);

                long cycle = cylinder.CycleActions;
                summary.RemainingActions = cycle - summary.SinceMaintActions;
                summary.HealthPercent = cycle <= 0
                    ? 100.0
                    : Math.Max(0.0, Math.Min(100.0, summary.RemainingActions * 100.0 / cycle));

                summary.State = StateText(summary);
                _summaries.Add(summary);
            }
        }

        /// <summary>图表用：把统计范围内的气缸按小时累加，24 个点</summary>
        private void BuildHourlySeries(DateTime date)
        {
            InitHourlyArray();

            foreach (CylinderSummary summary in ScopeSummaries())
            {
                HourPoint[] points = GetPoints(summary.Cylinder, date);

                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    HourPoint point = points[hour];
                    if (point == null) continue;

                    _hourly[hour].Actions += point.Actions;
                    _hourly[hour].Faults += point.Faults;
                    _hourly[hour].DownMinutes += point.DownMinutes;
                }
            }
        }

        private void InitHourlyArray()
        {
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourly[hour] = new HourPoint();
                _hourly[hour].Hour = hour;
                _hourly[hour].IsDayShift = IsDayShiftHour(hour);
            }
        }

        /// <summary>统计范围：选了具体气缸就只看它，否则看整台设备</summary>
        private List<CylinderSummary> ScopeSummaries()
        {
            CylinderItem item = cboCylinder.SelectedItem as CylinderItem;
            if (item == null || item.Cylinder == null) return _summaries;

            List<CylinderSummary> scoped = new List<CylinderSummary>();
            foreach (CylinderSummary summary in _summaries)
            {
                if (summary.Cylinder == item.Cylinder) scoped.Add(summary);
            }
            return scoped;
        }

        /// <summary>
        /// 自最近保养日期起到统计日期累计的动作次数。
        /// 每天的数据来自 GetPoints（库或预设），所以同一份数据在 KPI、明细、保养弹窗里完全一致。
        /// </summary>
        private long TotalActionsSinceMaintenance(CylinderInfo cylinder, DateTime date)
        {
            DateTime start = cylinder.LastMaintDate.Date;
            DateTime end = date.Date;

            if (start > end) start = end;
            if ((end - start).TotalDays > MaxTraceBackDays) start = end.AddDays(-MaxTraceBackDays);

            long total = 0;
            for (DateTime day = start; day <= end; day = day.AddDays(1))
            {
                HourPoint[] points = GetPoints(cylinder, day);
                for (int hour = 0; hour < HoursPerDay; hour++)
                {
                    if (points[hour] != null) total += points[hour].Actions;
                }
            }
            return total;
        }

        #endregion

        #region 预设数据

        /// <summary>
        /// 一天 24 小时的产线节拍系数：早班爬坡、上午/下午高峰、午休与交接班掉量、夜班整体偏低。
        /// 用固定表格而不是随机，保证柱状图有“形状”，不同气缸只是高低不同。
        /// </summary>
        private static readonly double[] HourFactors =
        {
            0.35, 0.30, 0.28, 0.30, 0.32, 0.40,
            0.55, 0.70, 0.95, 1.05, 1.08, 1.02,
            0.55, 0.98, 1.06, 1.04, 0.96, 0.80,
            0.68, 0.75, 0.88, 0.92, 0.84, 0.55
        };

        /// <summary>
        /// 生成某支气缸某天的 24 小时预设数据。
        /// 种子 = 机台 + 气缸 + 日期，所以同一天反复查看结果完全一致；
        /// 保养日期越久（磨损越大），随机触发故障的概率越高，方便演示“临近保养时故障变多”。
        /// </summary>
        private HourPoint[] BuildPresetDay(CylinderInfo cylinder, DateTime date)
        {
            HourPoint[] points = CreateEmptyDay();

            if (cylinder.BaseHourlyActions <= 0) return points;   // 库内补出来的气缸没有基准，保持全 0

            int seed = StableHash(SelectedDeviceCode + "|" + cylinder.Code + "|" +
                date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            Random random = new Random(seed);

            double daysSinceMaint = Math.Max(0.0, (date.Date - cylinder.LastMaintDate.Date).TotalDays);
            double wear = Math.Min(1.0, daysSinceMaint / 45.0);

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                double jitter = 0.88 + random.NextDouble() * 0.24;
                int actions = (int)Math.Round(cylinder.BaseHourlyActions * HourFactors[hour] * jitter);

                // 12:00 午休、00:00 交接班的短暂掉量
                if (hour == 12 || hour == 0) actions = (int)Math.Round(actions * 0.72);
                if (actions < 0) actions = 0;

                int faults = 0;
                double faultChance = 0.06 + 0.10 * wear;
                if (actions > 0 && random.NextDouble() < faultChance) faults = 1;
                if (faults > 0 && random.NextDouble() < 0.15) faults = 2;

                int downMinutes = faults * (4 + random.Next(0, 17));

                points[hour].Actions = actions;
                points[hour].Faults = faults;
                points[hour].DownMinutes = downMinutes;
            }

            return points;
        }

        /// <summary>强制重建当天预设：清掉生成缓存，并把数据来源标记成“预设”</summary>
        private void RegeneratePreset(DateTime date)
        {
            string suffix = "|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

            foreach (CylinderInfo cylinder in _cylinders)
            {
                _pointCache.Remove(cylinder.Code + suffix);
            }

            _daySource[SelectedDeviceCode + suffix] = false;
            _todayFromDatabase = false;
        }

        #endregion

        #region 界面刷新

        /// <summary>KPI 卡片</summary>
        private void UpdateKpi(DateTime date)
        {
            List<CylinderSummary> scope = ScopeSummaries();

            long actions = 0;
            long faults = 0;
            long downMinutes = 0;
            long dayActions = 0;
            long nightActions = 0;
            int dueCount = 0;

            foreach (CylinderSummary summary in scope)
            {
                actions += summary.Actions;
                faults += summary.Faults;
                downMinutes += summary.DownMinutes;
                dayActions += summary.DayActions;
                nightActions += summary.NightActions;

                if (summary.RemainingActions <= 0) dueCount++;
            }

            lblKpiValue1.Text = actions.ToString("N0");
            lblKpiValue2.Text = string.Format("{0} 次 / {1} 分", faults, downMinutes);
            lblKpiValue3.Text = dayActions.ToString("N0");
            lblKpiValue4.Text = nightActions.ToString("N0");
            lblKpiValue5.Text = string.Format("{0} / {1}", dueCount, scope.Count);

            lblKpiValue5.ForeColor = dueCount > 0 ? StateBad : StateOk;

            lblKpiCaption1.Text = string.Format("当日动作次数（{0}）", ShortDate(date));
        }

        /// <summary>明细表：一支气缸一行，状态列按健康度上色</summary>
        private void BindDetail()
        {
            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            foreach (CylinderSummary summary in _summaries)
            {
                CylinderInfo cylinder = summary.Cylinder;

                double mtbf = summary.Faults <= 0
                    ? summary.Actions
                    : summary.Actions / (double)summary.Faults;

                int index = gridDetail.Rows.Add(
                    cylinder.Code,
                    cylinder.Name,
                    cylinder.Station,
                    summary.Actions.ToString("N0"),
                    summary.Faults.ToString("N0"),
                    summary.DownMinutes.ToString("N0"),
                    mtbf.ToString("N0"),
                    (cylinder.CycleActions / 10000.0).ToString("0.0"),
                    (summary.SinceMaintActions / 10000.0).ToString("0.0"),
                    (summary.RemainingActions / 10000.0).ToString("0.0"),
                    summary.HealthPercent.ToString("0.#") + "%",
                    cylinder.LastMaintDate.ToString("yyyy-MM-dd"),
                    summary.State);

                DataGridViewRow row = gridDetail.Rows[index];
                row.Tag = cylinder;

                row.Cells["colState"].Style.ForeColor = StateColor(summary);
                row.Cells["colState"].Style.Font = _stateFont ?? gridDetail.Font;

                if (summary.RemainingActions <= 0)
                {
                    row.Cells["colRemain"].Style.ForeColor = StateBad;
                    row.Cells["colHealth"].Style.ForeColor = StateBad;
                }
                else if (summary.HealthPercent <= 15.0)
                {
                    row.Cells["colRemain"].Style.ForeColor = StateWarn;
                    row.Cells["colHealth"].Style.ForeColor = StateWarn;
                }
            }

            gridDetail.ResumeLayout();
        }

        /// <summary>状态条：统计口径 + 数据来源</summary>
        private void UpdateStatus(DateTime date)
        {
            long actions = 0;
            long faults = 0;
            long downMinutes = 0;

            foreach (CylinderSummary summary in ScopeSummaries())
            {
                actions += summary.Actions;
                faults += summary.Faults;
                downMinutes += summary.DownMinutes;
            }

            string source = _todayFromDatabase
                ? "数据来源：" + RecordTableName
                : "数据来源：预设演示数据";

            lblStatus.Text = string.Format("{0:yyyy-MM-dd} · {1} · {2} · 动作 {3} 次 · 故障 {4} 次 · 停机 {5} 分 · {6}",
                date, SelectedDeviceName, SelectedShiftText, actions.ToString("N0"),
                faults.ToString("N0"), downMinutes.ToString("N0"), source);

            lblHint.Text = SelectedShift == ShiftAll
                ? "白班 08:00-19:59 ／ 夜班 20:00-07:59"
                : (SelectedShift == ShiftDay
                    ? "仅统计白班 08:00-19:59"
                    : "仅统计夜班 20:00-07:59");
        }

        private void ClearView(string message)
        {
            _summaries.Clear();
            gridDetail.Rows.Clear();
            InitHourlyArray();

            lblKpiValue1.Text = "-";
            lblKpiValue2.Text = "-";
            lblKpiValue3.Text = "-";
            lblKpiValue4.Text = "-";
            lblKpiValue5.Text = "-";

            InvalidateCharts();

            lblStatus.Text = message ?? string.Empty;
        }

        private void InvalidateCharts()
        {
            canvasAction.Invalidate();
            canvasFault.Invalidate();
            canvasShift.Invalidate();
        }

        #endregion

        #region 图表绘制

        /// <summary>柱状图：每小时动作次数，白班蓝 / 夜班紫，非当前班次画灰</summary>
        private void CanvasAction_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasAction.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            Rectangle plot = GetPlotArea(bounds);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            int maxActions = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourly[hour].Actions > maxActions) maxActions = _hourly[hour].Actions;
            }

            int scaleMax = StepCeiling(maxActions, 4);

            DrawGridAndYAxis(g, plot, scaleMax, 4);
            DrawXAxisHours(g, plot);

            float slot = plot.Width / (float)HoursPerDay;
            float barWidth = Math.Max(3f, slot * 0.62f);
            int shift = SelectedShift;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                HourPoint point = _hourly[hour];

                bool inShift = ShiftAllows(shift, point.IsDayShift);
                Color color = point.IsDayShift ? DayColor : NightColor;
                if (!inShift) color = DimColor;

                int height = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * (double)point.Actions / scaleMax);
                if (height < 0) height = 0;

                float x = plot.Left + slot * hour + (slot - barWidth) / 2f;
                RectangleF bar = new RectangleF(x, plot.Bottom - height, barWidth, height);

                if (height > 0)
                {
                    using (Brush brush = new SolidBrush(color))
                    {
                        FillRoundedBar(g, bar, Math.Min(3f, barWidth / 2f), brush);
                    }
                }

                if (hour == _hoverHour && height > 0)
                {
                    using (Pen pen = new Pen(Color.FromArgb(60, 65, 75), 1f))
                    {
                        g.DrawRectangle(pen, bar.X, bar.Y, bar.Width, bar.Height);
                    }
                }
            }

            if (shift == ShiftAll)
            {
                DrawLegend(g, bounds, new[]
                {
                    new LegendEntry(DayColor, "白班"),
                    new LegendEntry(NightColor, "夜班")
                });
            }
            else
            {
                DrawLegend(g, bounds, new[]
                {
                    new LegendEntry(DayColor, "白班"),
                    new LegendEntry(NightColor, "夜班"),
                    new LegendEntry(DimColor, "非当前班次")
                });
            }

            if (maxActions <= 0)
            {
                DrawEmptyText(g, plot, "暂无动作数据，点「生成演示数据」");
            }
        }

        /// <summary>折线图：每小时故障次数（左轴）/ 停机时长（右轴）</summary>
        private void CanvasFault_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasFault.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            Rectangle plot = GetPlotArea(bounds, 36);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            int maxFaults = 0;
            int maxDown = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourly[hour].Faults > maxFaults) maxFaults = _hourly[hour].Faults;
                if (_hourly[hour].DownMinutes > maxDown) maxDown = _hourly[hour].DownMinutes;
            }

            int faultScale = StepCeiling(maxFaults, 4);
            int downScale = StepCeiling(maxDown, 4);

            // 网格 + 左轴（故障次数）
            DrawGridAndYAxis(g, plot, faultScale, 4);
            DrawXAxisHours(g, plot);

            // 右轴（停机分钟）
            for (int i = 0; i <= 4; i++)
            {
                int value = downScale - downScale * i / 4;
                int y = plot.Top + plot.Height * i / 4;
                TextRenderer.DrawText(g, value.ToString("N0"), _axisFont ?? Font,
                    new Rectangle(plot.Right + 3, y - 9, 33, 18), DownColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            int shift = SelectedShift;

            DrawSeries(g, plot, faultScale, shift, true, FaultColor);
            DrawSeries(g, plot, downScale, shift, false, DownColor);

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(FaultColor, "故障次数"),
                new LegendEntry(DownColor, "停机分钟")
            });

            if (maxFaults <= 0 && maxDown <= 0)
            {
                DrawEmptyText(g, plot, "暂无故障数据");
            }
        }

        /// <summary>画一条折线：useFault 决定取故障次数还是停机分钟</summary>
        private void DrawSeries(Graphics g, Rectangle plot, int scaleMax, int shift, bool useFault, Color color)
        {
            if (scaleMax <= 0) return;

            float slot = plot.Width / (float)HoursPerDay;

            List<PointF> points = new List<PointF>(HoursPerDay);
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                HourPoint point = _hourly[hour];
                bool inShift = ShiftAllows(shift, point.IsDayShift);

                int value = useFault ? point.Faults : point.DownMinutes;
                float x = plot.Left + slot * hour + slot / 2f;
                float y = plot.Bottom - plot.Height * (float)value / scaleMax;

                if (!inShift)
                {
                    // 非当前班次：画灰点但不连线，保留对比又不误导汇总
                    using (Brush dot = new SolidBrush(DimColor))
                    {
                        g.FillEllipse(dot, x - 2.2f, y - 2.2f, 4.4f, 4.4f);
                    }
                    continue;
                }

                points.Add(new PointF(x, y));
            }

            if (points.Count > 1)
            {
                using (Pen line = new Pen(color, 1.8f))
                {
                    g.DrawLines(line, points.ToArray());
                }
            }

            using (Brush dot = new SolidBrush(color))
            using (Brush inner = new SolidBrush(Color.White))
            {
                foreach (PointF point in points)
                {
                    g.FillEllipse(dot, point.X - 3f, point.Y - 3f, 6f, 6f);
                    g.FillEllipse(inner, point.X - 1.2f, point.Y - 1.2f, 2.4f, 2.4f);
                }
            }
        }

        /// <summary>环形饼图：白班 / 夜班动作占比 + 中心合计</summary>
        private void CanvasShift_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasShift.ClientRectangle;
            if (bounds.Width < 100 || bounds.Height < 90) return;

            g.Clear(Color.White);

            long dayTotal = 0;
            long nightTotal = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourly[hour].IsDayShift) dayTotal += _hourly[hour].Actions;
                else nightTotal += _hourly[hour].Actions;
            }

            long total = dayTotal + nightTotal;

            int legendHeight = 52;
            int areaHeight = bounds.Height - legendHeight - 6;
            int diameter = Math.Min(bounds.Width - 24, areaHeight - 8);
            if (diameter < 60) diameter = Math.Min(bounds.Width - 8, areaHeight);
            if (diameter <= 20 || areaHeight <= 20) return;

            RectangleF outer = new RectangleF(
                (bounds.Width - diameter) / 2f,
                (areaHeight - diameter) / 2f + 4f,
                diameter, diameter);

            if (total <= 0)
            {
                using (Pen ring = new Pen(DimColor, Math.Max(6f, diameter / 8f)))
                {
                    g.DrawEllipse(ring, outer);
                }
                DrawEmptyText(g, bounds, "暂无动作数据");
                return;
            }

            float sweepDay = (float)(360.0 * dayTotal / total);

            using (Brush dayBrush = new SolidBrush(DayColor))
            using (Brush nightBrush = new SolidBrush(NightColor))
            {
                if (sweepDay >= 359.99f)
                {
                    g.FillEllipse(dayBrush, outer);
                }
                else
                {
                    g.FillPie(dayBrush, outer.X, outer.Y, outer.Width, outer.Height, -90f, sweepDay);
                    g.FillPie(nightBrush, outer.X, outer.Y, outer.Width, outer.Height, -90f + sweepDay, 360f - sweepDay);
                }
            }

            // 内圈挖空，做成环形
            float holeRatio = 0.58f;
            RectangleF hole = new RectangleF(
                outer.X + outer.Width * (1 - holeRatio) / 2f,
                outer.Y + outer.Height * (1 - holeRatio) / 2f,
                outer.Width * holeRatio, outer.Height * holeRatio);

            using (Brush holeBrush = new SolidBrush(Color.White))
            {
                g.FillEllipse(holeBrush, hole);
            }

            // 中心合计
            TextRenderer.DrawText(g, FormatCompact(total), _centerFont ?? Font,
                new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.18f), (int)hole.Width, 20),
                Color.FromArgb(48, 49, 51), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "次动作", _axisFont ?? Font,
                new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.52f), (int)hole.Width, 16),
                TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // 图例（占比）
            int legendTop = bounds.Height - legendHeight + 4;
            DrawPieLegendRow(g, 8, legendTop, DayColor, "白班", dayTotal, total);
            DrawPieLegendRow(g, 8, legendTop + 22, NightColor, "夜班", nightTotal, total);
        }

        private void DrawPieLegendRow(Graphics g, int x, int y, Color color, string caption, long value, long total)
        {
            using (Brush brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x, y + 5, 10, 10);
            }

            double percent = total <= 0 ? 0 : value * 100.0 / total;

            TextRenderer.DrawText(g, string.Format("{0}  {1} 次  {2:0.0}%", caption, value.ToString("N0"), percent),
                _legendFont ?? Font, new Rectangle(x + 15, y, 220, 20),
                Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        /// <summary>坐标区（扣除轴和标题占位）</summary>
        private Rectangle GetPlotArea(Rectangle bounds)
        {
            return GetPlotArea(bounds, ChartRight);
        }

        /// <summary>坐标区，可单独指定右侧留白（双轴图要给右轴留够宽度）</summary>
        private Rectangle GetPlotArea(Rectangle bounds, int rightMargin)
        {
            return new Rectangle(
                ChartLeft, ChartTop,
                bounds.Width - ChartLeft - rightMargin,
                bounds.Height - ChartTop - ChartBottom);
        }

        /// <summary>网格 + 左边 Y 轴刻度</summary>
        private void DrawGridAndYAxis(Graphics g, Rectangle plot, int scaleMax, int divisions)
        {
            if (scaleMax <= 0) scaleMax = divisions;

            using (Pen border = new Pen(AxisColor))
            using (Pen grid = new Pen(GridColor))
            {
                g.DrawRectangle(border, plot);

                for (int i = 1; i < divisions; i++)
                {
                    int y = plot.Top + plot.Height * i / divisions;
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                }
            }

            for (int i = 0; i <= divisions; i++)
            {
                int value = scaleMax - scaleMax * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString("N0"), _axisFont ?? Font,
                    new Rectangle(0, y - 9, ChartLeft - 6, 18), TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>X 轴：每 3 小时一个刻度，最后补上 23 点</summary>
        private void DrawXAxisHours(Graphics g, Rectangle plot)
        {
            float slot = plot.Width / (float)HoursPerDay;

            for (int hour = 0; hour < HoursPerDay; hour += 3)
            {
                float center = plot.Left + slot * hour + slot / 2f;
                TextRenderer.DrawText(g, hour.ToString("00"), _axisFont ?? Font,
                    new Rectangle((int)center - 14, plot.Bottom + 3, 28, 16), TextFaint,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            TextRenderer.DrawText(g, "23", _axisFont ?? Font,
                new Rectangle(plot.Right - 24, plot.Bottom + 3, 24, 16), TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>右上角图例</summary>
        private struct LegendEntry
        {
            public LegendEntry(Color color, string text)
            {
                Color = color;
                Text = text;
            }

            public Color Color;
            public string Text;
        }

        private void DrawLegend(Graphics g, Rectangle bounds, LegendEntry[] entries)
        {
            if (entries == null || entries.Length == 0) return;

            Font font = _legendFont ?? Font;
            int gap = 14;
            int swatch = 9;

            int totalWidth = 0;
            foreach (LegendEntry entry in entries)
            {
                totalWidth += TextRenderer.MeasureText(entry.Text, font).Width + swatch + 4 + gap;
            }
            totalWidth -= gap;

            int x = bounds.Right - 8 - totalWidth;
            int y = 4;

            foreach (LegendEntry entry in entries)
            {
                using (Brush brush = new SolidBrush(entry.Color))
                {
                    g.FillRectangle(brush, x, y + 4, swatch, swatch);
                }

                int width = TextRenderer.MeasureText(entry.Text, font).Width;
                TextRenderer.DrawText(g, entry.Text, font, new Rectangle(x + swatch + 4, y, width + 2, 18),
                    Color.FromArgb(78, 82, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                x += swatch + 4 + width + gap;
            }
        }

        /// <summary>柱体顶部做小圆角，视觉上比直角柔和；颜色由调用方的画刷决定</summary>
        private static void FillRoundedBar(Graphics g, RectangleF rect, float radius, Brush brush)
        {
            if (rect.Height <= 0.5f || brush == null) return;

            float r = Math.Min(radius, Math.Min(rect.Width / 2f, rect.Height));
            if (r <= 0.5f)
            {
                g.FillRectangle(brush, rect);
                return;
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.Left, rect.Top, r * 2, r * 2, 180, 90);
                path.AddArc(rect.Right - r * 2, rect.Top, r * 2, r * 2, 270, 90);
                path.AddLine(rect.Right, rect.Top + r, rect.Right, rect.Bottom);
                path.AddLine(rect.Right, rect.Bottom, rect.Left, rect.Bottom);
                path.AddLine(rect.Left, rect.Bottom, rect.Left, rect.Top + r);
                path.CloseFigure();

                g.FillPath(brush, path);
            }
        }

        /// <summary>空数据占位文字</summary>
        private void DrawEmptyText(Graphics g, Rectangle area, string text)
        {
            TextRenderer.DrawText(g, text, _emptyFont ?? Font, area, TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        /// <summary>鼠标在柱状图上移动：高亮所在小时并用 ToolTip 显示明细</summary>
        private void CanvasAction_MouseMove(object sender, MouseEventArgs e)
        {
            Rectangle plot = GetPlotArea(canvasAction.ClientRectangle);
            if (plot.Width <= 0 || e.X < plot.Left || e.X > plot.Right || e.Y < plot.Top || e.Y > plot.Bottom)
            {
                SetHoverHour(-1);
                return;
            }

            int hour = (int)((e.X - plot.Left) / (plot.Width / (float)HoursPerDay));
            if (hour < 0) hour = 0;
            if (hour >= HoursPerDay) hour = HoursPerDay - 1;

            SetHoverHour(hour);

            HourPoint point = _hourly[hour];
            string shiftText = point.IsDayShift ? "白班" : "夜班";
            toolTip1.SetToolTip(canvasAction, string.Format(
                "{0:00}:00-{0:00}:59  {1}\n动作 {2} 次 · 故障 {3} 次 · 停机 {4} 分",
                hour, shiftText, point.Actions.ToString("N0"),
                point.Faults.ToString("N0"), point.DownMinutes.ToString("N0")));
        }

        private void CanvasAction_MouseLeave(object sender, EventArgs e)
        {
            SetHoverHour(-1);
            toolTip1.SetToolTip(canvasAction, string.Empty);
        }

        private void SetHoverHour(int hour)
        {
            if (_hoverHour == hour) return;
            _hoverHour = hour;
            canvasAction.Invalidate();
        }

        #endregion

        #region 保养设置

        /// <summary>保养设置：优先用表格选中行，其次用气缸下拉框选中的气缸</summary>
        private void OnMaintainClick(object sender, EventArgs e)
        {
            CylinderInfo cylinder = GetTargetCylinder();
            if (cylinder == null)
            {
                MessageBox.Show(this, "请先在明细表里选中一支气缸（或在「气缸」下拉框选择具体气缸）。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal cycleWan = (decimal)Math.Round(cylinder.CycleActions / 10000.0, 1);
            if (cycleWan < 0.5m) cycleWan = 0.5m;

            using (CylinderMaintainDialog dialog = new CylinderMaintainDialog(
                string.Format("{0}  {1}", cylinder.Code, cylinder.Name),
                cycleWan, cylinder.LastMaintDate, cylinder.Remark))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                cylinder.CycleActions = (int)Math.Round(dialog.CycleWan * 10000m);
                cylinder.LastMaintDate = dialog.MaintDate;
                cylinder.Remark = dialog.Remark;

                SaveMaintainSetting(cylinder);

                LogHelper.Info(string.Format("气缸保养设置：{0} {1} 周期 {2:0.0} 万次，保养日期 {3:yyyy-MM-dd}{4}",
                    SelectedDeviceCode, cylinder.Code, dialog.CycleWan, dialog.MaintDate,
                    dialog.ResetCounter ? "，累计已重新计时" : string.Empty), LogCategory);

                QueryData();

                lblStatus.Text = string.Format("已保存 {0} 的保养设置 · {1}", cylinder.Name, lblStatus.Text);
            }
        }

        /// <summary>取要操作的气缸：选中行的 Tag 优先，其次下拉框</summary>
        private CylinderInfo GetTargetCylinder()
        {
            if (gridDetail.CurrentRow != null && gridDetail.CurrentRow.Tag is CylinderInfo)
                return (CylinderInfo)gridDetail.CurrentRow.Tag;

            CylinderItem item = cboCylinder.SelectedItem as CylinderItem;
            return item == null ? null : item.Cylinder;
        }

        /// <summary>保养设置落库：先 UPDATE，没命中再 INSERT（按机台 + 气缸唯一）</summary>
        private void SaveMaintainSetting(CylinderInfo cylinder)
        {
            string deviceCode = SelectedDeviceCode;
            MaintSetting setting = new MaintSetting();
            setting.CycleActions = cylinder.CycleActions;
            setting.LastMaintDate = cylinder.LastMaintDate.Date;
            setting.Remark = cylinder.Remark ?? string.Empty;

            _maint[MaintKey(deviceCode, cylinder.Code)] = setting;

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                EnsureMaintainTable();
                if (!_maintTableReady) return;

                int affected = FreeSQLHelper.ExecuteSql(
                    "UPDATE " + MaintainTableName + " SET cycle_actions = @cycle, last_maint_time = @maintTime, remark = @remark " +
                    "WHERE device_code = @device AND cylinder_code = @cylinder",
                    new
                    {
                        cycle = setting.CycleActions,
                        maintTime = setting.LastMaintDate.ToString("yyyy-MM-dd 08:00:00", CultureInfo.InvariantCulture),
                        remark = setting.Remark,
                        device = deviceCode,
                        cylinder = cylinder.Code
                    });

                if (affected == 0)
                {
                    FreeSQLHelper.ExecuteSql(
                        "INSERT INTO " + MaintainTableName +
                        " (device_code, cylinder_code, cycle_actions, last_maint_time, remark) " +
                        "VALUES (@device, @cylinder, @cycle, @maintTime, @remark)",
                        new
                        {
                            device = deviceCode,
                            cylinder = cylinder.Code,
                            cycle = setting.CycleActions,
                            maintTime = setting.LastMaintDate.ToString("yyyy-MM-dd 08:00:00", CultureInfo.InvariantCulture),
                            remark = setting.Remark
                        });
                }
            }
            catch (Exception ex)
            {
                LogHelper.Warn("保存气缸保养设置失败（仅本次运行内生效）：" + ex.Message, LogCategory);
            }
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：重建当前机台当天的预设，并立即刷新界面</summary>
        private void OnDemoClick(object sender, EventArgs e)
        {
            if (cboDevice.SelectedItem == null)
            {
                MessageBox.Show(this, "请先选择机台。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;
            RegeneratePreset(date);
            QueryData();

            LogHelper.Info(string.Format("生成气缸统计预设数据：{0} {1:yyyy-MM-dd}，{2} 支气缸",
                SelectedDeviceCode, date, _cylinders.Count), LogCategory);

            MessageBox.Show(this,
                string.Format("已生成 {0:yyyy-MM-dd} 的预设演示数据：{1} 台设备 · {2} 支气缸 × 24 小时。",
                    date, SelectedDeviceName, _cylinders.Count),
                "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>导出 CSV：先 24 小时曲线，再每支气缸的当日汇总</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_summaries.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据，请先查询或生成演示数据。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = string.Format("气缸统计_{0}_{1:yyyyMMdd}.csv", SelectedDeviceCode, date);
                dialog.Title = "导出气缸统计";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();

                    builder.AppendLine("气缸统计");
                    builder.AppendLine("统计日期," + date.ToString("yyyy-MM-dd"));
                    builder.AppendLine("机台," + Csv(SelectedDeviceName) + "（" + Csv(SelectedDeviceCode) + "）");
                    builder.AppendLine("班次," + Csv(SelectedShiftText));
                    builder.AppendLine("数据来源," + Csv(_todayFromDatabase ? RecordTableName : "预设演示数据"));
                    builder.AppendLine();

                    builder.AppendLine("小时,班次,动作次数,故障次数,停机分钟");
                    for (int hour = 0; hour < HoursPerDay; hour++)
                    {
                        HourPoint point = _hourly[hour];
                        builder.AppendLine(string.Format("{0:00}:00,{1},{2},{3},{4}",
                            hour, point.IsDayShift ? "白班" : "夜班",
                            point.Actions, point.Faults, point.DownMinutes));
                    }

                    builder.AppendLine();
                    builder.AppendLine("气缸编号,气缸名称,安装位置,动作次数,故障次数,停机分钟,平均无故障(次),保养周期(万次),自保养累计(万次),剩余(万次),健康度,最近保养,状态");

                    foreach (CylinderSummary summary in _summaries)
                    {
                        CylinderInfo cylinder = summary.Cylinder;
                        double mtbf = summary.Faults <= 0 ? summary.Actions : summary.Actions / (double)summary.Faults;

                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(cylinder.Code),
                            Csv(cylinder.Name),
                            Csv(cylinder.Station),
                            summary.Actions.ToString(),
                            summary.Faults.ToString(),
                            summary.DownMinutes.ToString(),
                            mtbf.ToString("0"),
                            (cylinder.CycleActions / 10000.0).ToString("0.0"),
                            (summary.SinceMaintActions / 10000.0).ToString("0.0"),
                            (summary.RemainingActions / 10000.0).ToString("0.0"),
                            summary.HealthPercent.ToString("0.#") + "%",
                            cylinder.LastMaintDate.ToString("yyyy-MM-dd"),
                            Csv(summary.State)
                        }));
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    LogHelper.Info("气缸统计导出：" + dialog.FileName, LogCategory);

                    MessageBox.Show(this, "已导出到：\r\n" + dialog.FileName, "导出完成",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "气缸统计导出失败", LogCategory);
                    MessageBox.Show(this, "导出失败：" + ex.Message, "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region 工具方法

        /// <summary>当前机台编码</summary>
        private string SelectedDeviceCode
        {
            get
            {
                DeviceItem item = cboDevice.SelectedItem as DeviceItem;
                return item == null ? string.Empty : item.Code;
            }
        }

        /// <summary>当前机台名称</summary>
        private string SelectedDeviceName
        {
            get
            {
                DeviceItem item = cboDevice.SelectedItem as DeviceItem;
                return item == null ? string.Empty : item.Name;
            }
        }

        /// <summary>当前班次筛选值</summary>
        private int SelectedShift
        {
            get { return cboShift.SelectedIndex < 0 ? ShiftAll : cboShift.SelectedIndex; }
        }

        private string SelectedShiftText
        {
            get
            {
                if (SelectedShift == ShiftDay) return "白班";
                if (SelectedShift == ShiftNight) return "夜班";
                return "白班 + 夜班";
            }
        }

        /// <summary>小时是否属于白班（08:00-19:59）</summary>
        private static bool IsDayShiftHour(int hour)
        {
            return hour >= DayShiftStartHour && hour <= DayShiftEndHour;
        }

        /// <summary>班次筛选是否包含该小时的班次</summary>
        private static bool ShiftAllows(int shift, bool isDayShift)
        {
            if (shift == ShiftAll) return true;
            return shift == ShiftDay ? isDayShift : !isDayShift;
        }

        private static string PointKey(string cylinderCode, DateTime date)
        {
            return cylinderCode + "|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        private static string MaintKey(string deviceCode, string cylinderCode)
        {
            return deviceCode + "|" + cylinderCode;
        }

        /// <summary>状态文字（剩余 ≤0 待保养；健康度 ≤15% 临近保养）</summary>
        private static string StateText(CylinderSummary summary)
        {
            if (summary.Cylinder.CycleActions <= 0) return "未设周期";
            if (summary.RemainingActions <= 0) return "待保养";
            if (summary.HealthPercent <= 15.0) return "临近保养";
            return "正常";
        }

        private static Color StateColor(CylinderSummary summary)
        {
            if (summary.Cylinder.CycleActions <= 0) return TextMuted;
            if (summary.RemainingActions <= 0) return StateBad;
            if (summary.HealthPercent <= 15.0) return StateWarn;
            return StateOk;
        }

        /// <summary>Y 轴上限：把最大值按 4 段取整到 1/2/5/10 的倍数，刻度才是整数</summary>
        private static int StepCeiling(int value, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (value <= 0) return divisions;

            int step = (int)Math.Ceiling(value / (double)divisions);
            return NiceStep(step) * divisions;
        }

        private static int NiceStep(int value)
        {
            if (value <= 1) return 1;

            int magnitude = (int)Math.Pow(10, Math.Floor(Math.Log10(value)));
            int[] factors = { 1, 2, 5, 10 };

            foreach (int factor in factors)
            {
                if (value <= factor * magnitude) return factor * magnitude;
            }
            return 10 * magnitude;
        }

        /// <summary>大数字压缩显示：87,432 → 8.7 万 / 12,000 → 1.2 万</summary>
        private static string FormatCompact(long value)
        {
            if (value >= 10000)
            {
                return (value / 10000.0).ToString("0.#") + "万";
            }
            return value.ToString("N0");
        }

        private static string ShortDate(DateTime date)
        {
            return date.ToString("MM-dd");
        }

        /// <summary>字符串 → 整数，空 / 非法值返回 0</summary>
        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value) return 0;

            try
            {
                return Convert.ToInt32(value);
            }
            catch
            {
                return 0;
            }
        }

        private static string ToText(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            return value.ToString().Trim();
        }

        /// <summary>解析库里的时间字符串，失败返回今天</summary>
        private static DateTime ParseDate(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return DateTime.Today;

            DateTime parsed;
            if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed))
                return parsed;
            if (DateTime.TryParseExact(text, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return parsed;

            return DateTime.Today;
        }

        /// <summary>
        /// 稳定哈希（FNV-1a）：不要用 string.GetHashCode——它每个进程的随机种子不同，
        /// 会导致同一天两次启动生成的演示数据不一样。
        /// </summary>
        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = (int)2166136261;
                if (text != null)
                {
                    foreach (char c in text)
                    {
                        hash ^= c;
                        hash *= 16777619;
                    }
                }
                return hash & 0x7FFFFFFF;
            }
        }

        /// <summary>Panel 的双缓冲属性是 protected，用反射打开（否则自绘会闪）</summary>
        private static void EnableDoubleBuffer(Control control)
        {
            if (control == null) return;

            try
            {
                PropertyInfo property = typeof(Control).GetProperty(
                    "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

                if (property != null) property.SetValue(control, true, null);
            }
            catch
            {
                // 反射失败只影响流畅度，不影响功能
            }
        }

        #endregion
    }

    /// <summary>
    /// 气缸保养设置弹窗（纯基础控件，无自绘）：
    /// 保养周期（万次动作）+ 最近保养日期 + 备注，确认后由调用方落库。
    /// </summary>
    internal sealed class CylinderMaintainDialog : Form
    {
        private readonly NumericUpDown _numCycle;
        private readonly DateTimePicker _dtpMaint;
        private readonly CheckBox _chkReset;
        private readonly TextBox _txtRemark;
        private readonly DateTime _originalMaint;

        public CylinderMaintainDialog(string cylinderTitle, decimal cycleWan, DateTime lastMaint, string remark)
        {
            _originalMaint = lastMaint.Date;

            Text = "气缸保养设置";
            Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(430, 268);
            BackColor = Color.White;

            Label lblCylinder = new Label();
            lblCylinder.AutoSize = false;
            lblCylinder.Location = new Point(16, 14);
            lblCylinder.Size = new Size(398, 22);
            lblCylinder.Font = new Font(Font, FontStyle.Bold);
            lblCylinder.ForeColor = Color.FromArgb(48, 49, 51);
            lblCylinder.Text = "气缸：" + cylinderTitle;

            Label lblCycle = new Label();
            lblCycle.AutoSize = false;
            lblCycle.Location = new Point(16, 52);
            lblCycle.Size = new Size(158, 22);
            lblCycle.Text = "保养周期（万次动作）";
            lblCycle.TextAlign = ContentAlignment.MiddleLeft;

            _numCycle = new NumericUpDown();
            _numCycle.Location = new Point(180, 50);
            _numCycle.Size = new Size(120, 25);
            _numCycle.DecimalPlaces = 1;
            _numCycle.Increment = 1m;
            _numCycle.Minimum = 0.5m;
            _numCycle.Maximum = 200m;
            _numCycle.Value = Math.Max(0.5m, Math.Min(200m, cycleWan));

            Label lblDate = new Label();
            lblDate.AutoSize = false;
            lblDate.Location = new Point(16, 88);
            lblDate.Size = new Size(158, 22);
            lblDate.Text = "最近保养日期";
            lblDate.TextAlign = ContentAlignment.MiddleLeft;

            _dtpMaint = new DateTimePicker();
            _dtpMaint.Location = new Point(180, 86);
            _dtpMaint.Size = new Size(140, 25);
            _dtpMaint.Format = DateTimePickerFormat.Custom;
            _dtpMaint.CustomFormat = "yyyy-MM-dd";
            _dtpMaint.Value = lastMaint.Date <= DateTime.Today ? lastMaint.Date : DateTime.Today;

            _chkReset = new CheckBox();
            _chkReset.Location = new Point(18, 120);
            _chkReset.Size = new Size(390, 22);
            _chkReset.Text = "记录本次保养（累计动作从保养日期重新累计）";
            _chkReset.Checked = true;
            _chkReset.CheckedChanged += delegate { _dtpMaint.Enabled = _chkReset.Checked; };

            Label lblRemark = new Label();
            lblRemark.AutoSize = false;
            lblRemark.Location = new Point(16, 152);
            lblRemark.Size = new Size(158, 22);
            lblRemark.Text = "备注";
            lblRemark.TextAlign = ContentAlignment.MiddleLeft;

            _txtRemark = new TextBox();
            _txtRemark.Location = new Point(180, 150);
            _txtRemark.Size = new Size(230, 25);
            _txtRemark.MaxLength = 100;
            _txtRemark.Text = remark ?? string.Empty;

            Label lblTip = new Label();
            lblTip.AutoSize = false;
            lblTip.Location = new Point(16, 182);
            lblTip.Size = new Size(398, 20);
            lblTip.ForeColor = Color.FromArgb(140, 144, 150);
            lblTip.Text = "保存到 tb_cylinder_maint，剩余动作 = 周期 − 自保养累计";

            Button btnOk = new Button();
            btnOk.Text = "保存";
            btnOk.Location = new Point(232, 218);
            btnOk.Size = new Size(84, 30);
            btnOk.DialogResult = DialogResult.OK;

            Button btnCancel = new Button();
            btnCancel.Text = "取消";
            btnCancel.Location = new Point(326, 218);
            btnCancel.Size = new Size(84, 30);
            btnCancel.DialogResult = DialogResult.Cancel;

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.Add(lblCylinder);
            Controls.Add(lblCycle);
            Controls.Add(_numCycle);
            Controls.Add(lblDate);
            Controls.Add(_dtpMaint);
            Controls.Add(_chkReset);
            Controls.Add(lblRemark);
            Controls.Add(_txtRemark);
            Controls.Add(lblTip);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            FormClosing += Dialog_FormClosing;
        }

        /// <summary>未勾选“记录本次保养”时保持原保养日期，只改周期</summary>
        private void Dialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK) return;

            if (_chkReset.Checked && _dtpMaint.Value.Date > DateTime.Today)
            {
                MessageBox.Show(this, "保养日期不能晚于今天。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
            }
        }

        /// <summary>保养周期（万次）</summary>
        public decimal CycleWan
        {
            get { return _numCycle.Value; }
        }

        /// <summary>保养日期：勾选重新计时用所选日期，否则保持原保养日期</summary>
        public DateTime MaintDate
        {
            get { return _chkReset.Checked ? _dtpMaint.Value.Date : _originalMaint; }
        }

        /// <summary>是否重新累计（勾选表示本次保养已做）</summary>
        public bool ResetCounter
        {
            get { return _chkReset.Checked; }
        }

        /// <summary>备注</summary>
        public string Remark
        {
            get { return (_txtRemark.Text ?? string.Empty).Trim(); }
        }
    }
}
