using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 配方扩展参数（tb_recipe_param）：键值对，兼容各型号焊机的私有参数
    /// 唯一约束 (recipe_id, param_key)：同一配方下参数键不可重复
    /// </summary>
    [Table(Name = "tb_recipe_param")]
    public class RecipeParam
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "recipe_id", IsNullable = false)]
        public int RecipeId { get; set; }

        /// <summary>参数键，如 ARC_START_CURRENT / LASER_POWER</summary>
        [Column(Name = "param_key", IsNullable = false, StringLength = 50)]
        public string ParamKey { get; set; }

        /// <summary>参数显示名，如 引弧电流</summary>
        [Column(Name = "param_name", IsNullable = false, StringLength = 50)]
        public string ParamName { get; set; }

        /// <summary>参数值统一转字符串存储，读取时按 Unit 解析</summary>
        [Column(Name = "param_value", IsNullable = true, StringLength = 100)]
        public string ParamValue { get; set; }

        [Column(Name = "unit", IsNullable = true, StringLength = 20)]
        public string Unit { get; set; }

        /// <summary>下发顺序，从小到大写 PLC</summary>
        [Column(Name = "sort_no", IsNullable = false)]
        public int SortNo { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }
}
