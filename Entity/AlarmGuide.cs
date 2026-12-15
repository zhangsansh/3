using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 报警处理说明（tb_alarm_guide）：报警导航页的知识库，一个报警码一行。
    /// 按「设备部位 PartName → 分类 Category → 报警码 AlarmCode」三级组织，
    /// 首次打开报警导航页时由 AlarmMap.json 的报警点自动播种，之后一直留在库里，
    /// 现场补充的处理步骤改库就能生效（页面点「重载映射表」重新读）。
    /// </summary>
    [Table(Name = "tb_alarm_guide")]
    public class AlarmGuide
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>报警码，与 tb_alarm.alarm_code、AlarmMap.json 的 code 一致（唯一）</summary>
        [Column(Name = "alarm_code", IsNullable = false, StringLength = 50)]
        public string AlarmCode { get; set; }

        /// <summary>报警名称</summary>
        [Column(Name = "alarm_name", IsNullable = false, StringLength = 100)]
        public string AlarmName { get; set; }

        /// <summary>一级分类：设备部位（焊接电源 / 送丝机构 / 冷却水路 / 气路 / 安全防护 …）</summary>
        [Column(Name = "part_name", IsNullable = false, StringLength = 50)]
        public string PartName { get; set; }

        /// <summary>二级分类：部位下的子系统 / 回路（可空，空则报警码直接挂在部位下）</summary>
        [Column(Name = "category", IsNullable = true, StringLength = 50)]
        public string Category { get; set; }

        /// <summary>报警等级（见 <see cref="AlarmSeverity"/>），与 tb_alarm 对齐</summary>
        [Column(Name = "alarm_level", IsNullable = false)]
        public int AlarmLevel { get; set; }

        /// <summary>报警来源（见 <see cref="AlarmSource"/>）</summary>
        [Column(Name = "alarm_source", IsNullable = false)]
        public int Source { get; set; }

        /// <summary>PLC 地址文本：DB101.DBX0.0 / DB101.DBW2（判定用地址）；数值型可写“上限 420 A”</summary>
        [Column(Name = "plc_address", IsNullable = true, StringLength = 100)]
        public string PlcAddress { get; set; }

        /// <summary>现象：现场能看到 / 听到的表现</summary>
        [Column(Name = "symptom", IsNullable = true, StringLength = 500)]
        public string Symptom { get; set; }

        /// <summary>可能原因（一行一条，页面按行加序号）</summary>
        [Column(Name = "cause", IsNullable = true, StringLength = 1000)]
        public string Cause { get; set; }

        /// <summary>处理步骤（一行一步）</summary>
        [Column(Name = "steps", IsNullable = true, StringLength = 2000)]
        public string Steps { get; set; }

        /// <summary>涉及备件</summary>
        [Column(Name = "spare_part", IsNullable = true, StringLength = 200)]
        public string SparePart { get; set; }

        /// <summary>安全注意（带电 / 高温 / 夹手 …）</summary>
        [Column(Name = "safety_note", IsNullable = true, StringLength = 500)]
        public string SafetyNote { get; set; }

        /// <summary>检索关键字，空格分隔，方便搜“水温”“气压”这种口语词</summary>
        [Column(Name = "keywords", IsNullable = true, StringLength = 200)]
        public string Keywords { get; set; }

        /// <summary>同部位内的排序号</summary>
        [Column(Name = "sort_no", IsNullable = false)]
        public int SortNo { get; set; }

        /// <summary>是否启用（停用后不在导航树里显示）</summary>
        [Column(Name = "enable", IsNullable = false)]
        public bool Enable { get; set; }

        [Column(Name = "update_time", IsNullable = true, StringLength = 19)]
        public string UpdateTime { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }
}
