using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

#region 使用示例
/*
 // 1. 可选：设置全局超时（单位：秒）
HttpsHelper.SetTimeout(20);

// 2. 可选：添加公共请求头（例如 token、User-Agent）
HttpsHelper.SetCommonHeader("User-Agent", "MyApp/1.0");
HttpsHelper.SetCommonHeader("token", "abc123456");


#region Get 请求示例
string getUrl = "https://httpbin.org/get";
string getResult = HttpsHelper.Get(getUrl);
if (!string.IsNullOrEmpty(getResult))
{
    // 解析成字典读取字段
    var getDict = HttpsHelper.ParseJsonToDict(getResult);
    if (getDict.ContainsKey("origin"))
    {
        string originIp = getDict["origin"].ToString();
        Console.WriteLine("origin：" + originIp);
    }
}
#endregion


#region Post 表单提交示例 x-www-form-urlencoded
string formUrl = "https://httpbin.org/post";
var formData = new Dictionary<string, string>
{
    { "username", "zhangsan" },
    { "password", "123456" }
};
string formResp = HttpsHelper.PostForm(formUrl, formData);
if (!string.IsNullOrEmpty(formResp))
{
    var formDict = HttpsHelper.ParseJsonToDict(formResp);
    Console.WriteLine("表单返回：" + formResp);
}
#endregion


#region Post Json 提交示例
// 方式一：匿名对象自动序列化发送
string jsonUrl = "https://httpbin.org/post";
var sendData = new
{
    name = "李四",
    age = 25,
    phone = "13800138000"
};
string jsonResp = HttpsHelper.PostJson(jsonUrl, sendData);

// 方式二：先写好 json 字符串直接发
// string jsonStr = "{\"name\":\"王五\",\"age\":30}";
// string jsonResp = HttpsHelper.PostJson(jsonUrl, jsonStr);


// 解析到实体类示例
public class HttpBinResponse
{
    public string url { get; set; }
    public Dictionary<string, object> args { get; set; }
    public Dictionary<string, object> json { get; set; }
}

if (!string.IsNullOrEmpty(jsonResp))
{
    var model = HttpsHelper.ParseJsonToModel<HttpBinResponse>(jsonResp);
    if (model != null)
    {
        Console.WriteLine("返回url：" + model.url);
    }
}
#endregion


// 程序退出时释放
// HttpsHelper.DisposeClient();
 */
#endregion


namespace Helper
{
    /// <summary>
    /// HTTPS 调用结果：把"成功与否、状态码、响应体、错误原因、耗时"一次性带回来。
    /// 旧方法（Get/PostJson）失败时只返回 null，排查时看不出是 404 还是超时，
    /// 所以新增这套 Ex 方法给 MES 对接一类需要写日志/重试的场景用。
    /// </summary>
    public sealed class HttpResult
    {
        /// <summary>HTTP 2xx 即视为成功（业务码由调用方再判断）</summary>
        public bool Success;

        /// <summary>HTTP 状态码，0 表示请求没发出去（DNS/超时/连接被拒）</summary>
        public int StatusCode;

        /// <summary>响应正文</summary>
        public string Body = "";

        /// <summary>失败原因（成功时为空）</summary>
        public string Error = "";

        /// <summary>耗时毫秒</summary>
        public long ElapsedMs;

        public bool IsSuccessStatusCode
        {
            get { return StatusCode >= 200 && StatusCode < 300; }
        }
    }

    public static class HttpsHelper
    {
        /// <summary>
        /// 日志分类（对应 Logs 下的子文件夹名），默认 "HTTP"。
        /// </summary>
        public static string LogCategory = "HTTP";

        private static readonly HttpClient _httpClient;

        static HttpsHelper()
        {
            // 测试放行自签名证书；正式项目不要直接 return true
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public static void SetTimeout(int seconds)
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(seconds);
        }

        public static void SetCommonHeader(string key, string value)
        {
            if (_httpClient.DefaultRequestHeaders.Contains(key))
                _httpClient.DefaultRequestHeaders.Remove(key);
            _httpClient.DefaultRequestHeaders.Add(key, value);
        }

        #region 带结果的 GET / POST（MES 对接用）

