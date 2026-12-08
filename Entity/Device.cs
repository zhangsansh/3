using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace Entity
{
    /// <summary>
    /// 焊接设备（tb_device）：焊机本体台账 + 通讯参数，一个设备可被多个工位复用
    /// </summary>
    [Table(Name = "tb_device")]
    public class Device
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "device_code", IsNullable = false, StringLength = 30)]
        public string DeviceCode { get; set; }

        [Column(Name = "device_name", IsNullable = false, StringLength = 50)]
        public string DeviceName { get; set; }

        /// <summary>焊机类型（见 <see cref="DeviceKind"/>）</summary>
        [Column(Name = "device_type", IsNullable = false)]
        public int DeviceType { get; set; }

        [Column(Name = "model", IsNullable = true, StringLength = 50)]
        public string Model { get; set; }

        [Column(Name = "brand", IsNullable = true, StringLength = 50)]
        public string Brand { get; set; }

        /// <summary>通讯协议（见 <see cref="LinkProtocol"/>）</summary>
        [Column(Name = "protocol", IsNullable = false)]
        public int Protocol { get; set; }

        /// <summary>S7 CPU 型号（见 <see cref="S7CpuType"/>），决定连接时的 CPU 类型参数</summary>
        [Column(Name = "cpu_type", IsNullable = false)]
        public int CpuType { get; set; }

        [Column(Name = "ip_address", IsNullable = true, StringLength = 50)]
        public string IpAddress { get; set; }

        [Column(Name = "port", IsNullable = true)]
        public int Port { get; set; }

        /// <summary>S7 机架号 Rack：S7-1200/1500 填 0</summary>
        [Column(Name = "rack_no", IsNullable = false)]
        public int RackNo { get; set; }

        /// <summary>S7 槽号 Slot：S7-1200/1500 填 1，S7-300 通常填 2</summary>
        [Column(Name = "slot_no", IsNullable = false)]
        public int SlotNo { get; set; }

        [Column(Name = "com_port", IsNullable = true, StringLength = 20)]
        public string  ComPort { get; set; }

        [Column(Name = "baud_rate", IsNullable = true)]
        public int BaudRate { get; set; }

        /// <summary>额定最大电流 A</summary>
        [Column(Name = "max_current", IsNullable = true)]
        public double MaxCurrent { get; set; }

        /// <summary>额定最大电压 V</summary>
        [Column(Name = "max_voltage", IsNullable = true)]
        public double MaxVoltage { get; set; }

        /// <summary>额定功率 kW</summary>
        [Column(Name = "rated_power", IsNullable = true)]
        public double RatedPower { get; set; }

        /// <summary>运行状态（见 <see cref="DeviceStatus"/>）</summary>
        [Column(Name = "status", IsNullable = false)]
        public int Status { get; set; }

        /// <summary>true 启用，false 停用</summary>
        [Column(Name = "enable", IsNullable = false)]
        public bool Enable { get; set; }

        [Column(Name = "install_date", IsNullable = true, StringLength = 10)]
        public string InstallDate { get; set; }

        [Column(Name = "last_maint_date", IsNullable = true, StringLength = 10)]
        public string LastMaintDate { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Navigate(nameof(Station.DeviceId))]
        public List<Station> Stations { get; set; }

        [Navigate(nameof(PlcPoint.DeviceId))]
        public List<PlcPoint> Points { get; set; }
    }
}
