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
    /// MES 同步（新）：配置查询/上传地址，查看上传记录，手动补传。
    ///
    /// 焊接结果的上传是「焊完立即后台传」的，正常生产时这个页面只是看板；
    /// 网络断了或 MES 维护时，失败记录会攒在内存历史里，
    /// 这里按记录号补传，也能直接把地址改掉立刻生效（不用重启程序）。
    /// </summary>
    public class MesSyncUC : HomePageBase
    {
        #region 字段

        private CheckBox _chkEnabled;
        private TextBox _txtQueryUrl;
        private TextBox _txtUploadUrl;
        private NumericUpDown _numTimeout;
        private NumericUpDown _numRetry;
        private TextBox _txtToken;
        private CheckBox _chkQueryOnBind;

        private readonly Label _lblOk;
        private readonly Label _lblFail;
        private readonly Label _lblRate;
        private readonly Label _lblLast;

        private readonly TextBox _txtRecordNo;
        private readonly DataGridView _grid;
        private readonly Timer _timer = new Timer();

        /// <summary>防止重入：刷新时不要覆盖用户正在输入的内容</summary>
        private bool _loadingConfig;

        #endregion

        public MesSyncUC()
            : base("MES 同步", "焊接结果 HTTPS 上传记录与 MES 接口配置（改完点保存即生效）")
        {
            AddToolButton("保存配置", 84, true, (s, e) => SaveConfig());
            AddToolButton("重新载入", 84, false, (s, e) => { LoadConfig(); RefreshAll(); });
            AddToolButton("刷新", 70, false, (s, e) => RefreshAll());
            AddToolButton("导出记录", 88, false, (s, e) => PageUi.ExportCsv(_grid, "MES上传记录", this));

            Toolbar.Controls.Add(PageUi.Caption("记录号"));
            _txtRecordNo = new TextBox();
            _txtRecordNo.Width = 170;
            _txtRecordNo.Font = PageUi.BodyFont;
            _txtRecordNo.Margin = new Padding(0, 5, 6, 0);
            Toolbar.Controls.Add(_txtRecordNo);

            Button btnRetry = PageUi.FlatButton("补传", 62, false);
            btnRetry.Margin = new Padding(0, 5, 0, 0);
            btnRetry.Click += (s, e) => RetryUpload();
            Toolbar.Controls.Add(btnRetry);

            // 事件代码创建（避免 Designer 里还要拖一遍）
            _chkEnabled = new CheckBox();
            _txtQueryUrl = new TextBox();
            _txtUploadUrl = new TextBox();
            _numTimeout = new NumericUpDown();
            _numRetry = new NumericUpDown();
            _txtToken = new TextBox();
            _chkQueryOnBind = new CheckBox();

            BuildBody(out _lblOk, out _lblFail, out _lblRate, out _lblLast, out _grid);

            _timer.Interval = 3000;
            _timer.Tick += (s, e) => RefreshAll();
            Load += (s, e) => _timer.Start();

            MesGateway.Uploaded += OnUploaded;
            Disposed += (s, e) =>
            {
                _timer.Stop();
                _timer.Dispose();
                MesGateway.Uploaded -= OnUploaded;
            };
        }

        #region 生命周期

        protected override void OnPageLoad()
        {
            LoadConfig();
            RefreshAll();
            SetStatus(MesGateway.Config.Describe());
        }

        protected override void OnPageVisible()
        {
            RefreshAll();
        }

        private void OnUploaded(MesUploadLog log)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(new Action(RefreshAll));
                else RefreshAll();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        #endregion

        #region 界面

        private void BuildBody(out Label lblOk, out Label lblFail, out Label lblRate, out Label lblLast,
            out DataGridView grid)
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ---------- 配置卡片 ----------
            Panel configCard = PageUi.Card();
            configCard.Dock = DockStyle.Fill;
            configCard.Margin = new Padding(0, 0, 0, 12);
            configCard.Padding = new Padding(16, 8, 16, 10);

            TableLayoutPanel config = new TableLayoutPanel();
            config.Dock = DockStyle.Fill;
            config.BackColor = Color.Transparent;
            config.ColumnCount = 4;
            config.RowCount = 4;
            config.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            config.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            config.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            config.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 4; i++) config.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 0 ? 32F : 34F));

            Label title = new Label();
            title.Text = "MES 接口配置（写入 SettingsConfig.json 的 MES 节点）";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            title.ForeColor = PageUi.TextColor;
            title.TextAlign = ContentAlignment.MiddleLeft;

            _chkEnabled.Text = "启用 MES 对接（关闭后不查询、不上传）";
            _chkEnabled.Dock = DockStyle.Fill;
            _chkEnabled.Font = PageUi.BodyFont;
            _chkEnabled.ForeColor = PageUi.TextColor;
            _chkEnabled.AutoSize = false;

            config.Controls.Add(title, 0, 0);
            config.SetColumnSpan(title, 2);
            config.Controls.Add(_chkEnabled, 2, 0);
            config.SetColumnSpan(_chkEnabled, 2);

            AddConfigRow(config, 1, "查询地址", out _txtQueryUrl, "上传地址", out _txtUploadUrl);
            AddConfigRowNum(config, 2, "超时(秒)", out _numTimeout, "重试(次)", out _numRetry);

            _numTimeout.Minimum = 1;
            _numTimeout.Maximum = 600;
            _numRetry.Minimum = 0;
            _numRetry.Maximum = 10;

            Label tokenCaption = Caption("令牌");
            _txtToken.Dock = DockStyle.Fill;
            _txtToken.Font = PageUi.BodyFont;
            _txtToken.Margin = new Padding(0, 4, 10, 0);
            _txtToken.UseSystemPasswordChar = true;

            _chkQueryOnBind.Text = "绑码前先查 MES 产品信息（查不到不许生产）";
            _chkQueryOnBind.Dock = DockStyle.Fill;
            _chkQueryOnBind.Font = PageUi.BodyFont;
            _chkQueryOnBind.ForeColor = PageUi.TextColor;
            _chkQueryOnBind.AutoSize = false;

            config.Controls.Add(tokenCaption, 0, 3);
            config.Controls.Add(_txtToken, 1, 3);
            config.Controls.Add(_chkQueryOnBind, 2, 3);
            config.SetColumnSpan(_chkQueryOnBind, 2);

            configCard.Controls.Add(config);
            layout.Controls.Add(configCard, 0, 0);

            // ---------- KPI ----------
            TableLayoutPanel kpi = PageUi.KpiRow(
                PageUi.KpiCard("今日上传成功", out lblOk),
                PageUi.KpiCard("今日上传失败", out lblFail),
                PageUi.KpiCard("今日成功率", out lblRate),
                PageUi.KpiCard("最近一次", out lblLast));
            kpi.Margin = new Padding(0, 0, 0, 12);
            layout.Controls.Add(kpi, 0, 1);

            // ---------- 上传记录 ----------
            Panel gridCard = PageUi.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Margin = new Padding(0);

            Label gridTitle = new Label();
            gridTitle.Text = "上传记录（最近 200 条，新记录在上；失败行标红）";
            gridTitle.Dock = DockStyle.Top;
            gridTitle.Height = 34;
            gridTitle.TextAlign = ContentAlignment.MiddleLeft;
            gridTitle.Padding = new Padding(12, 0, 0, 0);
            gridTitle.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
            gridTitle.ForeColor = PageUi.TextColor;

            grid = PageUi.Grid();
            DataGridView g = grid;     // out 参数不能被 lambda 捕获
            PageUi.AddColumn(grid, "time", "时间", 105);
            PageUi.AddColumn(grid, "record", "记录号", 150);
            PageUi.AddColumn(grid, "sn", "条码", 140);
            PageUi.AddColumn(grid, "result", "结果", 50, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(grid, "elapsed", "耗时", 60, DataGridViewContentAlignment.MiddleRight);
            PageUi.AddColumn(grid, "attempts", "次数", 40, DataGridViewContentAlignment.MiddleCenter);
            PageUi.AddColumn(grid, "message", "说明", 300);
            g.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= g.Rows.Count) return;
                string recordNo = Convert.ToString(g.Rows[e.RowIndex].Cells["record"].Value);
                if (!string.IsNullOrEmpty(recordNo)) _txtRecordNo.Text = recordNo;
            };

            Panel gridInner = new Panel();
            gridInner.Dock = DockStyle.Fill;
            gridInner.Padding = new Padding(10, 0, 10, 10);
            gridInner.BackColor = Color.Transparent;
            gridInner.Controls.Add(grid);

            gridCard.Controls.Add(gridInner);
            gridCard.Controls.Add(gridTitle);
            layout.Controls.Add(gridCard, 0, 2);

            Body.Controls.Add(layout);
        }

        private Label Caption(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = PageUi.SubFont;
            label.ForeColor = PageUi.SubColor;
            return label;
        }

        private void AddConfigRow(TableLayoutPanel table, int row, string cap1, out TextBox box1,
            string cap2, out TextBox box2)
        {
            box1 = NewTextBox();
            table.Controls.Add(Caption(cap1), 0, row);
            table.Controls.Add(box1, 1, row);

            box2 = NewTextBox();
            table.Controls.Add(Caption(cap2), 2, row);
            table.Controls.Add(box2, 3, row);
        }

        private void AddConfigRowNum(TableLayoutPanel table, int row, string cap1, out NumericUpDown box1,
            string cap2, out NumericUpDown box2)
        {
            box1 = NewNumber();
            table.Controls.Add(Caption(cap1), 0, row);
            table.Controls.Add(box1, 1, row);

            box2 = NewNumber();
            table.Controls.Add(Caption(cap2), 2, row);
            table.Controls.Add(box2, 3, row);
        }

        private static TextBox NewTextBox()
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.Font = PageUi.BodyFont;
            box.Margin = new Padding(0, 4, 10, 0);
            return box;
        }

        private static NumericUpDown NewNumber()
        {
            NumericUpDown box = new NumericUpDown();
            box.Dock = DockStyle.Fill;
            box.Font = PageUi.BodyFont;
            box.Margin = new Padding(0, 4, 10, 0);
            return box;
        }

        #endregion

        #region 配置读写

        private void LoadConfig()
        {
            _loadingConfig = true;
            try
            {
                MesConfig cfg = MesGateway.Reload();
                _chkEnabled.Checked = cfg.Enabled;
                _txtQueryUrl.Text = cfg.QueryUrl;
                _txtUploadUrl.Text = cfg.UploadUrl;
                _numTimeout.Value = Math.Max(_numTimeout.Minimum, Math.Min(_numTimeout.Maximum, cfg.TimeoutSec));
                _numRetry.Value = Math.Max(_numRetry.Minimum, Math.Min(_numRetry.Maximum, cfg.Retry));
                _txtToken.Text = cfg.Token;
                _chkQueryOnBind.Checked = cfg.QueryOnBind;
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex, "载入 MES 配置失败", "MES");
                SetStatus("载入配置失败：" + ex.Message, true);
            }
            finally
            {
                _loadingConfig = false;
            }
        }

        private void SaveConfig()
        {
            if (_loadingConfig) return;

            Guard("保存 MES 配置", () =>
            {
                MesConfig cfg = new MesConfig();
                cfg.Enabled = _chkEnabled.Checked;
                cfg.QueryUrl = _txtQueryUrl.Text.Trim();
                cfg.UploadUrl = _txtUploadUrl.Text.Trim();
                cfg.TimeoutSec = (int)_numTimeout.Value;
                cfg.Retry = (int)_numRetry.Value;
                cfg.Token = _txtToken.Text.Trim();
                cfg.QueryOnBind = _chkQueryOnBind.Checked;

                if (cfg.Enabled && cfg.QueryUrl.Length > 0 && !IsHttpUrl(cfg.QueryUrl))
                {
                    SetStatus("查询地址必须以 http:// 或 https:// 开头", true);
                    return;
                }
                if (cfg.Enabled && cfg.UploadUrl.Length > 0 && !IsHttpUrl(cfg.UploadUrl))
                {
                    SetStatus("上传地址必须以 http:// 或 https:// 开头", true);
                    return;
                }

                MesGateway.Save(cfg);
                SetStatus("配置已保存并生效：" + MesGateway.Config.Describe());
                RefreshAll();
            });
        }

        private static bool IsHttpUrl(string url)
        {
            return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region 记录 / 补传

        private void RefreshAll()
        {
            if (IsDisposed || _loadingConfig) return;

            int ok, fail;
            MesGateway.GetTodayStats(out ok, out fail);

            _lblOk.Text = ok.ToString();
            _lblFail.Text = fail.ToString();
            _lblFail.ForeColor = fail > 0 ? PageUi.ErrorColor : PageUi.TextColor;
            _lblRate.Text = ok + fail == 0 ? "--" : (ok * 100.0 / (ok + fail)).ToString("0.0") + "%";

            List<MesUploadLog> logs = MesGateway.GetHistory(200);
            _lblLast.Text = logs.Count == 0
                ? "--"
                : (logs[0].Success ? "成功 " : "失败 ") + logs[0].Time.ToString("HH:mm:ss");

            _grid.SuspendLayout();
            _grid.Rows.Clear();
            foreach (MesUploadLog log in logs)
            {
                int index = _grid.Rows.Add(log.TimeText, log.RecordNo, log.SerialNo, log.ResultText,
                    log.ElapsedMs + "ms", log.Attempts, log.Message);
                if (!log.Success) _grid.Rows[index].DefaultCellStyle.ForeColor = PageUi.ErrorColor;
            }
            _grid.ResumeLayout();
        }

        /// <summary>按记录号从数据库取记录重新上传（MES 恢复后补数据用）</summary>
        private async void RetryUpload()
        {
            string recordNo = _txtRecordNo.Text.Trim();
            if (recordNo.Length == 0)
            {
                SetStatus("请先输入或双击表格填入记录号", true);
                return;
            }
            if (!RequireDb()) return;
            if (!MesGateway.Config.CanUpload)
            {
                SetStatus("未配置 MES 上传地址", true);
                return;
            }

            WeldRecord record = null;
            Guard("读取焊接记录", () =>
            {
                record = FreeSQLHelper.First<WeldRecord>(r => r.RecordNo == recordNo);
            });
            if (record == null)
            {
                SetStatus("数据库里没有记录：" + recordNo, true);
                return;
            }

            SetStatus("正在补传 " + recordNo + " ...");
            string message = "";
            long elapsed = 0;
            int attempts = 0;
            MesProduct product = ProductionCenter.CurrentProduct;
            string taskNo = ProductionCenter.CurrentTaskNo;

            bool ok = await Task.Run(() =>
                MesGateway.UploadWeld(record, product, taskNo, out message, out elapsed, out attempts));

            MesUploadLog item = new MesUploadLog();
            item.Time = DateTime.Now;
            item.SerialNo = record.SerialNo;
            item.RecordNo = record.RecordNo;
            item.Success = ok;
            item.Message = "[补传] " + message;
            item.ElapsedMs = elapsed;
            item.Attempts = attempts;
            MesGateway.AddManualLog(item);

            SetStatus(ok
                ? string.Format("补传成功：{0}（{1}ms，{2} 次）", recordNo, elapsed, attempts)
                : "补传失败：" + message, !ok);

            RefreshAll();
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MesSyncUC
            // 
            this.Name = "MesSyncUC";
            this.Size = new System.Drawing.Size(1662, 898);
            this.ResumeLayout(false);

        }
    }
}