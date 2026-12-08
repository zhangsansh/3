using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace Entity
{
    /// <summary>
    /// 报警记录（tb_alarm）：触发-恢复-确认的闭环，一次报警一行
    /// </summary>
    [Table(Name = "tb_alarm")]
    public class Alarm
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "alarm_code", IsNullable = false, StringLength = 50)]
        public string AlarmCode { get; set; }

        [Column(Name = "alarm_name", IsNullable = false, StringLength = 100)]
        public string AlarmName { get; set; }

        /// <summary>报警等级（见 <see cref="AlarmSeverity"/>）</summary>
        [Column(Name = "alarm_level", IsNullable = false)]
        public int AlarmLevel { get; set; }

        /// <summary>报警来源（见 <see cref="AlarmSource"/>）</summary>
        [Column(Name = "alarm_source", IsNullable = false)]
        public int Source { get; set; }

        [Column(Name = "device_id", IsNullable = true)]
        public int DeviceId { get; set; }

        [Column(Name = "station_id", IsNullable = true)]
        public int StationId { get; set; }

        [Column(Name = "alarm_time", IsNullable = false, StringLength = 19)]
        public string AlarmTime { get; set; }

        [Column(Name = "recover_time", IsNullable = true, StringLength = 19)]
        public string RecoverTime { get; set; }

        /// <summary>持续时长 秒</summary>
        [Column(Name = "duration_sec", IsNullable = false)]
        public int DurationSec { get; set; }

        /// <summary>处理状态（见 <see cref="AlarmStatus"/>）</summary>
        [Column(Name = "status", IsNullable = false)]
        public int Status { get; set; }

        [Column(Name = "confirm_user", IsNullable = true, StringLength = 50)]
        public string ConfirmUser { get; set; }

        [Column(Name = "confirm_time", IsNullable = true, StringLength = 19)]
        public string ConfirmTime { get; set; }

        [Column(Name = "description", IsNullable = true, StringLength = 500)]
        public string Description { get; set; }

        [Column(Name = "handle_method", IsNullable = true, StringLength = 500)]
        public string HandleMethod { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        //[Navigate(nameof(DeviceId))]
        //public Device Device { get; set; }

        //[Navigate(nameof(StationId))]
        //public Station Station { get; set; }
    }
}
