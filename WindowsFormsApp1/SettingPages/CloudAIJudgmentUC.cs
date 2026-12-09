using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 云智判：云服务凭据、判定阈值、采集配置、判定策略与结果处理。
    /// 界面在 CloudAIJudgmentUC.Designer.cs，本文件只负责 SettingsConfig.json 的读写绑定。
    /// </summary>
    public partial class CloudAIJudgmentUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;

        public CloudAIJudgmentUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("云智判");

            _binder.BindCheck(chkEnabled, "启用");
            _binder.BindText(txtServiceUrl, "服务地址");
            _binder.BindText(txtAppKey, "AppKey");
            _binder.BindText(txtAppSecret, "AppSecret");
            _binder.BindText(txtModelName, "模型名称");
            _binder.BindText(txtModelVersion, "模型版本");

            _binder.BindNumber(numPassScore, "判定阈值.合格分");
            _binder.BindNumber(numWarnScore, "判定阈值.预警分");
            _binder.BindNumber(numPorositySens, "判定阈值.气孔敏感度");
            _binder.BindNumber(numUndercutSens, "判定阈值.咬边敏感度");
            _binder.BindNumber(numDiscontSens, "判定阈值.焊缝不连续敏感度");

            _binder.BindNumber(numImageCount, "采集配置.每组图像张数");
            _binder.BindCombo(cboResolution, "采集配置.图像分辨率");
            _binder.BindCheck(chkUploadCurve, "采集配置.上传工艺曲线");
            _binder.BindCheck(chkUploadRecord, "采集配置.上传焊接记录");
            _binder.BindNumber(numSamplePoints, "采集配置.采样点数");
            _binder.BindNumber(numCompressQuality, "采集配置.图像压缩质量");

            _binder.BindCombo(cboStrategy, "判定策略");
            _binder.BindNumber(numTimeout, "超时秒");
            _binder.BindNumber(numRetry, "失败重试次数");
            _binder.BindText(txtFallbackModel, "本地兜底模型");

            _binder.BindCheck(chkWriteBack, "结果处理.回写焊接记录");
            _binder.BindCheck(chkNgAlarm, "结果处理.NG自动报警");
            _binder.BindCheck(chkNgStopLine, "结果处理.NG是否停线");
            _binder.BindCheck(chkManualReview, "结果处理.人工复判");
            _binder.BindNumber(numReviewTimeout, "结果处理.复判超时分钟");

            _binder.BindNumber(numSyncPeriod, "统计.判定结果同步周期分钟");
            _binder.BindNumber(numRetainDays, "统计.保留天数");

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