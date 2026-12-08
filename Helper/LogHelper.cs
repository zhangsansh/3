#region 使用实例
/*
// 可选：修改日志存放位置，不设置默认在程序目录 Logs 文件夹
LogHelper.LogRootPath = @"D:\MyAppLogs";

// 写日志
LogHelper.Info("程序启动成功");
LogHelper.Warn("注意：参数为空");
LogHelper.Error("数据库连接失败");

// 捕获异常写入
try
{
    int a = 1 / 0;
}
catch (Exception ex)
{
    LogHelper.Error(ex, "测试异常");
}

// 读取当日日志
string logContent = LogHelper.ReadTodayLog();

// 读取指定日期日志
string oldLog = LogHelper.ReadLogByDate("20261202");
 */
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Helper
{
    public static class LogHelper
    {
        private static readonly object _lockObj = new object();

        /// <summary>
        /// 日志根目录，可外部修改
        /// </summary>
        public static string LogRootPath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        /// <summary>
        /// 获取当日日志完整文件路径
        /// </summary>
        private static string GetTodayLogFilePath()
        {
            string fileName = $"{DateTime.Now:yyyyMMdd}.log";
            string fullPath = Path.Combine(LogRootPath, fileName);
            return fullPath;
        }

        /// <summary>
        /// 确保目录存在，不存在则创建
        /// </summary>
        private static void EnsureDirectoryExists()
        {
            if (!Directory.Exists(LogRootPath))
            {
                Directory.CreateDirectory(LogRootPath);
            }
        }

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="content">日志内容</param>
        /// <param name="logType">类型：INFO / WARN / ERROR</param>
        public static void WriteLog(string content, string logType = "INFO")
        {
            if (string.IsNullOrWhiteSpace(content)) return;

            lock (_lockObj)
            {
                try
                {
                    EnsureDirectoryExists();
                    string filePath = GetTodayLogFilePath();
                    string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{logType}] {content}{Environment.NewLine}";

                    using (var sw = new StreamWriter(filePath, true, Encoding.UTF8))
                    {
                        sw.Write(logLine);
                    }
                }
                catch (Exception ex)
                {
                    // 写日志本身异常，这里可以自行处理，避免递归死循环
                    Console.WriteLine($"写日志失败：{ex.Message}");
                }
            }
        }

        /// <summary>
        /// 写入信息日志
        /// </summary>
        public static void Info(string content)
        {
            WriteLog(content, "INFO");
        }

        /// <summary>
        /// 写入警告日志
        /// </summary>
        public static void Warn(string content)
        {
            WriteLog(content, "WARN");
        }

        /// <summary>
        /// 写入错误日志
        /// </summary>
        public static void Error(string content)
        {
            WriteLog(content, "ERROR");
        }

        /// <summary>
        /// 写入异常信息（附带堆栈）
        /// </summary>
        public static void Error(Exception ex, string remark = "")
        {
            string msg = $"{remark} 异常消息：{ex.Message}{Environment.NewLine}堆栈：{ex.StackTrace}";
            WriteLog(msg, "ERROR");
        }

        /// <summary>
        /// 读取指定日志文件全部内容
        /// </summary>
        /// <param name="filePath">日志完整路径</param>
        /// <returns>日志文本，文件不存在返回空字符串</returns>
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
        /// 读取当天日志
        /// </summary>
        public static string ReadTodayLog()
        {
            return ReadLog(GetTodayLogFilePath());
        }

        /// <summary>
        /// 读取指定日期的日志，格式 yyyyMMdd
        /// </summary>
        public static string ReadLogByDate(string dateStr)
        {
            string filePath = Path.Combine(LogRootPath, $"{dateStr}.log");
            return ReadLog(filePath);
        }
    }

}
