using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 页面管理器（页面容器）。
    /// 1. 统一创建页面并挂到指定容器（通常是主窗体中间的面板）；
    /// 2. 保证“一个页面只打开一次”：实例按类型缓存，重复打开只做激活，绝不重复 new；
    /// 3. 负责显示 / 隐藏 / 离开拦截 / 关闭回收；
    /// 4. 通过 PageChanged 事件通知主页面当前激活的是哪个页面。
    /// </summary>
    public sealed class PageManager : IDisposable
    {
        private readonly Control _container;
        private readonly IMainHost _host;
        private readonly Dictionary<Type, PageBase> _byType = new Dictionary<Type, PageBase>();
        private readonly Dictionary<string, PageBase> _byKey = new Dictionary<string, PageBase>(StringComparer.OrdinalIgnoreCase);
        private PageBase _current;
        private bool _disposed;

        public PageManager(Control container, IMainHost host)
        {
            if (container == null) throw new ArgumentNullException("container");
            if (host == null) throw new ArgumentNullException("host");
            _container = container;
            _host = host;
        }

        /// <summary>页面切换完成后触发。</summary>
        public event EventHandler<PageChangedEventArgs> PageChanged;

        /// <summary>当前显示的页面，没有页面时为空。</summary>
        public PageBase Current { get { return _current; } }

        /// <summary>当前已创建的页面数量。</summary>
        public int OpenedCount { get { return _byType.Count; } }

        /// <summary>
        /// 打开（切换）页面。页面已创建则直接复用并激活。
        /// 返回当前页面；若被当前页面拒绝离开则返回 null。
        /// </summary>
        public PageBase Navigate(Type pageType, object parameter = null)
        {
            if (pageType == null) throw new ArgumentNullException("pageType");
            if (_disposed) return null;
            if (!typeof(PageBase).IsAssignableFrom(pageType))
                throw new ArgumentException("页面类型必须继承 PageBase：" + pageType.FullName, "pageType");

            // 后台线程调用时转到 UI 线程
            if (_container.InvokeRequired)
            {
                _container.BeginInvoke(new Action(() => Navigate(pageType, parameter)));
                return null;
            }

            PageBase page;
            bool isFirstOpen = false;

            if (!_byType.TryGetValue(pageType, out page))
            {
                // 首次打开：创建实例并缓存，之后永远复用这一个实例
                page = (PageBase)Activator.CreateInstance(pageType);
                ((IPage)page).AttachHost(_host);
                page.Dock = DockStyle.Fill;
                page.Visible = false;
                _container.Controls.Add(page);
                _byType[pageType] = page;
                _byKey[page.PageKey] = page;
                isFirstOpen = true;
            }

            // 已经是当前页面：只置顶，不重复触发加载
            if (ReferenceEquals(_current, page))
            {
                page.BringToFront();
                return page;
            }

            // 当前页面有权拒绝离开（例如有未保存数据）
            if (_current != null && !_current.CanLeave()) return null;

            PageBase previous = _current;
            if (previous != null) previous.Visible = false;

            _current = page;
            page.Visible = true;
            page.BringToFront();

            if (isFirstOpen) page.LoadOnce(parameter);
            page.EnterPage(parameter);

            EventHandler<PageChangedEventArgs> handler = PageChanged;
            if (handler != null) handler(this, new PageChangedEventArgs(previous, page, isFirstOpen));
            return page;
        }

        /// <summary>打开（切换）指定页面，泛型写法。</summary>
        public PageBase Navigate<T>(object parameter = null) where T : PageBase, new()
        {
            return Navigate(typeof(T), parameter);
        }

        /// <summary>
        /// 关闭并销毁页面。页面拒绝离开时返回 false。
        /// </summary>
        public bool Close(Type pageType, bool force = false)
        {
            if (pageType == null) throw new ArgumentNullException("pageType");
            if (_disposed) return true;

            if (_container.InvokeRequired)
            {
                _container.BeginInvoke(new Action(() => Close(pageType, force)));
                return true;
            }

            PageBase page;
            if (!_byType.TryGetValue(pageType, out page)) return true;
            if (!force && !page.CanLeave()) return false;

            bool wasCurrent = ReferenceEquals(_current, page);
            _byType.Remove(pageType);
            if (!string.IsNullOrEmpty(page.PageKey)) _byKey.Remove(page.PageKey);
            if (wasCurrent) _current = null;

            _container.Controls.Remove(page);
            page.Closed();
            page.Dispose();
            return true;
        }

        /// <summary>关闭并销毁指定页面，泛型写法。</summary>
        public bool Close<T>(bool force = false) where T : PageBase
        {
            return Close(typeof(T), force);
        }

        /// <summary>关闭所有已创建的页面。</summary>
        public void CloseAll()
        {
            Type[] types = new Type[_byType.Count];
            _byType.Keys.CopyTo(types, 0);
            for (int i = 0; i < types.Length; i++)
            {
                Close(types[i], true);
            }
        }

        /// <summary>获取已创建的页面实例；未创建时返回 null（不会创建页面）。</summary>
        public T Get<T>() where T : PageBase
        {
            PageBase page;
            return _byType.TryGetValue(typeof(T), out page) ? (T)page : null;
        }

        /// <summary>按 PageKey 获取已创建的页面实例；未创建时返回 null。</summary>
        public PageBase Get(string pageKey)
        {
            PageBase page;
            return !string.IsNullOrEmpty(pageKey) && _byKey.TryGetValue(pageKey, out page) ? page : null;
        }

        /// <summary>试取页面实例，不创建。</summary>
        public bool TryGet<T>(out T page) where T : PageBase
        {
            PageBase existing;
            if (_byType.TryGetValue(typeof(T), out existing))
            {
                page = (T)existing;
                return true;
            }
            page = null;
            return false;
        }

        /// <summary>页面是否已经打开过。</summary>
        public bool IsOpened(Type pageType)
        {
            return pageType != null && _byType.ContainsKey(pageType);
        }

        /// <summary>页面是否已经打开过，泛型写法。</summary>
        public bool IsOpened<T>() where T : PageBase
        {
            return IsOpened(typeof(T));
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            CloseAll();
        }
    }
}