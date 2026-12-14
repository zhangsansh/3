using FreeSql.DataAnnotations;
using System;

namespace Entity
{
    /// <summary>
    /// 输入监控事件日志（tb_monitor_input_log）：
    /// 记录输入点位/传感器在监控过程中的「状态翻转、通讯异常、页面操作」，
    /// 不做高频采样落库（500ms 一条会把 SQLite 写爆），只在变化时落一条。
    ///
    /// 与 tb_plc_point 的关系：PointId 指向 tb_plc_point.id；
    /// 点位名称 / 地址 / 数据类型在这里冗余一份，是为了点位被改配置或删除后，
    /// 历史日志仍能看懂「当时是哪一路信号、什么地址」。
    /// </summary>
    [Table(Name = "tb_monitor_input_log")]
    public class MonitorInputLog
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>点位主键（tb_plc_point.id）</summary>
        [Column(Name = "point_id", IsNullable = false)]
        public int PointId { get; set; }

        /// <summary>点位名称（冗余快照）</summary>
        [Column(Name = "point_name", IsNullable = true, StringLength = 50)]
        public string PointName { get; set; }

        /// <summary>点位标识（冗余快照）</summary>
        [Column(Name = "point_code", IsNullable = true, StringLength = 50)]
        public string PointCode { get; set; }

        /// <summary>可读地址，如 I0.0 / DB10.DBD0（冗余快照）</summary>
        [Column(Name = "address", IsNullable = true, StringLength = 50)]
        public string Address { get; set; }

        /// <summary>数据类型（见 <see cref="PlcDataType"/>）</summary>
        [Column(Name = "data_type", IsNullable = false)]
        public int DataType { get; set; }

        /// <summary>当时的显示值，如 "ON" / "182.30"</summary>
        [Column(Name = "value_text", IsNullable = true, StringLength = 50)]
        public string ValueText { get; set; }

        /// <summary>数字量是否导通；模拟量为"是否在正常范围内"</summary>
        [Column(Name = "is_on", IsNullable = false)]
        public bool IsOn { get; set; }

        /// <summary>事件类型（见 <see cref="MonitorEventType"/>）</summary>
        [Column(Name = "event_type", IsNullable = false)]
        public int EventType { get; set; }

        /// <summary>事件说明，如 "OFF → ON"</summary>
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

    /// <summary>
    /// 输入监控事件类型（tb_monitor_input_log.event_type）。
    /// 落库存整型，改值等于改数据字典，新增只能往后append。
    /// </summary>
    public enum MonitorEventType
    {
        /// <summary>页面打开（初始化查询完成）</summary>
        PageOpen = 1,

        /// <summary>点位状态翻转（OFF→ON / ON→OFF / 正常↔越限）</summary>
        ValueChanged = 2,

        /// <summary>读取异常（点位掉线、通讯失败）</summary>
        CommError = 3,

        /// <summary>人工操作（刷新、重新载入点位、导出）</summary>
        Operation = 4
    }
}
