using System;
using System.Data;
using System.Windows.Forms;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.DataPages
{
    /// <summary>
    /// 产能统计（数据统计页的“产能统计”按钮）：
    /// 按日期区间统计每天焊接总数 / 良品 / 不良 / 良率，数据来自 tb_weld_record（列名用库里的 create_time / result）。
    ///
    /// 代码分成两个文件：
    ///   - OutputStatisticsUC.Designer.cs：设计代码，标题栏 + 筛选条 + DataGridView 的布局；
    ///   - 本文件：逻辑代码，事件绑定、SQL 查询、汇总计算。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏，所以
    ///   只做一次的初始化放 OnPageLoaded()，每次进入要刷新的放 OnPageShown()。
    /// </summary>
    public partial class OutputStatisticsUC : SubPageBase
    {
        private const string PageLogCategory = "Page";

        public OutputStatisticsUC()
        {
            InitializeComponent();


            // 默认统计最近 7 天
            dtpStart.Value = DateTime.Today.AddDays(-6);
            dtpEnd.Value = DateTime.Today;

            // 事件统一在这里绑定，设计器里不再双击生成同名事件，避免重复挂两次
            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            dtpStart.ValueChanged += OnDateChanged;
            dtpEnd.ValueChanged += OnDateChanged;
        }

        /// <summary>首次显示：表格列由 SQL 结果自动生成，这里只做一次性设置。</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            // 不允许用户改数据；列宽随窗口自适应（Designer 里已设，这里做二次保险）
            dgvStatistics.ReadOnly = true;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>每次进入本页刷新一次</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();
            QueryStatistics();
        }

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryStatistics();
        }

        /// <summary>刷新：把区间恢复成最近 7 天再查一次</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(-6);
            dtpEnd.Value = DateTime.Today;
            QueryStatistics();
        }

        /// <summary>起止日期改了就自动重查（两个日期都会触发一次，查询本身很快）</summary>
        private void OnDateChanged(object sender, EventArgs e)
        {
            if (Visible) QueryStatistics();
        }

        /// <summary>
        /// 查询并绑定：一天一行，良率 = 良品数 / 总数 * 100，保留两位小数。
        /// SQL 参数用匿名对象传入，FreeSql 会转成 @startTime / @endTime 的绑定参数，不做字符串拼接。
        /// </summary>
        private void QueryStatistics()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                dgvStatistics.DataSource = null;
                lblSummary.Text = "数据库未就绪，无法统计（请到「系统设置 → 通讯设置 → 数据库」检查）";
                return;
            }

            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show(this, "开始日期不能晚于结束日期。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            const string sql =
                "SELECT substr(create_time, 1, 10) AS 统计日期, " +
                "       COUNT(1) AS 总数, " +
                "       SUM(CASE WHEN result = 1 THEN 1 ELSE 0 END) AS 良品数, " +
                "       SUM(CASE WHEN result = 0 THEN 1 ELSE 0 END) AS 不良数, " +
                "       ROUND(SUM(CASE WHEN result = 1 THEN 1.0 ELSE 0 END) * 100.0 / COUNT(1), 2) AS 良率 " +
                "FROM tb_weld_record " +
                "WHERE create_time >= @startTime AND create_time <= @endTime " +
                "GROUP BY substr(create_time, 1, 10) " +
                "ORDER BY 统计日期 DESC";

            try
            {
                DataTable table = FreeSQLHelper.QueryTable(sql, new
                {
                    startTime = start.ToString("yyyy-MM-dd 00:00:00"),
                    endTime = end.ToString("yyyy-MM-dd 23:59:59")
                });

                dgvStatistics.DataSource = table;
                lblSummary.Text = BuildSummary(table, start, end);

                LogHelper.Info(string.Format("产能统计：{0:yyyy-MM-dd} ~ {1:yyyy-MM-dd}，{2} 天有数据",
                    start, end, table == null ? 0 : table.Rows.Count), PageLogCategory);
            }
            catch (Exception ex)
            {
                dgvStatistics.DataSource = null;
                lblSummary.Text = "查询失败：" + ex.Message;
                LogHelper.Error(ex, "产能统计查询失败", PageLogCategory);
            }
        }

        /// <summary>把 DataTable 里各行汇总成一句话，显示在筛选条右侧</summary>
        private static string BuildSummary(DataTable table, DateTime start, DateTime end)
        {
            if (table == null || table.Rows.Count == 0)
                return string.Format("{0:MM-dd} ~ {1:MM-dd}：没有焊接记录", start, end);

            long total = 0;
            long good = 0;
            long bad = 0;

            foreach (DataRow row in table.Rows)
            {
                total += ToLong(row["总数"]);
                good += ToLong(row["良品数"]);
                bad += ToLong(row["不良数"]);
            }

            double rate = total == 0 ? 0 : good * 100.0 / total;

            return string.Format("合计 {0} 件，良品 {1}，不良 {2}，良率 {3:F2}%",
                total, good, bad, rate);
        }

        /// <summary>DataTable 里的 SUM 结果可能是 long / int / decimal，统一转成 long</summary>
        private static long ToLong(object value)
        {
            if (value == null || value == DBNull.Value) return 0;

            try
            {
                return Convert.ToInt64(value);
            }
            catch
            {
                return 0;
            }
        }
    }
}