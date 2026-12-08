namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 可切换页面（UserControl）的统一契约。
    /// 所有需要在主页面中切换的用户控件都继承 PageBase，由 PageManager 统一管理生命周期。
    /// </summary>
    public interface IPage
    {
        /// <summary>页面唯一标识（同名会被视为同一页面，建议用中文短名，如“实时监控”）。</summary>
        string PageKey { get; }

        /// <summary>宿主（主页面）引用，页面通过它回调主页面并访问共享数据。</summary>
        IMainHost Host { get; }

        /// <summary>由 PageManager 注入宿主，页面内部不要自行调用。</summary>
        void AttachHost(IMainHost host);

        /// <summary>页面实例首次创建后调用一次。</summary>
        void OnPageLoad(object parameter);

        /// <summary>每次切换到本页面时调用（首次显示也会调用）。</summary>
        void OnPageEnter(object parameter);

        /// <summary>离开本页面（切换或关闭）时调用，返回 false 表示拒绝离开。</summary>
        bool OnPageLeave();

        /// <summary>页面实例被销毁时调用。</summary>
        void OnPageClosed();
    }
}