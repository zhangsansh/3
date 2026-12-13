using S7.Net;
using System;
using System.Text;

#region 使用示例
/*
 // 初始化
S7PlcHelper.Init("192.168.0.100", 0, 1, CpuType.S71200);
S7PlcHelper.Connect();

short i = S7PlcHelper.ReadDbInt16(1, 0);
float r = S7PlcHelper.ReadDbReal(1, 2);
bool b = S7PlcHelper.ReadDbBit(1, 6, 0);
string s = S7PlcHelper.ReadDbString(1, 8);

S7PlcHelper.WriteDbInt16(1, 0, 100);
S7PlcHelper.WriteDbReal(1, 2, 123.45f);
S7PlcHelper.WriteDbBit(1, 6, 0, true);
S7PlcHelper.WriteDbString(1, 8, "Test");

S7PlcHelper.Disconnect();
 */


#endregion




namespace Helper
{
    public static class S7PlcHelper
    {
        private static Plc _plc;

        /// <summary>
        /// 日志分类（对应 Logs 下的子文件夹名），默认 "PLC"。
        /// MainForm 启动时按项目约定统一设置，各页面不用重复指定。
        /// </summary>
        public static string LogCategory = "PLC";

        /// <summary>
        /// 初始化PLC参数（不连接）
        /// </summary>
        /// <param name="ip">PLC IP</param>
        /// <param name="rack">机架号，S71200/1500一般是0</param>
        /// <param name="slot">槽号，S71200/1500一般是1</param>
        /// <param name="cpuType">CPU类型</param>
        public static void Init(string ip, short rack = 0, short slot = 1, CpuType cpuType = CpuType.S71200)
        {
            _plc = new Plc(cpuType, ip, rack, slot);
        }

        /// <summary>
        /// 按数据库 CPU 型号编码初始化（tb_device.cpu_type）：
        /// 1=S7-200，2=S7-300，3=S7-400，4=S7-1200，5=S7-1500，6=S7-200Smart；
        /// 其它值按 S7-1200 处理，避免未知编码直接连不上。
        /// </summary>
        public static void Init(string ip, int rack, int slot, int cpuTypeCode)
        {
            Init(ip, (short)rack, (short)slot, ToCpuType(cpuTypeCode));
        }

        private static CpuType ToCpuType(int cpuTypeCode)
        {
            switch (cpuTypeCode)
            {
                case 1: return CpuType.S7200;
                case 2: return CpuType.S7300;
                case 3: return CpuType.S7400;
                case 4: return CpuType.S71200;
                case 5: return CpuType.S71500;
                case 6: return CpuType.S7200Smart;
                default: return CpuType.S71200;
            }
        }

        /// <summary>
        /// 连接PLC
        /// </summary>
        /// <returns>true 连接成功</returns>
        public static bool Connect()
        {
            if (_plc == null)
                throw new Exception("请先调用 Init 设置PLC参数");
            try
            {
                _plc.Open();
                return _plc.IsConnected;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "PLC连接失败", LogCategory);
                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public static void Disconnect()
        {
            _plc?.Close();
        }

        /// <summary>
        /// 是否已经连接
        /// </summary>
        public static bool IsConnected()
        {
            return _plc != null && _plc.IsConnected;
        }

        #region 读取 DB 块
        /// <summary>
        /// 读取 DB 块原始字节
        /// </summary>
        public static byte[] ReadDbBytes(int dbNumber, int startByte, int length)
        {
            if (!IsConnected()) return null;
            try
            {
                return _plc.ReadBytes(DataType.DataBlock, dbNumber, startByte, length);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "读取DB失败", LogCategory);
                return null;
            }
        }

        /// <summary>
        /// 读取 Int16（西门子大端）
        /// </summary>
        public static short ReadDbInt16(int dbNumber, int startByte)
        {
            var buf = ReadDbBytes(dbNumber, startByte, 2);
            if (buf == null || buf.Length < 2) return 0;
            // S7 大端
            return (short)((buf[0] << 8) | buf[1]);
        }

