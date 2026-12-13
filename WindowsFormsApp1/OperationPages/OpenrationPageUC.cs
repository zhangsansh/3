using System;
using System.Windows.Forms;

namespace WindowsFormsApp1.OperationPages
{
    /// <summary>
    /// 手动操作页（主窗体「手动操作」按钮进入）：左侧是 5 个模组操作按钮，右侧显示对应的操作画面。
    ///
    /// 单例约定：
    ///   1) 本控件由 MainForm 通过 FormFactory.GetInstance&lt;OpenrationPageUC&gt;() 取用，全程序只有一份；
    ///   2) 各子页面同样由 FormFactory 托管，切换走 FormFactory.ShowInContainer(容器, 类型)，
    ///      反复点击同一个按钮只是切回同一个实例，不会重复创建、不会叠加；
    ///   3) 子页面自己不做导航，导航入口全部集中在 InitializeNavigation()。
    /// </summary>
    public partial class OpenrationPageUC : UserControl
    {
        /// <summary>默认显示的子页面（进入本页时先看到的画面）</summary>
        private static readonly Type DefaultSubPage = typeof(MechanismOperationUC);

        /// <summary>当前显示的子页面类型；与目标相同且容器里已有控件时直接返回，避免清空重加造成闪烁</summary>
        private Type _currentSubPage;

        public OpenrationPageUC()
        {
            InitializeComponent();
            InitializeNavigation();
        }

        /// <summary>当前显示的子页面类型（供主窗体或其它页面判断）</summary>
        public Type CurrentSubPage
        {
            get { return _currentSubPage; }
        }

        /// <summary>
        /// 把左侧按钮和子页面类型一一挂上：
        /// 机构模组操作、Trace模组、SFC模组、压力曲线操作、焊接机模组。
        /// 统一走 SubPageButton_Click，按钮的 Tag 里存目标类型，不再为每个按钮写一个事件方法。
        /// </summary>
        private void InitializeNavigation()
        {
            Bind(MechanismOperationUCbutton, typeof(MechanismOperationUC));
            Bind(TraceUCbutton, typeof(TraceUC));
            Bind(OEEUCbutton, typeof(SFCModuleUC));
            Bind(PressureCurveUCbutton, typeof(PressureCurveUC));
            Bind(WeldingMachineUCbutton, typeof(WeldingMachineUC));

            ShowSubPage(DefaultSubPage);
        }

        /// <summary>绑定按钮：Tag 存子页面类型，先退订再订阅，保证同一处理程序只挂一次</summary>
        private void Bind(Button button, Type subPageType)
        {
            if (button == null || subPageType == null) return;

            button.Tag = subPageType;
            button.Click -= SubPageButton_Click;
            button.Click += SubPageButton_Click;
        }

        /// <summary>所有二级按钮的统一入口：从 Tag 取类型后切换</summary>
        private void SubPageButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            ShowSubPage(button.Tag as Type);
        }

        /// <summary>
        /// 切换右侧内容区。
        /// 实例由 FormFactory 进程级缓存：只有第一次真正 new，之后都是把同一个控件重新 Dock 进容器，
        /// 所以不会重复打开，也不会把旧页面的状态丢掉。
        /// </summary>
        /// <param name="subPageType">子页面类型，需继承 UserControl 且有公开无参构造</param>
        public void ShowSubPage(Type subPageType)
        {
            if (subPageType == null || IsDisposed || splitContainer1 == null) return;

            if (_currentSubPage == subPageType && splitContainer1.Panel2.Controls.Count > 0)
                return;

            Control page = FormFactory.ShowInContainer(splitContainer1.Panel2, subPageType);
            if (page == null) return;

            _currentSubPage = subPageType;
        }
    }
}