using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 膜号设置：编码规则、扫码方式、长度与规格范围、标签打印。
    /// 界面在 FilmNumberSettingsUC.Designer.cs，本文件只负责 SettingsConfig.json 的读写绑定。
    /// </summary>
    public partial class FilmNumberSettingsUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;

        public FilmNumberSettingsUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("膜号设置");

            _binder.BindCheck(chkFilmEnabled, "启用");
            _binder.BindText(txtFilmPrefix, "前缀");
            _binder.BindText(txtFilmRule, "编码规则");
            _binder.BindNumber(numFilmSerialDigits, "流水号位数");
            _binder.BindNumber(numFilmStartSerial, "起始流水号");
            _binder.BindCheck(chkFilmDailyReset, "每日重置流水号");
            _binder.BindText(txtFilmExample, "示例");

            _binder.BindCombo(cboFilmSource, "来源");
            _binder.BindNumber(numScanTimeout, "扫码超时秒");
            _binder.BindCheck(chkAllowManual, "允许手工输入");
            _binder.BindCombo(cboManualCheck, "手工输入校验");
            _binder.BindCombo(cboDuplicateHandle, "重复膜号处理");
            _binder.BindCombo(cboNoScanHandle, "未扫码处理");

            _binder.BindNumber(numMinLength, "长度限制.最小");
            _binder.BindNumber(numMaxLength, "长度限制.最大");

            _binder.BindNumber(numFilmWidthMin, "规格范围.膜宽最小毫米");
            _binder.BindNumber(numFilmWidthMax, "规格范围.膜宽最大毫米");
            _binder.BindNumber(numFilmThickMin, "规格范围.膜厚最小毫米");
            _binder.BindNumber(numFilmThickMax, "规格范围.膜厚最大毫米");

            _binder.BindCheck(chkPrintEnabled, "打印.启用");
            _binder.BindText(txtPrinter, "打印.打印机");
            _binder.BindNumber(numPrintCopies, "打印.份数");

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