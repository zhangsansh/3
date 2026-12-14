using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 抛料统计按小时记录（tb_material_scrap_record）：抛料明细的最小粒度，一条 = 某一小时里
    /// “某物料因某原因抛了 N 件”。
    ///
    /// 抛料统计页按「机台 + 日期」把当天记录整段取出来，再做三种聚合：
    ///   按原因（CauseCode / CauseName）→ 原因占比饼图；
    ///   按物料（MaterialCode / MaterialName）→ 物料 TOP 横向柱状图；
    ///   按小时 + 班次（HourIndex / Shift）→ 24 小时抛料趋势柱状图；
    /// 明细网格保留 MaterialCode + CauseCode 维度的原始行。
    ///
    /// 口径：
    ///   班次 0 = 白班 08:00-19:59，1 = 夜班 20:00-07:59（统计日期按自然日切分）；
    ///   ScrapQty = 抛料件数，ScrapWeight = 折合重量（kg），
    ///   一条记录只对应一个物料 + 一个原因，避免统计时再去拆字段。
    /// </summary>
    [Table(Name = "tb_material_scrap_record")]
    public class MaterialScrapHourRecord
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

        /// <summary>物料编码</summary>
        [Column(Name = "material_code", IsNullable = false, StringLength = 30)]
        public string MaterialCode { get; set; }

        /// <summary>物料名称</summary>
        [Column(Name = "material_name", IsNullable = true, StringLength = 60)]
        public string MaterialName { get; set; }

        /// <summary>抛料原因编码</summary>
        [Column(Name = "cause_code", IsNullable = false, StringLength = 30)]
        public string CauseCode { get; set; }

        /// <summary>抛料原因名称</summary>
        [Column(Name = "cause_name", IsNullable = true, StringLength = 60)]
        public string CauseName { get; set; }

        /// <summary>抛料件数</summary>
        [Column(Name = "scrap_qty", IsNullable = false)]
        public int ScrapQty { get; set; }

        /// <summary>折合重量（kg）</summary>
        [Column(Name = "scrap_weight", IsNullable = true)]
        public double ScrapWeight { get; set; }

        /// <summary>备注（可为空，导出时带出）</summary>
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
