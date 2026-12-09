using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 通讯设置：只保留 MainForm / RuntimeSettings 真正会读的参数，
    /// 每个控件与 SettingsConfig.json 的「通讯设置」分节一一对应，不多不少。
    /// 界面在 CommunicationSettingsUC.Designer.cs，本文件只负责读写绑定。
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
    }
}