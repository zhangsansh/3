using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.AlarmPages;
using WindowsFormsApp1.DataPages;
using WindowsFormsApp1.HomePages;
using WindowsFormsApp1.IntroductionPages;
using WindowsFormsApp1.MonitoringPages;
using WindowsFormsApp1.OperationPages;
using WindowsFormsApp1.UserPages;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 权限点：一个权限点 = 一类操作。界面上任何一个“能不能点”，都必须翻译成这里的一个权限点，
    /// 不允许在页面里散着写 "level >= 3" 这类数字比较（数字一改，全项目要找一遍）。
    /// </summary>
    public enum PermissionKey
    {
        /// <summary>查看：首页看板、实时监控、数据统计、报警、用户页、资料中心</summary>
        ViewData = 1,

        /// <summary>生产控制：顶部“开始 / 中断 / 停止”，以及首页等价按钮</summary>
        ProductionControl = 2,

        /// <summary>报警确认：报警页的“确认 / 批量确认”</summary>
        AlarmConfirm = 3,

        /// <summary>手动操作：机构手动（气缸 / 伺服单步）、焊机手动、追溯联动、SFC 模组、压力曲线下发</summary>
        ManualOperation = 4,

        /// <summary>工艺参数：配方参数编辑与下发（DB102 写）</summary>
        ParamDownload = 5,

        /// <summary>设备配置：系统设置整页（通讯设置 / 位置速度 / 工艺参数 / 时间 / 上传 / 云智判 / 膜厚）</summary>
        DeviceConfig = 6,

        /// <summary>用户管理：注册、编辑资料、重置密码、启用停用、删除、指纹录入</summary>
        UserManage = 7,

        /// <summary>系统维护：数据库 / 日志 / 系统级参数</summary>
        SystemMaintain = 8
    }

    /// <summary>
    /// 全局权限中心（单例，静态类）。
    ///
    /// 一、为什么要有它
    ///     之前“用户登录”只在用户页里记了一个 CurrentUser，登录与否对主窗体、对其它页面毫无影响，
    ///     任何人在任何页面都能点“开始生产”、进“系统设置”。现在把“谁能做什么”收敛到这一个类：
    ///       · 用户页登录成功 → ApplyUser(...)，把角色等级灌进来；
    ///       · 用户页退出登录 → Reset()，回到默认的普通员工等级；
    ///       · 主窗体、FormFactory、各页面只问 Can(权限点) / CanOpenPage(页面类型)，不自己判断角色。
    ///
    /// 二、默认权限（用户要求）
    ///     程序打开、还没人登录时，按 <see cref="DefaultLevel"/> = 操作员（普通员工）运行：
    ///       可以看首页 / 监控 / 数据 / 报警 / 用户 / 资料，可以开始 / 中断 / 停止生产、确认报警；
    ///       不能进手动操作、不能进系统设置、不能做用户管理。
    ///     这样“没人登录”不是“没权限”，也不是“全权限”，而是一个明确的、安全的最小可用权限。
    ///
    /// 三、角色等级（tb_role.role_level，与 Entity.RoleGrade 一一对应）
    ///     1 操作员 / 2 工艺工程师 / 3 设备管理员 / 4 超级管理员，数值越大权限越高，
    ///     判定统一用“当前等级 >= 该权限点要求的最低等级”。
    ///
    /// 四、变更通知
    ///     登录 / 退出 / 角色被改都会触发 <see cref="Changed"/>，主窗体订阅后重排按钮可用性；
    ///     触发点只在 ApplyUser / Reset 两处，避免多点广播导致顺序问题。
    /// </summary>
    public static class PermissionManager
    {
        #region 1. 默认值与状态

        /// <summary>默认权限等级：未登录即按“普通员工（操作员）”运行</summary>
        public const RoleGrade DefaultLevel = RoleGrade.Operator;

        /// <summary>未登录时写操作日志用的操作人（与历史数据保持一致的占位名）</summary>
        public const string AnonymousOperator = "system";

        /// <summary>当前生效的权限等级（初值 = 默认普通员工）</summary>
        private static RoleGrade _level = DefaultLevel;

        /// <summary>是否有账号登录（决定状态栏显示“未登录（默认）”）</summary>
        private static bool _loggedIn;

        /// <summary>当前账号（登录名）</summary>
        private static string _userName = string.Empty;

        /// <summary>当前账号（姓名），界面显示用</summary>
        private static string _realName = string.Empty;

        /// <summary>当前角色名（操作员 / 工艺工程师 / …）</summary>
        private static string _roleName = string.Empty;

        /// <summary>权限发生变化（登录 / 退出 / 角色调整）</summary>
        public static event EventHandler Changed;

        #endregion

        #region 2. 当前身份与等级

        /// <summary>当前生效的权限等级（未登录时为 <see cref="DefaultLevel"/>）</summary>
        public static RoleGrade Level { get { return _level; } }

        /// <summary>当前是否有账号登录</summary>
        public static bool IsLoggedIn { get { return _loggedIn; } }

        /// <summary>当前登录账号（未登录为空串）</summary>
        public static string UserName { get { return _userName; } }

        /// <summary>当前登录人姓名（为空时退回账号）</summary>
        public static string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_realName)) return _realName;
                return _userName;
            }
        }

        /// <summary>当前角色名（未登录时给“操作员（默认）”）</summary>
        public static string RoleName { get { return _roleName; } }

        /// <summary>
        /// 写操作日志时使用的操作人：有登录账号用账号，没有就用 system 占位。
        /// MainForm 的启停留痕、各页面的业务留痕都应该用它，不要再各自写死字符串。
        /// </summary>
        public static string OperatorName
        {
            get { return _loggedIn && !string.IsNullOrWhiteSpace(_userName) ? _userName : AnonymousOperator; }
        }

        /// <summary>当前等级是否达到指定等级</summary>
        public static bool AtLeast(RoleGrade grade)
        {
            return (int)_level >= (int)grade;
        }

        /// <summary>当前等级是否允许该权限点（全部界面判定的唯一入口）</summary>
        public static bool Can(PermissionKey key)
        {
            return AtLeast(RequiredLevel(key));
        }

        #endregion

        #region 3. 权限点 → 最低等级（唯一对照表，改这里就等于改整个项目的权限策略）

        /// <summary>某个权限点要求的最低角色等级</summary>
        public static RoleGrade RequiredLevel(PermissionKey key)
        {
            switch (key)
            {
                case PermissionKey.ViewData: return RoleGrade.Operator;
                case PermissionKey.ProductionControl: return RoleGrade.Operator;
                case PermissionKey.AlarmConfirm: return RoleGrade.Operator;

                case PermissionKey.ManualOperation: return RoleGrade.Engineer;
                case PermissionKey.ParamDownload: return RoleGrade.Engineer;

                case PermissionKey.DeviceConfig: return RoleGrade.DeviceAdmin;
                case PermissionKey.UserManage: return RoleGrade.SysAdmin;
                case PermissionKey.SystemMaintain: return RoleGrade.SysAdmin;

                default: return RoleGrade.SysAdmin;   // 未登记的权限点一律从严
            }
        }

        /// <summary>权限点的中文名（提示文案用）</summary>
        public static string PermissionText(PermissionKey key)
        {
            switch (key)
            {
                case PermissionKey.ViewData: return "查看数据";
                case PermissionKey.ProductionControl: return "生产启停";
                case PermissionKey.AlarmConfirm: return "报警确认";
                case PermissionKey.ManualOperation: return "手动操作";
                case PermissionKey.ParamDownload: return "工艺参数下发";
                case PermissionKey.DeviceConfig: return "设备与通讯设置";
                case PermissionKey.UserManage: return "用户管理";
                case PermissionKey.SystemMaintain: return "系统维护";
                default: return key.ToString();
            }
        }

        /// <summary>等级的中文名（角色被删除 / 异常数据时也不会显示成数字）</summary>
        public static string LevelText(RoleGrade level)
        {
            switch (level)
            {
                case RoleGrade.Operator: return "操作员";
                case RoleGrade.Engineer: return "工艺工程师";
                case RoleGrade.DeviceAdmin: return "设备管理员";
                case RoleGrade.SysAdmin: return "超级管理员";
                default: return "操作员";
            }
        }

        #endregion

        #region 4. 登录 / 退出（权限的“分配”入口）

        /// <summary>
        /// 登录成功后灌入身份与等级。
        /// 等级来自 tb_role.role_level（由用户页读库后传进来），这里不查库，保持纯逻辑、可单元测试。
        /// </summary>
        /// <param name="user">登录成功的账号</param>
        /// <param name="level">该账号角色的等级</param>
        /// <param name="roleName">角色名（为空时按等级翻译）</param>
        public static void ApplyUser(User user, RoleGrade level, string roleName)
        {
            if (user == null)
            {
                Reset();
                return;
            }

            if ((int)level <= 0) level = DefaultLevel;   // 角色被删 / 脏数据：按默认普通员工处理，绝不放宽

            _loggedIn = true;
            _userName = user.UserName ?? string.Empty;
            _realName = user.RealName ?? string.Empty;
            _level = level;
            _roleName = string.IsNullOrWhiteSpace(roleName) ? LevelText(level) : roleName;

            RaiseChanged();
        }

        /// <summary>
        /// 退出登录 / 账号被停用：回到默认的普通员工等级。
        /// 注意不是“无权限”——现场必须保证没人登录时也能看数据、能急停、能启停设备。
        /// </summary>
        public static void Reset()
        {
            _loggedIn = false;
            _userName = string.Empty;
            _realName = string.Empty;
            _roleName = string.Empty;
            _level = DefaultLevel;

            RaiseChanged();
        }

        /// <summary>状态栏 / 日志用的一句话描述</summary>
        public static string Describe()
        {
            if (!_loggedIn)
                return string.Format("权限：{0}（未登录·默认）", LevelText(_level));

            return string.Format("权限：{0}（{1} · {2} 级）", LevelText(_level), DisplayName, (int)_level);
        }

        /// <summary>权限不足时给用户看的统一文案</summary>
        public static string DenyText(PermissionKey key)
        {
            return string.Format(
                "该操作需要【{0}】权限（{1} 级及以上）。\r\n当前权限：{2}。\r\n\r\n请到「用户登录页面 → 用户信息」登录有权限的账号后再试。",
                PermissionText(key), LevelText(RequiredLevel(key)), Describe());
        }

        #endregion

        #region 5. 页面级权限（FormFactory 挂载页面时统一校验）

        /*
         * 只登记“需要额外权限”的页面，未登记的一律放行（看数据类页面默认允许）。
         * 为什么放在 FormFactory 校验：
         *   全项目 8 个一级页面 + 31 个二级页面，挂载最终都走 FormFactory 的三个入口
         *   （ShowInstanceInContainer / ShowInContainer / ShowControlInContainer），
         *   在这一层拦，等于给所有页面统一加了一道门，页面本身一行都不用改。
         * 注意：这里只拦“显示”，不拦“构造”——主窗体启动时仍会预建全部页面单例，
         *   页面内部逻辑、定时器不受影响，只是不能显示到容器里。
         */

        /// <summary>页面类型 → 进这个页面需要的权限点；未登记返回 null（放行）</summary>
        public static PermissionKey? PagePermission(Type pageType)
        {
            if (pageType == null) return null;

            PermissionKey key;
            return PageMap.TryGetValue(pageType, out key) ? key : (PermissionKey?)null;
        }

        /// <summary>当前是否允许打开该页面</summary>
        public static bool CanOpenPage(Type pageType)
        {
            PermissionKey? key = PagePermission(pageType);
            return !key.HasValue || Can(key.Value);
        }

        /// <summary>
        /// 权限不足时的统一提示：弹一次框 + 记一条日志（2 秒内重复点击只提示一次，避免连点刷屏）。
        /// </summary>
        public static void NotifyDenied(Type pageType)
        {
            PermissionKey? key = PagePermission(pageType);
            PermissionKey target = key.HasValue ? key.Value : PermissionKey.ViewData;

            string pageName = pageType == null ? "该页面" : PageTitle(pageType);

            try
            {
                LogHelper.Warn(string.Format("权限不足：当前 {0} 尝试打开「{1}」，需要 {2} 权限",
                    Describe(), pageName, PermissionText(target)), "Page");
            }
            catch
            {
                // 日志系统没起来也不能影响提示
            }

            DateTime now = DateTime.Now;
            if ((now - _lastDeniedAt).TotalSeconds < 2) return;
            _lastDeniedAt = now;

            // 启动阶段（页面预建、没有活动窗口）只记日志不弹框，避免开机就弹一堆“权限不足”
            Form owner = Form.ActiveForm;
            if (owner == null || owner.IsDisposed) return;

            MessageBox.Show(
                string.Format("没有权限打开「{0}」。\r\n\r\n{1}", pageName, DenyText(target)),
                "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>上次弹“权限不足”的时间（节流用）</summary>
        private static DateTime _lastDeniedAt = DateTime.MinValue;

        /// <summary>页面类型 → 权限点的登记表（只登记需要额外权限的）</summary>
        private static readonly Dictionary<Type, PermissionKey> PageMap = BuildPageMap();

        private static Dictionary<Type, PermissionKey> BuildPageMap()
        {
            Dictionary<Type, PermissionKey> map = new Dictionary<Type, PermissionKey>();

            // ---- 手动操作整组：涉及气缸 / 伺服 / 焊机动作，必须工艺工程师以上 ----
            map[typeof(OpenrationPageUC)] = PermissionKey.ManualOperation;
            map[typeof(MechanismOperationUC)] = PermissionKey.ManualOperation;
            map[typeof(WeldingMachineUC)] = PermissionKey.ManualOperation;
            map[typeof(TraceUC)] = PermissionKey.ManualOperation;
            map[typeof(SFCModuleUC)] = PermissionKey.ManualOperation;
            map[typeof(PressureCurveUC)] = PermissionKey.ManualOperation;

            // ---- 系统设置整页：改通讯参数会直接影响生产，必须设备管理员以上 ----
            // 注意：只登记 SettingPageUC 本身，不登记它内部的 7 个分节 UC。
            // 那些分节由设置页在构造时用 FormFactory.ShowControlInContainer 挂进 panel2，
            // 属于“页面内部切换”，若也登记权限，程序启动预建设置页时会被逐节拦掉（还会连锁弹提示）。
            map[typeof(SettingPageUC)] = PermissionKey.DeviceConfig;

            // ---- 指纹录入：属于用户管理动作 ----
            map[typeof(FingerprintEnrollmentUC)] = PermissionKey.UserManage;

            return map;
        }

        /// <summary>页面的中文名（提示框用），没登记就退回类型名</summary>
        private static string PageTitle(Type pageType)
        {
            if (pageType == typeof(HomePageUC)) return "首页";
            if (pageType == typeof(DataPageUC)) return "数据统计";
            if (pageType == typeof(MonitionPageUC)) return "实时监控";
            if (pageType == typeof(OpenrationPageUC)) return "手动操作";
            if (pageType == typeof(SettingPageUC)) return "系统设置";
            if (pageType == typeof(AlarmPageUC)) return "报警";
            if (pageType == typeof(UserPageUC)) return "用户";
            if (pageType == typeof(IntroductionPageUC)) return "资料中心";
            if (pageType == typeof(FingerprintEnrollmentUC)) return "指纹录入";
            return pageType.Name;
        }

        #endregion

        #region 6. 变更广播

        private static void RaiseChanged()
        {
            EventHandler handler = Changed;
            if (handler == null) return;

            try
            {
                handler(null, EventArgs.Empty);
            }
            catch
            {
                // 订阅方（通常是主窗体）出错不能影响登录流程本身
            }
        }

        #endregion
    }
}
