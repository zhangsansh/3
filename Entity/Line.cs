using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 产线（tb_line）：车间下的物理产线，工位挂在产线上
    /// </summary>
    [Table(Name = "tb_line")]
    public class Line
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "line_code", IsNullable = false, StringLength = 30)]
        public string LineCode { get; set; }

        [Column(Name = "line_name", IsNullable = false, StringLength = 50)]
        public string LineName { get; set; }

        [Column(Name = "workshop", IsNullable = true, StringLength = 50)]
        public string Workshop { get; set; }

        /// <summary>true 启用，false 停用</summary>
        [Column(Name = "status", IsNullable = false)]
        public bool Status { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Navigate(nameof(Station.LineId))]
        public List<Station> Stations { get; set; }
    }
}
