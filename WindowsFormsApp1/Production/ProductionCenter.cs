using System;
using System.Collections.Generic;
using System.Linq;
using Entity;
using Helper;

namespace WindowsFormsApp1.Production
{
    /// <summary>生产状态（TCP START/STOP、主窗体开始/停止按钮都会改它）</summary>
    public enum RunState
    {
        Stopped = 0,
        Running = 1
    }

    /// <summary>
    /// 生产中心：整个程序唯一的生产上下文，围绕 Entity 的
    /// WeldTask（工单）/ WeldRecord（焊接记录）/ Product（产品）三张表工作。
    ///
    /// 职责：
    ///   1）当前工单：从 tb_weld_task 取「生产中」的工单，没有就取最近一条「待生产」；
    ///   2）产品绑码：记录当前条码，MES 有返回就补建/更新 tb_product；
    ///   3）焊接计数：每焊一根写一条 tb_weld_record，同时把工单的完成/良品/不良数量 +1；
    ///   4）产量统计：今日焊次/良品/NG 直接 count tb_weld_record，重启、换班都不会算错；
    ///   5）焊完触发 MES 上传（后台线程），失败只留痕，不影响生产。
    ///
    /// 线程模型：TCP 命令在后台线程进来，这里所有状态都加锁；
    /// 事件由订阅方负责切回 UI 线程（页面统一用 SafeInvoke）。
    /// </summary>
    public static class ProductionCenter
    {
        private static readonly object _lock = new object();

        private static RunState _state = RunState.Stopped;
        private static WeldTask _task;
        private static MesProduct _product;
        private static string _serialNo = "";
        private static string _batchNo = "";
        private static DateTime? _bindTime;

        /// <summary>工单/绑码/计数有任何变化都会触发</summary>
        public static event Action Changed;

        /// <summary>完成一次焊接（记录已落库、已排入 MES 上传）</summary>
        public static event Action<WeldRecord> WeldCompleted;

        #region 状态

        public static RunState State { get { lock (_lock) return _state; } }
        public static bool IsRunning { get { return State == RunState.Running; } }

        public static MesProduct CurrentProduct { get { lock (_lock) return _product; } }
        public static string CurrentSerial { get { lock (_lock) return _serialNo; } }
        public static string CurrentBatch { get { lock (_lock) return _batchNo; } }
        public static DateTime? BindTime { get { lock (_lock) return _bindTime; } }
        public static bool IsBound { get { lock (_lock) return !string.IsNullOrEmpty(_serialNo); } }

        /// <summary>当前工单（可能是 null：数据库没工单时页面显示"未选择工单"）</summary>
        public static WeldTask CurrentTask { get { lock (_lock) return _task; } }

        public static string CurrentTaskNo
        {
            get { lock (_lock) return _task == null ? "" : _task.TaskNo; }
        }

        public static void Start()
        {
            lock (_lock) _state = RunState.Running;
            LogHelper.Info("生产状态：运行中", "Production");
            RaiseChanged();
        }

        public static void Stop()
        {
            lock (_lock) _state = RunState.Stopped;
            LogHelper.Info("生产状态：已停止", "Production");
            RaiseChanged();
        }

        public static void SyncState(bool running)
        {
            lock (_lock) _state = running ? RunState.Running : RunState.Stopped;
            RaiseChanged();
        }

        #endregion

        #region 工单

        /// <summary>
        /// 载入当前工单：优先「生产中」，其次最近一条「待生产」。
        /// 程序启动和一个班次开始时调用即可，没有工单也能继续（记录里 TaskId=0）。
        /// </summary>
        public static WeldTask LoadCurrentTask()
        {
            if (!FreeSQLHelper.IsInitialized) return null;

            try
            {
                WeldTask task = FreeSQLHelper.First<WeldTask>(t => t.Status == TaskStatus.Running);
                if (task == null)
                {
                    List<WeldTask> pending = FreeSQLHelper.Top<WeldTask>(1,
                        t => t.Status == TaskStatus.Pending, t => t.Id, false);
                    task = pending.FirstOrDefault();
                }

                lock (_lock) _task = task;

                if (task != null)
                    LogHelper.Info("当前工单：" + task.TaskNo + " 计划 " + task.PlanQty + " 已完成 " + task.FinishedQty, "Production");
                else
                    LogHelper.Warn("没有可用的焊接工单（tb_weld_task 为空或都已完工）", "Production");

                RaiseChanged();
                return task;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "载入当前工单失败", "Production");
                return null;
            }
        }

