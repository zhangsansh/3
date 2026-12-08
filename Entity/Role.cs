using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 角色（tb_role）：只定义权限等级与角色，具体账号在 tb_user
    /// </summary>
    [Table(Name = "tb_role")]
    public class Role
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>角色编码：OPERATOR / ENGINEER / EADMIN / SYSADMIN</summary>
        [Column(Name = "role_code", IsNullable = false, StringLength = 30)]
        public string RoleCode { get; set; }

        [Column(Name = "role_name", IsNullable = false, StringLength = 50)]
        public string RoleName { get; set; }

        /// <summary>权限等级，数值越大权限越高（见 <see cref="RoleGrade"/>）</summary>
        [Column(Name = "role_level", IsNullable = false)]
        public int RoleLevel { get; set; }

        [Column(Name = "description", IsNullable = true, StringLength = 200)]
        public string Description { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; } 

        /// <summary>反向导航：该角色下的账号</summary>
        [Navigate(nameof(User.RoleId))]
        public List<User> Users { get; set; }
    }
}
