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
using Newtonsoft.Json.Linq;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.AlarmPages
{
    /// <summary>
    /// 报警 TOP10（报警 TOP10：按发生次数排序的高频报警，用于定位顽固故障。页的“报警TOP10”按钮）：
    /// - 排行：统计区间内按「发生次数」或「累计持续时长」聚合，取前 10 条，左侧自绘成条形榜（名次 / 报警码 / 次数 / 占比条）；
    /// - 过滤：时间区间（近 7 / 30 / 90 天、全部）、设备、等级、机台部位、关键字；
    /// - 明细：点某一条看机台部位、PLC 地址、现象 / 原因 / 处理步骤 / 备件 / 安全注意（来自 tb_alarm_guide），
    ///        并列出该报警码的全部历史记录（tb_alarm，最多 200 条）；
    /// - 顽固故障提示：次数多且仍有未恢复、或集中在单一部位时给出排查建议；
    /// - PLC：读 AlarmMap.json 描述的 DB 块，位报警 / 数值越限判定 + delaySec 防抖，自动生成与恢复 tb_alarm 记录，排行随之变化；
    /// - 留痕：刷新 / 导出 / 读 PLC 等本页动作写 tb_operate_log，文件日志落 Logs\AlarmTop10；
    /// - 持久化：统计口径直接来自 3.db 的 tb_alarm，不做二次缓存表，重启程序后结果一致。
    ///
    /// 代码分成两个文件：
    ///   - Top10AlarmsUC.Designer.cs：设计代码，只有控件声明 / 位置 / 属性，可直接用 VS 设计器拖动；
    ///   - 本文件：逻辑代码，构造函数、事件处理、数据查询、校验都写在这里。
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class Top10AlarmsUC : SubPageBase
    {
        #region 常量与字段

        /// <summary>写操作日志时的模块名</summary>
        private const string ModuleName = "报警TOP10";

        /// <summary>文件日志分类（Logs\AlarmTop10）</summary>
        private const string LogCategory = "AlarmTop10";

        /// <summary>时间字符串格式</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>报警映射表</summary>
        private const string AlarmMapFileName = "AlarmMap.json";

        /// <summary>单次统计最多取的报警条数（防止库太大拖慢界面）</summary>
        private const int MaxRows = 5000;

        /// <summary>历史列表最多显示的条数</summary>
        private const int MaxHistoryRows = 200;

        /// <summary>排行榜取前 N 名</summary>
        private const int TopCount = 10;

        /// <summary>读 PLC 时允许的最大块长度</summary>
        private const int MaxReadBytes = 512;

        private const string AllText = "全部";
        private const string UnknownPart = "未分类";

        /// <summary>一条排行项（同一报警码的聚合结果）</summary>
        private class TopItem
        {
            public int Rank;
            public string Code;
            public string Name;
            public int Level;
            public int Count;          // 发生次数
            public int TotalSec;       // 累计持续秒数
            public int OpenCount;      // 仍未恢复的条数
            public string FirstTime;
            public string LastTime;
            public string Part;        // 机台部位
            public List<string> Devices = new List<string>();
        }

        /// <summary>PLC 报警点定义（来自 AlarmMap.json）</summary>
        private class AlarmDef
        {
            public string Code;
            public string Name;
            public int Level;
            public int Source;
            public int Db;
            public int StartByte;
            public int Bit;
            public string DataType;   // Bool / Int16 / Int32 / Float
            public bool HasUpper;
            public bool HasLower;
            public double Upper;
            public double Lower;
            public string Unit;
            public int DelaySec;
            public double Scale = 1.0;
            public double Offset;
            public string Description;

            public int ByteLength
            {
                get
                {
                    if (DataType == "Float" || DataType == "Int32") return 4;
                    if (DataType == "Int16") return 2;
                    return 1;
                }
            }

            public string AddressText
            {
                get
                {
                    if (DataType == "Bool") return string.Format("DB{0}.DBX{1}.{2}", Db, StartByte, Bit);
                    if (DataType == "Int16") return string.Format("DB{0}.DBW{1}", Db, StartByte);
                    return string.Format("DB{0}.DBD{1}", Db, StartByte);
                }
            }
        }

        /// <summary>PLC 一轮采样结果</summary>
        private class PlcSnapshot
        {
            public bool Connected;
            public string Error;
            public Dictionary<int, byte[]> Blocks = new Dictionary<int, byte[]>();
        }

        /// <summary>统计区间内的原始报警记录</summary>
        private List<Alarm> _alarms = new List<Alarm>();

        /// <summary>处理说明库（报警码 → 说明）</summary>
        private readonly Dictionary<string, AlarmGuide> _guides = new Dictionary<string, AlarmGuide>();

        /// <summary>设备 Id → 名称</summary>
        private readonly Dictionary<int, string> _devices = new Dictionary<int, string>();

        /// <summary>排行结果（已过滤、已排序、已截断到 Top10）</summary>
        private List<TopItem> _items = new List<TopItem>();

        /// <summary>过滤前的全部聚合项（用于部位下拉与命中数统计）</summary>
        private List<TopItem> _allItems = new List<TopItem>();

        private string _selectedCode = string.Empty;

        private bool _updating;

        // PLC 采集相关
        private readonly List<AlarmDef> _defs = new List<AlarmDef>();
        private int _statusDb = 101;
        private int _readBytes = 64;
        private int _pollMs = 1000;
        private bool _syncing;
        private DateTime _lastSync = DateTime.MinValue;

        /// <summary>未恢复报警：报警码 → 记录 Id（采集前从库里载入，重启后也能正确回填恢复）</summary>
        private readonly Dictionary<string, int> _openIds = new Dictionary<string, int>();

        /// <summary>delaySec 防抖：报警码 → 条件首次成立的时刻</summary>
        private readonly Dictionary<string, DateTime> _pending = new Dictionary<string, DateTime>();

        private readonly Dictionary<string, DateTime> _openTime = new Dictionary<string, DateTime>();

        // 排行榜自绘用的字体（缓存在字段里，避免每次重绘都新建 GDI 对象）
        private Font _fontTitle;
        private Font _fontSub;
        private Font _fontBadge;

        #endregion

        public Top10AlarmsUC()
        {
            InitializeComponent();
        }

        #region 生命周期

        /// <summary>首次显示：初始化下拉 / 表格列 / 事件 / 说明库 / 映射表（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            try
            {
                InitCombos();
                InitGrid();
                WireEvents();
                LoadDevices();
                LoadGuides();
                LoadAlarmMap();
                RefreshAll(false);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "初始化报警 TOP10 页失败", LogCategory);
                SetStatus("初始化失败：" + ex.Message, false);
            }
        }

        /// <summary>每次显示：重新统计一遍（别的页面可能刚生成过报警）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            try
            {
                RefreshAll(true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "刷新报警 TOP10 页失败", LogCategory);
            }
        }

        /// <summary>页面切走时停定时器</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (timerRefresh == null) return;

            if (!Visible) timerRefresh.Stop();
            else if (chkAuto != null && chkAuto.Checked) timerRefresh.Start();
        }

        #endregion

        #region 初始化

        private void InitCombos()
        {
            _updating = true;
            try
            {
                cboRange.Items.Clear();
                cboRange.Items.Add("近 7 天");
                cboRange.Items.Add("近 30 天");
                cboRange.Items.Add("近 90 天");
                cboRange.Items.Add(AllText);
                cboRange.SelectedIndex = 1;

                cboLevel.Items.Clear();
                cboLevel.Items.Add("全部等级");
                cboLevel.Items.Add("紧急停机");
                cboLevel.Items.Add("故障");
                cboLevel.Items.Add("警告");
                cboLevel.Items.Add("提示");
                cboLevel.SelectedIndex = 0;

                cboRank.Items.Clear();
                cboRank.Items.Add("按发生次数");
                cboRank.Items.Add("按累计时长");
                cboRank.SelectedIndex = 0;

                cboDevice.Items.Clear();
                cboDevice.Items.Add("全部设备");
                cboDevice.SelectedIndex = 0;

                cboPart.Items.Clear();
                cboPart.Items.Add("全部部位");
                cboPart.SelectedIndex = 0;

                numInterval.Value = 30;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>历史记录表格列</summary>
        private void InitGrid()
        {
            dgvHistory.Columns.Clear();
            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.EnableHeadersVisualStyles = false;

            // 打开双缓冲，滚动时不闪、表头与行顺序也更稳定
            try
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(dgvHistory, true, null);
            }
            catch
            {
                // 拿不到就算了，只是观感差异
            }

            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(48, 49, 51);
            dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(213, 232, 255);
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(48, 49, 51);
            dgvHistory.GridColor = Color.FromArgb(230, 233, 238);

            AddColumn("cTime", "触发时间", 132);
            AddColumn("cDevice", "设备", 110);
            AddColumn("cLevel", "等级", 58);
            AddColumn("cStatus", "状态", 72);
            AddColumn("cDuration", "持续", 78);
            AddColumn("cUser", "确认人", 92);
            AddColumnFill("cHandle", "处理方式 / 说明");
        }

        private void AddColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.Width = width;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvHistory.Columns.Add(column);
        }

        private void AddColumnFill(string name, string header)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.MinimumWidth = 180;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvHistory.Columns.Add(column);
        }

        private void WireEvents()
        {
            txtFind.TextChanged += TxtFind_TextChanged;
            txtFind.KeyDown += TxtFind_KeyDown;
            cboRange.SelectedIndexChanged += Filter_Changed;
            cboDevice.SelectedIndexChanged += Filter_Changed;
            cboLevel.SelectedIndexChanged += Filter_Changed;
            cboPart.SelectedIndexChanged += Filter_Changed;
            cboRank.SelectedIndexChanged += Filter_Changed;

            lstTop.DrawItem += LstTop_DrawItem;
            lstTop.SelectedIndexChanged += LstTop_SelectedIndexChanged;

            dgvHistory.CellFormatting += DgvHistory_CellFormatting;

            btnRefresh.Click += BtnRefresh_Click;
            btnSyncPlc.Click += BtnSyncPlc_Click;
            btnCopy.Click += BtnCopy_Click;
            btnExport.Click += BtnExport_Click;
            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;
            timerRefresh.Tick += TimerRefresh_Tick;

            toolTip1.SetToolTip(txtFind, "模糊匹配：报警码 / 名称 / 机台部位 / 设备");
            toolTip1.SetToolTip(cboRank, "次数=发生了多少次；时长=累计持续多久，后者更适合抓“停得久”的故障");
            toolTip1.SetToolTip(btnSyncPlc, "按 AlarmMap.json 读 PLC 的 DB 块，生成 / 恢复报警记录，排行随之变化");
        }

        /// <summary>设备台账（Id → 名称），用于把报警上的 DeviceId 显示成设备名</summary>
        private void LoadDevices()
        {
            _devices.Clear();

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<Device> list = FreeSQLHelper.GetList<Device>(null);
                foreach (Device device in list)
                {
                    if (device == null) continue;
                    _devices[device.Id] = device.DeviceName;
                }

                _updating = true;
                try
                {
                    string current = cboDevice.SelectedItem == null ? "全部设备" : cboDevice.SelectedItem.ToString();

                    cboDevice.Items.Clear();
                    cboDevice.Items.Add("全部设备");
                    foreach (KeyValuePair<int, string> item in _devices.OrderBy(d => d.Key))
                    {
                        if (string.IsNullOrWhiteSpace(item.Value)) continue;
                        cboDevice.Items.Add(item.Value);
                    }

                    int index = cboDevice.Items.IndexOf(current);
                    cboDevice.SelectedIndex = index < 0 ? 0 : index;
                }
                finally
                {
                    _updating = false;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取设备台账失败（TOP10）", LogCategory);
            }
        }

        /// <summary>处理说明库：部位、现象、原因、处理步骤、备件、安全注意</summary>
        private void LoadGuides()
        {
            _guides.Clear();

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<AlarmGuide> list = FreeSQLHelper.GetList<AlarmGuide>(null);
                foreach (AlarmGuide guide in list)
                {
                    if (guide == null || string.IsNullOrWhiteSpace(guide.AlarmCode)) continue;
                    _guides[guide.AlarmCode.Trim()] = guide;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取报警说明失败（TOP10）", LogCategory);
            }
        }

        /// <summary>读取报警映射表，用于读 PLC 生成报警</summary>
        private void LoadAlarmMap()
        {
            _defs.Clear();

            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AlarmMapFileName);
            if (!File.Exists(file))
            {
                LogHelper.Warn("未找到 " + AlarmMapFileName + "，本页只能查历史，不能读 PLC 生成报警", LogCategory);
                return;
            }

            try
            {
                JObject root = JObject.Parse(File.ReadAllText(file));

                _statusDb = root["statusDb"] == null ? 101 : (int)root["statusDb"];
                _readBytes = root["readBytes"] == null ? 64 : (int)root["readBytes"];
                _pollMs = root["pollMs"] == null ? 1000 : (int)root["pollMs"];
                if (_readBytes < 8) _readBytes = 64;
                if (_readBytes > MaxReadBytes) _readBytes = MaxReadBytes;

                JArray alarms = root["alarms"] as JArray;
                if (alarms != null)
                {
                    foreach (JToken token in alarms)
                    {
                        AlarmDef def = new AlarmDef();
                        def.Code = (string)token["code"];
                        def.Name = (string)token["name"];
                        def.Level = token["level"] == null ? 2 : (int)token["level"];
                        def.Source = token["source"] == null ? 1 : (int)token["source"];
                        def.Db = token["db"] == null ? _statusDb : (int)token["db"];
                        def.StartByte = token["startByte"] == null ? 0 : (int)token["startByte"];
                        def.Bit = token["bit"] == null ? 0 : (int)token["bit"];
                        def.DataType = ((string)token["type"] ?? "Bool").Trim();
                        def.Unit = (string)token["unit"] ?? string.Empty;
                        def.DelaySec = token["delaySec"] == null ? 0 : (int)token["delaySec"];
                        def.Description = (string)token["description"];

                        if (token["upper"] != null && token["upper"].Type != JTokenType.Null)
                        {
                            def.HasUpper = true;
                            def.Upper = (double)token["upper"];
                        }

                        if (token["lower"] != null && token["lower"].Type != JTokenType.Null)
                        {
                            def.HasLower = true;
                            def.Lower = (double)token["lower"];
                        }

                        if (token["scale"] != null && token["scale"].Type != JTokenType.Null)
                            def.Scale = (double)token["scale"];
                        if (token["offset"] != null && token["offset"].Type != JTokenType.Null)
                            def.Offset = (double)token["offset"];

                        if (string.IsNullOrWhiteSpace(def.Code)) continue;

                        _defs.Add(def);
                    }
                }

                LogHelper.Info(string.Format("报警映射表已加载（TOP10）：{0} 个报警点，状态块 DB{1}",
                    _defs.Count, _statusDb), LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取报警映射表失败（TOP10）", LogCategory);
            }
        }

        #endregion

        #region 统计与展示

        /// <summary>刷新：查库 → 聚合 → 排序取 TOP10 → 刷左侧榜 / 右侧说明与历史</summary>
        private void RefreshAll(bool keepSelection)
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                _alarms.Clear();
                _allItems.Clear();
                _items.Clear();
                RenderList();
                ShowEmptyDetail();
                SetStatus("数据库未就绪，无法统计报警排行。", false);
                return;
            }

            try
            {
                string start = RangeStart();
                int deviceId = SelectedDeviceId();

                ISelect<Alarm> sel = FreeSQLHelper.Select<Alarm>();
                if (!string.IsNullOrEmpty(start)) sel = sel.Where(a => a.AlarmTime.CompareTo(start) >= 0);
                if (deviceId > 0) sel = sel.Where(a => a.DeviceId == deviceId);

                _alarms = sel.OrderByDescending(a => a.AlarmTime).Limit(MaxRows).ToList();

                BuildRanking();
                RefreshPartOptions();
                ApplyFilter(keepSelection);

                _lastSync = DateTime.Now;
                SetStatus(string.Format("已统计 {0} 条报警记录（{1}）", _alarms.Count, RangeText()), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "统计报警排行失败", LogCategory);
                SetStatus("统计失败：" + ex.Message, false);
            }
        }

        /// <summary>按报警码聚合：次数、累计时长、未恢复数、首末时间、部位、涉及设备</summary>
        private void BuildRanking()
        {
            Dictionary<string, TopItem> map = new Dictionary<string, TopItem>();

            foreach (Alarm alarm in _alarms)
            {
                if (alarm == null) continue;

                string code = string.IsNullOrWhiteSpace(alarm.AlarmCode) ? "(无代码)" : alarm.AlarmCode.Trim();

                TopItem item;
                if (!map.TryGetValue(code, out item))
                {
                    item = new TopItem();
                    item.Code = code;
                    item.Name = alarm.AlarmName;
                    item.Level = alarm.AlarmLevel;
                    item.Part = PartOf(code);
                    item.FirstTime = alarm.AlarmTime;
                    map[code] = item;
                }

                item.Count++;

                if (alarm.DurationSec > 0) item.TotalSec += alarm.DurationSec;
                else if (alarm.Status == (int)AlarmStatus.Unrecovered) item.TotalSec += ElapsedSeconds(alarm.AlarmTime);

                if (alarm.Status == (int)AlarmStatus.Unrecovered) item.OpenCount++;

                if (string.IsNullOrWhiteSpace(item.Name) && !string.IsNullOrWhiteSpace(alarm.AlarmName))
                    item.Name = alarm.AlarmName;

                if (alarm.AlarmLevel > item.Level) item.Level = alarm.AlarmLevel;

                if (CompareTime(alarm.AlarmTime, item.FirstTime) < 0) item.FirstTime = alarm.AlarmTime;
                if (CompareTime(alarm.AlarmTime, item.LastTime) > 0) item.LastTime = alarm.AlarmTime;

                string device = DeviceNameOf(alarm.DeviceId);
                if (!string.IsNullOrWhiteSpace(device) && !item.Devices.Contains(device)) item.Devices.Add(device);
            }

            List<TopItem> all = new List<TopItem>(map.Values);

            // 排序：次数（次数相同看时长，再相同看最近发生时间）
            if (cboRank.SelectedIndex == 1)
                all = all.OrderByDescending(i => i.TotalSec).ThenByDescending(i => i.Count).ThenByDescending(i => i.LastTime).ToList();
            else
                all = all.OrderByDescending(i => i.Count).ThenByDescending(i => i.TotalSec).ThenByDescending(i => i.LastTime).ToList();

            for (int i = 0; i < all.Count; i++) all[i].Rank = i + 1;

            _allItems = all;
        }

        /// <summary>部位下拉按当前数据补全</summary>
        private void RefreshPartOptions()
        {
            _updating = true;
            try
            {
                string current = cboPart.SelectedItem == null ? "全部部位" : cboPart.SelectedItem.ToString();

                List<string> parts = _allItems.Select(i => i.Part)
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Distinct()
                    .OrderBy(p => p)
                    .ToList();

                cboPart.Items.Clear();
                cboPart.Items.Add("全部部位");
                foreach (string part in parts) cboPart.Items.Add(part);

                int index = cboPart.Items.IndexOf(current);
                cboPart.SelectedIndex = index < 0 ? 0 : index;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>内存过滤（关键字 / 等级 / 部位）→ 取前 10 → 刷界面</summary>
        private void ApplyFilter(bool keepSelection)
        {
            string keyword = txtFind.Text.Trim();
            int level = SelectedLevel();
            string part = cboPart.SelectedIndex <= 0 ? null : cboPart.SelectedItem.ToString();

            List<TopItem> filtered = new List<TopItem>();

            foreach (TopItem item in _allItems)
            {
                if (level > 0 && item.Level != level) continue;
                if (!string.IsNullOrEmpty(part) && item.Part != part) continue;
                if (keyword.Length > 0 && !Match(item, keyword)) continue;

                filtered.Add(item);
            }

            _items = filtered.Take(TopCount).ToList();

            if (!string.IsNullOrEmpty(_selectedCode))
            {
                bool exists = _items.Any(i => i.Code == _selectedCode);
                if (!exists && !keepSelection) _selectedCode = string.Empty;
            }

            RenderList();
            UpdateStats();
            UpdatePlcState();

            if (_items.Count > 0)
            {
                int index = _items.FindIndex(i => i.Code == _selectedCode);
                if (index < 0) index = 0;

                lstTop.SelectedIndex = index;
            }
            else
            {
                _selectedCode = string.Empty;
                ShowEmptyDetail();
                dgvHistory.Rows.Clear();
            }

            UpdateSummary();
        }

        private static bool Match(TopItem item, string keyword)
        {
            if (!string.IsNullOrEmpty(item.Code) && item.Code.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (!string.IsNullOrEmpty(item.Name) && item.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (!string.IsNullOrEmpty(item.Part) && item.Part.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) return true;

            foreach (string device in item.Devices)
            {
                if (!string.IsNullOrEmpty(device) && device.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }

            return false;
        }

        /// <summary>刷左侧排行榜（重设 Items 后会触发 SelectedIndexChanged，用 _updating 挡住重复渲染）</summary>
        private void RenderList()
        {
            _updating = true;
            try
            {
                lstTop.Items.Clear();
                foreach (TopItem item in _items) lstTop.Items.Add(item);
            }
            finally
            {
                _updating = false;
            }

            lblTopHead.Text = cboRank.SelectedIndex == 1
                ? "高频报警 TOP10（按累计时长）"
                : "高频报警 TOP10（按发生次数）";
        }

        /// <summary>排行榜自绘：名次徽标 + 报警码/名称 + 次数/时长 + 占比条</summary>
        private void LstTop_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstTop.Items.Count) return;

            TopItem item = lstTop.Items[e.Index] as TopItem;
            if (item == null) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Rectangle bounds = e.Bounds;

            if (_fontTitle == null) _fontTitle = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            if (_fontSub == null) _fontSub = new Font("微软雅黑", 8.5F);
            if (_fontBadge == null) _fontBadge = new Font("微软雅黑", 10F, FontStyle.Bold);

            using (SolidBrush back = new SolidBrush(selected ? Color.FromArgb(213, 232, 255) : lstTop.BackColor))
            {
                e.Graphics.FillRectangle(back, bounds);
            }

            // 名次徽标（前三名用醒目色）
            Color badge = item.Rank == 1 ? Color.FromArgb(192, 0, 0)
                : (item.Rank == 2 ? Color.FromArgb(196, 78, 0)
                : (item.Rank == 3 ? Color.FromArgb(176, 122, 0) : Color.FromArgb(96, 98, 102)));

            Rectangle badgeRect = new Rectangle(bounds.X + 8, bounds.Y + 8, 26, 26);
            using (SolidBrush brush = new SolidBrush(badge))
            {
                e.Graphics.FillRectangle(brush, badgeRect);
            }

            TextRenderer.DrawText(e.Graphics, item.Rank.ToString(), _fontBadge,
                badgeRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // 第一行：报警码 + 名称
            Rectangle titleRect = new Rectangle(bounds.X + 42, bounds.Y + 4, bounds.Width - 150, 22);
            TextRenderer.DrawText(e.Graphics, item.Code + "  " + Nvl(item.Name), _fontTitle,
                titleRect, LevelColor(item.Level),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // 右上角：次数 / 时长
            string valueText = cboRank.SelectedIndex == 1
                ? FormatDuration(item.TotalSec)
                : item.Count + " 次";

            Rectangle valueRect = new Rectangle(bounds.Right - 104, bounds.Y + 4, 92, 22);
            TextRenderer.DrawText(e.Graphics, valueText, _fontTitle,
                valueRect, item.Count > 0 ? Color.FromArgb(48, 49, 51) : Color.Gray,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            // 第二行：部位 + 设备
            string sub = item.Part + (item.Devices.Count > 0 ? " · " + string.Join("/", item.Devices.ToArray()) : string.Empty);
            if (item.OpenCount > 0) sub += " · 未恢复 " + item.OpenCount;

            Rectangle subRect = new Rectangle(bounds.X + 42, bounds.Y + 24, bounds.Width - 150, 18);
            TextRenderer.DrawText(e.Graphics, sub, _fontSub,
                subRect, item.OpenCount > 0 ? Color.FromArgb(192, 0, 0) : Color.FromArgb(120, 123, 128),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // 占比条：以当前榜单最大值（次数或时长）为满格
            int maxValue = 1;
            foreach (TopItem other in _items)
            {
                int value = cboRank.SelectedIndex == 1 ? other.TotalSec : other.Count;
                if (value > maxValue) maxValue = value;
            }

            int own = cboRank.SelectedIndex == 1 ? item.TotalSec : item.Count;
            int barWidth = (int)Math.Round((bounds.Width - 56) * (Math.Min(own, maxValue) / (double)Math.Max(1, maxValue)));

            Rectangle barBack = new Rectangle(bounds.X + 42, bounds.Bottom - 12, bounds.Width - 56, 6);
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(232, 235, 240)))
            {
                e.Graphics.FillRectangle(brush, barBack);
            }

            if (barWidth > 0)
            {
                using (SolidBrush brush = new SolidBrush(selected ? Color.FromArgb(28, 78, 156) : badge))
                {
                    e.Graphics.FillRectangle(brush, new Rectangle(barBack.X, barBack.Y, barWidth, barBack.Height));
                }
            }

            if (selected)
            {
                using (Pen pen = new Pen(Color.FromArgb(190, 210, 235)))
                {
                    e.Graphics.DrawLine(pen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
                }
            }
        }

        private void LstTop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            TopItem item = lstTop.SelectedItem as TopItem;
            if (item == null) return;

            _selectedCode = item.Code;
            ShowDetail(item);
            LoadHistory(item.Code);
            UpdateSummary();
        }

        /// <summary>右侧说明：排行数字 + 机台部位 + 现象/原因/步骤/备件/安全注意 + 顽固故障提示</summary>
        private void ShowDetail(TopItem item)
        {
            AlarmGuide guide;
            _guides.TryGetValue(item.Code, out guide);

            lblDetailTitle.Text = string.Format("No.{0}  {1}  {2}（{3} 次）",
                item.Rank, item.Code, Nvl(item.Name), item.Count);
            lblDetailTitle.ForeColor = LevelColor(item.Level);

            int totalCount = _alarms.Count;
            double share = totalCount > 0 ? item.Count * 100.0 / totalCount : 0;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("【排行数据】");
            sb.AppendLine(string.Format("发生次数：{0} 次    占本区间报警 {1:0.0}%    累计持续：{2}    未恢复：{3} 条",
                item.Count, share, FormatDuration(item.TotalSec), item.OpenCount));
            sb.AppendLine(string.Format("首次发生：{0}    最近发生：{1}", Nvl(item.FirstTime), Nvl(item.LastTime)));
            sb.AppendLine(string.Format("机台部位：{0}    涉及设备：{1}",
                Nvl(item.Part),
                item.Devices.Count == 0 ? "未绑定设备" : string.Join(" / ", item.Devices.ToArray())));

            if (guide != null)
            {
                sb.AppendLine();
                sb.AppendLine("【处理说明】");
                sb.AppendLine(string.Format("PLC 地址：{0}    分类：{1}",
                    string.IsNullOrWhiteSpace(guide.PlcAddress) ? "—" : guide.PlcAddress,
                    Nvl(guide.Category)));
                if (!string.IsNullOrWhiteSpace(guide.Symptom)) sb.AppendLine("现象：" + guide.Symptom);
                if (!string.IsNullOrWhiteSpace(guide.Cause)) sb.AppendLine("原因：" + guide.Cause);
                if (!string.IsNullOrWhiteSpace(guide.Steps)) sb.AppendLine("处理步骤：" + Environment.NewLine + guide.Steps);
                if (!string.IsNullOrWhiteSpace(guide.SparePart)) sb.AppendLine("常用备件：" + guide.SparePart);
                if (!string.IsNullOrWhiteSpace(guide.SafetyNote)) sb.AppendLine("安全注意：" + guide.SafetyNote);
            }
            else
            {
                sb.AppendLine();
                sb.AppendLine("【处理说明】");
                sb.AppendLine("该报警码还没有处理说明，可到「报警导航」页补充部位、原因与处理步骤，之后这里会自动带出来。");
            }

            sb.AppendLine();
            sb.AppendLine("【顽固故障提示】");
            sb.AppendLine(BuildAdvice(item, guide));
            sb.AppendLine("（下方列出了该报警码的全部历史记录，共 " + item.Count + " 条，最多显示 " + MaxHistoryRows + " 条）");

            txtDetail.Text = sb.ToString();
            txtDetail.SelectionStart = 0;
            txtDetail.ScrollToCaret();
        }

        /// <summary>按次数 / 未恢复 / 部位集中度给一句排查建议</summary>
        private static string BuildAdvice(TopItem item, AlarmGuide guide)
        {
            if (item.Count >= 5 && item.OpenCount > 0)
                return "反复发生且仍有未恢复记录：优先检查该部位的传感器/接线是否松动、气路是否泄漏、参数是否被改；" +
                       "确认后到「当前报警」页做确认闭环，避免重复计数。";

            if (item.Count >= 5)
                return "区间内反复出现（≥5 次）：建议做成定期点检项，记录每次处理方式，观察是否与班次、配方或环境温度相关。";

            if (item.OpenCount > 0)
                return "存在未恢复记录：先确认现场条件是否已解除，再核对 PLC 对应位/数值是否已复位。";

            if (item.TotalSec >= 1800)
                return "单次持续时间较长：重点看停机影响，建议评估备件储备与响应时间。";

            if (guide == null)
                return "次数不多，但缺处理说明，建议补一条说明，方便后续值班人员直接照做。";

            return "发生频次不高，按处理说明正常处置即可。";
        }

        private void ShowEmptyDetail()
        {
            lblDetailTitle.Text = "没有匹配的报警";
            lblDetailTitle.ForeColor = Color.FromArgb(144, 147, 153);
            txtDetail.Text = "当前筛选条件下没有报警记录。" + Environment.NewLine + Environment.NewLine +
                             "可以：放宽统计区间（改成「近 90 天」或「全部」）、清空查找关键字、" +
                             "把设备 / 等级 / 部位切回「全部」，或点「读PLC生成报警」采集一次。";
        }

        /// <summary>历史列表：该报警码的全部记录（不限区间，最多 200 条）</summary>
        private void LoadHistory(string code)
        {
            dgvHistory.SuspendLayout();
            dgvHistory.Rows.Clear();

            try
            {
                if (string.IsNullOrEmpty(code) || !FreeSQLHelper.IsInitialized) return;

                List<Alarm> list = FreeSQLHelper.Select<Alarm>()
                    .Where(a => a.AlarmCode == code)
                    .OrderByDescending(a => a.AlarmTime)
                    .Limit(MaxHistoryRows)
                    .ToList();

                foreach (Alarm alarm in list)
                {
                    string duration = alarm.DurationSec > 0
                        ? FormatDuration(alarm.DurationSec)
                        : (alarm.Status == (int)AlarmStatus.Unrecovered ? "已 " + FormatDuration(ElapsedSeconds(alarm.AlarmTime)) : "—");

                    int index = dgvHistory.Rows.Add(
                        alarm.AlarmTime,
                        DeviceNameOf(alarm.DeviceId),
                        LevelText(alarm.AlarmLevel),
                        StatusText(alarm.Status),
                        duration,
                        string.IsNullOrWhiteSpace(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                        string.IsNullOrWhiteSpace(alarm.HandleMethod) ? Nvl(alarm.Description) : alarm.HandleMethod);

                    dgvHistory.Rows[index].Tag = alarm;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取报警历史失败（TOP10）：" + code, LogCategory);
            }
            finally
            {
                dgvHistory.ResumeLayout();
            }
        }

        /// <summary>状态列着色：未恢复红、已恢复灰、已确认绿</summary>
        private void DgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHistory.Rows.Count) return;

            Alarm alarm = dgvHistory.Rows[e.RowIndex].Tag as Alarm;
            if (alarm == null) return;

            string column = dgvHistory.Columns[e.ColumnIndex].Name;

            if (column == "cLevel")
            {
                e.CellStyle.ForeColor = LevelColor(alarm.AlarmLevel);
            }
            else if (column == "cStatus")
            {
                if (alarm.Status == (int)AlarmStatus.Unrecovered) e.CellStyle.ForeColor = Color.FromArgb(192, 0, 0);
                else if (alarm.Status == (int)AlarmStatus.Confirmed) e.CellStyle.ForeColor = Color.FromArgb(22, 128, 61);
                else e.CellStyle.ForeColor = Color.FromArgb(120, 123, 128);
            }
        }

        #endregion

        #region 统计条 / 状态条

        private void UpdateStats()
        {
            int total = _alarms.Count;
            int kinds = _allItems.Count;

            lblTotal.Text = "区间报警 " + total + " 次";
            lblTotal.ForeColor = total > 0 ? Color.FromArgb(192, 0, 0) : Color.FromArgb(22, 128, 61);

            lblKinds.Text = "涉及报警码 " + kinds + " 种";

            if (_allItems.Count > 0)
            {
                TopItem first = _allItems[0];
                lblTop1.Text = string.Format("最高频：{0} {1}（{2} 次）", first.Code, Nvl(first.Name), first.Count);
            }
            else
            {
                lblTop1.Text = "最高频：—";
            }

            double days = RangeDays();
            lblAvg.Text = string.Format("日均 {0:0.0} 次", days > 0 ? total / days : 0);
        }

        private void UpdatePlcState()
        {
            if (lblPlcState == null || lblPlcState.IsDisposed) return;

            bool connected = S7PlcHelper.IsConnected();

            lblPlcState.Text = string.Format("{0} · 报警点 {1} 个 · 采集 {2}",
                connected ? "PLC 已连接" : "PLC 未连接",
                _defs.Count,
                _lastSync == DateTime.MinValue ? "—" : _lastSync.ToString("HH:mm:ss"));

            lblPlcState.ForeColor = connected ? Color.FromArgb(22, 128, 61) : Color.FromArgb(176, 122, 0);
        }

        private void UpdateSummary()
        {
            if (lblSummary == null || lblSummary.IsDisposed) return;

            lblSummary.Text = string.Format("显示 TOP{0} / 命中 {1} 种 / 区间 {2} 条 · {3}",
                _items.Count, _allItems.Count, _alarms.Count, RangeText());
            lblSummary.ForeColor = _items.Count == 0
                ? Color.FromArgb(192, 0, 0)
                : Color.FromArgb(144, 147, 153);
        }

        private void SetStatus(string text, bool ok)
        {
            if (lblState == null || lblState.IsDisposed) return;

            lblState.Text = string.IsNullOrEmpty(text) ? "就绪" : text;
            lblState.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        #endregion

        #region 事件：查询条件

        private void TxtFind_TextChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            ApplyFilter(true);
        }

        private void TxtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            RefreshAll(true);
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_updating) return;

            // 区间 / 设备影响查库；等级 / 部位 / 排序只影响内存过滤，这里统一重算一遍最省心
            RefreshAll(true);
        }

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                timerRefresh.Interval = (int)numInterval.Value * 1000;
                timerRefresh.Start();
                SetStatus("已开启自动刷新，每 " + numInterval.Value + " 秒重统计一次", true);
            }
            else
            {
                timerRefresh.Stop();
                SetStatus("已关闭自动刷新", true);
            }
        }

        private void NumInterval_ValueChanged(object sender, EventArgs e)
        {
            timerRefresh.Interval = (int)numInterval.Value * 1000;
        }

        private void TimerRefresh_Tick(object sender, EventArgs e)
        {
            if (!Visible) return;

            RefreshAll(true);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll(true);
            WriteOperateLog("查看排行", "刷新报警 TOP10（" + RangeText() + "）", 0, true);
        }

        #endregion

        #region 复制 / 导出

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                Warn("当前没有可复制的排行数据。");
                return;
            }

            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("报警 TOP10（" + RangeText() + "，" +
                              (cboRank.SelectedIndex == 1 ? "按累计时长" : "按发生次数") + "）");

                foreach (TopItem item in _items)
                {
                    sb.AppendLine(string.Format("{0}. {1} {2} | {3} 次 | 累计 {4} | 部位 {5} | 未恢复 {6}",
                        item.Rank, item.Code, Nvl(item.Name), item.Count,
                        FormatDuration(item.TotalSec), Nvl(item.Part), item.OpenCount));
                }

                Clipboard.SetText(sb.ToString());
                SetStatus("榜单已复制到剪贴板", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "复制 TOP10 榜单失败", LogCategory);
                Error("复制失败：" + ex.Message);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                Warn("当前没有可导出的排行数据，先调整筛选条件。");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件(*.csv)|*.csv";
                dialog.FileName = "报警TOP10_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                dialog.Title = "导出报警 TOP10";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("名次,报警码,报警名称,等级,发生次数,累计时长(秒),未恢复数,机台部位,涉及设备,首次发生,最近发生,占比(%)");

                    int total = _alarms.Count;
                    foreach (TopItem item in _items)
                    {
                        double share = total > 0 ? item.Count * 100.0 / total : 0;

                        sb.AppendLine(string.Join(",",
                            Csv(item.Rank.ToString()), Csv(item.Code), Csv(item.Name), Csv(LevelText(item.Level)),
                            Csv(item.Count.ToString()), Csv(item.TotalSec.ToString()), Csv(item.OpenCount.ToString()),
                            Csv(item.Part), Csv(string.Join("/", item.Devices.ToArray())),
                            Csv(item.FirstTime), Csv(item.LastTime), Csv(share.ToString("0.0"))));
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                    SetStatus("已导出 " + _items.Count + " 条 → " + dialog.FileName, true);
                    LogHelper.Info("导出报警 TOP10 " + _items.Count + " 条 → " + dialog.FileName, LogCategory);
                    WriteOperateLog("导出", "导出报警 TOP10 " + _items.Count + " 条（" + RangeText() + "）", 0, true);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "导出报警 TOP10 失败", LogCategory);
                    Error("导出失败：" + ex.Message);
                }
            }
        }

        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "\"\"";

            return "\"" + value.Replace("\"", "\"\"").Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ") + "\"";
        }

        #endregion

        #region PLC 采集与落库

        /// <summary>读一轮 PLC：后台读块，回 UI 线程判定并落库</summary>
        private void SyncPlcAlarms(bool manual)
        {
            if (_syncing) return;

            if (!FreeSQLHelper.IsInitialized)
            {
                if (manual) Error("数据库未就绪，无法生成报警记录。");
                return;
            }

            if (_defs.Count == 0)
            {
                UpdatePlcState();
                if (manual)
                    Warn("没有可用的报警定义：请确认程序目录下的 " + AlarmMapFileName + "（可在「OEE 记录」页点「生成预设」生成模板）。");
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

            List<AlarmDef> defs = _defs;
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
                    LogHelper.Error(ex, "PLC 报警采集异常（TOP10）", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _syncing = false;
                    ApplySnapshot(snap, defs, manual);
                });
            });
        }

        private static PlcSnapshot ReadSnapshot(List<AlarmDef> defs, int readBytes)
        {
            PlcSnapshot snap = new PlcSnapshot();

            if (!S7PlcHelper.IsConnected())
            {
                snap.Connected = false;
                snap.Error = "PLC 未连接";
                return snap;
            }

            snap.Connected = true;

            Dictionary<int, int> blocks = new Dictionary<int, int>();
            foreach (AlarmDef def in defs)
            {
                if (def == null) continue;

                int need = def.StartByte + def.ByteLength;
                if (readBytes > need) need = readBytes;
                if (need > MaxReadBytes) need = MaxReadBytes;

                int old;
                if (!blocks.TryGetValue(def.Db, out old) || need > old) blocks[def.Db] = need;
            }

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

        /// <summary>按条件判定：置位（并满足 delaySec）即生成未恢复记录，条件消失即回填恢复</summary>
        private void ApplySnapshot(PlcSnapshot snap, List<AlarmDef> defs, bool manual)
        {
            if (snap == null || defs == null) return;

            if (!snap.Connected)
            {
                UpdatePlcState();
                SetStatus(string.IsNullOrEmpty(snap.Error) ? "PLC 未连接" : snap.Error, false);
                return;
            }

            if (!string.IsNullOrEmpty(snap.Error))
            {
                LogHelper.Warn(snap.Error, LogCategory);
                SetStatus(snap.Error, false);
                UpdatePlcState();
                return;
            }

            // 先把库里未恢复的记录载入（首次 / 每轮都同步一次，保证重启后能回填恢复）
            LoadOpenAlarms();

            DateTime now = DateTime.Now;
            int created = 0;
            int recovered = 0;

            foreach (AlarmDef def in defs)
            {
                byte[] buffer;
                if (!snap.Blocks.TryGetValue(def.Db, out buffer)) continue;

                bool active;

                try
                {
                    active = Evaluate(def, buffer);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "报警判定异常：" + def.Code, LogCategory);
                    continue;
                }

                int openId;
                bool isOpen = _openIds.TryGetValue(def.Code, out openId);

                if (active)
                {
                    if (isOpen)
                    {
                        _pending.Remove(def.Code);
                        continue;
                    }

                    // delaySec 防抖：条件必须持续成立够久才落库，中途消失则重新计时
                    if (def.DelaySec > 0)
                    {
                        DateTime first;
                        if (!_pending.TryGetValue(def.Code, out first))
                        {
                            _pending[def.Code] = now;
                            continue;
                        }

                        if ((now - first).TotalSeconds < def.DelaySec) continue;
                    }

                    if (InsertAlarm(def, now))
                    {
                        _pending.Remove(def.Code);
                        created++;
                    }
                }
                else
                {
                    _pending.Remove(def.Code);

                    if (!isOpen) continue;

                    if (RecoverAlarm(openId, def.Code, now)) recovered++;
                }
            }

            _lastSync = DateTime.Now;
            UpdatePlcState();

            string summary = string.Format("PLC 采集完成：新增 {0} 条，恢复 {1} 条", created, recovered);
            SetStatus(summary, true);

            if (created > 0 || recovered > 0)
            {
                LogHelper.Info(summary, LogCategory);
                WriteOperateLog("PLC采集", summary + "（" + RangeText() + "）", 0, true);
                RefreshAll(true);
            }
            else if (manual)
            {
                LogHelper.Info("TOP10 读 PLC：状态无变化", LogCategory);
            }
        }

        /// <summary>载入未恢复报警（报警码 → Id），同码重开时取最早那条</summary>
        private void LoadOpenAlarms()
        {
            _openIds.Clear();
            _openTime.Clear();

            try
            {
                List<Alarm> list = FreeSQLHelper.Select<Alarm>()
                    .Where(a => a.Status == (int)AlarmStatus.Unrecovered)
                    .OrderBy(a => a.AlarmTime)
                    .Limit(500)
                    .ToList();

                foreach (Alarm alarm in list)
                {
                    if (alarm == null || string.IsNullOrWhiteSpace(alarm.AlarmCode)) continue;

                    string code = alarm.AlarmCode.Trim();
                    if (_openIds.ContainsKey(code)) continue;

                    _openIds[code] = alarm.Id;

                    DateTime time;
                    if (DateTime.TryParseExact(alarm.AlarmTime, TimeFormat, null,
                        System.Globalization.DateTimeStyles.None, out time))
                    {
                        _openTime[code] = time;
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取未恢复报警失败（TOP10）", LogCategory);
            }
        }

        /// <summary>判定报警点当前是否成立（位 = 置 1；数值 = 超上限 / 低于下限）</summary>
        private static bool Evaluate(AlarmDef def, byte[] buffer)
        {
            if (def.DataType.Equals("Bool", StringComparison.OrdinalIgnoreCase))
            {
                if (def.StartByte >= buffer.Length) return false;

                return ((buffer[def.StartByte] >> def.Bit) & 0x01) == 1;
            }

            double value;

            if (!TryReadNumber(def, buffer, out value)) return false;

            if (def.HasUpper && value > def.Upper) return true;
            if (def.HasLower && value < def.Lower) return true;

            return false;
        }

        private static bool TryReadNumber(AlarmDef def, byte[] buffer, out double value)
        {
            value = 0;

            if (def.DataType.Equals("Float", StringComparison.OrdinalIgnoreCase))
            {
                if (def.StartByte + 4 > buffer.Length) return false;

                byte[] bytes = new byte[] { buffer[def.StartByte + 3], buffer[def.StartByte + 2],
                                            buffer[def.StartByte + 1], buffer[def.StartByte] };

                value = BitConverter.ToSingle(bytes, 0) * def.Scale + def.Offset;
                return true;
            }

            if (def.DataType.Equals("Int32", StringComparison.OrdinalIgnoreCase))
            {
                if (def.StartByte + 4 > buffer.Length) return false;

                int raw = (buffer[def.StartByte] << 24) | (buffer[def.StartByte + 1] << 16) |
                          (buffer[def.StartByte + 2] << 8) | buffer[def.StartByte + 3];

                value = raw * def.Scale + def.Offset;
                return true;
            }

            if (def.StartByte + 2 > buffer.Length) return false;

            short shortValue = (short)((buffer[def.StartByte] << 8) | buffer[def.StartByte + 1]);
            value = shortValue * def.Scale + def.Offset;
            return true;
        }

        /// <summary>新增一条未恢复报警</summary>
        private bool InsertAlarm(AlarmDef def, DateTime now)
        {
            try
            {
                Alarm alarm = new Alarm();
                alarm.AlarmCode = Cut(def.Code, 50);
                alarm.AlarmName = Cut(def.Name, 100);
                alarm.AlarmLevel = def.Level;
                alarm.Source = def.Source;
                alarm.DeviceId = 0;
                alarm.StationId = 0;
                alarm.AlarmTime = now.ToString(TimeFormat);
                alarm.RecoverTime = null;
                alarm.DurationSec = 0;
                alarm.Status = (int)AlarmStatus.Unrecovered;
                alarm.Description = Cut(def.Description ?? string.Empty, 500);
                alarm.CreateTime = now.ToString(TimeFormat);

                long id = FreeSQLHelper.InsertAndGetId(alarm);

                _openIds[def.Code] = (int)id;
                _openTime[def.Code] = now;

                if (def.Level >= (int)AlarmSeverity.Emergency)
                    LogHelper.Error("出现紧急停机级报警：" + def.Code + " " + def.Name, LogCategory);
                else
                    LogHelper.Warn(string.Format("触发报警 [{0}] {1}，等级 {2}，地址 {3}",
                        def.Code, def.Name, def.Level, def.AddressText), LogCategory);

                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "报警落库失败：" + def.Code, LogCategory);
                return false;
            }
        }

        /// <summary>回填恢复时间 / 持续秒数 / 状态</summary>
        private bool RecoverAlarm(int id, string code, DateTime now)
        {
            try
            {
                DateTime start;
                if (!_openTime.TryGetValue(code, out start))
                {
                    Alarm alarm = FreeSQLHelper.GetById<Alarm>(id);
                    if (alarm != null)
                        DateTime.TryParseExact(alarm.AlarmTime, TimeFormat, null,
                            System.Globalization.DateTimeStyles.None, out start);
                }

                int seconds = start == default(DateTime) ? 0 : (int)Math.Max(0, (now - start).TotalSeconds);

                int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == id, a => new Alarm
                {
                    RecoverTime = now.ToString(TimeFormat),
                    DurationSec = seconds,
                    Status = (int)AlarmStatus.Recovered
                });

                if (rows <= 0)
                {
                    LogHelper.Warn("报警恢复回写未命中（记录可能已被删除）：" + code, LogCategory);
                    return false;
                }

                _openIds.Remove(code);
                _openTime.Remove(code);

                LogHelper.Info(string.Format("报警恢复 [{0}]，持续 {1} 秒", code, seconds), LogCategory);
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "报警恢复回写失败：" + code, LogCategory);
                return false;
            }
        }

        private void BtnSyncPlc_Click(object sender, EventArgs e)
        {
            SyncPlcAlarms(true);
        }

        #endregion

        #region 工具方法

        /// <summary>统计区间起始时间（空字符串表示不限制）</summary>
        private string RangeStart()
        {
            DateTime now = DateTime.Now;

            switch (cboRange.SelectedIndex)
            {
                case 0: return now.Date.AddDays(-6).ToString(TimeFormat);
                case 1: return now.Date.AddDays(-29).ToString(TimeFormat);
                case 2: return now.Date.AddDays(-89).ToString(TimeFormat);
                default: return null;
            }
        }

        private string RangeText()
        {
            switch (cboRange.SelectedIndex)
            {
                case 0: return "近 7 天";
                case 1: return "近 30 天";
                case 2: return "近 90 天";
                default: return "全部时间";
            }
        }

        /// <summary>区间天数，用于算日均</summary>
        private double RangeDays()
        {
            switch (cboRange.SelectedIndex)
            {
                case 0: return 7;
                case 1: return 30;
                case 2: return 90;
                default:
                    {
                        if (_alarms.Count == 0) return 1;

                        DateTime first = DateTime.MaxValue;
                        DateTime last = DateTime.MinValue;

                        foreach (Alarm alarm in _alarms)
                        {
                            DateTime time;
                            if (!DateTime.TryParseExact(alarm.AlarmTime, TimeFormat, null,
                                System.Globalization.DateTimeStyles.None, out time)) continue;

                            if (time < first) first = time;
                            if (time > last) last = time;
                        }

                        if (first == DateTime.MaxValue) return 1;

                        double days = (last - first).TotalDays + 1;
                        return days < 1 ? 1 : days;
                    }
            }
        }

        private int SelectedDeviceId()
        {
            if (cboDevice.SelectedIndex <= 0) return 0;

            string name = cboDevice.SelectedItem == null ? null : cboDevice.SelectedItem.ToString();
            if (string.IsNullOrEmpty(name)) return 0;

            foreach (KeyValuePair<int, string> item in _devices)
            {
                if (item.Value == name) return item.Key;
            }

            return 0;
        }

        private int SelectedLevel()
        {
            switch (cboLevel.SelectedIndex)
            {
                case 1: return (int)AlarmSeverity.Emergency;
                case 2: return (int)AlarmSeverity.Fault;
                case 3: return (int)AlarmSeverity.Warning;
                case 4: return (int)AlarmSeverity.Info;
                default: return 0;
            }
        }

        /// <summary>机台部位：优先说明库，其次按报警码前缀兜底</summary>
        private string PartOf(string code)
        {
            if (string.IsNullOrEmpty(code)) return UnknownPart;

            AlarmGuide guide;
            if (_guides.TryGetValue(code, out guide) && guide != null && !string.IsNullOrWhiteSpace(guide.PartName))
                return guide.PartName.Trim();

            if (code.StartsWith("PHM", StringComparison.OrdinalIgnoreCase)) return "预测性维护";
            if (code.StartsWith("COMM", StringComparison.OrdinalIgnoreCase)) return "控制与通讯";
            if (code.StartsWith("MES", StringComparison.OrdinalIgnoreCase)) return "MES 对接";
            if (code.StartsWith("SYS", StringComparison.OrdinalIgnoreCase)) return "上位机系统";

            return UnknownPart;
        }

        private string DeviceNameOf(int deviceId)
        {
            if (deviceId <= 0) return "未绑定设备";

            string name;
            if (_devices.TryGetValue(deviceId, out name) && !string.IsNullOrWhiteSpace(name)) return name;

            return "设备#" + deviceId;
        }

        private static int CompareTime(string left, string right)
        {
            string a = left ?? string.Empty;
            string b = right ?? string.Empty;

            return string.CompareOrdinal(a, b);
        }

        private static int ElapsedSeconds(string startTime)
        {
            DateTime start;
            if (!DateTime.TryParseExact(startTime, TimeFormat, null,
                System.Globalization.DateTimeStyles.None, out start)) return 0;

            return (int)Math.Max(0, (DateTime.Now - start).TotalSeconds);
        }

        /// <summary>秒 → 「x 分」/「x 时 y 分」/「x 天 y 时」</summary>
        private static string FormatDuration(int seconds)
        {
            if (seconds <= 0) return "0 分";

            if (seconds < 3600) return Math.Max(1, seconds / 60) + " 分";
            if (seconds < 86400) return string.Format("{0} 时 {1} 分", seconds / 3600, seconds % 3600 / 60);

            return string.Format("{0} 天 {1} 时", seconds / 86400, seconds % 86400 / 3600);
        }

        private static string LevelText(int level)
        {
            switch (level)
            {
                case (int)AlarmSeverity.Emergency: return "紧急停机";
                case (int)AlarmSeverity.Fault: return "故障";
                case (int)AlarmSeverity.Warning: return "警告";
                case (int)AlarmSeverity.Info: return "提示";
                default: return "未知";
            }
        }

        private static string StatusText(int status)
        {
            if (status == (int)AlarmStatus.Unrecovered) return "未恢复";
            if (status == (int)AlarmStatus.Confirmed) return "已确认";

            return "已恢复";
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

        /// <summary>写操作日志（本页动作留痕）</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                OperateLog log = new OperateLog();
                log.UserId = 0;
                log.UserName = Cut(CurrentUserName(), 50);
                log.Module = Cut(ModuleName, 50);
                log.Action = Cut(action, 50);
                log.Content = Cut(content, 500);
                log.TargetId = targetId;
                log.Result = result;
                log.IpAddress = string.Empty;
                log.CreateTime = DateTime.Now.ToString(TimeFormat);

                FreeSQLHelper.Insert(log);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "写操作日志失败（报警TOP10）", LogCategory);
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
                    LogHelper.Error(ex, "回到 UI 线程失败（报警TOP10）", LogCategory);
                }

                return;
            }

            action();
        }

        private static string Nvl(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "—" : value;
        }

        private static string Cut(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (maxLength <= 0 || value.Length <= maxLength) return value;

            return value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "报警 TOP10", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            MessageBox.Show(this, message, "报警 TOP10", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
