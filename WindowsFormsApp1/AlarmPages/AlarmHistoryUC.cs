using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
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
    /// 报警历史（报警页「报警历史」按钮）：按时间 / 设备 / 报警码查询历史报警记录。
    ///
    /// 做什么：
    ///   1）查询 tb_alarm：按「起止时间 + 设备 + 报警码（模糊匹配报警码或报警名称）+ 等级 + 处理状态」组合过滤，
    ///      分页显示（每页 50 条，按报警时间倒序），底部状态条显示总数 / 页码 / PLC 状态；
    ///   2）页面按日志的形式呈现：一个「日志表格」页签（每条报警一行）和一个「日志文本」页签
    ///      （按 [时间] [等级] [报警码] 名称 | 设备 | 状态 | 持续 的日志行格式输出，支持文本查找、上一个 / 下一个）；
    ///      下方详情区显示选中记录的完整字段，可确认闭环、复制详情；
    ///   3）根据 PLC 里 DB 块的数据生成报警记录：读取 tb_plc_point 中「分组=报警」且位于 DB 区的点位，
    ///      点位由 0→1 时写一条未恢复报警（tb_alarm），1→0 时自动回填恢复时间、持续秒数并置为已恢复；
    ///      支持手动读一轮，也支持按间隔「实时监视」；
    ///   4）导出：把当前查询条件下的记录导出成 CSV 日志（UTF-8 带 BOM，Excel 双击可读中文）。
    ///
    /// 数据口径：
    ///   - 报警码优先取点位 point_code，没配时用 S7 地址（DB1.DBX0.1）兜底，保证同一点位每次都写同一个码；
    ///   - 报警等级按点位名称 / 备注里的关键词判定（急停 → 紧急停机，故障/超温/超限/气压… → 故障，
    ///     提示 → 提示，其余按警告），避免在点位表里再加一列；
    ///   - 时间列统一是 19 位字符串（yyyy-MM-dd HH:mm:ss），字典序与时间先后一致，所以 SQL 里直接比字符串。
    ///
    /// 代码分成两个文件：
    ///   - AlarmHistoryUC.Designer.cs：标题栏、查询条、日志页签、详情区、状态条；
    ///   - 本文件：建列、查询、日志文本生成、PLC 报警同步、确认、导出。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class AlarmHistoryUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类：Logs\Alarm\yyyyMMdd.log</summary>
        private const string LogCategory = "Alarm";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "报警历史";

        /// <summary>时间格式，与各表 19 位字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>每页条数（表格一屏约 10 行，50 条翻页手感比较合适）</summary>
        private const int PageSize = 50;

        /// <summary>导出上限，防止误点导出把几十万条历史拖死</summary>
        private const int MaxExportRows = 5000;

        /// <summary>日志文本最多渲染多少行（全量日志交给导出）</summary>
        private const int MaxLogTextRows = 2000;

        /// <summary>等级 / 状态下拉框的「全部」选项</summary>
        private const int AllLevelIndex = 0;
        private const int AllStatusIndex = 0;

        /// <summary>报警映射表文件名（与 OEE 记录页共用同一份，放在 exe 目录）</summary>
        private const string AlarmMapFileName = "AlarmMap.json";

        /// <summary>单次最多读多少字节，防止 JSON 里写错把 DB 读爆</summary>
        private const int MaxReadBytes = 512;

        #endregion

        #region 字段

        /// <summary>实时监视定时器（读 PLC 报警点 + 刷新列表）</summary>
        private readonly Timer _watchTimer = new Timer();

        /// <summary>当前已报警的报警代码（true = 已写过未恢复记录，等恢复）；只在 UI 线程读写</summary>
        private readonly Dictionary<string, bool> _reported = new Dictionary<string, bool>();

        /// <summary>持续型报警的首次出现时间，配合 delaySec 防抖（持续够秒数才记一条）</summary>
        private readonly Dictionary<string, DateTime> _pendingSince = new Dictionary<string, DateTime>();

        /// <summary>报警点地址越界 / 类型不支持这类一次性告警，只记一次日志，别每秒刷</summary>
        private readonly HashSet<string> _warnedCodes = new HashSet<string>();

        /// <summary>报警定义（来自 AlarmMap.json，UI 线程整体替换，后台采集只取引用）</summary>
        private List<AlarmDefinition> _definitions = new List<AlarmDefinition>();

        /// <summary>映射表里配置的「每次读多少字节」（0 = 按点位自动算）</summary>
        private int _readBytes;

        /// <summary>映射表里配置的机台状态 DB 块号（仅用于状态条展示）</summary>
        private int _statusDb = 101;

        /// <summary>当前页数据（与表格行、日志文本一一对应）</summary>
        private List<Alarm> _items = new List<Alarm>();

        /// <summary>设备 Id → 名称，表格里显示设备名而不是 Id</summary>
        private readonly Dictionary<int, string> _deviceNames = new Dictionary<int, string>();

        /// <summary>首次加载是否完成</summary>
        private bool _initialized;

        /// <summary>是否有一轮查询正在跑（防重入，定时器刷新不会叠查询）</summary>
        private bool _querying;

        /// <summary>是否有一轮 PLC 同步正在跑</summary>
        private bool _syncing;

        /// <summary>程序内部改下拉框 / 时间时置 true，屏蔽联动查询</summary>
        private bool _updating;

        /// <summary>当前页码，从 1 开始</summary>
        private int _pageIndex = 1;

        /// <summary>当前条件下的总行数</summary>
        private long _total;

        #endregion

        #region 内部类型

        /// <summary>设备下拉框一项：Id=0 表示全部设备</summary>
        private sealed class DeviceOption
        {
            public int Id;
            public string Name;

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>报警映射表整体结构（对应 AlarmMap.json，与 OEE 记录页同一套字段）</summary>
        private sealed class AlarmMapConfig
        {
            public string comment = "";
            public int statusDb = 101;
            public int readBytes = 0;
            public int pollMs = 1000;
            public List<AlarmPointConfig> alarms = new List<AlarmPointConfig>();
        }

        /// <summary>单个报警点的配置（code 唯一，落库 alarm_code）</summary>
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

            /// <summary>数值上限（null 表示不判断上限）</summary>
            public double? upper = null;

            /// <summary>数值下限（null 表示不判断下限）</summary>
            public double? lower = null;

            public string unit = "";

            /// <summary>持续多少秒才记报警（防抖，0 = 立即记）</summary>
            public int delaySec = 0;

            public string description = "";
            public double scale = 1;
            public double offset = 0;
        }

        /// <summary>运行期的报警定义（由 JSON 转成，地址 / 长度都已算好）</summary>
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

            /// <summary>该点在 DB 里占多少字节</summary>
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

            /// <summary>界面 / 日志展示用的 PLC 地址：DB101.DBX0.3 / DB101.DBW2 / DB101.DBD4</summary>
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

        /// <summary>一轮 PLC 采集结果（后台线程产出，UI 线程消费，不含任何控件引用）</summary>
        private sealed class PlcSnapshot
        {
            public DateTime Time = DateTime.Now;
            public bool Connected;
            public string Error = "";

            /// <summary>DB 块号 → 从 0 字节开始读到的内容</summary>
            public readonly Dictionary<int, byte[]> Blocks = new Dictionary<int, byte[]>();

            /// <summary>采集正常：已连接且没有读块失败</summary>
            public bool Ok
            {
                get { return Connected && string.IsNullOrEmpty(Error); }
            }
        }

        #endregion

        #region 构造与生命周期

        public AlarmHistoryUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：建表格列、加载下拉框、挂定时器、查一次数据（只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            InitCombos();
            InitGrid();
            LoadDevices();
            ApplyRangePreset(true);
            SetupTimer();

            this.Disposed += AlarmHistoryUC_Disposed;

            toolTip1.SetToolTip(dtpFrom, "报警时间下限（含），精确到秒；快捷范围下拉框会直接改写这两个时间");
            toolTip1.SetToolTip(dtpTo, "报警时间上限（含）");
            toolTip1.SetToolTip(cboRange, "快捷时间范围：今日 / 近7天 / 近30天 / 全部；手动改了时间即为「自定义」");
            toolTip1.SetToolTip(txtCode, "报警码或报警名称关键字，模糊匹配；回车直接查询");
            toolTip1.SetToolTip(btnQuery, "按当前条件查询报警历史（分页，每页 50 条）");
            toolTip1.SetToolTip(btnReset, "清空条件，恢复「近7天 + 全部设备 + 全部等级 / 状态」");
            toolTip1.SetToolTip(btnExport, "把当前条件下的报警记录导出为 CSV 日志（最多 " + MaxExportRows + " 条）");
            toolTip1.SetToolTip(btnSyncPlc,
                "按 AlarmMap.json 读一轮 PLC 状态 DB：报警点置位写一条未恢复报警，复位后自动回填恢复时间与持续秒数");
            toolTip1.SetToolTip(chkWatch, "按设定间隔自动读 PLC 报警点并刷新列表，切走本页自动暂停");
            toolTip1.SetToolTip(dgvLog, "选中一行可在下方查看完整字段；双击可直接查看详情");
            toolTip1.SetToolTip(txtLogText, "日志文本视图：一行一条报警，可用上方「查找」定位关键字");
            toolTip1.SetToolTip(btnAck, "把选中的报警标记为已确认，记录确认人与确认时间");
            toolTip1.SetToolTip(btnCopy, "把详情内容复制到剪贴板，便于贴到交接记录 / 维修单");

            QueryPage(1);
            LoadAlarmMap();
            UpdatePlcState();

            _initialized = true;
        }

        /// <summary>每次显示：设备台账 / 点位配置可能被改过，重查一次；有勾选监视则恢复定时器</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            if (!_initialized) return;

            LoadDevices();
            QueryPage(_pageIndex);
            UpdatePlcState();

            if (chkWatch.Checked) _watchTimer.Start();
        }

        /// <summary>页面切走时停定时器，不让后台空跑</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                if (_initialized && chkWatch.Checked) _watchTimer.Start();
            }
            else
            {
                _watchTimer.Stop();
            }
        }

        private void AlarmHistoryUC_Disposed(object sender, EventArgs e)
        {
            try
            {
                _watchTimer.Stop();
                _watchTimer.Dispose();
            }
            catch
            {
                // 页面销毁阶段的异常不再处理
            }
        }

        /// <summary>事件集中挂载（Designer 只负责布局）</summary>
        private void WireEvents()
        {
            btnQuery.Click += BtnQuery_Click;
            btnReset.Click += BtnReset_Click;
            btnExport.Click += BtnExport_Click;
            btnSyncPlc.Click += BtnSyncPlc_Click;
            btnAck.Click += BtnAck_Click;
            btnCopy.Click += BtnCopy_Click;
            btnPrev.Click += BtnPrev_Click;
            btnNext.Click += BtnNext_Click;
            btnFindPrev.Click += BtnFindPrev_Click;
            btnFindNext.Click += BtnFindNext_Click;

            cboRange.SelectedIndexChanged += CboRange_SelectedIndexChanged;
            cboDevice.SelectedIndexChanged += Filter_Changed;
            cboLevel.SelectedIndexChanged += Filter_Changed;
            cboStatus.SelectedIndexChanged += Filter_Changed;

            chkWatch.CheckedChanged += ChkWatch_CheckedChanged;
            numInterval.ValueChanged += NumInterval_ValueChanged;

            txtCode.KeyDown += TxtCode_KeyDown;
            txtFind.KeyDown += TxtFind_KeyDown;

            dtpFrom.ValueChanged += DtpTime_ValueChanged;
            dtpTo.ValueChanged += DtpTime_ValueChanged;

            dgvLog.SelectionChanged += DgvLog_SelectionChanged;
            dgvLog.CellDoubleClick += DgvLog_CellDoubleClick;
        }

        #endregion

        #region 界面初始化

        /// <summary>等级 / 状态 / 范围三个下拉框的选项（顺序与枚举值严格对应，别随意调整）</summary>
        private void InitCombos()
        {
            _updating = true;
            try
            {
                cboRange.Items.Clear();
                cboRange.Items.AddRange(new object[] { "今日", "近7天", "近30天", "全部", "自定义" });
                cboRange.SelectedIndex = 1;

                cboLevel.Items.Clear();
                cboLevel.Items.AddRange(new object[] { "全部等级", "提示", "警告", "故障", "紧急停机" });
                cboLevel.SelectedIndex = AllLevelIndex;

                cboStatus.Items.Clear();
                cboStatus.Items.AddRange(new object[] { "全部状态", "未恢复", "已恢复", "已确认" });
                cboStatus.SelectedIndex = AllStatusIndex;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>日志表格建列：列宽固定 + 说明列 Fill，行高与表头按设计尺寸走</summary>
        private void InitGrid()
        {
            dgvLog.ColumnHeadersHeight = 32;
            dgvLog.RowTemplate.Height = 28;
            dgvLog.Columns.Clear();
            dgvLog.AutoGenerateColumns = false;

            AddColumn("cTime", "报警时间", 142);
            AddColumn("cLevel", "等级", 70);
            AddColumn("cCode", "报警码", 132);
            AddColumn("cName", "报警名称", 210);
            AddColumn("cDevice", "设备", 120);
            AddColumn("cSource", "来源", 62);
            AddColumn("cStatus", "状态", 72);
            AddColumn("cDuration", "持续(秒)", 78);
            AddColumn("cRecover", "恢复时间", 142);
            AddFillColumn("cDesc", "说明");

            dgvLog.Columns["cLevel"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLog.Columns["cSource"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLog.Columns["cStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLog.Columns["cDuration"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvLog.Columns["cCode"].ToolTipText = "报警码 / 报警名称在查询条里模糊匹配";
            dgvLog.Columns["cStatus"].ToolTipText = "未恢复 / 已恢复（PLC 点位回落自动回填）/ 已确认（人工闭环）";
            dgvLog.Columns["cDuration"].ToolTipText = "从触发到恢复的秒数；未恢复时为 0";
        }

        private void AddColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.Width = width;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvLog.Columns.Add(column);
        }

        private void AddFillColumn(string name, string header)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.MinimumWidth = 160;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.ReadOnly = true;
            dgvLog.Columns.Add(column);
        }

        /// <summary>设备下拉框：全部设备 + tb_device 台账；尽量保留用户已选中的设备</summary>
        private void LoadDevices()
        {
            int selected = SelectedDeviceId();

            List<DeviceOption> options = new List<DeviceOption>();
            options.Add(new DeviceOption { Id = 0, Name = "全部设备" });

            _deviceNames.Clear();

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    List<Device> devices = FreeSQLHelper.GetList<Device>(null, d => d.Id, true) ?? new List<Device>();

                    foreach (Device device in devices)
                    {
                        if (device == null) continue;

                        string name = string.IsNullOrWhiteSpace(device.DeviceName)
                            ? "设备" + device.Id
                            : device.DeviceName;

                        options.Add(new DeviceOption { Id = device.Id, Name = name });
                        _deviceNames[device.Id] = name;
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取设备台账失败", LogCategory);
            }

            _updating = true;
            try
            {
                cboDevice.BeginUpdate();
                cboDevice.Items.Clear();

                foreach (DeviceOption option in options)
                {
                    cboDevice.Items.Add(option);
                }

                int index = 0;
                for (int i = 0; i < cboDevice.Items.Count; i++)
                {
                    DeviceOption option = cboDevice.Items[i] as DeviceOption;
                    if (option != null && option.Id == selected)
                    {
                        index = i;
                        break;
                    }
                }

                cboDevice.SelectedIndex = index;
            }
            finally
            {
                cboDevice.EndUpdate();
                _updating = false;
            }
        }

        /// <summary>快捷时间范围：只在「今日 / 近7天 / 近30天 / 全部」时改写起止时间，自定义不改</summary>
        private void ApplyRangePreset(bool force)
        {
            _updating = true;
            try
            {
                DateTime now = DateTime.Now;
                DateTime today = now.Date;

                switch (cboRange.SelectedIndex)
                {
                    case 0:     // 今日
                        dtpFrom.Value = today;
                        dtpTo.Value = now;
                        break;
                    case 1:     // 近7天
                        dtpFrom.Value = today.AddDays(-6);
                        dtpTo.Value = now;
                        break;
                    case 2:     // 近30天
                        dtpFrom.Value = today.AddDays(-29);
                        dtpTo.Value = now;
                        break;
                    case 3:     // 全部：从 2020-01-01 起，避免 SQLite 里出现异常早的时间
                        dtpFrom.Value = new DateTime(2020, 1, 1);
                        dtpTo.Value = now;
                        break;
                    default:    // 自定义：不动用户选好的时间
                        if (!force) return;
                        dtpFrom.Value = today.AddDays(-6);
                        dtpTo.Value = now;
                        break;
                }
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>监视定时器：默认 10 秒一轮，最小 3 秒（再快 SQLite 写库会明显卡）</summary>
        private void SetupTimer()
        {
            _watchTimer.Interval = WatchIntervalMs();
            _watchTimer.Tick += WatchTimer_Tick;
        }

        private int WatchIntervalMs()
        {
            int seconds = (int)numInterval.Value;
            if (seconds < 3) seconds = 3;

            return seconds * 1000;
        }

        #endregion

        #region 查询

        /// <summary>
        /// 按当前条件查询一页报警记录。
        /// 全部走 FreeSql 链式查询：时间列是 19 位字符串，字典序与时间先后一致，
        /// 所以用 string.CompareTo 直接比较字符串即可（FreeSql 会翻译成 SQL 的 >= / &lt;=），不必做类型转换。
        /// </summary>
        private void QueryPage(int pageIndex)
        {
            if (_querying) return;

            if (pageIndex < 1) pageIndex = 1;

            if (!FreeSQLHelper.IsInitialized)
            {
                _items = new List<Alarm>();
                _total = 0;
                ApplyGrid();
                ApplyLogText(string.Empty, "数据库未就绪：请先在主界面完成数据库初始化，再查询报警历史。");
                SetStatus("数据库未就绪，无法查询报警历史。", false);
                return;
            }

            DateTime from = dtpFrom.Value;
            DateTime to = dtpTo.Value;

            // 起止时间被用户反着选时对调，避免查不到数据还以为是没记录
            if (from > to)
            {
                DateTime temp = from;
                from = to;
                to = temp;
            }

            _querying = true;

            try
            {
                ISelect<Alarm> query = BuildAlarmQuery(from, to);

                long total = query.Count();

                long totalPages = total == 0 ? 0 : (long)Math.Ceiling(total / (double)PageSize);
                if (totalPages > 0 && pageIndex > totalPages) pageIndex = (int)totalPages;

                List<Alarm> items = total == 0
                    ? new List<Alarm>()
                    : query.OrderByDescending(a => a.AlarmTime)
                           .OrderByDescending(a => a.Id)
                           .Page(pageIndex, PageSize)
                           .ToList();

                _items = items ?? new List<Alarm>();
                _total = total;
                _pageIndex = pageIndex;

                ApplyGrid();
                ApplyLogText(BuildLogHeader(from, to, total, totalPages, _items.Count), string.Empty);
                UpdateSummary();
            }
            catch (Exception ex)
            {
                _items = new List<Alarm>();
                _total = 0;

                ApplyGrid();
                ApplyLogText(string.Empty, "查询失败：" + ex.Message);
                lblPage.Text = "第 1 / 1 页";
                SetStatus("查询报警历史失败：" + ex.Message, false);
                LogHelper.Error(ex, "查询报警历史失败", LogCategory);
            }
            finally
            {
                _querying = false;
            }
        }

        /// <summary>
        /// 组装查询：时间范围 + 设备 + 报警码（模糊匹配报警码或名称）+ 等级 + 状态。
        /// 条件都是追加在同一个 ISelect 上的，FreeSql 会拼成一条带 AND 的 SQL，
        /// 调用方可以继续 .OrderByDescending / .Page / .Limit 链式使用。
        /// </summary>
        private ISelect<Alarm> BuildAlarmQuery(DateTime from, DateTime to)
        {
            string fromText = from.ToString(TimeFormat);
            string toText = to.ToString(TimeFormat);

            ISelect<Alarm> query = FreeSQLHelper.Select<Alarm>();
            query = query.Where(a => a.AlarmTime.CompareTo(fromText) >= 0 &&
                                     a.AlarmTime.CompareTo(toText) <= 0);

            int deviceId = SelectedDeviceId();
            if (deviceId > 0)
            {
                int target = deviceId;
                query = query.Where(a => a.DeviceId == target);
            }

            string code = (txtCode.Text ?? string.Empty).Trim();
            if (code.Length > 0)
            {
                string keyword = code;
                query = query.Where(a => a.AlarmCode.Contains(keyword) || a.AlarmName.Contains(keyword));
            }

            int level = SelectedLevel();
            if (level > 0)
            {
                int targetLevel = level;
                query = query.Where(a => a.AlarmLevel == targetLevel);
            }

            int status = SelectedStatus();
            if (status >= 0)
            {
                int targetStatus = status;
                query = query.Where(a => a.Status == targetStatus);
            }

            return query;
        }

        /// <summary>表格回填：行 Tag 存 Alarm，选中即可看详情</summary>
        private void ApplyGrid()
        {
            if (dgvLog == null || dgvLog.IsDisposed || dgvLog.Columns.Count == 0) return;

            dgvLog.SuspendLayout();
            try
            {
                dgvLog.Rows.Clear();

                foreach (Alarm alarm in _items)
                {
                    if (alarm == null) continue;

                    int index = dgvLog.Rows.Add(
                        alarm.AlarmTime,
                        LevelText(alarm.AlarmLevel),
                        alarm.AlarmCode,
                        alarm.AlarmName,
                        DeviceName(alarm.DeviceId),
                        SourceText(alarm.Source),
                        StatusText(alarm.Status),
                        alarm.DurationSec,
                        string.IsNullOrEmpty(alarm.RecoverTime) ? "—" : alarm.RecoverTime,
                        alarm.Description);

                    DataGridViewRow row = dgvLog.Rows[index];
                    row.Tag = alarm;
                    ApplyRowStyle(row, alarm);
                }

                // 刷新后不要自动选中第一行，否则详情区会被第一条记录占住
                dgvLog.ClearSelection();
                dgvLog.CurrentCell = null;
            }
            finally
            {
                dgvLog.ResumeLayout();
            }

            ShowDetail(null);
        }

        /// <summary>按等级上色；未恢复的记录整行淡红底，确认过的置灰，日志味道更直观</summary>
        private void ApplyRowStyle(DataGridViewRow row, Alarm alarm)
        {
            Color levelColor = LevelColor(alarm.AlarmLevel);

            row.Cells["cLevel"].Style.ForeColor = levelColor;
            row.Cells["cLevel"].Style.Font = new Font(dgvLog.Font, FontStyle.Bold);

            row.Cells["cStatus"].Style.ForeColor = StatusColor(alarm.Status);
            row.Cells["cCode"].Style.Font = new Font("Consolas", 9F, FontStyle.Regular);

            if (alarm.Status == (int)AlarmStatus.Unrecovered)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 246, 246);
            }
            else if (alarm.Status == (int)AlarmStatus.Confirmed)
            {
                row.DefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 130);
            }

            if (alarm.AlarmLevel == (int)AlarmSeverity.Emergency)
                row.Cells["cName"].Style.Font = new Font(dgvLog.Font, FontStyle.Bold);
        }

        #endregion

        #region 日志文本

        /// <summary>日志头：把当前查询条件写清楚，贴给别人时不用再解释口径</summary>
        private string BuildLogHeader(DateTime from, DateTime to, long total, long totalPages, int pageRows)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("# ===== 报警历史日志 =====");
            sb.AppendFormat("# 时间范围：{0} ~ {1}{2}", from.ToString(TimeFormat), to.ToString(TimeFormat), Environment.NewLine);

            string deviceText = SelectedDeviceId() > 0
                ? DeviceName(SelectedDeviceId())
                : "全部设备";
            sb.AppendFormat("# 设备：{0}    等级：{1}    状态：{2}    报警码：{3}{4}",
                deviceText,
                cboLevel.SelectedItem as string ?? "全部等级",
                cboStatus.SelectedItem as string ?? "全部状态",
                string.IsNullOrWhiteSpace(txtCode.Text) ? "*" : txtCode.Text.Trim(),
                Environment.NewLine);

            sb.AppendFormat("# 共 {0} 条，第 {1} / {2} 页，本页 {3} 条，查询时间 {4}{5}",
                total,
                totalPages <= 0 ? 1 : _pageIndex,
                totalPages <= 0 ? 1 : totalPages,
                pageRows,
                DateTime.Now.ToString(TimeFormat),
                Environment.NewLine);

            sb.AppendLine("# ---------------------------------------------------------------------------------");

            return sb.ToString();
        }

        /// <summary>渲染日志文本（带等级配色）</summary>
        private void ApplyLogText(string header, string emptyTip)
        {
            if (txtLogText == null || txtLogText.IsDisposed) return;

            txtLogText.SuspendLayout();
            try
            {
                txtLogText.Clear();
                txtLogText.SelectionColor = Color.FromArgb(90, 96, 104);

                if (!string.IsNullOrEmpty(header)) AppendLogLine(header, Color.FromArgb(90, 96, 104));

                if (!string.IsNullOrEmpty(emptyTip))
                {
                    AppendLogLine(emptyTip, Color.FromArgb(192, 0, 0));
                    return;
                }

                if (_items.Count == 0)
                {
                    AppendLogLine("（当前条件下没有报警记录）", Color.FromArgb(144, 147, 153));
                    return;
                }

                int count = 0;

                foreach (Alarm alarm in _items)
                {
                    if (alarm == null) continue;

                    AppendLogLine(FormatLogLine(alarm), LevelColor(alarm.AlarmLevel));

                    count++;
                    if (count >= MaxLogTextRows) break;
                }

                AppendLogLine(string.Empty, Color.Black);
                AppendLogLine(string.Format("# 本页结束（{0} 条）。需要更多请翻页，或点「导出日志」拿全量 CSV。", count),
                    Color.FromArgb(144, 147, 153));
            }
            finally
            {
                txtLogText.ResumeLayout();
                txtLogText.SelectionStart = 0;
                txtLogText.SelectionLength = 0;
            }
        }

        /// <summary>单条记录的日志行：[时间] [等级] [报警码] 名称 | 设备 | 来源 | 状态 | 持续 | 说明</summary>
        private string FormatLogLine(Alarm alarm)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat("[{0}] [{1}] [{2}] {3}",
                alarm.AlarmTime,
                LevelText(alarm.AlarmLevel),
                alarm.AlarmCode,
                alarm.AlarmName);

            sb.AppendFormat(" | 设备={0} | 来源={1} | 状态={2} | 持续={3}s",
                DeviceName(alarm.DeviceId),
                SourceText(alarm.Source),
                StatusText(alarm.Status),
                alarm.DurationSec);

            if (!string.IsNullOrEmpty(alarm.RecoverTime))
                sb.AppendFormat(" | 恢复={0}", alarm.RecoverTime);

            if (!string.IsNullOrEmpty(alarm.ConfirmUser))
                sb.AppendFormat(" | 确认={0}({1})", alarm.ConfirmUser, alarm.ConfirmTime);

            if (!string.IsNullOrEmpty(alarm.Description))
                sb.AppendFormat(" | 说明={0}", alarm.Description);

            return sb.ToString();
        }

        /// <summary>往 RichTextBox 追加一行（自动带上换行与配色）</summary>
        private void AppendLogLine(string text, Color color)
        {
            txtLogText.SelectionStart = txtLogText.TextLength;
            txtLogText.SelectionLength = 0;
            txtLogText.SelectionColor = color;
            txtLogText.AppendText((text ?? string.Empty) + Environment.NewLine);
        }

        /// <summary>文本查找：找不到时回绕到开头 / 结尾再找一次</summary>
        private void FindText(bool forward)
        {
            string key = (txtFind.Text ?? string.Empty).Trim();
            if (key.Length == 0)
            {
                SetStatus("请先在「查找」框里输入关键字。", false);
                return;
            }

            if (txtLogText.TextLength == 0)
            {
                SetStatus("日志文本为空，先查询后再查找。", false);
                return;
            }

            int start = forward
                ? txtLogText.SelectionStart + txtLogText.SelectionLength
                : Math.Max(0, txtLogText.SelectionStart - 1);

            RichTextBoxFinds options = forward ? RichTextBoxFinds.None : RichTextBoxFinds.Reverse;

            int index = txtLogText.Find(key, start, options);
            if (index < 0)
            {
                index = forward
                    ? txtLogText.Find(key, 0, RichTextBoxFinds.None)
                    : txtLogText.Find(key, txtLogText.TextLength, RichTextBoxFinds.Reverse);
            }

            if (index < 0)
            {
                SetStatus("日志文本里没有找到：" + key, false);
                return;
            }

            tabLog.SelectedTab = tabPageText;
            txtLogText.Select(index, key.Length);
            txtLogText.ScrollToCaret();
            txtLogText.Focus();

            SetStatus(string.Format("已定位「{0}」（第 {1} 个字符）", key, index), true);
        }

        #endregion

        #region 详情与确认

        private Alarm SelectedAlarm()
        {
            if (dgvLog == null || dgvLog.IsDisposed) return null;

            DataGridViewRow row = dgvLog.CurrentRow;
            return row == null ? null : row.Tag as Alarm;
        }

        /// <summary>详情区：选中记录的全部字段（null 时显示提示语）</summary>
        private void ShowDetail(Alarm alarm)
        {
            if (txtDetail == null || txtDetail.IsDisposed) return;

            if (alarm == null)
            {
                lblDetailTitle.Text = "报警详情（在日志表格里选中一条记录即可查看完整字段）";
                txtDetail.Text = "报警编号：—\r\n" +
                                 "提示：日志表格选中某一行，这里会显示该条报警的全部字段；也可以切到「日志文本」用查找定位。";
                btnAck.Enabled = false;
                return;
            }

            lblDetailTitle.Text = string.Format("报警详情 —— [{0}] {1}（{2}）",
                alarm.AlarmCode, alarm.AlarmName, StatusText(alarm.Status));

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("报警编号：{0}    报警码：{1}    等级：{2}    来源：{3}{4}",
                alarm.Id, alarm.AlarmCode, LevelText(alarm.AlarmLevel), SourceText(alarm.Source), Environment.NewLine);
            sb.AppendFormat("报警名称：{0}{1}", alarm.AlarmName, Environment.NewLine);
            sb.AppendFormat("设备：{0}（Id={1}）    工位：{2}{3}",
                DeviceName(alarm.DeviceId), alarm.DeviceId,
                alarm.StationId <= 0 ? "—" : alarm.StationId.ToString(), Environment.NewLine);
            sb.AppendFormat("触发时间：{0}    恢复时间：{1}    持续：{2} 秒{3}",
                alarm.AlarmTime,
                string.IsNullOrEmpty(alarm.RecoverTime) ? "未恢复" : alarm.RecoverTime,
                alarm.DurationSec, Environment.NewLine);
            sb.AppendFormat("处理状态：{0}    确认人：{1}    确认时间：{2}{3}",
                StatusText(alarm.Status),
                string.IsNullOrEmpty(alarm.ConfirmUser) ? "—" : alarm.ConfirmUser,
                string.IsNullOrEmpty(alarm.ConfirmTime) ? "—" : alarm.ConfirmTime,
                Environment.NewLine);
            sb.AppendFormat("记录创建：{0}{1}", alarm.CreateTime, Environment.NewLine);
            sb.AppendLine();
            sb.AppendFormat("说明：{0}{1}", string.IsNullOrEmpty(alarm.Description) ? "—" : alarm.Description, Environment.NewLine);
            sb.AppendFormat("处置方式：{0}", string.IsNullOrEmpty(alarm.HandleMethod) ? "—" : alarm.HandleMethod);

            txtDetail.Text = sb.ToString();
            btnAck.Enabled = alarm.Status != (int)AlarmStatus.Confirmed;
        }

        /// <summary>确认闭环：只改状态 / 确认人 / 确认时间三列，不动别人刚写的数据</summary>
        private void Acknowledge(Alarm target)
        {
            if (target == null)
            {
                SetStatus("请先在日志表格里选中一条报警记录。", false);
                return;
            }

            if (target.Status == (int)AlarmStatus.Confirmed)
            {
                SetStatus("该条报警已确认：" + target.AlarmCode + " " + target.AlarmName, true);
                return;
            }

            if (!FreeSQLHelper.IsInitialized || target.Id <= 0)
            {
                Error("数据库未就绪或记录缺少主键，无法确认。");
                return;
            }

            string user = CurrentUserName();

            try
            {
                int rows = FreeSQLHelper.Update<Alarm>(a => a.Id == target.Id, a => new Alarm
                {
                    Status = (int)AlarmStatus.Confirmed,
                    ConfirmUser = Cut(user, 50),
                    ConfirmTime = DateTime.Now.ToString(TimeFormat)
                });

                if (rows <= 0)
                {
                    Error("确认失败：记录可能已被删除。");
                    return;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "确认报警失败：" + target.AlarmCode, LogCategory);
                Error("确认失败：" + ex.Message);
                return;
            }

            WriteOperateLog("确认报警", target.AlarmCode + " " + target.AlarmName, target.Id, true);
            LogHelper.Info(string.Format("确认报警 [{0}] {1}，确认人 {2}", target.AlarmCode, target.AlarmName, user),
                LogCategory);

            QueryPage(_pageIndex);
            SetStatus(string.Format("已确认：{0} {1}（{2}）", target.AlarmCode, target.AlarmName, user), true);
        }

        #endregion

        #region PLC 报警同步（按 AlarmMap.json 读 DB 块 → 生成 / 闭环报警记录）

        /// <summary>报警映射表路径：exe 目录下的 AlarmMap.json（与 OEE 记录页共用同一份）</summary>
        private static string AlarmMapPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AlarmMapFileName); }
        }

        /// <summary>
        /// 读取报警映射表。AlarmMap.json 里定义每个报警点的 DB 号 / 起始字节 / 位 / 类型 /
        /// 上下限 / 防抖秒数 / 等级，本页按同一份表判定，历史里的报警码与「当前报警」页完全一致。
        /// 文件缺失时只提示，不改动已有定义（避免运行中被误清空）。
        /// </summary>
        private void LoadAlarmMap()
        {
            if (!File.Exists(AlarmMapPath))
            {
                _definitions = new List<AlarmDefinition>();
                LogHelper.Warn("未找到报警映射表 " + AlarmMapFileName + "，PLC 报警同步不可用", LogCategory);
                return;
            }

            try
            {
                string json = File.ReadAllText(AlarmMapPath, Encoding.UTF8);
                AlarmMapConfig map = JsonConvert.DeserializeObject<AlarmMapConfig>(json);

                if (map == null || map.alarms == null || map.alarms.Count == 0)
                    throw new Exception("内容为空或缺少 alarms 节点");

                _statusDb = map.statusDb > 0 ? map.statusDb : 101;
                _readBytes = map.readBytes > 0 ? Math.Min(map.readBytes, MaxReadBytes) : 0;

                _definitions = BuildDefinitions(map);

                // 重启 / 重新进入页面：把库里还没恢复的报警认回来，避免同一条被重复写
                LoadOpenAlarmState();

                LogHelper.Info(string.Format("报警映射表已加载：{0} 个报警点，状态块 DB{1}",
                    _definitions.Count, _statusDb), LogCategory);
            }
            catch (Exception ex)
            {
                _definitions = new List<AlarmDefinition>();
                LogHelper.Error(ex, "读取报警映射表失败", LogCategory);
                SetStatus("读取 " + AlarmMapFileName + " 失败：" + ex.Message, false);
            }
        }

        /// <summary>JSON 配置 → 运行期定义：补默认值、去重、算好地址长度</summary>
        private List<AlarmDefinition> BuildDefinitions(AlarmMapConfig map)
        {
            List<AlarmDefinition> list = new List<AlarmDefinition>();
            HashSet<string> codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            int defaultDb = map.statusDb > 0 ? map.statusDb : 101;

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

                if (type != "BOOL" && !def.Upper.HasValue && !def.Lower.HasValue)
                {
                    LogHelper.Warn("数值型报警点没有配置上限/下限，永远不会触发：" + def.Code, LogCategory);
                    continue;
                }

                list.Add(def);
            }

            return list;
        }

        /// <summary>把库里「未恢复」的报警码读回内存，重启后不会给同一报警再写一条</summary>
        private void LoadOpenAlarmState()
        {
            _reported.Clear();
            _pendingSince.Clear();

            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                List<Alarm> open = FreeSQLHelper.GetList<Alarm>(
                    a => a.Status == (int)AlarmStatus.Unrecovered, a => a.AlarmTime, false);

                if (open == null) return;

                foreach (Alarm alarm in open)
                {
                    if (alarm == null || string.IsNullOrEmpty(alarm.AlarmCode)) continue;
                    _reported[alarm.AlarmCode] = true;
                }

                if (open.Count > 0)
                    LogHelper.Info("已接管未闭环报警 " + open.Count + " 条", LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取未恢复报警失败", LogCategory);
            }
        }

        /// <summary>读一轮 PLC（按钮 / 定时器都走这里）：采集在后台线程，判定与写库回 UI 线程</summary>
        private void SyncPlcAlarms(bool manual)
        {
            if (_syncing) return;

            if (_definitions.Count == 0)
            {
                UpdatePlcState();
                if (manual)
                    Warn("没有可用的报警定义：请确认程序目录下的 " + AlarmMapFileName +
                         "（可在「OEE 记录」页点「生成预设」生成模板）。");
                return;
            }

            if (!FreeSQLHelper.IsInitialized)
            {
                if (manual) Error("数据库未就绪，无法生成报警记录。");
                return;
            }

            _syncing = true;
            if (manual) SetStatus("正在按映射表读取 PLC 报警点…", true);

            // 后台线程只读快照，界面上的字段一律不碰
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

        /// <summary>按映射表需要的 DB 块整体读一遍（一次 ReadDbBytes 拿够字节，比逐点读快得多）</summary>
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

        /// <summary>每个 DB 块要读多少字节：点位占用结束位置的最大值，映射表配了 readBytes 就取大者</summary>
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

        /// <summary>
        /// 用一轮快照判定报警并落库：升沿（含持续够 delaySec）写一条未恢复记录，
        /// 降沿回填恢复时间 / 持续秒数。判定全部在 UI 线程做，状态字典不用加锁。
        /// </summary>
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

                // 取不到值（地址越界等）：本轮跳过，不改状态，避免误恢复
                if (!TryEvaluate(def, snap, out active, out valueText)) continue;

                bool reported;
                _reported.TryGetValue(def.Code, out reported);

                if (active && !reported)
                {
                    // 防抖：连续满足 delaySec 秒后才真正记一条，闪断不记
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

            string summary = string.Format("PLC 报警同步：新增 {0} 条，恢复 {1} 条，失败 {2} 条（{3}）",
                created, recovered, issues.Count, now.ToString("HH:mm:ss"));

            UpdatePlcState();

            if (created > 0)
                QueryPage(1);
            else if (recovered > 0)
                QueryPage(_pageIndex);

            if (manual || created > 0 || recovered > 0)
                SetStatus(summary, issues.Count == 0);

            if (issues.Count > 0)
            {
                LogHelper.Warn(summary + Environment.NewLine + string.Join(Environment.NewLine, issues.ToArray()),
                    LogCategory);
            }

            if (manual)
            {
                MessageBox.Show(this,
                    summary + (issues.Count == 0
                        ? string.Empty
                        : Environment.NewLine + Environment.NewLine + "出错点位：" + Environment.NewLine +
                          string.Join(Environment.NewLine, issues.ToArray())),
                    "读取 PLC 报警", MessageBoxButtons.OK,
                    issues.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 判断一个点位当前是否处于报警状态。
        /// 返回 false 表示本轮取不到值（块没读到 / 地址越界 / 类型不支持），调用方应跳过该点。
        /// </summary>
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
                // S7 的 Real 是大端，BitConverter 要小端，四个字节倒序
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

        /// <summary>地址越界：每个点只记一次日志，返回 false 让调用方跳过本轮判定</summary>
        private bool WarnOutOfRange(AlarmDefinition def)
        {
            if (_warnedCodes.Add(def.Code + ":range"))
            {
                LogHelper.Warn("报警点地址超出读取范围，请检查映射表：" + def.Code + " " + def.AddressText, LogCategory);
            }

            return false;
        }

        /// <summary>
        /// 触发一条报警：库里已有同码未恢复记录就不再写（可能是别的页面写的或重启前留下的）。
        /// 返回 true 表示本次真的新增了一行。
        /// </summary>
        private bool TriggerAlarm(AlarmDefinition def, string valueText, DateTime now)
        {
            if (def == null) return false;

            if (FreeSQLHelper.Exists<Alarm>(a => a.AlarmCode == def.Code
                                                && a.Status == (int)AlarmStatus.Unrecovered))
                return false;

            string description = def.Description;
            if (!string.IsNullOrEmpty(valueText)) description = description + "（" + valueText + "）";

            Alarm alarm = new Alarm();
            alarm.AlarmCode = Cut(def.Code, 50);
            alarm.AlarmName = Cut(def.Name, 100);
            alarm.AlarmLevel = def.Level;
            alarm.Source = def.Source;
            alarm.DeviceId = MonitorDeviceId();
            alarm.StationId = 0;
            alarm.AlarmTime = now.ToString(TimeFormat);
            alarm.RecoverTime = string.Empty;
            alarm.DurationSec = 0;
            alarm.Status = (int)AlarmStatus.Unrecovered;
            alarm.ConfirmUser = string.Empty;
            alarm.ConfirmTime = string.Empty;
            alarm.Description = Cut(description, 500);
            alarm.HandleMethod = "现场排查后在 PLC 复位该报警点；本页自动置为已恢复，再点「确认闭环」留痕";
            alarm.CreateTime = alarm.AlarmTime;

            FreeSQLHelper.Insert(alarm);

            LogHelper.Warn(string.Format("触发报警 [{0}] {1}，等级 {2}，地址 {3}，{4}",
                alarm.AlarmCode, alarm.AlarmName, LevelText(alarm.AlarmLevel), def.AddressText, description), LogCategory);

            if (alarm.AlarmLevel >= (int)AlarmSeverity.Emergency)
                LogHelper.Error("出现紧急停机级报警：" + alarm.AlarmCode + " " + alarm.AlarmName, LogCategory);

            return true;
        }

        /// <summary>报警恢复：把该码最近一条未恢复记录改成已恢复，并回填恢复时间与持续秒数</summary>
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

        /// <summary>状态条右侧：PLC 连接状态 + 映射表里的报警点数量</summary>
        private void UpdatePlcState()
        {
            if (lblPlcState == null || lblPlcState.IsDisposed) return;

            bool connected = S7PlcHelper.IsConnected();
            int count = _definitions.Count;

            if (connected)
            {
                lblPlcState.Text = "PLC：已连接 · 报警点 " + count + " 个";
                lblPlcState.ForeColor = Color.FromArgb(22, 128, 61);
            }
            else
            {
                lblPlcState.Text = count > 0 ? "PLC：未连接 · 报警点 " + count + " 个" : "PLC：未连接";
                lblPlcState.ForeColor = Color.FromArgb(192, 0, 0);
            }
        }

        #endregion

        #region 导出

        /// <summary>导出当前条件下的报警记录（CSV，UTF-8 带 BOM）</summary>
        private void ExportLog()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                Error("数据库未就绪，无法导出。");
                return;
            }

            DateTime from = dtpFrom.Value;
            DateTime to = dtpTo.Value;
            if (from > to)
            {
                DateTime temp = from;
                from = to;
                to = temp;
            }

            List<Alarm> rows;

            try
            {
                rows = BuildAlarmQuery(from, to)
                    .OrderByDescending(a => a.AlarmTime)
                    .OrderByDescending(a => a.Id)
                    .Limit(MaxExportRows)
                    .ToList() ?? new List<Alarm>();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出报警历史失败（查询阶段）", LogCategory);
                Error("导出失败：" + ex.Message);
                return;
            }

            if (rows.Count == 0)
            {
                SetStatus("当前条件下没有可导出的记录。", false);
                MessageBox.Show(this, "当前条件下没有可导出的记录。", "导出日志",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV 文件|*.csv";
            dialog.FileName = string.Format("报警历史_{0}.csv", DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(string.Join(",", new[]
                {
                    "报警时间", "等级", "报警码", "报警名称", "设备", "来源", "状态",
                    "持续(秒)", "恢复时间", "确认人", "确认时间", "说明", "处置方式"
                }));

                foreach (Alarm alarm in rows)
                {
                    if (alarm == null) continue;

                    sb.AppendLine(string.Join(",", new[]
                    {
                        Csv(alarm.AlarmTime),
                        Csv(LevelText(alarm.AlarmLevel)),
                        Csv(alarm.AlarmCode),
                        Csv(alarm.AlarmName),
                        Csv(DeviceName(alarm.DeviceId)),
                        Csv(SourceText(alarm.Source)),
                        Csv(StatusText(alarm.Status)),
                        Csv(alarm.DurationSec.ToString()),
                        Csv(alarm.RecoverTime),
                        Csv(alarm.ConfirmUser),
                        Csv(alarm.ConfirmTime),
                        Csv(alarm.Description),
                        Csv(alarm.HandleMethod)
                    }));
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                LogHelper.Info("导出报警历史：" + dialog.FileName + "（" + rows.Count + " 条）", LogCategory);
                WriteOperateLog("导出日志", dialog.FileName + " 共 " + rows.Count + " 条", 0, true);

                SetStatus(string.Format("已导出 {0} 条到 {1}{2}", rows.Count, dialog.FileName,
                    rows.Count >= MaxExportRows ? "（已达上限，请缩小时间范围）" : string.Empty), true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出报警历史失败", LogCategory);
                Error("导出失败：" + ex.Message);
            }
        }

        /// <summary>CSV 字段转义：含逗号 / 引号 / 换行时整体加引号</summary>
        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region 事件处理

        private void BtnQuery_Click(object sender, EventArgs e)
        {
            QueryPage(1);
        }

        /// <summary>重置：回到「近7天 + 全部设备 + 全部等级 / 状态 + 无关键字」</summary>
        private void BtnReset_Click(object sender, EventArgs e)
        {
            _updating = true;
            try
            {
                cboRange.SelectedIndex = 1;
                cboDevice.SelectedIndex = cboDevice.Items.Count > 0 ? 0 : -1;
                cboLevel.SelectedIndex = AllLevelIndex;
                cboStatus.SelectedIndex = AllStatusIndex;
                txtCode.Text = string.Empty;
                txtFind.Text = string.Empty;
            }
            finally
            {
                _updating = false;
            }

            ApplyRangePreset(true);
            QueryPage(1);
            SetStatus("条件已重置：近7天 / 全部设备。", true);
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            ExportLog();
        }

        private void BtnSyncPlc_Click(object sender, EventArgs e)
        {
            SyncPlcAlarms(true);
        }

        private void BtnAck_Click(object sender, EventArgs e)
        {
            Acknowledge(SelectedAlarm());
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            Alarm alarm = SelectedAlarm();

            string text = alarm == null ? txtDetail.Text : FormatLogLine(alarm);

            if (string.IsNullOrWhiteSpace(text))
            {
                SetStatus("没有可复制的详情内容。", false);
                return;
            }

            try
            {
                Clipboard.SetText(text);
                SetStatus("已复制到剪贴板。", true);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("复制报警详情失败：" + ex.Message, LogCategory);
                SetStatus("复制失败：" + ex.Message, false);
            }
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (_pageIndex <= 1)
            {
                SetStatus("已经是第一页。", true);
                return;
            }

            QueryPage(_pageIndex - 1);
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            long totalPages = _total == 0 ? 1 : (long)Math.Ceiling(_total / (double)PageSize);

            if (_pageIndex >= totalPages)
            {
                SetStatus("已经是最后一页。", true);
                return;
            }

            QueryPage(_pageIndex + 1);
        }

        private void BtnFindPrev_Click(object sender, EventArgs e)
        {
            FindText(false);
        }

        private void BtnFindNext_Click(object sender, EventArgs e)
        {
            FindText(true);
        }

        /// <summary>快捷范围切换：改写起止时间后立即查询</summary>
        private void CboRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating || !_initialized) return;

            ApplyRangePreset(false);
            QueryPage(1);
        }

        /// <summary>设备 / 等级 / 状态切换：条件变了直接重查第一页</summary>
        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_updating || !_initialized) return;

            QueryPage(1);
        }

        /// <summary>手动改时间即视为自定义范围，优先于快捷范围下拉框</summary>
        private void DtpTime_ValueChanged(object sender, EventArgs e)
        {
            if (_updating || !_initialized) return;

            _updating = true;
            try
            {
                if (cboRange.SelectedIndex != 4) cboRange.SelectedIndex = 4;
            }
            finally
            {
                _updating = false;
            }
        }

        private void TxtCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;   // 吃掉回车，避免“叮”的一声
            QueryPage(1);
        }

        private void TxtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            FindText(true);
        }

        private void ChkWatch_CheckedChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            if (chkWatch.Checked)
            {
                _watchTimer.Interval = WatchIntervalMs();
                _watchTimer.Start();
                SetStatus(string.Format("实时监视已开启：每 {0} 秒读一轮 PLC 报警点并刷新列表。", (int)numInterval.Value), true);
            }
            else
            {
                _watchTimer.Stop();
                SetStatus("实时监视已停止。", true);
            }
        }

        private void NumInterval_ValueChanged(object sender, EventArgs e)
        {
            _watchTimer.Interval = WatchIntervalMs();
        }

        /// <summary>监视一轮：PLC 连着就同步报警点（内部会刷新列表），没连就只刷新列表</summary>
        private void WatchTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible) return;

            if (S7PlcHelper.IsConnected()) SyncPlcAlarms(false);
            else QueryPage(_pageIndex);
        }

        private void DgvLog_SelectionChanged(object sender, EventArgs e)
        {
            ShowDetail(SelectedAlarm());
        }

        private void DgvLog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Alarm alarm = SelectedAlarm();
            if (alarm == null) return;

            ShowDetail(alarm);
            tabLog.SelectedTab = tabPageText;

            // 在日志文本里定位到同一行，省得再手动找一遍
            string key = "[" + alarm.AlarmTime + "] [" + LevelText(alarm.AlarmLevel) + "] [" + alarm.AlarmCode + "]";
            int index = txtLogText.TextLength == 0 ? -1 : txtLogText.Find(key, 0, RichTextBoxFinds.None);

            if (index < 0)
            {
                SetStatus("日志文本里没有对应的行（可能已翻页），可点「查询」后重试。", false);
                return;
            }

            txtLogText.Select(index, key.Length);
            txtLogText.ScrollToCaret();
        }

        #endregion

        #region 辅助

        /// <summary>设备下拉框选中的 Id（没有下拉框就按 0 = 全部）</summary>
        private int SelectedDeviceId()
        {
            if (cboDevice == null || cboDevice.IsDisposed) return 0;

            DeviceOption option = cboDevice.SelectedItem as DeviceOption;
            return option == null ? 0 : option.Id;
        }

        /// <summary>PLC 报警同步用哪个设备：优先下拉框选中的设备，其次主窗体当前设备，都没有就全部</summary>
        private int MonitorDeviceId()
        {
            int selected = SelectedDeviceId();
            if (selected > 0) return selected;

            try
            {
                MainForm main = this.FindForm() as MainForm;
                if (main != null && main.CurrentDevice != null) return main.CurrentDevice.Id;
            }
            catch
            {
                // 设计器 / 独立测试时忽略
            }

            return 0;
        }

        /// <summary>等级下拉框 → AlarmSeverity 数值（0 = 全部等级）</summary>
        private int SelectedLevel()
        {
            int index = cboLevel.SelectedIndex;
            if (index <= 0) return 0;

            return index;   // 1=提示 2=警告 3=故障 4=紧急停机，与 AlarmSeverity 完全对齐
        }

        /// <summary>状态下拉框 → AlarmStatus 数值（-1 = 全部状态）</summary>
        private int SelectedStatus()
        {
            int index = cboStatus.SelectedIndex;
            if (index <= 0) return -1;

            return index - 1;   // 1=未恢复(0) 2=已恢复(1) 3=已确认(2)
        }

        /// <summary>设备名：优先台账缓存，取不到显示编号</summary>
        private string DeviceName(int deviceId)
        {
            if (deviceId <= 0) return "—";

            string name;
            if (_deviceNames.TryGetValue(deviceId, out name)) return name;

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    Device device = FreeSQLHelper.GetById<Device>(deviceId);
                    if (device != null && !string.IsNullOrWhiteSpace(device.DeviceName))
                    {
                        _deviceNames[deviceId] = device.DeviceName;
                        return device.DeviceName;
                    }
                }
            }
            catch
            {
                // 查不到就退回编号
            }

            return "设备" + deviceId;
        }

        /// <summary>当前操作人：程序还没有登录用户体系，先用 Windows 登录名作为确认人</summary>
        private static string CurrentUserName()
        {
            string user = Environment.UserName;
            if (string.IsNullOrWhiteSpace(user)) user = "operator";

            return user;
        }

        private void UpdateSummary()
        {
            long totalPages = _total == 0 ? 1 : (long)Math.Ceiling(_total / (double)PageSize);

            lblPage.Text = string.Format("第 {0} / {1} 页", _pageIndex, totalPages);

            if (_total == 0)
            {
                lblSummary.Text = "当前条件下没有报警记录";
                lblSummary.ForeColor = Color.FromArgb(214, 128, 0);
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
                return;
            }

            lblSummary.Text = string.Format("共 {0} 条 · 本页 {1} 条 · 查询于 {2}",
                _total, _items.Count, DateTime.Now.ToString("HH:mm:ss"));
            lblSummary.ForeColor = Color.FromArgb(64, 128, 192);

            btnPrev.Enabled = _pageIndex > 1;
            btnNext.Enabled = _pageIndex < totalPages;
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

        /// <summary>等级配色：提示灰、警告橙、故障红、紧急深红</summary>
        private static Color LevelColor(int level)
        {
            switch ((AlarmSeverity)level)
            {
                case AlarmSeverity.Emergency: return Color.FromArgb(150, 0, 0);
                case AlarmSeverity.Fault: return Color.FromArgb(192, 0, 0);
                case AlarmSeverity.Warning: return Color.FromArgb(196, 112, 0);
                case AlarmSeverity.Info: return Color.FromArgb(78, 82, 90);
                default: return Color.FromArgb(78, 82, 90);
            }
        }

        private static Color StatusColor(int status)
        {
            switch ((AlarmStatus)status)
            {
                case AlarmStatus.Unrecovered: return Color.FromArgb(192, 0, 0);
                case AlarmStatus.Recovered: return Color.FromArgb(196, 112, 0);
                case AlarmStatus.Confirmed: return Color.FromArgb(22, 128, 61);
                default: return Color.FromArgb(78, 82, 90);
            }
        }

        /// <summary>操作日志留痕</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return;

                OperateLog log = new OperateLog();
                log.Module = ModuleName;
                log.Action = action;
                log.Content = Cut(content, 500);
                log.TargetId = targetId;
                log.Result = result;
                log.CreateTime = DateTime.Now.ToString(TimeFormat);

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
                    _syncing = false;
                    return;
                }

                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch
            {
                _syncing = false;
            }
        }

        private void SetStatus(string text, bool ok)
        {
            if (lblState == null || lblState.IsDisposed) return;

            lblState.Text = text ?? string.Empty;
            lblState.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        private static string Cut(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            SetStatus(message, false);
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
