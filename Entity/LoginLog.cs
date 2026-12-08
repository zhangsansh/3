using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 登录日志（tb_login_log）：登录/登出事件，登录失败也记录原因
    /// </summary>
    [Table(Name = "tb_login_log")]
    public class LoginLog
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "user_id", IsNullable = true)]
        public int UserId { get; set; }

        [Column(Name = "user_name", IsNullable = true, StringLength = 50)]
        public string UserName { get; set; }

        [Column(Name = "login_time", IsNullable = false, StringLength = 19)]
        public string   LoginTime { get; set; }

        [Column(Name = "logout_time", IsNullable = true, StringLength = 19)]
        public string LogoutTime { get; set; }

        [Column(Name = "ip_address", IsNullable = true, StringLength = 50)]
        public string IpAddress { get; set; }

        /// <summary>客户端计算机名</summary>
        [Column(Name = "machine_name", IsNullable = true, StringLength = 50)]
        public string MachineName { get; set; }

        /// <summary>true 成功，false 失败</summary>
        [Column(Name = "result", IsNullable = false)]
        public bool Result { get; set; }

        /// <summary>失败原因</summary>
        [Column(Name = "message", IsNullable = true, StringLength = 200)]
        public string Message { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }
}
