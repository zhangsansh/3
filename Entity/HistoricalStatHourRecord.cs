using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 历史统计按小时记录（tb_stat_hour_record）：一台设备一天 24 行，跨日期区间对比用同一张表。
    ///
    /// 一条记录描述“这一个小时里”：做了多少件、良品多少、OEE 多少、运行/停机多少分钟。
    /// 历史统计页按「机台 + 日期区间」把这张表整段取出来，
    ///   按天聚合成日汇总（产量、良率、OEE）用于柱状图 / 折线图 / 明细；
    ///   按小时保留原始粒度，用于右侧“某天逐小时”明细（白班 / 夜班分色）。
    /// 表不存在时页面自动建表；区间内某天没有数据时生成预设并写进来。
    ///
    /// 口径：
    ///   班次 0 = 白班 08:00-19:59，1 = 夜班 20:00-07:59（统计日期按自然日切分）；
    ///   OeePercent 由采集侧给出的小时 OEE，日 OEE 按产量加权平均；
    ///   良率 = 良品数 / 产量。
    /// </summary>
    [Table(Name = "tb_stat_hour_record")]
    public class HistoricalStatHourRecord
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

        /// <summary>本小时产量（件）</summary>
        [Column(Name = "output_qty", IsNullable = false)]
        public int OutputQty { get; set; }

        /// <summary>本小时良品数（件）</summary>
        [Column(Name = "good_qty", IsNullable = false)]
        public int GoodQty { get; set; }

        /// <summary>本小时 OEE（%），0~100</summary>
        [Column(Name = "oee_percent", IsNullable = true)]
        public double OeePercent { get; set; }

        /// <summary>本小时运行分钟</summary>
        [Column(Name = "run_minutes", IsNullable = true)]
        public int RunMinutes { get; set; }

        /// <summary>本小时停机分钟</summary>
        [Column(Name = "stop_minutes", IsNullable = true)]
        public int StopMinutes { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        /// <summary>是否白班（08:00-19:59）。用方法而不是属性，避免被 FreeSql 当成数据库列</summary>
        public bool IsDayShift()
        {
            return Shift == 0;
        }
    }
}
