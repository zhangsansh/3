using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
        /// <summary>
        /// 状态枚举集合。
        /// FreeSql 默认把 enum 映射为 INTEGER 落库，取值为枚举的数值，
        /// 因此数据库里的 0/1/2/3 与本文定义必须保持一致（改动枚举值等于改动数据字典）。
        /// 说明：枚举类型名与属性名故意错开（如属性 WeldMode : WeldMethod），避免同名遮蔽。
        /// </summary>
        public static class EnumText
        {
            /// <summary>取枚举的中文描述，供界面下拉框、报表使用</summary>
            public static string ToText(this System.Enum value)
            {
                switch (value)
                {
                    case RoleGrade.Operator: return "操作员";
                    case RoleGrade.Engineer: return "工艺工程师";
                    case RoleGrade.DeviceAdmin: return "设备管理员";
                    case RoleGrade.SysAdmin: return "超级管理员";

                    case DeviceStatus.Offline: return "离线";
                    case DeviceStatus.Online: return "在线";
                    case DeviceStatus.Running: return "运行";
                    case DeviceStatus.Alarm: return "报警";
                    case DeviceStatus.Maintenance: return "维护";

                    case DeviceKind.MigMag: return "MIG/MAG";
                    case DeviceKind.Tig: return "TIG";
                    case DeviceKind.Laser: return "激光焊";
                    case DeviceKind.Spot: return "电阻点焊";
                    case DeviceKind.Saw: return "埋弧焊";

                    case LinkProtocol.Tcp: return "TCP";
                    case LinkProtocol.Serial: return "串口";
                    case LinkProtocol.S7: return "S7";
                    case LinkProtocol.ModbusTcp: return "ModbusTCP";

                    case S7CpuType.S7200: return "S7-200";
                    case S7CpuType.S7300: return "S7-300";
                    case S7CpuType.S7400: return "S7-400";
                    case S7CpuType.S71200: return "S7-1200";
                    case S7CpuType.S71500: return "S7-1500";
                    case S7CpuType.S7200Smart: return "S7-200Smart";

                    case RecipeStatus.Draft: return "草稿";
                    case RecipeStatus.Enabled: return "启用";
                    case RecipeStatus.Disabled: return "停用";

                    case TaskStatus.Pending: return "待生产";
                    case TaskStatus.Running: return "生产中";
                    case TaskStatus.Completed: return "已完成";
                    case TaskStatus.Paused: return "已暂停";
                    case TaskStatus.Terminated: return "已终止";

                    case WeldResult.Ok: return "合格";
                    case WeldResult.Ng: return "不合格";

                    case AlarmSeverity.Info: return "提示";
                    case AlarmSeverity.Warning: return "警告";
                    case AlarmSeverity.Fault: return "故障";
                    case AlarmSeverity.Emergency: return "紧急停机";

                    case AlarmSource.Device: return "设备";
                    case AlarmSource.Process: return "工艺";
                    case AlarmSource.Communication: return "通讯";
                    case AlarmSource.System: return "系统";

                    case AlarmStatus.Unrecovered: return "未恢复";
                    case AlarmStatus.Recovered: return "已恢复";
                    case AlarmStatus.Confirmed: return "已确认";

                    case PlcArea.Db: return "DB块";
                    case PlcArea.Merker: return "M位存储区";
                    case PlcArea.Input: return "I输入区";
                    case PlcArea.Output: return "Q输出区";

                    case PlcDataType.Bool: return "Bool";
                    case PlcDataType.Int16: return "Int";
                    case PlcDataType.Int32: return "DInt";
                    case PlcDataType.Float: return "Real";
                    case PlcDataType.Double: return "LReal";
                    case PlcDataType.String: return "String";
                    case PlcDataType.Byte: return "Byte";
                    case PlcDataType.Word: return "Word";
                    case PlcDataType.DWord: return "DWord";

                    case PointAccess.Read: return "只读";
                    case PointAccess.Write: return "只写";
                    case PointAccess.ReadWrite: return "读写";

                    default: return value.ToString();
                }
            }
        }

        /// <summary>角色等级（tb_role.role_level）</summary>
        public enum RoleGrade
        {
            Operator = 1,       // 操作员：启停、看数据
            Engineer = 2,       // 工艺工程师：配方编辑与下发
            DeviceAdmin = 3,    // 设备管理员：台账、通讯、点位
            SysAdmin = 4        // 超级管理员
        }

        /// <summary>焊机类型（tb_device.device_type）</summary>
        public enum DeviceKind
        {
            MigMag = 1,
            Tig = 2,
            Laser = 3,
            Spot = 4,
            Saw = 5
        }

        /// <summary>通讯协议（tb_device.protocol）</summary>
        public enum LinkProtocol
        {
            Tcp = 1,
            Serial = 2,
            S7 = 3,
            ModbusTcp = 4
        }

        /// <summary>S7 CPU 型号（tb_device.cpu_type）：连接时用于确定 TSAP，选错连不上</summary>
        public enum S7CpuType
        {
            S7200 = 1,
            S7300 = 2,
            S7400 = 3,
            S71200 = 4,
            S71500 = 5,
            S7200Smart = 6
        }

        /// <summary>设备运行状态（tb_device.status）</summary>
        public enum DeviceStatus
        {
            Offline = 0,
            Online = 1,
            Running = 2,
            Alarm = 3,
            Maintenance = 4
        }

        /// <summary>焊接方式（tb_recipe.weld_mode）</summary>
        public enum WeldMethod
        {
            MigMag = 1,
            Tig = 2,
            Laser = 3,
            Spot = 4,
            Saw = 5
        }

        /// <summary>配方状态（tb_recipe.status）</summary>
        public enum RecipeStatus
        {
            Draft = 0,
            Enabled = 1,
            Disabled = 2
        }

        /// <summary>工单状态（tb_weld_task.status）</summary>
        public enum TaskStatus
        {
            Pending = 0,
            Running = 1,
            Completed = 2,
            Paused = 3,
            Terminated = 4
        }

        /// <summary>焊接结果（tb_weld_record.result）</summary>
        public enum WeldResult
        {
            Ng = 0,
            Ok = 1
        }

        /// <summary>报警等级（tb_alarm.alarm_level）</summary>
        public enum AlarmSeverity
        {
            Info = 1,
            Warning = 2,
            Fault = 3,
            Emergency = 4
        }

        /// <summary>报警来源（tb_alarm.alarm_source）</summary>
        public enum AlarmSource
        {
            Device = 1,
            Process = 2,
            Communication = 3,
            System = 4
        }

        /// <summary>报警处理状态（tb_alarm.status）</summary>
        public enum AlarmStatus
        {
            Unrecovered = 0,
            Recovered = 1,
            Confirmed = 2
        }

        /// <summary>点位所属的 PLC 存储区（tb_plc_point.area_type，S7 语义）</summary>
        public enum PlcArea
        {
            Db = 1,         // 数据块，需配合 db_no
            Merker = 2,     // M 位存储区
            Input = 3,      // I 输入映像区
            Output = 4      // Q 输出映像区
        }

        /// <summary>PLC 点位数据类型（tb_plc_point.data_type，按 S7 类型命名）</summary>
        public enum PlcDataType
        {
            Bool = 1,       // S7: Bool，占 1 位
            Int16 = 2,      // S7: Int，有符号 16 位
            Int32 = 3,      // S7: DInt，有符号 32 位
            Float = 4,      // S7: Real，32 位浮点
            Double = 5,     // S7: LReal，64 位浮点
            String = 6,     // S7: String[n]，Char 数组
            Byte = 7,       // S7: Byte，无符号 8 位
            Word = 8,       // S7: Word，无符号 16 位
            DWord = 9       // S7: DWord，无符号 32 位
        }

        /// <summary>点位读写属性（tb_plc_point.read_write）</summary>
        public enum PointAccess
        {
            Read = 1,
            Write = 2,
            ReadWrite = 3
        }
}
