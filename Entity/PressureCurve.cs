using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 焊接压力曲线会话（tb_pressure_curve）：一次压紧循环 = 一条曲线头，
    /// 逐点数据在 tb_pressure_curve_point 里按 curve_id 归集，与 tb_weld_record/tb_weld_curve 同一套结构。
    /// 实时曲线只在前端内存里滚动，点「停止并保存」或压紧循环结束时才落这一行 + 明细。
    /// </summary>
    [Table(Name = "tb_pressure_curve")]
    public class PressureCurve
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>曲线号：P + 开始采集时间，列表里展示与对比都用它</summary>
        [Column(Name = "curve_no", IsNullable = false, StringLength = 40)]
        public string CurveNo { get; set; }

        [Column(Name = "device_id", IsNullable = true)]
        public int DeviceId { get; set; }

        /// <summary>关联的焊接记录 Id，0 表示未关联（手动采集或压紧早于记录创建）</summary>
        [Column(Name = "record_id", IsNullable = true)]
        public int RecordId { get; set; }

        [Column(Name = "start_time", IsNullable = false, StringLength = 19)]
        public string StartTime { get; set; }

        [Column(Name = "end_time", IsNullable = true, StringLength = 19)]
        public string EndTime { get; set; }

        /// <summary>曲线总时长 ms（= 最后一点 sample_time）</summary>
        [Column(Name = "duration_ms", IsNullable = false)]
        public int DurationMs { get; set; }

        [Column(Name = "sample_count", IsNullable = false)]
        public int SampleCount { get; set; }

        /// <summary>当次 PLC 下发的压力设定值 MPa</summary>
        [Column(Name = "set_pressure", IsNullable = true)]
        public double SetPressure { get; set; }

        [Column(Name = "max_pressure", IsNullable = true)]
        public double MaxPressure { get; set; }

        [Column(Name = "min_pressure", IsNullable = true)]
        public double MinPressure { get; set; }

        [Column(Name = "avg_pressure", IsNullable = true)]
        public double AvgPressure { get; set; }

        /// <summary>保压阶段超出“设定值 ±10%”的采样点数（加压/泄压过程不计）</summary>
        [Column(Name = "over_limit_count", IsNullable = false)]
        public int OverLimitCount { get; set; }

        /// <summary>判定：1 合格 / 2 超限（见 PressureCurveResult）</summary>
        [Column(Name = "result", IsNullable = false)]
        public int Result { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }

    /// <summary>压力曲线判定结果（tb_pressure_curve.result）</summary>
    public static class PressureCurveResult
    {
        /// <summary>合格：全部采样点都在设定值 ±10% 内</summary>
        public const int Ok = 1;

        /// <summary>超限：存在采样点越界</summary>
        public const int OverLimit = 2;
    }
}
