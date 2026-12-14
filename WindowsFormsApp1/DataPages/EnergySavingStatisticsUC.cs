using System;
using System.Collections.Generic;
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
    /// 节能统计（数据统计页的“节能统计”按钮）：
    /// 待机断电、气电消耗与节能措施成效，按小时显示，白班 / 夜班分色对比。
    ///
    /// 数据落库（Entity.EnergySavingHourRecord → tb_energy_saving_record）：
    ///   一台设备一天 24 行，一行就是“这一个小时”的待机时长、待机耗电、总电耗、气耗、
    ///   主要节能措施与它带来的节省电量。
    ///   进页面时先确认表存在（不存在用 FreeSQLHelper.EnsureTable 建表），
    ///   再按「机台 + 日期」查；当天一条都没有就生成一套预设数据写进去，
    ///   所以演示、联调、后面接真实采集都走同一张表、同一套查询。
    ///
    /// 页面构成（控件都在 EnergySavingStatisticsUC.Designer.cs 里声明）：
    ///   1）筛选条：统计日期 / 机台 / 班次 + 查询、刷新、生成演示数据、导出 CSV；
    ///   2）KPI：当日电耗、当日气耗、待机时长 / 待机耗电、节能电量、节能率 / 生效措施数；
    ///   3）图表：每小时电耗（柱状图）、每小时气耗 / 待机时长（双轴折线图）、
    ///      节能措施节电构成（饼图）；
    ///   4）明细：24 小时逐条明细；
    ///   5）状态条：统计口径与数据来源。
    ///
    /// 口径：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59（统计日期按自然日切分）；
    ///   - elec_kwh 已含 standby_power_kwh，节能率 = 节电量 ÷（实际电耗 + 节电量）；
    ///   - 班次筛选只改 KPI、明细、饼图的汇总口径；柱状图 / 折线图保留 24 小时对比，
    ///     非当前班次的柱子和点画成灰色并在图例注明。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进入要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class EnergySavingStatisticsUC : SubPageBase
    {
        #region 常量

        /// <summary>页面日志分类（Logs\Page）</summary>
        private const string PageLogCategory = "Page";

        /// <summary>业务日志分类（Logs\Energy）</summary>
        private const string LogCategory = "Energy";

        /// <summary>一天 24 个小时</summary>
        private const int HoursPerDay = 24;

        /// <summary>白班起始小时（含）</summary>
        private const int DayShiftStartHour = 8;

        /// <summary>白班结束小时（含）</summary>
        private const int DayShiftEndHour = 19;

        /// <summary>班次筛选：全部</summary>
        private const int ShiftAll = 0;

        /// <summary>班次筛选：白班</summary>
        private const int ShiftDay = 1;

        /// <summary>班次筛选：夜班</summary>
        private const int ShiftNight = 2;

        /// <summary>待机功率（kW），用来把待机时长折算成待机耗电</summary>
        private const double StandbyPowerKw = 0.9;

        // 图表边距（绘制与鼠标命中判定共用）
        private const int ChartLeft = 46;
        private const int ChartRight = 12;
        private const int ChartTop = 26;
        private const int ChartBottom = 22;

        // 配色
        private static readonly Color DayColor = Color.FromArgb(51, 112, 255);
        private static readonly Color NightColor = Color.FromArgb(110, 63, 209);
        private static readonly Color DimColor = Color.FromArgb(226, 229, 235);
        private static readonly Color AirColor = Color.FromArgb(13, 148, 136);
        private static readonly Color StandbyColor = Color.FromArgb(245, 158, 11);
        private static readonly Color AxisColor = Color.FromArgb(214, 218, 224);
        private static readonly Color GridColor = Color.FromArgb(238, 240, 243);
        private static readonly Color TextMuted = Color.FromArgb(130, 134, 140);
        private static readonly Color TextFaint = Color.FromArgb(170, 174, 180);

        /// <summary>24 小时节拍系数：早班爬坡、上下午高峰、午休与交接班掉量、夜班偏低</summary>
        private static readonly double[] HourFactors =
        {
            0.35, 0.30, 0.28, 0.30, 0.32, 0.40,
            0.55, 0.70, 0.95, 1.05, 1.08, 1.02,
            0.55, 0.98, 1.06, 1.04, 0.96, 0.80,
            0.68, 0.75, 0.88, 0.92, 0.84, 0.55
        };

        #endregion

        #region 内部类型

        /// <summary>机台下拉项</summary>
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

        /// <summary>节能措施目录：代码、正式名称、图例短名、配色、单小时基准节电量</summary>
        private sealed class MeasureInfo
        {
            public string Code;
            public string Name;
            public string ShortName;
            public Color Color;
            public double BaseSave;
        }

        /// <summary>节能措施目录（新增措施只改这一张表，其余逻辑按代码自适应）</summary>
        private static readonly MeasureInfo[] Measures =
        {
            new MeasureInfo { Code = "STANDBY-OFF", Name = "待机自动断电", ShortName = "待机断电", Color = Color.FromArgb(51, 112, 255), BaseSave = 2.4 },
            new MeasureInfo { Code = "AIR-VALVE", Name = "气路电磁阀关断", ShortName = "气路关断", Color = Color.FromArgb(22, 163, 74), BaseSave = 1.6 },
            new MeasureInfo { Code = "PRESS-LOW", Name = "空压机降压运行", ShortName = "降压运行", Color = Color.FromArgb(245, 158, 11), BaseSave = 1.0 },
            new MeasureInfo { Code = "HEAT-REC", Name = "余热回收利用", ShortName = "余热回收", Color = Color.FromArgb(139, 92, 246), BaseSave = 1.2 }
        };

        /// <summary>饼图图例一项</summary>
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

        #endregion

        #region 字段

        /// <summary>机台列表（优先 tb_device，库不可用时用演示机台）</summary>
        private readonly List<DeviceItem> _devices = new List<DeviceItem>();

        /// <summary>当前机台 + 当天的原始数据（一条一小时）</summary>
        private readonly List<EnergySavingHourRecord> _rows = new List<EnergySavingHourRecord>();

        /// <summary>24 小时聚合：电耗 / 气耗 / 待机分钟 / 节电（始终按全天，供图表对比）</summary>
        private readonly double[] _hourElec = new double[HoursPerDay];
        private readonly double[] _hourAir = new double[HoursPerDay];
        private readonly double[] _hourStandby = new double[HoursPerDay];
        private readonly double[] _hourSave = new double[HoursPerDay];
        private readonly bool[] _hourIsDayShift = new bool[HoursPerDay];

        /// <summary>节能措施 → 节电量（按当前班次口径汇总，供饼图）</summary>
        private readonly Dictionary<string, double> _measureSave = new Dictionary<string, double>();

        /// <summary>图表字体缓存</summary>
        private Font _axisFont;
        private Font _legendFont;
        private Font _emptyFont;
        private Font _centerFont;

        /// <summary>柱状图上鼠标所在小时，-1 表示不在柱子上</summary>
        private int _hoverHour = -1;

        /// <summary>程序内部改下拉框时置 true，屏蔽联动查询</summary>
        private bool _suppressEvents;

        /// <summary>查询重入保护</summary>
        private bool _querying;

        /// <summary>表是否已确认存在（库晚就绪时下次再试）</summary>
        private bool _tableReady;

        /// <summary>当天数据是否确实落在数据库里</summary>
        private bool _fromDatabase;

        /// <summary>状态条补充说明（写入失败等）</summary>
        private string _dataNote = string.Empty;

        #endregion

        #region 构造与生命周期

        public EnergySavingStatisticsUC()
        {
            InitializeComponent();

            _axisFont = new Font("微软雅黑", 7.5F);
            _legendFont = new Font("微软雅黑", 8F);
            _emptyFont = new Font("微软雅黑", 9F);
            _centerFont = new Font("微软雅黑", 11F, FontStyle.Bold);

            dtpDate.Value = DateTime.Today;

            cboShift.Items.Clear();
            cboShift.Items.Add("全部班次");
            cboShift.Items.Add("白班");
            cboShift.Items.Add("夜班");
            cboShift.SelectedIndex = ShiftAll;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourIsDayShift[hour] = IsDayShiftHour(hour);
            }

            EnableDoubleBuffer(canvasPower);
            EnableDoubleBuffer(canvasAir);
            EnableDoubleBuffer(canvasMeasure);

            canvasPower.Paint += CanvasPower_Paint;
            canvasAir.Paint += CanvasAir_Paint;
            canvasMeasure.Paint += CanvasMeasure_Paint;
            canvasPower.MouseMove += CanvasPower_MouseMove;
            canvasPower.MouseLeave += CanvasPower_MouseLeave;

            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            btnDemo.Click += OnDemoClick;
            btnExport.Click += OnExportClick;
            dtpDate.ValueChanged += OnFilterChanged;
            cboDevice.SelectedIndexChanged += OnDeviceChanged;
            cboShift.SelectedIndexChanged += OnFilterChanged;

            toolTip1.SetToolTip(btnDemo, "删除这台设备当天的记录，重新生成 24 小时预设数据并写入数据库");
            toolTip1.SetToolTip(btnExport, "导出当前口径的小时明细与措施汇总");
            toolTip1.SetToolTip(cboShift, "白班 08:00-19:59 / 夜班 20:00-07:59；只影响 KPI、明细与饼图口径，趋势图保留 24 小时对比");

            Disposed += OnPageDisposed;
        }

        /// <summary>首次显示：建表格列、装机台（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildDetailColumns();
            LoadDevices();

            LogHelper.Info("节能统计页初始化完成：" + _devices.Count + " 台设备", PageLogCategory);
        }

        /// <summary>每次进入本页：库可能比页面晚就绪，这里再刷一次</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();
            QueryData();
        }

        private void OnPageDisposed(object sender, EventArgs e)
        {
            if (_axisFont != null) { _axisFont.Dispose(); _axisFont = null; }
            if (_legendFont != null) { _legendFont.Dispose(); _legendFont = null; }
            if (_emptyFont != null) { _emptyFont.Dispose(); _emptyFont = null; }
            if (_centerFont != null) { _centerFont.Dispose(); _centerFont = null; }
        }

        #endregion

        #region 初始化：表格列、机台

        /// <summary>明细表列：小时 / 班次 / 电耗 / 气耗 / 待机 / 待机耗电 / 节电 / 措施</summary>
        private void BuildDetailColumns()
        {
            gridDetail.AutoGenerateColumns = false;
            gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetail.Columns.Clear();

            AddDetailColumn("colHour", "时间段", 110, DataGridViewContentAlignment.MiddleLeft);
            AddDetailColumn("colShift", "班次", 70, DataGridViewContentAlignment.MiddleCenter);
            AddDetailColumn("colElec", "电耗(kWh)", 100, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colAir", "气耗(m³)", 100, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colStandby", "待机(分)", 90, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colStandbyKwh", "待机耗电(kWh)", 120, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colSave", "节电(kWh)", 100, DataGridViewContentAlignment.MiddleRight);
            AddDetailColumn("colMeasure", "主要节能措施", 200, DataGridViewContentAlignment.MiddleLeft);
            AddDetailColumn("colRate", "该小时节能率", 110, DataGridViewContentAlignment.MiddleRight);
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

        /// <summary>机台下拉：优先 tb_device 启用设备，库不可用 / 没有记录时用演示机台</summary>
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

        #endregion

        #region 事件

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryData();
        }

        /// <summary>刷新：按当前条件重查（不清数据、不重建预设）</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            QueryData();
            lblStatus.Text = "已刷新 · " + lblStatus.Text;
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || !Visible) return;
            QueryData();
        }

        private void OnDeviceChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            QueryData();
        }

        #endregion

        #region 数据：建表、查询、生成预设

        /// <summary>表名（读实体上的 [Table] 特性，避免界面里再写一份字符串）</summary>
        private static string TableName
        {
            get { return FreeSQLHelper.GetTableName(typeof(EnergySavingHourRecord)); }
        }

        /// <summary>表不存在就建（只建缺失的表，已存在不动）</summary>
        private bool EnsureTable()
        {
            if (_tableReady) return true;
            if (!FreeSQLHelper.IsInitialized) return false;

            try
            {
                bool created = FreeSQLHelper.EnsureTable<EnergySavingHourRecord>();
                _tableReady = true;

                if (created)
                {
                    LogHelper.Info("已创建节能统计表：" + TableName, LogCategory);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Warn("创建节能统计表失败：" + ex.Message, LogCategory);
                return false;
            }
        }

        /// <summary>一次完整刷新：取数 → 聚合 → KPI / 表格 / 图表 / 状态条</summary>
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

                LoadRows(date);
                BuildAggregates();
                UpdateKpi(date);
                BindDetail();
                InvalidateCharts();
                UpdateStatus(date);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "节能统计刷新失败", LogCategory);
                lblStatus.Text = "统计失败：" + ex.Message;
            }
            finally
            {
                _querying = false;
            }
        }

        /// <summary>
        /// 取当天数据：库里有时直接用；没有时生成预设并写库；
        /// 库未就绪 / 写库失败时退化为内存数据，界面上照常显示（状态条会注明）。
        /// </summary>
        private void LoadRows(DateTime date)
        {
            _rows.Clear();
            _fromDatabase = false;
            _dataNote = string.Empty;

            string deviceCode = SelectedDeviceCode;
            string deviceName = SelectedDeviceName;
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (EnsureTable())
            {
                try
                {
                    List<EnergySavingHourRecord> list = FreeSQLHelper.GetList<EnergySavingHourRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText,
                        r => r.HourIndex);

                    if (list != null && list.Count > 0)
                    {
                        _rows.AddRange(list);
                        _fromDatabase = true;
                        return;
                    }

                    List<EnergySavingHourRecord> preset = BuildPresetRows(date, deviceCode, deviceName);
                    int affected = FreeSQLHelper.InsertBatch(preset);

                    _rows.AddRange(preset);
                    _fromDatabase = affected > 0;

                    if (affected > 0)
                    {
                        LogHelper.Info(string.Format("节能统计：{0} {1} 无数据，已生成 {2} 条预设记录写入 {3}",
                            deviceCode, dateText, affected, TableName), LogCategory);
                    }
                    else
                    {
                        _dataNote = "预设数据写入失败，当前仅内存显示";
                        LogHelper.Warn("节能统计预设数据写入失败：" + deviceCode + " " + dateText, LogCategory);
                    }
                    return;
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("读取节能统计表失败，改用内存预设：" + ex.Message, LogCategory);
                }
            }

            _rows.AddRange(BuildPresetRows(date, deviceCode, deviceName));
            _dataNote = FreeSQLHelper.IsInitialized
                ? "数据库表不可用，当前仅内存显示"
                : "数据库未就绪，当前仅内存显示";
        }

        /// <summary>
        /// 生成某机台某天的 24 小时预设数据（种子 = 机台 + 日期，同一天反复进入结果一致）。
        /// 节拍系数决定电耗 / 气耗高低；待机时长随节拍反比；措施按小时段分配；
        /// 保存到数据库后，界面读到的就是“真实存在的一批记录”。
        /// </summary>
        private List<EnergySavingHourRecord> BuildPresetRows(DateTime date, string deviceCode, string deviceName)
        {
            List<EnergySavingHourRecord> rows = new List<EnergySavingHourRecord>(HoursPerDay);

            int seed = StableHash(deviceCode + "|E|" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            Random random = new Random(seed);

            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                double factor = HourFactors[hour];
                double jitter = 0.90 + random.NextDouble() * 0.20;

                double standbyMinutes = Math.Round((1.12 - factor) * 34.0 + random.NextDouble() * 6.0, 0);
                if (standbyMinutes < 0) standbyMinutes = 0;
                if (standbyMinutes > 55) standbyMinutes = 55;

                double standbyKwh = Math.Round(standbyMinutes / 60.0 * StandbyPowerKw, 2);

                double elec = Math.Round(20.0 * factor * jitter + standbyKwh, 2);
                double air = Math.Round(11.5 * factor * (0.9 + random.NextDouble() * 0.2), 2);

                string measureCode = PickMeasureCode(hour, random);
                MeasureInfo measure = FindMeasure(measureCode);

                double save = 0;
                string measureName = string.Empty;

                if (measure != null)
                {
                    double wearBoost = standbyMinutes >= 15 ? 1.2 : 1.0;
                    save = Math.Round(measure.BaseSave * (0.85 + random.NextDouble() * 0.30) * wearBoost, 2);
                    measureName = measure.Name;
                }

                EnergySavingHourRecord row = new EnergySavingHourRecord();
                row.DeviceCode = deviceCode;
                row.DeviceName = deviceName;
                row.RecordDate = dateText;
                row.HourIndex = hour;
                row.Shift = IsDayShiftHour(hour) ? 0 : 1;
                row.StandbyMinutes = standbyMinutes;
                row.StandbyPowerKwh = standbyKwh;
                row.ElecKwh = elec;
                row.AirM3 = air;
                row.SaveKwh = save;
                row.MeasureCode = measure == null ? string.Empty : measure.Code;
                row.MeasureName = measureName;
                row.CreateTime = now;

                rows.Add(row);
            }

            return rows;
        }

        /// <summary>按时间段分配主要节能措施；同一时段偶尔“无措施”，让饼图更真实</summary>
        private static string PickMeasureCode(int hour, Random random)
        {
            if (random.NextDouble() < 0.12) return string.Empty;

            if (hour <= 7) return "STANDBY-OFF";                     // 夜间长时间待机 → 自动断电
            if (hour == 12 || hour == 18) return "AIR-VALVE";        // 午休 / 交接班 → 气路关断
            if (hour >= 20) return "PRESS-LOW";                      // 夜间低负荷 → 空压机降压
            return "HEAT-REC";                                       // 白班连续生产 → 余热回收
        }

        private static MeasureInfo FindMeasure(string code)
        {
            if (string.IsNullOrEmpty(code)) return null;

            foreach (MeasureInfo measure in Measures)
            {
                if (string.Equals(measure.Code, code, StringComparison.OrdinalIgnoreCase)) return measure;
            }
            return null;
        }

        /// <summary>把原始行聚合成 24 小时曲线 + 措施节电构成（饼图按当前班次口径）</summary>
        private void BuildAggregates()
        {
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourElec[hour] = 0;
                _hourAir[hour] = 0;
                _hourStandby[hour] = 0;
                _hourSave[hour] = 0;
            }
            _measureSave.Clear();

            int shift = SelectedShift;

            foreach (EnergySavingHourRecord row in _rows)
            {
                if (row.HourIndex < 0 || row.HourIndex >= HoursPerDay) continue;

                int hour = row.HourIndex;
                _hourElec[hour] += row.ElecKwh;
                _hourAir[hour] += row.AirM3;
                _hourStandby[hour] += row.StandbyMinutes;
                _hourSave[hour] += row.SaveKwh;

                if (!ShiftAllows(shift, row.IsDayShift())) continue;

                if (row.SaveKwh > 0 && !string.IsNullOrEmpty(row.MeasureCode))
                {
                    double current;
                    _measureSave.TryGetValue(row.MeasureCode, out current);
                    _measureSave[row.MeasureCode] = current + row.SaveKwh;
                }
            }
        }

        #endregion

        #region 界面刷新

        /// <summary>KPI：电耗 / 气耗 / 待机 / 节电 / 节能率</summary>
        private void UpdateKpi(DateTime date)
        {
            int shift = SelectedShift;

            double elec = 0;
            double air = 0;
            double standbyMinutes = 0;
            double standbyKwh = 0;
            double save = 0;
            HashSet<string> activeMeasures = new HashSet<string>();

            foreach (EnergySavingHourRecord row in _rows)
            {
                if (!ShiftAllows(shift, row.IsDayShift())) continue;

                elec += row.ElecKwh;
                air += row.AirM3;
                standbyMinutes += row.StandbyMinutes;
                standbyKwh += row.StandbyPowerKwh;
                save += row.SaveKwh;

                if (row.SaveKwh > 0 && !string.IsNullOrEmpty(row.MeasureCode))
                    activeMeasures.Add(row.MeasureCode);
            }

            double rate = elec + save <= 0 ? 0 : save * 100.0 / (elec + save);

            lblKpiValue1.Text = elec.ToString("N1");
            lblKpiValue2.Text = air.ToString("N1");
            lblKpiValue3.Text = string.Format("{0:N0} 分 / {1:N1} kWh", standbyMinutes, standbyKwh);
            lblKpiValue4.Text = save.ToString("N1");
            lblKpiValue5.Text = string.Format("{0:N1}% / {1}", rate, activeMeasures.Count);

            lblKpiCaption1.Text = string.Format("当日电耗（{0}，kWh）", ShortDate(date));
        }

        /// <summary>明细表：当前班次口径逐小时一行</summary>
        private void BindDetail()
        {
            gridDetail.SuspendLayout();
            gridDetail.Rows.Clear();

            int shift = SelectedShift;

            foreach (EnergySavingHourRecord row in _rows)
            {
                if (!ShiftAllows(shift, row.IsDayShift())) continue;

                double hourRate = row.ElecKwh + row.SaveKwh <= 0
                    ? 0
                    : row.SaveKwh * 100.0 / (row.ElecKwh + row.SaveKwh);

                int index = gridDetail.Rows.Add(
                    string.Format("{0:00}:00-{0:00}:59", row.HourIndex),
                    row.IsDayShift() ? "白班" : "夜班",
                    row.ElecKwh.ToString("N2"),
                    row.AirM3.ToString("N2"),
                    row.StandbyMinutes.ToString("N0"),
                    row.StandbyPowerKwh.ToString("N2"),
                    row.SaveKwh.ToString("N2"),
                    string.IsNullOrEmpty(row.MeasureName) ? "—" : row.MeasureName,
                    hourRate.ToString("0.0") + "%");

                DataGridViewRow gridRow = gridDetail.Rows[index];

                if (row.StandbyMinutes >= 30)
                {
                    gridRow.Cells["colStandby"].Style.ForeColor = StandbyColor;
                }
                if (row.SaveKwh > 0)
                {
                    gridRow.Cells["colSave"].Style.ForeColor = Color.FromArgb(22, 128, 61);
                }
                if (string.IsNullOrEmpty(row.MeasureName))
                {
                    gridRow.Cells["colMeasure"].Style.ForeColor = TextMuted;
                }
            }

            gridDetail.ResumeLayout();
        }

        /// <summary>状态条：口径 + 数据来源</summary>
        private void UpdateStatus(DateTime date)
        {
            int shift = SelectedShift;

            double elec = 0;
            double air = 0;
            double save = 0;

            foreach (EnergySavingHourRecord row in _rows)
            {
                if (!ShiftAllows(shift, row.IsDayShift())) continue;
                elec += row.ElecKwh;
                air += row.AirM3;
                save += row.SaveKwh;
            }

            string source = _fromDatabase
                ? string.Format("数据来源：{0}（{1} 条）", TableName, _rows.Count)
                : "数据来源：" + (_dataNote.Length > 0 ? _dataNote : "内存预设数据");

            lblStatus.Text = string.Format("{0:yyyy-MM-dd} · {1} · {2} · 电耗 {3:N1} kWh · 气耗 {4:N1} m³ · 节能 {5:N1} kWh · {6}",
                date, SelectedDeviceName, SelectedShiftText, elec, air, save, source);

            lblHint.Text = SelectedShift == ShiftAll
                ? "白班 08:00-19:59 ／ 夜班 20:00-07:59"
                : (SelectedShift == ShiftDay ? "仅统计白班 08:00-19:59" : "仅统计夜班 20:00-07:59");
        }

        private void ClearView(string message)
        {
            _rows.Clear();
            _measureSave.Clear();
            gridDetail.Rows.Clear();

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                _hourElec[hour] = 0;
                _hourAir[hour] = 0;
                _hourStandby[hour] = 0;
                _hourSave[hour] = 0;
            }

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
            canvasPower.Invalidate();
            canvasAir.Invalidate();
            canvasMeasure.Invalidate();
        }

        #endregion

        #region 图表绘制

        /// <summary>柱状图：每小时电耗，白班蓝 / 夜班紫，非当前班次画灰</summary>
        private void CanvasPower_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasPower.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            Rectangle plot = GetPlotArea(bounds);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            double maxValue = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourElec[hour] > maxValue) maxValue = _hourElec[hour];
            }

            double scaleMax = NiceCeiling(maxValue, 4);
            bool decimalAxis = scaleMax < 20;

            DrawGridAndYAxis(g, plot, scaleMax, 4, decimalAxis);
            DrawXAxisHours(g, plot);

            float slot = plot.Width / (float)HoursPerDay;
            float barWidth = Math.Max(3f, slot * 0.62f);
            int shift = SelectedShift;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                bool inShift = ShiftAllows(shift, _hourIsDayShift[hour]);
                Color color = _hourIsDayShift[hour] ? DayColor : NightColor;
                if (!inShift) color = DimColor;

                int height = scaleMax <= 0 ? 0 : (int)Math.Round(plot.Height * _hourElec[hour] / scaleMax);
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

            if (maxValue <= 0)
            {
                DrawEmptyText(g, plot, "暂无电耗数据，点「生成演示数据」");
            }
        }

        /// <summary>折线图：每小时气耗（左轴，m³）/ 待机时长（右轴，分钟）</summary>
        private void CanvasAir_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasAir.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 80) return;

            g.Clear(Color.White);

            // 顶部多留 8px：图例在右上角，右轴最高刻度不能和它挤在一起
            Rectangle plot = GetPlotArea(bounds, 36, ChartTop + 8);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            double maxAir = 0;
            double maxStandby = 0;
            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                if (_hourAir[hour] > maxAir) maxAir = _hourAir[hour];
                if (_hourStandby[hour] > maxStandby) maxStandby = _hourStandby[hour];
            }

            double airScale = NiceCeiling(maxAir, 4);
            int standbyScale = StepCeiling((int)Math.Ceiling(maxStandby), 4);

            DrawGridAndYAxis(g, plot, airScale, 4, airScale < 20);
            DrawXAxisHours(g, plot);

            // 右轴：待机分钟
            for (int i = 0; i <= 4; i++)
            {
                int value = standbyScale - standbyScale * i / 4;
                int y = plot.Top + plot.Height * i / 4;
                TextRenderer.DrawText(g, value.ToString("N0"), _axisFont ?? Font,
                    new Rectangle(plot.Right + 3, y - 9, 33, 18), StandbyColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            int shift = SelectedShift;

            DrawAirSeries(g, plot, airScale, shift);
            DrawStandbySeries(g, plot, standbyScale, shift);

            DrawLegend(g, bounds, new[]
            {
                new LegendEntry(AirColor, "气耗 m³"),
                new LegendEntry(StandbyColor, "待机 分")
            });

            if (maxAir <= 0 && maxStandby <= 0)
            {
                DrawEmptyText(g, plot, "暂无气耗 / 待机数据");
            }
        }

        /// <summary>气耗折线（实线 + 圆点），非当前班次画灰点且断开连线</summary>
        private void DrawAirSeries(Graphics g, Rectangle plot, double scaleMax, int shift)
        {
            if (scaleMax <= 0) return;

            List<PointF> outside = new List<PointF>();
            List<List<PointF>> segments = BuildSeriesSegments(plot, _hourAir, scaleMax, shift, outside);
            DrawSeriesSegments(g, segments, outside, AirColor, DashStyle.Solid, false);
        }

        /// <summary>待机时长折线（虚线 + 方点），右轴刻度</summary>
        private void DrawStandbySeries(Graphics g, Rectangle plot, int scaleMax, int shift)
        {
            if (scaleMax <= 0) return;

            List<PointF> outside = new List<PointF>();
            List<List<PointF>> segments = BuildSeriesSegments(plot, _hourStandby, scaleMax, shift, outside);
            DrawSeriesSegments(g, segments, outside, StandbyColor, DashStyle.Dash, true);
        }

        /// <summary>
        /// 把 24 个小时点按“连续且属于当前班次”切成若干段：
        /// 班次之间必须断开，否则夜班筛选时 07 点和 20 点会被一条直线连起来，看着像有数据。
        /// 不在当前口径里的点收进 outside，画成灰色小点表示“有这个小时的数据”。
        /// </summary>
        private List<List<PointF>> BuildSeriesSegments(Rectangle plot, double[] values,
            double scaleMax, int shift, List<PointF> outside)
        {
            float slot = plot.Width / (float)HoursPerDay;
            List<List<PointF>> segments = new List<List<PointF>>();
            List<PointF> current = null;

            for (int hour = 0; hour < HoursPerDay; hour++)
            {
                float x = plot.Left + slot * hour + slot / 2f;
                float y = plot.Bottom - plot.Height * (float)(values[hour] / scaleMax);

                if (!ShiftAllows(shift, _hourIsDayShift[hour]))
                {
                    if (outside != null) outside.Add(new PointF(x, y));
                    current = null;
                    continue;
                }

                if (current == null)
                {
                    current = new List<PointF>();
                    segments.Add(current);
                }
                current.Add(new PointF(x, y));
            }

            return segments;
        }

        /// <summary>画折线段、数据点，以及口径外的灰色点</summary>
        private void DrawSeriesSegments(Graphics g, List<List<PointF>> segments, List<PointF> outside,
            Color color, DashStyle dash, bool squareMarker)
        {
            if (outside != null && outside.Count > 0)
            {
                using (Brush dim = new SolidBrush(DimColor))
                {
                    foreach (PointF point in outside)
                    {
                        if (squareMarker)
                            g.FillRectangle(dim, point.X - 2f, point.Y - 2f, 4f, 4f);
                        else
                            g.FillEllipse(dim, point.X - 2.2f, point.Y - 2.2f, 4.4f, 4.4f);
                    }
                }
            }

            if (segments == null || segments.Count == 0) return;

            using (Pen line = new Pen(color, squareMarker ? 1.6f : 1.8f))
            using (Brush dot = new SolidBrush(color))
            using (Brush inner = new SolidBrush(Color.White))
            {
                line.DashStyle = dash;

                foreach (List<PointF> segment in segments)
                {
                    if (segment.Count > 1)
                    {
                        g.DrawLines(line, segment.ToArray());
                    }

                    foreach (PointF point in segment)
                    {
                        if (squareMarker)
                        {
                            g.FillRectangle(dot, point.X - 2.5f, point.Y - 2.5f, 5f, 5f);
                        }
                        else
                        {
                            g.FillEllipse(dot, point.X - 3f, point.Y - 3f, 6f, 6f);
                            g.FillEllipse(inner, point.X - 1.2f, point.Y - 1.2f, 2.4f, 2.4f);
                        }
                    }
                }
            }
        }

        /// <summary>饼图：节能措施节电构成（按当前口径），中心显示合计节电</summary>
        private void CanvasMeasure_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = canvasMeasure.ClientRectangle;
            if (bounds.Width < 100 || bounds.Height < 90) return;

            g.Clear(Color.White);

            // 汇总成 4 个固定措施 + 其它，保证颜色稳定
            List<MeasureSlice> slices = BuildMeasureSlices();
            double total = 0;
            foreach (MeasureSlice slice in slices)
            {
                total += slice.Value;
            }

            int legendRows = 2;
            int legendHeight = legendRows * 22 + 6;
            int diameter = Math.Min(bounds.Width - 20, bounds.Height - legendHeight - 6);
            if (diameter < 60) diameter = Math.Min(bounds.Width - 12, bounds.Height - legendHeight);
            if (diameter <= 20) return;

            RectangleF outer = new RectangleF(
                (bounds.Width - diameter) / 2f,
                (bounds.Height - legendHeight - diameter) / 2f + 2f,
                diameter, diameter);

            if (total <= 0.0001)
            {
                using (Pen ring = new Pen(DimColor, Math.Max(6f, diameter / 8f)))
                {
                    g.DrawEllipse(ring, outer);
                }
                DrawEmptyText(g, bounds, "暂无节电数据");
                return;
            }

            float startAngle = -90f;
            using (Brush white = new SolidBrush(Color.White))
            {
                foreach (MeasureSlice slice in slices)
                {
                    if (slice.Value <= 0) continue;

                    float sweep = (float)(360.0 * slice.Value / total);

                    using (Brush brush = new SolidBrush(slice.Color))
                    {
                        if (sweep >= 359.99f)
                            g.FillEllipse(brush, outer);
                        else
                            g.FillPie(brush, outer.X, outer.Y, outer.Width, outer.Height, startAngle, sweep);
                    }
                    startAngle += sweep;
                }

                // 挖空成环形
                float holeRatio = 0.58f;
                RectangleF hole = new RectangleF(
                    outer.X + outer.Width * (1 - holeRatio) / 2f,
                    outer.Y + outer.Height * (1 - holeRatio) / 2f,
                    outer.Width * holeRatio, outer.Height * holeRatio);
                g.FillEllipse(white, hole);

                // 中心合计
                TextRenderer.DrawText(g, total.ToString("N1"), _centerFont ?? Font,
                    new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.16f), (int)hole.Width, 20),
                    Color.FromArgb(48, 49, 51), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "kWh", _axisFont ?? Font,
                    new Rectangle((int)hole.X, (int)(hole.Y + hole.Height * 0.56f), (int)hole.Width, 16),
                    TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // 图例：2 行 × 2 列
            int legendTop = bounds.Height - legendHeight + 2;
            int columnWidth = bounds.Width / 2;

            for (int i = 0; i < slices.Count; i++)
            {
                MeasureSlice slice = slices[i];
                int column = i % 2;
                int row = i / 2;
                int x = 8 + column * columnWidth;
                int y = legendTop + row * 22;

                using (Brush brush = new SolidBrush(slice.Color))
                {
                    g.FillRectangle(brush, x, y + 5, 10, 10);
                }

                double percent = total <= 0 ? 0 : slice.Value * 100.0 / total;
                bool empty = slice.Value <= 0;
                string text = empty
                    ? slice.ShortName + " —"
                    : string.Format("{0} {1:0.#}%", slice.ShortName, percent);

                TextRenderer.DrawText(g, text, _legendFont ?? Font,
                    new Rectangle(x + 15, y, columnWidth - 20, 20),
                    empty ? TextFaint : Color.FromArgb(78, 82, 90),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>饼图数据切片（固定 4 个措施，颜色、顺序都不变）</summary>
        private sealed class MeasureSlice
        {
            public string Code;
            public string ShortName;
            public Color Color;
            public double Value;
        }

        private List<MeasureSlice> BuildMeasureSlices()
        {
            List<MeasureSlice> slices = new List<MeasureSlice>(Measures.Length);

            foreach (MeasureInfo measure in Measures)
            {
                MeasureSlice slice = new MeasureSlice();
                slice.Code = measure.Code;
                slice.ShortName = measure.ShortName;
                slice.Color = measure.Color;

                double value;
                _measureSave.TryGetValue(measure.Code, out value);
                slice.Value = value;

                slices.Add(slice);
            }

            return slices;
        }

        #endregion

        #region 演示数据与导出

        /// <summary>生成演示数据：删掉当天记录后重建并写库（库不可用时只重建内存）</summary>
        private void OnDemoClick(object sender, EventArgs e)
        {
            if (cboDevice.SelectedItem == null)
            {
                MessageBox.Show(this, "请先选择机台。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;
            string dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string deviceCode = SelectedDeviceCode;

            bool written = false;

            if (EnsureTable())
            {
                try
                {
                    FreeSQLHelper.Delete<EnergySavingHourRecord>(
                        r => r.DeviceCode == deviceCode && r.RecordDate == dateText);

                    List<EnergySavingHourRecord> preset =
                        BuildPresetRows(date, deviceCode, SelectedDeviceName);

                    written = FreeSQLHelper.InsertBatch(preset) > 0;

                    LogHelper.Info(string.Format("节能统计生成演示数据：{0} {1}，{2} 条，{3}",
                        deviceCode, dateText, preset.Count, written ? "已写库" : "写库失败"), LogCategory);
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("生成节能演示数据失败：" + ex.Message, LogCategory);
                }
            }

            QueryData();

            MessageBox.Show(this,
                string.Format("已生成 {0:yyyy-MM-dd} 的节能预设数据：{1}（24 小时）。{2}",
                    date, SelectedDeviceName,
                    written ? "已写入数据库。" : "数据库不可用，当前仅内存显示。"),
                "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>导出 CSV：先按小时明细，再按措施汇总</summary>
        private void OnExportClick(object sender, EventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show(this, "当前没有可导出的数据，请先查询或生成演示数据。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime date = dtpDate.Value.Date;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = string.Format("节能统计_{0}_{1:yyyyMMdd}.csv", SelectedDeviceCode, date);
                dialog.Title = "导出节能统计";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder builder = new StringBuilder();

                    builder.AppendLine("节能统计");
                    builder.AppendLine("统计日期," + date.ToString("yyyy-MM-dd"));
                    builder.AppendLine("机台," + Csv(SelectedDeviceName) + "（" + Csv(SelectedDeviceCode) + "）");
                    builder.AppendLine("班次," + Csv(SelectedShiftText));
                    builder.AppendLine("数据来源," + Csv(_fromDatabase ? TableName : "内存预设数据"));
                    builder.AppendLine();

                    builder.AppendLine("时间段,班次,电耗(kWh),气耗(m3),待机(分),待机耗电(kWh),节电(kWh),节能措施,该小时节能率");

                    int shift = SelectedShift;
                    double sumElec = 0;
                    double sumAir = 0;
                    double sumSave = 0;

                    foreach (EnergySavingHourRecord row in _rows)
                    {
                        if (!ShiftAllows(shift, row.IsDayShift())) continue;

                        double hourRate = row.ElecKwh + row.SaveKwh <= 0
                            ? 0
                            : row.SaveKwh * 100.0 / (row.ElecKwh + row.SaveKwh);

                        sumElec += row.ElecKwh;
                        sumAir += row.AirM3;
                        sumSave += row.SaveKwh;

                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(string.Format("{0:00}:00-{0:00}:59", row.HourIndex)),
                            row.IsDayShift() ? "白班" : "夜班",
                            row.ElecKwh.ToString("0.00"),
                            row.AirM3.ToString("0.00"),
                            row.StandbyMinutes.ToString("0"),
                            row.StandbyPowerKwh.ToString("0.00"),
                            row.SaveKwh.ToString("0.00"),
                            Csv(string.IsNullOrEmpty(row.MeasureName) ? "—" : row.MeasureName),
                            hourRate.ToString("0.0") + "%"
                        }));
                    }

                    builder.AppendLine();
                    builder.AppendLine("合计,电耗(kWh)," + sumElec.ToString("0.00") + ",气耗(m3)," + sumAir.ToString("0.00") +
                        ",节电(kWh)," + sumSave.ToString("0.00"));

                    builder.AppendLine();
                    builder.AppendLine("节能措施,措施代码,节电量(kWh),占比");

                    double totalSave = 0;
                    foreach (MeasureSlice slice in BuildMeasureSlices())
                    {
                        totalSave += slice.Value;
                    }

                    foreach (MeasureSlice slice in BuildMeasureSlices())
                    {
                        if (slice.Value <= 0) continue;
                        double percent = totalSave <= 0 ? 0 : slice.Value * 100.0 / totalSave;
                        builder.AppendLine(string.Join(",", new[]
                        {
                            Csv(slice.ShortName),
                            Csv(slice.Code),
                            slice.Value.ToString("0.00"),
                            percent.ToString("0.0") + "%"
                        }));
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                    LogHelper.Info("节能统计导出：" + dialog.FileName, LogCategory);

                    MessageBox.Show(this, "已导出到：\r\n" + dialog.FileName, "导出完成",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "节能统计导出失败", LogCategory);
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

        #region 鼠标交互

        /// <summary>鼠标在柱状图上移动：高亮所在小时并提示明细</summary>
        private void CanvasPower_MouseMove(object sender, MouseEventArgs e)
        {
            Rectangle plot = GetPlotArea(canvasPower.ClientRectangle);
            if (plot.Width <= 0 || e.X < plot.Left || e.X > plot.Right || e.Y < plot.Top || e.Y > plot.Bottom)
            {
                SetHoverHour(-1);
                return;
            }

            int hour = (int)((e.X - plot.Left) / (plot.Width / (float)HoursPerDay));
            if (hour < 0) hour = 0;
            if (hour >= HoursPerDay) hour = HoursPerDay - 1;

            SetHoverHour(hour);

            EnergySavingHourRecord row = FindRow(hour);
            double standby = _hourStandby[hour];
            double save = _hourSave[hour];

            toolTip1.SetToolTip(canvasPower, string.Format(
                "{0:00}:00-{0:00}:59  {1}\n电耗 {2:N2} kWh · 气耗 {3:N2} m³\n待机 {4:N0} 分 · 节电 {5:N2} kWh{6}",
                hour, _hourIsDayShift[hour] ? "白班" : "夜班",
                _hourElec[hour], _hourAir[hour], standby, save,
                row == null || string.IsNullOrEmpty(row.MeasureName) ? string.Empty : "\n措施：" + row.MeasureName));
        }

        private void CanvasPower_MouseLeave(object sender, EventArgs e)
        {
            SetHoverHour(-1);
            toolTip1.SetToolTip(canvasPower, string.Empty);
        }

        private EnergySavingHourRecord FindRow(int hour)
        {
            foreach (EnergySavingHourRecord row in _rows)
            {
                if (row.HourIndex == hour) return row;
            }
            return null;
        }

        private void SetHoverHour(int hour)
        {
            if (_hoverHour == hour) return;
            _hoverHour = hour;
            canvasPower.Invalidate();
        }

        #endregion

        #region 绘制工具

        /// <summary>坐标区（扣除轴与标题占位）</summary>
        private Rectangle GetPlotArea(Rectangle bounds)
        {
            return GetPlotArea(bounds, ChartRight);
        }

        /// <summary>坐标区，可单独指定右侧留白（双轴图给右轴留宽度）</summary>
        private Rectangle GetPlotArea(Rectangle bounds, int rightMargin)
        {
            return GetPlotArea(bounds, rightMargin, ChartTop);
        }

        /// <summary>坐标区，右侧留白与顶部留白都可单独指定</summary>
        private Rectangle GetPlotArea(Rectangle bounds, int rightMargin, int topMargin)
        {
            return new Rectangle(
                ChartLeft, topMargin,
                bounds.Width - ChartLeft - rightMargin,
                bounds.Height - topMargin - ChartBottom);
        }

        /// <summary>网格 + 左边 Y 轴刻度</summary>
        private void DrawGridAndYAxis(Graphics g, Rectangle plot, double scaleMax, int divisions, bool decimalAxis)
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

            string format = decimalAxis ? "0.#" : "N0";

            for (int i = 0; i <= divisions; i++)
            {
                double value = scaleMax - scaleMax * i / divisions;
                int y = plot.Top + plot.Height * i / divisions;

                TextRenderer.DrawText(g, value.ToString(format), _axisFont ?? Font,
                    new Rectangle(0, y - 9, ChartLeft - 6, 18), TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>X 轴：每 3 小时一个刻度，末尾补 23</summary>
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

        /// <summary>柱体顶部小圆角</summary>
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

        /// <summary>Y 轴上限（浮点）：把最大值按 4 段取整到 1/2/2.5/5 的倍数</summary>
        private static double NiceCeiling(double value, int divisions)
        {
            if (divisions <= 0) divisions = 4;
            if (value <= 0) return divisions;

            double step = value / divisions;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(step)));
            double[] factors = { 1, 2, 2.5, 5, 10 };

            foreach (double factor in factors)
            {
                if (step <= factor * magnitude) return factor * magnitude * divisions;
            }
            return 10 * magnitude * divisions;
        }

        /// <summary>Y 轴上限（整数）：把最大值按 4 段取整到 1/2/5/10 的倍数</summary>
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

        private static string ShortDate(DateTime date)
        {
            return date.ToString("MM-dd");
        }

        /// <summary>
        /// 稳定哈希（FNV-1a）。不要用 string.GetHashCode：
        /// 它每个进程的随机种子不同，会导致同一天两次启动生成的演示数据不一样。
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

        /// <summary>Panel 的 DoubleBuffered 是 protected，用反射打开（否则自绘会闪）</summary>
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
}
