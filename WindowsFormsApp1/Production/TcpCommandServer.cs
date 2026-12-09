using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Entity;
using Helper;

namespace WindowsFormsApp1.Production
{
    /// <summary>一条 TCP 命令的收发记录</summary>
    public sealed class TcpCommandLog
    {
        public DateTime Time;
        public string Remote = "";
        public string Command = "";
        public string Reply = "";
        public bool Success;

        public string TimeText { get { return Time.ToString("HH:mm:ss.fff"); } }
        public string ResultText { get { return Success ? "OK" : "NG"; } }
    }

    /// <summary>
    /// TCP 命令服务（基于 Helper.TcpSocketHelper）：
    /// 接收外部系统（PLC 网关 / MES 中间件 / 扫码枪服务 / 测试工具）发来的文本命令，
    /// 翻译成绑码、焊接计数、工单切换等生产动作，并同步回一条应答。
    ///
    /// 行协议：UTF-8，一行一条，以 \r\n 或 \n 结尾；命令与参数用 # 或 , 分隔，参数支持 key=value。
    ///
    ///   PING                        心跳
    ///   HELP                        命令列表
    ///   STATUS?                     状态全量（工单/条码/今日计数/在线数）
    ///   COUNT?                      今日计数
    ///   TASK?                       当前工单
    ///   TASK#WOT20261211001         切换工单
    ///   BIND#SN20261211001          产品绑码（配置了 MES 会先查产品信息）
    ///   UNBIND                      解绑
    ///   INFO#SN                     只查不绑
    ///   WELD#OK                     按当前条码记一根合格
    ///   WELD#NG,code=201,desc=气孔   记一根不合格
    ///   UPLOAD#WK记录号              按记录号补传 MES
    ///   ALARM?                      未恢复报警数
    ///   START / STOP                生产状态
    ///
    /// 线程：回调在 TcpSocketHelper 的接收线程，这里全部后台处理，不碰界面；
    /// 页面通过 CommandLogged 事件 + BeginInvoke 刷新。
    /// </summary>
    public static class TcpCommandServer
    {
        private static readonly object _lock = new object();
        private static readonly List<TcpCommandLog> _logs = new List<TcpCommandLog>();
        private static readonly Dictionary<TcpClient, StringBuilder> _buffers = new Dictionary<TcpClient, StringBuilder>();
        private const int MaxLogs = 500;

        private static bool _running;
        private static string _endpoint = "127.0.0.1:8889";

        /// <summary>每处理完一条命令触发（后台线程）</summary>
        public static event Action<TcpCommandLog> CommandLogged;

        public static bool IsRunning { get { lock (_lock) return _running; } }
        public static string Endpoint { get { lock (_lock) return _endpoint; } }
        public static int ClientCount { get { return TcpSocketHelper.GetConnectedClientCount(); } }

        public static List<TcpCommandLog> GetLogs(int max)
        {
            lock (_lock)
            {
                int count = Math.Min(max, _logs.Count);
                List<TcpCommandLog> list = new List<TcpCommandLog>(count);
                for (int i = 0; i < count; i++) list.Add(_logs[_logs.Count - 1 - i]);
                return list;
            }
        }

        #region 启停

        /// <summary>启动监听并接管 TcpSocketHelper 的全部回调</summary>
        public static void Start(string ip, int port)
        {
            lock (_lock) _endpoint = string.Format("{0}:{1}", ip, port);

            AttachHandlers();

            try
            {
                if (!IsRunning)
                {
                    TcpSocketHelper.StartServer(ip, port);
                    lock (_lock) _running = true;
                    LogHelper.Info("TCP 命令服务已启动：" + Endpoint, "TCP");
                }
            }
            catch (Exception ex)
            {
                lock (_lock) _running = false;
                LogHelper.Error(ex, "TCP 命令服务启动失败：" + Endpoint, "TCP");
                throw;
            }
        }

        public static void Stop()
        {
            try { TcpSocketHelper.StopServer(); }
            catch (Exception ex) { LogHelper.Error(ex, "停止 TCP 命令服务异常", "TCP"); }

            lock (_lock)
            {
                _running = false;
                _buffers.Clear();
            }
            LogHelper.Info("TCP 命令服务已停止", "TCP");
        }

