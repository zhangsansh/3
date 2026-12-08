using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 焊接过程曲线采样点（tb_weld_curve）：按 record_id 级联删除的明细表。
    /// 10 Hz × 3.5 s ≈ 35 行/件，只存采样值，统计值留在 tb_weld_record
    /// </summary>
    [Table(Name = "tb_weld_curve")]
    public class WeldCurve
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "record_id", IsNullable = false)]
        public int RecordId { get; set; }

        /// <summary>同一条记录内递增的采样序号</summary>
        [Column(Name = "seq_no", IsNullable = false)]
        public int SeqNo { get; set; }

        /// <summary>相对起弧时刻的毫秒数，便于曲线横轴直接用</summary>
        [Column(Name = "sample_time", IsNullable = false)]
        public int SampleTime { get; set; }

        [Column(Name = "weld_current", IsNullable = true)]
        public double WeldCurrent { get; set; }

        [Column(Name = "weld_voltage", IsNullable = true)]
        public double WeldVoltage { get; set; }

        [Column(Name = "wire_feed_speed", IsNullable = true)]
        public double WireFeedSpeed { get; set; }

        [Column(Name = "weld_speed", IsNullable = true)]
        public double WeldSpeed { get; set; }

        [Column(Name = "gas_flow", IsNullable = true)]
        public double GasFlow { get; set; }

        /// <summary>多对一：所属焊接记录</summary>
        [Navigate(nameof(RecordId))]
        public WeldRecord Record { get; set; }
    }
}
