using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 治具按小时统计记录（tb_fixture_hour_record）：一台设备的每套治具，一天 24 行。
    ///
    /// 一条记录描述“这一个小时里”：这套治具被用了多少次、累计（含历史）用了多少次、
    /// 寿命上限是多少、这小时间有没有停机维修。
    /// 寿命余量 = (寿命上限 - 累计使用) / 寿命上限，由页面计算，不落库，
    /// 这样调整寿命上限后不用回写历史记录。
    ///
    /// 口径：
    ///   班次 0 = 白班 08:00-19:59，1 = 夜班 20:00-07:59；
    ///   LifeUsedTotal 是“截止到本小时结束”的累计使用次数（含此前所有历史），
    ///   所以同一台设备同一天里，随着小时推进它是单调递增的。
    /// </summary>
    [Table(Name = "tb_fixture_hour_record")]
    public class FixtureHourRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>机台编码（tb_device.device_code）</summary>
        [Column(Name = "device_code", IsNullable = false, StringLength = 30)]
        public string DeviceCode { get; set; }

        /// <summary>治具编码</summary>
        [Column(Name = "fixture_code", IsNullable = false, StringLength = 30)]
        public string FixtureCode { get; set; }

        /// <summary>治具名称</summary>
        [Column(Name = "fixture_name", IsNullable = true, StringLength = 50)]
        public string FixtureName { get; set; }

        /// <summary>统计日期 yyyy-MM-dd（自然日）</summary>
        [Column(Name = "record_date", IsNullable = false, StringLength = 10)]
        public string RecordDate { get; set; }

        /// <summary>0~23 点</summary>
        [Column(Name = "hour_index", IsNullable = false)]
        public int HourIndex { get; set; }

        /// <summary>班次：0 白班 08:00-19:59，1 夜班 20:00-07:59</summary>
        [Column(Name = "shift", IsNullable = false)]
        public int Shift { get; set; }

        /// <summary>本小时使用次数</summary>
        [Column(Name = "use_count", IsNullable = false)]
        public int UseCount { get; set; }

        /// <summary>寿命上限（次）</summary>
        [Column(Name = "life_limit", IsNullable = false)]
        public int LifeLimit { get; set; }

        /// <summary>截止到本小时结束的累计使用次数（含历史）</summary>
        [Column(Name = "life_used_total", IsNullable = false)]
        public int LifeUsedTotal { get; set; }

        /// <summary>本小时是否发生停机维修</summary>
        [Column(Name = "is_repair_hour", IsNullable = false)]
        public bool IsRepairHour { get; set; }

        /// <summary>本小时维修停机分钟（无维修为 0）</summary>
        [Column(Name = "repair_minutes", IsNullable = true)]
        public int RepairMinutes { get; set; }

        /// <summary>备注（维修说明、寿命预警等）</summary>
        [Column(Name = "remark", IsNullable = true, StringLength = 100)]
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
