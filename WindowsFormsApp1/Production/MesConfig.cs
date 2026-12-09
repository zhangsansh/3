using System;
using Helper.Config;
using Newtonsoft.Json.Linq;

namespace WindowsFormsApp1.Production
{
    /// <summary>
    /// MES 对接参数：读写 SettingsConfig.json 的「MES」节点。
    ///
    /// 之所以单独一个配置类而不是塞进 RuntimeSettings：
    /// RuntimeSettings 是主窗体启动时的一次性快照，而 MES 地址允许操作员在
    /// 「MES同步」页面当场改、当场生效，单独读写更直接，也不会影响既有字段。
    /// 取值统一走 Helper 的 SettingsConfigHelper，缺键自动补默认值并落盘。
    /// </summary>
    public sealed class MesConfig
    {
        /// <summary>启用 MES 对接</summary>
        public bool Enabled = true;

        /// <summary>产品信息查询地址（GET，自动拼 ?sn=）</summary>
        public string QueryUrl = "";

        /// <summary>焊接结果上传地址（POST JSON）</summary>
        public string UploadUrl = "";

        /// <summary>HTTP 超时（秒），写进 HttpsHelper.SetTimeout</summary>
        public int TimeoutSec = 10;

        /// <summary>上传重试次数（不含首次）</summary>
        public int Retry = 2;

        /// <summary>鉴权令牌（Authorization: Bearer xxx）</summary>
        public string Token = "";

        /// <summary>绑码时是否先远程查询产品信息</summary>
        public bool QueryOnBind = true;

        /// <summary>读一份配置；缺的键按默认值补齐并写回文件</summary>
        public static MesConfig Load()
        {
            MesConfig cfg = new MesConfig();

            cfg.Enabled = Bool("MES.启用", cfg.Enabled);
            cfg.QueryUrl = Text("MES.查询地址", "");
            cfg.UploadUrl = Text("MES.上传地址", "");
            cfg.TimeoutSec = Int("MES.超时秒", cfg.TimeoutSec, 1, 600);
            cfg.Retry = Int("MES.重试次数", cfg.Retry, 0, 10);
            cfg.Token = Text("MES.令牌", "");
            cfg.QueryOnBind = Bool("MES.绑码前查询", cfg.QueryOnBind);

            // 上传地址没单独配时，回退到设置页「上传设置.服务器地址」，两处只填一处即可
            if (string.IsNullOrWhiteSpace(cfg.UploadUrl))
                cfg.UploadUrl = Text("上传设置.服务器地址", "");

            SettingsConfigHelper.FlushMissing();
            return cfg;
        }

        /// <summary>保存到配置文件</summary>
        public void Save()
        {
            SettingsConfigHelper.BeginBatch();
            try
            {
                SettingsConfigHelper.SetValue("MES.启用", Enabled);
                SettingsConfigHelper.SetValue("MES.查询地址", QueryUrl ?? "");
                SettingsConfigHelper.SetValue("MES.上传地址", UploadUrl ?? "");
                SettingsConfigHelper.SetValue("MES.超时秒", TimeoutSec);
                SettingsConfigHelper.SetValue("MES.重试次数", Retry);
                SettingsConfigHelper.SetValue("MES.令牌", Token ?? "");
                SettingsConfigHelper.SetValue("MES.绑码前查询", QueryOnBind);
            }
            finally
            {
                SettingsConfigHelper.EndBatch();
            }
            SettingsConfigHelper.SaveFile();
        }

        public bool CanQuery
        {
            get { return Enabled && !string.IsNullOrWhiteSpace(QueryUrl); }
        }

        public bool CanUpload
        {
            get { return Enabled && !string.IsNullOrWhiteSpace(UploadUrl); }
        }

        public string Describe()
        {
            if (!Enabled) return "MES：未启用";
            return string.Format("MES：查询 {0}｜上传 {1}｜超时 {2}s 重试 {3} 次",
                string.IsNullOrWhiteSpace(QueryUrl) ? "未配置" : QueryUrl,
                string.IsNullOrWhiteSpace(UploadUrl) ? "未配置" : UploadUrl,
                TimeoutSec, Retry);
        }

        #region 取值工具

        private static string Text(string path, string fallback)
        {
            JToken token = SettingsConfigHelper.EnsureValue(path, fallback);
            if (token == null || token.Type == JTokenType.Null) return fallback;
            string text = token.ToString().Trim();
            return text.Length == 0 ? fallback : text;
        }

        private static int Int(string path, int fallback, int min, int max)
        {
            JToken token = SettingsConfigHelper.EnsureValue(path, fallback);
            int value = fallback;
            if (token != null && token.Type != JTokenType.Null) int.TryParse(token.ToString(), out value);
            if (value < min) value = min;
            if (value > max) value = max;
            return value;
        }

        private static bool Bool(string path, bool fallback)
        {
            JToken token = SettingsConfigHelper.EnsureValue(path, fallback);
            if (token == null || token.Type == JTokenType.Null) return fallback;
            if (token.Type == JTokenType.Boolean) return token.Value<bool>();
            bool value;
            return bool.TryParse(token.ToString(), out value) ? value : fallback;
        }

        #endregion
    }
}