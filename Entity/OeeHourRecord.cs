using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// OEE 按小时记录（tb_oee_hour_record）：一条 = 某机台某一小时的计划时间、运行时间、停机时间、
    /// 节拍、产量与良品数，是 OEE 图表页的最小统计粒度。
    ///
    /// OEE 三个分项（都由原始字段算出来，页面里统一按下面的口径重算，避免存储值与原始数据不一致）：
    ///   时间开动率 A = 运行分钟 / 计划分钟；
    ///   性能开动率 P = 节拍秒 × 总产量 / (运行分钟 × 60)；
    ///   良品率     Q = 良品数 / 总产量；
    ///   综合 OEE   = A × P × Q。
    ///
    /// 表里另外冗余存了 A / P / Q / OEE 四个比率列，作用只是给报表、MES 上传这类
    /// “不想再算一遍”的场景直接取值，页面画图时不用它们。
    ///
    /// 口径：班次 0 = 白班 08:00-19:59，1 = 夜班 20:00-07:59；统计日期按自然日切分。
    /// </summary>
    [Table(Name = "tb_oee_hour_record")]
    public class OeeHourRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>机台编码（tb_device.device_code）</summary>
        [Column(Name = "device_code", IsNullable = false, StringLength = 30)]
        public string DeviceCode { get; set; }

        /// <summary>统计日期 yyyy-MM-dd（自然日）</summary>
        [Column(Name = "record_date", IsNullable = false, StringLength = 10)]
        public string RecordDate { get; set; }

        /// <summary>0~23 点</summary>
        [Column(Name = "hour_index", IsNullable = false)]
        public int HourIndex { get; set; }

        /// <summary>班次：0 白班 08:00-19:59，1 夜班 20:00-07:59</summary>
        [Column(Name = "shift", IsNullable = false)]
        public int Shift { get; set; }

        /// <summary>计划生产分钟（整点小时一般 60，交班/保养小时会少）</summary>
        [Column(Name = "plan_minutes", IsNullable = false)]
        public double PlanMinutes { get; set; }

        /// <summary>实际运行分钟（计划分钟 - 停机分钟）</summary>
        [Column(Name = "run_minutes", IsNullable = false)]
        public double RunMinutes { get; set; }

        /// <summary>停机分钟（故障、换型、等待物料等所有非计划停机之外的时间）</summary>
        [Column(Name = "downtime_minutes", IsNullable = true)]
        public double DowntimeMinutes { get; set; }

        /// <summary>理想节拍（秒/件），性能开动率的分母基准</summary>
        [Column(Name = "ideal_cycle_seconds", IsNullable = false)]
        public double IdealCycleSeconds { get; set; }

        /// <summary>总产量（件，含不良）</summary>
        [Column(Name = "total_count", IsNullable = false)]
        public int TotalCount { get; set; }

        /// <summary>良品数（件）</summary>
        [Column(Name = "good_count", IsNullable = false)]
        public int GoodCount { get; set; }

        /// <summary>时间开动率 0~1（存储快照，页面按原始字段重算）</summary>
        [Column(Name = "availability_rate", IsNullable = true)]
        public double Availability { get; set; }

        /// <summary>性能开动率 0~1（存储快照）</summary>
        [Column(Name = "performance_rate", IsNullable = true)]
        public double Performance { get; set; }

        /// <summary>良品率 0~1（存储快照）</summary>
        [Column(Name = "quality_rate", IsNullable = true)]
        public double Quality { get; set; }

        /// <summary>综合 OEE 0~1（存储快照）</summary>
        [Column(Name = "oee_rate", IsNullable = true)]
        public double Oee { get; set; }

        /// <summary>备注（停机原因说明等）</summary>
        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        /// <summary>是否白班（08:00-19:59）。用方法而不是属性，避免被 FreeSql 当成数据库列</summary>
        public bool IsDayShift()
        {
            return Shift == 0;
        }
    }
}
