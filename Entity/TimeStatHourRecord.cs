using FreeSql.DataAnnotations;
using System;

namespace Entity
{
    /// <summary>
    /// 设备时间统计（tb_time_stat_record）：一条记录 = 某机台某一小时的运行 / 待机 / 故障时长。
    ///
    /// 为什么按小时存：
    ///   - 上位机每分钟都在读设备状态（PLC 运行/待机/故障位），按分钟存一年就是 3000 万行；
    ///     这里在采集侧滚成一个小时一行，统计页一次只查一天 24 行，很快；
    ///   - 三个时长之和等于计划时长（planned_minutes，通常 60），
    ///     停机原因拆分只看这两列（待机 = 无订单/待料/预热，故障 = 报警/气缸/伺服）。
    ///
    /// 口径（全项目统一）：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59，按自然日切分；
    ///   - 运行率 = 运行分钟 / 计划分钟（不把待机和故障当“运行”），目标 85%。
    /// </summary>
    [Table(Name = "tb_time_stat_record")]
    public class TimeStatHourRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>机台编号（与 tb_device.device_code 对应，冗余存，避免联表）</summary>
        [Column(Name = "device_code", IsNullable = false, StringLength = 50)]
        public string DeviceCode { get; set; }

        /// <summary>统计日期 yyyy-MM-dd（定长字符串，区间过滤直接比大小）</summary>
        [Column(Name = "record_date", IsNullable = false, StringLength = 10)]
        public string RecordDate { get; set; }

        /// <summary>小时序号 0~23</summary>
        [Column(Name = "hour_index", IsNullable = false)]
        public int HourIndex { get; set; }

        /// <summary>班次：0 白班，1 夜班</summary>
        [Column(Name = "shift", IsNullable = false)]
        public int Shift { get; set; }

        /// <summary>计划生产分钟（一般 60，交接班会少）</summary>
        [Column(Name = "planned_minutes", IsNullable = false)]
        public int PlannedMinutes { get; set; }

        /// <summary>运行分钟</summary>
        [Column(Name = "run_minutes", IsNullable = false)]
        public int RunMinutes { get; set; }

        /// <summary>待机分钟（无订单、待料、预热、换型）</summary>
        [Column(Name = "standby_minutes", IsNullable = false)]
        public int StandbyMinutes { get; set; }

        /// <summary>故障分钟（报警、气缸、伺服等停机）</summary>
        [Column(Name = "fault_minutes", IsNullable = false)]
        public int FaultMinutes { get; set; }

        /// <summary>本小时待机次数</summary>
        [Column(Name = "standby_count", IsNullable = false)]
        public int StandbyCount { get; set; }

        /// <summary>本小时故障次数</summary>
        [Column(Name = "fault_count", IsNullable = false)]
        public int FaultCount { get; set; }

        /// <summary>主要故障代码（这一小时里最长的那个报警号）</summary>
        [Column(Name = "fault_code", IsNullable = true, StringLength = 50)]
        public string FaultCode { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        /// <summary>是否白班小时（08:00-19:59）。写成方法，避免被 FreeSql 当成列</summary>
        public bool IsDayShift()
        {
            return HourIndex >= 8 && HourIndex <= 19;
        }

        /// <summary>本小时已统计的分钟数（三个时长之和，用来防除零）</summary>
        public int UsedMinutes()
        {
            return RunMinutes + StandbyMinutes + FaultMinutes;
        }

        /// <summary>运行率（0~1），分母用计划分钟</summary>
        public double Utilization()
        {
            int planned = PlannedMinutes > 0 ? PlannedMinutes : UsedMinutes();
            if (planned <= 0) return 0;

            double value = RunMinutes / (double)planned;
            if (value < 0) return 0;
            if (value > 1) return 1;

            return value;
        }
    }
}