        public static void AttachHandlers()
        {
            TcpSocketHelper.OnClientConnected = client =>
            {
                lock (_lock)
                {
                    if (!_buffers.ContainsKey(client)) _buffers[client] = new StringBuilder();
                }
                LogHelper.Info("TCP 客户端接入：" + Remote(client), "TCP");
                ProductionCenter.RaiseChanged();
            };

            TcpSocketHelper.OnClientDisconnected = client =>
            {
                lock (_lock) _buffers.Remove(client);
                LogHelper.Info("TCP 客户端断开：" + Remote(client), "TCP");
                ProductionCenter.RaiseChanged();
            };

            TcpSocketHelper.OnServerReceiveMessage = (client, text) => ReceiveChunk(client, text);
        }

        #endregion

        #region 收包 / 分发

        /// <summary>一条消息可能含多条命令，也可能只是半条；按客户端缓冲后按行切分</summary>
        private static void ReceiveChunk(TcpClient client, string chunk)
        {
            if (string.IsNullOrEmpty(chunk)) return;

            List<string> lines = new List<string>();

            lock (_lock)
            {
                StringBuilder buffer;
                if (!_buffers.TryGetValue(client, out buffer))
                {
                    buffer = new StringBuilder();
                    _buffers[client] = buffer;
                }

                buffer.Append(chunk);

                if (buffer.Length > 64 * 1024)
                {
                    // 对方一直不发换行：兜底当成一条命令处理，防止内存被撑爆
                    lines.Add(buffer.ToString());
                    buffer.Length = 0;
                }
                else
                {
                    string all = buffer.ToString();
                    int index;
                    while ((index = all.IndexOf('\n')) >= 0)
                    {
                        string line = all.Substring(0, index).Trim('\r', ' ', '\t');
                        all = all.Substring(index + 1);
                        if (line.Length > 0) lines.Add(line);
                    }
                    buffer.Length = 0;
                    buffer.Append(all);
                }
            }

            foreach (string line in lines) HandleLine(client, line);
        }

        private static void HandleLine(TcpClient client, string line)
        {
            string reply = Execute(line, Remote(client));
            try { TcpSocketHelper.SendToClient(client, reply + "\r\n"); }
            catch (Exception ex) { LogHelper.Error(ex, "TCP 回包失败", "TCP"); }
        }

        #endregion

        #region 命令实现

        /// <summary>
        /// 执行一条命令并返回应答（不含换行）。
        /// 页面上的"发送命令"也调这里，与本机 TCP 端口进来的命令完全同一条链路。
        /// </summary>
        public static string Execute(string command, string remote)
        {
            string reply;
            bool success;

            try
            {
                reply = ExecuteCore(command ?? "", out success);
            }
            catch (Exception ex)
            {
                success = false;
                reply = "NG:exception," + ex.Message.Replace("\r", " ").Replace("\n", " ");
                LogHelper.Error(ex, "TCP 命令执行异常：" + command, "TCP");
            }

            TcpCommandLog log = new TcpCommandLog();
            log.Time = DateTime.Now;
            log.Remote = string.IsNullOrEmpty(remote) ? "local" : remote;
            log.Command = command ?? "";
            log.Reply = reply;
            log.Success = success;

            lock (_lock)
            {
                _logs.Add(log);
                if (_logs.Count > MaxLogs) _logs.RemoveRange(0, _logs.Count - MaxLogs);
            }

            LogHelper.Info(string.Format("TCP [{0}] {1} → {2}", log.Remote, log.Command, reply), "TCP");

            Action<TcpCommandLog> handler = CommandLogged;
            if (handler != null)
            {
                try { handler(log); }
                catch (Exception ex) { LogHelper.Error(ex, "TCP 命令日志事件处理失败", "TCP"); }
            }

            return reply;
        }

