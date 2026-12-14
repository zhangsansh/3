using FreeSql.DataAnnotations;
using System;

namespace Entity
{
    /// <summary>
    /// 节能统计按小时记录（tb_energy_saving_record）：一台设备一天 24 行。
    ///
    /// 一条记录描述“这一个小时里”：待机多久、待机耗了多少电、总共耗电多少、耗气多少、
    /// 以及这一小时主要启用了哪项节能措施、因此省下多少电。
    /// 节能统计页按机台 + 日期取这张表；表不存在时会自动建表，
    /// 当天没有数据时页面会生成一套预设数据写进来，方便演示与联调。
    ///
    /// 口径说明：
    ///   班次 0 = 白班 08:00-19:59，1 = 夜班 20:00-07:59；
    ///   elec_kwh 已包含 standby_power_kwh（待机耗电是总电耗的一部分）；
    ///   save_kwh 是相对“不做措施”的基准估算出来的节省电量，用于算节能率。
    /// </summary>
    [Table(Name = "tb_energy_saving_record")]
    public class EnergySavingHourRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>机台编码（tb_device.device_code）</summary>
        [Column(Name = "device_code", IsNullable = false, StringLength = 30)]
        public string DeviceCode { get; set; }

        /// <summary>机台名称，冗余一份便于报表直接显示</summary>
        [Column(Name = "device_name", IsNullable = true, StringLength = 50)]
        public string DeviceName { get; set; }

        /// <summary>统计日期 yyyy-MM-dd（自然日，夜班 00:00-07:59 也记在当天）</summary>
        [Column(Name = "record_date", IsNullable = false, StringLength = 10)]
        public string RecordDate { get; set; }

        /// <summary>0~23 点</summary>
        [Column(Name = "hour_index", IsNullable = false)]
        public int HourIndex { get; set; }

        /// <summary>班次：0 白班 08:00-19:59，1 夜班 20:00-07:59</summary>
        [Column(Name = "shift", IsNullable = false)]
        public int Shift { get; set; }

        /// <summary>本小时待机时长（分钟）</summary>
        [Column(Name = "standby_minutes", IsNullable = true)]
        public double StandbyMinutes { get; set; }

        /// <summary>本小时待机耗电（kWh）</summary>
        [Column(Name = "standby_power_kwh", IsNullable = true)]
        public double StandbyPowerKwh { get; set; }

        /// <summary>本小时总电耗（kWh，含待机耗电）</summary>
        [Column(Name = "elec_kwh", IsNullable = true)]
        public double ElecKwh { get; set; }

        /// <summary>本小时压缩空气消耗（m³）</summary>
        [Column(Name = "air_m3", IsNullable = true)]
        public double AirM3 { get; set; }

        /// <summary>本小时节能措施带来的节省电量（kWh）</summary>
        [Column(Name = "save_kwh", IsNullable = true)]
        public double SaveKwh { get; set; }

        /// <summary>主要节能措施代码，空字符串表示本小时未启用措施</summary>
        [Column(Name = "measure_code", IsNullable = true, StringLength = 30)]
        public string MeasureCode { get; set; }

        /// <summary>主要节能措施名称，空字符串表示本小时未启用措施</summary>
        [Column(Name = "measure_name", IsNullable = true, StringLength = 50)]
        public string MeasureName { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        /// <summary>是否白班（08:00-19:59）。用方法而不是属性，避免被 FreeSql 当成数据库列</summary>
        public bool IsDayShift()
        {
            return Shift == 0;
        }
    }
}
