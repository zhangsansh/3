using System;
using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 机台组件模块（tb_part）：焊枪、送丝机构、导电嘴、气路水路、电缆等
    /// 易损件/关键部件的台账，带品牌型号、PLC 计数地址与寿命设置。
    ///
    /// 寿命逻辑：已用计数优先取 PLC 实时读数（ReadValue），没有配置地址时用本表的 used_count；
    /// 剩余 = service_life - 已用；剩余 ≤ 0 视为“需更换”，剩余 ≤ 10% 视为“临近更换”。
    /// 更换时把 last_change_time 更新为当天，并把计数清零（可同时写 PLC）。
    /// </summary>
    [Table(Name = "tb_part")]
    public class Part
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>所属设备（tb_device.id），0 表示未绑定</summary>
        [Column(Name = "device_id", IsNullable = true)]
        public int DeviceId { get; set; }

        /// <summary>模块编码，如 GUN-01 / NOZ-01，用于现场标识</summary>
        [Column(Name = "module_code", IsNullable = true, StringLength = 50)]
        public string ModuleCode { get; set; }

        /// <summary>模块名称，如 焊枪总成、导电嘴</summary>
        [Column(Name = "module_name", IsNullable = false, StringLength = 100)]
        public string ModuleName { get; set; }

        /// <summary>模块类型：焊枪 / 送丝机构 / 易损件 / 气路 / 水路 / 电气 / 机器人 / 其他</summary>
        [Column(Name = "module_type", IsNullable = true, StringLength = 30)]
        public string ModuleType { get; set; }

        /// <summary>品牌，如 松下、福尼斯、宾采尔、SMC</summary>
        [Column(Name = "brand", IsNullable = true, StringLength = 50)]
        public string Brand { get; set; }

        /// <summary>型号</summary>
        [Column(Name = "model", IsNullable = true, StringLength = 60)]
        public string Model { get; set; }

        /// <summary>规格参数，如 350A / φ1.2 / 0~20L/min</summary>
        [Column(Name = "spec", IsNullable = true, StringLength = 100)]
        public string Spec { get; set; }

        /// <summary>序列号 / 出厂编号</summary>
        [Column(Name = "serial_no", IsNullable = true, StringLength = 50)]
        public string SerialNo { get; set; }

        /// <summary>安装位置，如 机器人 J6 法兰 / 送丝机前</summary>
        [Column(Name = "position", IsNullable = true, StringLength = 50)]
        public string Position { get; set; }

        /// <summary>PLC 计数地址：DB101.DBW30 / DB101.DBD4 / DB101.DBX0.1 …</summary>
        [Column(Name = "plc_address", IsNullable = true, StringLength = 50)]
        public string PlcAddress { get; set; }

        /// <summary>PLC 数据类型（见 <see cref="PlcDataType"/>）</summary>
        [Column(Name = "data_type", IsNullable = true)]
        public int DataType { get; set; }

        /// <summary>读写属性（见 <see cref="PointAccess"/>）</summary>
        [Column(Name = "read_write", IsNullable = true)]
        public int ReadWrite { get; set; }

        /// <summary>计数单位：次 / 小时 / km / 米</summary>
        [Column(Name = "unit", IsNullable = true, StringLength = 20)]
        public string Unit { get; set; }

        /// <summary>工程量换算系数：显示 = 原始 × 系数 + 偏移</summary>
        [Column(Name = "scale_factor", IsNullable = true)]
        public double ScaleFactor { get; set; }

        /// <summary>工程量换算偏移</summary>
        [Column(Name = "offset_value", IsNullable = true)]
        public double OffsetValue { get; set; }

        /// <summary>寿命设定（按 unit 计），0 表示不做寿命跟踪</summary>
        [Column(Name = "service_life", IsNullable = true)]
        public int ServiceLife { get; set; }

        /// <summary>已用计数（没有 PLC 地址时使用，有地址时以 PLC 读数为准）</summary>
        [Column(Name = "used_count", IsNullable = true)]
        public int UsedCount { get; set; }

        /// <summary>上次更换时间</summary>
        [Column(Name = "last_change_time", IsNullable = true, StringLength = 19)]
        public string LastChangeTime { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        /// <summary>是否启用（停用的模块不参与采集）</summary>
        [Column(Name = "enable", IsNullable = true)]
        public bool Enable { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Column(Name = "update_time", IsNullable = true, StringLength = 19)]
        public string UpdateTime { get; set; }

        /// <summary>界面辅助：构造一个新模块（默认启用、计数单位为次、换算系数 1）</summary>
        public static Part CreateNew(int deviceId, string moduleName)
        {
            return new Part
            {
                DeviceId = deviceId,
                ModuleName = moduleName ?? string.Empty,
                ModuleType = "易损件",
                DataType = (int)PlcDataType.Int16,
                ReadWrite = (int)PointAccess.ReadWrite,
                Unit = "次",
                ScaleFactor = 1,
                OffsetValue = 0,
                Enable = true,
                CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
        }
    }
}
