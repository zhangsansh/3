using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 焊接记录报表视图（v_weld_record）：tb_weld_record 联产品/配方/工位/设备/操作员，
    /// 列表页与导出直接绑定，不必再写多表 JOIN。
    /// DisableSyncStructure = true：视图由 Database\01_schema.sql 创建，CodeFirst 不参与建表
    /// </summary>
    [Table(Name = "v_weld_record", DisableSyncStructure = true)]
    public class VWeldRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = false)]
        public int Id { get; set; }

        [Column(Name = "record_no")]
        public string RecordNo { get; set; }

        [Column(Name = "task_id")]
        public int TaskId { get; set; }

        [Column(Name = "product_id")]
        public int ProductId { get; set; }

        [Column(Name = "product_code")]
        public string ProductCode { get; set; }

        [Column(Name = "product_name")]
        public string ProductName { get; set; }

        [Column(Name = "recipe_id")]
        public int RecipeId { get; set; }

        [Column(Name = "recipe_code")]
        public string RecipeCode { get; set; }

        [Column(Name = "recipe_name")]
        public string RecipeName { get; set; }

        [Column(Name = "station_id")]
        public int StationId { get; set; }

        [Column(Name = "station_name")]
        public string StationName { get; set; }

        [Column(Name = "device_id")]
        public int DeviceId { get; set; }

        [Column(Name = "device_name")]
        public string DeviceName { get; set; }

        [Column(Name = "operator_id")]
        public int OperatorId { get; set; }

        [Column(Name = "operator_name")]
        public string OperatorName { get; set; }

        [Column(Name = "batch_no")]
        public string BatchNo { get; set; }

        [Column(Name = "serial_no")]
        public string SerialNo { get; set; }

        [Column(Name = "start_time")]
        public string StartTime { get; set; }

        [Column(Name = "end_time")]
        public string EndTime { get; set; }

        [Column(Name = "duration_ms")]
        public int DurationMs { get; set; }

        [Column(Name = "avg_current")]
        public double AvgCurrent { get; set; }

        [Column(Name = "max_current")]
        public double MaxCurrent { get; set; }

        [Column(Name = "min_current")]
        public double MinCurrent { get; set; }

        [Column(Name = "avg_voltage")]
        public double AvgVoltage { get; set; }

        [Column(Name = "avg_weld_speed")]
        public double AvgWeldSpeed { get; set; }

        [Column(Name = "avg_gas_flow")]
        public double AvgGasFlow { get; set; }

        [Column(Name = "heat_input")]
        public double HeatInput { get; set; }

        /// <summary>焊接结果（见 <see cref="WeldResult"/>）</summary>
        [Column(Name = "result")]
        public WeldResult Result { get; set; }

        [Column(Name = "ng_code")]
        public string NgCode { get; set; }

        [Column(Name = "ng_desc")]
        public string NgDesc { get; set; }

        [Column(Name = "remark")]
        public string Remark { get; set; }

        [Column(Name = "create_time")]
        public string CreateTime { get; set; }
    }
}
