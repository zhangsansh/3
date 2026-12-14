using FreeSql.DataAnnotations;
using System;

namespace Entity
{
    /// <summary>
    /// 视觉检测 CPK 统计（tb_vision_cpk_record）：一条记录 = 某机台某一小时、某个检测项的尺寸统计。
    ///
    /// 为什么存“小时的均值 / 标准差”，而不是每次检测的原始尺寸：
    ///   - 视觉相机一个节拍测几件，一天下来单机台就是几万条原始值，全存进 SQLite 后
    ///     统计页每开一次都要扫几万行；这里在采集侧把一小时的测量值滚成一行（均值+标准差+样本数），
    ///     统计页一次只查 24 行，CPK 用合并标准差还原，精度足够做能力分析；
    ///   - 回溯单件尺寸仍走视觉原始记录表，本表只服务统计与看板。
    ///
    /// 口径（全项目统一，与时间统计一致）：
    ///   - 白班 08:00-19:59，夜班 20:00-07:59，按自然日切分；
    ///   - CPK = min(USL-μ, μ-LSL) / (3σ)，Cp = (USL-LSL) / (6σ)；
    ///   - σ 用各小时标准差的合并值（组内变差），不含小时之间均值漂移，这才是“过程能力”。
    /// </summary>
    [Table(Name = "tb_vision_cpk_record")]
    public class VisionCpkHourRecord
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

        /// <summary>检测项名称（焊缝宽度 / 焊缝余高 / 焊偏量 …），同一页面按检测项分开统计</summary>
        [Column(Name = "item_name", IsNullable = false, StringLength = 50)]
        public string ItemName { get; set; }

        /// <summary>单位（mm / ° …），只用于界面显示</summary>
        [Column(Name = "unit", IsNullable = true, StringLength = 10)]
        public string Unit { get; set; }

        /// <summary>本小时有效测量件数（判空、越界的件不计入）</summary>
        [Column(Name = "sample_count", IsNullable = false)]
        public int SampleCount { get; set; }

        /// <summary>本小时测量值均值</summary>
        [Column(Name = "mean_value", IsNullable = false)]
        public double MeanValue { get; set; }

        /// <summary>本小时测量值标准差（样本标准差，分母 n-1；n&lt;2 时记 0）</summary>
        [Column(Name = "std_dev", IsNullable = false)]
        public double StdDev { get; set; }

        /// <summary>本小时最小值（画分布图、看偏倚用）</summary>
        [Column(Name = "min_value", IsNullable = false)]
        public double MinValue { get; set; }

        /// <summary>本小时最大值</summary>
        [Column(Name = "max_value", IsNullable = false)]
        public double MaxValue { get; set; }

        /// <summary>目标值（图纸中心值）</summary>
        [Column(Name = "target_value", IsNullable = false)]
        public double TargetValue { get; set; }

        /// <summary>规格上限 USL</summary>
        [Column(Name = "upper_limit", IsNullable = false)]
        public double UpperLimit { get; set; }

        /// <summary>规格下限 LSL</summary>
        [Column(Name = "lower_limit", IsNullable = false)]
        public double LowerLimit { get; set; }

        /// <summary>本小时超出规格的件数（&lt;LSL 或 &gt;USL）</summary>
        [Column(Name = "out_of_spec_count", IsNullable = false)]
        public int OutOfSpecCount { get; set; }

        /// <summary>本小时 Cp（按本小时 σ 算，只做趋势参考）</summary>
        [Column(Name = "cp", IsNullable = false)]
        public double Cp { get; set; }

        /// <summary>本小时 Cpk（按本小时 σ 算，只做趋势参考）</summary>
        [Column(Name = "cpk", IsNullable = false)]
        public double Cpk { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        /// <summary>是否白班小时（08:00-19:59）。写成方法，避免被 FreeSql 当成列</summary>
        public bool IsDayShift()
        {
            return HourIndex >= 8 && HourIndex <= 19;
        }

        /// <summary>公差带宽度（USL - LSL），画分布图定坐标范围用</summary>
        public double Tolerance()
        {
            return UpperLimit - LowerLimit;
        }

        /// <summary>本小时是否出现超差件</summary>
        public bool HasOutOfSpec()
        {
            return OutOfSpecCount > 0;
        }
    }
}
