using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.HomePages;
using WindowsFormsApp1.Production;

namespace WindowsFormsApp1.ProducePages
{
    /// <summary>
    /// 产品绑码（新）：选工单 → 扫码 → 查 MES 产品信息 → 绑定 → 焊后自动上传。
    ///
    /// 绑定关系落在 ProductionCenter 的内存上下文里（条码 + 产品信息 + 批次），
    /// 之后每条 WeldRecord 都会带上这个条码；工单信息来自 tb_weld_task，
    /// 记录与工单通过 WeldRecord.TaskId 关联，删除产品也不会影响历史追溯。
    /// </summary>
    public class BindCodeUC : HomePageBase
    {
        #region 字段

        private readonly ComboBox _cboTask;
        private readonly TextBox _txtSn;
        private readonly Button _btnQuery;
        private readonly Button _btnBind;

        private readonly Label _lblKpiSn;
        private readonly Label _lblKpiProduct;
        private readonly Label _lblKpiBatch;
        private readonly Label _lblKpiCount;

        private readonly Label _lblCode;
        private readonly Label _lblName;
        private readonly Label _lblSpec;
        private readonly Label _lblMaterial;
        private readonly Label _lblThickness;
        private readonly Label _lblDrawing;
        private readonly Label _lblCustomer;
        private readonly Label _lblBatch;
        private readonly Label _lblSource;
        private readonly Label _lblElapsed;

        private readonly TextBox _txtRaw;
        private readonly DataGridView _grid;

        /// <summary>最近一次查询结果，绑定直接用，避免重复请求 MES</summary>
        private MesProduct _lastProduct;

        #endregion

        public BindCodeUC()
            : base("产品绑码", "按工单扫码绑定：MES 查产品信息 → 绑定条码 → 焊后自动上传")
        {
            // ---------- 工具栏 ----------
            Toolbar.Controls.Add(PageUi.Caption("工单"));
            _cboTask = new ComboBox();
            _cboTask.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboTask.Width = 210;
            _cboTask.Font = PageUi.BodyFont;
            _cboTask.Margin = new Padding(0, 5, 6, 0);
            Toolbar.Controls.Add(_cboTask);

            Button btnSwitch = PageUi.FlatButton("切换工单", 84, false);
            btnSwitch.Margin = new Padding(0, 5, 14, 0);
            btnSwitch.Click += (s, e) => SwitchTask();
            Toolbar.Controls.Add(btnSwitch);

            Toolbar.Controls.Add(PageUi.Caption("条码"));
            _txtSn = new TextBox();
            _txtSn.Width = 210;
            _txtSn.Font = new Font("微软雅黑", 10F);
            _txtSn.Margin = new Padding(0, 5, 8, 0);
            _txtSn.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    QueryProduct();
                }
            };
            Toolbar.Controls.Add(_txtSn);

            _btnQuery = AddToolButton("查询MES", 86, false, (s, e) => QueryProduct());
            _btnBind = AddToolButton("绑定", 70, true, (s, e) => BindProduct());
            AddToolButton("解绑", 70, false, (s, e) =>
            {
                ProductionCenter.Unbind();
                RefreshKpi();
                SetStatus("已解除当前绑码");
            });
            AddToolButton("刷新", 70, false, (s, e) => { RefreshKpi(); LoadRecords(); });
            AddToolButton("导出记录", 88, false, (s, e) => PageUi.ExportCsv(_grid, "条码焊接记录", this));

            BuildBody(out _lblKpiSn, out _lblKpiProduct, out _lblKpiBatch, out _lblKpiCount,
                      out _lblCode, out _lblName, out _lblSpec, out _lblMaterial,
                      out _lblThickness, out _lblDrawing, out _lblCustomer, out _lblBatch,
                      out _lblSource, out _lblElapsed, out _txtRaw, out _grid);

            ProductionCenter.Changed += OnChanged;

            Load += (s, e) =>
            {
                if (string.IsNullOrEmpty(_txtSn.Text) && ProductionCenter.IsBound)
                    _txtSn.Text = ProductionCenter.CurrentSerial;
            };

