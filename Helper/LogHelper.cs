#region 使用实例
/*
// 可选：根目录整体修改，所有分类日志都放在这个根下
LogHelper.BaseLogRoot = @"D:\MyAppLogs";

// 方式1：默认分类（System），和原来用法完全不变
LogHelper.Info("程序启动成功");
LogHelper.Warn("参数为空");
LogHelper.Error("数据库连接失败");

// 方式2：指定分类，自动生成子文件夹
LogHelper.Info("PLC连接成功", "Plc");
LogHelper.Error(ex, "读写DB失败", "Plc");
LogHelper.Info("新增一条工单", "Business");

// 读取：按分类+日期读取
string plcToday = LogHelper.ReadTodayLog("Plc");
string busLog = LogHelper.ReadLogByDate("20261202", "Business");
string sysLog = LogHelper.ReadTodayLog(); // 默认 System
*/
#endregion

using System;
using System.IO;
using System.Text;

namespace Helper
{
    public static class LogHelper
    {
        private static readonly object _lockObj = new object();

        /// <summary>
        /// 日志总根目录，各分类日志作为其子文件夹
        /// </summary>
        public static string BaseLogRoot { get; set; }
            = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        /// <summary>
        /// 默认分类名称（兼容旧代码）
        /// </summary>
        public const string DefaultCategory = "System";

        /// <summary>
        /// 获取某个分类对应的日志文件夹
        /// </summary>
        private static string GetCategoryDir(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                category = DefaultCategory;

            // 过滤非法目录字符，防止路径注入
            foreach (var c in Path.GetInvalidFileNameChars())
            {
                category = category.Replace(c, '_');
            }

            return Path.Combine(BaseLogRoot, category);
        }

        /// <summary>
        /// 获取指定分类、当日日志完整路径
        /// </summary>
        private static string GetTodayLogFilePath(string category)
        {
            string dir = GetCategoryDir(category);
            string fileName = $"{DateTime.Now:yyyyMMdd}.log";
            return Path.Combine(dir, fileName);
        }

        private static void EnsureDirectoryExists(string category)
        {
            string dir = GetCategoryDir(category);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }

        /// <summary>
        /// 底层写入，支持分类
        /// </summary>
        public static void WriteLog(string content, string logType = "INFO", string category = DefaultCategory)
        {
            if (string.IsNullOrWhiteSpace(content)) return;

            lock (_lockObj)
            {
                try
                {
                    EnsureDirectoryExists(category);
                    string filePath = GetTodayLogFilePath(category);
                    string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{logType}] {content}{Environment.NewLine}";

                    using (var sw = new StreamWriter(filePath, true, Encoding.UTF8))
                    {
                        sw.Write(logLine);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"写日志失败【{category}】：{ex.Message}");
                }
            }
        }

        #region 兼容旧版：默认分类 System
        public static void Info(string content)
        {
            WriteLog(content, "INFO", DefaultCategory);
        }

        public static void Warn(string content)
        {
            WriteLog(content, "WARN", DefaultCategory);
        }

        public static void Error(string content)
        {
            WriteLog(content, "ERROR", DefaultCategory);
        }

        public static void Error(Exception ex, string remark = "")
        {
            string msg = $"{remark} 异常消息：{ex.Message}{Environment.NewLine}堆栈：{ex.StackTrace}";
            WriteLog(msg, "ERROR", DefaultCategory);
        }
        #endregion

        #region 带分类的重载（新接口）
        public static void Info(string content, string category)
        {
            WriteLog(content, "INFO", category);
        }

        public static void Warn(string content, string category)
        {
            WriteLog(content, "WARN", category);
        }

        public static void Error(string content, string category)
        {
            WriteLog(content, "ERROR", category);
        }

        public static void Error(Exception ex, string remark = "", string category = DefaultCategory)
        {
            string msg = $"{remark} 异常消息：{ex.Message}{Environment.NewLine}堆栈：{ex.StackTrace}";
            WriteLog(msg, "ERROR", category);
        }
        #endregion

        /// <summary>
        /// 读取指定完整文件
        /// </summary>
        public static string ReadLog(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return string.Empty;

                using (var sr = new StreamReader(filePath, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取日志失败：{ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// 读取默认分类当天日志
        /// </summary>
        public static string ReadTodayLog()
        {
            return ReadTodayLog(DefaultCategory);
        }

        /// <summary>
        /// 读取指定分类当天日志
        /// </summary>
        public static string ReadTodayLog(string category)
        {
            return ReadLog(GetTodayLogFilePath(category));
        }

        /// <summary>
        /// 读取默认分类指定日期 yyyyMMdd
        /// </summary>
        public static string ReadLogByDate(string dateStr)
        {
            return ReadLogByDate(dateStr, DefaultCategory);
        }

        /// <summary>
        /// 读取指定分类、指定日期日志
        /// </summary>
        public static string ReadLogByDate(string dateStr, string category)
        {
            string dir = GetCategoryDir(category);
            string filePath = Path.Combine(dir, $"{dateStr}.log");
            return ReadLog(filePath);
        }
    }
}
