using FreeSql.DataAnnotations;
using System;

namespace Entity
{
    /// <summary>
    /// 输出监控事件日志（tb_monitor_output_log）：
    /// 记录 PLC 输出点位 / 执行机构在监控过程中的「动作状态翻转、通讯异常、页面操作」。
    /// 与输入监控（tb_monitor_input_log）是两张表：输入看的是传感器与按钮，
    /// 输出看的是气缸、伺服、焊枪、送丝等执行机构到底动没动，排查时分开查更快。
    ///
    /// 落库策略与输入侧一致：不做高频采样，只在变化时写一条。
    /// </summary>
    [Table(Name = "tb_monitor_output_log")]
    public class MonitorOutputLog
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>点位主键（tb_plc_point.id）</summary>
        [Column(Name = "point_id", IsNullable = false)]
        public int PointId { get; set; }

        /// <summary>点位名称（冗余快照，点位改配置后历史仍可读）</summary>
        [Column(Name = "point_name", IsNullable = true, StringLength = 50)]
        public string PointName { get; set; }

        /// <summary>点位标识（冗余快照）</summary>
        [Column(Name = "point_code", IsNullable = true, StringLength = 50)]
        public string PointCode { get; set; }

        /// <summary>可读地址，如 Q0.0 / DB10.DBX2.1（冗余快照）</summary>
        [Column(Name = "address", IsNullable = true, StringLength = 50)]
        public string Address { get; set; }

        /// <summary>数据类型（见 <see cref="PlcDataType"/>）</summary>
        [Column(Name = "data_type", IsNullable = false)]
        public int DataType { get; set; }

        /// <summary>当时的显示值，如 "ON" / "1500"</summary>
        [Column(Name = "value_text", IsNullable = true, StringLength = 50)]
        public string ValueText { get; set; }

        /// <summary>数字量是否导通（执行机构是否在动作）；模拟量为"是否在正常范围内"</summary>
        [Column(Name = "is_on", IsNullable = false)]
        public bool IsOn { get; set; }

        /// <summary>事件类型（见 <see cref="MonitorEventType"/>，与输入侧共用）</summary>
        [Column(Name = "event_type", IsNullable = false)]
        public int EventType { get; set; }

        /// <summary>事件说明，如 "未动作 → 动作中"</summary>
        [Column(Name = "event_text", IsNullable = true, StringLength = 50)]
        public string EventText { get; set; }

        /// <summary>操作员（页面操作类事件记录登录人）</summary>
        [Column(Name = "operator_name", IsNullable = true, StringLength = 50)]
        public string OperatorName { get; set; }

        /// <summary>采样时间 yyyy-MM-dd HH:mm:ss（字符串，与项目其它表口径一致，便于 StartsWith 查当天）</summary>
        [Column(Name = "sample_time", IsNullable = false, StringLength = 19)]
        public string SampleTime { get; set; }

        /// <summary>备注</summary>
        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }
    }
}
