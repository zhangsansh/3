using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.UserPages
{
    /// <summary>
    /// 用户信息（用户页的「用户信息」按钮）：
    /// 按账号 / 姓名模糊查询 tb_user，展示工号、角色、状态、登录次数与最近登录时间；
    /// 支持用户注册、登录 / 退出、编辑资料、重置密码、启用停用、删除，右侧以简历卡片展示完整档案。
    ///
    /// 代码分成两个文件：
    ///   - UserInformationUC.Designer.cs：页面骨架（标题栏、工具栏、左表+日志、右侧卡片容器、状态栏）；
    ///   - 本文件：建表与初始数据、查询、各业务动作、简历卡片渲染、登录会话与登录弹窗。
    ///
    /// 数据落库（全部走 Entity 实体 + FreeSQLHelper，缺表自动补建）：
    ///   - tb_user        账号（密码只存 SHA256 十六进制密文，不存明文）；
    ///   - tb_role        角色与权限等级（空库时自动补 4 个默认角色）；
    ///   - tb_login_log   登录 / 登出 / 登录失败记录；
    ///   - tb_operate_log 用户管理留痕，本页左下角的操作日志就查这个表。
    ///
    /// 登录会话：本版本没有独立的登录模块，登录状态保存在本类的静态属性 <see cref="CurrentUser"/> 上，
    /// 跨页面切换、页面实例复用都不会丢；登录成功后会把自己加进主窗体顶部 toolStrip1 右侧
    /// （“用户：姓名（角色）” + “退出登录”），不改动 MainForm 的代码。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，所以“建表、建日志下拉、卡片占位”放 OnPageLoaded()，
    /// 每次进来要刷新的放 OnPageShown()。
    /// </summary>
    public partial class UserInformationUC : SubPageBase
    {
        #region 常量

        /// <summary>日志分类（Logs\User\yyyy-MM-dd.log）</summary>
        private const string LogCategory = "User";

        /// <summary>操作日志业务模块名（写 tb_operate_log.module，也是本页日志的筛选条件）</summary>
        private const string ModuleName = "用户管理";

        /// <summary>时间格式，与各表字符串时间列保持一致</summary>
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>动作名，写库与筛选下拉共用，避免两处字串对不上</summary>
        private const string ActionRegister = "注册";
        private const string ActionEdit = "修改";
        private const string ActionResetPwd = "重置密码";
        private const string ActionToggle = "启停";
        private const string ActionDelete = "删除";
        private const string ActionLogin = "登录";
        private const string ActionLogout = "登出";

        /// <summary>主色：卡片色带、主按钮、头像底色都用它</summary>
        private static readonly Color AccentColor = Color.FromArgb(51, 112, 255);

        /// <summary>正文/次要文字颜色，与其它页面一致</summary>
        private static readonly Color TextColor = Color.FromArgb(48, 49, 51);
        private static readonly Color SubTextColor = Color.FromArgb(144, 147, 153);
        private static readonly Color OkColor = Color.FromArgb(22, 128, 61);
        private static readonly Color ErrorColor = Color.FromArgb(192, 0, 0);

        /// <summary>默认账号密码（仅空库首次初始化时使用）</summary>
        private const string DefaultAdminAccount = "admin";
        private const string DefaultAdminPassword = "123456";

        #endregion

        #region 字段

        /// <summary>当前登录用户（静态：页面实例被缓存复用时登录状态不丢）</summary>
        public static User CurrentUser { get; private set; }

        /// <summary>绑定数据过程中抑制“选中行变化 → 重建卡片”的重入</summary>
        private bool _binding;

        /// <summary>主窗体 toolStrip1 上的“当前用户”展示项（运行时挂上去，MainForm 不用改）</summary>
        private ToolStripLabel _hostUserLabel;
        private ToolStripButton _hostLogoutButton;
        private ToolStripSeparator _hostUserSeparator;

        /// <summary>角色缓存：角色主键 → 显示文字（n 级）</summary>
        private readonly Dictionary<int, string> _roleTextCache = new Dictionary<int, string>();

        /// <summary>角色缓存：角色主键 → 角色名（toolStrip、徽标这类窄地方用短名）</summary>
        private readonly Dictionary<int, string> _roleNameCache = new Dictionary<int, string>();

        /// <summary>角色缓存：角色主键 → 权限等级（tb_role.role_level，登录后灌给 PermissionManager）</summary>
        private readonly Dictionary<int, int> _roleLevelCache = new Dictionary<int, int>();

        #endregion

        #region 构造与生命周期

        public UserInformationUC()
        {
            InitializeComponent();

            // 工具栏
            btnRefresh.Click += OnRefreshClick;
            btnRegister.Click += OnRegisterClick;
            btnLogin.Click += OnLoginClick;
            btnLogout.Click += OnLogoutClick;
            btnEdit.Click += OnEditClick;
            btnResetPassword.Click += OnResetPasswordClick;
            btnToggle.Click += OnToggleClick;
            btnDelete.Click += OnDeleteClick;

            // 查询条
            txtKeyword.KeyDown += OnKeywordKeyDown;
            chkOnlyEnabled.CheckedChanged += OnFilterChanged;

            // 列表：选中即刷新右侧简历卡片
            gridUsers.SelectionChanged += OnUserSelectionChanged;
            gridUsers.DataError += OnGridDataError;
            gridLogs.DataError += OnGridDataError;

            // 日志筛选
            cboLogType.SelectedIndexChanged += OnLogFilterChanged;
            btnLogRefresh.Click += OnLogRefreshClick;

            // 权限：程序启动时是“未登录 = 普通员工”，管理类按钮先按默认权限摆好，
            // 之后登录 / 退出由 SyncPermission 重刷
            ApplyPermissionToUi();
        }

        /// <summary>首次显示：建列、建日志下拉、挂 toolStrip 展示项（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            cboLogType.Items.Clear();
            cboLogType.Items.Add("全部");
            cboLogType.Items.Add(ActionRegister);
            cboLogType.Items.Add(ActionEdit);
            cboLogType.Items.Add(ActionResetPwd);
            cboLogType.Items.Add(ActionToggle);
            cboLogType.Items.Add(ActionDelete);
            cboLogType.Items.Add(ActionLogin);
            cboLogType.Items.Add(ActionLogout);
            cboLogType.SelectedIndex = 0;

            BuildPlaceholderCard("正在读取用户数据…");
        }

        /// <summary>每次显示：补表与初始数据、刷新列表 / 日志 / 会话提示 / toolStrip</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            EnsureDatabase();
            EnsureRolesAndAdmin();

            QueryUsers();
            QueryLogs();

            // 登录状态可能是在别的页面/上一次会话里建立的，按主键重新读一次，避免拿到过期实体
            if (CurrentUser != null)
            {
                try
                {
                    User fresh = FreeSQLHelper.GetById<User>(CurrentUser.Id);
                    CurrentUser = fresh;
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("用户信息：刷新当前登录用户失败：" + ex.Message, LogCategory);
                }
            }

            SyncHostUserLabel();
            UpdateSessionLabel();

            // 权限：页面被缓存复用时，登录态可能是上一次留下的，这里重新对齐一次
            SyncPermission();
        }

        #endregion

        #region 建表与初始数据

        /// <summary>
        /// 表结构自检：tb_user / tb_role / tb_login_log / tb_operate_log 缺哪张补哪张，
        /// 已存在的表一律不动（结构以实体特性为准，由 FreeSql CodeFirst 生成）。
        /// </summary>
        private bool EnsureDatabase()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                SetDbState("数据库：未连接", false);
                return false;
            }

            try
            {
                int created = FreeSQLHelper.EnsureTables(
                    typeof(User), typeof(Role), typeof(LoginLog), typeof(OperateLog));

                if (created > 0)
                    LogHelper.Info("用户信息：补建 " + created + " 张缺失的表", LogCategory);

                // 账号唯一：有历史重复数据时索引建不上，不致命（注册时还会再查一次）
                try
                {
                    FreeSQLHelper.ExecuteSql("CREATE UNIQUE INDEX IF NOT EXISTS ux_user_name ON tb_user(user_name)");
                }
                catch (Exception ex)
                {
                    LogHelper.Warn("用户信息：账号唯一索引未建立（" + ex.Message + "）", LogCategory);
                }

                SetDbState("数据库：就绪", true);
                return true;
            }
            catch (Exception ex)
            {
                SetDbState("数据库：异常", false);
                LogHelper.Error(ex, "用户信息：表结构自检失败", LogCategory);
                SetStatus("数据表准备失败：" + ex.Message, false);
                return false;
            }
        }

        /// <summary>角色为空时补 4 个默认角色；账号为空时补一个 admin，保证新库能立刻登录</summary>
        private void EnsureRolesAndAdmin()
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                if (FreeSQLHelper.Count<Role>() == 0)
                {
                    string now = DateTime.Now.ToString(TimeFormat);
                    List<Role> roles = new List<Role>
                    {
                        new Role { RoleCode = "OPERATOR", RoleName = "操作员", RoleLevel = 1, Description = "启停设备、查看数据", CreateTime = now },
                        new Role { RoleCode = "ENGINEER", RoleName = "工艺工程师", RoleLevel = 2, Description = "配方编辑与下发", CreateTime = now },
                        new Role { RoleCode = "EADMIN", RoleName = "设备管理员", RoleLevel = 3, Description = "设备台账、通讯、点位", CreateTime = now },
                        new Role { RoleCode = "SYSADMIN", RoleName = "超级管理员", RoleLevel = 4, Description = "全部权限", CreateTime = now }
                    };

                    FreeSQLHelper.InsertBatch(roles);
                    LogHelper.Info("用户信息：初始化 " + roles.Count + " 个默认角色", LogCategory);
                }

                if (FreeSQLHelper.Count<User>() == 0)
                {
                    string now = DateTime.Now.ToString(TimeFormat);
                    Role sysAdmin = FreeSQLHelper.First<Role>(r => r.RoleCode == "SYSADMIN");

                    User admin = new User
                    {
                        UserName = DefaultAdminAccount,
                        Password = HashPassword(DefaultAdminPassword),
                        RealName = "系统管理员",
                        EmpNo = "A0001",
                        RoleId = sysAdmin == null ? 0 : sysAdmin.Id,
                        Phone = string.Empty,
                        Status = true,
                        LoginCount = 0,
                        LastLoginTime = string.Empty,
                        Remark = "初始账号，请登录后及时修改密码",
                        CreateTime = now
                    };

                    FreeSQLHelper.Insert(admin);
                    LogHelper.Info("用户信息：初始化默认管理员 admin（初始密码 " + DefaultAdminPassword + "）", LogCategory);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "用户信息：初始化角色 / 管理员失败", LogCategory);
                SetStatus("初始化角色 / 管理员失败：" + ex.Message, false);
            }
        }

        /// <summary>加载日志动作下拉（角色缓存也在这里刷新）</summary>
        private void LoadRoleCache()
        {
            try
            {
                _roleTextCache.Clear();
                _roleNameCache.Clear();
                _roleLevelCache.Clear();
                foreach (Role role in FreeSQLHelper.GetList<Role>(null, r => r.RoleLevel, true))
                {
                    _roleTextCache[role.Id] = string.Format("{0}（{1} 级）", role.RoleName, role.RoleLevel);
                    _roleNameCache[role.Id] = role.RoleName;
                    _roleLevelCache[role.Id] = role.RoleLevel;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Warn("用户信息：读取角色失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>角色主键 → “角色名（n 级）”，查不到时给出明确文字而不是空白</summary>
        private string GetRoleText(int roleId)
        {
            if (roleId <= 0) return "未分配角色";

            string text;
            if (_roleTextCache.TryGetValue(roleId, out text)) return text;

            try
            {
                Role role = FreeSQLHelper.GetById<Role>(roleId);
                if (role == null) return "角色已删除";

                text = string.Format("{0}（{1} 级）", role.RoleName, role.RoleLevel);
                _roleTextCache[roleId] = text;
                _roleNameCache[roleId] = role.RoleName;
                _roleLevelCache[roleId] = role.RoleLevel;
                return text;
            }
            catch
            {
                return "未知角色";
            }
        }

        /// <summary>角色名短名（不带等级），toolStrip 与卡片徽标用</summary>
        private string GetRoleShortName(int roleId)
        {
            if (roleId <= 0) return "未分配角色";

            string name;
            if (_roleNameCache.TryGetValue(roleId, out name)) return name;

            // 缓存里没有：读一次并顺手补齐两个缓存
            GetRoleText(roleId);
            return _roleNameCache.TryGetValue(roleId, out name) ? name : "未知角色";
        }

        /// <summary>
        /// 角色主键 → 权限等级（tb_role.role_level：1 操作员 / 2 工艺工程师 / 3 设备管理员 / 4 超级管理员）。
        /// 这是“权限分配”的落地口径：账号挂哪个角色，登录后就拿到那个等级的权限。
        /// </summary>
        private RoleGrade GetRoleLevel(int roleId)
        {
            if (roleId <= 0) return PermissionManager.DefaultLevel;

            int level;
            if (_roleLevelCache.TryGetValue(roleId, out level)) return NormalizeLevel(level);

            GetRoleText(roleId);   // 顺带把角色名 / 等级补齐到缓存
            return _roleLevelCache.TryGetValue(roleId, out level)
                ? NormalizeLevel(level)
                : PermissionManager.DefaultLevel;
        }

        /// <summary>等级收敛到 1~4，脏数据（0 / 9）一律当默认普通员工，绝不放宽</summary>
        private static RoleGrade NormalizeLevel(int level)
        {
            if (level < (int)RoleGrade.Operator) return RoleGrade.Operator;
            if (level > (int)RoleGrade.SysAdmin) return RoleGrade.SysAdmin;
            return (RoleGrade)level;
        }

        #region 权限同步（登录 / 退出 / 换账号 都要过这里）

        /*
         * 权限的“分配”在注册 / 编辑资料弹窗里完成（选角色 = 定等级），本段只做两件事：
         *   1) 把当前会话的等级灌进 PermissionManager（全项目唯一的权限判定中心）；
         *   2) 按权限刷新本页按钮：查询 / 登录 / 退出人人可用，增删改需要超级管理员。
         * 未登录时 PermissionManager.Reset() → 回落“普通员工（操作员）”，这也是程序启动时的默认值。
         */

        /// <summary>本页按钮的悬停提示（权限说明用，懒创建）</summary>
        private ToolTip _permTip;

        /// <summary>把当前登录账号的权限同步到全局，并按权限刷新本页按钮</summary>
        private void SyncPermission()
        {
            User user = CurrentUser;

            if (user == null)
                PermissionManager.Reset();                       // 未登录 → 默认普通员工
            else
                PermissionManager.ApplyUser(user, GetRoleLevel(user.RoleId), GetRoleShortName(user.RoleId));

            ApplyPermissionToUi();
        }

        /// <summary>
        /// 本页按钮按权限启停：
        ///   查询 / 刷新 / 登录 / 退出 / 改自己的资料 —— 人人可用；
        ///   注册 / 编辑他人 / 重置密码 / 启用停用 / 删除 —— 需要“用户管理”权限（超级管理员）。
        /// 这里用 Enabled 而不是点击后弹框，是因为这些按钮是“管理动作”，
        /// 置灰 + 悬停说明更符合现场习惯（不会误点出确认框）。
        /// </summary>
        private void ApplyPermissionToUi()
        {
            bool canManage = PermissionManager.Can(PermissionKey.UserManage);

            Button[] buttons = { btnRegister, btnEdit, btnResetPassword, btnToggle, btnDelete };
            foreach (Button button in buttons)
            {
                if (button == null) continue;
                button.Enabled = canManage;
            }

            if (btnRegister == null) return;

            if (_permTip == null) _permTip = new ToolTip();

            _permTip.SetToolTip(btnRegister, canManage
                ? "注册新账号，并给账号分配角色（角色等级即权限等级）"
                : "需要【用户管理】权限（超级管理员）。当前：" + PermissionManager.Describe());

            _permTip.SetToolTip(btnEdit, canManage
                ? "修改账号资料，也可以改角色（改角色 = 调整该账号的权限等级）"
                : "需要【用户管理】权限（超级管理员）。当前：" + PermissionManager.Describe());

            _permTip.SetToolTip(btnResetPassword, canManage ? "重置该账号的登录密码" : "需要【用户管理】权限（超级管理员）");
            _permTip.SetToolTip(btnToggle, canManage ? "启用 / 停用账号，停用后无法登录" : "需要【用户管理】权限（超级管理员）");
            _permTip.SetToolTip(btnDelete, canManage ? "删除账号（二次确认，历史记录保留）" : "需要【用户管理】权限（超级管理员）");
        }

        #endregion

        #endregion

        #region 用户查询

        private void OnRefreshClick(object sender, EventArgs e)
        {
            LoadRoleCache();

            EnsureDatabase();
            EnsureRolesAndAdmin();

            QueryUsers();
            QueryLogs();
            SyncHostUserLabel();
            UpdateSessionLabel();
            SetStatus("已刷新。", true);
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

        /// <summary>
        /// 查询用户：tb_user 左连 tb_role 取角色名。
        /// 关键字与“仅显示启用”全部走参数绑定，不拼字符串；status 用 &lt;&gt; 0 判断，
        /// 兼容历史库里的非 0/1 取值（FreeSql 的 bool 落库就是 0/1，历史脏数据也不至于显示成“停用”）。
        /// </summary>
        private void QueryUsers()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                gridUsers.DataSource = null;
                lblSummary.Text = "数据库未就绪";
                return;
            }

            const string sql =
                "SELECT u.id AS ID, " +
                "       u.user_name AS 账号, " +
                "       IFNULL(NULLIF(u.real_name, ''), u.user_name) AS 姓名, " +
                "       IFNULL(u.emp_no, '') AS 工号, " +
                "       CASE WHEN IFNULL(r.role_name, '') = '' THEN '未分配' " +
                "            ELSE r.role_name || ' ' || r.role_level || '级' END AS 角色, " +
                "       CASE WHEN IFNULL(u.status, 0) <> 0 THEN '启用' ELSE '停用' END AS 状态, " +
                "       IFNULL(u.login_count, 0) AS 登录次数, " +
                "       IFNULL(u.last_login_time, '') AS 最近登录 " +
                "FROM tb_user u " +
                "LEFT JOIN tb_role r ON r.id = u.role_id " +
                "WHERE (@keyword = '' OR u.user_name LIKE '%' || @keyword || '%' " +
                "       OR IFNULL(u.real_name, '') LIKE '%' || @keyword || '%' " +
                "       OR IFNULL(u.emp_no, '') LIKE '%' || @keyword || '%') " +
                "  AND (@onlyEnabled = 0 OR IFNULL(u.status, 0) <> 0) " +
                "ORDER BY u.user_name";

            int keepId = SelectedUserId();

            try
            {
                DataTable table = FreeSQLHelper.QueryTable(sql, new
                {
                    keyword = (txtKeyword.Text ?? string.Empty).Trim(),
                    onlyEnabled = chkOnlyEnabled.Checked ? 1 : 0
                });

                _binding = true;
                try
                {
                    gridUsers.DataSource = table;
                    ApplyUserColumns();
                }
                finally
                {
                    _binding = false;
                }

                int count = table == null ? 0 : table.Rows.Count;
                lblSummary.Text = count == 0
                    ? "没有符合条件的用户"
                    : string.Format("共 {0} 个用户", count);

                if (keepId > 0) SelectUser(keepId);
                else if (count > 0) gridUsers.Rows[0].Selected = true;

                RefreshCardFromSelection();
            }
            catch (Exception ex)
            {
                gridUsers.DataSource = null;
                lblSummary.Text = "查询失败：" + ex.Message;
                BuildPlaceholderCard("用户数据读取失败：" + ex.Message);
                LogHelper.Error(ex, "用户信息：查询用户失败", LogCategory);
            }
        }

        /// <summary>列表列宽：主键列隐藏，其余按权重铺满</summary>
        private void ApplyUserColumns()
        {
            HideColumns(gridUsers, "ID");

            ApplyFillWeights(gridUsers, new[]
            {
                new ColumnWeight("账号", 13), new ColumnWeight("姓名", 12), new ColumnWeight("工号", 10),
                new ColumnWeight("角色", 14), new ColumnWeight("状态", 7), new ColumnWeight("登录次数", 9),
                new ColumnWeight("最近登录", 17)
            });
        }

        #endregion

        #region 简历卡片

        /// <summary>选中行变化 → 重新读一次实体并重建卡片</summary>
        private void OnUserSelectionChanged(object sender, EventArgs e)
        {
            if (_binding) return;
            RefreshCardFromSelection();
        }

        private void RefreshCardFromSelection()
        {
            int userId = SelectedUserId();
            if (userId <= 0)
            {
                BuildPlaceholderCard("在左侧选择一位用户，这里会显示他的简历卡片。");
                return;
            }

            try
            {
                User user = FreeSQLHelper.GetById<User>(userId);
                BuildCard(user);
            }
            catch (Exception ex)
            {
                BuildPlaceholderCard("读取用户档案失败：" + ex.Message);
                LogHelper.Error(ex, "用户信息：读取用户档案失败", LogCategory);
            }
        }

        /// <summary>没有数据时的占位卡片（首次进入、查询失败都用它）</summary>
        private void BuildPlaceholderCard(string message)
        {
            if (panelCard == null || panelCard.IsDisposed) return;

            panelCard.SuspendLayout();
            try
            {
                panelCard.Controls.Clear();

                Label label = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = message,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = SubTextColor,
                    Font = new Font("微软雅黑", 10F, FontStyle.Regular)
                };

                panelCard.Controls.Add(label);
            }
            finally
            {
                panelCard.ResumeLayout();
            }
        }

        /// <summary>
        /// 画简历卡片：顶部色带（头像 + 姓名 + 角色徽标 + 状态）、
        /// 基本资料、权限与登录、档案时间、备注，一行一行往下排。
        /// 卡片内容全部运行时生成，宽度跟随容器，纵向超出时由 panelCard 滚动。
        /// </summary>
        private void BuildCard(User user)
        {
            if (panelCard == null || panelCard.IsDisposed) return;

            panelCard.SuspendLayout();
            try
            {
                panelCard.Controls.Clear();

                if (user == null)
                {
                    panelCard.ResumeLayout();
                    BuildPlaceholderCard("该用户已被删除，请刷新列表。");
                    return;
                }

                TableLayoutPanel body = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    ColumnCount = 1,
                    BackColor = Color.White,
                    Padding = new Padding(10, 10, 10, 10),
                    Margin = new Padding(0)
                };
                body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                List<Control> sections = new List<Control>
                {
                    CreateCardHeader(user),
                    CreateCardSection("基本资料", 116,
                        new CardRow("账号", user.UserName, true),
                        new CardRow("工号", Blank(user.EmpNo), false),
                        new CardRow("电话", Blank(user.Phone), false)),
                    CreateCardSection("权限与登录", 140,
                        new CardRow("角色", GetRoleText(user.RoleId), true),
                        new CardRow("账号状态", user.Status ? "启用" : "停用", false),
                        new CardRow("登录次数", user.LoginCount.ToString() + " 次", false),
                        new CardRow("最近登录", Blank(user.LastLoginTime), false)),
                    CreateCardSection("档案时间", 92,
                        new CardRow("创建时间", Blank(user.CreateTime), false),
                        new CardRow("更新时间", Blank(user.UpdateTime), false)),
                    CreateRemarkSection(Blank(user.Remark))
                };

                foreach (Control section in sections)
                {
                    body.RowCount = body.RowCount + 1;
                    body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    body.Controls.Add(section, 0, body.RowCount - 1);
                }

                panelCard.Controls.Add(body);
            }
            finally
            {
                panelCard.ResumeLayout();
            }
        }

        /// <summary>卡片头部：左侧色条 + 圆头像（姓名首字）+ 姓名 / 角色徽标 / 账号，右侧状态</summary>
        private Panel CreateCardHeader(User user)
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 104,
                BackColor = Color.FromArgb(245, 248, 255),
                Margin = new Padding(0, 0, 0, 6)
            };

            Panel accent = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = AccentColor };
            header.Controls.Add(accent);

            string displayName = string.IsNullOrWhiteSpace(user.RealName) ? user.UserName : user.RealName;
            string initial = string.IsNullOrEmpty(displayName) ? "?" : displayName.Substring(0, 1);

            Panel avatar = new Panel { Location = new Point(16, 20), Size = new Size(64, 64), BackColor = Color.Transparent };
            avatar.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush brush = new SolidBrush(AccentColor))
                {
                    e.Graphics.FillEllipse(brush, 0, 0, avatar.Width - 1, avatar.Height - 1);
                }

                using (Font font = new Font("微软雅黑", 22F, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                using (StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    e.Graphics.DrawString(initial, font, textBrush, new RectangleF(0, 0, avatar.Width, avatar.Height), format);
                }
            };
            header.Controls.Add(avatar);

            Label name = new Label
            {
                Text = displayName,
                Location = new Point(92, 16),
                AutoSize = true,
                Font = new Font("微软雅黑", 15F, FontStyle.Bold),
                ForeColor = TextColor
            };
            header.Controls.Add(name);

            Label role = new Label
            {
                Text = " " + GetRoleShortName(user.RoleId) + " ",
                Location = new Point(92, 48),
                AutoSize = true,
                Font = new Font("微软雅黑", 9F, FontStyle.Regular),
                BackColor = Color.FromArgb(232, 240, 255),
                ForeColor = AccentColor,
                Padding = new Padding(8, 2, 8, 2)
            };
            header.Controls.Add(role);

            Label account = new Label
            {
                Text = user.UserName + " · 工号 " + Blank(user.EmpNo),
                Location = new Point(92, 74),
                AutoSize = true,
                Font = new Font("微软雅黑", 9F, FontStyle.Regular),
                ForeColor = SubTextColor
            };
            header.Controls.Add(account);

            Label status = new Label
            {
                Text = user.Status ? "● 启用" : "● 停用",
                Width = 78,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                ForeColor = user.Status ? OkColor : ErrorColor
            };
            header.Controls.Add(status);

            return header;
        }

        /// <summary>卡片分区：标题 + 若干“标题：值”行，行高 24，值可自动省略</summary>
        private Panel CreateCardSection(string title, int height, params CardRow[] rows)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = height,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            panel.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(0, 6),
                AutoSize = true,
                Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                ForeColor = TextColor
            });

            panel.Controls.Add(new Panel
            {
                Height = 1,
                Width = 400,
                Location = new Point(0, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(236, 238, 241)
            });

            for (int i = 0; i < rows.Length; i++)
            {
                int y = 36 + i * 24;

                panel.Controls.Add(new Label
                {
                    Text = rows[i].Caption,
                    Location = new Point(0, y),
                    Size = new Size(72, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = SubTextColor,
                    AutoEllipsis = true
                });

                panel.Controls.Add(new Label
                {
                    Text = rows[i].Value,
                    Location = new Point(76, y),
                    Size = new Size(316, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = rows[i].Emphasis ? TextColor : Color.FromArgb(78, 82, 90),
                    Font = new Font("微软雅黑", 9F, rows[i].Emphasis ? FontStyle.Bold : FontStyle.Regular),
                    AutoEllipsis = true,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                });
            }

            return panel;
        }

        /// <summary>备注单独一块：高度固定、自动省略，长文本不会把卡片撑爆</summary>
        private Panel CreateRemarkSection(string remark)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 84,
                BackColor = Color.White,
                Margin = new Padding(0, 4, 0, 0)
            };

            panel.Controls.Add(new Label
            {
                Text = "备注",
                Location = new Point(0, 6),
                AutoSize = true,
                Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                ForeColor = TextColor
            });

            panel.Controls.Add(new Label
            {
                Text = remark,
                Location = new Point(0, 30),
                Size = new Size(392, 48),
                ForeColor = Color.FromArgb(78, 82, 90),
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });

            return panel;
        }

        /// <summary>卡片行数据</summary>
        private sealed class CardRow
        {
            public CardRow(string caption, string value, bool emphasis)
            {
                Caption = caption;
                Value = value;
                Emphasis = emphasis;
            }

            public string Caption { get; private set; }
            public string Value { get; private set; }
            public bool Emphasis { get; private set; }
        }

        #endregion

        #region 注册 / 编辑 / 重置密码 / 启停 / 删除

        /// <summary>用户注册：弹窗录入账号、密码、姓名、工号、角色等，写入 tb_user</summary>
        private void OnRegisterClick(object sender, EventArgs e)
        {
            if (!EnsureDatabase()) return;

            using (UserEditForm dialog = new UserEditForm(null))
            {
                if (dialog.ShowDialog(OwnerWindow) != DialogResult.OK) return;

                User user = dialog.ResultUser;
                string now = DateTime.Now.ToString(TimeFormat);

                try
                {
                    if (FreeSQLHelper.Exists<User>(u => u.UserName == user.UserName))
                    {
                        Warn("账号“" + user.UserName + "”已存在，请换一个。");
                        return;
                    }

                    user.Password = HashPassword(dialog.PlainPassword);
                    user.Status = true;
                    user.LoginCount = 0;
                    user.LastLoginTime = string.Empty;
                    user.CreateTime = now;

                    int id = (int)FreeSQLHelper.InsertAndGetId(user);

                    string detail = string.Format("注册用户 {0}（{1}），角色 {2}",
                        user.UserName, Blank(user.RealName), GetRoleText(user.RoleId));
                    WriteOperateLog(ActionRegister, detail, id, true);
                    LogHelper.Info("用户注册：" + detail, LogCategory);

                    SetStatus("注册成功：" + detail, true);
                    QueryUsers();
                    QueryLogs();
                    SelectUser(id);
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "用户注册失败", LogCategory);
                    WriteOperateLog(ActionRegister, "注册失败：" + ex.Message, 0, false);
                    Error("注册失败：" + ex.Message);
                }
            }
        }

        /// <summary>编辑资料：复用注册弹窗，密码留空表示不修改</summary>
        private void OnEditClick(object sender, EventArgs e)
        {
            if (!EnsureDatabase()) return;

            int userId = SelectedUserId();
            if (userId <= 0)
            {
                Warn("请先在左侧列表选中要编辑的用户。");
                return;
            }

            User existing;
            try
            {
                existing = FreeSQLHelper.GetById<User>(userId);
            }
            catch (Exception ex)
            {
                Error("读取用户失败：" + ex.Message);
                return;
            }

            if (existing == null)
            {
                Warn("该用户已被删除，请刷新列表。");
                return;
            }

            using (UserEditForm dialog = new UserEditForm(existing))
            {
                if (dialog.ShowDialog(OwnerWindow) != DialogResult.OK) return;

                User edited = dialog.ResultUser;
                try
                {
                    if (FreeSQLHelper.Exists<User>(u => u.UserName == edited.UserName && u.Id != existing.Id))
                    {
                        Warn("账号“" + edited.UserName + "”已被占用，请换一个。");
                        return;
                    }

                    // 只改资料字段，登录次数 / 最近登录由登录流程维护，不在这里覆盖
                    FreeSQLHelper.Update<User>(
                        u => u.Id == existing.Id,
                        u => new User
                        {
                            UserName = edited.UserName,
                            RealName = edited.RealName,
                            EmpNo = edited.EmpNo,
                            RoleId = edited.RoleId,
                            Phone = edited.Phone,
                            Remark = edited.Remark,
                            Status = edited.Status,
                            UpdateTime = DateTime.Now.ToString(TimeFormat)
                        });

                    string detail = string.Format("修改用户 {0}（{1}）的资料，角色 {2}",
                        edited.UserName, Blank(edited.RealName), GetRoleText(edited.RoleId));
                    WriteOperateLog(ActionEdit, detail, existing.Id, true);
                    LogHelper.Info("用户资料修改：" + detail, LogCategory);

                    SetStatus("资料已保存：" + detail, true);
                    QueryUsers();
                    QueryLogs();
                    SelectUser(existing.Id);

                    // 改的正是当前登录账号：角色可能被调整，权限要立即跟着变（改角色 = 改权限）
                    if (CurrentUser != null && CurrentUser.Id == existing.Id)
                    {
                        CurrentUser = FreeSQLHelper.GetById<User>(existing.Id);
                        SyncPermission();
                        SyncHostUserLabel();
                        UpdateSessionLabel();
                        SetStatus("当前账号权限已刷新：" + PermissionManager.Describe(), true);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex, "用户资料修改失败", LogCategory);
                    WriteOperateLog(ActionEdit, "修改失败：" + ex.Message, existing.Id, false);
                    Error("保存失败：" + ex.Message);
                }
            }
        }

        /// <summary>重置密码：新密码同样是 SHA256 密文落库，改完提示操作人</summary>
        private void OnResetPasswordClick(object sender, EventArgs e)
        {
            if (!EnsureDatabase()) return;

            int userId = SelectedUserId();
            if (userId <= 0)
            {
                Warn("请先在左侧列表选中要重置密码的用户。");
                return;
            }

            try
            {
                User user = FreeSQLHelper.GetById<User>(userId);
                if (user == null)
                {
                    Warn("该用户已被删除，请刷新列表。");
                    return;
                }

                using (PasswordResetForm dialog = new PasswordResetForm(user.UserName))
                {
                    if (dialog.ShowDialog(OwnerWindow) != DialogResult.OK) return;

                    FreeSQLHelper.UpdateField<User, string>(
                        u => u.Id == userId, u => u.Password, HashPassword(dialog.NewPassword));
                    FreeSQLHelper.UpdateField<User, string>(
                        u => u.Id == userId, u => u.UpdateTime, DateTime.Now.ToString(TimeFormat));

                    string detail = string.Format("重置 {0} 的登录密码", user.UserName);
                    WriteOperateLog(ActionResetPwd, detail, userId, true);
                    LogHelper.Info("用户密码重置：" + detail, LogCategory);

                    SetStatus("密码已重置：" + user.UserName, true);
                    QueryLogs();
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "重置密码失败", LogCategory);
                Error("重置密码失败：" + ex.Message);
            }
        }

        /// <summary>启用 / 停用：停用后登录被拒绝，历史记录保留</summary>
        private void OnToggleClick(object sender, EventArgs e)
        {
            if (!EnsureDatabase()) return;

            int userId = SelectedUserId();
            if (userId <= 0)
            {
                Warn("请先在左侧列表选中用户。");
                return;
            }

            try
            {
                User user = FreeSQLHelper.GetById<User>(userId);
                if (user == null)
                {
                    Warn("该用户已被删除，请刷新列表。");
                    return;
                }

                bool newStatus = !user.Status;
                FreeSQLHelper.UpdateField<User, bool>(u => u.Id == userId, u => u.Status, newStatus);
                FreeSQLHelper.UpdateField<User, string>(
                    u => u.Id == userId, u => u.UpdateTime, DateTime.Now.ToString(TimeFormat));

                string detail = string.Format("{0} 用户 {1}（{2}）", newStatus ? "启用" : "停用", user.UserName, Blank(user.RealName));
                WriteOperateLog(ActionToggle, detail, userId, true);
                LogHelper.Info("用户启停：" + detail, LogCategory);

                SetStatus(detail, true);
                QueryUsers();
                QueryLogs();
                SelectUser(userId);

                // 停用的正是当前登录账号：直接踢下线，避免“停用了还能用”
                if (!newStatus && CurrentUser != null && CurrentUser.Id == userId)
                {
                    DoLogout(true);
                    Warn("当前登录账号已被停用，已自动退出登录。");
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "用户启停失败", LogCategory);
                Error("启停失败：" + ex.Message);
            }
        }

        /// <summary>删除用户：二次确认，禁止删除当前登录账号</summary>
        private void OnDeleteClick(object sender, EventArgs e)
        {
            if (!EnsureDatabase()) return;

            int userId = SelectedUserId();
            if (userId <= 0)
            {
                Warn("请先在左侧列表选中要删除的用户。");
                return;
            }

            if (CurrentUser != null && CurrentUser.Id == userId)
            {
                Warn("不能删除当前正在登录的账号，请先退出登录或换一个账号。");
                return;
            }

            try
            {
                User user = FreeSQLHelper.GetById<User>(userId);
                if (user == null)
                {
                    Warn("该用户已被删除，请刷新列表。");
                    return;
                }

                if (MessageBox.Show(OwnerWindow,
                        string.Format("确定删除用户【{0} - {1}】吗？\r\n删除后该账号不能再登录，历史日志与焊接记录保留。",
                            user.UserName, Blank(user.RealName)),
                        "删除用户", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    return;
                }

                FreeSQLHelper.Delete<User>(u => u.Id == userId);

                string detail = string.Format("删除用户 {0}（{1}）", user.UserName, Blank(user.RealName));
                WriteOperateLog(ActionDelete, detail, userId, true);
                LogHelper.Info("用户删除：" + detail, LogCategory);

                SetStatus("已删除：" + detail, true);
                QueryUsers();
                QueryLogs();
                BuildPlaceholderCard("该用户已删除。");
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "删除用户失败", LogCategory);
                Error("删除失败：" + ex.Message);
            }
        }

        #endregion

        #region 登录 / 退出登录

        /// <summary>登录：弹窗校验账号密码，成功后累加登录次数、写登录日志并显示到 toolStrip1</summary>
        private void OnLoginClick(object sender, EventArgs e)
        {
            if (!EnsureDatabase()) return;

            if (CurrentUser != null)
            {
                if (MessageBox.Show(OwnerWindow,
                        "当前已登录：" + CurrentUser.UserName + "，是否退出并重新登录？",
                        "用户登录", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                {
                    return;
                }

                DoLogout(false);
            }

            using (UserLoginForm dialog = new UserLoginForm())
            {
                if (dialog.ShowDialog(OwnerWindow) != DialogResult.OK || dialog.ResultUser == null) return;

                CompleteLogin(dialog.ResultUser);
            }
        }

        /// <summary>登录成功后的收尾：计数、日志、会话、界面全部同步</summary>
        private void CompleteLogin(User user)
        {
            string now = DateTime.Now.ToString(TimeFormat);

            // 先把会话建立起来：下面写操作日志时，“操作人”才是刚登录的这个账号
            user.LoginCount = user.LoginCount + 1;
            user.LastLoginTime = now;
            CurrentUser = user;

            try
            {
                FreeSQLHelper.UpdateField<User, int>(u => u.Id == user.Id, u => u.LoginCount, user.LoginCount);
                FreeSQLHelper.UpdateField<User, string>(u => u.Id == user.Id, u => u.LastLoginTime, now);

                FreeSQLHelper.Insert(new LoginLog
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    LoginTime = now,
                    LogoutTime = string.Empty,
                    IpAddress = Truncate(GetLocalAddress(), 50),
                    MachineName = Truncate(Environment.MachineName, 50),
                    Result = true,
                    Message = "登录成功",
                    CreateTime = now
                });

                WriteOperateLog(ActionLogin, user.UserName + " 登录成功", user.Id, true);
                LogHelper.Info("用户登录：" + user.UserName + "（" + GetRoleShortName(user.RoleId) + "，机器 " + Environment.MachineName + "）", LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "用户登录：写登录记录失败", LogCategory);
            }

            SetStatus("登录成功，欢迎 " + DisplayName(user) + "（" + GetRoleShortName(user.RoleId) + "）", true);

            // 权限分配：按该账号的角色等级放开功能，主窗体与各页面随之刷新
            SyncPermission();

            SyncHostUserLabel();
            UpdateSessionLabel();
            QueryUsers();
            QueryLogs();
            SelectUser(user.Id);
        }

        private void OnLogoutClick(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                Warn("当前没有登录的账号。");
                return;
            }

            DoLogout(false);
        }

        /// <summary>
        /// 退出登录：关闭最近一条未登出的登录日志（写 logout_time），记操作日志并清空会话。
        /// silent = true 用于“账号被停用后强制下线”，不再弹提示。
        /// </summary>
        private void DoLogout(bool silent)
        {
            User user = CurrentUser;
            if (user == null) return;

            string now = DateTime.Now.ToString(TimeFormat);

            try
            {
                FreeSQLHelper.ExecuteSql(
                    "UPDATE tb_login_log SET logout_time = @now " +
                    "WHERE id = (SELECT MAX(id) FROM tb_login_log WHERE user_id = @uid AND IFNULL(logout_time, '') = '')",
                    new { now = now, uid = user.Id });

                WriteOperateLog(ActionLogout, user.UserName + " 退出登录", user.Id, true);
                LogHelper.Info("用户登出：" + user.UserName, LogCategory);
            }
            catch (Exception ex)
            {
                LogHelper.Warn("用户退出登录：写登出记录失败：" + ex.Message, LogCategory);
            }

            CurrentUser = null;

            // 权限回收：退出登录即回落“普通员工（操作员）”默认权限
            SyncPermission();

            SyncHostUserLabel();
            UpdateSessionLabel();

            if (silent) return;

            QueryLogs();
            SetStatus("已退出登录。", true);
        }

        /// <summary>
        /// 把“当前用户”挂到主窗体顶部 toolStrip1 的右侧：
        /// 页面通过 FindForm 找到宿主窗体，再从控件树里找名为 toolStrip1 的 ToolStrip，
        /// 运行时追加“用户：姓名（角色）”标签和“退出登录”按钮，MainForm 本身不用改。
        /// </summary>
        private void SyncHostUserLabel()
        {
            ToolStrip strip = FindHostToolStrip();
            if (strip == null)
            {
                // 页面还没挂到主窗体上（例如设计器里预览），等下次显示再挂
                return;
            }

            if (_hostUserLabel == null || _hostUserLabel.Owner != strip)
            {
                if (_hostUserLabel != null)
                {
                    try { strip.Items.Remove(_hostUserLabel); }
                    catch { /* 已被移除则忽略 */ }
                }

                _hostUserSeparator = new ToolStripSeparator { Alignment = ToolStripItemAlignment.Right };

                _hostUserLabel = new ToolStripLabel
                {
                    Alignment = ToolStripItemAlignment.Right,
                    Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                    ForeColor = AccentColor,
                    DisplayStyle = ToolStripItemDisplayStyle.Text
                };

                _hostLogoutButton = new ToolStripButton
                {
                    Alignment = ToolStripItemAlignment.Right,
                    Text = "退出登录",
                    DisplayStyle = ToolStripItemDisplayStyle.Text,
                    ForeColor = SubTextColor
                };
                _hostLogoutButton.Click += (sender, e) =>
                {
                    if (CurrentUser == null)
                    {
                        Warn("当前没有登录的账号。");
                        return;
                    }

                    DoLogout(false);
                };

                strip.Items.Add(_hostUserSeparator);
                strip.Items.Add(_hostUserLabel);
                strip.Items.Add(_hostLogoutButton);
            }

            if (CurrentUser == null)
            {
                _hostUserLabel.Text = "用户：未登录";
                _hostUserLabel.ForeColor = SubTextColor;
                _hostUserLabel.ToolTipText = "在「用户信息」页点击“用户登录”";
                _hostLogoutButton.Visible = false;
            }
            else
            {
                _hostUserLabel.Text = string.Format("用户：{0}（{1}）", DisplayName(CurrentUser), GetRoleShortName(CurrentUser.RoleId));
                _hostUserLabel.ForeColor = AccentColor;
                _hostUserLabel.ToolTipText = string.Format("账号 {0} · 工号 {1} · 最近登录 {2}",
                    CurrentUser.UserName, Blank(CurrentUser.EmpNo), Blank(CurrentUser.LastLoginTime));
                _hostLogoutButton.Visible = true;
            }

            _hostUserSeparator.Visible = _hostUserLabel.Visible;
        }

        /// <summary>在宿主窗体里找 toolStrip1（找不到就退而取第一个 ToolStrip）</summary>
        private ToolStrip FindHostToolStrip()
        {
            Form host = FindForm();
            if (host == null) return null;

            ToolStrip named = FindToolStrip(host.Controls, "toolStrip1");
            if (named != null) return named;

            return FindToolStrip(host.Controls, null);
        }

        private static ToolStrip FindToolStrip(Control.ControlCollection controls, string name)
        {
            if (controls == null) return null;

            foreach (Control control in controls)
            {
                ToolStrip strip = control as ToolStrip;
                if (strip != null && (name == null || strip.Name == name)) return strip;

                ToolStrip nested = FindToolStrip(control.Controls, name);
                if (nested != null) return nested;
            }

            return null;
        }

        /// <summary>状态栏右侧与卡片同步的会话提示</summary>
        private void UpdateSessionLabel()
        {
            if (lblSession == null) return;

            lblSession.Text = CurrentUser == null
                ? "当前未登录"
                : string.Format("当前登录：{0}（{1}）", DisplayName(CurrentUser), GetRoleShortName(CurrentUser.RoleId));
            lblSession.ForeColor = CurrentUser == null ? SubTextColor : AccentColor;
        }

        #endregion

        #region 操作日志

        private void OnLogRefreshClick(object sender, EventArgs e)
        {
            QueryLogs();
        }

        private void OnLogFilterChanged(object sender, EventArgs e)
        {
            if (Visible) QueryLogs();
        }

        /// <summary>操作日志：读 tb_operate_log 中本模块的记录，倒序取最近 200 条</summary>
        private void QueryLogs()
        {
            if (!FreeSQLHelper.IsInitialized)
            {
                gridLogs.DataSource = null;
                return;
            }

            const string sql =
                "SELECT l.id AS ID, " +
                "       l.create_time AS 时间, " +
                "       IFNULL(l.user_name, '') AS 操作人, " +
                "       IFNULL(l.action, '') AS 动作, " +
                "       IFNULL(l.content, '') AS 内容, " +
                "       CASE WHEN l.result = 1 THEN '成功' ELSE '失败' END AS 结果 " +
                "FROM tb_operate_log l " +
                "WHERE l.module = @module " +
                "  AND (@action = '' OR l.action = @action) " +
                "ORDER BY l.id DESC LIMIT 200";

            string action = cboLogType.SelectedIndex <= 0 ? string.Empty : Convert.ToString(cboLogType.SelectedItem);

            try
            {
                DataTable table = FreeSQLHelper.QueryTable(sql, new { module = ModuleName, action });

                gridLogs.DataSource = table;

                HideColumns(gridLogs, "ID");
                ApplyFillWeights(gridLogs, new[]
                {
                    new ColumnWeight("时间", 13), new ColumnWeight("操作人", 10),
                    new ColumnWeight("动作", 8), new ColumnWeight("内容", 55),
                    new ColumnWeight("结果", 6)
                });
            }
            catch (Exception ex)
            {
                gridLogs.DataSource = null;
                LogHelper.Error(ex, "用户信息：查询操作日志失败", LogCategory);
            }
        }

        /// <summary>写操作日志（tb_operate_log）：本页所有关键动作都留痕，失败不阻断主流程</summary>
        private void WriteOperateLog(string action, string content, int targetId, bool result)
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                FreeSQLHelper.Insert(new OperateLog
                {
                    UserId = CurrentUser == null ? 0 : CurrentUser.Id,
                    UserName = Truncate(CurrentUser == null ? Environment.UserName : CurrentUser.UserName, 50),
                    Module = ModuleName,
                    Action = Truncate(action, 50),
                    Content = Truncate(content, 500),
                    TargetId = targetId,
                    Result = result,
                    IpAddress = Truncate(Environment.MachineName, 50),
                    CreateTime = DateTime.Now.ToString(TimeFormat)
                });
            }
            catch (Exception ex)
            {
                LogHelper.Warn("用户信息：写操作日志失败：" + ex.Message, LogCategory);
            }
        }

        /// <summary>登录失败也记一条 tb_login_log，方便事后看“谁在什么机器上试过密码”</summary>
        private static void WriteLoginLog(string userName, bool result, string message)
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                string now = DateTime.Now.ToString(TimeFormat);
                FreeSQLHelper.Insert(new LoginLog
                {
                    UserId = 0,
                    UserName = Truncate(userName, 50),
                    LoginTime = now,
                    LogoutTime = string.Empty,
                    IpAddress = Truncate(GetLocalAddress(), 50),
                    MachineName = Truncate(Environment.MachineName, 50),
                    Result = result,
                    Message = Truncate(message, 200),
                    CreateTime = now
                });
            }
            catch (Exception ex)
            {
                LogHelper.Warn("用户信息：写登录日志失败：" + ex.Message, LogCategory);
            }
        }

        #endregion

        #region 登录 / 注册弹窗

        /// <summary>
        /// 登录弹窗：账号 + 密码。校验顺序为“账号存在 → 账号启用 → 密码匹配”，
        /// 失败就地提示并记登录日志，不关闭窗口方便重试；密码按 SHA256 十六进制比对。
        /// </summary>
        private sealed class UserLoginForm : Form
        {
            private readonly TextBox _txtAccount;
            private readonly TextBox _txtPassword;
            private readonly Label _lblError;

            public UserLoginForm()
            {
                Text = "用户登录";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(400, 236);
                Font = new Font("微软雅黑", 9F, FontStyle.Regular);
                BackColor = Color.White;

                Label title = new Label
                {
                    Text = "用户登录",
                    Location = new Point(24, 18),
                    AutoSize = true,
                    Font = new Font("微软雅黑", 12F, FontStyle.Bold),
                    ForeColor = TextColor
                };
                Controls.Add(title);

                Controls.Add(new Label
                {
                    Text = "账号",
                    Location = new Point(24, 60),
                    Size = new Size(56, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                _txtAccount = new TextBox
                {
                    Location = new Point(84, 58),
                    Size = new Size(288, 25)
                };
                Controls.Add(_txtAccount);

                Controls.Add(new Label
                {
                    Text = "密码",
                    Location = new Point(24, 96),
                    Size = new Size(56, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                _txtPassword = new TextBox
                {
                    Location = new Point(84, 94),
                    Size = new Size(288, 25),
                    UseSystemPasswordChar = true
                };
                Controls.Add(_txtPassword);

                CheckBox show = new CheckBox
                {
                    Text = "显示密码",
                    Location = new Point(84, 126),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(78, 82, 90)
                };
                show.CheckedChanged += (sender, e) => _txtPassword.UseSystemPasswordChar = !show.Checked;
                Controls.Add(show);

                _lblError = new Label
                {
                    Location = new Point(24, 152),
                    Size = new Size(348, 20),
                    ForeColor = ErrorColor,
                    AutoEllipsis = true
                };
                Controls.Add(_lblError);

                Button ok = new Button
                {
                    Text = "登录",
                    Location = new Point(212, 182),
                    Size = new Size(88, 32),
                    BackColor = AccentColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("微软雅黑", 9F, FontStyle.Bold)
                };
                ok.FlatAppearance.BorderSize = 0;
                ok.Click += OnLoginClick;
                Controls.Add(ok);

                Button cancel = new Button
                {
                    Text = "取消",
                    Location = new Point(308, 182),
                    Size = new Size(64, 32),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(cancel);

                AcceptButton = ok;
                CancelButton = cancel;
            }

            /// <summary>校验通过的用户，调用方据此建立会话</summary>
            public User ResultUser { get; private set; }

            private void OnLoginClick(object sender, EventArgs e)
            {
                string account = (_txtAccount.Text ?? string.Empty).Trim();
                string password = _txtPassword.Text ?? string.Empty;

                if (account.Length == 0)
                {
                    _lblError.Text = "请输入账号。";
                    _txtAccount.Focus();
                    return;
                }

                if (password.Length == 0)
                {
                    _lblError.Text = "请输入密码。";
                    _txtPassword.Focus();
                    return;
                }

                try
                {
                    User user = FreeSQLHelper.First<User>(u => u.UserName == account);

                    if (user == null)
                    {
                        _lblError.Text = "账号不存在。";
                        WriteLoginLog(account, false, "账号不存在");
                        return;
                    }

                    if (!user.Status)
                    {
                        _lblError.Text = "该账号已停用，请联系管理员。";
                        WriteLoginLog(account, false, "账号已停用");
                        return;
                    }

                    string hash = HashPassword(password);
                    if (!string.Equals(hash, user.Password, StringComparison.OrdinalIgnoreCase))
                    {
                        _lblError.Text = "密码错误，请重新输入。";
                        WriteLoginLog(account, false, "密码错误");
                        _txtPassword.SelectAll();
                        _txtPassword.Focus();
                        return;
                    }

                    ResultUser = user;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    _lblError.Text = "登录失败：" + ex.Message;
                    LogHelper.Error(ex, "用户登录异常", LogCategory);
                }
            }
        }

        /// <summary>
        /// 注册 / 编辑弹窗：existing 为 null 表示注册，非 null 表示编辑。
        /// 编辑时密码留空即不修改；账号、工号的唯一性在这里就校验，避免填完才报错。
        /// </summary>
        private sealed class UserEditForm : Form
        {
            private readonly User _existing;
            private readonly TextBox _txtAccount;
            private readonly TextBox _txtRealName;
            private readonly TextBox _txtEmpNo;
            private readonly TextBox _txtPhone;
            private readonly TextBox _txtPassword;
            private readonly TextBox _txtPassword2;
            private readonly TextBox _txtRemark;
            private readonly ComboBox _cboRole;
            private readonly CheckBox _chkEnabled;
            private readonly Label _lblError;
            private readonly Label _lblPasswordHint;

            public UserEditForm(User existing)
            {
                _existing = existing;
                bool isNew = existing == null;

                Text = isNew ? "用户注册" : "编辑用户资料";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(440, 430);
                Font = new Font("微软雅黑", 9F, FontStyle.Regular);
                BackColor = Color.White;

                Label title = new Label
                {
                    Text = isNew ? "新增操作员账号" : ("编辑：" + DisplayNameStatic(existing)),
                    Location = new Point(24, 16),
                    AutoSize = true,
                    Font = new Font("微软雅黑", 12F, FontStyle.Bold),
                    ForeColor = TextColor
                };
                Controls.Add(title);

                int y = 54;
                _txtAccount = AddField("账号 *", y, 200, out y);
                _txtRealName = AddField("姓名", y, 200, out y);
                _txtEmpNo = AddField("工号", y, 200, out y);
                _txtPhone = AddField("电话", y, 200, out y);

                _txtPassword = AddField("密码 *", y, 200, out y, true);
                _txtPassword2 = AddField("确认密码 *", y, 200, out y, true);

                _lblPasswordHint = new Label
                {
                    Text = isNew ? "密码至少 6 位，落库只存 SHA256 密文" : "留空表示不修改密码",
                    Location = new Point(126, y - 4),
                    AutoSize = true,
                    ForeColor = SubTextColor
                };
                Controls.Add(_lblPasswordHint);

                Controls.Add(new Label
                {
                    Text = "角色",
                    Location = new Point(24, y + 22),
                    Size = new Size(92, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                _cboRole = new ComboBox
                {
                    Location = new Point(126, y + 20),
                    Size = new Size(286, 26),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                Controls.Add(_cboRole);

                y += 52;

                Controls.Add(new Label
                {
                    Text = "备注",
                    Location = new Point(24, y),
                    Size = new Size(92, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                _txtRemark = new TextBox
                {
                    Location = new Point(126, y - 2),
                    Size = new Size(286, 25)
                };
                Controls.Add(_txtRemark);

                y += 34;

                _chkEnabled = new CheckBox
                {
                    Text = "账号启用",
                    Location = new Point(126, y),
                    AutoSize = true,
                    Checked = true,
                    ForeColor = Color.FromArgb(78, 82, 90)
                };
                Controls.Add(_chkEnabled);

                _lblError = new Label
                {
                    Location = new Point(24, y + 30),
                    Size = new Size(388, 20),
                    ForeColor = ErrorColor,
                    AutoEllipsis = true
                };
                Controls.Add(_lblError);

                Button ok = new Button
                {
                    Text = isNew ? "注册" : "保存",
                    Location = new Point(236, y + 58),
                    Size = new Size(88, 32),
                    BackColor = AccentColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("微软雅黑", 9F, FontStyle.Bold)
                };
                ok.FlatAppearance.BorderSize = 0;
                ok.Click += OnSaveClick;
                Controls.Add(ok);

                Button cancel = new Button
                {
                    Text = "取消",
                    Location = new Point(332, y + 58),
                    Size = new Size(80, 32),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(cancel);

                AcceptButton = ok;
                CancelButton = cancel;

                LoadRoles();
                Prefill(existing);
            }

            /// <summary>录入后的实体（密码字段由调用方按明文重新加密）</summary>
            public User ResultUser { get; private set; }

            /// <summary>界面里填的明文密码（为空表示不修改）</summary>
            public string PlainPassword { get; private set; }

            private TextBox AddField(string caption, int y, int width, out int nextY, bool password = false)
            {
                Controls.Add(new Label
                {
                    Text = caption,
                    Location = new Point(24, y),
                    Size = new Size(92, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                TextBox box = new TextBox
                {
                    Location = new Point(126, y - 2),
                    Size = new Size(width, 25),
                    UseSystemPasswordChar = password
                };
                Controls.Add(box);

                nextY = y + 30;
                return box;
            }

            private void LoadRoles()
            {
                DataTable table = new DataTable();
                table.Columns.Add("id", typeof(int));
                table.Columns.Add("text", typeof(string));

                try
                {
                    foreach (Role role in FreeSQLHelper.GetList<Role>(null, r => r.RoleLevel, true))
                        table.Rows.Add(role.Id, string.Format("{0}（{1} 级）", role.RoleName, role.RoleLevel));
                }
                catch (Exception ex)
                {
                    _lblError.Text = "读取角色失败：" + ex.Message;
                }

                if (table.Rows.Count == 0) table.Rows.Add(0, "（没有角色数据）");

                _cboRole.DataSource = table;
                _cboRole.DisplayMember = "text";
                _cboRole.ValueMember = "id";
                _cboRole.SelectedIndex = 0;
            }

            private void Prefill(User existing)
            {
                if (existing == null) return;

                _txtAccount.Text = existing.UserName;
                _txtRealName.Text = existing.RealName;
                _txtEmpNo.Text = existing.EmpNo;
                _txtPhone.Text = existing.Phone;
                _txtRemark.Text = existing.Remark;
                _chkEnabled.Checked = existing.Status;

                if (existing.RoleId > 0)
                {
                    try { _cboRole.SelectedValue = existing.RoleId; }
                    catch { /* 角色已删除时保持第一项 */ }
                }
            }

            private void OnSaveClick(object sender, EventArgs e)
            {
                string account = (_txtAccount.Text ?? string.Empty).Trim();
                string password = _txtPassword.Text ?? string.Empty;
                string confirm = _txtPassword2.Text ?? string.Empty;
                bool isNew = _existing == null;

                if (account.Length == 0)
                {
                    _lblError.Text = "账号不能为空。";
                    _txtAccount.Focus();
                    return;
                }

                if (account.Length > 50)
                {
                    _lblError.Text = "账号不能超过 50 个字符。";
                    return;
                }

                if (isNew || password.Length > 0)
                {
                    if (password.Length < 6)
                    {
                        _lblError.Text = "密码至少 6 位。";
                        _txtPassword.Focus();
                        return;
                    }

                    if (!string.Equals(password, confirm, StringComparison.Ordinal))
                    {
                        _lblError.Text = "两次输入的密码不一致。";
                        _txtPassword2.SelectAll();
                        _txtPassword2.Focus();
                        return;
                    }
                }

                int roleId = 0;
                if (_cboRole.SelectedValue != null)
                    int.TryParse(Convert.ToString(_cboRole.SelectedValue), out roleId);

                if (roleId <= 0)
                {
                    _lblError.Text = "请选择角色（没有角色时先在数据库 tb_role 里补）。";
                    return;
                }

                string empNo = (_txtEmpNo.Text ?? string.Empty).Trim();

                try
                {
                    // 唯一性在这里先挡一道，调用方还会再查一次（并发下双保险）
                    int selfId = _existing == null ? 0 : _existing.Id;

                    if (FreeSQLHelper.Exists<User>(u => u.UserName == account && (selfId == 0 || u.Id != selfId)))
                    {
                        _lblError.Text = "账号“" + account + "”已存在。";
                        _txtAccount.Focus();
                        return;
                    }

                    if (empNo.Length > 0 &&
                        FreeSQLHelper.Exists<User>(u => u.EmpNo == empNo && (selfId == 0 || u.Id != selfId)))
                    {
                        _lblError.Text = "工号“" + empNo + "”已被其他账号使用。";
                        _txtEmpNo.Focus();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    _lblError.Text = "校验失败：" + ex.Message;
                    return;
                }

                ResultUser = new User
                {
                    Id = isNew ? 0 : _existing.Id,
                    UserName = account,
                    RealName = (_txtRealName.Text ?? string.Empty).Trim(),
                    EmpNo = empNo,
                    Phone = (_txtPhone.Text ?? string.Empty).Trim(),
                    RoleId = roleId,
                    Remark = (_txtRemark.Text ?? string.Empty).Trim(),
                    Status = _chkEnabled.Checked,
                    Password = isNew ? string.Empty : _existing.Password,
                    LoginCount = isNew ? 0 : _existing.LoginCount,
                    LastLoginTime = isNew ? string.Empty : _existing.LastLoginTime,
                    CreateTime = isNew ? string.Empty : _existing.CreateTime,
                    UpdateTime = isNew ? string.Empty : _existing.UpdateTime
                };

                PlainPassword = password;

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        /// <summary>重置密码弹窗：只收新密码与确认，加密与落库交给调用方</summary>
        private sealed class PasswordResetForm : Form
        {
            private readonly TextBox _txtPassword;
            private readonly TextBox _txtConfirm;
            private readonly Label _lblError;

            public PasswordResetForm(string account)
            {
                Text = "重置密码";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(400, 210);
                Font = new Font("微软雅黑", 9F, FontStyle.Regular);
                BackColor = Color.White;

                Controls.Add(new Label
                {
                    Text = "重置 " + account + " 的密码",
                    Location = new Point(24, 16),
                    AutoSize = true,
                    Font = new Font("微软雅黑", 11F, FontStyle.Bold),
                    ForeColor = TextColor
                });

                Controls.Add(new Label
                {
                    Text = "新密码",
                    Location = new Point(24, 60),
                    Size = new Size(70, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                _txtPassword = new TextBox
                {
                    Location = new Point(100, 58),
                    Size = new Size(272, 25),
                    UseSystemPasswordChar = true
                };
                Controls.Add(_txtPassword);

                Controls.Add(new Label
                {
                    Text = "确认密码",
                    Location = new Point(24, 96),
                    Size = new Size(70, 22),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(78, 82, 90)
                });

                _txtConfirm = new TextBox
                {
                    Location = new Point(100, 94),
                    Size = new Size(272, 25),
                    UseSystemPasswordChar = true
                };
                Controls.Add(_txtConfirm);

                _lblError = new Label
                {
                    Location = new Point(24, 128),
                    Size = new Size(348, 20),
                    ForeColor = ErrorColor,
                    AutoEllipsis = true
                };
                Controls.Add(_lblError);

                Button ok = new Button
                {
                    Text = "确定",
                    Location = new Point(212, 160),
                    Size = new Size(80, 32),
                    BackColor = AccentColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("微软雅黑", 9F, FontStyle.Bold)
                };
                ok.FlatAppearance.BorderSize = 0;
                ok.Click += OnOkClick;
                Controls.Add(ok);

                Button cancel = new Button
                {
                    Text = "取消",
                    Location = new Point(300, 160),
                    Size = new Size(72, 32),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(cancel);

                AcceptButton = ok;
                CancelButton = cancel;
            }

            public string NewPassword { get; private set; }

            private void OnOkClick(object sender, EventArgs e)
            {
                string password = _txtPassword.Text ?? string.Empty;

                if (password.Length < 6)
                {
                    _lblError.Text = "密码至少 6 位。";
                    _txtPassword.Focus();
                    return;
                }

                if (!string.Equals(password, _txtConfirm.Text ?? string.Empty, StringComparison.Ordinal))
                {
                    _lblError.Text = "两次输入的密码不一致。";
                    _txtConfirm.SelectAll();
                    _txtConfirm.Focus();
                    return;
                }

                NewPassword = password;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        #endregion

        #region 辅助

        /// <summary>密码散列：SHA256(明文) 的小写十六进制，与库里既有 admin 账号口径一致</summary>
        private static string HashPassword(string plain)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plain ?? string.Empty));

                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        /// <summary>本机 IPv4（取不到就退回机器名），登录日志里便于区分是哪台上位机</summary>
        private static string GetLocalAddress()
        {
            try
            {
                return System.Net.Dns.GetHostAddresses(System.Net.Dns.GetHostName())
                    .Where(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    .Select(a => a.ToString())
                    .FirstOrDefault() ?? Environment.MachineName;
            }
            catch
            {
                return Environment.MachineName;
            }
        }

        /// <summary>列表 / 卡片统一的显示名：有姓名用姓名，没有就用账号</summary>
        private static string DisplayName(User user)
        {
            if (user == null) return string.Empty;
            return string.IsNullOrWhiteSpace(user.RealName) ? user.UserName : user.RealName;
        }

        private static string DisplayNameStatic(User user)
        {
            return DisplayName(user);
        }

        /// <summary>空值统一显示成“-”，避免卡片里出现大片空白</summary>
        private static string Blank(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }

        /// <summary>当前选中行的用户主键（未选中返回 0）</summary>
        private int SelectedUserId()
        {
            if (gridUsers == null || gridUsers.CurrentRow == null) return 0;

            object value = gridUsers.CurrentRow.Cells["ID"].Value;
            if (value == null || value == DBNull.Value) return 0;

            int id;
            return int.TryParse(Convert.ToString(value), out id) ? id : 0;
        }

        /// <summary>刷新后重新选中指定用户，保持右侧卡片不跳</summary>
        private void SelectUser(int userId)
        {
            if (userId <= 0 || gridUsers == null) return;

            foreach (DataGridViewRow row in gridUsers.Rows)
            {
                object value = row.Cells["ID"].Value;
                if (value == null || value == DBNull.Value) continue;
                if (Convert.ToInt32(value) != userId) continue;

                _binding = true;
                try
                {
                    row.Selected = true;

                    DataGridViewColumn first = gridUsers.Columns
                        .Cast<DataGridViewColumn>()
                        .FirstOrDefault(c => c.Visible);
                    if (first != null) gridUsers.CurrentCell = row.Cells[first.Index];
                }
                finally
                {
                    _binding = false;
                }

                RefreshCardFromSelection();
                return;
            }
        }

        private IWin32Window OwnerWindow
        {
            get
            {
                Form form = FindForm();
                return form ?? (IWin32Window)this;
            }
        }

        private static void HideColumns(DataGridView grid, params string[] columnNames)
        {
            if (grid == null || grid.Columns.Count == 0) return;

            foreach (string name in columnNames)
            {
                if (grid.Columns.Contains(name)) grid.Columns[name].Visible = false;
            }
        }

        private static void ApplyFillWeights(DataGridView grid, ColumnWeight[] weights)
        {
            if (grid == null || weights == null) return;

            foreach (ColumnWeight weight in weights)
            {
                if (!grid.Columns.Contains(weight.Name)) continue;

                DataGridViewColumn column = grid.Columns[weight.Name];
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight = weight.Weight;
            }
        }

        private void OnGridDataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            LogHelper.Warn("用户信息：表格数据绑定异常（" + e.Exception.Message + "）", LogCategory);
            e.ThrowException = false;
        }

        private void SetStatus(string text, bool ok)
        {
            lblStatus.Text = text ?? string.Empty;
            lblStatus.ForeColor = ok ? OkColor : ErrorColor;
        }

        private void SetDbState(string text, bool ok)
        {
            lblDbState.Text = text;
            lblDbState.ForeColor = ok ? OkColor : ErrorColor;
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void Warn(string message)
        {
            MessageBox.Show(OwnerWindow, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Error(string message)
        {
            SetStatus(message, false);
            MessageBox.Show(OwnerWindow, message, "出错", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>列宽权重项</summary>
        private struct ColumnWeight
        {
            public ColumnWeight(string name, int weight)
            {
                Name = name;
                Weight = weight;
            }

            public string Name;
            public int Weight;
        }

        #endregion
    }
}
