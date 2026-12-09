using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Entity;
using Helper;
using WindowsFormsApp1.HomePages;
using WindowsFormsApp1.Production;

namespace WindowsFormsApp1.ProducePages
{
    /// <summary>
    /// 生产监控（新）：TCP 命令总控台 + 生产计数看板。
    ///
    /// 数据全部来自 ProductionCenter（工单/绑码/计数）与 TcpCommandServer（命令流水），
    /// 页面自己不查库、不解析命令，只负责显示和把手动操作转成同一条命令链路，
    /// 保证"页面点的"和"外部系统发来的"走的是完全一致的逻辑。
    /// </summary>
    public class ProduceMonitorUC : HomePageBase
    {
        #region 字段

        private readonly Label _lblTotal;
        private readonly Label _lblOk;
        private readonly Label _lblNg;
        private readonly Label _lblYield;
        private readonly Label _lblProgress;
        private readonly Label _lblClients;

        private readonly Label _lblTaskNo;
        private readonly Label _lblTaskStatus;
        private readonly Label _lblTaskQty;
        private readonly Label _lblTaskProduct;
        private readonly Label _lblSn;
        private readonly Label _lblProduct;
        private readonly Label _lblBatch;
        private readonly Label _lblBindTime;
        private readonly Label _lblEndpoint;
        private readonly ProgressBar _barTask;

        private readonly DataGridView _grid;
        private readonly TextBox _txtCommand;

        private readonly Timer _timer = new Timer();

        #endregion

        public ProduceMonitorUC()
            : base("生产监控", "TCP 命令收发、工单进度与生产计数实时看板")
        {
            AddToolButton("启动TCP", 84, true, (s, e) => StartTcp());
            AddToolButton("停止TCP", 84, false, (s, e) => StopTcp());
            AddToolButton("载入工单", 88, false, (s, e) => { ProductionCenter.LoadCurrentTask(); RefreshAll(); });
            AddToolButton("模拟合格", 84, false, (s, e) => SimulateWeld(true));
            AddToolButton("模拟不合格", 96, false, (s, e) => SimulateWeld(false));
            AddToolButton("导出命令", 88, false, (s, e) => PageUi.ExportCsv(_grid, "TCP命令记录", this));

            _txtCommand = new TextBox();
            _txtCommand.Width = 250;
            _txtCommand.Font = PageUi.BodyFont;
            _txtCommand.Margin = new Padding(12, 4, 6, 0);
            Toolbar.Controls.Add(PageUi.Caption("手工命令"));
            Toolbar.Controls.Add(_txtCommand);

            Button btnSend = PageUi.FlatButton("发送", 62, false);
            btnSend.Margin = new Padding(0, 4, 0, 0);
            btnSend.Click += (s, e) => SendCommand();
            Toolbar.Controls.Add(btnSend);

            BuildBody(out _lblTotal, out _lblOk, out _lblNg, out _lblYield, out _lblProgress, out _lblClients,
                      out _lblTaskNo, out _lblTaskStatus, out _lblTaskQty, out _lblTaskProduct, out _barTask,
                      out _lblSn, out _lblProduct, out _lblBatch, out _lblBindTime, out _lblEndpoint, out _grid);

            _timer.Interval = 2000;
            _timer.Tick += (s, e) => RefreshAll();
            Load += (s, e) =>
            {
                _timer.Start();
                if (ProductionCenter.CurrentTask == null) ProductionCenter.LoadCurrentTask();
            };

            TcpCommandServer.CommandLogged += OnCommandLogged;
            ProductionCenter.Changed += OnChanged;

            Disposed += (s, e) =>
            {
                _timer.Stop();
                _timer.Dispose();
                TcpCommandServer.CommandLogged -= OnCommandLogged;
                ProductionCenter.Changed -= OnChanged;
            };
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            RefreshAll();
            LoadLogs();
            SetStatus("命令示例：COUNT? / TASK#工单号 / BIND#条码 / WELD#OK（HELP 查看全部）");
        }

        protected override void OnPageVisible()
        {
            RefreshAll();
        }

        private void OnCommandLogged(TcpCommandLog log) { RunOnUi(LoadLogs); }
        private void OnChanged() { RunOnUi(RefreshAll); }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        #endregion

        #region 界面

        private void BuildBody(out Label lblTotal, out Label lblOk, out Label lblNg, out Label lblYield,
            out Label lblProgress, out Label lblClients,
            out Label lblTaskNo, out Label lblTaskStatus, out Label lblTaskQty, out Label lblTaskProduct,
            out ProgressBar barTask,
            out Label lblSn, out Label lblProduct, out Label lblBatch, out Label lblBindTime,
            out Label lblEndpoint, out DataGridView grid)
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 2;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("今日焊次（根）", out lblTotal),
                PageUi.KpiCard("良品", out lblOk),
                PageUi.KpiCard("不合格", out lblNg),
                PageUi.KpiCard("今日良率", out lblYield),
                PageUi.KpiCard("工单进度", out lblProgress),
                PageUi.KpiCard("TCP 客户端", out lblClients));
            layout.Controls.Add(kpi, 0, 0);
            layout.SetColumnSpan(kpi, 2);

