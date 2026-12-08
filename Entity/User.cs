using System;
using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 用户（tb_user）：登录账号。密码只存 SHA256 加盐密文，不存明文
    /// </summary>
    [Table(Name = "tb_user")]
    public class User
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "user_name", IsNullable = false, StringLength = 50)]
        public string UserName { get; set; }

        /// <summary>SHA256(密码 + 盐) 的十六进制密文</summary>
        [Column(Name = "password", IsNullable = false, StringLength = 64)]
        public string Password { get; set; }

        [Column(Name = "real_name", IsNullable = true, StringLength = 50)]
        public string RealName { get; set; }

        /// <summary>工号，刷卡/扫码登录用，唯一</summary>
        [Column(Name = "emp_no", IsNullable = true, StringLength = 30)]
        public string EmpNo { get; set; }

        [Column(Name = "role_id", IsNullable = false)]
        public int RoleId { get; set; }

        [Column(Name = "phone", IsNullable = true, StringLength = 30)]
        public string Phone { get; set; }

        /// <summary>true 正常，false 禁用</summary>
        [Column(Name = "status", IsNullable = false)]
        public bool Status { get; set; }

        [Column(Name = "login_count", IsNullable = false)]
        public int LoginCount { get; set; }

        [Column(Name = "last_login_time", IsNullable = true, StringLength = 19)]
        public string LastLoginTime { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Column(Name = "update_time", IsNullable = true, StringLength = 19)]
        public string UpdateTime { get; set; }

        /// <summary>多对一：所属角色（按 RoleId 关联）</summary>
        [Navigate(nameof(RoleId))]
        public Role Role { get; set; }

        /// <summary>界面辅助：角色名称，不落库</summary>
        [Column(IsIgnore = true)]
        public string RoleName
        {
            get { return Role == null ? null : Role.RoleName; }
        }
    }
}
