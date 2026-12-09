using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 上传设置：接口地址、重试策略、上传内容、认证与离线补传。
    /// 界面在 UploadSettingsUC.Designer.cs，本文件只负责 SettingsConfig.json 的读写绑定。
    /// </summary>
    public partial class UploadSettingsUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;

        public UploadSettingsUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("上传设置");

            _binder.BindCheck(chkUploadEnabled, "启用");
            _binder.BindCombo(cboUploadProtocol, "协议");
            _binder.BindText(txtUploadUrl, "服务器地址");
            _binder.BindCombo(cboUploadMethod, "方法");
            _binder.BindNumber(numUploadTimeout, "超时秒");
            _binder.BindNumber(numUploadRetry, "重试次数");
            _binder.BindNumber(numUploadRetryInterval, "重试间隔秒");
            _binder.BindNumber(numUploadBatch, "批量上传条数");
            _binder.BindCombo(cboUploadTiming, "上传时机");

            _binder.BindCheck(chkUpContentWeld, "上传内容.焊接记录");
            _binder.BindCheck(chkUpContentCurve, "上传内容.工艺曲线");
            _binder.BindCheck(chkUpContentAlarm, "上传内容.报警记录");
            _binder.BindCheck(chkUpContentCloud, "上传内容.云智判结果");
            _binder.BindCheck(chkUpContentLog, "上传内容.操作日志");
            _binder.BindNumber(numCurveSamples, "上传内容.曲线采样点数");

            _binder.BindCombo(cboAuthType, "认证.方式");
            _binder.BindText(txtAppKey, "认证.AppKey");
            _binder.BindText(txtAppSecret, "认证.AppSecret");
            _binder.BindNumber(numTokenExpire, "认证.Token有效期分钟");

            _binder.BindText(txtCacheDir, "离线缓存.缓存目录");
            _binder.BindNumber(numCacheLimit, "离线缓存.缓存上限MB");
            _binder.BindNumber(numRetryInterval, "离线缓存.补传间隔秒");
            _binder.BindNumber(numRetryConcurrency, "离线缓存.补传并发数");
            _binder.BindCheck(chkFailToManual, "离线缓存.失败后转人工");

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