            // 命令流水
            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);

            Label gridTitle = new Label();
            gridTitle.Text = "TCP 命令记录（最近 200 条，新记录在上）";
            gridTitle.Dock = DockStyle.Top;
            gridTitle.Height = 34;
            gridTitle.TextAlign = ContentAlignment.MiddleLeft;
            gridTitle.Padding = new Padding(12, 0, 0, 0);
            gridTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            gridTitle.ForeColor = PageUi.TextColor;

            grid = PageUi.Grid();
            DataGridView g = grid;     // out 参数不能被 lambda 捕获，先落到局部变量
            PageUi.AddColumn(grid, "time", "时间", 70);
            PageUi.AddColumn(grid, "remote", "来源", 90);
            PageUi.AddColumn(grid, "cmd", "命令", 170);
            PageUi.AddColumn(grid, "result", "结果", 45, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(grid, "reply", "应答", 300);
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= g.Rows.Count) return;
                object ok = g.Rows[e.RowIndex].Tag;
                if (ok is bool && !(bool)ok) e.CellStyle.ForeColor = PageUi.ErrorColor;
            };

            Panel gridInner = new Panel();
            gridInner.Dock = DockStyle.Fill;
            gridInner.Padding = new Padding(10, 0, 10, 10);
            gridInner.BackColor = Color.Transparent;
            gridInner.Controls.Add(grid);

            gridCard.Controls.Add(gridInner);
            gridCard.Controls.Add(gridTitle);
            layout.Controls.Add(gridCard, 0, 1);

            // 右侧：工单 + 绑码
            Panel infoCard = PageUi.Card();
            infoCard.Dock = DockStyle.Fill;
            infoCard.Margin = new Padding(12, 0, 0, 0);
            infoCard.Padding = new Padding(16, 8, 16, 10);

            TableLayoutPanel info = new TableLayoutPanel();
            info.Dock = DockStyle.Fill;
            info.BackColor = Color.Transparent;
            info.ColumnCount = 1;
            info.RowCount = 12;
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            info.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            Label title = new Label();
            title.Text = "当前工单 / 绑码 / 监听";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            title.ForeColor = PageUi.TextColor;
            title.TextAlign = ContentAlignment.MiddleLeft;
            info.Controls.Add(title, 0, 0);

            info.Controls.Add(Row("工单号", out lblTaskNo), 0, 1);
            info.Controls.Add(Row("工单状态", out lblTaskStatus), 0, 2);
            info.Controls.Add(Row("计划/完成", out lblTaskQty), 0, 3);
            info.Controls.Add(Row("工单产品", out lblTaskProduct), 0, 4);

            barTask = new ProgressBar();
            barTask.Dock = DockStyle.Fill;
            barTask.Minimum = 0;
            barTask.Maximum = 100;
            barTask.Style = ProgressBarStyle.Continuous;
            barTask.Margin = new Padding(0, 2, 0, 4);
            info.Controls.Add(barTask, 0, 5);

            info.Controls.Add(Row("产品条码", out lblSn), 0, 6);
            info.Controls.Add(Row("产品编码", out lblProduct), 0, 7);
            info.Controls.Add(Row("批次", out lblBatch), 0, 8);
            info.Controls.Add(Row("绑定时间", out lblBindTime), 0, 9);

            Label tip = new Label();
            tip.Dock = DockStyle.Fill;
            tip.Font = PageUi.SubFont;
            tip.ForeColor = PageUi.SubColor;
            tip.Text = "未绑码时 WELD 以 UNBOUND 记录，方便查漏扫。\r\n命令支持 # 或 , 分隔参数。";
            info.Controls.Add(tip, 0, 10);
            info.Controls.Add(Row("TCP 监听", out lblEndpoint), 0, 11);

            infoCard.Controls.Add(info);
            layout.Controls.Add(infoCard, 1, 1);

            Body.Controls.Add(layout);
        }

        private Control Row(string caption, out Label value)
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.BackColor = Color.Transparent;
            row.ColumnCount = 2;
            row.RowCount = 1;
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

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

            row.Controls.Add(cap, 0, 0);
            row.Controls.Add(value, 1, 0);
            return row;
        }

        #endregion

        #region 刷新

        private void RefreshAll()
        {
            if (IsDisposed) return;

            Guard("刷新生产监控", () =>
            {
                int total, ok, ng;
                ProductionCenter.GetTodayStats(out total, out ok, out ng);

                _lblTotal.Text = total.ToString();
                _lblOk.Text = ok.ToString();
                _lblNg.Text = ng.ToString();
                _lblNg.ForeColor = ng > 0 ? PageUi.ErrorColor : PageUi.TextColor;
                _lblYield.Text = total == 0 ? "--" : (ok * 100.0 / total).ToString("0.0") + "%";

                WeldTask task = ProductionCenter.CurrentTask;
                if (task == null)
                {
                    _lblProgress.Text = "--";
                    _barTask.Value = 0;
                    _lblTaskNo.Text = "未选择工单";
                    _lblTaskStatus.Text = "--";
                    _lblTaskQty.Text = "--";
                    _lblTaskProduct.Text = "--";
                }
                else
                {
                    _lblProgress.Text = task.PlanQty <= 0 ? "--" : task.Progress.ToString("0") + "%";
                    _barTask.Value = (int)Math.Max(0, Math.Min(100, task.Progress));
                    _lblTaskNo.Text = task.TaskNo;
                    _lblTaskStatus.Text = task.Status.ToText();
                    _lblTaskStatus.ForeColor = task.Status == TaskStatus.Running ? PageUi.OkColor : PageUi.TextColor;
                    _lblTaskQty.Text = task.PlanQty + " / " + task.FinishedQty;
                    _lblTaskProduct.Text = task.ProductId == 0 ? "未关联产品" : "产品ID " + task.ProductId;
                }

                int clients = TcpCommandServer.ClientCount;
                _lblClients.Text = clients.ToString();
                _lblClients.ForeColor = clients > 0 ? PageUi.OkColor : PageUi.TextColor;

                MesProduct product = ProductionCenter.CurrentProduct;
                _lblSn.Text = ProductionCenter.IsBound ? ProductionCenter.CurrentSerial : "未绑码";
                _lblSn.ForeColor = ProductionCenter.IsBound ? PageUi.Accent : PageUi.SubColor;
                _lblProduct.Text = product == null ? "--" : Dash((product.ProductCode + " " + product.ProductName).Trim());
                _lblBatch.Text = product == null ? "--" : Dash(ProductionCenter.CurrentBatch);
                _lblBindTime.Text = ProductionCenter.BindTime.HasValue
                    ? ProductionCenter.BindTime.Value.ToString("HH:mm:ss") : "--";

                _lblEndpoint.Text = (TcpCommandServer.IsRunning ? "监听中 " : "未启动 ") + TcpCommandServer.Endpoint;
            });
        }

        private static string Dash(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "--" : text;
        }

        private void LoadLogs()
        {
            if (IsDisposed) return;

            try
            {
                List<TcpCommandLog> logs = TcpCommandServer.GetLogs(200);
                _grid.SuspendLayout();
                _grid.Rows.Clear();
                foreach (TcpCommandLog log in logs)
                {
                    int index = _grid.Rows.Add(log.TimeText, log.Remote, log.Command, log.ResultText, log.Reply);
                    _grid.Rows[index].Tag = log.Success;
                }
                _grid.ResumeLayout();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "刷新 TCP 命令表失败", "TCP");
            }
        }

        #endregion

        #region 操作

        private void StartTcp()
        {
            Guard("启动 TCP 服务", () =>
            {
                string ip = PageUi.GetConfigString("通讯设置.上位机TCP.监听IP", "127.0.0.1");
                int port = (int)PageUi.GetConfigDouble("通讯设置.上位机TCP.监听端口", 8889);

                TcpCommandServer.Start(ip, port);
                SetStatus("TCP 服务已启动：" + TcpCommandServer.Endpoint);
                RefreshAll();
            });
        }

        private void StopTcp()
        {
            TcpCommandServer.Stop();
            SetStatus("TCP 服务已停止，外部命令将无法接入");
            RefreshAll();
        }

        private void SimulateWeld(bool ok)
        {
            string command = ok ? "WELD#OK" : "WELD#NG,code=201,desc=模拟气孔";
            string reply = TcpCommandServer.Execute(command, "local(页面)");
            SetStatus("已模拟：" + command + " → " + reply, !reply.StartsWith("OK"));
            LoadLogs();
            RefreshAll();
        }

        private void SendCommand()
        {
            string command = _txtCommand.Text.Trim();
            if (command.Length == 0)
            {
                SetStatus("请输入命令，例如 PING、COUNT?、TASK#工单号", true);
                return;
            }

            string reply = TcpCommandServer.Execute(command, "local(页面)");
            SetStatus(command + " → " + reply, !reply.StartsWith("OK"));
            _txtCommand.SelectAll();
            LoadLogs();
            RefreshAll();
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ProduceMonitorUC
            // 
            this.Name = "ProduceMonitorUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}