            Disposed += (s, e) => ProductionCenter.Changed -= OnChanged;
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            LoadTaskList();
            RefreshKpi();
            LoadRecords();
            SetStatus(MesGateway.Config.Describe());
        }

        protected override void OnPageVisible()
        {
            LoadTaskList();
            RefreshKpi();
        }

        private void OnChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(new Action(RefreshKpi));
                else RefreshKpi();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        #endregion

        #region 界面

        private void BuildBody(out Label kpiSn, out Label kpiProduct, out Label kpiBatch, out Label kpiCount,
            out Label code, out Label name, out Label spec, out Label material,
            out Label thickness, out Label drawing, out Label customer, out Label batch,
            out Label source, out Label elapsed, out TextBox raw, out DataGridView grid)
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 2;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("当前条码", out kpiSn),
                PageUi.KpiCard("产品编码", out kpiProduct),
                PageUi.KpiCard("批次", out kpiBatch),
                PageUi.KpiCard("本码焊次", out kpiCount));
            layout.Controls.Add(kpi, 0, 0);
            layout.SetColumnSpan(kpi, 2);

            // 左：产品信息
            Panel infoCard = PageUi.Card();
            infoCard.Dock = DockStyle.Fill;
            infoCard.Margin = new Padding(0);
            infoCard.Padding = new Padding(12, 6, 12, 10);

            TableLayoutPanel info = new TableLayoutPanel();
            info.Dock = DockStyle.Fill;
            info.BackColor = Color.Transparent;
            info.ColumnCount = 1;
            info.RowCount = 3;
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            info.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label title = new Label();
            title.Text = "产品信息（MES / 当前绑定）";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            title.ForeColor = PageUi.TextColor;
            title.TextAlign = ContentAlignment.MiddleLeft;
            info.Controls.Add(title, 0, 0);

            TableLayoutPanel fields = new TableLayoutPanel();
            fields.Dock = DockStyle.Fill;
            fields.BackColor = Color.Transparent;
            fields.ColumnCount = 2;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            AddField(fields, 0, "产品编码", out code);
            AddField(fields, 1, "产品名称", out name);
            AddField(fields, 2, "规格型号", out spec);
            AddField(fields, 3, "母材", out material);
            AddField(fields, 4, "板厚(mm)", out thickness);
            AddField(fields, 5, "图号", out drawing);
            AddField(fields, 6, "客户", out customer);
            AddField(fields, 7, "批次", out batch);
            AddField(fields, 8, "数据来源", out source);
            info.Controls.Add(fields, 0, 1);

            Panel rawHost = new Panel();
            rawHost.Dock = DockStyle.Fill;
            rawHost.BackColor = Color.Transparent;

            Label rawTitle = new Label();
            rawTitle.Text = "MES 原始返回 / 耗时";
            rawTitle.Dock = DockStyle.Top;
            rawTitle.Height = 24;
            rawTitle.Font = PageUi.SubFont;
            rawTitle.ForeColor = PageUi.SubColor;

            raw = new TextBox();
            raw.Multiline = true;
            raw.ReadOnly = true;
            raw.ScrollBars = ScrollBars.Vertical;
            raw.Dock = DockStyle.Fill;
            raw.Font = new Font("Consolas", 9F);
            raw.BackColor = Color.FromArgb(250, 252, 254);
            raw.BorderStyle = BorderStyle.FixedSingle;

            elapsed = new Label();
            elapsed.Text = "--";
            elapsed.Dock = DockStyle.Bottom;
            elapsed.Height = 22;
            elapsed.Font = PageUi.SubFont;
            elapsed.ForeColor = PageUi.SubColor;

            rawHost.Controls.Add(raw);
            rawHost.Controls.Add(elapsed);
            rawHost.Controls.Add(rawTitle);
            info.Controls.Add(rawHost, 0, 2);

            infoCard.Controls.Add(info);
            layout.Controls.Add(infoCard, 0, 1);

            // 右：该条码记录
            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(12, 0, 0, 0);

            Label gridTitle = new Label();
            gridTitle.Text = "该条码的焊接记录（最近 100 条）";
            gridTitle.Dock = DockStyle.Top;
            gridTitle.Height = 34;
            gridTitle.TextAlign = ContentAlignment.MiddleLeft;
            gridTitle.Padding = new Padding(12, 0, 0, 0);
            gridTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            gridTitle.ForeColor = PageUi.TextColor;

            grid = PageUi.Grid();
            PageUi.AddColumn(grid, "time", "结束时间", 110);
            PageUi.AddColumn(grid, "result", "结果", 50, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(grid, "current", "电流 A", 60, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(grid, "voltage", "电压 V", 60, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(grid, "record", "记录号", 150);

            Panel gridInner = new Panel();
            gridInner.Dock = DockStyle.Fill;
            gridInner.Padding = new Padding(10, 0, 10, 10);
            gridInner.BackColor = Color.Transparent;
            gridInner.Controls.Add(grid);

            gridCard.Controls.Add(gridInner);
            gridCard.Controls.Add(gridTitle);
            layout.Controls.Add(gridCard, 1, 1);

            Body.Controls.Add(layout);
        }

        private void AddField(TableLayoutPanel table, int rowIndex, string caption, out Label value)
        {
            table.RowCount = Math.Max(table.RowCount, rowIndex + 1);
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            Label cap = new Label();
            cap.Text = caption;
            cap.Dock = DockStyle.Fill;
            cap.TextAlign = ContentAlignment.MiddleLeft;
            cap.Font = PageUi.SubFont;
            cap.ForeColor = PageUi.SubColor;

            value = new Label();
            value.Text = "--";
            value.Dock = DockStyle.Fill;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            value.ForeColor = PageUi.TextColor;
            value.AutoEllipsis = true;

            table.Controls.Add(cap, 0, rowIndex);
            table.Controls.Add(value, 1, rowIndex);
        }

        #endregion

        #region 工单

        /// <summary>工单下拉：生产中的排最前，其余按 ID 倒序</summary>
        private void LoadTaskList()
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return;

                List<WeldTask> tasks = FreeSQLHelper.Top<WeldTask>(50, null, t => t.Id, false);
                string selected = ProductionCenter.CurrentTaskNo;

                _cboTask.Items.Clear();
                foreach (WeldTask task in tasks)
                {
                    _cboTask.Items.Add(string.Format("{0}｜{1}｜{2}/{3}",
                        task.TaskNo, task.Status.ToText(), task.FinishedQty, task.PlanQty));
                }

                if (!string.IsNullOrEmpty(selected))
                {
                    for (int i = 0; i < tasks.Count; i++)
                    {
                        if (tasks[i].TaskNo == selected) { _cboTask.SelectedIndex = i; break; }
                    }
                }
                if (_cboTask.SelectedIndex < 0 && _cboTask.Items.Count > 0) _cboTask.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载工单列表失败", "Production");
            }
        }

        private void SwitchTask()
        {
            if (_cboTask.SelectedItem == null)
            {
                SetStatus("工单列表为空，请先在数据库里建工单", true);
                return;
            }

            string text = _cboTask.SelectedItem.ToString();
            string taskNo = text.Split('｜')[0].Trim();

            string message;
            if (!ProductionCenter.SelectTask(taskNo, out message))
            {
                SetStatus("切换工单失败：" + message, true);
                return;
            }

            SetStatus("已切换到工单：" + taskNo);
            RefreshKpi();
        }

        #endregion

        #region 查询 / 绑定

        /// <summary>查 MES：HTTP 是同步调用，放后台线程避免界面假死</summary>
        private async void QueryProduct()
        {
            string sn = _txtSn.Text.Trim();
            if (sn.Length == 0)
            {
                SetStatus("请先扫描或输入产品条码", true);
                _txtSn.Focus();
                return;
            }

            if (!MesGateway.Config.CanQuery)
            {
                SetStatus("未配置 MES 查询地址（可在「MES同步」页面填写）", true);
                return;
            }

            _btnQuery.Enabled = false;
            _btnQuery.Text = "查询中...";
            SetStatus("正在查询 " + sn + " ...");

            string message = "";
            MesProduct product = null;
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                string fail = "";
                product = await Task.Run(() => MesGateway.QueryProduct(sn, out fail));
                message = fail;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            finally
            {
                watch.Stop();
                _btnQuery.Enabled = true;
                _btnQuery.Text = "查询MES";
            }

            long elapsedMs = watch.ElapsedMilliseconds;

            if (product == null)
            {
                SetStatus("查询失败：" + (string.IsNullOrEmpty(message) ? "MES 未返回数据" : message), true);
                ShowInfo(null, "MES（失败）", elapsedMs);
                return;
            }

            _lastProduct = product;
            ShowInfo(product, "MES", elapsedMs);
            LoadRecords();
        }

        private void ShowInfo(MesProduct product, string source, long elapsedMs)
        {
            if (product == null)
            {
                _lblCode.Text = _lblName.Text = _lblSpec.Text = _lblMaterial.Text = "--";
                _lblThickness.Text = _lblDrawing.Text = _lblCustomer.Text = _lblBatch.Text = "--";
                _lblSource.Text = source;
                _lblSource.ForeColor = PageUi.ErrorColor;
                _lblElapsed.Text = "耗时 " + elapsedMs + " ms";
                _txtRaw.Text = "";
                return;
            }

            _lblCode.Text = Dash(product.ProductCode);
            _lblName.Text = Dash(product.ProductName);
            _lblSpec.Text = Dash(product.Spec);
            _lblMaterial.Text = Dash(product.Material);
            _lblThickness.Text = product.Thickness > 0 ? product.Thickness.ToString("0.##") : "--";
            _lblDrawing.Text = Dash(product.DrawingNo);
            _lblCustomer.Text = Dash(product.Customer);
            _lblBatch.Text = Dash(product.BatchNo);
            _lblSource.Text = source;
            _lblSource.ForeColor = PageUi.OkColor;
            _lblElapsed.Text = "耗时 " + elapsedMs + " ms";
            _txtRaw.Text = product.Raw;

            SetStatus("查询成功：" + product.ToSummary());
        }

        private void BindProduct()
        {
            string sn = _txtSn.Text.Trim();
            if (sn.Length == 0)
            {
                SetStatus("请先扫描或输入产品条码", true);
                return;
            }

            string message;
            bool ok;

            if (_lastProduct != null && string.Equals(_lastProduct.SerialNo, sn, StringComparison.OrdinalIgnoreCase))
                ok = ProductionCenter.BindWithProduct(sn, _lastProduct, out message);
            else
            {
                MesProduct product;
                ok = ProductionCenter.Bind(sn, out message, out product);
            }

            if (!ok)
            {
                SetStatus("绑定失败：" + message, true);
                return;
            }

            SetStatus("已绑定：" + sn + "（工单 " + ProductionCenter.CurrentTaskNo + "）");
            RefreshKpi();
            LoadRecords();
        }

        #endregion

        #region 刷新

        private void RefreshKpi()
        {
            if (IsDisposed) return;

            Guard("刷新绑码信息", () =>
            {
                MesProduct product = ProductionCenter.CurrentProduct;
                string sn = ProductionCenter.CurrentSerial;

                _lblKpiSn.Text = string.IsNullOrEmpty(sn) ? "未绑码" : sn;
                _lblKpiSn.ForeColor = string.IsNullOrEmpty(sn) ? PageUi.SubColor : PageUi.Accent;
                _lblKpiProduct.Text = product == null ? "--" : Dash(product.ProductCode);
                _lblKpiBatch.Text = product == null ? "--" : Dash(product.BatchNo);

                int count = 0;
                if (!string.IsNullOrEmpty(sn) && FreeSQLHelper.IsInitialized)
                {
                    try { count = (int)FreeSQLHelper.Count<WeldRecord>(r => r.SerialNo == sn); }
                    catch { }
                }
                _lblKpiCount.Text = string.IsNullOrEmpty(sn) ? "--" : count.ToString();

                if (_lastProduct == null && product != null)
                {
                    _lblCode.Text = Dash(product.ProductCode);
                    _lblName.Text = Dash(product.ProductName);
                    _lblSpec.Text = Dash(product.Spec);
                    _lblMaterial.Text = Dash(product.Material);
                    _lblThickness.Text = product.Thickness > 0 ? product.Thickness.ToString("0.##") : "--";
                    _lblDrawing.Text = Dash(product.DrawingNo);
                    _lblCustomer.Text = Dash(product.Customer);
                    _lblBatch.Text = Dash(product.BatchNo);
                    _lblSource.Text = "当前绑定";
                    _lblSource.ForeColor = PageUi.Accent;
                    _txtRaw.Text = product.Raw;
                }
            });
        }

        private void LoadRecords()
        {
            if (IsDisposed) return;

            string sn = _txtSn.Text.Trim();
            if (sn.Length == 0) sn = ProductionCenter.CurrentSerial;

            if (string.IsNullOrEmpty(sn) || !FreeSQLHelper.IsInitialized)
            {
                _grid.Rows.Clear();
                return;
            }

            try
            {
                List<WeldRecord> list = FreeSQLHelper.Top<WeldRecord>(100, r => r.SerialNo == sn, r => r.EndTime, false);

                _grid.SuspendLayout();
                _grid.Rows.Clear();
                foreach (WeldRecord record in list)
                {
                    int index = _grid.Rows.Add(record.EndTime,
                        record.Result == WeldResult.Ok ? "合格" : "NG",
                        record.AvgCurrent.ToString("0.0"),
                        record.AvgVoltage.ToString("0.0"),
                        record.RecordNo);

                    if (record.Result != WeldResult.Ok)
                        _grid.Rows[index].DefaultCellStyle.ForeColor = PageUi.ErrorColor;
                }
                _grid.ResumeLayout();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "加载条码焊接记录失败", "Production");
            }
        }

        private static string Dash(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "--" : text;
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BindCodeUC
            // 
            this.Name = "BindCodeUC";
            this.Size = new System.Drawing.Size(1662, 852);
            this.ResumeLayout(false);

        }
    }
}