        /// <summary>
        /// GET 并带回状态码/正文/耗时。
        /// timeoutSeconds &gt; 0 时本次请求单独设超时（不动全局），适合 MES 这种要求短超时的接口；
        /// token 非空时加 Authorization: Bearer。
        /// </summary>
        public static HttpResult GetEx(string url, int timeoutSeconds = 0, string token = null)
        {
            return SendEx(client => client.GetAsync(url).Result, timeoutSeconds, token);
        }

        /// <summary>POST JSON 并带回状态码/正文/耗时（参数含义同 <see cref="GetEx"/>）</summary>
        public static HttpResult PostJsonEx(string url, string json, int timeoutSeconds = 0, string token = null)
        {
            return SendEx(client =>
            {
                StringContent content = new StringContent(json ?? "", Encoding.UTF8, "application/json");
                return client.PostAsync(url, content).Result;
            }, timeoutSeconds, token);
        }

        private static HttpResult SendEx(Func<HttpClient, HttpResponseMessage> call, int timeoutSeconds, string token)
        {
            HttpResult result = new HttpResult();
            Stopwatch watch = Stopwatch.StartNew();
            HttpClient client = null;
            bool ownClient = timeoutSeconds > 0 || !string.IsNullOrWhiteSpace(token);

            try
            {
                client = ownClient
                    ? new HttpClient { Timeout = TimeSpan.FromSeconds(timeoutSeconds > 0 ? timeoutSeconds : 30) }
                    : _httpClient;

                if (ownClient && !string.IsNullOrWhiteSpace(token))
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token.Trim());
                else if (ownClient)
                    client.DefaultRequestHeaders.Add("User-Agent", "WeldHmi/1.0");

                HttpResponseMessage resp = call(client);
                string body = resp.Content.ReadAsStringAsync().Result;

                watch.Stop();
                result.StatusCode = (int)resp.StatusCode;
                result.Body = body ?? "";
                result.Success = resp.IsSuccessStatusCode;
                result.ElapsedMs = watch.ElapsedMilliseconds;

                if (!result.Success)
                    result.Error = "HTTP " + result.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                watch.Stop();
                Exception real = ex.InnerException ?? ex;
                result.Success = false;
                result.StatusCode = 0;
                result.Error = real.Message;
                result.ElapsedMs = watch.ElapsedMilliseconds;
                LogHelper.Error(ex, "HTTPS 请求异常（状态码 " + result.StatusCode + "）", LogCategory);
                return result;
            }
            finally
            {
                if (ownClient && client != null) client.Dispose();
            }
        }

        #endregion

        #region GET
        public static string Get(string url)
        {
            try
            {
                var resp = _httpClient.GetAsync(url).Result;
                resp.EnsureSuccessStatusCode();
                return resp.Content.ReadAsStringAsync().Result;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "HTTPS Get 异常", LogCategory);
                return null;
            }
        }
        #endregion

        #region POST Form
        public static string PostForm(string url, Dictionary<string, string> fields)
        {
            try
            {
                var form = new FormUrlEncodedContent(fields);
                var resp = _httpClient.PostAsync(url, form).Result;
                resp.EnsureSuccessStatusCode();
                return resp.Content.ReadAsStringAsync().Result;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "HTTPS PostForm 异常", LogCategory);
                return null;
            }
        }
        #endregion

        #region POST Json
        public static string PostJson(string url, string jsonStr)
        {
            try
            {
                var content = new StringContent(jsonStr, Encoding.UTF8, "application/json");
                var resp = _httpClient.PostAsync(url, content).Result;
                resp.EnsureSuccessStatusCode();
                return resp.Content.ReadAsStringAsync().Result;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "HTTPS PostJson 异常", LogCategory);
                return null;
            }
        }

        public static string PostJson<T>(string url, T data)
        {
            string json = JsonConvert.SerializeObject(data);
            return PostJson(url, json);
        }
        #endregion

        #region 解析字段（Newtonsoft）
        public static Dictionary<string, object> ParseJsonToDict(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new Dictionary<string, object>();
            try
            {
                return JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }

        public static T ParseJsonToModel<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default(T);
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch
            {
                return default(T);
            }
        }
        #endregion

        public static void DisposeClient()
        {
            _httpClient?.Dispose();
        }
    }
}
