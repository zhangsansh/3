using System;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 主页面契约：子页面只能通过它访问主页面能力，避免页面直接依赖具体窗体类型。
    /// MainForm 实现本接口并通过 PageBase.Host 暴露给所有页面。
    /// </summary>
    public interface IMainHost
    {
        /// <summary>页面管理器，可用于查询其他已打开页面的实例。</summary>
        PageManager Pages { get; }

        /// <summary>主页面与所有子页面共享的会话数据。</summary>
        AppSession Session { get; }

        /// <summary>切换到指定页面；页面已存在时直接复用，不会重复创建。</summary>
        void NavigateTo(Type pageType, object parameter = null);

        /// <summary>切换到指定页面（泛型写法，推荐）。</summary>
        void NavigateTo<T>(object parameter = null) where T : PageBase, new();

        /// <summary>在顶部状态栏输出一条消息（线程安全）。</summary>
        void ShowStatus(string message);

        /// <summary>设置顶部标题（线程安全）。</summary>
        void SetTitle(string title);
    }
}