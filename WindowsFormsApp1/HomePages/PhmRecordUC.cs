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
    /// PHM 记录页（Prognostics and Health Management，设备健康管理）：
    /// 把报警记录换算成"设备健康分"，并支持报警确认闭环。
    ///
    /// 健康评分口径（满分 100，越低越危险）：
    ///   100 - 报警扣分 - 质量扣分
    ///   报警扣分 = 紧急×12 + 故障×6 + 警告×2 + 提示×0.5
    ///   质量扣分 = 不合格率(%) × 0.3
    /// 扣分系数是经验值，现场可以根据设备新旧在配置里调（这里先写成常量并注释清楚）。
    ///
    /// 报警确认：把 tb_alarm.status 从 0/1 改成 2（Confirmed）并记录确认人与时间。
    /// 这一步是"我看到了、我处理了"的凭证，事后追责/复盘靠它区分"没人管"和"已处理"。
    /// </summary>
    public class PhmRecordUC : HomePageBase
    {
        #region 字段

        private readonly ComboBox _cboRange;
        private readonly ComboBox _cboLevel;
        private readonly DataGridView _grid;

        private readonly Label _lblHealth;
        private readonly Label _lblOpenAlarm;
        private readonly Label _lblTotalAlarm;
        private readonly Label _lblDownTime;

        private readonly Label _lblLevelEmergency;
        private readonly Label _lblLevelFault;
        private readonly Label _lblLevelWarning;
        private readonly Label _lblLevelInfo;
        private readonly Label _lblHealthTip;

        /// <summary>当前列表中的报警（与表格行一一对应）</summary>
        private readonly List<Alarm> _alarms = new List<Alarm>();

        #endregion

        public PhmRecordUC()
            : base("PHM记录", "设备健康评分、报警分级统计与报警确认")
        {
            // ---------- 工具栏 ----------
            _cboRange = AddComboBox("时间范围", 110);
            _cboRange.Items.AddRange(new object[] { "近 7 天", "近 30 天", "近 90 天", "全部" });
            _cboRange.SelectedIndex = 1;

            _cboLevel = AddComboBox("等级", 110);
            _cboLevel.Items.AddRange(new object[] { "全部", "提示", "警告", "故障", "紧急停机" });
            _cboLevel.SelectedIndex = 0;

            AddToolButton("刷新", 76, true, (s, e) => Query());
            AddToolButton("确认报警", 88, false, (s, e) => ConfirmSelected());
            AddToolButton("导出CSV", 88, false, (s, e) => Export());

            // ---------- 主体 ----------
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("设备健康评分", out _lblHealth),
                PageUi.KpiCard("未恢复报警", out _lblOpenAlarm),
                PageUi.KpiCard("区间报警总数", out _lblTotalAlarm),
                PageUi.KpiCard("累计报警时长(h)", out _lblDownTime));

            TableLayoutPanel split = new TableLayoutPanel();
            split.Dock = DockStyle.Fill;
            split.BackColor = Color.Transparent;
            split.ColumnCount = 2;
            split.RowCount = 1;
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 左：报警列表
            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0, 0, 12, 0);
            gridCard.Padding = new Padding(10, 8, 10, 10);

            _grid = PageUi.Grid();
            PageUi.AddColumn(_grid, "time", "报警时间", 115);
            PageUi.AddColumn(_grid, "code", "代码", 60);
            PageUi.AddColumn(_grid, "name", "报警名称", 110);
            PageUi.AddColumn(_grid, "level", "等级", 50, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(_grid, "source", "来源", 45, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(_grid, "status", "状态", 50, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(_grid, "duration", "持续(s)", 47, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(_grid, "desc", "描述", 140);
            PageUi.AddColumn(_grid, "confirm", "确认人", 55);
            gridCard.Controls.Add(_grid);

            // 右：分级统计
            Panel statCard = PageUi.Card();
            statCard.Dock = DockStyle.Fill;
            statCard.Margin = new Padding(0);
            statCard.Padding = new Padding(16, 12, 16, 12);

            TableLayoutPanel stat = new TableLayoutPanel();
            stat.Dock = DockStyle.Fill;
            stat.BackColor = Color.Transparent;
            stat.ColumnCount = 2;
            stat.RowCount = 6;
            stat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            stat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            for (int i = 0; i < 5; i++) stat.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            stat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label statTitle = new Label();
            statTitle.Text = "报警等级分布";
            statTitle.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            statTitle.ForeColor = PageUi.TextColor;
            statTitle.Dock = DockStyle.Fill;
            statTitle.TextAlign = ContentAlignment.MiddleLeft;

            stat.Controls.Add(statTitle, 0, 0);
            stat.SetColumnSpan(statTitle, 2);

            AddStatRow(stat, 1, "紧急停机", out _lblLevelEmergency, PageUi.ErrorColor);
            AddStatRow(stat, 2, "故障", out _lblLevelFault, PageUi.ErrorColor);
            AddStatRow(stat, 3, "警告", out _lblLevelWarning, PageUi.WarnColor);
            AddStatRow(stat, 4, "提示", out _lblLevelInfo, PageUi.SubColor);

            _lblHealthTip = new Label();
            _lblHealthTip.Dock = DockStyle.Fill;
            _lblHealthTip.Font = new Font("微软雅黑", 8.5F);
            _lblHealthTip.ForeColor = PageUi.SubColor;
            _lblHealthTip.Margin = new Padding(0, 8, 0, 0);
            _lblHealthTip.Text = "评分口径：100 - 报警扣分（紧急12/故障6/警告2/提示0.5） - 不合格率×0.3。\r\n"
                + "低于 60 分建议停机检修；60~80 分需关注；高于 80 分正常。";
            stat.Controls.Add(_lblHealthTip, 0, 5);
            stat.SetColumnSpan(_lblHealthTip, 2);
            stat.RowStyles[5] = new RowStyle(SizeType.Percent, 100F);

            statCard.Controls.Add(stat);

            split.Controls.Add(gridCard, 0, 0);
            split.Controls.Add(statCard, 1, 0);

            layout.Controls.Add(kpi, 0, 0);
            layout.Controls.Add(split, 0, 1);
            Body.Controls.Add(layout);
        }

        private static void AddStatRow(TableLayoutPanel table, int row, string caption, out Label valueLabel, Color valueColor)
        {
            Label cap = new Label();
            cap.Text = caption;
            cap.Dock = DockStyle.Fill;
            cap.TextAlign = ContentAlignment.MiddleLeft;
            cap.ForeColor = PageUi.SubColor;
            cap.Font = PageUi.BodyFont;

            valueLabel = new Label();
            valueLabel.Text = "0";
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleRight;
            valueLabel.ForeColor = valueColor;
            valueLabel.Font = new Font("微软雅黑", 10F, FontStyle.Bold);

            table.Controls.Add(cap, 0, row);
            table.Controls.Add(valueLabel, 1, row);
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            Query();
        }

        protected override void OnPageVisible()
        {
            Query();
        }

        #endregion

        #region 查询与统计

        private void Query()
        {
            Guard("查询PHM记录", () =>
            {
                if (!RequireDb()) return;

                // 时间范围：按字符串前 10 位（yyyy-MM-dd）比较，start_time/alarm_time 都是定长格式
                DateTime today = DateTime.Now.Date;
                string fromText = null;
                int rangeIndex = _cboRange.SelectedIndex;
                if (rangeIndex == 0) fromText = today.AddDays(-6).ToString("yyyy-MM-dd");
                else if (rangeIndex == 1) fromText = today.AddDays(-29).ToString("yyyy-MM-dd");
                else if (rangeIndex == 2) fromText = today.AddDays(-89).ToString("yyyy-MM-dd");

                // 近期 500 条足够覆盖 90 天的报警量；内存里再按时间与等级过滤，避免 90 次逐日查询
                List<Alarm> latest = FreeSQLHelper.Top<Alarm>(500, null, a => a.AlarmTime, false);

                IEnumerable<Alarm> filtered = latest;
                if (fromText != null)
                {
                    string from = fromText;
                    filtered = filtered.Where(a => !string.IsNullOrEmpty(a.AlarmTime) && string.CompareOrdinal(a.AlarmTime, from) >= 0);
                }

                if (_cboLevel.SelectedIndex > 0)
                {
                    int level = _cboLevel.SelectedIndex;   // 1=提示 2=警告 3=故障 4=紧急，正好等于 AlarmSeverity
                    filtered = filtered.Where(a => a.AlarmLevel == level);
                }

                _alarms.Clear();
                _alarms.AddRange(filtered.ToList());

                FillGrid();
                UpdateStatistics(latest, fromText);

                SetStatus(string.Format("区间报警 {0} 条；确认操作会写入数据库（状态改为「已确认」）。", _alarms.Count));
            });
        }

        /// <summary>统计用全量（不受等级筛选影响），这样分级分布才有意义</summary>
        private void UpdateStatistics(List<Alarm> latest, string fromText)
        {
            IEnumerable<Alarm> inRange = latest;
            if (fromText != null)
            {
                string from = fromText;
                inRange = inRange.Where(a => !string.IsNullOrEmpty(a.AlarmTime) && string.CompareOrdinal(a.AlarmTime, from) >= 0);
            }

            List<Alarm> list = inRange.ToList();

            int emergency = list.Count(a => a.AlarmLevel == (int)AlarmSeverity.Emergency);
            int fault = list.Count(a => a.AlarmLevel == (int)AlarmSeverity.Fault);
            int warning = list.Count(a => a.AlarmLevel == (int)AlarmSeverity.Warning);
            int info = list.Count(a => a.AlarmLevel == (int)AlarmSeverity.Info);

            _lblLevelEmergency.Text = emergency.ToString();
            _lblLevelFault.Text = fault.ToString();
            _lblLevelWarning.Text = warning.ToString();
            _lblLevelInfo.Text = info.ToString();

            long openAlarm = FreeSQLHelper.Count<Alarm>(a => a.Status == (int)AlarmStatus.Unrecovered);

            // 质量扣分：区间内不合格率
            int totalWeld;
            int ngWeld;

            if (fromText == null)
            {
                totalWeld = (int)FreeSQLHelper.Count<WeldRecord>();
                ngWeld = (int)FreeSQLHelper.Count<WeldRecord>(r => r.Result == WeldResult.Ng);
            }
            else
            {
                // 区间较长时取最近 2000 条记录估算不合格率（PHM 只看趋势，不需要精确到每一根）；
                // 时间过滤放在内存里做——字符串比较交给 SQL 方言不可靠，取回来再比最稳
                List<WeldRecord> recent = FreeSQLHelper.Top<WeldRecord>(2000, null, r => r.StartTime, false);
                string from = fromText;
                recent = recent
                    .Where(r => !string.IsNullOrEmpty(r.StartTime) && string.CompareOrdinal(r.StartTime, from) >= 0)
                    .ToList();

                totalWeld = recent.Count;
                ngWeld = recent.Count(r => r.Result == WeldResult.Ng);
            }

            double ngRate = totalWeld == 0 ? 0 : ngWeld * 100.0 / totalWeld;

            double penalty = emergency * 12.0 + fault * 6.0 + warning * 2.0 + info * 0.5;
            double score = 100.0 - penalty - ngRate * 0.3;
            if (score < 0) score = 0;
            if (score > 100) score = 100;

            _lblHealth.Text = score.ToString("0");
            _lblHealth.ForeColor = score >= 80 ? PageUi.OkColor : (score >= 60 ? PageUi.WarnColor : PageUi.ErrorColor);

            _lblOpenAlarm.Text = openAlarm.ToString();
            _lblOpenAlarm.ForeColor = openAlarm == 0 ? PageUi.OkColor : PageUi.ErrorColor;

            _lblTotalAlarm.Text = list.Count.ToString();
            _lblDownTime.Text = (list.Sum(a => a.DurationSec) / 3600.0).ToString("0.0");
        }

        private void FillGrid()
        {
            _grid.SuspendLayout();
            _grid.Rows.Clear();

            foreach (Alarm a in _alarms)
            {
                int index = _grid.Rows.Add(
                    a.AlarmTime,
                    a.AlarmCode,
                    a.AlarmName,
                    ((AlarmSeverity)a.AlarmLevel).ToText(),
                    ((AlarmSource)a.Source).ToText(),
                    ((AlarmStatus)a.Status).ToText(),
                    a.DurationSec,
                    string.IsNullOrEmpty(a.Description) ? "-" : a.Description,
                    string.IsNullOrEmpty(a.ConfirmUser) ? "" : a.ConfirmUser);

                Color color = PageUi.TextColor;
                if (a.AlarmLevel >= (int)AlarmSeverity.Fault) color = PageUi.ErrorColor;
                else if (a.AlarmLevel == (int)AlarmSeverity.Warning) color = PageUi.WarnColor;
                else color = PageUi.SubColor;

                _grid.Rows[index].DefaultCellStyle.ForeColor = color;

                // 未恢复报警加浅红底，比只改字的颜色更醒目
                if (a.Status == (int)AlarmStatus.Unrecovered)
                    _grid.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(253, 240, 240);
            }

            _grid.ResumeLayout();
        }

        #endregion

        #region 报警确认

        private void ConfirmSelected()
        {
            if (_grid.CurrentRow == null || _grid.CurrentRow.Index >= _alarms.Count)
            {
                SetStatus("请先选中一条报警记录。", true);
                return;
            }

            Alarm alarm = _alarms[_grid.CurrentRow.Index];

            if (alarm.Status == (int)AlarmStatus.Confirmed)
            {
                SetStatus("该报警已确认过（" + alarm.ConfirmUser + " " + alarm.ConfirmTime + "）。", true);
                return;
            }

            if (MessageBox.Show(this, "确认报警「" + alarm.AlarmCode + " " + alarm.AlarmName + "」已处理？",
                    "报警确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Guard("确认报警", () =>
            {
                if (!RequireDb()) return;

                FreeSQLHelper.UpdateField<Alarm, int>(a => a.Id == alarm.Id, a => a.Status, (int)AlarmStatus.Confirmed);
                FreeSQLHelper.UpdateField<Alarm, string>(a => a.Id == alarm.Id, a => a.ConfirmUser, Environment.UserName);
                FreeSQLHelper.UpdateField<Alarm, string>(a => a.Id == alarm.Id, a => a.ConfirmTime,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                LogHelper.Info(string.Format("报警已确认：{0} {1}，确认人 {2}", alarm.AlarmCode, alarm.AlarmName, Environment.UserName), "System");
                SetStatus("报警「" + alarm.AlarmCode + "」已确认。");
                Query();
            });
        }

        private void Export()
        {
            if (_grid.Rows.Count == 0)
            {
                SetStatus("当前没有可导出的报警记录。", true);
                return;
            }
            try
            {
                if (PageUi.ExportCsv(_grid, "PHM报警记录", this))
                    SetStatus("已导出 " + _grid.Rows.Count + " 条报警记录。");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "导出PHM记录失败", "System");
                SetStatus("导出失败：" + ex.Message, true);
            }
        }

        #endregion
    }
}