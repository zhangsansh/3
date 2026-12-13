
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;


#region 服务端示例
/*
// 注册回调
TcpSocketHelper.OnClientConnected = (c) =>
{
    // 新客户端接入
};
TcpSocketHelper.OnServerReceiveMessage = (client, msg) =>
{
    // 收到客户端发来消息
};
TcpSocketHelper.OnClientDisconnected = (c) =>
{
    // 客户端断开
};

// 启动服务端，监听本机所有网卡，端口 8888
TcpSocketHelper.StartServer("0.0.0.0", 8888);

// 获取在线数量
int count = TcpSocketHelper.GetConnectedClientCount();

// 广播消息给所有客户端
TcpSocketHelper.Broadcast("Hello All Client");

// 停止服务
// TcpSocketHelper.StopServer();

 */
#endregion


#region 客户端示例
/*
 TcpSocketHelper.OnClientReceive = (msg) =>
{
    // 收到服务端返回消息
};
TcpSocketHelper.OnClientConnectSuccess = () =>
{
    // 连接成功
};
TcpSocketHelper.OnClientDisconnect = () =>
{
    // 断开
};

// 连接服务端
bool ok = TcpSocketHelper.StartClient("127.0.0.1", 8888);
if (ok)
{
    TcpSocketHelper.ClientSend("Hello Server");
}

// 关闭客户端
// TcpSocketHelper.StopClient();
 */
#endregion

namespace Helper
{
    /// <summary>
    /// TCP 服务端 + 客户端 工具类 .NET Framework 4.7.2
    /// </summary>
    public static class TcpSocketHelper
    {
        /// <summary>
        /// 日志分类（对应 Logs 下的子文件夹名），默认 "TCP"。
        /// </summary>
        public static string LogCategory = "TCP";

        #region 服务端部分
        private static TcpListener _serverListener;
        private static readonly List<TcpClient> _clientList = new List<TcpClient>();
        private static readonly object _clientLock = new object();
        private static Thread _acceptThread;
        private static bool _serverRunning;

        /// <summary>
        /// 收到客户端消息回调：客户端、消息文本
        /// </summary>
        public static Action<TcpClient, string> OnServerReceiveMessage { get; set; }
        /// <summary>
        /// 有客户端上线回调
        /// </summary>
        public static Action<TcpClient> OnClientConnected { get; set; }
        /// <summary>
        /// 客户端下线回调
        /// </summary>
        public static Action<TcpClient> OnClientDisconnected { get; set; }

        /// <summary>
        /// 启动TCP服务端
        /// </summary>
        /// <param name="ip">监听IP，"0.0.0.0" 监听所有网卡</param>
        /// <param name="port">端口</param>
        public static void StartServer(string ip, int port)
        {
            if (_serverRunning) return;

            IPAddress listenIp = IPAddress.Parse(ip);
            _serverListener = new TcpListener(listenIp, port);
            _serverListener.Start();
            _serverRunning = true;

            _acceptThread = new Thread(AcceptClientLoop)
            {
                IsBackground = true
            };
            _acceptThread.Start();
        }

        /// <summary>
        /// 停止服务端，断开所有客户端
        /// </summary>
        public static void StopServer()
        {
            _serverRunning = false;
            _serverListener?.Stop();

            lock (_clientLock)
            {
                foreach (var c in _clientList)
                {
                    try { c.Close(); } catch { }
                }
                _clientList.Clear();
            }
        }

        /// <summary>
        /// 获取当前连接客户端数量
        /// </summary>
        public static int GetConnectedClientCount()
        {
            lock (_clientLock)
            {
                return _clientList.Count;
            }
        }

        /// <summary>
        /// 服务端向指定客户端发送消息
        /// </summary>
        public static void SendToClient(TcpClient client, string msg)
        {
            SendMessage(client, msg);
        }

        /// <summary>
        /// 服务端广播消息给全部在线客户端
        /// </summary>
        public static void Broadcast(string msg)
        {
            lock (_clientLock)
            {
                foreach (var c in _clientList)
                {
                    SendMessage(c, msg);
                }
            }
        }

