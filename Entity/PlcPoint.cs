using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// PLC/采集点位（tb_plc_point）：把"电流在 DB10.DBD0"这类地址配置化，
    /// 换 PLC 只改数据，不改代码。唯一约束 (device_id, point_name)
    /// </summary>
    [Table(Name = "tb_plc_point")]
    public class PlcPoint
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "device_id", IsNullable = false)]
        public int DeviceId { get; set; }

        /// <summary>点位名称：焊接电流 / 起弧信号 …</summary>
        [Column(Name = "point_name", IsNullable = false, StringLength = 50)]
        public string PointName { get; set; }

        /// <summary>点位标识/变量名，采集代码里用它做键</summary>
        [Column(Name = "point_code", IsNullable = true, StringLength = 50)]
        public string PointCode { get; set; }

        /// <summary>所属区（见 <see cref="PlcArea"/>），S7 按区 + 偏移寻址</summary>
        [Column(Name = "area_type", IsNullable = false)]
        public int AreaType { get; set; }

        /// <summary>DB 块号，area_type = Db 时有效（如 DB10 → 10）</summary>
        [Column(Name = "db_no", IsNullable = false)]
        public int DbNo { get; set; }

        /// <summary>字节偏移，DB10.DBD8 里的 8</summary>
        [Column(Name = "byte_offset", IsNullable = false)]
        public int ByteOffset { get; set; }

        /// <summary>位偏移 0~7，仅 Bool 使用（DB10.DBX40.3 里的 3）</summary>
        [Column(Name = "bit_offset", IsNullable = false)]
        public int BitOffset { get; set; }

        /// <summary>可读地址（界面展示、人工核对用）：DB10.DBD0 / M10.1 / I0.0</summary>
        [Column(Name = "address", IsNullable = true, StringLength = 50)]
        public string Address { get; set; }

        /// <summary>数据类型（见 <see cref="PlcDataType"/>，按 S7 类型命名）</summary>
        [Column(Name = "data_type", IsNullable = false)]
        public int DataType { get; set; }

        /// <summary>读写属性（见 <see cref="PointAccess"/>）</summary>
        [Column(Name = "read_write", IsNullable = false)]
        public int ReadWrite { get; set; }

        [Column(Name = "unit", IsNullable = true, StringLength = 20)]
        public string Unit { get; set; }

        /// <summary>工程量 = 原始值 × scale_factor + offset_value</summary>
        [Column(Name = "scale_factor", IsNullable = false)]
        public double ScaleFactor { get; set; }

        [Column(Name = "offset_value", IsNullable = false)]
        public double OffsetValue { get; set; }

        /// <summary>分组：焊接参数 / 状态 / 报警</summary>
        [Column(Name = "group_name", IsNullable = true, StringLength = 20)]
        public string GroupName { get; set; }

        /// <summary>true 启用，false 停用</summary>
        [Column(Name = "enable", IsNullable = false)]
        public bool Enable { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        //[Navigate(nameof(DeviceId))]
        //public Device Device { get; set; }

        ///// <summary>由区/偏移拼出的 S7 绝对地址，程序里下发、读取都用它，避免再解析 address 字符串</summary>
        //[Column(IsIgnore = true)]
        //public string S7Address
        //{
        //    get
        //    {
        //        switch (AreaType)
        //        {
        //            case PlcArea.Db:
        //                if (DataType == PlcDataType.Bool) return "DB" + DbNo + ".DBX" + ByteOffset + "." + BitOffset;
        //                if (DataType == PlcDataType.Byte) return "DB" + DbNo + ".DBB" + ByteOffset;
        //                if (DataType == PlcDataType.Int16 || DataType == PlcDataType.Word) return "DB" + DbNo + ".DBW" + ByteOffset;
        //                return "DB" + DbNo + ".DBD" + ByteOffset;   // DInt / DWord / Real / LReal / string
        //            case PlcArea.Merker:
        //                if (DataType == PlcDataType.Bool) return "M" + ByteOffset + "." + BitOffset;
        //                if (DataType == PlcDataType.Byte) return "MB" + ByteOffset;
        //                if (DataType == PlcDataType.Int16 || DataType == PlcDataType.Word) return "MW" + ByteOffset;
        //                return "MD" + ByteOffset;
        //            case PlcArea.Input:
        //                if (DataType == PlcDataType.Bool) return "I" + ByteOffset + "." + BitOffset;
        //                if (DataType == PlcDataType.Byte) return "IB" + ByteOffset;
        //                if (DataType == PlcDataType.Int16 || DataType == PlcDataType.Word) return "IW" + ByteOffset;
        //                return "ID" + ByteOffset;
        //            case PlcArea.Output:
        //                if (DataType == PlcDataType.Bool) return "Q" + ByteOffset + "." + BitOffset;
        //                if (DataType == PlcDataType.Byte) return "QB" + ByteOffset;
        //                if (DataType == PlcDataType.Int16 || DataType == PlcDataType.Word) return "QW" + ByteOffset;
        //                return "QD" + ByteOffset;
        //            default:
        //                return Address;
        //        }
        //    }
        //}

        ///// <summary>该点位占用的字节数，做 DB 连续块读取时用来算区间长度</summary>
        //[Column(IsIgnore = true)]
        //public int ByteLength
        //{
        //    get
        //    {
        //        switch (DataType)
        //        {
        //            case PlcDataType.Bool:
        //            case PlcDataType.Byte: return 1;
        //            case PlcDataType.Int16:
        //            case PlcDataType.Word: return 2;
        //            case PlcDataType.Float:
        //            case PlcDataType.Int32:
        //            case PlcDataType.DWord: return 4;
        //            case PlcDataType.Double: return 8;
        //            default: return 16;   // string 按 16 字节估，实际长度建表时按 PLC 组态填写
        //        }
        //    }
        //}
    }
}
