using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using FreeSql;
using Helper;
using Newtonsoft.Json;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.AlarmPages
{
    /// <summary>
    /// 当前报警（当前报警：未恢复的实时报警列表与确认操作。页的“当前报警”按钮）：
    /// 只列 tb_alarm 里 Status=未恢复 的报警，左边按「设备部位 / 报警等级 / 设备」三种维度分类，
    /// 点分类筛列表；选中一条在下方看机台部位、PLC 地址、持续时长与处理步骤；可多选批量确认闭环。
    ///
    /// 数据来源：
    ///   1. tb_alarm（Entity.Alarm）：报警记录，本页读未恢复的，确认后写回已确认；
    ///   2. tb_alarm_guide（Entity.AlarmGuide）：报警部位与处理步骤（报警导航页维护的知识库）；
    ///   3. AlarmMap.json：PLC 报警点定义，点「读PLC生成报警」时按它整块读 DB，置位写记录、复位回填恢复。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class CurrentAlarmUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类：Logs\Alarm\yyyyMMdd.log</summary>
        private const string LogCategory = "Alarm";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "当前报警";

        /// <summary>时间格式，与各表 19 位字符串时间列一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>报警映射表文件名（与 OEE 记录页、报警历史页共用）</summary>
        private const string AlarmMapFileName = "AlarmMap.json";

        /// <summary>单次最多读多少字节</summary>
        private const int MaxReadBytes = 512;

        /// <summary>列表最多显示多少条未恢复（正常远小于这个数）</summary>
        private const int MaxRows = 500;

        /// <summary>无说明条目时的部位兜底</summary>
        private const string UnknownPart = "未分类";

        /// <summary>分类维度：0 部位 / 1 等级 / 2 设备</summary>
        private const int DimPart = 0;
        private const int DimLevel = 1;
        private const int DimDevice = 2;

        #endregion

        #region 字段

        /// <summary>全部未恢复报警（未过滤）</summary>
        private List<Alarm> _openAlarms = new List<Alarm>();

        /// <summary>当前列表里的报警（与 dgvAlarm 行一一对应）</summary>
        private List<Alarm> _view = new List<Alarm>();

        /// <summary>报警码 → 说明条目（取部位 / 处理步骤）</summary>
        private readonly Dictionary<string, AlarmGuide> _guideByCode = new Dictionary<string, AlarmGuide>(StringComparer.OrdinalIgnoreCase);

        /// <summary>设备 Id → 名称</summary>
        private readonly Dictionary<int, string> _deviceNames = new Dictionary<int, string>();

        /// <summary>设备下拉框选项</summary>
        private readonly List<DeviceOption> _deviceOptions = new List<DeviceOption>();

        /// <summary>当前分类维度下选中的分组键（空 = 全部）</summary>
        private string _groupKey = string.Empty;

        /// <summary>报警定义（AlarmMap.json）</summary>
        private List<AlarmDefinition> _definitions = new List<AlarmDefinition>();

        /// <summary>已写过未恢复记录的报警码</summary>
        private readonly Dictionary<string, bool> _reported = new Dictionary<string, bool>();

        /// <summary>持续型报警的首次出现时间（delaySec 防抖）</summary>
        private readonly Dictionary<string, DateTime> _pendingSince = new Dictionary<string, DateTime>();

        /// <summary>地址越界之类的一次性告警，只记一次日志</summary>
        private readonly HashSet<string> _warnedCodes = new HashSet<string>();

        /// <summary>映射表配置的 readBytes（0 = 自动算）</summary>
        private int _readBytes;

        /// <summary>最近一次刷新时间</summary>
        private DateTime _lastRefresh = DateTime.MinValue;

        /// <summary>首次加载完成</summary>
        private bool _initialized;

        /// <summary>是否有 PLC 采集正在跑</summary>
        private bool _syncing;

        /// <summary>程序内部改控件时置 true，屏蔽联动刷新</summary>
        private bool _updating;

        #endregion

        #region 内部类型

        /// <summary>设备下拉框一项（Id=0 全部设备）</summary>
        private sealed class DeviceOption
        {
            public int Id;
            public string Name;

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>分类列表一项：分组键 + 显示名 + 条数 + 颜色</summary>
        private sealed class GroupItem
        {
            public string Key;
            public string Text;
            public int Count;
            public Color Color;
            public bool IsAll;

            public override string ToString()
            {
                return Text;
            }
        }

        /// <summary>AlarmMap.json 整体结构</summary>
        private sealed class AlarmMapConfig
        {
            public string comment = "";
            public int statusDb = 101;
            public int readBytes = 0;
            public int pollMs = 1000;
            public List<AlarmPointConfig> alarms = new List<AlarmPointConfig>();
        }

        /// <summary>单个报警点配置</summary>
        private sealed class AlarmPointConfig
        {
            public string code = "";
            public string name = "";
            public int level = 2;
            public int source = 1;
            public int db = 0;
            public int startByte = 0;
            public int bit = 0;
            public string type = "Bool";
            public double? upper = null;
            public double? lower = null;
            public string unit = "";
            public int delaySec = 0;
            public string description = "";
            public double scale = 1;
            public double offset = 0;
        }

        /// <summary>运行期报警定义</summary>
        private sealed class AlarmDefinition
        {
            public string Code = "";
            public string Name = "";
            public int Level = 2;
            public int Source = 1;
            public string DataType = "BOOL";
            public int Db;
            public int StartByte;
            public int Bit;
            public double? Upper;
            public double? Lower;
            public double Scale = 1;
            public double Offset;
            public string Unit = "";
            public int DelaySec;
            public string Description = "";

            public int ByteLength
            {
                get
                {
                    switch ((DataType ?? "").Trim().ToUpperInvariant())
                    {
                        case "INT16": return 2;
                        case "INT32":
                        case "FLOAT": return 4;
                        default: return 1;
                    }
                }
            }

            public string AddressText
            {
                get
                {
                    string type = (DataType ?? "").Trim().ToUpperInvariant();
                    if (type == "BOOL") return "DB" + Db + ".DBX" + StartByte + "." + Bit;
                    if (type == "INT16") return "DB" + Db + ".DBW" + StartByte;

                    return "DB" + Db + ".DBD" + StartByte;
                }
            }
        }

        /// <summary>一轮 PLC 采集结果</summary>
        private sealed class PlcSnapshot
        {
            public DateTime Time = DateTime.Now;
            public bool Connected;
            public string Error = "";
            public readonly Dictionary<int, byte[]> Blocks = new Dictionary<int, byte[]>();
        }

        #endregion

        #region 构造与生命周期

        public CurrentAlarmUC()
        {
            InitializeComponent();

            labelTitle.Text = "当前报警";

            // 自动刷新定时器（间隔由 numInterval 控制，勾选「自动刷新」才跑）
            timerRefresh.Tick += TimerRefresh_Tick;
        }

        /// <summary>首次显示：建列、加载设备与说明、读映射表、刷一次列表（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            InitCombos();
            InitGrid();
            WireEvents();

            LoadDevices();
            LoadGuides();
            LoadAlarmMap();

            RefreshAll(false);

            _initialized = true;
        }

        /// <summary>每次显示：设备 / 说明 / 报警状态都可能变了，整体刷新</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!_initialized) return;

            LoadDevices();
            LoadGuides();
            RefreshAll(true);

            if (chkAuto.Checked) timerRefresh.Start();
        }

        /// <summary>页面切走时停定时器，别让后台空跑</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                if (_initialized && chkAuto.Checked) timerRefresh.Start();
                return;
            }

            timerRefresh.Stop();
        }

        #endregion

        #region 界面初始化

        private void InitCombos()
        {
            _updating = true;
            try
            {
                cboLevel.Items.Clear();
                cboLevel.Items.Add("全部等级");
                cboLevel.Items.Add("紧急停机");
                cboLevel.Items.Add("故障");
                cboLevel.Items.Add("警告");
                cboLevel.Items.Add("提示");
                cboLevel.SelectedIndex = 0;

                cboGroup.Items.Clear();
                cboGroup.Items.Add("按设备部位");
                cboGroup.Items.Add("按报警等级");
                cboGroup.Items.Add("按设备");
                cboGroup.SelectedIndex = DimPart;

                numInterval.Value = 5;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>未恢复报警列表的列（列顺序：时间在前，方便按发生先后看）</summary>
        private void InitGrid()
        {
            dgvAlarm.Columns.Clear();
            dgvAlarm.AutoGenerateColumns = false;
            dgvAlarm.EnableHeadersVisualStyles = false;
            dgvAlarm.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvAlarm.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(48, 49, 51);
            dgvAlarm.DefaultCellStyle.SelectionBackColor = Color.FromArgb(213, 232, 255);
            dgvAlarm.DefaultCellStyle.SelectionForeColor = Color.FromArgb(48, 49, 51);
            dgvAlarm.GridColor = Color.FromArgb(230, 233, 238);

            AddColumn("cTime", "触发时间", 128);
            AddColumn("cDuration", "已持续", 78);
            AddColumn("cLevel", "等级", 58);
            AddColumn("cCode", "报警码", 100);
            AddColumn("cName", "报警名称", 168);
            AddColumn("cPart", "机台部位", 110);
            AddColumn("cDevice", "设备", 92);
            AddColumnFill("cDesc", "说明");
        }

        private void AddColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.Width = width;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvAlarm.Columns.Add(column);
        }

        private void AddColumnFill(string name, string header)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.MinimumWidth = 160;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvAlarm.Columns.Add(column);
        }

        /// <summary>事件与提示集中订阅（Designer 不挂事件，避免设计器覆盖）</summary>
        private void WireEvents()
        {
            txtFind.TextChanged += TxtFind_TextChanged;
            txtFind.KeyDown += TxtFind_KeyDown;
            cboLevel.SelectedIndexChanged += Filter_Changed;
            cboDevice.SelectedIndexChanged += Filter_Changed;
            cboGroup.SelectedIndexChanged += CboGroup_SelectedIndexChanged;

            lstGroup.DrawItem += LstGroup_DrawItem;
            lstGroup.SelectedIndexChanged += LstGroup_SelectedIndexChanged;

            dgvAlarm.SelectionChanged += DgvAlarm_SelectionChanged;
            dgvAlarm.CellFormatting += DgvAlarm_CellFormatting;
            dgvAlarm.CellDoubleClick += DgvAlarm_CellDoubleClick;

            btnRefresh.Click += BtnRefresh_Click;
            btnReadPlc.Click += BtnReadPlc_Click;
            btnAck.Click += BtnAck_Click;
            btnCopy.Click += BtnCopy_Click;
            btnExport.Click += BtnExport_Click;

            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;

            toolTip1.SetToolTip(txtFind, "报警码 / 名称 / 说明 / 机台部位 / 设备，模糊匹配；回车定位第一条");
            toolTip1.SetToolTip(cboLevel, "只看某个等级的未恢复报警");
            toolTip1.SetToolTip(cboDevice, "只看某台设备的未恢复报警");
            toolTip1.SetToolTip(cboGroup, "左侧分类的维度：设备部位 / 报警等级 / 设备");
            toolTip1.SetToolTip(lstGroup, "点一个分类即筛选右边的列表；「全部」恢复显示所有未恢复报警");
            toolTip1.SetToolTip(dgvAlarm, "选中一行在下方看机台部位与处理步骤；Ctrl / Shift 可多选后批量确认");
            toolTip1.SetToolTip(chkAuto, "按间隔自动读 PLC 并刷新：PLC 在线时顺带生成 / 恢复报警记录");
            toolTip1.SetToolTip(numInterval, "自动刷新间隔，单位秒（3~3600）");
            toolTip1.SetToolTip(btnRefresh, "重新查询未恢复报警（不读 PLC）");
            toolTip1.SetToolTip(btnReadPlc, "按 AlarmMap.json 读一轮 PLC 状态 DB：置位写记录、复位自动回填恢复");
            toolTip1.SetToolTip(btnAck, "把选中的报警（可多选）标为已确认，记录确认人与时间");
            toolTip1.SetToolTip(btnCopy, "复制当前详情到剪贴板");
            toolTip1.SetToolTip(btnExport, "把当前列表导出为 CSV（UTF-8，Excel 可直接打开）");
        }

        #endregion

        #region 数据加载

        private static string AlarmMapPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AlarmMapFileName); }
        }

        /// <summary>设备台账 → 下拉框与 Id→名称 缓存</summary>
        private void LoadDevices()
        {
            _updating = true;
            try
            {
                int keep = SelectedDeviceId();

                _deviceNames.Clear();
                _deviceOptions.Clear();
                _deviceOptions.Add(new DeviceOption { Id = 0, Name = "全部设备" });

                if (FreeSQLHelper.IsInitialized)
                {
                    List<Device> devices = FreeSQLHelper.GetList<Device>(null, d => d.Id, true);
                    if (devices != null)
                    {
                        foreach (Device device in devices)
                        {
                            if (device == null) continue;

                            string name = string.IsNullOrWhiteSpace(device.DeviceName)
                                ? "设备" + device.Id
                                : device.DeviceName.Trim();

                            _deviceNames[device.Id] = name;
                            _deviceOptions.Add(new DeviceOption { Id = device.Id, Name = name });
                        }
                    }
                }

                cboDevice.Items.Clear();
                foreach (DeviceOption option in _deviceOptions) cboDevice.Items.Add(option);

                int index = 0;
                for (int i = 0; i < _deviceOptions.Count; i++)
                {
                    if (_deviceOptions[i].Id == keep) index = i;
                }
                cboDevice.SelectedIndex = index;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取设备台账失败", LogCategory);
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>说明库 → 报警码映射（拿部位与处理步骤）；表不存在时只是没有部位，不影响列表</summary>
        private void LoadGuides()
        {
            _guideByCode.Clear();

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<AlarmGuide> guides = FreeSQLHelper.GetList<AlarmGuide>(g => g.Enable);
                if (guides == null) return;

                foreach (AlarmGuide guide in guides)
                {
                    if (guide == null || string.IsNullOrEmpty(guide.AlarmCode)) continue;
                    _guideByCode[guide.AlarmCode] = guide;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取报警说明失败（当前报警）", LogCategory);
            }
        }

        /// <summary>读 AlarmMap.json，只有成功才能「读PLC生成报警」</summary>
        private void LoadAlarmMap()
        {
            if (!File.Exists(AlarmMapPath))
            {
                _definitions = new List<AlarmDefinition>();
                LogHelper.Warn("未找到报警映射表 " + AlarmMapFileName + "，无法读 PLC 生成报警", LogCategory);
                return;
            }

            try
            {
                string json = File.ReadAllText(AlarmMapPath, Encoding.UTF8);
                AlarmMapConfig map = JsonConvert.DeserializeObject<AlarmMapConfig>(json);

                if (map == null || map.alarms == null || map.alarms.Count == 0)
                    throw new Exception("内容为空或缺少 alarms 节点");

                int statusDb = map.statusDb > 0 ? map.statusDb : 101;
                _readBytes = map.readBytes > 0 ? Math.Min(map.readBytes, MaxReadBytes) : 0;

                _definitions = BuildDefinitions(map, statusDb);

                LogHelper.Info(string.Format("报警映射表已加载：{0} 个报警点，状态块 DB{1}",
                    _definitions.Count, statusDb), LogCategory);
            }
            catch (Exception ex)
            {
                _definitions = new List<AlarmDefinition>();
                LogHelper.Error(ex, "读取报警映射表失败", LogCategory);
                SetStatus("读取 " + AlarmMapFileName + " 失败：" + ex.Message, false);
            }
        }

        private List<AlarmDefinition> BuildDefinitions(AlarmMapConfig map, int defaultDb)
        {
            List<AlarmDefinition> list = new List<AlarmDefinition>();
            HashSet<string> codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (AlarmPointConfig cfg in map.alarms)
            {
                if (cfg == null) continue;
                if (string.IsNullOrWhiteSpace(cfg.code) || string.IsNullOrWhiteSpace(cfg.name)) continue;

                AlarmDefinition def = new AlarmDefinition();
                def.Code = cfg.code.Trim();
                def.Name = cfg.name.Trim();

                if (!codes.Add(def.Code))
                {
                    LogHelper.Warn("报警映射表存在重复代码，已忽略：" + def.Code, LogCategory);
                    continue;
                }

                def.Level = cfg.level < 1 ? 1 : (cfg.level > 4 ? 4 : cfg.level);
                def.Source = cfg.source < 1 ? 1 : (cfg.source > 4 ? 4 : cfg.source);
                def.DataType = string.IsNullOrWhiteSpace(cfg.type) ? "BOOL" : cfg.type.Trim().ToUpperInvariant();
                def.Db = cfg.db > 0 ? cfg.db : defaultDb;
                def.StartByte = cfg.startByte < 0 ? 0 : cfg.startByte;
                def.Bit = cfg.bit < 0 ? 0 : (cfg.bit > 7 ? 7 : cfg.bit);
                def.Upper = cfg.upper;
                def.Lower = cfg.lower;
                def.Scale = Math.Abs(cfg.scale) < 1e-9 ? 1 : cfg.scale;
                def.Offset = cfg.offset;
                def.Unit = cfg.unit ?? string.Empty;
                def.DelaySec = cfg.delaySec <= 0 ? 0 : cfg.delaySec;
                def.Description = cfg.description ?? string.Empty;

                string type = def.DataType;
                if (type != "BOOL" && type != "INT16" && type != "INT32" && type != "FLOAT")
                {
                    LogHelper.Warn("报警点类型不支持，已忽略：" + def.Code + " type=" + def.DataType, LogCategory);
                    continue;
                }

                list.Add(def);
            }

            return list;
        }

        /// <summary>整体刷新：查未恢复 → 重建分类 → 过滤 → 刷新详情与统计</summary>
        private void RefreshAll(bool keepSelection)
        {
            string keepKey = keepSelection ? SelectedAlarmKey() : null;

            QueryOpenAlarms();
            RebuildGroups();
            ApplyFilter();

            if (keepKey != null) SelectAlarmByKey(keepKey);

            _lastRefresh = DateTime.Now;

            UpdateStats();
            UpdatePlcState();
            UpdateSummary();
        }

        /// <summary>查 tb_alarm 里未恢复的报警：等级高的在前，同级按时间先后</summary>
        private void QueryOpenAlarms()
        {
            _openAlarms = new List<Alarm>();

            if (!FreeSQLHelper.IsInitialized)
            {
                dgvAlarm.Rows.Clear();
                SetStatus("数据库未就绪，无法查询当前报警", false);
                return;
            }

            try
            {
                _openAlarms = FreeSQLHelper.Select<Alarm>()
                                        .Where(a => a.Status == (int)AlarmStatus.Unrecovered)
                                        .OrderByDescending(a => a.AlarmLevel)
                                        .OrderBy(a => a.AlarmTime)
                                        .Limit(MaxRows)
                                        .ToList()
                             ?? new List<Alarm>();

                // 库里已存在的未恢复报警，采集时不要再写一条
                _reported.Clear();
                foreach (Alarm alarm in _openAlarms)
                {
                    if (alarm != null && !string.IsNullOrEmpty(alarm.AlarmCode))
                        _reported[alarm.AlarmCode] = true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "查询当前报警失败", LogCategory);
                SetStatus("查询当前报警失败：" + ex.Message, false);
            }
        }

        #endregion

        #region 分类列表

        /// <summary>按当前维度重建左侧分类（含「全部」），条数按未过滤的未恢复报警统计</summary>
        private void RebuildGroups()
        {
            _updating = true;
            try
            {
                int dim = cboGroup.SelectedIndex < 0 ? DimPart : cboGroup.SelectedIndex;
                lblGroupTitle.Text = dim == DimPart ? "按设备部位分类"
                                   : dim == DimLevel ? "按报警等级分类" : "按设备分类";

                List<GroupItem> items = new List<GroupItem>();

                GroupItem all = new GroupItem();
                all.Key = string.Empty;
                all.Text = "全部未恢复";
                all.Count = _openAlarms.Count;
                all.Color = Color.FromArgb(48, 49, 51);
                all.IsAll = true;
                items.Add(all);

                Dictionary<string, int> counts = new Dictionary<string, int>();
                Dictionary<string, Color> colors = new Dictionary<string, Color>();

                foreach (Alarm alarm in _openAlarms)
                {
                    string key;
                    Color color;

                    if (dim == DimPart)
                    {
                        key = PartOf(alarm.AlarmCode);
                        color = LevelColor(alarm.AlarmLevel);
                    }
                    else if (dim == DimLevel)
                    {
                        key = LevelText(alarm.AlarmLevel);
                        color = LevelColor(alarm.AlarmLevel);
                    }
                    else
                    {
                        key = DeviceName(alarm.DeviceId);
                        color = Color.FromArgb(48, 49, 51);
                    }

                    if (string.IsNullOrEmpty(key)) key = UnknownPart;

                    int count;
                    counts.TryGetValue(key, out count);
                    counts[key] = count + 1;

                    if (!colors.ContainsKey(key)) colors[key] = color;
                }

                List<KeyValuePair<string, int>> sorted = counts.ToList();
                sorted.Sort((a, b) =>
                {
                    int byCount = b.Value.CompareTo(a.Value);
                    return byCount != 0 ? byCount : string.Compare(a.Key, b.Key, StringComparison.CurrentCulture);
                });

                foreach (KeyValuePair<string, int> pair in sorted)
                {
                    GroupItem item = new GroupItem();
                    item.Key = pair.Key;
                    item.Text = pair.Key;
                    item.Count = pair.Value;
                    item.Color = colors[pair.Key];
                    items.Add(item);
                }

                int keepIndex = 0;
                for (int i = 0; i < items.Count; i++)
                {
                    if (string.Equals(items[i].Key, _groupKey, StringComparison.CurrentCulture)) keepIndex = i;
                }

                lstGroup.BeginUpdate();
                try
                {
                    lstGroup.Items.Clear();
                    foreach (GroupItem item in items) lstGroup.Items.Add(item);
                }
                finally
                {
                    lstGroup.EndUpdate();
                }

                if (items.Count > 0)
                {
                    lstGroup.SelectedIndex = keepIndex;
                    _groupKey = items[keepIndex].Key;
                }
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>分类列表自绘：左边色条 + 名称 + 右侧条数</summary>
        private void LstGroup_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstGroup.Items.Count) return;

            GroupItem item = lstGroup.Items[e.Index] as GroupItem;
            if (item == null) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(213, 232, 255) : lstGroup.BackColor))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
            }

            Rectangle bar = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 5, 3, e.Bounds.Height - 10);
            using (SolidBrush barBrush = new SolidBrush(item.Count > 0 ? item.Color : Color.FromArgb(200, 204, 210)))
            {
                e.Graphics.FillRectangle(barBrush, bar);
            }

            string count = item.Count.ToString();
            Size countSize = TextRenderer.MeasureText(count, lstGroup.Font);

            Rectangle textRect = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - countSize.Width - 20, e.Bounds.Height);
            Rectangle countRect = new Rectangle(e.Bounds.Right - countSize.Width - 10, e.Bounds.Y, countSize.Width, e.Bounds.Height);

            Color textColor = item.IsAll ? Color.FromArgb(48, 49, 51) : item.Color;

            TextRenderer.DrawText(e.Graphics, item.Text, lstGroup.Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            TextRenderer.DrawText(e.Graphics, count, lstGroup.Font, countRect,
                selected ? Color.FromArgb(28, 78, 156) : Color.FromArgb(120, 124, 130),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        private void LstGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            GroupItem item = lstGroup.SelectedItem as GroupItem;
            _groupKey = item == null ? string.Empty : (item.Key ?? string.Empty);

            ApplyFilter();
            UpdateSummary();
        }

        #endregion

        #region 过滤与列表

        /// <summary>按查找 / 等级 / 设备 / 分类四个条件过滤当前列表</summary>
        private void ApplyFilter()
        {
            string find = (txtFind.Text ?? string.Empty).Trim();
            int level = SelectedLevel();
            int deviceId = SelectedDeviceId();
            int dim = cboGroup.SelectedIndex < 0 ? DimPart : cboGroup.SelectedIndex;

            List<Alarm> view = new List<Alarm>();

            foreach (Alarm alarm in _openAlarms)
            {
                if (alarm == null) continue;
                if (level > 0 && alarm.AlarmLevel != level) continue;
                if (deviceId > 0 && alarm.DeviceId != deviceId) continue;

                if (!string.IsNullOrEmpty(_groupKey))
                {
                    string key = dim == DimPart ? PartOf(alarm.AlarmCode)
                               : dim == DimLevel ? LevelText(alarm.AlarmLevel)
                               : DeviceName(alarm.DeviceId);
                    if (string.IsNullOrEmpty(key)) key = UnknownPart;
                    if (!string.Equals(key, _groupKey, StringComparison.CurrentCulture)) continue;
                }

                if (find.Length > 0 && !MatchAlarm(alarm, find)) continue;

                view.Add(alarm);
            }

            _view = view;
            ApplyGrid();
        }

        /// <summary>查找匹配：报警码 / 名称 / 说明 / 部位 / 设备 / 处理步骤</summary>
        private bool MatchAlarm(Alarm alarm, string find)
        {
            if (Contains(alarm.AlarmCode, find) || Contains(alarm.AlarmName, find) ||
                Contains(alarm.Description, find) || Contains(DeviceName(alarm.DeviceId), find))
                return true;

            AlarmGuide guide;
            if (_guideByCode.TryGetValue(alarm.AlarmCode ?? string.Empty, out guide) && guide != null)
            {
                return Contains(guide.PartName, find) || Contains(guide.Category, find) ||
                       Contains(guide.Steps, find) || Contains(guide.Keywords, find);
            }

            return false;
        }

        private static bool Contains(string source, string find)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.IndexOf(find, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        /// <summary>把 _view 贴到表格上（Tag 存 Alarm，等宽对齐时间列）</summary>
        private void ApplyGrid()
        {
            dgvAlarm.SuspendLayout();
            try
            {
                dgvAlarm.Rows.Clear();

                DateTime now = DateTime.Now;

                foreach (Alarm alarm in _view)
                {
                    int index = dgvAlarm.Rows.Add(
                        alarm.AlarmTime,
                        DurationText(alarm, now),
                        LevelText(alarm.AlarmLevel),
                        alarm.AlarmCode,
                        alarm.AlarmName,
                        PartOf(alarm.AlarmCode),
                        DeviceName(alarm.DeviceId),
                        alarm.Description);

                    dgvAlarm.Rows[index].Tag = alarm;

                    if (alarm.AlarmLevel >= (int)AlarmSeverity.Emergency)
                        dgvAlarm.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    else if (alarm.AlarmLevel == (int)AlarmSeverity.Fault)
                        dgvAlarm.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 237);
                }
            }
            finally
            {
                dgvAlarm.ResumeLayout();
            }

            if (dgvAlarm.Rows.Count > 0)
            {
                dgvAlarm.ClearSelection();
                dgvAlarm.Rows[0].Selected = true;
                dgvAlarm.CurrentCell = dgvAlarm.Rows[0].Cells[0];
            }
            else
            {
                ShowEmptyDetail();
            }
        }

        /// <summary>等级 / 时间列上色</summary>
        private void DgvAlarm_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvAlarm.Rows.Count) return;

            Alarm alarm = dgvAlarm.Rows[e.RowIndex].Tag as Alarm;
            if (alarm == null) return;

            string column = dgvAlarm.Columns[e.ColumnIndex].Name;

            if (column == "cLevel")
            {
                e.CellStyle.ForeColor = LevelColor(alarm.AlarmLevel);
            }
            else if (column == "cDuration")
            {
                e.CellStyle.ForeColor = Color.FromArgb(192, 0, 0);
            }
        }

        private string DurationText(Alarm alarm, DateTime now)
        {
            DateTime start;
            if (!DateTime.TryParseExact(alarm.AlarmTime, TimeFormat, null,
                System.Globalization.DateTimeStyles.None, out start))
                return "—";

            int seconds = (int)Math.Max(0, (now - start).TotalSeconds);

            if (seconds < 60) return seconds + " 秒";
            if (seconds < 3600) return (seconds / 60) + " 分 " + (seconds % 60) + " 秒";

            return (seconds / 3600) + " 时 " + ((seconds % 3600) / 60) + " 分";
        }

        private string SelectedAlarmKey()
        {
            if (dgvAlarm.CurrentRow == null) return null;

            Alarm alarm = dgvAlarm.CurrentRow.Tag as Alarm;
            return alarm == null ? null : alarm.Id.ToString();
        }

        private void SelectAlarmByKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return;

            foreach (DataGridViewRow row in dgvAlarm.Rows)
            {
                Alarm alarm = row.Tag as Alarm;
                if (alarm == null || alarm.Id.ToString() != key) continue;

                dgvAlarm.ClearSelection();
                row.Selected = true;
                dgvAlarm.CurrentCell = row.Cells[0];
                return;
            }
        }

        #endregion

        #region 详情

        private void DgvAlarm_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAlarm.CurrentRow == null)
            {
                ShowEmptyDetail();
                return;
            }

            Alarm alarm = dgvAlarm.CurrentRow.Tag as Alarm;
            if (alarm == null)
            {
                ShowEmptyDetail();
                return;
            }

            ShowDetail(alarm);
        }

        /// <summary>详情：机台部位、PLC 地址、持续时长、处理步骤都在这里</summary>
        private void ShowDetail(Alarm alarm)
        {
            if (alarm == null)
            {
                ShowEmptyDetail();
                return;
            }

            AlarmGuide guide;
            _guideByCode.TryGetValue(alarm.AlarmCode ?? string.Empty, out guide);

            string part = PartOf(alarm.AlarmCode);
            string category = guide == null || string.IsNullOrWhiteSpace(guide.Category) ? "一般" : guide.Category.Trim();
            string address = guide == null || string.IsNullOrWhiteSpace(guide.PlcAddress)
                ? AddressOfDefinition(alarm.AlarmCode)
                : guide.PlcAddress;

            lblDetailTitle.Text = string.Format("{0}  {1}    [{2}]", alarm.AlarmCode, alarm.AlarmName, LevelText(alarm.AlarmLevel));
            lblDetailTitle.ForeColor = LevelColor(alarm.AlarmLevel);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine(string.Format("机台部位：{0} / {1}        设备：{2}        来源：{3}",
                part, category, DeviceName(alarm.DeviceId), SourceText(alarm.Source)));
            sb.AppendLine(string.Format("PLC 地址：{0}        触发时间：{1}        已持续：{2}",
                string.IsNullOrEmpty(address) ? "—" : address, alarm.AlarmTime, DurationText(alarm, DateTime.Now)));
            sb.AppendLine(string.Format("状态：{0}        说明：{1}",
                StatusText(alarm.Status),
                string.IsNullOrWhiteSpace(alarm.Description) ? "—" : alarm.Description));

            long total = 0;
            try
            {
                string code = alarm.AlarmCode;
                total = FreeSQLHelper.Count<Alarm>(a => a.AlarmCode == code);
            }
            catch
            {
                // 统计失败不影响详情
            }

            sb.AppendLine(string.Format("该报警码历史累计：{0} 次", total));
            sb.AppendLine();

            if (guide != null && !string.IsNullOrWhiteSpace(guide.Steps))
            {
                sb.AppendLine("处理步骤：");
                sb.AppendLine(guide.Steps);

                if (!string.IsNullOrWhiteSpace(guide.SafetyNote))
                {
                    sb.AppendLine();
                    sb.AppendLine("安全注意：" + guide.SafetyNote);
                }
            }
            else
            {
                sb.AppendLine("处理步骤：未找到说明条目，可到「报警导航」页补充该报警码的部位与处理步骤。");
            }

            txtDetail.Text = sb.ToString();
            txtDetail.SelectionLength = 0;
        }

        private void ShowEmptyDetail()
        {
            lblDetailTitle.Text = "当前没有匹配的未恢复报警";
            lblDetailTitle.ForeColor = Color.FromArgb(144, 147, 153);

            txtDetail.Text =
                "没有未恢复的报警。\r\n\r\n" +
                "1) 如果设备刚报警，点「读PLC生成报警」按 AlarmMap.json 读一轮 PLC；\r\n" +
                "2) 勾选「自动刷新」后，PLC 在线时会按间隔自动读并生成 / 恢复记录；\r\n" +
                "3) 已处理的报警在「报警历史」页可查完整闭环记录。";
        }

        private string AddressOfDefinition(string code)
        {
            foreach (AlarmDefinition def in _definitions)
            {
                if (def != null && string.Equals(def.Code, code, StringComparison.OrdinalIgnoreCase))
                    return def.AddressText;
            }

            return string.Empty;
        }

        private void DgvAlarm_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            CopyDetail();
        }

        #endregion

        #region 确认 / 复制 / 导出

        /// <summary>确认闭环：支持多选批量，逐条写状态、确认人、确认时间与处理方式</summary>
        private void Acknowledge()
        {
            if (dgvAlarm.SelectedRows.Count == 0)
            {
                Warn("请先在列表里选中要确认的报警（可按 Ctrl / Shift 多选）。");
                return;
            }

            List<Alarm> targets = new List<Alarm>();
            foreach (DataGridViewRow row in dgvAlarm.SelectedRows)
            {
                Alarm alarm = row.Tag as Alarm;
                if (alarm != null) targets.Add(alarm);
            }

            if (targets.Count == 0)
            {
                Warn("选中的行没有有效的报警数据。");
                return;
            }

            string user = CurrentUserName();
            string now = DateTime.Now.ToString(TimeFormat);

            int ok = 0;
            List<string> failed = new List<string>();

            foreach (Alarm alarm in targets)
            {
                string method = BuildHandleMethod(alarm);

                try
                {
                    int id = alarm.Id;
                    int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == id, a => new Alarm
                    {
                        Status = (int)AlarmStatus.Confirmed,
                        ConfirmUser = Cut(user, 50),
                        ConfirmTime = now,
                        HandleMethod = Cut(method, 500)
                    });

                    if (rows > 0)
                    {
                        ok++;
                        alarm.Status = (int)AlarmStatus.Confirmed;
                        alarm.ConfirmUser = Cut(user, 50);
                        alarm.ConfirmTime = now;
                        alarm.HandleMethod = Cut(method, 500);

                        LogHelper.Info(string.Format("确认报警 [{0}] {1}，确认人 {2}，确认时间 {3}",
                            alarm.AlarmCode, alarm.AlarmName, user, now), LogCategory);
                    }
                    else
                    {
                        failed.Add(alarm.AlarmCode + "（记录可能已被删除）");
                    }
                }
                catch (Exception ex)
                {
                    failed.Add(alarm.AlarmCode + "：" + ex.Message);
                    LogHelper.Error(ex, "确认报警失败：" + alarm.AlarmCode, LogCategory);
                }
            }

            WriteOperateLog("确认闭环", string.Format("当前报警确认 {0} 条（{1}）", ok, user), 0, failed.Count == 0);

            string summary = string.Format("已确认 {0} 条" + (failed.Count == 0 ? string.Empty : "，失败 {1} 条"),
                ok, failed.Count);

            RefreshAll(false);
            SetStatus(string.Format("{0} · 确认人 {1} · {2}", summary, user, DateTime.Now.ToString("HH:mm:ss")),
                failed.Count == 0);

            if (failed.Count > 0)
                Warn("部分报警确认失败：" + Environment.NewLine + string.Join(Environment.NewLine, failed.ToArray()));
        }

        /// <summary>确认时写入的处理方式：带上说明条目的前几行步骤，便于回溯</summary>
        private string BuildHandleMethod(Alarm alarm)
        {
            AlarmGuide guide;
            if (_guideByCode.TryGetValue(alarm.AlarmCode ?? string.Empty, out guide) && guide != null &&
                !string.IsNullOrWhiteSpace(guide.Steps))
            {
                string steps = guide.Steps.Replace("\r\n", " ").Replace("\n", " ").Trim();
                return "按报警导航处理：" + Cut(steps, 400);
            }

            return "现场处理后确认闭环";
        }

        private void CopyDetail()
        {
            string text = txtDetail.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                Warn("当前没有可复制的详情。");
                return;
            }

            try
            {
                Clipboard.SetText(text);
                SetStatus("详情已复制到剪贴板", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "复制详情失败", LogCategory);
                SetStatus("复制失败：" + ex.Message, false);
            }
        }

        /// <summary>导出当前列表为 CSV（UTF-8 带 BOM，Excel 打开不乱码）</summary>
        private void ExportCsv()
        {
            if (_view.Count == 0)
            {
                Warn("当前列表为空，没有可导出的报警。");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "导出当前报警";
            dialog.Filter = "CSV 文件 (*.csv)|*.csv";
            dialog.FileName = "当前报警_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("触发时间,已持续,等级,报警码,报警名称,机台部位,设备,来源,状态,说明");

                DateTime now = DateTime.Now;
                foreach (Alarm alarm in _view)
                {
                    sb.AppendLine(string.Join(",",
                        Csv(alarm.AlarmTime), Csv(DurationText(alarm, now)),
                        Csv(LevelText(alarm.AlarmLevel)), Csv(alarm.AlarmCode), Csv(alarm.AlarmName),
                        Csv(PartOf(alarm.AlarmCode)), Csv(DeviceName(alarm.DeviceId)),
                        Csv(SourceText(alarm.Source)), Csv(StatusText(alarm.Status)),
                        Csv(alarm.Description)));
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                LogHelper.Info("导出当前报警 " + _view.Count + " 条 → " + dialog.FileName, LogCategory);
                WriteOperateLog("导出清单", "导出当前报警 " + _view.Count + " 条", 0, true);

                SetStatus("已导出 " + _view.Count + " 条到 " + Path.GetFileName(dialog.FileName), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出当前报警失败", LogCategory);
                Error("导出失败：" + ex.Message);
            }
        }

        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "\"\"";

            return "\"" + value.Replace("\"", "\"\"").Replace("\r\n", " ").Replace("\n", " ") + "\"";
        }

        #endregion

        #region PLC 采集与落库

        /// <summary>读一轮 PLC（按钮 / 定时器）：采集在后台线程，判定与写库回 UI 线程</summary>
        private void SyncPlcAlarms(bool manual)
        {
            if (_syncing) return;

            if (!FreeSQLHelper.IsInitialized)
            {
                if (manual) Error("数据库未就绪，无法生成报警记录。");
                return;
            }

            if (_definitions.Count == 0)
            {
                UpdatePlcState();
                if (manual)
                    Warn("没有可用的报警定义：请确认程序目录下的 " + AlarmMapFileName +
                         "（可在「OEE 记录」页点「生成预设」生成模板）。");
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                if (manual) Warn("PLC 未连接，无法读取报警点。请先在主界面连接 PLC。");
                return;
            }

            _syncing = true;
            if (manual) SetStatus("正在按映射表读取 PLC 报警点…", true);

            List<AlarmDefinition> defs = _definitions;
            int readBytes = _readBytes;

            Task.Run(() =>
            {
                PlcSnapshot snap;

                try
                {
                    snap = ReadSnapshot(defs, readBytes);
                }
                catch (Exception ex)
                {
                    snap = new PlcSnapshot();
                    snap.Connected = S7PlcHelper.IsConnected();
                    snap.Error = "采集异常：" + ex.Message;
                    LogHelper.Error(ex, "PLC 报警采集异常", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _syncing = false;
                    ApplySnapshot(snap, defs, manual);
                });
            });
        }

        private static PlcSnapshot ReadSnapshot(List<AlarmDefinition> defs, int readBytes)
        {
            PlcSnapshot snap = new PlcSnapshot();
            snap.Time = DateTime.Now;

            if (!S7PlcHelper.IsConnected())
            {
                snap.Connected = false;
                snap.Error = "PLC 未连接";
                return snap;
            }

            snap.Connected = true;

            Dictionary<int, int> blocks = GetNeededBlocks(defs, readBytes);

            foreach (KeyValuePair<int, int> item in blocks)
            {
                byte[] buffer;

                try
                {
                    buffer = S7PlcHelper.ReadDbBytes(item.Key, 0, item.Value);
                }
                catch (Exception ex)
                {
                    snap.Error = string.Format("读取 DB{0} 异常：{1}", item.Key, ex.Message);
                    break;
                }

                if (buffer == null || buffer.Length < item.Value)
                {
                    snap.Error = string.Format("读取 DB{0} 失败（需要 {1} 字节，实际 {2} 字节）",
                        item.Key, item.Value, buffer == null ? 0 : buffer.Length);
                    break;
                }

                snap.Blocks[item.Key] = buffer;
            }

            return snap;
        }

        private static Dictionary<int, int> GetNeededBlocks(List<AlarmDefinition> defs, int readBytes)
        {
            Dictionary<int, int> blocks = new Dictionary<int, int>();

            foreach (AlarmDefinition def in defs)
            {
                if (def == null) continue;

                int need = def.StartByte + def.ByteLength;
                if (readBytes > need) need = readBytes;
                if (need > MaxReadBytes) need = MaxReadBytes;
                if (need < 1) need = 1;

                int old;
                if (!blocks.TryGetValue(def.Db, out old) || need > old) blocks[def.Db] = need;
            }

            return blocks;
        }

        /// <summary>按快照判定：置位写一条未恢复记录，复位回填恢复时间 / 持续秒数</summary>
        private void ApplySnapshot(PlcSnapshot snap, List<AlarmDefinition> defs, bool manual)
        {
            if (snap == null || defs == null) return;

            if (!snap.Connected)
            {
                UpdatePlcState();
                if (manual) Warn("PLC 未连接，无法读取报警点。请先在主界面连接 PLC。");
                return;
            }

            if (!string.IsNullOrEmpty(snap.Error))
            {
                UpdatePlcState();
                LogHelper.Warn(snap.Error, LogCategory);
                if (manual) Warn(snap.Error);
                return;
            }

            DateTime now = snap.Time;
            int created = 0;
            int recovered = 0;
            List<string> issues = new List<string>();

            foreach (AlarmDefinition def in defs)
            {
                if (def == null) continue;

                bool active;
                string valueText;

                if (!TryEvaluate(def, snap, out active, out valueText)) continue;

                bool reported;
                _reported.TryGetValue(def.Code, out reported);

                if (active && !reported)
                {
                    DateTime first;
                    if (!_pendingSince.TryGetValue(def.Code, out first))
                    {
                        first = now;
                        _pendingSince[def.Code] = first;
                    }

                    if ((now - first).TotalSeconds < def.DelaySec) continue;

                    _pendingSince.Remove(def.Code);

                    try
                    {
                        if (TriggerAlarm(def, valueText, now))
                        {
                            _reported[def.Code] = true;
                            created++;
                        }
                    }
                    catch (Exception ex)
                    {
                        issues.Add(def.Code + "：" + ex.Message);
                        LogHelper.Error(ex, "报警落库失败：" + def.Code, LogCategory);
                    }
                }
                else if (!active && reported)
                {
                    _reported[def.Code] = false;
                    _pendingSince.Remove(def.Code);

                    try
                    {
                        if (RecoverAlarm(def.Code, now)) recovered++;
                    }
                    catch (Exception ex)
                    {
                        issues.Add(def.Code + "：" + ex.Message);
                        LogHelper.Error(ex, "报警恢复回写失败：" + def.Code, LogCategory);
                    }
                }
                else if (!active)
                {
                    _pendingSince.Remove(def.Code);
                }
            }

            bool changed = created > 0 || recovered > 0;

            if (changed || manual)
            {
                RefreshAll(true);
            }
            else
            {
                // 没变化也刷新一下「已持续」与刷新时间（保留当前选中的行）
                string keep = SelectedAlarmKey();
                ApplyFilter();
                if (keep != null) SelectAlarmByKey(keep);

                _lastRefresh = now;
                UpdateStats();
                UpdatePlcState();
                UpdateSummary();
            }

            string summary = string.Format("PLC 采集完成：新增 {0} 条，恢复 {1} 条，失败 {2} 条（{3}）",
                created, recovered, issues.Count, now.ToString("HH:mm:ss"));

            SetStatus(summary, issues.Count == 0);

            if (issues.Count > 0)
            {
                LogHelper.Warn(summary + Environment.NewLine + string.Join(Environment.NewLine, issues.ToArray()),
                    LogCategory);
            }

            if (manual)
            {
                MessageBox.Show(this,
                    summary + (changed ? string.Empty : Environment.NewLine + Environment.NewLine + "PLC 里没有报警点变化。") +
                    (issues.Count == 0
                        ? string.Empty
                        : Environment.NewLine + Environment.NewLine + "出错报警点：" + Environment.NewLine +
                          string.Join(Environment.NewLine, issues.ToArray())),
                    "读 PLC 生成报警", MessageBoxButtons.OK,
                    issues.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }

        private bool TryEvaluate(AlarmDefinition def, PlcSnapshot snap, out bool active, out string valueText)
        {
            active = false;
            valueText = "";

            byte[] buf;
            if (!snap.Blocks.TryGetValue(def.Db, out buf) || buf == null) return false;

            string type = (def.DataType ?? "").Trim().ToUpperInvariant();

            if (type == "BOOL")
            {
                if (def.StartByte < 0 || def.StartByte >= buf.Length) return WarnOutOfRange(def);

                active = (buf[def.StartByte] & (1 << def.Bit)) != 0;
                valueText = active ? "位为 1" : "位为 0";
                return true;
            }

            double value;

            if (type == "INT16")
            {
                if (def.StartByte + 2 > buf.Length) return WarnOutOfRange(def);
                short raw = (short)((buf[def.StartByte] << 8) | buf[def.StartByte + 1]);
                value = raw * def.Scale + def.Offset;
            }
            else if (type == "INT32")
            {
                if (def.StartByte + 4 > buf.Length) return WarnOutOfRange(def);
                int raw = (buf[def.StartByte] << 24) | (buf[def.StartByte + 1] << 16)
                          | (buf[def.StartByte + 2] << 8) | buf[def.StartByte + 3];
                value = raw * def.Scale + def.Offset;
            }
            else if (type == "FLOAT")
            {
                if (def.StartByte + 4 > buf.Length) return WarnOutOfRange(def);
                byte[] tmp = new byte[]
                {
                    buf[def.StartByte + 3], buf[def.StartByte + 2],
                    buf[def.StartByte + 1], buf[def.StartByte]
                };
                value = BitConverter.ToSingle(tmp, 0) * def.Scale + def.Offset;
            }
            else
            {
                return false;
            }

            bool over = def.Upper.HasValue && value > def.Upper.Value;
            bool under = def.Lower.HasValue && value < def.Lower.Value;
            active = over || under;

            valueText = "当前值 " + value.ToString("0.###") + (def.Unit ?? "");
            if (over) valueText += "，超过上限 " + def.Upper.Value.ToString("0.###");
            if (under) valueText += "，低于下限 " + def.Lower.Value.ToString("0.###");

            return true;
        }

        private bool WarnOutOfRange(AlarmDefinition def)
        {
            if (_warnedCodes.Add(def.Code + ":range"))
            {
                LogHelper.Warn("报警点地址超出读取范围，请检查映射表：" + def.Code + " " + def.AddressText, LogCategory);
            }

            return false;
        }

        /// <summary>写一条未恢复报警（同码已存在未恢复记录则跳过）</summary>
        private bool TriggerAlarm(AlarmDefinition def, string valueText, DateTime now)
        {
            if (def == null) return false;

            string code = def.Code;

            if (FreeSQLHelper.Exists<Alarm>(a => a.AlarmCode == code
                                                && a.Status == (int)AlarmStatus.Unrecovered))
                return false;

            string description = def.Description;
            if (!string.IsNullOrEmpty(valueText)) description = description + "（" + valueText + "）";

            Alarm alarm = new Alarm();
            alarm.AlarmCode = Cut(def.Code, 50);
            alarm.AlarmName = Cut(def.Name, 100);
            alarm.AlarmLevel = def.Level;
            alarm.Source = def.Source;
            alarm.DeviceId = CurrentDeviceId();
            alarm.StationId = 0;
            alarm.AlarmTime = now.ToString(TimeFormat);
            alarm.RecoverTime = string.Empty;
            alarm.DurationSec = 0;
            alarm.Status = (int)AlarmStatus.Unrecovered;
            alarm.ConfirmUser = string.Empty;
            alarm.ConfirmTime = string.Empty;
            alarm.Description = Cut(description, 500);
            alarm.HandleMethod = string.Empty;
            alarm.CreateTime = alarm.AlarmTime;

            FreeSQLHelper.Insert(alarm);

            LogHelper.Warn(string.Format("触发报警 [{0}] {1}，等级 {2}，地址 {3}，{4}",
                alarm.AlarmCode, alarm.AlarmName, LevelText(alarm.AlarmLevel), def.AddressText, description), LogCategory);

            if (alarm.AlarmLevel >= (int)AlarmSeverity.Emergency)
                LogHelper.Error("出现紧急停机级报警：" + alarm.AlarmCode + " " + alarm.AlarmName, LogCategory);

            return true;
        }

        /// <summary>报警恢复：回填恢复时间与持续秒数，状态改为已恢复</summary>
        private bool RecoverAlarm(string code, DateTime now)
        {
            if (string.IsNullOrEmpty(code)) return false;

            List<Alarm> list = FreeSQLHelper.Top<Alarm>(1,
                a => a.AlarmCode == code && a.Status == (int)AlarmStatus.Unrecovered,
                a => a.AlarmTime, false);

            if (list == null || list.Count == 0) return false;

            Alarm target = list[0];

            int duration = 0;
            DateTime start;
            if (DateTime.TryParseExact(target.AlarmTime, TimeFormat, null,
                System.Globalization.DateTimeStyles.None, out start))
            {
                duration = (int)Math.Max(0, (now - start).TotalSeconds);
            }

            int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == target.Id, a => new Alarm
            {
                RecoverTime = now.ToString(TimeFormat),
                DurationSec = duration,
                Status = (int)AlarmStatus.Recovered
            });

            if (rows > 0)
            {
                LogHelper.Info(string.Format("报警恢复 [{0}] {1}，持续 {2} 秒",
                    target.AlarmCode, target.AlarmName, duration), LogCategory);
            }
            else
            {
                LogHelper.Warn("报警恢复回写未命中（记录可能已被删除）：" + target.AlarmCode, LogCategory);
            }

            return rows > 0;
        }

        private int CurrentDeviceId()
        {
            MainForm host = FindForm() as MainForm;
            if (host == null || host.CurrentDevice == null) return 0;

            return host.CurrentDevice.Id;
        }

        #endregion

        #region 事件处理

        private void TxtFind_TextChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            ApplyFilter();
            UpdateSummary();
        }

        private void TxtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;

            if (dgvAlarm.Rows.Count > 0)
            {
                dgvAlarm.Focus();
                dgvAlarm.ClearSelection();
                dgvAlarm.Rows[0].Selected = true;
                dgvAlarm.CurrentCell = dgvAlarm.Rows[0].Cells[0];
            }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_updating) return;

            ApplyFilter();
            UpdateSummary();
        }

        /// <summary>换分类维度：分组键清空，重建分类列表</summary>
        private void CboGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            _groupKey = string.Empty;
            RebuildGroups();
            ApplyFilter();
            UpdateSummary();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll(true);
            SetStatus("已刷新：" + DateTime.Now.ToString("HH:mm:ss"), true);
        }

        private void BtnReadPlc_Click(object sender, EventArgs e)
        {
            SyncPlcAlarms(true);
        }

        private void BtnAck_Click(object sender, EventArgs e)
        {
            Acknowledge();
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            CopyDetail();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            ExportCsv();
        }

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                timerRefresh.Interval = (int)numInterval.Value * 1000;
                timerRefresh.Start();
                SetStatus("已开启自动刷新，间隔 " + numInterval.Value + " 秒", true);
            }
            else
            {
                timerRefresh.Stop();
                SetStatus("已停止自动刷新", true);
            }
        }

        private void NumInterval_ValueChanged(object sender, EventArgs e)
        {
            timerRefresh.Interval = (int)numInterval.Value * 1000;
        }

        /// <summary>定时器：PLC 在线就顺带采集一次（会生成 / 恢复记录），离线就只重查数据库</summary>
        private void TimerRefresh_Tick(object sender, EventArgs e)
        {
            if (!_initialized) return;

            if (S7PlcHelper.IsConnected())
            {
                SyncPlcAlarms(false);
                return;
            }

            RefreshAll(true);
        }

        #endregion

        #region 辅助

        private int SelectedLevel()
        {
            if (cboLevel.SelectedIndex <= 0) return 0;

            // 下拉顺序特意按「紧急 → 提示」，这里换回 AlarmSeverity 的数值
            switch (cboLevel.SelectedIndex)
            {
                case 1: return (int)AlarmSeverity.Emergency;
                case 2: return (int)AlarmSeverity.Fault;
                case 3: return (int)AlarmSeverity.Warning;
                case 4: return (int)AlarmSeverity.Info;
                default: return 0;
            }
        }

        private int SelectedDeviceId()
        {
            DeviceOption option = cboDevice.SelectedItem as DeviceOption;
            return option == null ? 0 : option.Id;
        }

        private string DeviceName(int deviceId)
        {
            if (deviceId <= 0) return "未绑定设备";

            string name;
            if (_deviceNames.TryGetValue(deviceId, out name) && !string.IsNullOrWhiteSpace(name)) return name;

            return "设备" + deviceId;
        }

        /// <summary>报警码对应的机台部位（优先说明库；库里没这条时按编码前缀给个合理归类）</summary>
        private string PartOf(string code)
        {
            if (string.IsNullOrEmpty(code)) return UnknownPart;

            AlarmGuide guide;
            if (_guideByCode.TryGetValue(code, out guide) && guide != null && !string.IsNullOrWhiteSpace(guide.PartName))
                return guide.PartName.Trim();

            // 说明库还没收录的报警码：按前缀兜底，避免全都挤在「未分类」
            if (code.StartsWith("PHM", StringComparison.OrdinalIgnoreCase)) return "预测性维护";
            if (code.StartsWith("COMM", StringComparison.OrdinalIgnoreCase)) return "控制与通讯";
            if (code.StartsWith("MES", StringComparison.OrdinalIgnoreCase)) return "MES 对接";
            if (code.StartsWith("SYS", StringComparison.OrdinalIgnoreCase)) return "上位机系统";

            return UnknownPart;
        }

        /// <summary>顶部统计：总数 + 各等级数量 + 刷新时间</summary>
        private void UpdateStats()
        {
            int total = _openAlarms.Count;
            int emergency = 0;
            int fault = 0;
            int warning = 0;
            int info = 0;

            foreach (Alarm alarm in _openAlarms)
            {
                switch (alarm.AlarmLevel)
                {
                    case (int)AlarmSeverity.Emergency: emergency++; break;
                    case (int)AlarmSeverity.Fault: fault++; break;
                    case (int)AlarmSeverity.Warning: warning++; break;
                    default: info++; break;
                }
            }

            lblTotal.Text = "未恢复 " + total + " 条";
            lblTotal.ForeColor = total > 0 ? Color.FromArgb(192, 0, 0) : Color.FromArgb(22, 128, 61);

            lblEmergency.Text = "紧急停机 " + emergency;
            lblFault.Text = "故障 " + fault;
            lblWarning.Text = "警告 " + warning;
            lblInfo.Text = "提示 " + info;
        }

        /// <summary>状态条右侧：PLC 状态 + 说明条目数 + 刷新时间</summary>
        private void UpdatePlcState()
        {
            if (lblPlcState == null || lblPlcState.IsDisposed) return;

            bool connected = S7PlcHelper.IsConnected();

            lblPlcState.Text = string.Format("{0} · 报警点 {1} 个 · 更新 {2}",
                connected ? "PLC 已连接" : "PLC 未连接",
                _definitions.Count,
                _lastRefresh == DateTime.MinValue ? "—" : _lastRefresh.ToString("HH:mm:ss"));

            lblPlcState.ForeColor = connected ? Color.FromArgb(22, 128, 61) : Color.FromArgb(176, 122, 0);
        }

        /// <summary>底部汇总：当前显示条数 / 过滤条件 / 最久未恢复时长</summary>
        private void UpdateSummary()
        {
            if (lblSummary == null || lblSummary.IsDisposed) return;

            int longest = 0;
            DateTime now = DateTime.Now;

            foreach (Alarm alarm in _openAlarms)
            {
                DateTime start;
                if (!DateTime.TryParseExact(alarm.AlarmTime, TimeFormat, null,
                    System.Globalization.DateTimeStyles.None, out start)) continue;

                int seconds = (int)Math.Max(0, (now - start).TotalSeconds);
                if (seconds > longest) longest = seconds;
            }

            lblSummary.Text = string.Format("显示 {0} / 未恢复 {1} 条 · 最久 {2} 分钟 · {3}",
                _view.Count, _openAlarms.Count, longest / 60,
                string.IsNullOrEmpty(_groupKey) ? "全部分类" : "分类：" + _groupKey);
            lblSummary.ForeColor = _openAlarms.Count > 0
                ? Color.FromArgb(192, 0, 0)
                : Color.FromArgb(144, 147, 153);
        }

        private static string LevelText(int level)
        {
            try
            {
                return ((AlarmSeverity)level).ToText();
            }
            catch
            {
                return level.ToString();
            }
        }

        private static string SourceText(int source)
        {
            try
            {
                return ((AlarmSource)source).ToText();
            }
            catch
            {
                return source.ToString();
            }
        }

        private static string StatusText(int status)
        {
            try
            {
                return ((AlarmStatus)status).ToText();
            }
            catch
            {
                return status.ToString();
            }
        }

        private static Color LevelColor(int level)
        {
            switch (level)
            {
                case (int)AlarmSeverity.Info: return Color.FromArgb(28, 78, 156);
                case (int)AlarmSeverity.Warning: return Color.FromArgb(176, 122, 0);
                case (int)AlarmSeverity.Fault: return Color.FromArgb(196, 78, 0);
                case (int)AlarmSeverity.Emergency: return Color.FromArgb(192, 0, 0);
                default: return Color.FromArgb(48, 49, 51);
            }
        }

        private static string CurrentUserName()
        {
            try
            {
                string name = Environment.UserName;
                return string.IsNullOrWhiteSpace(name) ? "unknown" : name;
            }
            catch
            {
                return "unknown";
            }
        }

        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                OperateLog log = new OperateLog();
                log.UserId = 0;
                log.UserName = Cut(CurrentUserName(), 50);
                log.Module = Cut(ModuleName, 50);
                log.Action = Cut(action, 100);
                log.Content = Cut(content, 500);
                log.TargetId = targetId;
                log.Result = result;
                log.IpAddress = string.Empty;
                log.CreateTime = DateTime.Now.ToString(TimeFormat);

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "写操作日志失败（当前报警）", LogCategory);
            }
        }

        private void SafeInvoke(Action action)
        {
            if (action == null) return;
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "回到 UI 线程失败（当前报警）", LogCategory);
                }

                return;
            }

            action();
        }

        private void SetStatus(string text, bool ok)
        {
            if (lblState == null || lblState.IsDisposed) return;

            lblState.Text = string.IsNullOrEmpty(text) ? "就绪" : text;
            lblState.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        private static string Cut(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (maxLength <= 0 || value.Length <= maxLength) return value;

            return value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "当前报警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            MessageBox.Show(this, message, "当前报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
