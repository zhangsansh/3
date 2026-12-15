using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 压力曲线采样点（tb_pressure_curve_point）：10 Hz 采集，一次压紧循环约 30~80 行。
    /// 只存逐点值，统计值留在 tb_pressure_curve，和 tb_weld_curve 的设计保持一致。
    /// </summary>
    [Table(Name = "tb_pressure_curve_point")]
    public class PressureCurvePoint
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>所属曲线头 Id（tb_pressure_curve.id）</summary>
        [Column(Name = "curve_id", IsNullable = false)]
        public int CurveId { get; set; }

        /// <summary>曲线内递增序号，从 0 开始</summary>
        [Column(Name = "seq_no", IsNullable = false)]
        public int SeqNo { get; set; }

        /// <summary>相对采集开始的毫秒数，曲线横轴直接用</summary>
        [Column(Name = "sample_time", IsNullable = false)]
        public int SampleTime { get; set; }

        /// <summary>实测压力 MPa</summary>
        [Column(Name = "pressure", IsNullable = false)]
        public double Pressure { get; set; }

        /// <summary>当时的压力设定值 MPa（PLC 可能中途改设定，所以逐点冗余）</summary>
        [Column(Name = "set_pressure", IsNullable = true)]
        public double SetPressure { get; set; }

        /// <summary>压力阶段：0 未知 / 1 加压 / 2 保压 / 3 泄压</summary>
        [Column(Name = "stage", IsNullable = false)]
        public int Stage { get; set; }
    }
}
