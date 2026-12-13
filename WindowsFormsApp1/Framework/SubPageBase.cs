using System;
using System.Windows.Forms;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 二级子页面基类：只负责生命周期，不创建、不声明任何控件。
    ///
    /// 为什么把控件全部交给派生类自己的 Designer：
    ///   VS 设计器在解析 *.Designer.cs 时，只认识「当前类自己声明」的字段，
    ///   看不到基类里声明的 protected 字段，一旦在 Designer 里写 this.panelContent = new Panel()
    ///   就会报「变量 panelContent 未声明或从未赋值」，页面根本打不开。
    ///   所以现在约定：panelHeader / labelTitle / labelDescription / panelContent / labelPlaceholder
    ///   这 5 个字段一律由每个页面的 XxxUC.Designer.cs 自己声明、自己创建。
    ///
    /// 派生类的两个文件分工：
    ///   - XxxUC.Designer.cs：控件声明 + 坐标 + 属性 + InitializeComponent()，VS 设计器维护；
    ///   - XxxUC.cs        ：构造函数、OnPageLoaded()、OnPageShown()、按钮事件、查询逻辑。
    ///
    /// 生命周期：
    ///   - OnPageLoaded()：首次显示时执行一次（建表格列、读配置、订阅事件）；
    ///   - OnPageShown() ：每次显示都执行（刷新数据、恢复滚动位置）。
    /// 两者都由本基类统一触发，派生类只写 override，不用管 Visible / Load 的时序。
    /// </summary>
    public class SubPageBase : UserControl
    {
        /// <summary>OnPageLoaded 是否已经执行过（保证只执行一次）</summary>
        private bool _loaded;

        /// <summary>页面唯一标识：默认取类名，需要和业务编号对应时可以重写</summary>
        public virtual string PageKey
        {
            get { return GetType().Name; }
        }

        /// <summary>是否已经执行过首次加载</summary>
        public bool IsLoaded
        {
            get { return _loaded; }
        }

        /// <summary>
        /// 保证首次加载只跑一次。父页面切换显示前也可以主动调用。
        /// </summary>
        public void EnsurePageLoaded()
        {
            if (_loaded) return;
            _loaded = true;

            try
            {
                OnPageLoaded();
            }
            catch (Exception ex)
            {
                Helper.LogHelper.Error(ex, "子页面首次加载失败：" + PageKey, "Page");
            }
        }

        /// <summary>首次显示时执行一次：建表列、读配置、订阅事件</summary>
        protected virtual void OnPageLoaded()
        {
        }

        /// <summary>每次显示都会执行：刷新数据、恢复界面状态</summary>
        protected virtual void OnPageShown()
        {
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            EnsurePageLoaded();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible) return;

            EnsurePageLoaded();

            try
            {
                OnPageShown();
            }
            catch (Exception ex)
            {
                Helper.LogHelper.Error(ex, "子页面刷新失败：" + PageKey, "Page");
            }
        }
    }
}
