using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// VK主页面 —— 产品与生产工作台（这一版把「生成产品」的整条链路落到了页面上）：
    ///
    ///   1）产品档案：tb_product 的查询 / 新增 / 修改 / 删除，编码自动编号、编码查重；
    ///   2）配方与参数：选中产品后自动带出该产品的 tb_recipe 列表与 tb_recipe_param 明细，
    ///      切换配方即切换参数，底部给出一句话工艺摘要（电流/电压/速度/版本/默认）；
    ///   3）生产工单：按「产品 + 配方 + 工位 + 计划数量」生成 tb_weld_task，
    ///      并支持开始生产 / 完工 / 终止，状态与时间、产量字段即时回写数据库；
    ///   4）列表实时反映数据库：每次生成、改状态、改产品后都重新查一次，不做本地假数据。
    ///
    /// 代码分工：
    ///   - VKMainUC.Designer.cs：控件声明与布局（可直接用 VS 设计器调整）；
    ///   - 本文件：事件处理、查询、校验、写库。
    ///   - ProductEditForm.cs / .Designer.cs：产品新增修改对话框。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，切走只是隐藏；
    ///           「只做一次」的初始化放 OnPageLoaded()，每次进来要刷新的放 OnPageShown()。
    /// 数据访问：全部走 Helper.FreeSQLHelper（由其统一管理连接串与自动建表开关），
    ///           页面里不出现连接字符串，也不拼 SQL 字符串。
    /// </summary>
    public partial class VKMainUC : SubPageBase
    {
        /// <summary>工单列表用的展示行：把 tb_weld_task 的外键翻译成名称，供 DataGridView 直接绑定</summary>
        private sealed class TaskRow
        {
            /// <summary>原始实体，开始/完工/终止时直接改它再 Update</summary>
            public WeldTask Task;

            public int Id { get; set; }
            public string TaskNo { get; set; }
            public string ProductName { get; set; }
            public string RecipeName { get; set; }
            public string StationName { get; set; }
            public int PlanQty { get; set; }
            public int FinishedQty { get; set; }
            public int OkQty { get; set; }
            public int NgQty { get; set; }
            public string ProgressText { get; set; }
            public string StatusText { get; set; }
            public string CreateTime { get; set; }
        }

        /// <summary>当前列表里的产品（与 dgvProduct 的数据源同一个集合）</summary>
        private List<Product> _products = new List<Product>();

        /// <summary>当前产品下的配方</summary>
        private List<Recipe> _recipes = new List<Recipe>();

        /// <summary>工位下拉的数据源（生成工单时用）</summary>
        private List<Station> _stations = new List<Station>();

        /// <summary>工单展示行</summary>
        private List<TaskRow> _taskRows = new List<TaskRow>();

        /// <summary>当前选中的产品 Id，刷新列表后用它把选中行还原回来</summary>
        private int _currentProductId;

        /// <summary>正在程序化刷新数据源，期间忽略 SelectionChanged / SelectedIndexChanged</summary>
        private bool _loading;

        public VKMainUC()
        {
            InitializeComponent();
        }

        // =====================================================================================
        // 生命周期
        // =====================================================================================

        /// <summary>首次显示：加载工位下拉、产品列表、工单列表</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            LoadStations();
            RefreshAll();
        }

        /// <summary>每次回到本页：重新查一次（配方/工单可能在别的页面改过）</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            LoadStations();
            RefreshAll();
        }

        /// <summary>整页刷新：产品 + 工单</summary>
        private void RefreshAll()
        {
            LoadProducts();
            LoadTasks();
        }

        /// <summary>数据库没就绪时用占位标签说明原因，页面其余操作全部跳过，避免抛异常刷屏</summary>
        private bool EnsureDb()
        {
            bool ready = FreeSQLHelper.IsInitialized;

            labelPlaceholder.Visible = !ready;
            if (!ready)
            {
                labelPlaceholder.Text = "数据库未就绪。\r\n请到「设置页面 → 通讯设置 → 数据库」检查连接，保存后回到本页即可自动加载产品与工单。";
            }

            return ready;
        }

        // =====================================================================================
        // 产品档案
        // =====================================================================================

        /// <summary>当前选中的产品，未选中返回 null</summary>
        private Product CurrentProduct
        {
            get
            {
                if (dgvProduct.CurrentRow == null) return null;

                return dgvProduct.CurrentRow.DataBoundItem as Product;
            }
        }

        /// <summary>按关键字（编码 / 名称 / 母材）查询产品，空关键字查全部</summary>
        private void LoadProducts()
        {
            if (!EnsureDb()) return;

            string keyword = (txtKeyword.Text ?? string.Empty).Trim();

            _loading = true;
            try
            {
                if (keyword.Length == 0)
                {
                    _products = FreeSQLHelper.GetList<Product>(null, p => p.Id, false);
                }
                else
                {
                    _products = FreeSQLHelper.GetList<Product>(
                        p => p.ProductCode.Contains(keyword)
                             || p.ProductName.Contains(keyword)
                             || p.Material.Contains(keyword),
                        p => p.Id, false);
                }

                dgvProduct.DataSource = null;
                dgvProduct.DataSource = _products;
            }
            catch (Exception ex)
            {
                dgvProduct.DataSource = null;
                ShowError("产品列表加载失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：产品列表加载失败", MainForm.LogDb);
            }
            finally
            {
                _loading = false;
            }

            RestoreProductSelection();
            UpdateSelectedProductLabels();
            LoadRecipes();
        }

        /// <summary>刷新后把选中行还原到原来的产品；找不到就落到第一行</summary>
        private void RestoreProductSelection()
        {
            if (dgvProduct.Rows.Count == 0)
            {
                dgvProduct.ClearSelection();
                return;
            }

            int targetRow = 0;
            for (int i = 0; i < dgvProduct.Rows.Count; i++)
            {
                Product p = dgvProduct.Rows[i].DataBoundItem as Product;
                if (p != null && p.Id == _currentProductId)
                {
                    targetRow = i;
                    break;
                }
            }

            dgvProduct.CurrentCell = dgvProduct.Rows[targetRow].Cells[0];
            dgvProduct.Rows[targetRow].Selected = true;
        }

        /// <summary>产品表选中行变化：记住 Id、带出配方</summary>
        private void dgvProduct_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading) return;

            Product p = CurrentProduct;
            _currentProductId = p == null ? 0 : p.Id;

            UpdateSelectedProductLabels();
            LoadRecipes();
        }

        /// <summary>双击产品行 = 修改</summary>
        private void dgvProduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            EditCurrentProduct();
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadProducts();
            }
        }

        /// <summary>新增产品：对话框里带自动编号与查重，保存成功后直接选中新行</summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Product created = ProductEditForm.ShowEdit(this, null);
            if (created == null) return;

            try
            {
                long id = FreeSQLHelper.InsertAndGetId(created);
                _currentProductId = (int)id;

                LogHelper.Info("新增产品：" + created.ProductCode + " " + created.ProductName, MainForm.LogDb);
                LoadProducts();
            }
            catch (Exception ex)
            {
                ShowError("保存产品失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：新增产品失败", MainForm.LogDb);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditCurrentProduct();
        }

        /// <summary>修改当前产品：对话框内部复制一份，取消不会动原对象</summary>
        private void EditCurrentProduct()
        {
            if (!EnsureDb()) return;

            Product current = CurrentProduct;
            if (current == null)
            {
                ShowInfo("请先在产品列表里选中一行。");
                return;
            }

            Product edited = ProductEditForm.ShowEdit(this, current);
            if (edited == null) return;

            try
            {
                // 修改不重建创建时间，避免把 create_time 覆写成 null
                edited.CreateTime = current.CreateTime;

                FreeSQLHelper.Update(edited);

                LogHelper.Info("修改产品：" + edited.ProductCode + " " + edited.ProductName, MainForm.LogDb);
                LoadProducts();
            }
            catch (Exception ex)
            {
                ShowError("保存产品失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：修改产品失败", MainForm.LogDb);
            }
        }

        /// <summary>
        /// 删除产品：先查引用。产品被配方或工单引用时不允许删，
        /// 否则 tb_recipe.product_id / tb_weld_task.product_id 会变成孤儿数据。
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Product current = CurrentProduct;
            if (current == null)
            {
                ShowInfo("请先在产品列表里选中一行。");
                return;
            }

            try
            {
                long recipeCount = FreeSQLHelper.Count<Recipe>(r => r.ProductId == current.Id);
                long taskCount = FreeSQLHelper.Count<WeldTask>(t => t.ProductId == current.Id);

                if (recipeCount > 0 || taskCount > 0)
                {
                    ShowInfo(string.Format("产品「{0}」已被 {1} 个配方、{2} 个工单引用，不能删除。\r\n请先处理关联的配方与工单。",
                        current.ProductName, recipeCount, taskCount));
                    return;
                }

                if (MessageBox.Show(this,
                        string.Format("确定删除产品「{0}（{1}）」吗？", current.ProductName, current.ProductCode),
                        "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }

                FreeSQLHelper.DeleteById<Product>(current.Id);

                LogHelper.Info("删除产品：" + current.ProductCode + " " + current.ProductName, MainForm.LogDb);

                _currentProductId = 0;
                LoadProducts();
            }
            catch (Exception ex)
            {
                ShowError("删除产品失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：删除产品失败", MainForm.LogDb);
            }
        }

        private void btnRefreshProduct_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        /// <summary>把当前产品写到底部工单区的提示里</summary>
        private void UpdateSelectedProductLabels()
        {
            Product p = CurrentProduct;

            lblSelProduct.Text = p == null
                ? "当前产品：未选择（请在左侧产品列表点一行）"
                : string.Format("当前产品：{0}（{1}）· {2} · 板厚 {3:0.##}mm · 焊缝 {4:0.#}mm",
                    p.ProductName, p.ProductCode, p.Material, p.Thickness, p.WeldLength);
        }

        // =====================================================================================
        // 配方与参数
        // =====================================================================================

        /// <summary>当前下拉选中的配方，没有返回 null</summary>
        private Recipe CurrentRecipe
        {
            get { return comboRecipe.SelectedItem as Recipe; }
        }

        /// <summary>按当前产品带出配方列表：默认配方排在最前，其余按版本倒序</summary>
        private void LoadRecipes()
        {
            if (!EnsureDb())
            {
                return;
            }

            Product p = CurrentProduct;

            _loading = true;
            try
            {
                if (p == null)
                {
                    _recipes = new List<Recipe>();
                }
                else
                {
                    _recipes = FreeSQLHelper.GetList<Recipe>(r => r.ProductId == p.Id, r => r.Version, false);
                }

                comboRecipe.DataSource = null;
                comboRecipe.DisplayMember = "RecipeName";
                comboRecipe.ValueMember = "Id";
                comboRecipe.DataSource = new List<Recipe>(_recipes);
            }
            catch (Exception ex)
            {
                ShowError("配方加载失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：配方加载失败", MainForm.LogDb);
            }
            finally
            {
                _loading = false;
            }

            if (_recipes.Count == 0)
            {
                LoadParams(0);
                return;
            }

            // 优先选中默认配方，没有默认就用第一条
            int index = 0;
            for (int i = 0; i < _recipes.Count; i++)
            {
                if (_recipes[i].IsDefault)
                {
                    index = i;
                    break;
                }
            }

            // 程序化选中会触发 SelectedIndexChanged，这里先屏蔽再手动加载一次，避免漏加载或重复加载
            _loading = true;
            try
            {
                comboRecipe.SelectedIndex = index;
            }
            finally
            {
                _loading = false;
            }

            LoadParams(_recipes[index].Id);
        }

        private void comboRecipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;

            Recipe r = CurrentRecipe;
            LoadParams(r == null ? 0 : r.Id);
        }

        /// <summary>加载某个配方的扩展参数，并把工艺摘要写到下方标签</summary>
        private void LoadParams(int recipeId)
        {
            if (!EnsureDb()) return;

            try
            {
                if (recipeId <= 0)
                {
                    dgvParam.DataSource = null;
                    labelRecipeSummary.Text = CurrentProduct == null
                        ? "配方参数：未选择产品"
                        : "配方参数：该产品还没有配方（请在「参数管控」页新建配方后回到本页）";
                    return;
                }

                List<RecipeParam> list = FreeSQLHelper.GetList<RecipeParam>(p => p.RecipeId == recipeId, p => p.SortNo, true);

                dgvParam.DataSource = null;
                dgvParam.DataSource = list;

                Recipe r = CurrentRecipe;
                labelRecipeSummary.Text = r == null
                    ? string.Format("配方参数：{0} 个扩展参数", list.Count)
                    : string.Format("配方 {0} v{1} · {2} · 电流 {3} · 电压 {4} · 速度 {5} · 参数 {6} 项",
                        r.RecipeCode,
                        r.Version,
                        WeldMethodText(r.WeldMode),
                        FormatNullable(r.WeldCurrent, "A"),
                        FormatNullable(r.WeldVoltage, "V"),
                        FormatNullable(r.WeldSpeed, "mm/min"),
                        list.Count);
            }
            catch (Exception ex)
            {
                dgvParam.DataSource = null;
                labelRecipeSummary.Text = "配方参数加载失败：" + ex.Message;
                LogHelper.Error(ex, "VK主页面：配方参数加载失败", MainForm.LogDb);
            }
        }

        /// <summary>
        /// 焊接方式中文名。Entity 里的 ToText() 没有收录 WeldMethod 的中文，
        /// 这里补一层，避免界面上出现 Laser / MigMag 这样的英文。
        /// </summary>
        private static string WeldMethodText(WeldMethod mode)
        {
            switch (mode)
            {
                case WeldMethod.MigMag: return "MIG/MAG 熔化极";
                case WeldMethod.Tig: return "TIG 钨极氩弧";
                case WeldMethod.Laser: return "激光焊";
                case WeldMethod.Spot: return "点焊";
                case WeldMethod.Saw: return "埋弧焊";
                default: return mode.ToString();
            }
        }

        /// <summary>可空数值转显示文本，null 显示“—”，避免出现 0 造成误解</summary>
        private static string FormatNullable(double? value, string unit)
        {
            return value.HasValue ? value.Value.ToString("0.##") + " " + unit : "—";
        }

        // =====================================================================================
        // 工单
        // =====================================================================================

        /// <summary>工位下拉：只取启用状态的工位</summary>
        private void LoadStations()
        {
            if (!FreeSQLHelper.IsInitialized) return;

            try
            {
                _stations = FreeSQLHelper.GetList<Station>(s => s.Status, s => s.Id, true);

                comboStation.DataSource = null;
                comboStation.DisplayMember = "StationName";
                comboStation.ValueMember = "Id";
                comboStation.DataSource = new List<Station>(_stations);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "VK主页面：工位加载失败", MainForm.LogDb);
            }
        }

        /// <summary>
        /// 加载工单：外键翻译成名称，状态翻译成中文，并统计待生产/生产中/已完成数量。
        /// 只取最近 200 条，避免历史工单多了以后打开页面变慢。
        /// </summary>
        private void LoadTasks()
        {
            if (!EnsureDb()) return;

            try
            {
                List<WeldTask> tasks = FreeSQLHelper.Top<WeldTask>(200, null, t => t.Id, false);

                Dictionary<int, string> productNames = BuildNameMap(FreeSQLHelper.GetList<Product>(null), p => p.Id, p => p.ProductName);
                Dictionary<int, string> recipeNames = BuildNameMap(FreeSQLHelper.GetList<Recipe>(null), r => r.Id, r => r.RecipeName);
                Dictionary<int, string> stationNames = BuildNameMap(FreeSQLHelper.GetList<Station>(null), s => s.Id, s => s.StationName);

                _taskRows = new List<TaskRow>(tasks.Count);

                long pending = 0, running = 0, completed = 0, terminated = 0;

                foreach (WeldTask t in tasks)
                {
                    switch (t.Status)
                    {
                        case TaskStatus.Pending: pending++; break;
                        case TaskStatus.Running: running++; break;
                        case TaskStatus.Completed: completed++; break;
                        case TaskStatus.Terminated: terminated++; break;
                    }

                    _taskRows.Add(new TaskRow
                    {
                        Task = t,
                        Id = t.Id,
                        TaskNo = t.TaskNo,
                        ProductName = Lookup(productNames, t.ProductId),
                        RecipeName = t.RecipeId > 0 ? Lookup(recipeNames, t.RecipeId) : "（未绑定）",
                        StationName = t.StationId > 0 ? Lookup(stationNames, t.StationId) : "—",
                        PlanQty = t.PlanQty,
                        FinishedQty = t.FinishedQty,
                        OkQty = t.OkQty,
                        NgQty = t.NgQty,
                        ProgressText = t.Progress.ToString("0.#") + "%",
                        StatusText = t.Status.ToText(),
                        CreateTime = t.CreateTime
                    });
                }

                dgvTask.DataSource = null;
                dgvTask.DataSource = _taskRows;

                ColorTaskStatus();

                labelTaskSummary.Text = string.Format(
                    "工单统计：共 {0} 条（最近 200 条）· 待生产 {1} · 生产中 {2} · 已完成 {3} · 已终止 {4}",
                    _taskRows.Count, pending, running, completed, terminated);
            }
            catch (Exception ex)
            {
                dgvTask.DataSource = null;
                labelTaskSummary.Text = "工单加载失败：" + ex.Message;
                LogHelper.Error(ex, "VK主页面：工单加载失败", MainForm.LogDb);
            }
        }

        /// <summary>状态列着色：生产中绿、已完成灰、已终止红、待生产深色</summary>
        private void ColorTaskStatus()
        {
            foreach (DataGridViewRow row in dgvTask.Rows)
            {
                TaskRow item = row.DataBoundItem as TaskRow;
                if (item == null || item.Task == null) continue;

                Color color;
                switch (item.Task.Status)
                {
                    case TaskStatus.Running: color = Color.FromArgb(0, 150, 60); break;
                    case TaskStatus.Completed: color = Color.FromArgb(140, 143, 150); break;
                    case TaskStatus.Terminated: color = Color.FromArgb(210, 30, 30); break;
                    case TaskStatus.Paused: color = Color.FromArgb(200, 140, 0); break;
                    default: color = Color.FromArgb(48, 49, 51); break;
                }

                row.Cells[colTaskStatus.Index].Style.ForeColor = color;
            }
        }

        /// <summary>把列表做成 Id → 名称 的字典，供外键翻译</summary>
        private static Dictionary<int, string> BuildNameMap<T>(List<T> list, Func<T, int> idSelector, Func<T, string> nameSelector)
        {
            Dictionary<int, string> map = new Dictionary<int, string>();

            if (list == null) return map;

            foreach (T item in list)
            {
                if (item == null) continue;

                int id = idSelector(item);
                if (!map.ContainsKey(id)) map.Add(id, nameSelector(item));
            }

            return map;
        }

        private static string Lookup(Dictionary<int, string> map, int id)
        {
            string name;
            return map.TryGetValue(id, out name) && !string.IsNullOrWhiteSpace(name) ? name : "（已删除 #" + id + "）";
        }

        /// <summary>当前选中的工单行</summary>
        private TaskRow CurrentTaskRow
        {
            get
            {
                if (dgvTask.CurrentRow == null) return null;

                return dgvTask.CurrentRow.DataBoundItem as TaskRow;
            }
        }

        /// <summary>选中工单变化：按状态决定三个动作按钮是否可用</summary>
        private void dgvTask_SelectionChanged(object sender, EventArgs e)
        {
            TaskRow row = CurrentTaskRow;

            bool has = row != null && row.Task != null;
            bool running = has && row.Task.Status == TaskStatus.Running;
            bool finished = has && (row.Task.Status == TaskStatus.Completed || row.Task.Status == TaskStatus.Terminated);

            btnStart.Enabled = has && !running && !finished;
            btnFinish.Enabled = has && !finished;
            btnTerminate.Enabled = has && !finished;
        }

        /// <summary>
        /// 生成工单：产品 + 配方 + 工位 + 计划数量。
        /// 工单号规则 TK + yyMMdd + 3 位序号，生成时按当天已有条数递增并做重号校验。
        /// </summary>
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!EnsureDb()) return;

            Product product = CurrentProduct;
            if (product == null)
            {
                ShowInfo("请先在产品列表里选中一个产品。");
                return;
            }

            Station station = comboStation.SelectedItem as Station;
            if (station == null)
            {
                ShowInfo("请选择工位（工位来自 tb_station，且必须是启用状态）。");
                return;
            }

            Recipe recipe = CurrentRecipe;

            if (recipe == null)
            {
                if (MessageBox.Show(this, "该产品还没有可用配方，仍要生成工单吗？\r\n（后续可在「参数管控」页补配方后重新生成）",
                        "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }

            int planQty = (int)numQty.Value;

            try
            {
                // 同一产品已有未完成工单时先提醒，避免重复下单
                long openCount = FreeSQLHelper.Count<WeldTask>(
                    t => t.ProductId == product.Id && (t.Status == TaskStatus.Pending || t.Status == TaskStatus.Running));

                if (openCount > 0 &&
                    MessageBox.Show(this, string.Format("产品「{0}」还有 {1} 个未完成工单，仍要再生成一个吗？",
                        product.ProductName, openCount),
                        "重复工单提醒", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                WeldTask task = new WeldTask
                {
                    TaskNo = BuildTaskNo(),
                    ProductId = product.Id,
                    RecipeId = recipe == null ? 0 : recipe.Id,
                    StationId = station.Id,
                    // 设备优先取配方的绑定设备，其次取工位默认设备
                    DeviceId = recipe != null ? (recipe.DeviceId ?? 0) : (station.DeviceId ?? 0),
                    OperatorId = 0,                       // 本版本未接入登录会话，留 0 表示未指定操作员
                    PlanQty = planQty,
                    FinishedQty = 0,
                    OkQty = 0,
                    NgQty = 0,
                    Status = TaskStatus.Pending,
                    CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Remark = "VK主页面生成"
                };

                long id = FreeSQLHelper.InsertAndGetId(task);

                LogHelper.Info(string.Format("生成工单：{0}，产品 {1}，配方 {2}，工位 {3}，计划 {4}",
                    task.TaskNo, product.ProductName,
                    recipe == null ? "未绑定" : recipe.RecipeName, station.StationName, planQty),
                    MainForm.LogProd);

                LoadTasks();
                SelectTaskRow((int)id);
            }
            catch (Exception ex)
            {
                ShowError("生成工单失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：生成工单失败", MainForm.LogDb);
            }
        }

        /// <summary>生成不重复的工单号：TK + 年月日 + 三位序号</summary>
        private static string BuildTaskNo()
        {
            string prefix = "TK" + DateTime.Now.ToString("yyMMdd");

            int seq = (int)FreeSQLHelper.Count<WeldTask>(t => t.TaskNo.StartsWith(prefix)) + 1;

            for (int i = 0; i < 999; i++)
            {
                string candidate = prefix + seq.ToString("000");

                if (!FreeSQLHelper.Exists<WeldTask>(t => t.TaskNo == candidate))
                    return candidate;

                seq++;
            }

            // 极端情况（当天 999 单以上）：退化为带时分秒的编号，保证唯一
            return prefix + DateTime.Now.ToString("HHmmss");
        }

        /// <summary>生成后把选中行定位到新工单</summary>
        private void SelectTaskRow(int taskId)
        {
            for (int i = 0; i < dgvTask.Rows.Count; i++)
            {
                TaskRow row = dgvTask.Rows[i].DataBoundItem as TaskRow;
                if (row != null && row.Id == taskId)
                {
                    dgvTask.CurrentCell = dgvTask.Rows[i].Cells[0];
                    dgvTask.Rows[i].Selected = true;
                    return;
                }
            }
        }

        /// <summary>开始生产：计划开始时间、状态改为“生产中”</summary>
        private void btnStart_Click(object sender, EventArgs e)
        {
            TaskRow row = CurrentTaskRow;
            if (row == null || row.Task == null) return;

            if (row.Task.Status == TaskStatus.Running)
            {
                ShowInfo("该工单已经在生产中。");
                return;
            }

            try
            {
                row.Task.Status = TaskStatus.Running;
                if (string.IsNullOrWhiteSpace(row.Task.StartTime))
                    row.Task.StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                FreeSQLHelper.Update(row.Task);

                LogHelper.Info("工单开始生产：" + row.Task.TaskNo, MainForm.LogProd);
                LoadTasks();
                SelectTaskRow(row.Id);
            }
            catch (Exception ex)
            {
                ShowError("更新工单失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：工单开始失败", MainForm.LogDb);
            }
        }

        /// <summary>
        /// 完工：完成数量按该工单的焊接记录统计（result = 1 合格 / 0 不良），
        /// 只有一条记录都没有时才退回按计划数量回写，避免“没生产也报满数”。
        /// </summary>
        private void btnFinish_Click(object sender, EventArgs e)
        {
            TaskRow row = CurrentTaskRow;
            if (row == null || row.Task == null) return;

            int okQty = 0;
            int ngQty = 0;

            try
            {
                okQty = (int)FreeSQLHelper.Count<WeldRecord>(
                    r => r.TaskId == row.Task.Id && r.Result == WeldResult.Ok);
                ngQty = (int)FreeSQLHelper.Count<WeldRecord>(
                    r => r.TaskId == row.Task.Id && r.Result == WeldResult.Ng);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "VK主页面：统计焊接记录失败", MainForm.LogDb);
                ShowError("统计焊接记录失败：" + ex.Message);
                return;
            }

            int finishedQty = okQty + ngQty;
            bool hasRecords = finishedQty > 0;

            string message = hasRecords
                ? string.Format("确认工单「{0}」完工？\r\n按焊接记录统计：完成 {1} 件（合格 {2} / 不良 {3}）。",
                    row.Task.TaskNo, finishedQty, okQty, ngQty)
                : string.Format("确认工单「{0}」完工？\r\n该工单没有焊接记录，完成数量将按计划数量 {1} 回写。",
                    row.Task.TaskNo, row.Task.PlanQty);

            if (MessageBox.Show(this, message, "完工确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                row.Task.Status = TaskStatus.Completed;
                row.Task.EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                if (hasRecords)
                {
                    row.Task.FinishedQty = finishedQty;
                    row.Task.OkQty = okQty;
                    row.Task.NgQty = ngQty;
                }
                else
                {
                    row.Task.FinishedQty = row.Task.PlanQty;
                    row.Task.OkQty = row.Task.PlanQty;
                    row.Task.NgQty = 0;
                }

                FreeSQLHelper.Update(row.Task);

                LogHelper.Info(string.Format("工单完工：{0}，完成 {1} 件（合格 {2} / 不良 {3}，来源：{4}）",
                        row.Task.TaskNo, row.Task.FinishedQty, row.Task.OkQty, row.Task.NgQty,
                        hasRecords ? "焊接记录" : "计划数量"),
                    MainForm.LogProd);

                LoadTasks();
                SelectTaskRow(row.Id);
            }
            catch (Exception ex)
            {
                ShowError("更新工单失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：工单完工失败", MainForm.LogDb);
            }
        }

        /// <summary>终止：不修改完成数量，只记状态与结束时间，便于追溯</summary>
        private void btnTerminate_Click(object sender, EventArgs e)
        {
            TaskRow row = CurrentTaskRow;
            if (row == null || row.Task == null) return;

            if (MessageBox.Show(this, string.Format("确认终止工单「{0}」？终止后不可再开始。", row.Task.TaskNo),
                    "终止确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                row.Task.Status = TaskStatus.Terminated;
                row.Task.EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                FreeSQLHelper.Update(row.Task);

                LogHelper.Warn("工单终止：" + row.Task.TaskNo, MainForm.LogProd);

                LoadTasks();
                SelectTaskRow(row.Id);
            }
            catch (Exception ex)
            {
                ShowError("更新工单失败：" + ex.Message);
                LogHelper.Error(ex, "VK主页面：工单终止失败", MainForm.LogDb);
            }
        }

        private void btnTaskRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        // =====================================================================================
        // 提示
        // =====================================================================================

        private void ShowInfo(string message)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "出错了", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
