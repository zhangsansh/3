using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 操作日志（tb_operate_log）：配方下发、参数修改、启停、删除等关键动作留痕
    /// </summary>
    [Table(Name = "tb_operate_log")]
    public class OperateLog
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "user_id", IsNullable = true)]
        public int UserId { get; set; }

        /// <summary>冗余存储用户名，账号注销后仍可追溯</summary>
        [Column(Name = "user_name", IsNullable = true, StringLength = 50)]
        public string UserName { get; set; }

        /// <summary>业务模块：配方管理 / 生产监控 / 报警处理 / 设备配置</summary>
        [Column(Name = "module", IsNullable = true, StringLength = 50)]
        public string Module { get; set; }

        /// <summary>动作：新增 / 修改 / 删除 / 下发 / 启停</summary>
        [Column(Name = "action", IsNullable = true, StringLength = 50)]
        public string Action { get; set; }

        /// <summary>操作内容摘要（含新旧值对比）</summary>
        [Column(Name = "content", IsNullable = true, StringLength = 500)]
        public string Content { get; set; }

        /// <summary>关联对象ID，配合 Module 定位被操作的数据</summary>
        [Column(Name = "target_id", IsNullable = true)]
        public int TargetId { get; set; }

        /// <summary>true 成功，false 失败</summary>
        [Column(Name = "result", IsNullable = false)]
        public bool Result { get; set; }

        [Column(Name = "ip_address", IsNullable = true, StringLength = 50)]
        public string IpAddress { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }
}
