using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Helper;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 主页面（首页总览）—— 本版本改造为「通讯助手」工作台，一块页面覆盖四件事：
    ///   1）状态总览：数据库 / 设备 / PLC / TCP / MQTT / 上传 / 焊机 / 扫码枪 / MES 的状态、地址与说明；
    ///   2）日志查看：系统 + 各通讯协议 + 设备 / 页面 / 生产 / 设置，共 11 个分类分页，2 秒自动刷新；
    ///   3）指令发送：TCP 广播、MQTT 发布、HTTP POST，三种通道共用同一个输入框与结果面板；
    ///   4）启停与屏蔽：开始 / 停止生产、启停 TCP 监听、断开 / 重连 MQTT，以及按分类屏蔽日志显示。
    ///
    /// 与主窗体的关系：
    ///   · 状态数据来自 MainForm.GetProtocolStatusRows()，与顶部状态栏同一份判定，不会两边说法不一致；
    ///   · 启停 / 协议控制调用 MainForm 的 RequestStartProduction / RequestStopProduction /
    ///     RestartTcpListening / StopTcpListening / ReconnectMqtt / DisconnectMqtt，页面不碰私有字段；
    ///   · 发送走 MainForm 的 TcpBroadcast / MqttPublish / HttpPostJson，日志会同步落到对应文件夹。
    ///
    /// 代码分工：
    ///   - HomeMainUC.Designer.cs：控件声明 / 位置 / 属性，可直接用 VS 设计器拖动；
    ///   - 本文件：事件处理、日志读取、状态刷新、发送逻辑。
    /// 生命周期：实例由 FormFactory 单例缓存，「只做一次」的初始化放 OnPageLoaded()，
    ///           每次进来要刷新的放 OnPageShown()，页面不可见时定时器自动停，避免后台白跑。
    /// </summary>
    public partial class HomeMainUC : SubPageBase
    {
        /// <summary>一个日志分类：显示名、真实分类名（= Logs 下子文件夹名）、承载它的文本框、上次渲染的缓存</summary>
        private sealed class LogCategoryItem
        {
            public string Display;
            public string Category;
            public RichTextBox Box;
            public string Cache = string.Empty;
        }

        /// <summary>每个日志页最多显示的行数（避免大文件把界面拖慢）</summary>
        private const int LogTailLines = 400;

        /// <summary>每个日志文件只读末尾这么多字节（TCP 日志可能很大）</summary>
        private const int LogTailBytes = 96 * 1024;

        /// <summary>发送结果面板的最大字符数，超过就丢弃前半段</summary>
        private const int SendLogLimit = 60000;

        /// <summary>11 个日志分类（顺序 = 界面分页顺序）</summary>
        private readonly List<LogCategoryItem> _categories = new List<LogCategoryItem>();

        /// <summary>自动刷新定时器（2 秒）</summary>
        private readonly Timer _timer = new Timer();

        /// <summary>正在批量填充分类勾选列表，暂时忽略 ItemCheck 事件</summary>
        private bool _loadingFilter;

        /// <summary>刷新前选中的状态行，刷新后尽量还原，避免每 2 秒跳回第一行</summary>
        private int _selectedStatusRow = -1;

        public HomeMainUC()
        {
            InitializeComponent();

            _timer.Interval = 2000;
            _timer.Tick += Timer_Tick;
        }

        /// <summary>宿主主窗体；本控件在设计器里单独打开时为 null，所有入口都要判空</summary>
        private MainForm Host
        {
            get { return FindForm() as MainForm; }
        }

        // =====================================================================================
        // 生命周期
        // =====================================================================================

        /// <summary>首次显示：登记 11 个日志分类、填充过滤列表、初始化通道下拉、刷新一次状态与日志</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            BuildLogCategories();
            BuildLogFilter();

            comboProtocol.SelectedIndex = 0;      // 默认“TCP 广播”，同时触发提示文字
            RefreshStatusGrid();
            RefreshAllLogs(true);

            _timer.Start();
        }

        /// <summary>每次显示：刷新状态与日志（配置可能在设置页改过），并恢复定时刷新</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            RefreshStatusGrid();
            RefreshAllLogs(true);

            if (chkAutoRefresh.Checked) _timer.Start();
        }

        /// <summary>页面被切走时停掉定时器，避免不可见时还在读日志文件</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                if (chkAutoRefresh.Checked) _timer.Start();
            }
            else
            {
                _timer.Stop();
            }
        }

        // =====================================================================================
        // 日志分类与过滤
        // =====================================================================================

        /// <summary>
        /// 登记 11 个日志分类。分类名取 MainForm 的静态字段（值来自 SettingsConfig.json 的
        /// 「系统设置.日志.分类.*」），所以现场改了分类名，这里自动跟着变，不用改代码。
        /// </summary>
        private void BuildLogCategories()
        {
            AddCategory("系统", LogHelper.DefaultCategory, txtLogSystem);
            AddCategory("数据库", MainForm.LogDb, txtLogDatabase);
            AddCategory("PLC", MainForm.LogPlc, txtLogPlc);
            AddCategory("TCP", MainForm.LogTcp, txtLogTcp);
            AddCategory("MQTT", MainForm.LogMqtt, txtLogMqtt);
            AddCategory("HTTPS", MainForm.LogHttp, txtLogHttp);
            AddCategory("通讯", MainForm.LogComm, txtLogComm);
            AddCategory("设备", MainForm.LogDevice, txtLogDevice);
            AddCategory("页面", MainForm.LogPage, txtLogPage);
            AddCategory("生产", MainForm.LogProd, txtLogProd);
            AddCategory("设置", MainForm.LogSettings, txtLogSettings);
        }

        private void AddCategory(string display, string category, RichTextBox box)
        {
            if (box == null) return;

            _categories.Add(new LogCategoryItem
            {
                Display = display,
                Category = string.IsNullOrWhiteSpace(category) ? LogHelper.DefaultCategory : category.Trim(),
                Box = box
            });
        }

        /// <summary>填充右侧「显示 / 屏蔽」勾选列表：默认全选（全部显示）</summary>
        private void BuildLogFilter()
        {
            if (clbLogFilter.Items.Count > 0) return;

            _loadingFilter = true;
            try
            {
                foreach (LogCategoryItem item in _categories)
                {
                    clbLogFilter.Items.Add(item.Display, true);
                }
            }
            finally
            {
                _loadingFilter = false;
            }

            // 勾选变化 = 显示 / 屏蔽该分类日志（只影响界面，文件照常写入）
            clbLogFilter.ItemCheck += clbLogFilter_ItemCheck;
        }

        private void clbLogFilter_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_loadingFilter) return;
            if (e.Index < 0 || e.Index >= _categories.Count) return;

            LogCategoryItem item = _categories[e.Index];
            bool visible = e.NewValue == CheckState.Checked;

            // ItemCheck 触发时勾选状态还没生效，等消息循环回来再应用
            BeginInvoke(new Action(() => ApplyCategoryVisibility(item, visible)));
        }

        /// <summary>应用某个分类的屏蔽状态：屏蔽时清空并给出提示，恢复时立刻重新读一次日志</summary>
        private void ApplyCategoryVisibility(LogCategoryItem item, bool visible)
        {
            if (item == null || item.Box == null || item.Box.IsDisposed) return;

            if (visible)
            {
                item.Cache = string.Empty;
                RefreshOne(item, true);
                AppendSend("日志分类「" + item.Display + "」已恢复显示");
            }
            else
            {
                item.Cache = "muted";
                item.Box.Text = "分类「" + item.Display + "」已在界面屏蔽。"
                                + Environment.NewLine
                                + "文件仍在正常写入：Logs\\" + item.Category + "\\"
                                + DateTime.Now.ToString("yyyyMMdd") + ".log";
                AppendSend("日志分类「" + item.Display + "」已屏蔽显示（不影响写文件）");
            }
        }

        /// <summary>列表第 index 项是否允许显示（勾选=显示）</summary>
        private bool IsCategoryVisible(int index)
        {
            if (index < 0 || index >= clbLogFilter.Items.Count) return true;

            return clbLogFilter.GetItemChecked(index);
        }

        // =====================================================================================
        // 日志刷新
        // =====================================================================================

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!Visible)
            {
                _timer.Stop();
                return;
            }

            RefreshStatusGrid();

            if (chkAutoRefresh.Checked) RefreshAllLogs(false);
        }

        /// <summary>刷新全部分类；force=false 时内容没变就不重绘（避免滚动条每 2 秒跳到底）</summary>
        private void RefreshAllLogs(bool force)
        {
            for (int i = 0; i < _categories.Count; i++)
            {
                if (!IsCategoryVisible(i)) continue;

                RefreshOne(_categories[i], force);
            }

            labelLastRefresh.Text = "状态刷新：" + DateTime.Now.ToString("HH:mm:ss");
        }

        /// <summary>刷新单个分类：读文件尾部 → 与缓存比对 → 更新文本框并滚到底</summary>
        private void RefreshOne(LogCategoryItem item, bool force)
        {
            if (item == null || item.Box == null || item.Box.IsDisposed) return;

            string text = ReadLogTail(item.Category);

            if (!force && string.Equals(text, item.Cache, StringComparison.Ordinal)) return;

            item.Cache = text;
            item.Box.Text = text;
            item.Box.SelectionStart = item.Box.TextLength;
            item.Box.ScrollToCaret();
        }

        /// <summary>
        /// 读取某个分类当日日志的尾部内容。
        /// 只读文件末尾 96KB 再取最后 400 行：TCP 收包日志增长很快，整文件读取会越用越卡。
        /// 用 FileShare.ReadWrite 打开，避免和正在写日志的线程抢文件锁。
        /// </summary>
        private static string ReadLogTail(string category)
        {
            try
            {
                string root = LogHelper.BaseLogRoot;
                if (string.IsNullOrWhiteSpace(root))
                    root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, MainForm.LogRoot);

                string file = Path.Combine(root, category, DateTime.Now.ToString("yyyyMMdd") + ".log");

                if (!File.Exists(file))
                    return "（今日暂无该分类日志）" + Environment.NewLine + "文件：" + file;

                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    long length = fs.Length;
                    int take = (int)Math.Min(length, LogTailBytes);

                    fs.Seek(length - take, SeekOrigin.Begin);

                    byte[] buffer = new byte[take];
                    int read = fs.Read(buffer, 0, take);

                    string text = Encoding.UTF8.GetString(buffer, 0, read);

                    if (take < length)
                    {
                        // 第一行很可能是被截断的半行，丢掉
                        int firstBreak = text.IndexOf('\n');
                        if (firstBreak >= 0 && firstBreak + 1 < text.Length)
                            text = text.Substring(firstBreak + 1);

                        text = "……（文件较大，仅显示最后 " + (take / 1024) + " KB）" + Environment.NewLine + text;
                    }

                    // 只保留最后 LogTailLines 行
                    string[] lines = text.Replace("\r\n", "\n").Split('\n');
                    if (lines.Length > LogTailLines)
                    {
                        text = string.Join(Environment.NewLine, lines,
                            lines.Length - LogTailLines, LogTailLines);
                    }

                    return text;
                }
            }
            catch (Exception ex)
            {
                return "读取日志失败：" + ex.Message;
            }
        }

        // =====================================================================================
        // 状态总览
        // =====================================================================================

        /// <summary>
        /// 把主窗体的状态行（与顶部状态栏同源）填进表格，并按档位给“状态”列上色。
        /// 刷新前记住选中行，刷新后还原，方便一边点按钮一边看状态变化。
        /// </summary>
        private void RefreshStatusGrid()
        {
            MainForm host = Host;
            if (host == null) return;

            if (dgvStatus.CurrentRow != null) _selectedStatusRow = dgvStatus.CurrentRow.Index;

            IList<MainForm.ProtocolStatusRow> rows = host.GetProtocolStatusRows();

            dgvStatus.SuspendLayout();
            try
            {
                dgvStatus.Rows.Clear();

                foreach (MainForm.ProtocolStatusRow row in rows)
                {
                    int index = dgvStatus.Rows.Add(row.Name, row.State, row.Address, row.Detail);
                    DataGridViewRow gridRow = dgvStatus.Rows[index];

                    // 状态列按档位上色：绿=在线、红=离线、黄=未配置、灰=未启用
                    gridRow.Cells[1].Style.ForeColor = MainForm.ColorOf(row.Level);

                    // 说明列太长，放 ToolTip；双击行可把完整说明打到下方信息面板
                    gridRow.Cells[3].ToolTipText = row.Detail;
                }

                if (_selectedStatusRow >= 0 && _selectedStatusRow < dgvStatus.Rows.Count)
                {
                    dgvStatus.CurrentCell = dgvStatus.Rows[_selectedStatusRow].Cells[0];
                }
            }
            finally
            {
                dgvStatus.ResumeLayout();
            }

            // 按当前状态刷新两个协议开关按钮的文字，避免“已停止还显示停止”
            btnTcpToggle.Text = host.TcpListening ? "停止 TCP" : "启动 TCP";
            btnMqttToggle.Text = host.MqttStopped ? "重连 MQTT" : "断开 MQTT";
            btnStartProduction.Enabled = !host.IsRunning;

            labelLastRefresh.Text = "状态刷新：" + DateTime.Now.ToString("HH:mm:ss");
        }

        // =====================================================================================
        // 启停与屏蔽
        // =====================================================================================

        /// <summary>开始生产：等价于点顶部「开始」，主窗体会先做数据库/设备/PLC 校验</summary>
        private void btnStartProduction_Click(object sender, EventArgs e)
        {
            MainForm host = Host;
            if (host == null) return;

            AppendSend("→ 请求开始生产（与顶部「开始」等效）");
            host.RequestStartProduction();
            RefreshStatusGrid();
        }

        /// <summary>停止生产：运行中=停机；连接中=取消本次连接</summary>
        private void btnStopProduction_Click(object sender, EventArgs e)
        {
            MainForm host = Host;
            if (host == null) return;

            AppendSend("→ 请求停止生产（运行中=停机，连接中=取消连接）");
            host.RequestStopProduction();
            RefreshStatusGrid();
        }

        /// <summary>TCP 监听 启动 / 停止：停止后上位机无法再接入，PLC 与 MQTT 不受影响</summary>
        private void btnTcpToggle_Click(object sender, EventArgs e)
        {
            MainForm host = Host;
            if (host == null) return;

            if (host.TcpListening)
            {
                host.StopTcpListening();
                AppendSend("→ 已停止 TCP 监听（已连接客户端全部断开，可随时点「启动 TCP」恢复）");
            }
            else
            {
                bool ok = host.RestartTcpListening();
                AppendSend(ok
                    ? "→ TCP 监听已启动，端口：" + (host.Settings == null ? "?" : host.Settings.ListenPort.ToString())
                    : "→ TCP 监听启动失败：多为端口被占用，详见 TCP 日志");
            }

            RefreshStatusGrid();
        }

        /// <summary>MQTT 断开 / 重连：断开只是停掉连接，配置仍为启用，可随时重连</summary>
        private void btnMqttToggle_Click(object sender, EventArgs e)
        {
            MainForm host = Host;
            if (host == null) return;

            if (host.MqttStopped)
            {
                host.ReconnectMqtt();
                AppendSend("→ 已请求重连 MQTT（按当前配置连接，失败会自动重试）");
            }
            else
            {
                host.DisconnectMqtt();
                AppendSend("→ 已断开 MQTT（配置仍启用，点「重连 MQTT」恢复）");
            }

            RefreshStatusGrid();
        }

        // =====================================================================================
        // 查看信息
        // =====================================================================================

        private void btnShowDetail_Click(object sender, EventArgs e)
        {
            ShowSelectedDetail();
        }

        private void dgvStatus_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            ShowSelectedDetail();
        }

        /// <summary>把选中行的完整说明打到下方信息面板（含参数、端口、文件路径等）</summary>
        private void ShowSelectedDetail()
        {
            DataGridViewRow row = dgvStatus.CurrentRow;
            if (row == null)
            {
                AppendSend("未选中状态行：先在表格里点一行再查看详情");
                return;
            }

            string name = Convert.ToString(row.Cells[0].Value);
            string detail = Convert.ToString(row.Cells[3].Value);

            AppendSend("【" + name + "】" + detail);
        }

        private void btnRefreshStatus_Click(object sender, EventArgs e)
        {
            RefreshStatusGrid();
            RefreshAllLogs(true);
            AppendSend("已手动刷新状态与日志");
        }

        // =====================================================================================
        // 日志工具按钮
        // =====================================================================================

        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoRefresh.Checked)
            {
                _timer.Start();
                RefreshAllLogs(true);
            }
            else
            {
                _timer.Stop();
            }
        }

        private void btnReloadLog_Click(object sender, EventArgs e)
        {
            RefreshStatusGrid();
            RefreshAllLogs(true);
        }

        /// <summary>打开 Logs 根目录（现场排查时直接看原始文件）</summary>
        private void btnOpenLogFolder_Click(object sender, EventArgs e)
        {
            try
            {
                string root = LogHelper.BaseLogRoot;
                if (string.IsNullOrWhiteSpace(root))
                    root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, MainForm.LogRoot);

                if (!Directory.Exists(root))
                {
                    AppendSend("日志目录还不存在：" + root);
                    return;
                }

                Process.Start("explorer.exe", "\"" + root + "\"");
            }
            catch (Exception ex)
            {
                AppendSend("打开日志目录失败：" + ex.Message);
            }
        }

        /// <summary>清空当前日志页（只清界面，不动文件）</summary>
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            int index = tabLogs.SelectedIndex;
            if (index < 0 || index >= _categories.Count) return;

            LogCategoryItem item = _categories[index];
            if (item.Box == null || item.Box.IsDisposed) return;

            item.Cache = string.Empty;
            item.Box.Clear();
        }

        // =====================================================================================
        // 发送指令
        // =====================================================================================

        private void comboProtocol_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboProtocol.SelectedIndex)
            {
                case 0: // TCP 广播
                    txtTarget.Enabled = false;
                    txtTarget.Text = string.Empty;
                    toolTip1.SetToolTip(txtTarget, "TCP 广播不需要目标：内容会发给所有已连接的上位机客户端");
                    break;

                case 1: // MQTT
                    txtTarget.Enabled = true;
                    toolTip1.SetToolTip(txtTarget, "MQTT：目标填主题，例如 weld/command");
                    break;

                case 2: // HTTP
                    txtTarget.Enabled = true;
                    toolTip1.SetToolTip(txtTarget, "HTTP：目标填完整地址，例如 http://10.10.20.5:8080/api/weld/upload");
                    break;
            }
        }

        /// <summary>
        /// 发送：按通道分别调用主窗体的通讯方法，结果统一写到下方信息面板。
        /// 三个通道的实际收发日志由主窗体负责，分别落在 Logs\TCP、Logs\MQTT、Logs\HTTP。
        /// </summary>
        private void btnSend_Click(object sender, EventArgs e)
        {
            MainForm host = Host;
            if (host == null)
            {
                AppendSend("主窗体未就绪，无法发送");
                return;
            }

            string target = txtTarget.Text.Trim();
            string payload = txtPayload.Text;

            if (string.IsNullOrWhiteSpace(payload))
            {
                AppendSend("发送内容为空，已取消");
                return;
            }

            try
            {
                switch (comboProtocol.SelectedIndex)
                {
                    case 0: // TCP 广播
                        if (!host.TcpListening)
                        {
                            AppendSend("TCP 监听未启动，广播不会送达：先点「启动 TCP」");
                            return;
                        }

                        host.TcpBroadcast(payload);
                        AppendSend("TCP 广播已提交：" + Shorten(payload, 200));
                        break;

                    case 1: // MQTT 发布
                        if (target.Length == 0)
                        {
                            AppendSend("MQTT 主题为空：请在“目标”里填写主题");
                            return;
                        }

                        bool sent = host.MqttPublish(target, payload);
                        AppendSend((sent ? "MQTT 已发送 → " : "MQTT 未送达（已进离线缓存）→ ")
                                   + target + "：" + Shorten(payload, 200));
                        break;

                    case 2: // HTTP POST
                        if (target.Length == 0)
                        {
                            AppendSend("HTTP 地址为空：请在“目标”里填写完整 URL");
                            return;
                        }

                        HttpResult result = host.HttpPostJson(target, payload);
                        AppendSend(result.Success
                            ? string.Format("HTTP 成功：{0}，状态码 {1}，耗时 {2}ms", target, result.StatusCode, result.ElapsedMs)
                            : string.Format("HTTP 失败：{0}，原因 {1}", target, result.Error));
                        break;

                    default:
                        AppendSend("请先选择发送通道");
                        break;
                }
            }
            catch (Exception ex)
            {
                AppendSend("发送异常：" + ex.Message);
                LogHelper.Error(ex, "首页通讯助手发送失败", MainForm.LogComm);
            }
        }

        /// <summary>往信息面板追加一行带时间戳的记录，超过上限自动丢弃前半段</summary>
        private void AppendSend(string message)
        {
            if (txtSendLog == null || txtSendLog.IsDisposed) return;

            txtSendLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + message + Environment.NewLine);

            if (txtSendLog.TextLength > SendLogLimit)
            {
                txtSendLog.Text = txtSendLog.Text.Substring(txtSendLog.TextLength - SendLogLimit / 2);
            }

            txtSendLog.SelectionStart = txtSendLog.TextLength;
            txtSendLog.ScrollToCaret();
        }

        /// <summary>长内容截断，避免一条报文把信息面板刷满</summary>
        private static string Shorten(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (maxLength <= 0 || text.Length <= maxLength) return text;

            return text.Substring(0, maxLength) + "...（共 " + text.Length + " 字符）";
        }
    }
}
