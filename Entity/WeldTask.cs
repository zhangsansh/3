using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 焊接工单（tb_weld_task）：一份计划对应一个产品 + 一套配方 + 一个工位
    /// </summary>
    [Table(Name = "tb_weld_task")]
    public class WeldTask
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "task_no", IsNullable = false, StringLength = 50)]
        public string TaskNo { get; set; }

        [Column(Name = "product_id", IsNullable = true)]
        public int ProductId { get; set; }

        [Column(Name = "recipe_id", IsNullable = true)]
        public int RecipeId { get; set; }

        [Column(Name = "station_id", IsNullable = true)]
        public int StationId { get; set; }

        [Column(Name = "device_id", IsNullable = true)]
        public int DeviceId { get; set; }

        [Column(Name = "operator_id", IsNullable = true)]
        public int OperatorId { get; set; }

        [Column(Name = "plan_qty", IsNullable = false)]
        public int PlanQty { get; set; }

        [Column(Name = "finished_qty", IsNullable = false)]
        public int FinishedQty { get; set; }

        [Column(Name = "ok_qty", IsNullable = false)]
        public int OkQty { get; set; }

        [Column(Name = "ng_qty", IsNullable = false)]
        public int NgQty { get; set; }

        /// <summary>工单状态（见 <see cref="TaskStatus"/>）</summary>
        [Column(Name = "status", IsNullable = false)]
        public TaskStatus Status { get; set; }

        [Column(Name = "start_time", IsNullable = true, StringLength = 19)]
        public string StartTime { get; set; }

        [Column(Name = "end_time", IsNullable = true, StringLength = 19)]
        public string EndTime { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        [Navigate(nameof(ProductId))]
        public Product Product { get; set; }

        [Navigate(nameof(RecipeId))]
        public Recipe Recipe { get; set; }

        [Navigate(nameof(StationId))]
        public Station Station { get; set; }

        [Navigate(nameof(DeviceId))]
        public Device Device { get; set; }

        [Navigate(nameof(OperatorId))]
        public User Operator { get; set; }

        /// <summary>一对多：该工单产生的焊接记录</summary>
        [Navigate(nameof(WeldRecord.TaskId))]
        public List<WeldRecord> Records { get; set; }

        /// <summary>界面辅助：完成进度 %，不落库</summary>
        [Column(IsIgnore = true)]
        public double Progress
        {
            get
            {
                if (PlanQty <= 0) return 0;
                var p = FinishedQty * 100.0 / PlanQty;
                return p > 100  ? 100 : p;
            }
        }
    }
}
