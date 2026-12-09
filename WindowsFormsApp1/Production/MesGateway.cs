using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Entity;
using Helper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WindowsFormsApp1.Production
{
    /// <summary>MES 返回的产品信息</summary>
    public sealed class MesProduct
    {
        public string SerialNo = "";
        public string ProductCode = "";
        public string ProductName = "";
        public string Spec = "";
        public string Material = "";
        public string BatchNo = "";
        public string Customer = "";
        public string DrawingNo = "";
        public double Thickness;

        /// <summary>原始报文，页面「原始返回」框直接显示，对接排字段时很有用</summary>
        public string Raw = "";

        public string ToSummary()
        {
            return string.Format("{0} {1}｜规格 {2}｜母材 {3}｜批次 {4}",
                string.IsNullOrEmpty(ProductCode) ? "-" : ProductCode,
                string.IsNullOrEmpty(ProductName) ? "-" : ProductName,
                string.IsNullOrEmpty(Spec) ? "-" : Spec,
                string.IsNullOrEmpty(Material) ? "-" : Material,
                string.IsNullOrEmpty(BatchNo) ? "-" : BatchNo);
        }
    }

    /// <summary>一条上传记录</summary>
    public sealed class MesUploadLog
    {
        public DateTime Time;
        public string SerialNo = "";
        public string RecordNo = "";
        public bool Success;
        public string Message = "";
        public long ElapsedMs;
        public int Attempts;

        public string TimeText { get { return Time.ToString("MM-dd HH:mm:ss"); } }
        public string ResultText { get { return Success ? "成功" : "失败"; } }
    }

    /// <summary>
    /// MES 网关：产品信息查询 + 焊接结果上传，HTTP 细节全部交给 Helper.HttpsHelper
    /// （它统一处理超时、TLS1.2、自签名证书、JSON 序列化与异常日志）。
    ///
    /// 本类只负责三件事：
    ///   1）拼 URL / 报文（字段口径与常见 MES 对齐）；
    ///   2）用 Newtonsoft 解析返回，兼容 code/data、success/data、裸对象三种包法；
    ///   3）保存上传历史，页面上能看到失败原因并重传。
    ///
    /// 所有方法都不抛异常：失败通过 out message 返回，生产流程不会因为 MES 抖动中断。
    /// </summary>
    public static class MesGateway
    {
        private static readonly object _lock = new object();
        private static readonly List<MesUploadLog> _logs = new List<MesUploadLog>();
        private const int MaxLogs = 500;

        private static MesConfig _config = MesConfig.Load();

        /// <summary>当前配置</summary>
        public static MesConfig Config
        {
            get { return _config; }
        }

        /// <summary>重新读配置并把超时/令牌应用到 HttpsHelper</summary>
        public static MesConfig Reload()
        {
            _config = MesConfig.Load();
            ApplyHttpSettings();
            return _config;
        }

        /// <summary>保存配置并立即生效</summary>
        public static void Save(MesConfig config)
        {
            if (config == null) return;
            config.Save();
            _config = MesConfig.Load();
            ApplyHttpSettings();
        }

        private static void ApplyHttpSettings()
        {
            try
            {
                HttpsHelper.SetTimeout(Math.Max(3, _config.TimeoutSec));
                if (!string.IsNullOrWhiteSpace(_config.Token))
                    HttpsHelper.SetCommonHeader("Authorization", "Bearer " + _config.Token.Trim());
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "应用 MES HTTP 参数失败", "MES");
            }
        }

        /// <summary>上传完成（后台线程）触发</summary>
        public static event Action<MesUploadLog> Uploaded;

        public static List<MesUploadLog> GetHistory(int max)
        {
            lock (_lock)
            {
                int count = Math.Min(max, _logs.Count);
                List<MesUploadLog> list = new List<MesUploadLog>(count);
                for (int i = 0; i < count; i++) list.Add(_logs[_logs.Count - 1 - i]);
                return list;
            }
        }

        /// <summary>
        /// 手工补传产生的记录也并入同一份历史（页面上「补传」按钮用），
        /// 否则补传成功却看不到痕迹，现场无法确认补没补上。
        /// </summary>
        public static void AddManualLog(MesUploadLog log)
        {
            if (log == null) return;

            lock (_lock)
            {
                _logs.Add(log);
                if (_logs.Count > MaxLogs) _logs.RemoveRange(0, _logs.Count - MaxLogs);
            }

            Action<MesUploadLog> handler = Uploaded;
            if (handler != null)
            {
                try { handler(log); }
                catch (Exception ex) { LogHelper.Error(ex, "MES 上传事件处理失败", "MES"); }
            }
        }

        public static void GetTodayStats(out int success, out int fail)
        {
            success = 0;
            fail = 0;
            DateTime today = DateTime.Today;
            lock (_lock)
            {
                foreach (MesUploadLog item in _logs)
                {
                    if (item.Time < today) continue;
                    if (item.Success) success++; else fail++;
                }
            }
        }

        #region 产品信息查询

        /// <summary>按条码查产品信息；返回 null 表示失败，message 是原因</summary>
        public static MesProduct QueryProduct(string serialNo, out string message)
        {
            message = "";
            if (!_config.CanQuery)
            {
                message = "未配置 MES 查询地址";
                return null;
            }
            if (string.IsNullOrWhiteSpace(serialNo))
            {
                message = "条码为空";
                return null;
            }

            string url = _config.QueryUrl;
            url += url.IndexOf('?') >= 0 ? "&" : "?";
            url += "sn=" + Uri.EscapeDataString(serialNo.Trim());

            string body = HttpsHelper.Get(url);
            if (string.IsNullOrEmpty(body))
            {
                message = "接口无返回（网络/证书/超时，详见 Logs 目录日志）";
                return null;
            }

            MesProduct product;
            try
            {
                product = ParseProduct(serialNo, body);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                LogHelper.Warn("MES 查询返回业务失败：" + message, "MES");
                return null;
            }

            if (product == null)
            {
                message = "返回报文无法解析：" + Shorten(body);
                return null;
            }

            LogHelper.Info("MES 查询成功：" + serialNo + " → " + product.ToSummary(), "MES");
            return product;
        }

        /// <summary>解析产品报文：优先 data/result，其次根对象；字段名做多命名兼容</summary>
        private static MesProduct ParseProduct(string serialNo, string body)
        {
            JToken root;
            try { root = JToken.Parse(body); }
            catch { return null; }

            JObject obj = root as JObject;
            if (obj == null) return null;

            // 业务码：0/200/true/OK 视为成功，其它视为失败
            JToken codeToken = obj["code"] ?? obj["Code"] ?? obj["status"] ?? obj["Status"];
            if (codeToken != null && codeToken.Type != JTokenType.Object)
            {
                string code = codeToken.ToString();
                if (code != "0" && code != "200" && code != "true" && code != "True" &&
                    code != "OK" && code != "success" && code != "SUCCESS")
                {
                    JToken msg = obj["message"] ?? obj["msg"] ?? obj["Message"];
                    throw new InvalidOperationException("MES 返回失败：" + code + " " + (msg == null ? "" : msg.ToString()));
                }
            }

            JToken data = obj["data"] ?? obj["Data"] ?? obj["result"] ?? obj["Result"];
            JObject product = data as JObject ?? obj;

            MesProduct info = new MesProduct();
            info.SerialNo = serialNo;
            info.Raw = body;
            info.ProductCode = Str(product, "productCode", "ProductCode", "code", "item_code", "matnr");
            info.ProductName = Str(product, "productName", "ProductName", "name", "item_name");
            info.Spec = Str(product, "spec", "Spec", "specification", "model");
            info.Material = Str(product, "material", "Material", "steel_grade");
            info.BatchNo = Str(product, "batchNo", "BatchNo", "batch", "lot", "lot_no");
            info.Customer = Str(product, "customer", "Customer", "customerCode");
            info.DrawingNo = Str(product, "drawingNo", "DrawingNo", "drawing_no");

            JToken thickness = product["thickness"] ?? product["Thickness"];
            if (thickness != null) double.TryParse(thickness.ToString(), out info.Thickness);

            return info;
        }

        private static string Str(JObject obj, params string[] names)
        {
            foreach (string name in names)
            {
                JToken token = obj[name];
                if (token != null && token.Type != JTokenType.Null && token.Type != JTokenType.Object)
                {
                    string value = token.ToString();
                    if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
                }
            }
            return "";
        }

        #endregion

        #region 上传

        /// <summary>把焊接记录拼成 MES 报文并序列化（字段与 common MES 对齐，可按实际接口改这里）</summary>
        public static string BuildPayload(WeldRecord record, MesProduct product, string taskNo)
        {
            var payload = new
            {
                recordNo = record.RecordNo,
                taskNo = taskNo ?? "",
                serialNo = record.SerialNo,
                batchNo = record.BatchNo,
                productCode = product == null ? "" : product.ProductCode,
                productName = product == null ? "" : product.ProductName,
                material = product == null ? "" : product.Material,
                spec = product == null ? "" : product.Spec,
                result = record.Result == WeldResult.Ok ? "OK" : "NG",
                ngCode = record.NgCode ?? "",
                ngDesc = record.NgDesc ?? "",
                startTime = record.StartTime,
                endTime = record.EndTime,
                durationMs = record.DurationMs,
                avgCurrent = Math.Round(record.AvgCurrent, 2),
                avgVoltage = Math.Round(record.AvgVoltage, 2),
                uploadTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            return JsonConvert.SerializeObject(payload);
        }

        /// <summary>同步上传（带重试）。返回 false 时 message 是最后一次失败原因</summary>
        public static bool UploadWeld(WeldRecord record, MesProduct product, string taskNo,
            out string message, out long elapsedMs, out int attempts)
        {
            message = "";
            elapsedMs = 0;
            attempts = 0;

            if (record == null) { message = "记录为空"; return false; }
            if (!_config.CanUpload) { message = "未配置 MES 上传地址"; return false; }

            string json = BuildPayload(record, product, taskNo);
            int maxAttempts = Math.Max(1, _config.Retry + 1);
            Stopwatch watch = Stopwatch.StartNew();

            for (int i = 1; i <= maxAttempts; i++)
            {
                attempts = i;
                string reply = HttpsHelper.PostJson(_config.UploadUrl, json);
                string reason = "";
                if (!string.IsNullOrEmpty(reply) && IsSuccess(reply, out reason))
                {
                    watch.Stop();
                    elapsedMs = watch.ElapsedMilliseconds;
                    LogHelper.Info(string.Format("MES 上传成功 {0}/{1}（{2}ms，第 {3} 次）",
                        record.RecordNo, record.SerialNo, elapsedMs, i), "MES");
                    message = "OK " + Shorten(reply);
                    return true;
                }

                message = string.IsNullOrEmpty(reply) ? "接口无返回（详见日志）" : reason;
                LogHelper.Warn(string.Format("MES 上传失败 {0} 第 {1}/{2} 次：{3}",
                    record.RecordNo, i, maxAttempts, message), "MES");

                if (i < maxAttempts) System.Threading.Thread.Sleep(500 * i);
            }

            watch.Stop();
            elapsedMs = watch.ElapsedMilliseconds;
            return false;
        }

        /// <summary>后台上传：TCP 命令线程不等 MES，避免一条网络慢把整条产线卡住</summary>
        public static void UploadAsync(WeldRecord record, MesProduct product, string taskNo)
        {
            if (record == null) return;

            if (!_config.Enabled)
            {
                LogHelper.Info("MES 未启用，跳过上传：" + record.RecordNo, "MES");
                return;
            }
            if (!_config.CanUpload)
            {
                LogHelper.Warn("MES 上传地址未配置，记录留在本地待补传：" + record.RecordNo, "MES");
                return;
            }

            Task.Run(() =>
            {
                string message;
                long elapsed;
                int attempts;
                bool ok = UploadWeld(record, product, taskNo, out message, out elapsed, out attempts);

                MesUploadLog item = new MesUploadLog();
                item.Time = DateTime.Now;
                item.SerialNo = record.SerialNo ?? "";
                item.RecordNo = record.RecordNo ?? "";
                item.Success = ok;
                item.Message = message;
                item.ElapsedMs = elapsed;
                item.Attempts = attempts;

                lock (_lock)
                {
                    _logs.Add(item);
                    if (_logs.Count > MaxLogs) _logs.RemoveRange(0, _logs.Count - MaxLogs);
                }

                Action<MesUploadLog> handler = Uploaded;
                if (handler != null)
                {
                    try { handler(item); }
                    catch (Exception ex) { LogHelper.Error(ex, "MES 上传事件处理失败", "MES"); }
                }
            });
        }

        /// <summary>判断上传应答是否成功：HTTP 层成功已在 HttpsHelper 里保证，这里只看业务码</summary>
        private static bool IsSuccess(string reply, out string reason)
        {
            reason = "OK";
            JObject obj;
            try { obj = JObject.Parse(reply); }
            catch { return true; }   // 非 JSON（纯文本 "OK"）按成功处理

            JToken code = obj["code"] ?? obj["Code"] ?? obj["status"];
            if (code != null)
            {
                string text = code.ToString();
                if (text != "0" && text != "200" && text != "true" && text != "OK" && text != "success")
                {
                    JToken msg = obj["message"] ?? obj["msg"];
                    reason = "MES 业务失败：" + text + " " + (msg == null ? "" : msg.ToString());
                    return false;
                }
            }

            JToken success = obj["success"] ?? obj["Success"];
            if (success != null && success.Type == JTokenType.Boolean && !success.Value<bool>())
            {
                JToken msg = obj["message"] ?? obj["msg"];
                reason = "MES 返回失败：" + (msg == null ? "" : msg.ToString());
                return false;
            }
            return true;
        }

        private static string Shorten(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = text.Replace("\r", " ").Replace("\n", " ");
            return text.Length <= 200 ? text : text.Substring(0, 200) + "...";
        }

        #endregion
    }
}