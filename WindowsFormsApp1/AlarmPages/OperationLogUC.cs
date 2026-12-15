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
    /// 操作日志（操作日志：用户登录、参数修改、启停等操作留痕查询。页的“操作日志”按钮）：
    /// - 数据源：tb_operate_log（配方下发 / 参数修改 / 启停 / 报警确认 / 导出等）与 tb_login_log（登录登出）合并成一条时间轴；
    /// - 查询：时间范围（今天 / 近 7 天 / 近 30 天 / 全部 / 自定义）、数据源、动作、用户、关键字；
    /// - 分类：左侧按「动作 / 模块 / 用户」三种维度统计并可点击筛选；
    /// - 明细：选中一行看用户、模块、动作、结果、来源 IP、完整内容（登录行额外显示计算机名 / 登出时间 / 失败原因）；
    /// - 留痕：查询、导出、复制、读 PLC 记操作等本页动作本身也会写一条操作日志；
    /// - PLC：读 AlarmMap.json 里配置的工艺参数点（Int16 / Float）与可选的操作事件位，DB 块数值一变就记一条「参数变更 / 启停」，实现“参数被谁改过”可追溯；
    /// - 持久化：所有记录写入 3.db 的 tb_operate_log / tb_login_log（FreeSql），重启后仍可查。
    ///
    /// 代码分成两个文件：
    ///   - OperationLogUC.Designer.cs：设计代码，只有控件声明 / 位置 / 属性，可直接用 VS 设计器拖动；
    ///   - 本文件：逻辑代码，构造函数、事件处理、数据查询、校验都写在这里。
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class OperationLogUC : SubPageBase
    {
        #region 常量与字段

        /// <summary>写操作日志时的模块名</summary>
        private const string ModuleName = "操作日志";

        /// <summary>文件日志分类（Logs\OperationLog）</summary>
        private const string LogCategory = "OperationLog";

        /// <summary>时间字符串格式（与实体列长度 19 一致，可直接做字符串比较）</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>报警映射表文件名（参数监控点 / 操作事件位从里面读，避免再维护一份地址表）</summary>
        private const string AlarmMapFileName = "AlarmMap.json";

        /// <summary>单次最多加载的条数（日志量可能很大，页面不做分页而是限量 + 时间过滤）</summary>
        private const int MaxRows = 2000;

        /// <summary>读 PLC 时允许的最大块长度（防止配置写错一次读太多）</summary>
        private const int MaxReadBytes = 512;

        private const int DimAction = 0;
        private const int DimModule = 1;
        private const int DimUser = 2;

        private const string SourceOperate = "操作日志";
        private const string SourceLogin = "登录日志";
        private const string AllText = "全部";

        /// <summary>一行的统一视图（操作日志 + 登录日志合并后都用它）</summary>
        private class LogRow
        {
            public string Source;      // 操作日志 / 登录日志
            public int Id;
            public string Time;        // 时间（操作=创建时间，登录=登录时间）
            public string User;
            public string Module;
            public string Action;
            public string Content;
            public bool Result;
            public string Ip;
            public string Machine;     // 登录日志：客户端计算机名
            public string LogoutTime;  // 登录日志：登出时间
            public string Message;     // 登录日志：失败原因
        }

        /// <summary>PLC 参数监控点（来自 AlarmMap.json 的 Int16 / Float 报警点，用于“参数被改”留痕）</summary>
        private class ParamWatch
        {
            public string Code;
            public string Name;
            public int Db;
            public int StartByte;
            public string DataType;  // Int16 / Float
            public string Unit;
            public double Scale = 1.0;
            public double Offset;
        }

        /// <summary>PLC 操作事件位（可选配置：AlarmMap.json 的 opEvents，用于启停等事件留痕）</summary>
        private class BitWatch
        {
            public string Code;
            public string Name;
            public int Db;
            public int StartByte;
            public int Bit;
            public bool Invert;
            public string Action;     // 默认「启停」
        }

        /// <summary>数据库里已经查出来的全部记录（时间倒序）</summary>
        private List<LogRow> _all = new List<LogRow>();

        /// <summary>经过时间/数据源/动作/用户/关键字过滤后的记录（分类统计基于它）</summary>
        private List<LogRow> _filtered = new List<LogRow>();

        /// <summary>当前表格显示的记录（再叠加左侧分类筛选）</summary>
        private List<LogRow> _view = new List<LogRow>();

        /// <summary>左侧选中的分类值，空表示「全部」</summary>
        private string _groupKey = string.Empty;

        private int _groupDim = DimAction;

        /// <summary>下拉框 / 时间控件联动时置 true，避免重复触发查询</summary>
        private bool _updating;

        /// <summary>PLC 采集进行中标记（防止连点）</summary>
        private bool _syncing;

        /// <summary>PLC 参数点基线值（第一次采集只记基线，不产生日志）</summary>
        private readonly Dictionary<string, double> _paramLast = new Dictionary<string, double>();

        /// <summary>PLC 操作事件位基线</summary>
        private readonly Dictionary<string, bool> _bitLast = new Dictionary<string, bool>();

        private readonly List<ParamWatch> _params = new List<ParamWatch>();
        private readonly List<BitWatch> _bits = new List<BitWatch>();

        private int _statusDb = 101;
        private int _readBytes = 64;

        private DateTime _lastRefresh = DateTime.MinValue;

        #endregion

        public OperationLogUC()
        {
            InitializeComponent();
        }

        #region 生命周期

        /// <summary>首次显示：建表格列、初始化下拉、加载 PLC 监控点、订阅事件（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            try
            {
                InitCombos();
                InitGrid();
                WireEvents();
                LoadWatchPoints();
                RefreshAll(false);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "初始化操作日志页失败", LogCategory);
                SetStatus("初始化失败：" + ex.Message, false);
            }
        }

        /// <summary>每次显示：重新查一遍（别的页面可能刚写过日志）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            try
            {
                RefreshAll(true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "刷新操作日志页失败", LogCategory);
            }
        }

        /// <summary>页面切走时停掉定时器，避免后台空转</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (timerRefresh == null) return;

            if (!Visible)
            {
                timerRefresh.Stop();
            }
            else if (chkAuto != null && chkAuto.Checked)
            {
                timerRefresh.Start();
            }
        }

        #endregion

        #region 初始化

        /// <summary>下拉框初值：数据源 / 时间范围 / 分组维度</summary>
        private void InitCombos()
        {
            _updating = true;
            try
            {
                cboSource.Items.Clear();
                cboSource.Items.Add(AllText);
                cboSource.Items.Add(SourceOperate);
                cboSource.Items.Add(SourceLogin);
                cboSource.SelectedIndex = 0;

                cboRange.Items.Clear();
                cboRange.Items.Add("今天");
                cboRange.Items.Add("近 7 天");
                cboRange.Items.Add("近 30 天");
                cboRange.Items.Add(AllText);
                cboRange.Items.Add("自定义");
                cboRange.SelectedIndex = 1;

                cboGroup.Items.Clear();
                cboGroup.Items.Add("按动作");
                cboGroup.Items.Add("按模块");
                cboGroup.Items.Add("按用户");
                cboGroup.SelectedIndex = DimAction;

                cboAction.Items.Clear();
                cboAction.Items.Add(AllText);
                cboAction.SelectedIndex = 0;

                cboUser.Items.Clear();
                cboUser.Items.Add(AllText);
                cboUser.SelectedIndex = 0;

                ApplyRangeToPickers();

                numInterval.Value = 15;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>日志表格列：时间在前，方便按发生先后看；内容列自适应剩余宽度</summary>
        private void InitGrid()
        {
            dgvLog.Columns.Clear();
            dgvLog.AutoGenerateColumns = false;
            dgvLog.EnableHeadersVisualStyles = false;
            dgvLog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvLog.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(48, 49, 51);
            dgvLog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(213, 232, 255);
            dgvLog.DefaultCellStyle.SelectionForeColor = Color.FromArgb(48, 49, 51);
            dgvLog.GridColor = Color.FromArgb(230, 233, 238);

            AddColumn("cTime", "时间", 132);
            AddColumn("cSource", "类型", 74);
            AddColumn("cUser", "用户", 92);
            AddColumn("cModule", "模块", 110);
            AddColumn("cAction", "动作", 92);
            AddColumn("cResult", "结果", 56);
            AddColumnFill("cContent", "操作内容");
            AddColumn("cIp", "来源 IP", 104);
        }

        private void AddColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.Width = width;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvLog.Columns.Add(column);
        }

        private void AddColumnFill(string name, string header)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.MinimumWidth = 200;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvLog.Columns.Add(column);
        }

        /// <summary>事件与提示集中订阅（Designer 不挂事件，避免设计器覆盖）</summary>
        private void WireEvents()
        {
            txtFind.TextChanged += TxtFind_TextChanged;
            txtFind.KeyDown += TxtFind_KeyDown;
            cboSource.SelectedIndexChanged += Filter_Changed;
            cboAction.SelectedIndexChanged += Filter_Changed;
            cboUser.SelectedIndexChanged += Filter_Changed;
            cboGroup.SelectedIndexChanged += CboGroup_SelectedIndexChanged;
            cboRange.SelectedIndexChanged += CboRange_SelectedIndexChanged;
            dtpStart.ValueChanged += DtpTime_ValueChanged;
            dtpEnd.ValueChanged += DtpTime_ValueChanged;

            lstGroup.DrawItem += LstGroup_DrawItem;
            lstGroup.SelectedIndexChanged += LstGroup_SelectedIndexChanged;

            dgvLog.SelectionChanged += DgvLog_SelectionChanged;
            dgvLog.CellFormatting += DgvLog_CellFormatting;
            dgvLog.CellDoubleClick += DgvLog_CellDoubleClick;

            btnRefresh.Click += BtnRefresh_Click;
            btnSyncPlc.Click += BtnSyncPlc_Click;
            btnCopy.Click += BtnCopy_Click;
            btnExport.Click += BtnExport_Click;
            chkAuto.CheckedChanged += ChkAuto_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;
            timerRefresh.Tick += TimerRefresh_Tick;

            toolTip1.SetToolTip(txtFind, "模糊匹配：用户 / 模块 / 动作 / 内容 / 来源 IP");
            toolTip1.SetToolTip(cboRange, "选「自定义」后可手工改下面的起止时间");
            toolTip1.SetToolTip(btnSyncPlc, "读 PLC 的 DB 块，参数值变化即记一条「参数变更」操作日志");
            toolTip1.SetToolTip(chkAuto, "定时只重查数据库；读 PLC 需要手动点按钮，避免频繁通讯");
        }

        /// <summary>读取 AlarmMap.json：参数监控点（Int16 / Float）+ 可选操作事件位（opEvents）</summary>
        private void LoadWatchPoints()
        {
            _params.Clear();
            _bits.Clear();

            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AlarmMapFileName);
            if (!File.Exists(file))
            {
                LogHelper.Warn("未找到 " + AlarmMapFileName + "，操作日志页无法按 PLC 参数变化记录", LogCategory);
                return;
            }

            try
            {
                JObject root = JObject.Parse(File.ReadAllText(file));

                _statusDb = root["statusDb"] == null ? 101 : (int)root["statusDb"];
                _readBytes = root["readBytes"] == null ? 64 : (int)root["readBytes"];
                if (_readBytes < 8) _readBytes = 64;
                if (_readBytes > MaxReadBytes) _readBytes = MaxReadBytes;

                JArray alarms = root["alarms"] as JArray;
                if (alarms != null)
                {
                    foreach (JToken token in alarms)
                    {
                        string type = (string)token["type"];
                        if (string.IsNullOrEmpty(type)) continue;

                        type = type.Trim();
                        if (!type.Equals("Int16", StringComparison.OrdinalIgnoreCase) &&
                            !type.Equals("Float", StringComparison.OrdinalIgnoreCase)) continue;

                        ParamWatch item = new ParamWatch();
                        item.Code = (string)token["code"];
                        item.Name = (string)token["name"];
                        item.StartByte = token["startByte"] == null ? 0 : (int)token["startByte"];
                        item.Db = token["db"] == null ? _statusDb : (int)token["db"];
                        item.DataType = type;
                        item.Unit = (string)token["unit"] ?? string.Empty;

                        if (token["scale"] != null && token["scale"].Type != JTokenType.Null)
                            item.Scale = (double)token["scale"];
                        if (token["offset"] != null && token["offset"].Type != JTokenType.Null)
                            item.Offset = (double)token["offset"];

                        if (string.IsNullOrEmpty(item.Code)) continue;

                        _params.Add(item);
                    }
                }

                // 可选：操作事件位（启停等）。格式：[{code,name,db,startByte,bit,invert,action}]
                JArray events = root["opEvents"] as JArray;
                if (events != null)
                {
                    foreach (JToken token in events)
                    {
                        BitWatch item = new BitWatch();
                        item.Code = (string)token["code"];
                        item.Name = (string)token["name"];
                        item.Db = token["db"] == null ? _statusDb : (int)token["db"];
                        item.StartByte = token["startByte"] == null ? 0 : (int)token["startByte"];
                        item.Bit = token["bit"] == null ? 0 : (int)token["bit"];
                        item.Invert = token["invert"] != null && (bool)token["invert"];
                        item.Action = (string)token["action"];
                        if (string.IsNullOrEmpty(item.Action)) item.Action = "启停";
                        if (string.IsNullOrEmpty(item.Code)) continue;

                        _bits.Add(item);
                    }
                }

                LogHelper.Info(string.Format("操作日志监控点已加载：参数 {0} 个，事件位 {1} 个，DB{2}",
                    _params.Count, _bits.Count, _statusDb), LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取 " + AlarmMapFileName + " 失败（操作日志页）", LogCategory);
            }
        }

        #endregion

        #region 查询与展示

        /// <summary>刷新：重查数据库（时间/数据源在 SQL 侧过滤，其它在内存过滤）</summary>
        private void RefreshAll(bool keepSelection)
        {
            string oldKey = SelectedRowKey();

            if (!FreeSQLHelper.IsInitialized)
            {
                _all.Clear();
                _filtered.Clear();
                _view.Clear();
                ApplyGrid();
                SetStatus("数据库未就绪，无法查询操作日志。", false);
                return;
            }

            try
            {
                List<LogRow> rows = new List<LogRow>();

                string start = null;
                string end = null;
                if (cboRange.SelectedIndex != 3) // 非「全部」
                {
                    start = dtpStart.Value.ToString(TimeFormat);
                    end = dtpEnd.Value.ToString(TimeFormat);
                }

                string source = cboSource.SelectedIndex <= 0 ? AllText : cboSource.SelectedItem.ToString();
                string action = cboAction.SelectedIndex <= 0 ? AllText : cboAction.SelectedItem.ToString();
                string user = cboUser.SelectedIndex <= 0 ? AllText : cboUser.SelectedItem.ToString();

                if (source == AllText || source == SourceOperate)
                {
                    ISelect<OperateLog> sel = FreeSQLHelper.Select<OperateLog>();

                    if (!string.IsNullOrEmpty(start)) sel = sel.Where(o => o.CreateTime.CompareTo(start) >= 0);
                    if (!string.IsNullOrEmpty(end)) sel = sel.Where(o => o.CreateTime.CompareTo(end) <= 0);
                    if (user != AllText) sel = sel.Where(o => o.UserName == user);
                    if (action != AllText) sel = sel.Where(o => o.Action == action);

                    List<OperateLog> list = sel.OrderByDescending(o => o.CreateTime).Limit(MaxRows).ToList();
                    foreach (OperateLog log in list)
                    {
                        LogRow row = new LogRow();
                        row.Source = SourceOperate;
                        row.Id = log.Id;
                        row.Time = log.CreateTime;
                        row.User = log.UserName;
                        row.Module = log.Module;
                        row.Action = log.Action;
                        row.Content = log.Content;
                        row.Result = log.Result;
                        row.Ip = log.IpAddress;
                        rows.Add(row);
                    }
                }

                bool skipLogin = false;

                if (source == AllText || source == SourceLogin)
                {
                    ISelect<LoginLog> sel = FreeSQLHelper.Select<LoginLog>();

                    if (!string.IsNullOrEmpty(start)) sel = sel.Where(o => o.LoginTime.CompareTo(start) >= 0);
                    if (!string.IsNullOrEmpty(end)) sel = sel.Where(o => o.LoginTime.CompareTo(end) <= 0);
                    if (user != AllText) sel = sel.Where(o => o.UserName == user);
                    if (action != AllText)
                    {
                        // 登录行的动作只有「登录成功 / 登录失败」两种，其它动作直接跳过登录库查询
                        if (action == "登录成功") sel = sel.Where(o => o.Result);
                        else if (action == "登录失败") sel = sel.Where(o => !o.Result);
                        else skipLogin = true;
                    }

                    List<LoginLog> list = skipLogin ? new List<LoginLog>()
                        : sel.OrderByDescending(o => o.LoginTime).Limit(MaxRows).ToList();
                    foreach (LoginLog log in list)
                    {
                        LogRow row = new LogRow();
                        row.Source = SourceLogin;
                        row.Id = log.Id;
                        row.Time = log.LoginTime;
                        row.User = log.UserName;
                        row.Module = "用户登录";
                        row.Action = log.Result ? "登录成功" : "登录失败";
                        row.Content = log.Result
                            ? (string.IsNullOrEmpty(log.LogoutTime) ? "登录成功" : "登录成功，登出于 " + log.LogoutTime)
                            : (string.IsNullOrEmpty(log.Message) ? "登录失败" : "登录失败：" + log.Message);
                        row.Result = log.Result;
                        row.Ip = log.IpAddress;
                        row.Machine = log.MachineName;
                        row.LogoutTime = log.LogoutTime;
                        row.Message = log.Message;
                        rows.Add(row);
                    }
                }

                // 合并成一条时间轴（时间倒序，同一时刻操作日志在前）
                _all = rows.OrderByDescending(r => r.Time ?? string.Empty)
                           .ThenBy(r => r.Source == SourceOperate ? 0 : 1)
                           .Take(MaxRows)
                           .ToList();

                RefreshFilterOptions();
                ApplyFilter(_groupKey);
                RestoreSelection(oldKey);

                _lastRefresh = DateTime.Now;
                SetStatus(string.Format("已加载 {0} 条（{1}）", _all.Count, RangeText()), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "查询操作日志失败", LogCategory);
                SetStatus("查询失败：" + ex.Message, false);
            }
        }

        /// <summary>动作 / 用户下拉选项按库里现有数据补全（保留当前选择）</summary>
        private void RefreshFilterOptions()
        {
            _updating = true;
            try
            {
                string action = cboAction.SelectedItem == null ? AllText : cboAction.SelectedItem.ToString();
                string user = cboUser.SelectedItem == null ? AllText : cboUser.SelectedItem.ToString();

                List<string> actions = _all.Select(r => r.Action)
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Distinct()
                    .OrderBy(a => a)
                    .ToList();

                cboAction.Items.Clear();
                cboAction.Items.Add(AllText);
                foreach (string item in actions) cboAction.Items.Add(item);

                int index = actions.IndexOf(action);
                cboAction.SelectedIndex = index < 0 ? 0 : index + 1;

                List<string> users = _all.Select(r => r.User)
                    .Where(u => !string.IsNullOrWhiteSpace(u))
                    .Distinct()
                    .OrderBy(u => u)
                    .ToList();

                cboUser.Items.Clear();
                cboUser.Items.Add(AllText);
                foreach (string item in users) cboUser.Items.Add(item);

                index = users.IndexOf(user);
                cboUser.SelectedIndex = index < 0 ? 0 : index + 1;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>内存过滤（关键字 + 数据源二次保护）→ 重算分类 → 应用左侧选中分类 → 刷表格</summary>
        private void ApplyFilter(string keepKey)
        {
            _filtered = new List<LogRow>();

            string keyword = txtFind.Text.Trim();
            string source = cboSource.SelectedIndex <= 0 ? AllText : cboSource.SelectedItem.ToString();

            foreach (LogRow row in _all)
            {
                if (source != AllText && row.Source != source) continue;

                if (keyword.Length > 0 && !Match(row, keyword)) continue;

                _filtered.Add(row);
            }

            _groupKey = keepKey ?? string.Empty;
            RebuildGroups();
            ApplyGrid();
            UpdateStats();
            UpdateSummary();
            UpdatePlcState();
        }

        private static bool Match(LogRow row, string keyword)
        {
            return Contains(row.User, keyword) || Contains(row.Module, keyword) ||
                   Contains(row.Action, keyword) || Contains(row.Content, keyword) ||
                   Contains(row.Ip, keyword) || Contains(row.Source, keyword);
        }

        private static bool Contains(string value, string keyword)
        {
            return !string.IsNullOrEmpty(value) &&
                   value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>按当前维度（动作 / 模块 / 用户）统计分类</summary>
        private void RebuildGroups()
        {
            Dictionary<string, int> counter = new Dictionary<string, int>();

            foreach (LogRow row in _filtered)
            {
                string key = GroupOf(row);
                int old;
                counter.TryGetValue(key, out old);
                counter[key] = old + 1;
            }

            lstGroup.BeginUpdate();
            try
            {
                lstGroup.Items.Clear();
                lstGroup.Items.Add(new GroupItem("全部记录", _filtered.Count, true));

                foreach (KeyValuePair<string, int> item in counter.OrderByDescending(p => p.Value).ThenBy(p => p.Key))
                {
                    lstGroup.Items.Add(new GroupItem(item.Key, item.Value, false));
                }

                int select = 0;
                for (int i = 1; i < lstGroup.Items.Count; i++)
                {
                    GroupItem gi = lstGroup.Items[i] as GroupItem;
                    if (gi != null && gi.Name == _groupKey)
                    {
                        select = i;
                        break;
                    }
                }

                lstGroup.SelectedIndex = lstGroup.Items.Count > 0 ? select : -1;
            }
            finally
            {
                lstGroup.EndUpdate();
            }

            lblGroupTitle.Text = _groupDim == DimAction ? "按动作分类"
                : (_groupDim == DimModule ? "按模块分类" : "按用户分类");
        }

        private string GroupOf(LogRow row)
        {
            string value;
            if (_groupDim == DimAction) value = row.Action;
            else if (_groupDim == DimModule) value = row.Module;
            else value = row.User;

            return string.IsNullOrWhiteSpace(value) ? "未填写" : value.Trim();
        }

        /// <summary>按左侧分类再过滤一次，写入表格</summary>
        private void ApplyGrid()
        {
            dgvLog.SuspendLayout();
            dgvLog.Rows.Clear();

            try
            {
                _view = new List<LogRow>();

                foreach (LogRow row in _filtered)
                {
                    if (!string.IsNullOrEmpty(_groupKey) && GroupOf(row) != _groupKey) continue;

                    _view.Add(row);

                    int index = dgvLog.Rows.Add(
                        row.Time,
                        row.Source,
                        row.User,
                        row.Module,
                        row.Action,
                        row.Result ? "成功" : "失败",
                        SingleLine(row.Content),
                        row.Ip);

                    dgvLog.Rows[index].Tag = row;
                }
            }
            finally
            {
                dgvLog.ResumeLayout();
            }

            if (dgvLog.Rows.Count > 0)
            {
                dgvLog.ClearSelection();
                dgvLog.Rows[0].Selected = true;
                dgvLog.CurrentCell = dgvLog.Rows[0].Cells[0];
            }
            else
            {
                ShowEmptyDetail();
            }
        }

        /// <summary>把多行内容压成一行显示（详情区才是全文）</summary>
        private static string SingleLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            return text.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");
        }

        /// <summary>结果列与类型列着色：失败红、登录蓝</summary>
        private void DgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLog.Rows.Count) return;

            LogRow row = dgvLog.Rows[e.RowIndex].Tag as LogRow;
            if (row == null) return;

            string column = dgvLog.Columns[e.ColumnIndex].Name;

            if (column == "cResult")
            {
                e.CellStyle.ForeColor = row.Result ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
                e.CellStyle.Font = new Font(dgvLog.Font, FontStyle.Bold);
            }
            else if (column == "cSource")
            {
                e.CellStyle.ForeColor = row.Source == SourceLogin
                    ? Color.FromArgb(28, 78, 156)
                    : Color.FromArgb(96, 98, 102);
            }
            else if (column == "cAction")
            {
                if (row.Action != null && row.Action.IndexOf("启停", StringComparison.Ordinal) >= 0)
                    e.CellStyle.ForeColor = Color.FromArgb(22, 128, 61);
                else if (row.Action != null && row.Action.IndexOf("参数", StringComparison.Ordinal) >= 0)
                    e.CellStyle.ForeColor = Color.FromArgb(176, 122, 0);
                else
                    e.CellStyle.ForeColor = Color.FromArgb(48, 49, 51);
            }
        }

        /// <summary>左侧分类项</summary>
        private class GroupItem
        {
            public string Name;
            public int Count;

            public GroupItem(string name, int count, bool isAll)
            {
                Name = name;
                Count = count;
                IsAll = isAll;
            }

            public bool IsAll { get; private set; }

            public override string ToString()
            {
                return Name + "    " + Count;
            }
        }

        /// <summary>分类列表自绘：左侧色条 + 名称 + 右侧条数，选中行高亮</summary>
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

            Color bar = item.IsAll ? Color.FromArgb(96, 98, 102) : Color.FromArgb(28, 78, 156);
            using (SolidBrush brush = new SolidBrush(bar))
            {
                e.Graphics.FillRectangle(brush, new Rectangle(e.Bounds.X + 1, e.Bounds.Y + 4, 3, e.Bounds.Height - 8));
            }

            Rectangle textRect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 68, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, item.Name, lstGroup.Font, textRect,
                Color.FromArgb(48, 49, 51),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            Rectangle countRect = new Rectangle(e.Bounds.Right - 56, e.Bounds.Y, 48, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, item.Count.ToString(), lstGroup.Font, countRect,
                selected ? Color.FromArgb(28, 78, 156) : Color.FromArgb(120, 123, 128),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        private void LstGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            GroupItem item = lstGroup.SelectedItem as GroupItem;
            if (item == null) return;

            _groupKey = item.IsAll ? string.Empty : item.Name;
            ApplyGrid();
            UpdateSummary();
        }

        /// <summary>当前选中行对应记录的查找键（刷新后尽量保持选中同一条）</summary>
        private string SelectedRowKey()
        {
            if (dgvLog.CurrentRow == null) return null;

            LogRow row = dgvLog.CurrentRow.Tag as LogRow;
            if (row == null) return null;

            return row.Source + "|" + row.Id;
        }

        private void RestoreSelection(string key)
        {
            if (string.IsNullOrEmpty(key)) return;

            foreach (DataGridViewRow row in dgvLog.Rows)
            {
                LogRow item = row.Tag as LogRow;
                if (item == null) continue;
                if (item.Source + "|" + item.Id != key) continue;

                dgvLog.ClearSelection();
                row.Selected = true;
                dgvLog.CurrentCell = row.Cells[0];
                return;
            }
        }

        private void DgvLog_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLog.CurrentRow == null)
            {
                ShowEmptyDetail();
                return;
            }

            LogRow row = dgvLog.CurrentRow.Tag as LogRow;
            if (row == null)
            {
                ShowEmptyDetail();
                return;
            }

            ShowDetail(row);
        }

        /// <summary>详情区：把一条留痕摊开，登录行额外显示计算机名 / 登出时间 / 失败原因</summary>
        private void ShowDetail(LogRow row)
        {
            lblDetailTitle.Text = string.Format("{0} · {1} · {2}（{3}）",
                row.Module, row.Action, row.User,
                string.IsNullOrEmpty(row.Time) ? "时间未知" : row.Time);

            lblDetailTitle.ForeColor = Color.FromArgb(192, 0, 0);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("【基本信息】");
            sb.AppendLine(string.Format("时间：{0}    数据源：{1}    记录 ID：{2}",
                row.Time, row.Source, row.Id));
            sb.AppendLine(string.Format("用户：{0}    模块：{1}    动作：{2}    结果：{3}",
                Nvl(row.User), Nvl(row.Module), Nvl(row.Action), row.Result ? "成功" : "失败"));
            sb.AppendLine(string.Format("来源 IP：{0}", string.IsNullOrEmpty(row.Ip) ? "—" : row.Ip));

            if (row.Source == SourceLogin)
            {
                sb.AppendLine();
                sb.AppendLine("【登录信息】");
                sb.AppendLine(string.Format("客户端计算机：{0}", string.IsNullOrEmpty(row.Machine) ? "—" : row.Machine));
                sb.AppendLine(string.Format("登出时间：{0}", string.IsNullOrEmpty(row.LogoutTime) ? "（未登出 / 未记录）" : row.LogoutTime));
                if (!string.IsNullOrEmpty(row.Message))
                    sb.AppendLine("失败原因：" + row.Message);
            }

            sb.AppendLine();
            sb.AppendLine("【操作内容】");
            sb.AppendLine(string.IsNullOrEmpty(row.Content) ? "（未填写内容）" : row.Content);

            // 该用户 / 该动作在本次加载范围内的出现次数，方便判断是否高频操作
            int userCount = _all.Count(r => r.User == row.User);
            int actionCount = _all.Count(r => r.Action == row.Action);
            int failCount = _all.Count(r => r.User == row.User && !r.Result);

            sb.AppendLine();
            sb.AppendLine("【统计参考】");
            sb.AppendLine(string.Format("该用户记录：{0} 条（失败 {1} 条）    该动作记录：{2} 条    统计范围：{3}",
                userCount, failCount, actionCount, RangeText()));

            txtDetail.Text = sb.ToString();
            txtDetail.SelectionStart = 0;
            txtDetail.ScrollToCaret();
        }

        private void ShowEmptyDetail()
        {
            lblDetailTitle.Text = "没有匹配的日志记录";
            lblDetailTitle.ForeColor = Color.FromArgb(144, 147, 153);
            txtDetail.Text = "当前筛选条件下没有记录。" + Environment.NewLine + Environment.NewLine +
                             "可以：放宽时间范围（改成「近 30 天」或「全部」）、清空查找关键字、" +
                             "把数据源切回「全部」，或点「读PLC记操作」采集一次参数变化。";
        }

        /// <summary>双击一行：内容整段复制到剪贴板（方便贴给工艺/设备同事）</summary>
        private void DgvLog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            CopyCurrent();
        }

        #endregion

        #region 统计与状态

        /// <summary>统计条：今日操作 / 参数修改 / 启停 / 失败 / 登录记录</summary>
        private void UpdateStats()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");

            int todayCount = _all.Count(r => r.Source == SourceOperate && r.Time != null && r.Time.StartsWith(today, StringComparison.Ordinal));
            int param = _all.Count(r => r.Action != null && r.Action.IndexOf("参数", StringComparison.Ordinal) >= 0);
            int run = _all.Count(r => r.Action != null &&
                (r.Action.IndexOf("启停", StringComparison.Ordinal) >= 0 ||
                 r.Action.IndexOf("启动", StringComparison.Ordinal) >= 0 ||
                 r.Action.IndexOf("停止", StringComparison.Ordinal) >= 0));
            int fail = _all.Count(r => !r.Result);
            int login = _all.Count(r => r.Source == SourceLogin);

            lblToday.Text = "今日操作 " + todayCount + " 条";
            lblToday.ForeColor = todayCount > 0 ? Color.FromArgb(28, 78, 156) : Color.FromArgb(144, 147, 153);

            lblParam.Text = "参数修改 " + param;
            lblRun.Text = "启停 " + run;
            lblFail.Text = "失败 " + fail;
            lblFail.ForeColor = fail > 0 ? Color.FromArgb(192, 0, 0) : Color.FromArgb(22, 128, 61);
            lblLogin.Text = "登录记录 " + login;
        }

        /// <summary>统计条右侧：PLC 状态 + 监控点数 + 上次采集时间</summary>
        private void UpdatePlcState()
        {
            if (lblPlcState == null || lblPlcState.IsDisposed) return;

            bool connected = S7PlcHelper.IsConnected();
            int points = _params.Count + _bits.Count;

            lblPlcState.Text = string.Format("{0} · 监控点 {1} 个 · 采集 {2}",
                connected ? "PLC 已连接" : "PLC 未连接",
                points,
                _lastRefresh == DateTime.MinValue ? "—" : _lastRefresh.ToString("HH:mm:ss"));

            lblPlcState.ForeColor = connected ? Color.FromArgb(22, 128, 61) : Color.FromArgb(176, 122, 0);
        }

        /// <summary>底部汇总：显示条数 / 命中条数 / 时间范围</summary>
        private void UpdateSummary()
        {
            if (lblSummary == null || lblSummary.IsDisposed) return;

            lblSummary.Text = string.Format("显示 {0} / 命中 {1} / 已加载 {2} 条 · {3}",
                _view.Count, _filtered.Count, _all.Count, RangeText());
            lblSummary.ForeColor = _view.Count == 0
                ? Color.FromArgb(192, 0, 0)
                : Color.FromArgb(144, 147, 153);
        }

        private string RangeText()
        {
            if (cboRange.SelectedIndex == 3) return "全部时间";

            return dtpStart.Value.ToString("yyyy-MM-dd HH:mm") + " ~ " + dtpEnd.Value.ToString("yyyy-MM-dd HH:mm");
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

            ApplyFilter(_groupKey);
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

            RefreshAll(true);
        }

        private void CboGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            _groupDim = cboGroup.SelectedIndex < 0 ? DimAction : cboGroup.SelectedIndex;
            _groupKey = string.Empty;
            RebuildGroups();
            ApplyGrid();
            UpdateSummary();
        }

        /// <summary>时间范围切换：算好起止时间写进 DateTimePicker，「自定义」才允许手工改</summary>
        private void CboRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            ApplyRangeToPickers();
            RefreshAll(true);
        }

        private void ApplyRangeToPickers()
        {
            _updating = true;
            try
            {
                DateTime now = DateTime.Now;
                DateTime start = now.Date;
                DateTime end = now;

                switch (cboRange.SelectedIndex)
                {
                    case 0: start = now.Date; break;
                    case 1: start = now.Date.AddDays(-6); break;
                    case 2: start = now.Date.AddDays(-29); break;
                    case 3: start = DateTime.Now.AddYears(-5).Date; break;
                    default: start = dtpStart.Value; end = dtpEnd.Value; break;
                }

                dtpStart.Value = start;
                dtpEnd.Value = end > start ? end : start;
                dtpStart.Enabled = cboRange.SelectedIndex == 4;
                dtpEnd.Enabled = cboRange.SelectedIndex == 4;
            }
            finally
            {
                _updating = false;
            }
        }

        private void DtpTime_ValueChanged(object sender, EventArgs e)
        {
            if (_updating) return;
            if (cboRange.SelectedIndex != 4) return;

            if (dtpEnd.Value < dtpStart.Value)
            {
                _updating = true;
                dtpEnd.Value = dtpStart.Value;
                _updating = false;
            }

            RefreshAll(true);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll(true);
            WriteOperateLog("查询", "查询操作日志：" + RangeText(), 0, true);
        }

        private void ChkAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                timerRefresh.Interval = (int)numInterval.Value * 1000;
                timerRefresh.Start();
                SetStatus("已开启自动刷新，每 " + numInterval.Value + " 秒重查一次", true);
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

        /// <summary>定时器只重查数据库，不主动读 PLC（避免频繁通讯拖慢界面）</summary>
        private void TimerRefresh_Tick(object sender, EventArgs e)
        {
            if (!Visible) return;

            RefreshAll(true);
        }

        #endregion

        #region 导出与复制

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            CopyCurrent();
        }

        private void CopyCurrent()
        {
            if (dgvLog.CurrentRow == null)
            {
                Warn("请先选中一条日志记录。");
                return;
            }

            LogRow row = dgvLog.CurrentRow.Tag as LogRow;
            if (row == null) return;

            try
            {
                string text = string.Format("[{0}] {1} | {2} | {3} | {4} | {5} | {6}",
                    row.Time, row.Source, Nvl(row.User), Nvl(row.Module), Nvl(row.Action),
                    row.Result ? "成功" : "失败", Nvl(row.Content));

                if (!string.IsNullOrEmpty(row.Ip)) text += " | IP:" + row.Ip;
                if (!string.IsNullOrEmpty(row.Machine)) text += " | 计算机:" + row.Machine;

                Clipboard.SetText(text);
                SetStatus("选中日志已复制到剪贴板", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "复制日志详情失败", LogCategory);
                Error("复制失败：" + ex.Message);
            }
        }

        /// <summary>导出当前视图为 CSV（UTF-8 BOM，Excel 打开不乱码）</summary>
        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_view.Count == 0)
            {
                Warn("当前没有可导出的记录，先调整筛选条件。");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件(*.csv)|*.csv";
                dialog.FileName = "操作日志_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                dialog.Title = "导出操作日志";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("时间,类型,用户,模块,动作,结果,操作内容,来源IP,计算机,登出时间,失败原因");

                    foreach (LogRow row in _view)
                    {
                        sb.AppendLine(string.Join(",",
                            Csv(row.Time), Csv(row.Source), Csv(row.User), Csv(row.Module), Csv(row.Action),
                            Csv(row.Result ? "成功" : "失败"), Csv(SingleLine(row.Content)), Csv(row.Ip),
                            Csv(row.Machine), Csv(row.LogoutTime), Csv(row.Message)));
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                    SetStatus("已导出 " + _view.Count + " 条 → " + dialog.FileName, true);
                    LogHelper.Info("导出操作日志 " + _view.Count + " 条 → " + dialog.FileName, LogCategory);
                    WriteOperateLog("导出", "导出操作日志 " + _view.Count + " 条（" + RangeText() + "）", 0, true);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "导出操作日志失败", LogCategory);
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

        #region PLC 采集：参数变化 / 操作事件位 → 操作日志

        /// <summary>读一轮 PLC：采集在后台线程，比对与写库回 UI 线程</summary>
        private void SyncPlcLogs(bool manual)
        {
            if (_syncing) return;

            if (!FreeSQLHelper.IsInitialized)
            {
                if (manual) Error("数据库未就绪，无法记录操作日志。");
                return;
            }

            if (_params.Count == 0 && _bits.Count == 0)
            {
                UpdatePlcState();
                if (manual)
                    Warn("没有可用的监控点：请确认程序目录下的 " + AlarmMapFileName +
                         "（里面 type 为 Int16 / Float 的报警点会作为参数监控点，可选 opEvents 配置启停事件位）。");
                return;
            }

            if (!S7PlcHelper.IsConnected())
            {
                UpdatePlcState();
                if (manual) Warn("PLC 未连接，无法读取参数。请先在主界面连接 PLC。");
                return;
            }

            _syncing = true;
            if (manual) SetStatus("正在读 PLC 参数点…", true);

            List<ParamWatch> paramsCopy = _params;
            List<BitWatch> bitsCopy = _bits;
            int db = _statusDb;
            int readBytes = _readBytes;

            Task.Run(() =>
            {
                byte[] buffer = null;
                string error = null;

                try
                {
                    buffer = S7PlcHelper.ReadDbBytes(db, 0, readBytes);
                    if (buffer == null || buffer.Length < 8)
                        error = string.Format("读取 DB{0} 失败（需要 {1} 字节，实际 {2} 字节）",
                            db, readBytes, buffer == null ? 0 : buffer.Length);
                }
                catch (Exception ex)
                {
                    error = "读 PLC 异常：" + ex.Message;
                    LogHelper.Error(ex, "读 PLC 参数点异常（操作日志）", LogCategory);
                }

                SafeInvoke(() =>
                {
                    _syncing = false;
                    ApplyPlcValues(buffer, error, paramsCopy, bitsCopy, db, manual);
                });
            });
        }

        /// <summary>比对本次采样与基线：首次只记基线；有变化就写一条操作日志</summary>
        private void ApplyPlcValues(byte[] buffer, string error, List<ParamWatch> paramList,
            List<BitWatch> bitList, int db, bool manual)
        {
            if (!string.IsNullOrEmpty(error))
            {
                SetStatus(error, false);
                UpdatePlcState();
                return;
            }

            bool firstRound = _paramLast.Count == 0 && _bitLast.Count == 0;
            int changes = 0;

            // 1) 工艺参数（Int16 / Float）：值变了 → 「参数变更」，内容带旧值 → 新值
            foreach (ParamWatch item in paramList)
            {
                double value;

                if (!TryReadNumber(buffer, item, out value)) continue;

                string key = item.Code + "@" + db + "." + item.StartByte;

                double old;
                if (_paramLast.TryGetValue(key, out old))
                {
                    if (Math.Abs(old - value) > 0.0001)
                    {
                        string content = string.Format("{0}（{1}）：{2} → {3}{4}，地址 DB{5}.{6}",
                            Nvl(item.Name), item.Code, FormatValue(old), FormatValue(value),
                            string.IsNullOrEmpty(item.Unit) ? string.Empty : " " + item.Unit,
                            db, item.DataType == "Float" ? "DBD" + item.StartByte : "DBW" + item.StartByte);

                        WriteOperateLog("参数变更", content, 0, true);
                        LogHelper.Warn("参数变化：" + content, LogCategory);
                        changes++;
                    }
                }

                _paramLast[key] = value;
            }

            // 2) 操作事件位（可选 opEvents）：位翻转 → 「启停 / 事件」留痕
            foreach (BitWatch item in bitList)
            {
                if (!TryReadBit(buffer, item, out bool bitValue)) continue;

                string key = item.Code + "@" + db + "." + item.StartByte + "." + item.Bit;

                bool oldBit;
                if (_bitLast.TryGetValue(key, out oldBit) && oldBit != bitValue)
                {
                    string content = string.Format("{0}（{1}）：{2}，地址 DB{3}.DBX{4}.{5}",
                        Nvl(item.Name), item.Code,
                        bitValue ? "置位 / 动作" : "复位 / 结束",
                        db, item.StartByte, item.Bit);

                    WriteOperateLog(item.Action, content, 0, true);
                    LogHelper.Warn("操作事件：" + content, LogCategory);
                    changes++;
                }

                _bitLast[key] = bitValue;
            }

            _lastRefresh = DateTime.Now;
            UpdatePlcState();

            if (firstRound)
            {
                SetStatus(string.Format("已采集基线：参数 {0} 个、事件位 {1} 个，之后数值变化会记日志",
                    paramList.Count, bitList.Count), true);
            }
            else if (changes == 0)
            {
                SetStatus("PLC 参数无变化，未生成新日志", true);
            }
            else
            {
                SetStatus("检测到 " + changes + " 处变化，已写入操作日志", true);
                RefreshAll(true);
            }

            if (manual && changes == 0 && !firstRound)
                LogHelper.Info("操作日志页读 PLC：无参数变化", LogCategory);
        }

        /// <summary>按类型从 DB 块里取数值（S7 为大端；Float 需按字节倒序还原）</summary>
        private static bool TryReadNumber(byte[] buffer, ParamWatch item, out double value)
        {
            value = 0;

            if (buffer == null) return false;

            if (item.DataType == "Float")
            {
                if (item.StartByte + 4 > buffer.Length) return false;

                byte[] bytes = new byte[] { buffer[item.StartByte + 3], buffer[item.StartByte + 2],
                                            buffer[item.StartByte + 1], buffer[item.StartByte] };

                value = BitConverter.ToSingle(bytes, 0) * item.Scale + item.Offset;
                return true;
            }

            if (item.StartByte + 2 > buffer.Length) return false;

            short raw = (short)((buffer[item.StartByte] << 8) | buffer[item.StartByte + 1]);
            value = raw * item.Scale + item.Offset;
            return true;
        }

        private static bool TryReadBit(byte[] buffer, BitWatch item, out bool value)
        {
            value = false;

            if (buffer == null || item.StartByte >= buffer.Length) return false;

            bool raw = ((buffer[item.StartByte] >> item.Bit) & 0x01) == 1;
            value = item.Invert ? !raw : raw;
            return true;
        }

        /// <summary>数值显示：整数不留小数，小数保留两位</summary>
        private static string FormatValue(double value)
        {
            if (Math.Abs(value - Math.Round(value)) < 0.0001) return ((long)Math.Round(value)).ToString();

            return value.ToString("0.##");
        }

        private void BtnSyncPlc_Click(object sender, EventArgs e)
        {
            SyncPlcLogs(true);
        }

        #endregion

        #region 工具方法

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

        /// <summary>写操作日志（本页动作留痕），失败只记文件日志不打断界面</summary>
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
                LogHelper.Error(ex, "写操作日志失败（操作日志页）", LogCategory);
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
                    LogHelper.Error(ex, "回到 UI 线程失败（操作日志）", LogCategory);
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
            MessageBox.Show(this, message, "操作日志", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            MessageBox.Show(this, message, "操作日志", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
