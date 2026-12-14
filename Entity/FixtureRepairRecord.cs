using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 治具维修记录（tb_fixture_repair_record）：一次维修一行。
    ///
    /// 与按小时的 FixtureHourRecord 是两张表：
    ///   - 小时表回答“每小时用了多少次、寿命还剩多少”；
    ///   - 维修表回答“什么时候修过、修了什么、停了多久、花了多少”，一天可能没有、也可能有几次。
    /// 页面右侧的维修记录列表就查这张表，按机台 + 日期 + 班次过滤。
    /// </summary>
    [Table(Name = "tb_fixture_repair_record")]
    public class FixtureRepairRecord
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>机台编码</summary>
        [Column(Name = "device_code", IsNullable = false, StringLength = 30)]
        public string DeviceCode { get; set; }

        /// <summary>治具编码</summary>
        [Column(Name = "fixture_code", IsNullable = false, StringLength = 30)]
        public string FixtureCode { get; set; }

        /// <summary>治具名称</summary>
        [Column(Name = "fixture_name", IsNullable = true, StringLength = 50)]
        public string FixtureName { get; set; }

        /// <summary>统计日期 yyyy-MM-dd（和小时表同一天，便于按日期一次查全）</summary>
        [Column(Name = "record_date", IsNullable = false, StringLength = 10)]
        public string RecordDate { get; set; }

        /// <summary>维修发生时间 yyyy-MM-dd HH:mm:ss</summary>
        [Column(Name = "repair_time", IsNullable = false, StringLength = 19)]
        public string RepairTime { get; set; }

        /// <summary>维修类型：更换定位销 / 更换电极 / 清洁保养 / 更换弹簧 等</summary>
        [Column(Name = "repair_type", IsNullable = true, StringLength = 30)]
        public string RepairType { get; set; }

        /// <summary>停机分钟</summary>
        [Column(Name = "downtime_minutes", IsNullable = true)]
        public int DowntimeMinutes { get; set; }

        /// <summary>维修费用（元）</summary>
        [Column(Name = "cost", IsNullable = true)]
        public double Cost { get; set; }

        /// <summary>备注</summary>
        [Column(Name = "remark", IsNullable = true, StringLength = 100)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }
}
