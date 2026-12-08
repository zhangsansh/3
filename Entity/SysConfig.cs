using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 系统参数（tb_sys_config）：键值配置，采集周期、清理策略等在线可调
    /// </summary>
    [Table(Name = "tb_sys_config")]
    public class SysConfig
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "config_key", IsNullable = false, StringLength = 50)]
        public string ConfigKey { get; set; }

        [Column(Name = "config_name", IsNullable = false, StringLength = 50)]
        public string ConfigName { get; set; }

        /// <summary>参数值一律按字符串存，读取时按 DataType 转换</summary>
        [Column(Name = "config_value", IsNullable = true, StringLength = 200)]
        public string ConfigValue { get; set; }

        /// <summary>string / int / float / bool，决定界面控件与解析方式</summary>
        [Column(Name = "data_type", IsNullable = false, StringLength = 20)]
        public string DataType { get; set; }

        /// <summary>分组：通讯 / 采集 / 工艺 / 系统</summary>
        [Column(Name = "config_group", IsNullable = true, StringLength = 20)]
        public string ConfigGroup { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Column(Name = "update_time", IsNullable = true, StringLength = 19)]
        public string UpdateTime { get; set; }
    }
}
