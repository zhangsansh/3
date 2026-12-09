using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 时间设置：系统校时、生产节拍、动作延时、数据保留。
    /// 界面在 TimeSettingsUC.Designer.cs，本文件只负责 SettingsConfig.json 的读写绑定。
    /// </summary>
    public partial class TimeSettingsUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;

        public TimeSettingsUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("时间设置");

            _binder.BindText(txtSystemTime, "系统时间");
            _binder.BindCombo(cboTimeZone, "时区");

            _binder.BindCheck(chkNtpEnabled, "自动校时.启用");
            _binder.BindText(txtNtpServer, "自动校时.校时服务器");
            _binder.BindNumber(numNtpPort, "自动校时.端口");
            _binder.BindNumber(numNtpInterval, "自动校时.同步间隔分钟");
            _binder.BindNumber(numNtpMaxOffset, "自动校时.最大允许偏差毫秒");
            _binder.BindNumber(numNtpRetry, "自动校时.失败重试次数");

            _binder.BindNumber(numCycleWeld, "节拍设定.单根焊接节拍秒");
            _binder.BindNumber(numCycleChange, "节拍设定.换枪时间秒");
            _binder.BindNumber(numCycleLoad, "节拍设定.上下料时间秒");
            _binder.BindNumber(numShiftHours, "节拍设定.整班计划工时小时");
            _binder.BindTextList(txtShifts, "节拍设定.班次");

            _binder.BindNumber(numArcPre, "动作延时.引弧提前毫秒");
            _binder.BindNumber(numArcStable, "动作延时.起弧稳定毫秒");
            _binder.BindNumber(numArcStop, "动作延时.收弧延时毫秒");
            _binder.BindNumber(numGasPre, "动作延时.气体提前秒");
            _binder.BindNumber(numGasPost, "动作延时.气体滞后秒");
            _binder.BindNumber(numTorchLift, "动作延时.焊枪抬升延时毫秒");

            _binder.BindNumber(numKeepWeld, "数据保留.焊接记录保留天数");
            _binder.BindNumber(numKeepCurve, "数据保留.曲线数据保留天数");
            _binder.BindNumber(numKeepLog, "数据保留.日志保留天数");
            _binder.BindText(txtCleanTime, "数据保留.自动清理时刻");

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