using System;
using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 追溯操作流水（tb_trace_log）：绑定 / 解绑 / 上传 / 查询 / PLC 触发，每一次动作一条。
    ///
    /// 为什么要落这张表：
    ///   1) 现场对账时要能回答「这个追溯码什么时候绑的、谁绑的、上传了几次、对方回了什么」；
    ///   2) 上传失败不能只弹个提示就没了，失败原因要留底，后面能重试；
    ///   3) 追溯查询本身也是一次「谁查了哪个码」的留痕。
    /// 表只保留最近若干条（页面按 5000 条裁剪），防止长期运行把 SQLite 撑大。
    /// </summary>
    [Table(Name = "tb_trace_log")]
    public class TraceLog
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>动作类型（见 <see cref="TraceActionType"/>）</summary>
        [Column(Name = "action_type", IsNullable = false)]
        public int ActionType { get; set; }

        /// <summary>追溯码</summary>
        [Column(Name = "trace_code", IsNullable = true, StringLength = 100)]
        public string TraceCodeValue { get; set; }

        /// <summary>产品 SN</summary>
        [Column(Name = "sn", IsNullable = true, StringLength = 100)]
        public string Sn { get; set; }

        /// <summary>工单号</summary>
        [Column(Name = "work_order", IsNullable = true, StringLength = 50)]
        public string WorkOrder { get; set; }

        /// <summary>结果：true 成功 / false 失败</summary>
        [Column(Name = "is_success", IsNullable = false)]
        public bool IsSuccess { get; set; }

        /// <summary>结果码（接口业务码；本地动作写 OK / ERR）</summary>
        [Column(Name = "result_code", IsNullable = true, StringLength = 50)]
        public string ResultCode { get; set; }

        /// <summary>一句话结果提示（列表上显示这行）</summary>
        [Column(Name = "result_message", IsNullable = true, StringLength = 500)]
        public string ResultMessage { get; set; }

        /// <summary>请求地址（本地动作为空）</summary>
        [Column(Name = "request_url", IsNullable = true, StringLength = 200)]
        public string RequestUrl { get; set; }

        /// <summary>请求原文（JSON，截断存）</summary>
        [Column(Name = "request_text", IsNullable = true, StringLength = 4000)]
        public string RequestText { get; set; }

        /// <summary>应答原文（JSON，截断存）</summary>
        [Column(Name = "response_text", IsNullable = true, StringLength = 4000)]
        public string ResponseText { get; set; }

        /// <summary>HTTP 状态码，0 表示没有真正发出去（本地动作也是 0）</summary>
        [Column(Name = "http_status", IsNullable = true)]
        public int HttpStatus { get; set; }

        /// <summary>耗时毫秒</summary>
        [Column(Name = "elapsed_ms", IsNullable = true)]
        public long ElapsedMs { get; set; }

        /// <summary>重试次数</summary>
        [Column(Name = "retry_count", IsNullable = true)]
        public int RetryCount { get; set; }

        /// <summary>是否是本地模拟应答</summary>
        [Column(Name = "is_mock", IsNullable = true)]
        public bool IsMock { get; set; }

        /// <summary>触发来源：Manual / Scan / Plc / Auto</summary>
        [Column(Name = "source", IsNullable = true, StringLength = 20)]
        public string Source { get; set; }

        [Column(Name = "operator_name", IsNullable = true, StringLength = 50)]
        public string OperatorName { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }
    }

    /// <summary>追溯动作类型</summary>
    public static class TraceActionType
    {
        /// <summary>绑定追溯码</summary>
        public const int Bind = 1;

        /// <summary>解绑追溯码</summary>
        public const int Unbind = 2;

        /// <summary>上传追溯数据</summary>
        public const int Upload = 3;

        /// <summary>追溯查询</summary>
        public const int Query = 4;

        public static string ToText(int type)
        {
            switch (type)
            {
                case Bind: return "绑定";
                case Unbind: return "解绑";
                case Upload: return "上传";
                case Query: return "查询";
                default: return "动作" + type;
            }
        }
    }
}