        private static string ExecuteCore(string command, out bool success)
        {
            success = false;

            string cmd = (command ?? "").Trim();
            if (cmd.Length == 0) return "NG:empty,命令为空";

            int split = cmd.IndexOfAny(new char[] { '#', ',', '|' });
            string name = (split < 0 ? cmd : cmd.Substring(0, split)).Trim().ToUpperInvariant();
            string argText = split < 0 ? "" : cmd.Substring(split + 1).Trim();

            Dictionary<string, string> args = ParseArgs(argText);
            string bare = GetBare(args, argText);

            switch (name)
            {
                case "PING":
                    success = true;
                    return "OK:PONG";

                case "HELP":
                    success = true;
                    return "OK:commands=PING|STATUS?|COUNT?|TASK?|TASK#工单号|BIND#条码|UNBIND|INFO#条码|WELD#OK|WELD#NG,code=,desc=|UPLOAD#记录号|ALARM?|START|STOP";

                case "STATUS?":
                case "STATUS":
                    {
                        int total, ok, ng;
                        ProductionCenter.GetTodayStats(out total, out ok, out ng);
                        success = true;
                        return string.Format(
                            "OK:state={0},task={1},sn={2},bound={3},today={4},ok={5},ng={6},clients={7}",
                            ProductionCenter.State == RunState.Running ? "Running" : "Stopped",
                            Dash(ProductionCenter.CurrentTaskNo),
                            Dash(ProductionCenter.CurrentSerial),
                            ProductionCenter.IsBound ? 1 : 0,
                            total, ok, ng, ClientCount);
                    }

                case "COUNT?":
                case "COUNT":
                    {
                        int total, ok, ng;
                        ProductionCenter.GetTodayStats(out total, out ok, out ng);
                        success = true;
                        return string.Format("OK:today={0},ok={1},ng={2}", total, ok, ng);
                    }

                case "TASK?":
                    {
                        WeldTask task = ProductionCenter.CurrentTask;
                        if (task == null) return "NG:no_task,当前没有工单";

                        success = true;
                        return string.Format("OK:taskNo={0},productId={1},plan={2},finished={3},okQty={4},ngQty={5},status={6}",
                            task.TaskNo, task.ProductId, task.PlanQty, task.FinishedQty,
                            task.OkQty, task.NgQty, task.Status.ToText());
                    }

                case "TASK":
                    {
                        string taskNo = Args(args, "taskNo", bare);
                        if (string.IsNullOrWhiteSpace(taskNo)) return "NG:missing_task,格式 TASK#工单号";

                        string message;
                        if (!ProductionCenter.SelectTask(taskNo, out message))
                            return "NG:task_failed," + message;

                        success = true;
                        return "OK:task=" + taskNo;
                    }

                case "BIND":
                    {
                        string sn = Args(args, "sn", bare);
                        if (string.IsNullOrWhiteSpace(sn)) return "NG:missing_sn,格式 BIND#条码";

                        string message;
                        MesProduct product;
                        if (!ProductionCenter.Bind(sn, out message, out product))
                            return "NG:bind_failed," + message;

                        success = true;
                        return string.Format("OK:bound,sn={0},product={1}", sn,
                            product == null ? "-" : (product.ProductCode + " " + product.ProductName).Trim());
                    }

                case "UNBIND":
                    ProductionCenter.Unbind();
                    success = true;
                    return "OK:unbound";

                case "INFO":
                    {
                        string sn = Args(args, "sn", bare);
                        if (string.IsNullOrWhiteSpace(sn)) return "NG:missing_sn,格式 INFO#条码";

                        string message;
                        MesProduct product = MesGateway.QueryProduct(sn, out message);
                        if (product == null) return "NG:query_failed," + message;

                        success = true;
                        return string.Format("OK:sn={0},productCode={1},productName={2},batch={3},material={4},spec={5}",
                            product.SerialNo, product.ProductCode, product.ProductName,
                            Dash(product.BatchNo), Dash(product.Material), Dash(product.Spec));
                    }

                case "START":
                    ProductionCenter.Start();
                    success = true;
                    return "OK:state=Running";

                case "STOP":
                    ProductionCenter.Stop();
                    success = true;
                    return "OK:state=Stopped";

                case "WELD":
                    {
                        string resultText = Args(args, "result", bare);
                        bool ok = !string.Equals(resultText, "NG", StringComparison.OrdinalIgnoreCase);
                        string code = Args(args, "code", "");
                        string desc = Args(args, "desc", "");
                        double current = GetDouble(args, "current");
                        double voltage = GetDouble(args, "voltage");

                        string error;
                        WeldRecord record = ProductionCenter.RecordWeld(ok, code, desc, current, voltage, out error);
                        if (record == null) return "NG:record_failed," + error;

                        int total, okCount, ngCount;
                        ProductionCenter.GetTodayStats(out total, out okCount, out ngCount);

                        success = true;
                        return string.Format("OK:record={0},result={1},taskFinished={2},today={3}",
                            record.RecordNo, ok ? "OK" : "NG", ProductionCenter.TaskFinishedQty, total);
                    }

                case "UPLOAD":
                    {
                        string recordNo = Args(args, "recordNo", bare);
                        if (string.IsNullOrWhiteSpace(recordNo)) return "NG:missing_record,格式 UPLOAD#记录号";
                        if (!FreeSQLHelper.IsInitialized) return "NG:db_not_ready,数据库未初始化";

                        WeldRecord record = FreeSQLHelper.First<WeldRecord>(r => r.RecordNo == recordNo);
                        if (record == null) return "NG:not_found,记录不存在：" + recordNo;

                        string message;
                        long elapsed;
                        int attempts;
                        bool ok = MesGateway.UploadWeld(record, ProductionCenter.CurrentProduct,
                            ProductionCenter.CurrentTaskNo, out message, out elapsed, out attempts);

                        success = ok;
                        return ok
                            ? string.Format("OK:uploaded,record={0},elapsed={1}ms", recordNo, elapsed)
                            : "NG:upload_failed," + message;
                    }

                case "ALARM?":
                case "ALARM":
                    {
                        if (!FreeSQLHelper.IsInitialized) return "NG:db_not_ready,数据库未初始化";

                        long count = FreeSQLHelper.Count<Alarm>(a => a.Status == (int)AlarmStatus.Unrecovered);
                        success = true;
                        return "OK:unrecovered=" + count;
                    }

                default:
                    return "NG:unknown_command," + name + "；输入 HELP 查看可用命令";
            }
        }

