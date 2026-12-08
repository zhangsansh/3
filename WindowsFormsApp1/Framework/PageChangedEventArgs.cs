using System;

namespace WindowsFormsApp1.Framework
{
    /// <summary>页面切换事件参数。</summary>
    public sealed class PageChangedEventArgs : EventArgs
    {
        public PageChangedEventArgs(PageBase previousPage, PageBase currentPage, bool isFirstOpen)
        {
            PreviousPage = previousPage;
            CurrentPage = currentPage;
            IsFirstOpen = isFirstOpen;
        }

        /// <summary>上一个页面，首次打开时为空。</summary>
        public PageBase PreviousPage { get; private set; }

        /// <summary>当前激活的页面。</summary>
        public PageBase CurrentPage { get; private set; }

        /// <summary>true 表示本次是页面实例的首次创建。</summary>
        public bool IsFirstOpen { get; private set; }
    }
}