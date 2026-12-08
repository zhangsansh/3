using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 工位（tb_station）：产线 × 设备 的落地点，记录与工单一律按工位归属
    /// </summary>
    [Table(Name = "tb_station")]
    public class Station
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "station_code", IsNullable = false, StringLength = 30)]
        public string StationCode { get; set; }

        [Column(Name = "station_name", IsNullable = false, StringLength = 50)]
        public string StationName { get; set; }

        [Column(Name = "line_id", IsNullable = true)]
        public int? LineId { get; set; }

        [Column(Name = "device_id", IsNullable = true)]
        public int? DeviceId { get; set; }

        /// <summary>物理位号，如 A-01</summary>
        [Column(Name = "position_no", IsNullable = true, StringLength = 30)]
        public string PositionNo { get; set; }

        /// <summary>true 启用，false 停用</summary>
        [Column(Name = "status", IsNullable = false)]
        public bool Status { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Navigate(nameof(LineId))]
        public Line Line { get; set; }

        [Navigate(nameof(DeviceId))]
        public Device Device { get; set; }

        /// <summary>界面辅助：产线名称，不落库</summary>
        [Column(IsIgnore = true)]
        public string LineName
        {
            get { return Line == null ? null : Line.LineName; }
        }

        /// <summary>界面辅助：设备名称，不落库</summary>
        [Column(IsIgnore = true)]
        public string DeviceName
        {
            get { return Device == null ? null : Device.DeviceName; }
        }
    }
}
