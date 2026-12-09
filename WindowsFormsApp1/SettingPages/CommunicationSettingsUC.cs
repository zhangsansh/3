using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Helper;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 通讯设置：只保留 MainForm / RuntimeSettings 真正会读的参数，
    /// 每个控件与 SettingsConfig.json 的「通讯设置」分节一一对应，不多不少。
    /// 界面在 CommunicationSettingsUC.Designer.cs，本文件只负责读写绑定。
    ///
    /// 「数据库」分组说明：
    /// 1) 数据库文件支持相对路径（按 exe 所在目录解析）和绝对路径，填 "3.db" 就是程序根目录下的库；
    /// 2) 连接超时写进 SQLite 连接串的 Default Timeout，MainForm 初始化用的就是同一个拼串方法；
    /// 3) 测试连接读的是控件当前值（含未保存的修改），不会动正在运行的全局库实例。
    /// </summary>
    public partial class CommunicationSettingsUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;

        public CommunicationSettingsUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("通讯设置");

            // ---------- PLC（RuntimeSettings.Plc*）----------
            _binder.BindCheck(chkPlcEnabled, "PLC.启用");
            _binder.BindCombo(cboPlcModel, "PLC.型号");
            _binder.BindText(txtPlcIp, "PLC.IP地址");
            _binder.BindNumber(numPlcRack, "PLC.机架号");
            _binder.BindNumber(numPlcSlot, "PLC.槽号");
            _binder.BindNumber(numPlcPort, "PLC.端口");
            _binder.BindNumber(numPlcReadCycle, "PLC.读取周期毫秒");
            _binder.BindNumber(numPlcWriteCycle, "PLC.写入周期毫秒");
            _binder.BindNumber(numPlcTimeout, "PLC.超时毫秒");
            _binder.BindNumber(numPlcReconnect, "PLC.重连间隔秒");

            // ---------- PLC 的 DB 块号（RuntimeSettings.Db*）----------
            _binder.BindNumber(numDbWrite, "PLC.DB块号.写控制");
            _binder.BindNumber(numDbRead, "PLC.DB块号.读状态");
            _binder.BindNumber(numDbParam, "PLC.DB块号.工艺参数");

            // ---------- 上位机 TCP 服务（RuntimeSettings.Listen*）----------
            _binder.BindText(txtListenIp, "上位机TCP.监听IP");
            _binder.BindNumber(numListenPort, "上位机TCP.监听端口");

            // ---------- 上位系统 MES（RuntimeSettings.Mes*）----------
            _binder.BindCheck(chkMesEnabled, "上位系统MES.启用");
            _binder.BindText(txtMesIp, "上位系统MES.IP地址");
            _binder.BindNumber(numMesPort, "上位系统MES.端口");

            // ---------- 通用（CommLog / LogLevel / BufferCount / AutoReconnect）----------
            _binder.BindCheck(chkCommLog, "通用.通讯日志");
            _binder.BindCombo(cboLogLevel, "通用.日志级别");
            _binder.BindNumber(numOfflineCache, "通用.断线缓存条数");
            _binder.BindCheck(chkAutoReconnect, "通用.自动重连");

            // ---------- 数据库（RuntimeSettings.Db*）----------
            _binder.BindCheck(chkDbEnabled, "数据库.启用");
            _binder.BindText(txtDbFile, "数据库.文件");
            _binder.BindCheck(chkDbAutoSync, "数据库.自动建表");
            _binder.BindNumber(numDbTimeout, "数据库.连接超时秒");

            // 文件选择与连接测试：只改控件值，保存时仍由同一个 binder 落盘
            btnDbBrowse.Click += BtnDbBrowse_Click;
            btnDbTest.Click += BtnDbTest_Click;

            _binder.Load();
        }

        public bool IsDirty { get { return _binder.IsDirty; } }

        public void LoadFromConfig()
        {
            _binder.Load();
        }

        public bool SaveToConfig()
        {
            return _binder.Save();
        }

        #region 数据库辅助

        /// <summary>
        /// 把控件里的值取成一份快照。测试连接用「未保存」的值，
        /// 所以填完路径不必先点保存就能验证。
        /// </summary>
        private RuntimeSettings SnapshotFromUi()
        {
            RuntimeSettings snapshot = new RuntimeSettings();
            snapshot.DbEnabled = chkDbEnabled.Checked;
            snapshot.DbFile = txtDbFile.Text == null ? string.Empty : txtDbFile.Text.Trim();
            snapshot.DbAutoSync = chkDbAutoSync.Checked;
            snapshot.DbTimeoutSec = (int)numDbTimeout.Value;
            return snapshot;
        }

        private void BtnDbBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择数据库文件";
                dialog.Filter = "SQLite 数据库 (*.db;*.sqlite;*.sqlite3)|*.db;*.sqlite;*.sqlite3|所有文件 (*.*)|*.*";
                dialog.CheckFileExists = true;

                try
                {
                    string current = SnapshotFromUi().ResolveDbFile();
                    string dir = Path.GetDirectoryName(current);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) dialog.InitialDirectory = dir;
                    if (File.Exists(current)) dialog.FileName = Path.GetFileName(current);
                }
                catch
                {
                    // 路径非法时就用系统默认目录，不让浏览按钮失效
                }

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                txtDbFile.Text = MakeRelativeIfUnderBaseDir(dialog.FileName);
                ShowDbResult("尚未测试", false, true);
            }
        }

        private async void BtnDbTest_Click(object sender, EventArgs e)
        {
            RuntimeSettings snapshot = SnapshotFromUi();

            if (!snapshot.DbEnabled)
            {
                ShowDbResult("数据库已停用，未做连接测试", false, true);
                return;
            }

            if (string.IsNullOrWhiteSpace(snapshot.DbFile))
            {
                ShowDbResult("请先填写数据库文件", false, true);
                return;
            }

            string dbFile = snapshot.ResolveDbFile();
            if (!File.Exists(dbFile))
            {
                // 测试不会替你建库：路径写错时直接建文件，会把问题藏到后面
                ShowDbResult("数据库文件不存在：" + dbFile, false, false);
                return;
            }

            string oldText = btnDbTest.Text;
            btnDbTest.Enabled = false;
            btnDbTest.Text = "测试中...";
            lblDbTestResult.ForeColor = SystemColors.ControlText;
            lblDbTestResult.Text = "正在连接 " + dbFile + " ...";

            string error;
            try
            {
                // FreeSql 建连接是阻塞操作，放线程池执行，避免卡住界面
                string connStr = snapshot.BuildDbConnectionString();
                error = await Task.Run(() => FreeSQLHelper.TestConnection(connStr));
            }
            catch (Exception ex)
            {
                error = ex.GetType().Name + "：" + ex.Message;
            }
            finally
            {
                btnDbTest.Text = oldText;
                btnDbTest.Enabled = true;
            }

            if (string.IsNullOrEmpty(error))
            {
                ShowDbResult("连接成功：" + dbFile, true, false);
                LogHelper.Info("数据库连接测试成功：" + dbFile, "Database");
            }
            else
            {
                ShowDbResult("连接失败：" + error, false, false);
                LogHelper.Warn("数据库连接测试失败：" + dbFile + " → " + error, "Database");
            }
        }

        private void ShowDbResult(string message, bool success, bool neutral)
        {
            lblDbTestResult.Text = message;
            lblDbTestResult.ForeColor = neutral
                ? SystemColors.ControlText
                : (success ? Color.ForestGreen : Color.Firebrick);
        }

        /// <summary>程序目录下的文件写成相对路径，方便整包拷贝部署；其它位置保留绝对路径。</summary>
        private static string MakeRelativeIfUnderBaseDir(string fullPath)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory
                    .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                string full = Path.GetFullPath(fullPath);

                if (full.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase))
                    return full.Substring(baseDir.Length);

                return full;
            }
            catch
            {
                return fullPath;
            }
        }

        #endregion
    }
}