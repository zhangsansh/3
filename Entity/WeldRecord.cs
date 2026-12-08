using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 焊接结果记录（tb_weld_record）：一次起弧-收弧 = 一条记录，质量追溯的核心数据。
    /// 产品/配方/工位均为冗余存储，保证配方改版后历史记录不"失真"
    /// </summary>
    [Table(Name = "tb_weld_record")]
    public class WeldRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "record_no", IsNullable = false, StringLength = 50)]
        public string RecordNo { get; set; }

        [Column(Name = "task_id", IsNullable = true)]
        public int TaskId { get; set; }

        [Column(Name = "product_id", IsNullable = true)]
        public int ProductId { get; set; }

        [Column(Name = "recipe_id", IsNullable = true)]
        public int RecipeId { get; set; }

        [Column(Name = "station_id", IsNullable = true)]
        public int StationId { get; set; }

        [Column(Name = "device_id", IsNullable = true)]
        public int DeviceId { get; set; }

        [Column(Name = "operator_id", IsNullable = true)]
        public int OperatorId { get; set; }

        [Column(Name = "batch_no", IsNullable = true, StringLength = 50)]
        public string BatchNo { get; set; }

        /// <summary>产品条码/序列号，单一追溯键</summary>
        [Column(Name = "serial_no", IsNullable = true, StringLength = 100)]
        public string SerialNo { get; set; }

        [Column(Name = "start_time", IsNullable = false, StringLength = 19)]
        public string StartTime { get; set; }

        [Column(Name = "end_time", IsNullable = true, StringLength = 19)]
        public string EndTime { get; set; }

        /// <summary>焊接时长 ms</summary>
        [Column(Name = "duration_ms", IsNullable = false)]
        public int DurationMs { get; set; }

        [Column(Name = "avg_current", IsNullable = true)]
        public double AvgCurrent { get; set; }

        [Column(Name = "max_current", IsNullable = true)]
        public double MaxCurrent { get; set; }

        [Column(Name = "min_current", IsNullable = true)]
        public double MinCurrent { get; set; }

        [Column(Name = "avg_voltage", IsNullable = true)]
        public double AvgVoltage { get; set; }

        [Column(Name = "avg_wire_speed", IsNullable = true)]
        public double AvgWireSpeed { get; set; }

        [Column(Name = "avg_weld_speed", IsNullable = true)]
        public double AvgWeldSpeed { get; set; }

        [Column(Name = "avg_gas_flow", IsNullable = true)]
        public double AvgGasFlow { get; set; }

        /// <summary>热输入 kJ/mm</summary>
        [Column(Name = "heat_input", IsNullable = true)]
        public double HeatInput { get; set; }

        [Column(Name = "curve_points", IsNullable = false)]
        public int CurvePoints { get; set; }

        /// <summary>焊接结果（见 <see cref="WeldResult"/>）</summary>
        [Column(Name = "result", IsNullable = false)]
        public WeldResult Result { get; set; }

        [Column(Name = "ng_code", IsNullable = true, StringLength = 50)]
        public string NgCode { get; set; }

        [Column(Name = "ng_desc", IsNullable = true, StringLength = 200)]
        public string NgDesc { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Navigate(nameof(TaskId))]
        public WeldTask Task { get; set; }

        [Navigate(nameof(ProductId))]
        public Product  Product { get; set; }

        [Navigate(nameof(RecipeId))]
        public Recipe Recipe { get; set; }

        [Navigate(nameof(StationId))]
        public Station Station { get; set; }

        [Navigate(nameof(DeviceId))]
        public Device Device { get; set; }

        [Navigate(nameof(OperatorId))]
        public User Operator { get; set; }

        /// <summary>一对多：本次焊接的过程曲线采样点</summary>
        [Navigate(nameof(WeldCurve.RecordId))]
        public List<WeldCurve> Curves { get; set; }
    }
}
