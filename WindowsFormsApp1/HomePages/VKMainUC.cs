using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entity;
using Helper;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// VK 主页面：焊接过程的实时监控看板。
    ///
    /// 与原「主页面」（HomePageUC 里的通讯通道 + 日志）分工不同：
    /// 主页面看的是"系统通不通"，这一页看的是"活儿干得怎么样"——
    /// 今日产量、良率、未恢复报警、设备在线状态，以及当前工单/配方/关键工艺参数。
    ///
    /// 数据来源：tb_weld_record / tb_alarm / tb_device / tb_weld_task / tb_recipe。
    /// 刷新策略：进入页面刷一次，之后每 5 秒静默刷新一次（只查当天的数据，SQLite 本地查询开销很小）。
    /// </summary>
    public class VKMainUC : HomePageBase
    {
        #region 字段

        private readonly Label _lblOutput;      // 今日产量
        private readonly Label _lblYield;       // 今日良率
        private readonly Label _lblAlarm;       // 未恢复报警
        private readonly Label _lblDevice;      // 设备状态
        private readonly Label _lblDeviceInfo;  // 设备详情
        private readonly Label _lblTask;        // 当前工单
        private readonly Label _lblProgress;    // 工单进度
        private readonly Label _lblRecipe;      // 当前配方
        private readonly Label _lblParam;       // 关键参数
        private readonly Label _lblUpdate;      // 右上角刷新时间
        private readonly DataGridView _grid;    // 今日焊接记录

        /// <summary>5 秒刷新定时器</summary>
        private readonly Timer _timer = new Timer();

        #endregion

        public VKMainUC()
            : base("VK主页面", "焊接实时监控：今日产量 / 质量 / 设备与工艺状态")
        {
            BuildBody(out _lblOutput, out _lblYield, out _lblAlarm, out _lblDevice,
                      out _lblDeviceInfo, out _lblTask, out _lblProgress, out _lblRecipe,
                      out _lblParam, out _lblUpdate, out _grid);

            _timer.Interval = 5000;
            _timer.Tick += Timer_Tick;

            // 用 Disposed 而不是 HandleDestroyed：句柄重建时定时器不能被销毁
            Disposed += (s, e) =>
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
                _timer.Dispose();
            };
        }

        #region 界面搭建

        private void BuildBody(out Label lblOutput, out Label lblYield, out Label lblAlarm, out Label lblDevice,
            out Label lblDeviceInfo, out Label lblTask, out Label lblProgress, out Label lblRecipe,
            out Label lblParam, out Label lblUpdate, out DataGridView grid)
        {
            // ---------- 主体：左（KPI + 记录表） / 右（当前工况卡片） ----------
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 336F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ---------- 左侧 ----------
            TableLayoutPanel left = new TableLayoutPanel();
            left.Dock = DockStyle.Fill;
            left.BackColor = Color.Transparent;
            left.ColumnCount = 1;
            left.RowCount = 2;
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            left.Margin = new Padding(0);

            // KPI 行：4 张卡等宽铺满
            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("今日焊次（根）", out lblOutput),
                PageUi.KpiCard("今日良率", out lblYield),
                PageUi.KpiCard("未恢复报警", out lblAlarm),
                PageUi.KpiCard("设备状态", out lblDevice));

            // 记录表卡片
            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);

            Label gridTitle = new Label();
            gridTitle.Text = "今日焊接记录（最近 100 条）";
            gridTitle.Dock = DockStyle.Top;
            gridTitle.Height = 34;
            gridTitle.TextAlign = ContentAlignment.MiddleLeft;
            gridTitle.Padding = new Padding(12, 0, 0, 0);
            gridTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            gridTitle.ForeColor = PageUi.TextColor;
            gridTitle.BackColor = Color.Transparent;

            grid = PageUi.Grid();
            grid.Dock = DockStyle.Fill;

            Panel gridInner = new Panel();
            gridInner.Dock = DockStyle.Fill;
            gridInner.Padding = new Padding(10, 0, 10, 10);
            gridInner.BackColor = Color.Transparent;
            gridInner.Controls.Add(grid);

            gridCard.Controls.Add(gridInner);
            gridCard.Controls.Add(gridTitle);

            left.Controls.Add(kpi, 0, 0);
            left.Controls.Add(gridCard, 0, 1);

            // ---------- 右侧：当前工况 ----------
            Panel infoCard = PageUi.Card();
            infoCard.Dock = DockStyle.Fill;
            infoCard.Margin = new Padding(12, 0, 0, 0);
            infoCard.Padding = new Padding(16, 12, 16, 12);

            TableLayoutPanel info = new TableLayoutPanel();
            info.Dock = DockStyle.Fill;
            info.BackColor = Color.Transparent;
            info.ColumnCount = 1;
            info.RowCount = 7;
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));   // 小标题
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));   // 设备
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // 工单
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));   // 进度
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // 配方
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));   // 参数标题
            info.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // 参数正文

            Label infoTitle = new Label();
            infoTitle.Text = "当前工况";
            infoTitle.Dock = DockStyle.Fill;
            infoTitle.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            infoTitle.ForeColor = PageUi.TextColor;
            infoTitle.TextAlign = ContentAlignment.MiddleLeft;
            infoTitle.BackColor = Color.Transparent;

            lblDeviceInfo = MakeFieldLabel();
            lblDeviceInfo.Text = "设备：--";

            lblTask = MakeFieldLabel();
            lblTask.Text = "工单：--";

            lblProgress = MakeFieldLabel();
            lblProgress.Text = "进度：--";

            lblRecipe = MakeFieldLabel();
            lblRecipe.Text = "配方：--";

            Label paramTitle = new Label();
            paramTitle.Text = "关键工艺参数";
            paramTitle.Dock = DockStyle.Fill;
            paramTitle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            paramTitle.ForeColor = PageUi.SubColor;
            paramTitle.TextAlign = ContentAlignment.MiddleLeft;
            paramTitle.BackColor = Color.Transparent;

            lblParam = new Label();
            lblParam.Dock = DockStyle.Fill;
            lblParam.Font = new Font("微软雅黑", 9F);
            lblParam.ForeColor = PageUi.TextColor;
            lblParam.TextAlign = ContentAlignment.TopLeft;
            lblParam.BackColor = Color.Transparent;
            lblParam.Text = "暂无配方数据";

            info.Controls.Add(infoTitle, 0, 0);
            info.Controls.Add(lblDeviceInfo, 0, 1);
            info.Controls.Add(lblTask, 0, 2);
            info.Controls.Add(lblProgress, 0, 3);
            info.Controls.Add(lblRecipe, 0, 4);
            info.Controls.Add(paramTitle, 0, 5);
            info.Controls.Add(lblParam, 0, 6);
            infoCard.Controls.Add(info);

            layout.Controls.Add(left, 0, 0);
            layout.Controls.Add(infoCard, 1, 0);
            Body.Controls.Add(layout);

            // ---------- 右上角：刷新时间 ----------
            lblUpdate = new Label();
            lblUpdate.AutoSize = true;
            lblUpdate.Font = new Font("微软雅黑", 9F);
            lblUpdate.ForeColor = PageUi.SubColor;
            lblUpdate.Text = "尚未刷新";
            lblUpdate.Margin = new Padding(0, 4, 0, 0);
            HeaderRight.Controls.Add(lblUpdate);

            // ---------- 表格列 ----------
            PageUi.AddColumn(grid, "time", "时间", 55);
            PageUi.AddColumn(grid, "no", "记录号", 95);
            PageUi.AddColumn(grid, "current", "电流(A)", 42, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(grid, "voltage", "电压(V)", 42, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(grid, "duration", "时长(s)", 42, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(grid, "result", "结果", 36, DataGridViewContentAlignment.MiddleCenter);
        }

        private static Label MakeFieldLabel()
        {
            Label lbl = new Label();
            lbl.Dock = DockStyle.Fill;
            lbl.Font = PageUi.BodyFont;
            lbl.ForeColor = PageUi.TextColor;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.BackColor = Color.Transparent;
            return lbl;
        }

        #endregion

        #region 数据刷新

        protected override void OnPageLoad()
        {
            RefreshData();
            _timer.Start();
        }

        protected override void OnPageVisible()
        {
            RefreshData();
            if (!_timer.Enabled) _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            RefreshData();
        }

        /// <summary>
        /// 取一次当天数据并刷新界面。所有查询都包在 Guard 里，
        /// 数据库临时被锁/表被删也只会在状态栏报错，不会弹崩溃框。
        /// </summary>
        private void RefreshData()
        {
            Guard("刷新VK主页面", () =>
            {
                if (!RequireDb()) return;

                string today = DateTime.Now.ToString("yyyy-MM-dd");

                // 当天全部焊接记录（数据量：一个班几百条，直接全取再统计）
                List<WeldRecord> records = FreeSQLHelper.GetList<WeldRecord>(
                    r => r.StartTime.StartsWith(today), r => r.StartTime, false);

                int total = records.Count;
                int ok = records.Count(r => r.Result == WeldResult.Ok);
                double yieldRate = total == 0 ? 0 : ok * 100.0 / total;

                // 未恢复报警条数（0=未恢复）
                long alarmCount = FreeSQLHelper.Count<Alarm>(a => a.Status == (int)AlarmStatus.Unrecovered);

                // 启用的设备取第一台作为"当前设备"（单机版上位机一般只配一台）
                Device device = FreeSQLHelper.GetList<Device>(d => d.Enable, d => d.Id).FirstOrDefault();

                // ---------- KPI ----------
                _lblOutput.Text = total.ToString();
                _lblYield.Text = total == 0 ? "--" : yieldRate.ToString("0.0") + "%";
                _lblYield.ForeColor = total == 0 ? PageUi.TextColor
                    : (yieldRate >= 98 ? PageUi.OkColor : (yieldRate >= 95 ? PageUi.WarnColor : PageUi.ErrorColor));

                _lblAlarm.Text = alarmCount.ToString();
                _lblAlarm.ForeColor = alarmCount == 0 ? PageUi.OkColor : PageUi.ErrorColor;

                _lblDevice.Text = device == null ? "未配置" : ((DeviceStatus)device.Status).ToText();
                _lblDevice.ForeColor = device == null ? PageUi.SubColor
                    : (device.Status == (int)DeviceStatus.Running || device.Status == (int)DeviceStatus.Online
                        ? PageUi.OkColor
                        : (device.Status == (int)DeviceStatus.Alarm ? PageUi.ErrorColor : PageUi.WarnColor));

                // ---------- 设备详情 ----------
                if (device == null)
                {
                    _lblDeviceInfo.Text = "设备：未在【设备台账】中配置启用设备";
                }
                else
                {
                    _lblDeviceInfo.Text = string.Format("设备：{0}（{1}）\r\n通讯：{2}  {3}:{4}   状态：{5}",
                        device.DeviceName, device.DeviceCode,
                        ((LinkProtocol)device.Protocol).ToText(),
                        string.IsNullOrEmpty(device.IpAddress) ? "-" : device.IpAddress,
                        device.Port,
                        ((DeviceStatus)device.Status).ToText());
                }

                // ---------- 当前工单 / 配方 ----------
                WeldTask task = FreeSQLHelper.Top<WeldTask>(1,
                    t => t.Status == TaskStatus.Running, t => t.Id, false).FirstOrDefault();

                if (task == null)
                {
                    // 没有生产中的工单就退而显示最新一条待生产工单，方便操作员确认接下来做什么
                    task = FreeSQLHelper.Top<WeldTask>(1,
                        t => t.Status == TaskStatus.Pending, t => t.Id, false).FirstOrDefault();
                }

                if (task == null)
                {
                    _lblTask.Text = "工单：当前无生产任务";
                    _lblProgress.Text = "进度：--";
                }
                else
                {
                    _lblTask.Text = string.Format("工单：{0}\r\n状态：{1}", task.TaskNo, task.Status.ToText());
                    double percent = task.PlanQty <= 0 ? 0 : task.FinishedQty * 100.0 / task.PlanQty;
                    _lblProgress.Text = string.Format("进度：{0}/{1} 根（{2:0.0}%）  合格 {3}",
                        task.FinishedQty, task.PlanQty, percent, task.OkQty);
                }

                Recipe recipe = null;
                if (task != null && task.RecipeId > 0)
                    recipe = FreeSQLHelper.GetById<Recipe>(task.RecipeId);

                if (recipe == null)
                {
                    // 没有工单就取默认配方，再退化为任一启用配方
                    recipe = FreeSQLHelper.First<Recipe>(r => r.IsDefault);
                    if (recipe == null)
                        recipe = FreeSQLHelper.GetList<Recipe>(r => r.Status == RecipeStatus.Enabled, r => r.Id).FirstOrDefault();
                }

                if (recipe == null)
                {
                    _lblRecipe.Text = "配方：暂无可用配方";
                    _lblParam.Text = "请先在【参数管控】或【配方管理】中建立配方。";
                }
                else
                {
                    _lblRecipe.Text = string.Format("配方：{0} {1}\r\n版本 V{2}   状态 {3}",
                        recipe.RecipeCode, recipe.RecipeName, recipe.Version, recipe.Status.ToText());

                    _lblParam.Text =
                        string.Format("焊接电流：{0}\r\n电弧电压：{1}\r\n焊接速度：{2}\r\n送丝速度：{3}\r\n保护气：{4} {5}",
                            FormatNumber(recipe.WeldCurrent, " A"),
                            FormatNumber(recipe.WeldVoltage, " V"),
                            FormatNumber(recipe.WeldSpeed, " mm/min"),
                            FormatNumber(recipe.WireFeedSpeed, " m/min"),
                            string.IsNullOrEmpty(recipe.GasType) ? "-" : recipe.GasType,
                            FormatNumber(recipe.GasFlow, " L/min"));
                }

                // ---------- 最近记录表 ----------
                _grid.SuspendLayout();
                _grid.Rows.Clear();

                foreach (WeldRecord r in records.Take(100))
                {
                    string time = string.IsNullOrEmpty(r.StartTime) || r.StartTime.Length < 19
                        ? r.StartTime
                        : r.StartTime.Substring(11);

                    int index = _grid.Rows.Add(
                        time,
                        r.RecordNo,
                        r.AvgCurrent.ToString("0.0"),
                        r.AvgVoltage.ToString("0.0"),
                        (r.DurationMs / 1000.0).ToString("0.0"),
                        r.Result.ToText());

                    // 不合格行标红，扫一眼就能发现异常
                    if (r.Result == WeldResult.Ng)
                        _grid.Rows[index].DefaultCellStyle.ForeColor = PageUi.ErrorColor;
                }

                _grid.ResumeLayout();

                _lblUpdate.Text = "更新于 " + DateTime.Now.ToString("HH:mm:ss") + "（每 5 秒自动刷新）";
                SetStatus(string.Format("今日焊次 {0} 根，合格 {1} 根，不合格 {2} 根；未恢复报警 {3} 条。",
                    total, ok, total - ok, alarmCount));
            });
        }

        private static string FormatNumber(double? value, string unit)
        {
            return value.HasValue ? value.Value.ToString("0.##") + unit : "--";
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // VKMainUC
            // 
            this.Name = "VKMainUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}