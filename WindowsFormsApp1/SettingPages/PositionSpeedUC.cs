using System;
using System.Windows.Forms;
using Helper.Config;

namespace WindowsFormsApp1.SettingPages
{
    /// <summary>
    /// 位置速度设置：轴参数、各工位速度、到位等待条件。
    /// 界面在 PositionSpeedUC.Designer.cs，本文件只负责 SettingsConfig.json 的读写绑定。
    /// </summary>
    public partial class PositionSpeedUC : UserControl, ISettingsSection
    {
        private readonly SettingsConfigHelper _binder;
        private readonly GridHandle _axes;

        public PositionSpeedUC()
        {
            InitializeComponent();

            _binder = new SettingsConfigHelper("位置速度");

            _binder.BindCombo(cboUnit, "单位");
            _binder.BindCombo(cboPositionMode, "定位方式");
            _binder.BindNumber(numTolerance, "到位允差");
            _binder.BindNumber(numPositionTimeout, "定位超时毫秒");
            _binder.BindNumber(numIdleSpeed, "空移速度");

            _axes = _binder.BindGrid(dgvAxes, "轴配置",
                new GridColumn("轴号", "轴号", typeof(string), "X", 55),
                new GridColumn("轴名称", "轴名称", typeof(string), "", 120),
                new GridColumn("回零速度", "回零速度", typeof(double), 300d, 80),
                new GridColumn("最大速度", "最大速度", typeof(double), 3000d, 80),
                new GridColumn("手动速度", "手动速度", typeof(double), 800d, 80),
                new GridColumn("点动速度", "点动速度", typeof(double), 50d, 80),
                new GridColumn("加速度", "加速度", typeof(double), 500d, 75),
                new GridColumn("脉冲当量", "脉冲当量", typeof(double), 0.01d, 80),
                new GridColumn("软限位正", "软限位正", typeof(double), 1000d, 80),
                new GridColumn("软限位负", "软限位负", typeof(double), 0d, 80),
                new GridColumn("回零方式", "回零方式", typeof(string), "原点开关+Z相", 130),
                new GridColumn("启用", "启用", typeof(bool), true, 55));

            _binder.BindNumber(numWeldStartSpeed, "各位置速度.焊接起点速度");
            _binder.BindNumber(numWeldSpeed, "各位置速度.焊接段速度");
            _binder.BindNumber(numRetractSpeed, "各位置速度.收弧段速度");
            _binder.BindNumber(numToolChangeSpeed, "各位置速度.换枪位速度");
            _binder.BindNumber(numLoadSpeed, "各位置速度.上下料位速度");
            _binder.BindNumber(numEscapeSpeed, "各位置速度.安全撤退速度");
            _binder.BindNumber(numDecelDistance, "各位置速度.减速提前距离");

            _binder.BindNumber(numCylinderTimeout, "等待条件.气缸到位超时毫秒");
            _binder.BindNumber(numAirDelay, "等待条件.气压就绪延时毫秒");

            btnAddAxis.Click += delegate { _axes.AddRow(); };
            btnDelAxis.Click += delegate { _axes.RemoveCurrentRow(); };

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