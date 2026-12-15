using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// SFC / MES 报文流水（tb_sfc_message）：一次与上位系统交互 = 一行，
    /// 请求原文、应答原文、结果码、耗时都存下来，现场对账时不用再翻日志文件。
    ///
    /// 与 tb_weld_task 的关系：过站报文里的 work_order 对应 tb_weld_task.task_no，
    /// 这里再冗余存一份字符串，是为了工单被改名/删除后历史报文仍看得懂。
    /// </summary>
    [Table(Name = "tb_sfc_message")]
    public class SfcMessage
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>报文类型（见 <see cref="SfcMessageType"/>）</summary>
        [Column(Name = "message_type", IsNullable = false)]
        public int MessageType { get; set; }

        /// <summary>过站/查询用的产品条码（工单类报文可为空）</summary>
        [Column(Name = "sn", IsNullable = true, StringLength = 60)]
        public string Sn { get; set; }

        /// <summary>工单号（冗余，见类注释）</summary>
        [Column(Name = "work_order", IsNullable = true, StringLength = 50)]
        public string WorkOrder { get; set; }

        [Column(Name = "station_code", IsNullable = true, StringLength = 50)]
        public string StationCode { get; set; }

        [Column(Name = "line_code", IsNullable = true, StringLength = 50)]
        public string LineCode { get; set; }

        [Column(Name = "device_code", IsNullable = true, StringLength = 50)]
        public string DeviceCode { get; set; }

        /// <summary>请求地址（含查询串），排查接口用</summary>
        [Column(Name = "request_url", IsNullable = true, StringLength = 300)]
        public string RequestUrl { get; set; }

        /// <summary>请求正文（JSON，GET 时为空）</summary>
        [Column(Name = "request_text", IsNullable = true, StringLength = 4000)]
        public string RequestText { get; set; }

        /// <summary>应答正文（原始 JSON / 错误信息）</summary>
        [Column(Name = "response_text", IsNullable = true, StringLength = 4000)]
        public string ResponseText { get; set; }

        /// <summary>上位系统返回的业务码，如 "0" / "OK" / "E1001"</summary>
        [Column(Name = "result_code", IsNullable = true, StringLength = 50)]
        public string ResultCode { get; set; }

        /// <summary>上位系统返回的提示语</summary>
        [Column(Name = "result_message", IsNullable = true, StringLength = 300)]
        public string ResultMessage { get; set; }

        /// <summary>是否成功（HTTP 2xx 且业务码判定为 OK）</summary>
        [Column(Name = "is_success", IsNullable = false)]
        public bool IsSuccess { get; set; }

        /// <summary>HTTP 状态码，0 表示请求没发出去</summary>
        [Column(Name = "http_status", IsNullable = false)]
        public int HttpStatus { get; set; }

        /// <summary>总耗时（含重试），毫秒</summary>
        [Column(Name = "elapsed_ms", IsNullable = false)]
        public int ElapsedMs { get; set; }

        /// <summary>实际重试次数（0 表示一次成功）</summary>
        [Column(Name = "retry_count", IsNullable = false)]
        public int RetryCount { get; set; }

        /// <summary>是否本地模拟应答（现场没接口时调试用，避免把模拟数据当真实过站）</summary>
        [Column(Name = "is_mock", IsNullable = false)]
        public bool IsMock { get; set; }

        [Column(Name = "operator_name", IsNullable = true, StringLength = 50)]
        public string OperatorName { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }
    }

    /// <summary>
    /// SFC 报文类型（tb_sfc_message.message_type）。
    /// 落库存整型，新增只能往后 append，不要改已有数值。
    /// </summary>
    public static class SfcMessageType
    {
        /// <summary>查询当前工单</summary>
        public const int PullWorkOrder = 1;

        /// <summary>进站（Track In）</summary>
        public const int TrackIn = 2;

        /// <summary>出站（Track Out）</summary>
        public const int TrackOut = 3;

        /// <summary>按 SN 查询过站信息</summary>
        public const int QuerySn = 4;

        /// <summary>心跳 / 连通性检查</summary>
        public const int Heartbeat = 5;

        /// <summary>报文类型的中文名，界面与日志共用</summary>
        public static string ToText(int type)
        {
            switch (type)
            {
                case PullWorkOrder: return "查询工单";
                case TrackIn: return "进站";
                case TrackOut: return "出站";
                case QuerySn: return "查询 SN";
                case Heartbeat: return "心跳";
                default: return "未知报文";
            }
        }
    }
}