        #endregion

        #region 参数工具

        /// <summary>解析 "code=201,desc=气孔"；裸值（BIND#SN123）存到 "" 键</summary>
        private static Dictionary<string, string> ParseArgs(string text)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(text)) return dict;

            string[] parts = text.Split(new char[] { ',', '|', '&', '#' });
            foreach (string part in parts)
            {
                string item = part.Trim();
                if (item.Length == 0) continue;

                int eq = item.IndexOf('=');
                if (eq > 0)
                    dict[item.Substring(0, eq).Trim()] = item.Substring(eq + 1).Trim();
                else if (!dict.ContainsKey(""))
                    dict[""] = item;
            }
            return dict;
        }

        private static string GetBare(Dictionary<string, string> dict, string argText)
        {
            string bare;
            if (dict.TryGetValue("", out bare) && !string.IsNullOrWhiteSpace(bare)) return bare.Trim();

            // 没有"裸值"时退化为第一段参数（如 WELD#OK 被解析成 result 前的情况）
            int comma = argText.IndexOfAny(new char[] { ',', '|', '&' });
            string first = comma < 0 ? argText : argText.Substring(0, comma);
            return first.Trim();
        }

        private static string Args(Dictionary<string, string> dict, string key, string fallback)
        {
            string value;
            if (dict.TryGetValue(key, out value) && !string.IsNullOrWhiteSpace(value)) return value.Trim();
            return fallback ?? "";
        }

        private static double GetDouble(Dictionary<string, string> dict, string key)
        {
            string value;
            double result;
            if (dict.TryGetValue(key, out value) && double.TryParse(value, out result)) return result;
            return 0;
        }

        private static string Dash(string text)
        {
            return string.IsNullOrEmpty(text) ? "-" : text;
        }

        private static string Remote(TcpClient client)
        {
            try { return client.Client.RemoteEndPoint.ToString(); }
            catch { return "unknown"; }
        }

        #endregion
    }
}