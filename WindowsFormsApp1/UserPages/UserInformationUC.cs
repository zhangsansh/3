using System;
using System.Data;
using System.Windows.Forms;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.UserPages
{
    /// <summary>
    /// 用户信息（用户页的“用户信息”按钮）：
    /// 按账号 / 姓名模糊查询 tb_user，展示工号、角色、状态、登录次数与最近登录时间。
    ///
    /// 代码分成两个文件：
    ///   - UserInformationUC.Designer.cs：设计代码，标题栏 + 查询条 + DataGridView；
    ///   - 本文件：逻辑代码，查询条件拼装、SQL 查询、结果绑定。
    /// </summary>
    public partial class UserInformationUC : SubPageBase
    {
        private const string PageLogCategory = "Page";

        public UserInformationUC()
        {
            InitializeComponent();


            btnQuery.Click += OnQueryClick;
            btnRefresh.Click += OnRefreshClick;
            chkOnlyEnabled.CheckedChanged += OnFilterChanged;

            // 回车即查询，省得每次都点按钮
            txtKeyword.KeyDown += OnKeywordKeyDown;
        }

        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            dgvUsers.ReadOnly = true;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>每次进入本页刷新一次（用户可能在别处新建了账号）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();
            QueryUsers();
        }

        private void OnQueryClick(object sender, EventArgs e)
        {
            QueryUsers();
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (Visible) QueryUsers();
        }

        private void OnKeywordKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;   // 吃掉回车，避免“叮”的一声
            QueryUsers();
        }

        /// <summary>刷新：清空关键字和筛选，回到全量列表</summary>
        private void OnRefreshClick(object sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            chkOnlyEnabled.Checked = false;
            QueryUsers();
        }

        /// <summary>
        /// 查询用户列表。关键字为空时查全部；勾了“仅显示启用”再加 status = 1。
        /// 参数全部走 @keyword / @onlyEnabled 绑定，不拼字符串，避免 SQL 注入。
        /// </summary>
        private void QueryUsers()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                dgvUsers.DataSource = null;
                lblSummary.Text = "数据库未就绪，无法查询用户";
                return;
            }

            const string sql =
                "SELECT user_name AS 账号, " +
                "       real_name AS 姓名, " +
                "       emp_no AS 工号, " +
                "       role_id AS 角色ID, " +
                "       phone AS 电话, " +
                "       CASE WHEN status = 1 THEN '启用' ELSE '停用' END AS 状态, " +
                "       login_count AS 登录次数, " +
                "       last_login_time AS 最近登录 " +
                "FROM tb_user " +
                "WHERE (@keyword = '' OR user_name LIKE '%' || @keyword || '%' OR real_name LIKE '%' || @keyword || '%') " +
                "  AND (@onlyEnabled = 0 OR status = 1) " +
                "ORDER BY user_name";

            try
            {
                DataTable table = FreeSQLHelper.QueryTable(sql, new
                {
                    keyword = (txtKeyword.Text ?? string.Empty).Trim(),
                    onlyEnabled = chkOnlyEnabled.Checked ? 1 : 0
                });

                dgvUsers.DataSource = table;

                int count = table == null ? 0 : table.Rows.Count;
                lblSummary.Text = count == 0
                    ? "没有符合条件的用户"
                    : string.Format("共 {0} 个用户", count);

                LogHelper.Info("用户信息查询：" + lblSummary.Text, PageLogCategory);
            }
            catch (Exception ex)
            {
                dgvUsers.DataSource = null;
                lblSummary.Text = "查询失败：" + ex.Message;
                LogHelper.Error(ex, "用户信息查询失败", PageLogCategory);
            }
        }
    }
}