        /// <summary>按工单号切换（TCP 命令 TASK#工单号 / 页面下拉选择）</summary>
        public static bool SelectTask(string taskNo, out string message)
        {
            message = "";
            if (!FreeSQLHelper.IsInitialized) { message = "数据库未初始化"; return false; }
            if (string.IsNullOrWhiteSpace(taskNo)) { message = "工单号为空"; return false; }

            try
            {
                WeldTask task = FreeSQLHelper.First<WeldTask>(t => t.TaskNo == taskNo.Trim());
                if (task == null) { message = "工单不存在：" + taskNo; return false; }

                // 原来的生产中药单先挂起，避免同时两个"生产中"
                WeldTask old;
                lock (_lock) old = _task;

                if (old != null && old.Id != task.Id && old.Status == TaskStatus.Running)
                {
                    FreeSQLHelper.UpdateField<WeldTask, TaskStatus>(t => t.Id == old.Id, t => t.Status, TaskStatus.Paused);
                }

                FreeSQLHelper.UpdateField<WeldTask, TaskStatus>(t => t.Id == task.Id, t => t.Status, TaskStatus.Running);
                task.Status = TaskStatus.Running;
                if (string.IsNullOrEmpty(task.StartTime))
                {
                    task.StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    FreeSQLHelper.UpdateField<WeldTask, string>(t => t.Id == task.Id, t => t.StartTime, task.StartTime);
                }

                lock (_lock) _task = task;
                LogHelper.Info("切换工单：" + task.TaskNo, "Production");
                RaiseChanged();
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                LogHelper.Error(ex, "切换工单失败：" + taskNo, "Production");
                return false;
            }
        }

        /// <summary>工单计划/完成数量（页面 KPI 用；没有工单返回 0）</summary>
        public static int TaskPlanQty
        {
            get { WeldTask task = CurrentTask; return task == null ? 0 : task.PlanQty; }
        }

        public static int TaskFinishedQty
        {
            get { WeldTask task = CurrentTask; return task == null ? 0 : task.FinishedQty; }
        }

        #endregion

        #region 绑码

        /// <summary>
        /// 绑定产品条码：MES 配了查询地址就先远程查产品信息，
        /// 查不到直接失败（避免带着错误产品信息生产）；没配则本地绑定。
        /// </summary>
        public static bool Bind(string serialNo, out string message, out MesProduct product)
        {
            message = "";
            product = null;

            serialNo = (serialNo ?? "").Trim();
            if (serialNo.Length == 0) { message = "条码为空"; return false; }

            MesConfig cfg = MesGateway.Config;
            if (cfg.CanQuery && cfg.QueryOnBind)
            {
                product = MesGateway.QueryProduct(serialNo, out message);
                if (product == null)
                {
                    message = "MES 查询失败：" + message;
                    return false;
                }
            }
            else
            {
                product = new MesProduct();
                product.SerialNo = serialNo;
            }

            return BindWithProduct(serialNo, product, out message);
        }

        /// <summary>已经拿到产品信息时直接绑定（页面先查询再绑定，避免重复请求 MES）</summary>
        public static bool BindWithProduct(string serialNo, MesProduct product, out string message)
        {
            message = "";
            serialNo = (serialNo ?? "").Trim();
            if (serialNo.Length == 0) { message = "条码为空"; return false; }

            if (product == null) product = new MesProduct();
            if (string.IsNullOrEmpty(product.SerialNo)) product.SerialNo = serialNo;

            lock (_lock)
            {
                _serialNo = serialNo;
                _product = product;
                _batchNo = product.BatchNo;
                _bindTime = DateTime.Now;
            }

            UpsertProduct(product);

            LogHelper.Info("绑码：" + serialNo + " → " + product.ToSummary(), "Production");
            RaiseChanged();
            return true;
        }

        public static void Unbind()
        {
            string old;
            lock (_lock)
            {
                old = _serialNo;
                _serialNo = "";
                _product = null;
                _batchNo = "";
                _bindTime = null;
            }
            LogHelper.Info("解绑：" + old, "Production");
            RaiseChanged();
        }