        private static void AcceptClientLoop()
        {
            while (_serverRunning)
            {
                try
                {
                    var client = _serverListener.AcceptTcpClient();
                    lock (_clientLock)
                    {
                        _clientList.Add(client);
                    }
                    OnClientConnected?.Invoke(client);

                    // 开启接收线程
                    var recvThread = new Thread(() => ClientReceiveLoop(client))
                    {
                        IsBackground = true
                    };
                    recvThread.Start();
                }
                catch (SocketException)
                {
                    // 服务端停止时会抛异常，正常忽略
                }
                catch (Exception ex)
                {
                    // 这里可以接入你之前写的 LogHelper
                    LogHelper.Error(ex, "接受客户端异常", LogCategory);
                }
            }
        }

        private static void ClientReceiveLoop(TcpClient client)
        {
            var buffer = new byte[4096];
            var stream = client.GetStream();
            try
            {
                while (client.Connected && _serverRunning)
                {
                    int len = stream.Read(buffer, 0, buffer.Length);
                    if (len <= 0) break;

                    string text = Encoding.UTF8.GetString(buffer, 0, len);
                    OnServerReceiveMessage?.Invoke(client, text);
                }
            }
            catch
            {
                // 断开、网络异常
            }
            finally
            {
                RemoveClient(client);
                OnClientDisconnected?.Invoke(client);
                try { client.Close(); } catch { }
            }
        }

        private static void RemoveClient(TcpClient client)
        {
            lock (_clientLock)
            {
                if (_clientList.Contains(client))
                    _clientList.Remove(client);
            }
        }
        #endregion

        #region 客户端部分
        private static TcpClient _client;
        private static Thread _clientRecvThread;
        private static bool _clientRun;

        /// <summary>
        /// 客户端收到消息回调
        /// </summary>
        public static Action<string> OnClientReceive { get; set; }
        /// <summary>
        /// 客户端连接成功回调
        /// </summary>
        public static Action OnClientConnectSuccess { get; set; }
        /// <summary>
        /// 客户端断开回调
        /// </summary>
        public static Action OnClientDisconnect { get; set; }

        /// <summary>
        /// 创建客户端并连接服务端
        /// </summary>
        public static bool StartClient(string serverIp, int port)
        {
            try
            {
                _client = new TcpClient();
                _client.Connect(serverIp, port);
                _clientRun = true;

                _clientRecvThread = new Thread(ClientRecvTask)
                {
                    IsBackground = true
                };
                _clientRecvThread.Start();

                OnClientConnectSuccess?.Invoke();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 客户端发送消息到服务端
        /// </summary>
        public static bool ClientSend(string msg)
        {
            if (_client == null || !_client.Connected) return false;
            return SendMessage(_client, msg);
        }

        /// <summary>
        /// 关闭客户端
        /// </summary>
        public static void StopClient()
        {
            _clientRun = false;
            try { _client?.Close(); } catch { }
            _client = null;
            OnClientDisconnect?.Invoke();
        }

        /// <summary>
        /// 客户端是否已连接
        /// </summary>
        public static bool IsClientConnected()
        {
            return _client != null && _client.Connected;
        }

        private static void ClientRecvTask()
        {
            var buffer = new byte[4096];
            var stream = _client.GetStream();
            try
            {
                while (_clientRun && _client.Connected)
                {
                    int len = stream.Read(buffer, 0, buffer.Length);
                    if (len <= 0) break;
                    string text = Encoding.UTF8.GetString(buffer, 0, len);
                    OnClientReceive?.Invoke(text);
                }
            }
            catch { }
            finally
            {
                StopClient();
            }
        }
        #endregion

        #region 公共发送方法
        /// <summary>
        /// 底层发送，UTF8
        /// </summary>
        private static bool SendMessage(TcpClient client, string message)
        {
            try
            {
                if (client == null || !client.Connected) return false;
                var bytes = Encoding.UTF8.GetBytes(message);
                var stream = client.GetStream();
                stream.Write(bytes, 0, bytes.Length);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion
    }
}
