using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 焊接工艺配方（tb_recipe）：通用参数固化为列，型号私有参数放 tb_recipe_param
    /// </summary>
    [Table(Name = "tb_recipe")]
    public class Recipe
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "recipe_code", IsNullable = false, StringLength = 50)]
        public string RecipeCode { get; set; }

        [Column(Name = "recipe_name", IsNullable = false, StringLength = 100)]
        public string RecipeName { get; set; }

        [Column(Name = "product_id", IsNullable = true)]
        public int? ProductId { get; set; }

        [Column(Name = "device_id", IsNullable = true)]
        public int? DeviceId { get; set; }

        /// <summary>焊接方式（见 <see cref="WeldMethod"/>）</summary>
        [Column(Name = "weld_mode", IsNullable = false)]
        public WeldMethod WeldMode { get; set; }

        /// <summary>焊接电流 A</summary>
        [Column(Name = "weld_current", IsNullable = true)]
        public double? WeldCurrent { get; set; }

        /// <summary>电弧电压 V</summary>
        [Column(Name = "weld_voltage", IsNullable = true)]
        public double? WeldVoltage { get; set; }

        /// <summary>焊接速度 mm/min</summary>
        [Column(Name = "weld_speed", IsNullable = true)]
        public double? WeldSpeed { get; set; }

        /// <summary>送丝速度 m/min</summary>
        [Column(Name = "wire_feed_speed", IsNullable = true)]
        public double? WireFeedSpeed { get; set; }

        /// <summary>焊丝直径 mm</summary>
        [Column(Name = "wire_diameter", IsNullable = true)]
        public double? WireDiameter { get; set; }

        /// <summary>保护气流量 L/min</summary>
        [Column(Name = "gas_flow", IsNullable = true)]
        public double? GasFlow { get; set; }

        /// <summary>保护气类型 Ar / CO2 / Ar+CO2</summary>
        [Column(Name = "gas_type", IsNullable = true, StringLength = 20)]
        public string GasType { get; set; }

        /// <summary>预热时间 ms</summary>
        [Column(Name = "pre_heat_time", IsNullable = true)]
        public double? PreHeatTime { get; set; }

        /// <summary>焊接时长 s</summary>
        [Column(Name = "weld_time", IsNullable = true)]
        public double? WeldTime { get; set; }

        /// <summary>滞后送气时间 s</summary>
        [Column(Name = "post_flow_time", IsNullable = true)]
        public double? PostFlowTime { get; set; }

        /// <summary>峰值电流 A（脉冲模式）</summary>
        [Column(Name = "peak_current", IsNullable = true)]
        public double? PeakCurrent { get; set; }

        /// <summary>基值电流 A（脉冲模式）</summary>
        [Column(Name = "base_current", IsNullable = true)]
        public double? BaseCurrent { get; set; }

        /// <summary>脉冲频率 Hz</summary>
        [Column(Name = "pulse_freq", IsNullable = true)]
        public double? PulseFreq { get; set; }

        /// <summary>脉冲占空比 %</summary>
        [Column(Name = "pulse_duty", IsNullable = true)]
        public double? PulseDuty { get; set; }

        /// <summary>弧长修正 %</summary>
        [Column(Name = "arc_length", IsNullable = true)]
        public double? ArcLength { get; set; }

        /// <summary>配方版本号，同编码可多版本共存</summary>
        [Column(Name = "version", IsNullable = false)]
        public int Version { get; set; }

        /// <summary>true 当前默认配方</summary>
        [Column(Name = "is_default", IsNullable = false)]
        public bool IsDefault { get; set; }

        /// <summary>配方状态（见 <see cref="RecipeStatus"/>）</summary>
        [Column(Name = "status", IsNullable = false)]
        public RecipeStatus Status { get; set; }

        [Column(Name = "creator", IsNullable = true, StringLength = 50)]
        public string Creator { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Column(Name = "update_time", IsNullable = true, StringLength = 19)]
        public string UpdateTime { get; set; }

        [Navigate(nameof(ProductId))]
        public Product Product { get; set; }

        [Navigate(nameof(DeviceId))]
        public Device Device { get; set; }

        /// <summary>一对多：配方私有的键值参数</summary>
        [Navigate(nameof(RecipeParam.RecipeId))]
        public List<RecipeParam> Params { get; set; }

        /// <summary>界面辅助：产品名称，不落库</summary>
        [Column(IsIgnore = true)]
        public string ProductName
        {
            get { return Product == null ? null : Product.ProductName; }
        }

        /// <summary>界面辅助：扩展参数条数，不落库</summary>
        [Column(IsIgnore = true)]
        public int ParamCount
        {
            get { return Params == null ? 0 : Params.Count; }
        }
    }
}