        /// <summary>MES 返回的产品编码补进 tb_product（已存在则更新名称/规格，不新增重复行）</summary>
        private static void UpsertProduct(MesProduct info)
        {
            if (info == null || string.IsNullOrWhiteSpace(info.ProductCode)) return;
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                Product product = FreeSQLHelper.First<Product>(p => p.ProductCode == info.ProductCode);
                if (product == null)
                {
                    product = new Product();
                    product.ProductCode = info.ProductCode;
                    product.ProductName = string.IsNullOrWhiteSpace(info.ProductName) ? info.ProductCode : info.ProductName;
                    product.Spec = info.Spec;
                    product.Material = info.Material;
                    product.Thickness = info.Thickness;
                    product.DrawingNo = info.DrawingNo;
                    product.Unit = "件";
                    product.Remark = "MES 自动建档";
                    product.CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    FreeSQLHelper.Insert(product);
                    LogHelper.Info("产品台账新增：" + info.ProductCode, "Production");
                }
                else if (!string.IsNullOrWhiteSpace(info.ProductName) &&
                         product.ProductName != info.ProductName)
                {
                    product.ProductName = info.ProductName;
                    FreeSQLHelper.UpdateField<Product, string>(p => p.Id == product.Id, p => p.ProductName, product.ProductName);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "同步产品台账失败：" + info.ProductCode, "Production");
            }
        }

        private static int FindProductId(MesProduct product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.ProductCode)) return 0;
            try
            {
                Product local = FreeSQLHelper.First<Product>(p => p.ProductCode == product.ProductCode);
                return local == null ? 0 : local.Id;
            }
            catch { return 0; }
        }

        #endregion

        #region 焊接记录

        /// <summary>
        /// 记录一次焊接：生成 WeldRecord → 落库 → 工单计数 +1 → MES 上传 → 通知页面。
        /// TCP 的 WELD 命令和页面「模拟焊接」都走这里，保证只有一套口径。
        /// </summary>
        public static WeldRecord RecordWeld(bool ok, string ngCode, string ngDesc,
            double current, double voltage, out string error)
        {
            error = "";
            if (!FreeSQLHelper.IsInitialized) { error = "数据库未初始化"; return null; }

            MesProduct product;
            WeldTask task;
            string serialNo, batchNo;
            lock (_lock)
            {
                product = _product;
                task = _task;
                serialNo = _serialNo;
                batchNo = _batchNo;
            }

            // 节拍与设备参数取配置，没配就用默认值
            int durationSec = 45;
            try
            {
                double sec = HomePages.PageUi.GetConfigDouble("时间设置.节拍设定.单根焊接节拍秒", 45);
                if (sec >= 1 && sec <= 3600) durationSec = (int)sec;
            }
            catch { }

            DateTime end = DateTime.Now;
            DateTime start = end.AddSeconds(-durationSec);

            WeldRecord record = new WeldRecord();
            record.RecordNo = "WK" + end.ToString("yyyyMMddHHmmssfff");
            record.TaskId = task == null ? 0 : task.Id;
            record.ProductId = FindProductId(product);
            record.RecipeId = task == null ? FindEnabledRecipeId() : task.RecipeId;
            record.StationId = task == null ? 0 : task.StationId;
            record.DeviceId = task == null ? FindEnabledDeviceId() : task.DeviceId;
            record.OperatorId = 0;
            record.BatchNo = batchNo;
            record.SerialNo = string.IsNullOrEmpty(serialNo) ? "UNBOUND" : serialNo;  // 漏扫也要留痕
            record.StartTime = start.ToString("yyyy-MM-dd HH:mm:ss");
            record.EndTime = end.ToString("yyyy-MM-dd HH:mm:ss");
            record.DurationMs = durationSec * 1000;
            record.AvgCurrent = current > 0 ? current : 218.0;
            record.MaxCurrent = record.AvgCurrent + 6;
            record.MinCurrent = record.AvgCurrent - 6;
            record.AvgVoltage = voltage > 0 ? voltage : 29.5;
            record.AvgWireSpeed = 8.2;
            record.AvgWeldSpeed = 4.5;
            record.AvgGasFlow = 15.0;
            record.HeatInput = Math.Round(record.AvgCurrent * record.AvgVoltage * 60 / 1000.0 / 1000.0, 3);
            record.CurvePoints = 0;
            record.Result = ok ? WeldResult.Ok : WeldResult.Ng;
            record.NgCode = ok ? "" : (ngCode ?? "");
            record.NgDesc = ok ? "" : (ngDesc ?? "");
            record.Remark = "上位机自动记录";
            record.CreateTime = end.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                FreeSQLHelper.Insert(record);
            }
            catch (Exception ex)
            {
                error = "写库失败：" + ex.Message;
                LogHelper.Error(ex, "焊接记录写库失败", "Production");
                return null;
            }

            UpdateTaskCounters(task, ok);

            LogHelper.Info(string.Format("焊接完成 {0} 条码={1} 结果={2}", record.RecordNo, record.SerialNo,
                ok ? "OK" : "NG(" + record.NgCode + ")"), "Production");

            MesGateway.UploadAsync(record, product, task == null ? "" : task.TaskNo);

            RaiseChanged();
            Action<WeldRecord> handler = WeldCompleted;
            if (handler != null)
            {
                try { handler(record); }
                catch (Exception ex) { LogHelper.Error(ex, "焊接完成事件处理失败", "Production"); }
            }

            return record;
        }

        /// <summary>工单计数：完成数 +1，良品/不良分别 +1，达到计划数自动完工</summary>
        private static void UpdateTaskCounters(WeldTask task, bool ok)
        {
            if (task == null) return;

            try
            {
                int finished = task.FinishedQty + 1;
                int okQty = task.OkQty + (ok ? 1 : 0);
                int ngQty = task.NgQty + (ok ? 0 : 1);

                FreeSQLHelper.Update<WeldTask>(t => t.Id == task.Id, t => new WeldTask
                {
                    FinishedQty = finished,
                    OkQty = okQty,
                    NgQty = ngQty
                });

                task.FinishedQty = finished;
                task.OkQty = okQty;
                task.NgQty = ngQty;

                // 做完计划量：工单自动完工，页面进度条到 100%
                if (task.PlanQty > 0 && finished >= task.PlanQty && task.Status != TaskStatus.Completed)
                {
                    string endTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    FreeSQLHelper.Update<WeldTask>(t => t.Id == task.Id, t => new WeldTask
                    {
                        Status = TaskStatus.Completed,
                        EndTime = endTime
                    });
                    task.Status = TaskStatus.Completed;
                    task.EndTime = endTime;
                    LogHelper.Info("工单已完工：" + task.TaskNo + "（计划 " + task.PlanQty + "）", "Production");
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "更新工单计数失败：" + task.TaskNo, "Production");
            }
        }

        private static int FindEnabledRecipeId()
        {
            try
            {
                Recipe recipe = FreeSQLHelper.First<Recipe>(r => r.Status == RecipeStatus.Enabled);
                return recipe == null ? 0 : recipe.Id;
            }
            catch { return 0; }
        }

        private static int FindEnabledDeviceId()
        {
            try
            {
                Device device = FreeSQLHelper.First<Device>(d => d.Enable == true);
                return device == null ? 0 : device.Id;
            }
            catch { return 0; }
        }

        #endregion

        #region 统计

        /// <summary>今日焊次/良品/不良：直接数 tb_weld_record 当天记录</summary>
        public static void GetTodayStats(out int total, out int ok, out int ng)
        {
            total = ok = ng = 0;
            if (!FreeSQLHelper.IsInitialized) return;

            string today = DateTime.Today.ToString("yyyy-MM-dd");
            try
            {
                List<WeldRecord> list = FreeSQLHelper.GetList<WeldRecord>(r => r.CreateTime.StartsWith(today));
                total = list.Count;
                ok = list.Count(r => r.Result == WeldResult.Ok);
                ng = total - ok;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "今日产量统计失败", "Production");
            }
        }

        /// <summary>今日良率；无数据返回 -1（页面显示 --）</summary>
        public static double GetTodayYield()
        {
            int total, ok, ng;
            GetTodayStats(out total, out ok, out ng);
            return total == 0 ? -1 : ok * 100.0 / total;
        }

        #endregion

        public static void RaiseChanged()
        {
            Action handler = Changed;
            if (handler == null) return;
            try { handler(); }
            catch (Exception ex) { LogHelper.Error(ex, "生产状态事件处理失败", "Production"); }
        }
    }
}