        /// <summary>
        /// 读取 Real 浮点数（S7 大端 float）
        /// </summary>
        public static float ReadDbReal(int dbNumber, int startByte)
        {
            var buf = ReadDbBytes(dbNumber, startByte, 4);
            if (buf == null || buf.Length < 4) return 0f;

            if (BitConverter.IsLittleEndian)
                Array.Reverse(buf);
            return BitConverter.ToSingle(buf, 0);
        }

        /// <summary>
        /// 读取 Bit
        /// bit: 0~7
        /// </summary>
        public static bool ReadDbBit(int dbNumber, int startByte, byte bit)
        {
            var buf = ReadDbBytes(dbNumber, startByte, 1);
            if (buf == null || buf.Length < 1) return false;
            return (buf[0] & (1 << bit)) != 0;
        }

        /// <summary>
        /// 读取 S7 标准字符串（S7 String：第0字节最大长度，第1字节实际长度，后面是字符）
        /// startByte 是字符串的起始地址
        /// </summary>
        public static string ReadDbString(int dbNumber, int startByte)
        {
            if (!IsConnected()) return "";
            try
            {
                // 先读最大长度
                byte[] head = ReadDbBytes(dbNumber, startByte, 2);
                if (head == null || head.Length < 2) return "";
                byte maxLen = head[0];
                byte actLen = head[1];

                byte[] strBuf = ReadDbBytes(dbNumber, startByte + 2, actLen);
                if (strBuf == null) return "";
                return Encoding.ASCII.GetString(strBuf);
            }
            catch
            {
                return "";
            }
        }
        #endregion

        #region 写入 DB 块
        /// <summary>
        /// 写入原始字节数组到 DB
        /// </summary>
        public static bool WriteDbBytes(int dbNumber, int startByte, byte[] data)
        {
            if (!IsConnected() || data == null) return false;
            try
            {
                _plc.WriteBytes(DataType.DataBlock, dbNumber, startByte, data);
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "写入DB失败", LogCategory);
                return false;
            }
        }

        /// <summary>
        /// 写入 Int16（大端）
        /// </summary>
        public static bool WriteDbInt16(int dbNumber, int startByte, short value)
        {
            byte[] buf = new byte[2]
            {
                (byte)(value >> 8),
                (byte)(value & 0xFF)
            };
            return WriteDbBytes(dbNumber, startByte, buf);
        }

        /// <summary>
        /// 写入 Real 浮点数（转为 S7 大端）
        /// </summary>
        public static bool WriteDbReal(int dbNumber, int startByte, float value)
        {
            byte[] buf = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(buf);
            return WriteDbBytes(dbNumber, startByte, buf);
        }

        /// <summary>
        /// 写入一个位
        /// </summary>
        public static bool WriteDbBit(int dbNumber, int startByte, byte bit, bool value)
        {
            if (!IsConnected()) return false;
            try
            {
                _plc.WriteBit(DataType.DataBlock, dbNumber, startByte, bit, value);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 写入 S7 标准字符串
        /// 注意：PLC里这个S7 String定义的最大长度要足够
        /// </summary>
        public static bool WriteDbString(int dbNumber, int startByte, string str)
        {
            if (!IsConnected()) return false;
            try
            {
                // 读取定义的最大长度
                byte[] head = ReadDbBytes(dbNumber, startByte, 1);
                if (head == null) return false;
                byte maxLen = head[0];

                byte[] content = Encoding.ASCII.GetBytes(str);
                byte actualLen = (byte)Math.Min(content.Length, maxLen);

                byte[] sendBuf = new byte[2 + maxLen];
                sendBuf[0] = maxLen;
                sendBuf[1] = actualLen;
                Array.Copy(content, sendBuf, actualLen);

                return WriteDbBytes(dbNumber, startByte, sendBuf);
            }
            catch
            {
                return false;
            }
        }
        #endregion
    }
}
