using System;
using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 产品追溯码绑定（tb_trace_code）：一条记录 = 一个产品/工件身上的追溯码，
    /// 以及它关联的产品 SN、工单、批次、焊接记录、上传状态。
    ///
    /// 唯一性约定：TraceCode（本体追溯码，打在产品上的那一串）唯一；
    /// 一个产品 SN 允许「解绑后重绑」，历史记录留表不动（Status=已解绑）。
    ///
    /// 状态流转：
    ///   未上传 →（上传成功）已上传
    ///   未上传 →（上传失败）上传失败 →（重试成功）已上传
    ///   任意状态 →（解绑）已解绑
    /// </summary>
    [Table(Name = "tb_trace_code")]
    public class TraceCode
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>追溯码（产品本体码 / 激光打码内容），业务唯一键</summary>
        [Column(Name = "trace_code", IsNullable = false, StringLength = 100)]
        public string TraceCodeValue { get; set; }

        /// <summary>箱码 / 托盘码 / 客户码（外包装那一级，可空）</summary>
        [Column(Name = "outer_code", IsNullable = true, StringLength = 100)]
        public string OuterCode { get; set; }

        /// <summary>产品 SN / 条码（设备扫码得到的那一串，和焊接记录 serial_no 对应）</summary>
        [Column(Name = "sn", IsNullable = true, StringLength = 100)]
        public string Sn { get; set; }

        /// <summary>工单号（tb_weld_task.task_no）</summary>
        [Column(Name = "work_order", IsNullable = true, StringLength = 50)]
        public string WorkOrder { get; set; }

        /// <summary>产品 Id（tb_product.id），0 表示未关联</summary>
        [Column(Name = "product_id", IsNullable = true)]
        public int ProductId { get; set; }

        [Column(Name = "product_code", IsNullable = true, StringLength = 50)]
        public string ProductCode { get; set; }

        [Column(Name = "product_name", IsNullable = true, StringLength = 100)]
        public string ProductName { get; set; }

        /// <summary>生产批次号</summary>
        [Column(Name = "batch_no", IsNullable = true, StringLength = 50)]
        public string BatchNo { get; set; }

        [Column(Name = "station_code", IsNullable = true, StringLength = 30)]
        public string StationCode { get; set; }

        [Column(Name = "line_code", IsNullable = true, StringLength = 30)]
        public string LineCode { get; set; }

        [Column(Name = "device_code", IsNullable = true, StringLength = 50)]
        public string DeviceCode { get; set; }

        /// <summary>关联的焊接记录 Id（tb_weld_record.id），0 表示还没焊</summary>
        [Column(Name = "weld_record_id", IsNullable = true)]
        public int WeldRecordId { get; set; }

        /// <summary>焊接记录编号，冗余存一份方便查询不连表</summary>
        [Column(Name = "weld_record_no", IsNullable = true, StringLength = 50)]
        public string WeldRecordNo { get; set; }

        /// <summary>绑定方式（见 <see cref="TraceBindType"/>）</summary>
        [Column(Name = "bind_type", IsNullable = true)]
        public int BindType { get; set; }

        /// <summary>绑定操作人</summary>
        [Column(Name = "bind_operator", IsNullable = true, StringLength = 50)]
        public string BindOperator { get; set; }

        [Column(Name = "bind_time", IsNullable = false, StringLength = 19)]
        public string BindTime { get; set; }

        /// <summary>状态（见 <see cref="TraceStatus"/>）</summary>
        [Column(Name = "status", IsNullable = false)]
        public int Status { get; set; }

        /// <summary>上传成功时间</summary>
        [Column(Name = "upload_time", IsNullable = true, StringLength = 19)]
        public string UploadTime { get; set; }

        /// <summary>已上传次数（含失败重试）</summary>
        [Column(Name = "upload_count", IsNullable = true)]
        public int UploadCount { get; set; }

        /// <summary>最后一次上传使用的接口地址</summary>
        [Column(Name = "upload_url", IsNullable = true, StringLength = 200)]
        public string UploadUrl { get; set; }

        /// <summary>最后一次上传失败的提示</summary>
        [Column(Name = "last_error", IsNullable = true, StringLength = 500)]
        public string LastError { get; set; }

        /// <summary>是否是本地模拟产生的记录</summary>
        [Column(Name = "is_mock", IsNullable = true)]
        public bool IsMock { get; set; }

        /// <summary>解绑时间（Status=已解绑时有效）</summary>
        [Column(Name = "unbind_time", IsNullable = true, StringLength = 19)]
        public string UnbindTime { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Column(Name = "update_time", IsNullable = true, StringLength = 19)]
        public string UpdateTime { get; set; }

        /// <summary>界面辅助：当前是不是「已解绑」</summary>
        [Column(IsIgnore = true)]
        public bool IsUnbound
        {
            get { return Status == TraceStatus.Unbound; }
        }
    }

    /// <summary>追溯码状态（落库用数字，方便 SQL 直接筛）</summary>
    public static class TraceStatus
    {
        /// <summary>已绑定、未上传</summary>
        public const int Unuploaded = 0;

        /// <summary>已上传到 MES / 追溯平台</summary>
        public const int Uploaded = 1;

        /// <summary>上传失败（可重试）</summary>
        public const int UploadFailed = 2;

        /// <summary>已解绑（历史留痕）</summary>
        public const int Unbound = 3;

        public static string ToText(int status)
        {
            switch (status)
            {
                case Unuploaded: return "待上传";
                case Uploaded: return "已上传";
                case UploadFailed: return "上传失败";
                case Unbound: return "已解绑";
                default: return "未知(" + status + ")";
            }
        }
    }

    /// <summary>绑定方式</summary>
    public static class TraceBindType
    {
        /// <summary>页面手动输入绑定</summary>
        public const int Manual = 1;

        /// <summary>扫码枪扫码绑定</summary>
        public const int Scan = 2;

        /// <summary>PLC 请求触发绑定</summary>
        public const int Plc = 3;

        /// <summary>系统自动绑定（按工单/产品）</summary>
        public const int Auto = 4;

        public static string ToText(int type)
        {
            switch (type)
            {
                case Manual: return "手动";
                case Scan: return "扫码";
                case Plc: return "PLC触发";
                case Auto: return "自动";
                default: return "未知(" + type + ")";
            }
        }
    }
}
