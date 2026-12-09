using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 工艺参数：默认配方、下发校验策略与参数量表。
    /// 界面在 ProcessParametersUC.Designer.cs，本文件只负责 SettingsConfig.json 的读写绑定。
    /// </summary>
    public partial class ProcessParametersUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;
        private GridHandle _gridParams;

        public ProcessParametersUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("工艺参数");

            _binder.BindText(txtDefaultRecipe, "默认配方");
            _binder.BindText(txtRecipeRule, "配方编号规则");
            _binder.BindCombo(cboOverLimitHandle, "参数超限处理");
            _binder.BindCheck(chkVerifyReadback, "下发校验回读");
            _binder.BindCombo(cboModifyPermission, "修改权限");
            _binder.BindCheck(chkModifyTrace, "修改留痕");

            _gridParams = _binder.BindGrid(dgvParams, "参数列表",
                new GridColumn("参数键", "键", typeof(string), "", 150),
                new GridColumn("名称", "名称", typeof(string), "", 130),
                new GridColumn("值", "值", typeof(string), "", 90),
                new GridColumn("单位", "单位", typeof(string), "", 70),
                new GridColumn("下限", "下限", typeof(double), 0d, 90),
                new GridColumn("上限", "上限", typeof(double), 100d, 90),
                new GridColumn("启用", "启用", typeof(bool), false, 60));

            btnAddParam.Click += btnAddParam_Click;
            btnDelParam.Click += btnDelParam_Click;

            _binder.Load();
        }

        private void btnAddParam_Click(object sender, EventArgs e)
        {
            _gridParams.AddRow();
        }

        private void btnDelParam_Click(object sender, EventArgs e)
        {
            if (dgvParams.CurrentRow == null)
            {
                MessageBox.Show("请先选中要删除的参数行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("确定删除选中的工艺参数？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes)
            {
                return;
            }

            _gridParams.RemoveCurrentRow();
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