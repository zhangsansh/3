using System.Windows.Forms;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 页面基类。继承后即可被 PageManager 切换，并自带 Host（主页面引用）。
    /// </summary>
    public abstract class PageBase : UserControl, IPage
    {
        protected PageBase()
        {
            // 统一铺满容器；默认隐藏，由 PageManager 决定何时显示
            Dock = DockStyle.Fill;
            Visible = false;
        }

        /// <summary>页面唯一标识。</summary>
        public abstract string PageKey { get; }

        /// <summary>主页面引用，构造完成后由 PageManager 注入，页面中可直接使用。</summary>
        public IMainHost Host { get; private set; }

        /// <summary>是否已完成首次加载。</summary>
        public bool HasLoaded { get; private set; }

        void IPage.AttachHost(IMainHost host)
        {
            Host = host;
        }

        internal void LoadOnce(object parameter)
        {
            if (HasLoaded) return;
            HasLoaded = true;
            OnPageLoad(parameter);
        }

        internal void EnterPage(object parameter)
        {
            OnPageEnter(parameter);
        }

        internal bool CanLeave()
        {
            return OnPageLeave();
        }

        internal void Closed()
        {
            OnPageClosed();
        }

        #region IPage 显式实现（对外统一入口，内部转发给可重写的虚方法）

        void IPage.OnPageLoad(object parameter)
        {
            OnPageLoad(parameter);
        }

        void IPage.OnPageEnter(object parameter)
        {
            OnPageEnter(parameter);
        }

        bool IPage.OnPageLeave()
        {
            return OnPageLeave();
        }

        void IPage.OnPageClosed()
        {
            OnPageClosed();
        }

        #endregion

        /// <summary>首次创建时执行一次，适合做一次性初始化（绑定数据、启动服务等）。</summary>
        protected virtual void OnPageLoad(object parameter)
        {
        }

        /// <summary>每次显示时执行，适合刷新界面。</summary>
        protected virtual void OnPageEnter(object parameter)
        {
        }

        /// <summary>离开页面时执行，返回 false 可阻止离开（例如数据未保存）。</summary>
        protected virtual bool OnPageLeave()
        {
            return true;
        }

        /// <summary>页面实例销毁时执行，释放定时器、订阅等资源。</summary>
        protected virtual void OnPageClosed()
        {
        }
    }
}