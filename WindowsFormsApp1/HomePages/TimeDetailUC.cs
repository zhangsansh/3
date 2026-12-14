using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entity;
using Helper;
using Helper.Config;
using Newtonsoft.Json.Linq;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 时间明细（首页「时间明细」按钮）：设备运行、待机、故障停机的时段清单与时长统计。
    ///
    /// 做什么：
    ///   1）按日期范围 + 班次（时间设置里配置的班次，如 08:00-16:00）算出「计划时间」；
    ///   2）把 tb_weld_record 的每条焊接记录当作一段「运行」（起弧~收弧），
    ///      相邻记录间隔小于「合并间隔」的合并成一段，避免一根焊缝一段、几百行碎渣；
    ///   3）把级别 ≥3（故障 / 紧急停机）的报警当作「故障停机」段，从报警时刻到恢复时刻（未恢复算到当前）；
    ///   4）计划时间里既没在运行、也不在故障停机的部分 = 「待机」；
    ///   5）汇总出运行/待机/故障三项时长、占比条和「时间开动率 = 运行 / 计划」，
    ///      表格按时间顺序逐段列出，可导出 CSV，双击某段看依据（记录号 / 报警码）。
    ///
    /// 数据口径：
    ///   - 只统计当前机台（主窗体 CurrentDevice）的数据；
    ///   - 今天的时间只算到「现在」，未来的班次时间不计入计划，避免开动率被稀释；
    ///   - 级别 2 的警告不停机，只作为备注，不单独成段。
    ///
    /// 代码分成两个文件：
    ///   - TimeDetailUC.Designer.cs：标题栏、工具栏、KPI 卡片、占比条、时段表、状态栏；
    ///   - 本文件：建列、算时段、刷界面、导出。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class TimeDetailUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类：Logs\Time\yyyy-MM-dd.log</summary>
        private const string LogCategory = "Time";

        /// <summary>操作日志业务模块名</summary>
        private const string ModuleName = "时间明细";

        /// <summary>时间格式，与各表 19 位字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>表格最多显示多少段（超出只显示前 N 段，统计仍按全部算）</summary>
        private const int MaxGridRows = 2000;

        #endregion

        #region 字段

        /// <summary>配置里的班次定义（含「全部班次」这个虚拟项）</summary>
        private readonly List<ShiftDef> _shifts = new List<ShiftDef>();

        /// <summary>算出来的时段（已按状态过滤，用于表格与导出）</summary>
        private List<Segment> _segments = new List<Segment>();

        /// <summary>全部时段的原始结果（不受「状态」下拉框过滤影响，KPI 用它统计）</summary>
        private List<Segment> _allSegments = new List<Segment>();

        /// <summary>本区间的计划秒数（按班次配置累计）</summary>
        private double _planSeconds;

        /// <summary>程序内部改下拉框 / 日期时置 true，屏蔽联动刷新</summary>
        private bool _updating;

        /// <summary>首次加载是否完成（建列、填下拉框）</summary>
        private bool _initialized;

        /// <summary>班次解析缓存（避免每次刷新都读 JSON）</summary>
        private bool _shiftLoaded;

        #endregion

        #region 内部类型

        /// <summary>状态：运行 / 待机 / 故障停机</summary>
        private enum SegKind
        {
            Run = 1,
            Standby = 2,
            Fault = 3
        }

        /// <summary>班次定义：一个班次是一段固定的钟点区间</summary>
        private sealed class ShiftDef
        {
            /// <summary>名称：全部班次 / 08:00-16:00 …</summary>
            public string Name;

            /// <summary>开始钟点</summary>
            public TimeSpan Start = TimeSpan.Zero;

            /// <summary>结束钟点；小于开始钟点表示跨零点（如 22:00-06:00）</summary>
            public TimeSpan End = TimeSpan.Zero;
        }

        /// <summary>一段时间</summary>
        private sealed class Segment
        {
            public SegKind Kind;
            public DateTime Start;
            public DateTime End;

            /// <summary>依据：记录号 / 报警码 / 「无生产记录」</summary>
            public string Source = string.Empty;

            /// <summary>补充说明（工单号、报警名称等）</summary>
            public string Note = string.Empty;

            /// <summary>时长（秒）</summary>
            public double Seconds
            {
                get { return Math.Max(0, (End - Start).TotalSeconds); }
            }
        }

        #endregion

        #region 构造与生命周期

        public TimeDetailUC()
        {
            InitializeComponent();

            WireEvents();
        }

        /// <summary>首次显示：建表列、填班次下拉框、设默认日期（只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            if (_initialized) return;
            _initialized = true;

            try
            {
                ApplyDpiLayout();
                InitGrids();
                LoadShiftOptions();
                SetDefaultRange();

                // 缺省合并间隔给 180 秒：现场两根焊缝之间通常只有换件、清枪的几十秒，
                // 间隔小于它就算「还在连续生产」，否则表格会变成一条焊缝一行。
                numGap.Value = 180;

                SetStatus("就绪", true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "时间明细页初始化失败", LogCategory);
                SetStatus("初始化失败：" + ex.Message, false);
            }
        }

        /// <summary>每次显示：按当前筛选条件重新统计</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            RefreshData();
        }

        /// <summary>事件集中挂载（Designer 只负责布局）</summary>
        private void WireEvents()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnExport.Click += BtnExport_Click;

            btnToday.Click += BtnToday_Click;
            btnYesterday.Click += BtnYesterday_Click;
            btnWeek.Click += BtnWeek_Click;

            dtpFrom.ValueChanged += Filter_Changed;
            dtpTo.ValueChanged += Filter_Changed;
            cboShift.SelectedIndexChanged += Filter_Changed;
            cboKind.SelectedIndexChanged += Filter_Changed;
            numGap.ValueChanged += Filter_Changed;

            gridSegments.CellDoubleClick += GridSegments_CellDoubleClick;
        }

        #endregion

        #region 界面初始化

        /// <summary>按当前 DPI 把设计期的像素值换算成实际像素</summary>
        private int Px(int design)
        {
            try
            {
                using (Graphics g = CreateGraphics())
                {
                    return (int)Math.Round(design * g.DpiX / 96f);
                }
            }
            catch
            {
                return design;
            }
        }

        /// <summary>按 DPI 修一下表格行高和占比条高度，高分屏下不发虚</summary>
        private void ApplyDpiLayout()
        {
            gridSegments.ColumnHeadersHeight = Px(32);
            gridSegments.RowTemplate.Height = Px(28);

            panelRatioBar.Height = Px(22);
        }

        /// <summary>时段表建列：序号 / 状态 / 开始 / 结束 / 时长 / 占计划 / 依据 / 说明</summary>
        private void InitGrids()
        {
            gridSegments.Columns.Clear();
            gridSegments.AutoGenerateColumns = false;
            gridSegments.ReadOnly = true;
            gridSegments.MultiSelect = false;
            gridSegments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSegments.EditMode = DataGridViewEditMode.EditProgrammatically;
            gridSegments.AllowUserToAddRows = false;
            gridSegments.AllowUserToDeleteRows = false;
            gridSegments.AllowUserToResizeRows = false;
            gridSegments.RowHeadersVisible = false;
            gridSegments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridSegments.BackgroundColor = Color.White;
            gridSegments.BorderStyle = BorderStyle.None;
            gridSegments.GridColor = Color.FromArgb(226, 230, 236);

            AddColumn(gridSegments, "cNo", "序号", 56, false);
            AddColumn(gridSegments, "cKind", "状态", 96, false);
            AddColumn(gridSegments, "cStart", "开始时间", 150, false);
            AddColumn(gridSegments, "cEnd", "结束时间", 150, false);
            AddColumn(gridSegments, "cDuration", "时长", 96, false);
            AddColumn(gridSegments, "cRatio", "占计划", 84, false);
            AddColumn(gridSegments, "cSource", "依据", 170, false);
            AddColumn(gridSegments, "cNote", "说明", 240, true);

            gridSegments.Columns["cNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridSegments.Columns["cKind"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridSegments.Columns["cDuration"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridSegments.Columns["cRatio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>加一列（Fill 模式下列宽只是权重，fill 表示吃掉剩余宽度）</summary>
        private static void AddColumn(DataGridView grid, string name, string header, int width, bool fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.Resizable = DataGridViewTriState.True;

            if (fill)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            else
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Width = width;
            }

            grid.Columns.Add(column);
        }

        /// <summary>班次下拉框：全部班次 + 时间设置里配置的每个班次</summary>
        private void LoadShiftOptions()
        {
            _updating = true;
            try
            {
                cboShift.Items.Clear();
                cboShift.Items.Add("全部班次");

                foreach (ShiftDef shift in ReadShifts())
                {
                    cboShift.Items.Add(shift.Name);
                }

                cboShift.SelectedIndex = 0;

                if (cboKind.Items.Count == 0)
                {
                    cboKind.Items.AddRange(new object[] { "全部状态", "运行", "待机", "故障停机" });
                }
                cboKind.SelectedIndex = 0;
            }
            finally
            {
                _updating = false;
            }
        }

        /// <summary>默认区间：今天</summary>
        private void SetDefaultRange()
        {
            _updating = true;
            try
            {
                dtpFrom.Value = DateTime.Today;
                dtpTo.Value = DateTime.Today;
            }
            finally
            {
                _updating = false;
            }
        }

        #endregion

        #region 配置读取

        /// <summary>读「时间设置.节拍设定.班次」，形如 ["08:00-16:00","16:00-24:00"]</summary>
        private List<ShiftDef> ReadShifts()
        {
            if (_shiftLoaded && _shifts.Count > 0) return _shifts;

            _shifts.Clear();

            try
            {
                JToken token = SettingsConfigHelper.GetValue("时间设置.节拍设定.班次");

                List<string> lines = new List<string>();
                if (token != null)
                {
                    if (token.Type == JTokenType.Array)
                    {
                        foreach (JToken item in token)
                        {
                            string text = item == null ? string.Empty : item.ToString();
                            if (!string.IsNullOrWhiteSpace(text)) lines.Add(text.Trim());
                        }
                    }
                    else
                    {
                        lines.AddRange(token.ToString()
                            .Split(new[] { '\r', '\n', ';', '；' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim())
                            .Where(s => s.Length > 0));
                    }
                }

                foreach (string line in lines)
                {
                    ShiftDef shift = ParseShift(line);
                    if (shift != null) _shifts.Add(shift);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Warn("读取班次配置失败，按默认三班处理：" + ex.Message, LogCategory);
            }

            if (_shifts.Count == 0)
            {
                _shifts.Add(ParseShift("08:00-16:00"));
                _shifts.Add(ParseShift("16:00-24:00"));
                _shifts.Add(ParseShift("00:00-08:00"));
            }

            _shiftLoaded = true;
            return _shifts;
        }

        /// <summary>把 "08:00-16:00" 解析成班次；解析不了返回 null</summary>
        private static ShiftDef ParseShift(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            string[] parts = text.Replace('－', '-').Replace('—', '-').Replace('~', '-')
                .Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2) return null;

            TimeSpan start;
            TimeSpan end;
            if (!TryParseClock(parts[0].Trim(), out start)) return null;
            if (!TryParseClock(parts[1].Trim(), out end)) return null;

            ShiftDef shift = new ShiftDef();
            shift.Name = start.ToString(@"hh\:mm") + "-" + end.ToString(@"hh\:mm");
            shift.Start = start;
            shift.End = end;
            return shift;
        }

        /// <summary>解析 "08:00" / "8:00" / "24:00"</summary>
        private static bool TryParseClock(string text, out TimeSpan value)
        {
            value = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string[] hm = text.Split(':');
            int hour;
            int minute = 0;

            if (!int.TryParse(hm[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out hour)) return false;
            if (hm.Length > 1 && !int.TryParse(hm[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out minute)) return false;

            if (hour < 0 || hour > 24 || minute < 0 || minute > 59) return false;
            if (hour == 24 && minute > 0) return false;

            value = new TimeSpan(hour, minute, 0);
            return true;
        }

        #endregion

        #region 统计核心

        /// <summary>刷新：读数据 → 算时段 → 刷 KPI / 占比条 / 表格 / 状态栏</summary>
        private void RefreshData()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                SetStatus("数据库未就绪，无法统计时间明细。", false);
                lblDataState.Text = "数据库未连接";
                return;
            }

            DateTime from;
            DateTime to;
            if (!TryGetRange(out from, out to)) return;

            int deviceId = CurrentDeviceId();
            if (deviceId <= 0)
            {
                SetStatus("未绑定机台（主窗体没有选设备），无法统计。", false);
                lblDataState.Text = "未绑定机台";
                return;
            }

            try
            {
                int mergeSeconds = (int)numGap.Value;
                if (mergeSeconds < 0) mergeSeconds = 0;

                List<ShiftDef> shifts = SelectedShifts();
                List<DateTime[]> windows = BuildPlanWindows(from, to, shifts);

                _planSeconds = windows.Sum(w => Math.Max(0, (w[1] - w[0]).TotalSeconds));

                // ① 运行段：焊接记录
                List<Segment> runs = BuildRunSegments(deviceId, from, to, mergeSeconds);

                // ② 故障段：级别 ≥3 的报警
                List<Segment> faults = BuildFaultSegments(deviceId, from, to, mergeSeconds);

                // 全部时段裁到班次计划窗口内，并夹在「起始~现在」之间
                DateTime now = DateTime.Now;
                runs = ClipSegments(runs, windows, now);
                faults = ClipSegments(faults, windows, now);

                // ③ 待机段：计划窗口 -（运行 ∪ 故障），太碎的不单独成段
                List<Segment> standbys = BuildStandbySegments(windows, runs, faults, now, mergeSeconds);

                List<Segment> all = new List<Segment>();
                all.AddRange(runs);
                all.AddRange(faults);
                all.AddRange(standbys);
                all = all.OrderBy(s => s.Start).ThenBy(s => s.Kind).ToList();

                _allSegments = all;
                _segments = FilterByKind(all);

                RenderKpi();
                RenderRatio();
                RenderGrid();
                RenderStatus(deviceId, from, to, windows.Count);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "统计时间明细失败", LogCategory);
                SetStatus("统计失败：" + ex.Message, false);
            }
        }

        /// <summary>取日期范围（结束日含当天 24:00）；顺序反了自动交换</summary>
        private bool TryGetRange(out DateTime from, out DateTime to)
        {
            from = dtpFrom.Value.Date;
            to = dtpTo.Value.Date.AddDays(1);

            if (to <= from)
            {
                SetStatus("结束日期不能早于起始日期。", false);
                return false;
            }

            if ((to - from).TotalDays > 366)
            {
                SetStatus("一次最多统计 366 天，请缩小日期范围。", false);
                return false;
            }

            return true;
        }

        /// <summary>按「班次」下拉框取出要统计的班次；选「全部班次」返回配置里的全部班次</summary>
        private List<ShiftDef> SelectedShifts()
        {
            List<ShiftDef> all = ReadShifts();

            if (cboShift.SelectedIndex <= 0) return all;

            string name = cboShift.SelectedItem as string;
            List<ShiftDef> hit = all.Where(s => s.Name == name).ToList();

            return hit.Count > 0 ? hit : all;
        }

        /// <summary>
        /// 把「日期范围 × 班次」展开成一段段计划窗口（已裁到「现在」），
        /// 返回的每项是 [开始, 结束]；跨零点的班次（22:00-06:00）会落到第二天。
        /// </summary>
        private static List<DateTime[]> BuildPlanWindows(DateTime from, DateTime to, List<ShiftDef> shifts)
        {
            List<DateTime[]> windows = new List<DateTime[]>();
            DateTime now = DateTime.Now;

            for (DateTime day = from.Date; day < to.Date; day = day.AddDays(1))
            {
                foreach (ShiftDef shift in shifts)
                {
                    DateTime start = day + shift.Start;
                    DateTime end;

                    if (shift.End <= shift.Start)
                    {
                        // 跨零点：22:00-06:00
                        end = day.AddDays(1) + shift.End;
                    }
                    else
                    {
                        end = day + shift.End;
                    }

                    if (end <= from || start >= to) continue;
                    if (start < from) start = from;
                    if (end > to) end = to;

                    // 未来的时间不算计划，否则今天的开动率会被后面的班次稀释
                    if (start >= now) continue;
                    if (end > now) end = now;

                    if (end > start) windows.Add(new[] { start, end });
                }
            }

            return windows.OrderBy(w => w[0]).ToList();
        }

        /// <summary>运行段：每条焊接记录一段（起弧~收弧），间隔小于合并阈值的并成一段</summary>
        private List<Segment> BuildRunSegments(int deviceId, DateTime from, DateTime to, int mergeSeconds)
        {
            List<Segment> list = new List<Segment>();

            string fromText = from.ToString(TimeFormat);
            string toText = to.ToString(TimeFormat);

            List<WeldRecord> records = FreeSQLHelper
                .GetList<WeldRecord>(r => r.DeviceId == deviceId, r => r.Id, true)
                ?? new List<WeldRecord>();

            records = records
                .Where(r => !string.IsNullOrWhiteSpace(r.StartTime))
                .Where(r => string.CompareOrdinal(r.StartTime, fromText) >= 0
                         && string.CompareOrdinal(r.StartTime, toText) < 0)
                .OrderBy(r => r.StartTime, StringComparer.Ordinal)
                .ToList();

            Segment current = null;
            int mergedCount = 0;                                  // 当前段里已经合并了几条焊接记录

            foreach (WeldRecord record in records)
            {
                DateTime start;
                if (!DateTime.TryParse(record.StartTime, out start)) continue;

                DateTime end;
                if (!DateTime.TryParse(record.EndTime, out end) || end <= start)
                {
                    end = start.AddMilliseconds(record.DurationMs > 0 ? record.DurationMs : 1000);
                }

                if (current != null && (start - current.End).TotalSeconds <= mergeSeconds)
                {
                    if (end > current.End) current.End = end;
                    mergedCount++;
                    current.Note = string.Format("焊接运行（合并 {0} 条记录，首条 {1}）", mergedCount, current.Source);
                    continue;
                }

                current = new Segment();
                current.Kind = SegKind.Run;
                current.Start = start;
                current.End = end;
                current.Source = record.RecordNo;
                current.Note = string.IsNullOrWhiteSpace(record.SerialNo) ? "焊接运行" : "焊接运行（" + record.SerialNo + "）";
                mergedCount = 1;
                list.Add(current);
            }

            return list;
        }

        /// <summary>故障段：级别 ≥3（故障 / 紧急停机）的报警，从报警时刻到恢复时刻（未恢复算到当前）</summary>
        private List<Segment> BuildFaultSegments(int deviceId, DateTime from, DateTime to, int mergeSeconds)
        {
            List<Segment> list = new List<Segment>();
            DateTime now = DateTime.Now;

            string fromText = from.ToString(TimeFormat);
            string toText = to.ToString(TimeFormat);

            List<Alarm> alarms = FreeSQLHelper
                .GetList<Alarm>(a => a.DeviceId == deviceId, a => a.Id, true)
                ?? new List<Alarm>();

            List<Segment> raws = new List<Segment>();

            foreach (Alarm alarm in alarms)
            {
                if (alarm.AlarmLevel < 3) continue;                 // 级别 2 的警告不停机，不单独成段
                if (string.IsNullOrWhiteSpace(alarm.AlarmTime)) continue;
                if (string.CompareOrdinal(alarm.AlarmTime, fromText) < 0) continue;
                if (string.CompareOrdinal(alarm.AlarmTime, toText) >= 0) continue;

                DateTime start;
                if (!DateTime.TryParse(alarm.AlarmTime, out start)) continue;

                DateTime end = now;
                if (!string.IsNullOrWhiteSpace(alarm.RecoverTime) && !DateTime.TryParse(alarm.RecoverTime, out end))
                {
                    end = now;
                }

                if (end <= start) end = start.AddSeconds(1);
                if (end > to) end = to;

                Segment segment = new Segment();
                segment.Kind = SegKind.Fault;
                segment.Start = start;
                segment.End = end;
                segment.Source = alarm.AlarmCode;
                segment.Note = alarm.AlarmName + (alarm.Status == 0 ? "（未恢复）" : string.Empty);
                raws.Add(segment);
            }

            // 同一次停机可能连报几条（过流 + 通讯断线），按时间合并
            raws = raws.OrderBy(s => s.Start).ToList();
            Segment merged = null;

            foreach (Segment segment in raws)
            {
                if (merged != null && (segment.Start - merged.End).TotalSeconds <= Math.Max(mergeSeconds, 5))
                {
                    if (segment.End > merged.End) merged.End = segment.End;
                    if (merged.Note.IndexOf(segment.Source, StringComparison.Ordinal) < 0)
                    {
                        merged.Note += " / " + segment.Source + " " + segment.Note;
                    }
                    continue;
                }

                merged = segment;
                list.Add(merged);
            }

            return list;
        }

        /// <summary>把时段裁到班次窗口内：一段跨了两个班次的会被切开</summary>
        private static List<Segment> ClipSegments(List<Segment> segments, List<DateTime[]> windows, DateTime now)
        {
            List<Segment> result = new List<Segment>();

            foreach (Segment segment in segments)
            {
                foreach (DateTime[] window in windows)
                {
                    DateTime start = segment.Start > window[0] ? segment.Start : window[0];
                    DateTime end = segment.End < window[1] ? segment.End : window[1];

                    if (end > now) end = now;
                    if (end <= start) continue;

                    Segment part = new Segment();
                    part.Kind = segment.Kind;
                    part.Start = start;
                    part.End = end;
                    part.Source = segment.Source;
                    part.Note = segment.Note;
                    result.Add(part);
                }
            }

            return result.OrderBy(s => s.Start).ToList();
        }

        /// <summary>待机段：计划窗口里扣掉运行和故障后剩下的部分</summary>
        private static List<Segment> BuildStandbySegments(List<DateTime[]> windows, List<Segment> runs,
            List<Segment> faults, DateTime now, int mergeSeconds)
        {
            List<Segment> list = new List<Segment>();

            List<Segment> busy = new List<Segment>();
            busy.AddRange(runs);
            busy.AddRange(faults);
            busy = busy.OrderBy(s => s.Start).ToList();

            foreach (DateTime[] window in windows)
            {
                DateTime cursor = window[0];
                DateTime end = window[1] < now ? window[1] : now;
                if (end <= cursor) continue;

                foreach (Segment item in busy)
                {
                    if (item.End <= cursor) continue;
                    if (item.Start >= end) break;

                    if (item.Start > cursor)
                    {
                        AddStandby(list, cursor, item.Start, mergeSeconds);
                    }

                    if (item.End > cursor) cursor = item.End;
                    if (cursor >= end) break;
                }

                if (cursor < end)
                {
                    AddStandby(list, cursor, end, mergeSeconds);
                }
            }

            return list;
        }

        /// <summary>加一段待机；短于阈值的当作记录间隙忽略（否则表格全是几秒的碎片）</summary>
        private static void AddStandby(List<Segment> list, DateTime start, DateTime end, int mergeSeconds)
        {
            if ((end - start).TotalSeconds < Math.Max(mergeSeconds, 1)) return;

            Segment segment = new Segment();
            segment.Kind = SegKind.Standby;
            segment.Start = start;
            segment.End = end;
            segment.Source = "无生产记录";
            segment.Note = "上电但未焊接（等料 / 换型 / 休息）";
            list.Add(segment);
        }

        /// <summary>按「状态」下拉框过滤表格显示行（KPI 仍按全部算）</summary>
        private List<Segment> FilterByKind(List<Segment> source)
        {
            int kind = cboKind.SelectedIndex;
            if (kind <= 0) return source;

            SegKind want = (SegKind)kind;                 // 1 运行 / 2 待机 / 3 故障停机，正好和下拉框顺序一致
            return source.Where(s => s.Kind == want).ToList();
        }

        #endregion

        #region 界面渲染

        /// <summary>KPI 卡片：计划 / 运行 / 待机 / 故障 / 时间开动率</summary>
        private void RenderKpi()
        {
            double run = SumSeconds(_allSegments, SegKind.Run);
            double standby = SumSeconds(_allSegments, SegKind.Standby);
            double fault = SumSeconds(_allSegments, SegKind.Fault);

            lblKpiValue1.Text = Duration(_planSeconds);
            lblKpiValue2.Text = Duration(run);
            lblKpiValue3.Text = Duration(standby);
            lblKpiValue4.Text = Duration(fault);

            double rate = _planSeconds <= 0 ? 0 : run / _planSeconds * 100;
            lblKpiValue5.Text = rate.ToString("0.0", CultureInfo.InvariantCulture) + "%";
            lblKpiValue5.ForeColor = rate >= 85
                ? Color.FromArgb(22, 128, 61)
                : (rate >= 70 ? Color.FromArgb(196, 122, 0) : Color.FromArgb(192, 0, 0));
        }

        private static double SumSeconds(List<Segment> segments, SegKind kind)
        {
            return segments.Where(s => s.Kind == kind).Sum(s => s.Seconds);
        }

        /// <summary>占比条：运行 / 待机 / 故障三色按比例分宽度，图例带时长与百分比</summary>
        private void RenderRatio()
        {
            double run = SumSeconds(_allSegments, SegKind.Run);
            double standby = SumSeconds(_allSegments, SegKind.Standby);
            double fault = SumSeconds(_allSegments, SegKind.Fault);
            double total = run + standby + fault;

            int width = panelRatioBar.ClientSize.Width;
            int runWidth = 0;
            int standbyWidth = 0;

            if (total > 0 && width > 0)
            {
                runWidth = (int)Math.Round(width * run / total);
                standbyWidth = (int)Math.Round(width * standby / total);

                // 有故障时至少给 3px，避免看不见
                if (fault > 0 && width - runWidth - standbyWidth < 3)
                {
                    standbyWidth = Math.Max(0, width - runWidth - 3);
                }
            }

            int faultWidth = Math.Max(0, width - runWidth - standbyWidth);

            panelRunBar.Left = 0;
            panelRunBar.Width = runWidth;
            panelStandbyBar.Left = runWidth;
            panelStandbyBar.Width = standbyWidth;
            panelFaultBar.Left = runWidth + standbyWidth;
            panelFaultBar.Width = faultWidth;

            double standbyRate = total <= 0 ? 0 : standby / total * 100;
            double faultRate = total <= 0 ? 0 : fault / total * 100;

            lblRunLegend.Text = string.Format("■ 运行 {0}（{1:0.0}% 计划）", Duration(run),
                _planSeconds <= 0 ? 0 : run / _planSeconds * 100);
            lblStandbyLegend.Text = string.Format("■ 待机 {0}（{1:0.0}%）", Duration(standby), standbyRate);
            lblFaultLegend.Text = string.Format("■ 故障停机 {0}（{1:0.0}%）", Duration(fault), faultRate);
        }

        /// <summary>时段表：按时间顺序逐段列出</summary>
        private void RenderGrid()
        {
            gridSegments.SuspendLayout();
            try
            {
                gridSegments.Rows.Clear();

                int index = 0;
                foreach (Segment segment in _segments.Take(MaxGridRows))
                {
                    index++;

                    int rowIndex = gridSegments.Rows.Add(
                        index,
                        KindText(segment.Kind),
                        segment.Start.ToString(TimeFormat),
                        segment.End.ToString(TimeFormat),
                        Duration(segment.Seconds),
                        _planSeconds <= 0 ? "-" : (segment.Seconds / _planSeconds * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%",
                        segment.Source,
                        segment.Note);

                    DataGridViewRow row = gridSegments.Rows[rowIndex];
                    row.Tag = segment;

                    Color color = KindColor(segment.Kind);
                    row.Cells["cKind"].Style.ForeColor = color;
                    row.Cells["cKind"].Style.SelectionForeColor = color;

                    if (segment.Kind == SegKind.Fault)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 245);
                    }
                }
            }
            finally
            {
                gridSegments.ResumeLayout();
            }
        }

        /// <summary>状态栏与提示信息</summary>
        private void RenderStatus(int deviceId, DateTime from, DateTime to, int windowCount)
        {
            lblDataState.Text = string.Format("{0} ~ {1} · {2} 段",
                from.ToString("MM-dd"), to.AddDays(-1).ToString("MM-dd"), _segments.Count);

            lblHint.Text = string.Format("{0} 段 / 计划 {1}", _segments.Count, Duration(_planSeconds));

            double run = SumSeconds(_allSegments, SegKind.Run);
            SetStatus(string.Format("已统计 {0}：运行 {1}，计划 {2}，开动率 {3:0.0}%",
                DeviceName(deviceId), Duration(run), Duration(_planSeconds),
                _planSeconds <= 0 ? 0 : run / _planSeconds * 100), true);

            LogHelper.Info(string.Format("时间明细统计：设备 {0}，{1} ~ {2}，班次窗口 {3} 个，明细 {4} 段",
                deviceId, from.ToString(TimeFormat), to.ToString(TimeFormat), windowCount, _allSegments.Count), LogCategory);
        }

        private static string KindText(SegKind kind)
        {
            switch (kind)
            {
                case SegKind.Run: return "运行";
                case SegKind.Standby: return "待机";
                default: return "故障停机";
            }
        }

        private static Color KindColor(SegKind kind)
        {
            switch (kind)
            {
                case SegKind.Run: return Color.FromArgb(22, 128, 61);
                case SegKind.Standby: return Color.FromArgb(196, 122, 0);
                default: return Color.FromArgb(192, 0, 0);
            }
        }

        /// <summary>秒 → h:mm:ss，超过 24 小时也照实际小时数显示</summary>
        private static string Duration(double seconds)
        {
            if (seconds <= 0) return "0:00:00";

            long total = (long)Math.Round(seconds);
            return string.Format("{0}:{1:00}:{2:00}", total / 3600, total % 3600 / 60, total % 60);
        }

        #endregion

        #region 交互

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_updating) return;
            if (!_initialized) return;

            RefreshData();
        }

        private void BtnToday_Click(object sender, EventArgs e)
        {
            SetRange(DateTime.Today, DateTime.Today);
        }

        private void BtnYesterday_Click(object sender, EventArgs e)
        {
            DateTime day = DateTime.Today.AddDays(-1);
            SetRange(day, day);
        }

        private void BtnWeek_Click(object sender, EventArgs e)
        {
            SetRange(DateTime.Today.AddDays(-6), DateTime.Today);
        }

        /// <summary>设日期范围（只刷一次，避免两个日期都触发统计）</summary>
        private void SetRange(DateTime from, DateTime to)
        {
            _updating = true;
            try
            {
                dtpFrom.Value = from;
                dtpTo.Value = to;
            }
            finally
            {
                _updating = false;
            }

            RefreshData();
        }

        /// <summary>双击某段：弹出该段的依据与时长明细</summary>
        private void GridSegments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= gridSegments.Rows.Count) return;

            Segment segment = gridSegments.Rows[e.RowIndex].Tag as Segment;
            if (segment == null) return;

            MessageBox.Show(this,
                string.Format("状态：{0}\r\n开始：{1}\r\n结束：{2}\r\n时长：{3}（{4:0} 秒）\r\n占计划：{5}\r\n依据：{6}\r\n说明：{7}",
                    KindText(segment.Kind),
                    segment.Start.ToString(TimeFormat),
                    segment.End.ToString(TimeFormat),
                    Duration(segment.Seconds),
                    segment.Seconds,
                    _planSeconds <= 0 ? "-" : (segment.Seconds / _planSeconds * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%",
                    segment.Source,
                    segment.Note),
                "时段明细", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region 导出

        /// <summary>导出当前筛选结果（UTF-8 带 BOM，Excel 双击可读中文）</summary>
        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_segments.Count == 0)
            {
                SetStatus("没有可导出的时段，请先刷新或换个日期范围。", false);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV 文件|*.csv";
            dialog.FileName = string.Format("时间明细_{0}_{1}.csv",
                DeviceName(CurrentDeviceId()), DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("时间明细");
                sb.AppendLine(string.Join(",", new[]
                {
                    "序号", "状态", "开始时间", "结束时间", "时长", "时长(秒)", "占计划(%)", "依据", "说明"
                }));

                int index = 0;
                foreach (Segment segment in _segments)
                {
                    index++;
                    sb.AppendLine(string.Join(",", new[]
                    {
                        index.ToString(CultureInfo.InvariantCulture),
                        Csv(KindText(segment.Kind)),
                        Csv(segment.Start.ToString(TimeFormat)),
                        Csv(segment.End.ToString(TimeFormat)),
                        Csv(Duration(segment.Seconds)),
                        ((long)Math.Round(segment.Seconds)).ToString(CultureInfo.InvariantCulture),
                        (_planSeconds <= 0 ? "0" : (segment.Seconds / _planSeconds * 100).ToString("0.0", CultureInfo.InvariantCulture)),
                        Csv(segment.Source),
                        Csv(segment.Note)
                    }));
                }

                sb.AppendLine();
                sb.AppendLine(string.Join(",", new[]
                {
                    "合计", "计划时间", string.Empty, string.Empty, Csv(Duration(_planSeconds)),
                    ((long)Math.Round(_planSeconds)).ToString(CultureInfo.InvariantCulture), "100.0", string.Empty,
                    Csv(string.Format("运行 {0} / 待机 {1} / 故障 {2}",
                        Duration(SumSeconds(_allSegments, SegKind.Run)),
                        Duration(SumSeconds(_allSegments, SegKind.Standby)),
                        Duration(SumSeconds(_allSegments, SegKind.Fault))))
                }));

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                WriteOperateLog("导出", "导出时间明细 " + _segments.Count + " 段", 0, true);
                SetStatus("已导出：" + dialog.FileName, true);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出时间明细失败", LogCategory);
                SetStatus("导出失败：" + ex.Message, false);
                MessageBox.Show(this, "导出失败：" + ex.Message, "出错", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            string text = value.Replace("\"", "\"\"");
            return text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0 ? "\"" + text + "\"" : text;
        }

        #endregion

        #region 通用小工具

        /// <summary>
        /// 当前机台 Id：优先取主窗体 CurrentDevice；
        /// 没有绑定机台（例如主窗体还没选设备、或页面被单独打开）时退回设备台账里的第一台，
        /// 这样页面不会因为「没选设备」而一片空白。
        /// </summary>
        private int CurrentDeviceId()
        {
            try
            {
                MainForm main = this.FindForm() as MainForm;
                if (main != null && main.CurrentDevice != null) return main.CurrentDevice.Id;
            }
            catch
            {
                // 设计器 / 独立测试时忽略
            }

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    List<Device> devices = FreeSQLHelper.GetList<Device>(null, d => d.Id, true);
                    if (devices != null && devices.Count > 0) return devices[0].Id;
                }
            }
            catch
            {
                // 查不到就按 0 处理
            }

            return 0;
        }

        /// <summary>设备名（取设备台账，取不到显示编号）</summary>
        private string DeviceName(int deviceId)
        {
            if (deviceId <= 0) return "未绑定机台";

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    Device device = FreeSQLHelper.GetById<Device>(deviceId);
                    if (device != null && !string.IsNullOrWhiteSpace(device.DeviceName)) return device.DeviceName;
                }
            }
            catch
            {
                // 查不到就退回编号
            }

            return "设备" + deviceId;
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
                log.Content = content != null && content.Length > 500 ? content.Substring(0, 500) : content;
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

        private void SetStatus(string text, bool ok)
        {
            if (lblStatus == null || lblStatus.IsDisposed) return;

            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 61) : Color.FromArgb(192, 0, 0);
        }

        #endregion
    }
}
