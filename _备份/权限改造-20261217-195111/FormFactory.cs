using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Framework;

#region 使用说明
/*
## 使用示例
//统一接口
FormFactory.ShowInContainer<HomePageFrom>(panel1);
FormFactory.ShowInContainer<Form2>(panel1);

// 【1】独立窗体弹窗 Form
FormFactory.GetOrOpenForm<FormA>();
FormFactory.GetOrOpenForm(() => new FormB("参数"));
bool formIsOpen = FormFactory.IsFormOpened<FormA>();

// 【2】UserControl 弹出独立窗口
FormFactory.GetOrOpenControl<HomePageFrom>("首页弹窗");
bool ucPopupOpened = FormFactory.IsControlPopupOpened<HomePageFrom>();

// 【3】统一入口！不用区分是 UserControl 还是 Form
FormFactory.ShowInContainer<HomePageFrom>(panel1);
FormFactory.ShowInContainer<Form2>(panel1);

// 【4】分开调用（原有方法保留，兼容旧代码）
FormFactory.ShowControlInContainer<HomePageFrom>(panel1);
FormFactory.ShowFormInContainer<Form2>(panel1);

bool ucInContainer = FormFactory.IsControlInContainer<HomePageFrom>();
bool formInContainer = FormFactory.IsFormInContainer<Form2>();

// 清除容器显示（实例保留，下次复用）
FormFactory.ClearContainer(panel1);

// 销毁指定内嵌实例（释放资源，清缓存）
FormFactory.DisposeInnerControl<HomePageFrom>();
FormFactory.DisposeInnerForm<Form2>();

// 关闭所有弹出窗口（内嵌不受影响）
FormFactory.CloseAllPopupForms();

// 全部释放：关闭弹窗 + 释放所有内嵌控件、内嵌窗体
FormFactory.CloseAll();

// 【5】主窗体统一初始化时：先拿实例并自己持有引用，再按引用切换显示
var home = FormFactory.GetOrCreateInnerControl<HomePageUC>();
FormFactory.ShowInstanceInContainer(panel1, home);

// 【6】单例统一入口：UserControl / Form 都能取，同一类型永远是同一个对象
var page = FormFactory.GetInstance<HomePageUC>();
bool created = FormFactory.IsInstanceCreated<HomePageUC>();
FormFactory.DisposeInstance<HomePageUC>();   // 需要重建时才用
// 注：GetInstance<Form>() 返回的是内嵌形态（TopLevel=false），弹窗仍用 GetOrOpenForm
*/
#endregion

namespace WindowsFormsApp1
{
    /// <summary>
    /// 增强单实例工厂
    /// 支持：Form弹窗、UserControl弹窗、UserControl内嵌容器、Form内嵌容器
    /// 统一入口 ShowInContainer<T>（修复编译泛型约束报错）
    /// </summary>
    public static class FormFactory
    {
        // 弹窗缓存：Form弹窗 / UserControl包装的弹窗
        private static readonly Dictionary<Type, Form> _popupForms = new Dictionary<Type, Form>();

        // 内嵌缓存
        private static readonly Dictionary<Type, UserControl> _innerControls = new Dictionary<Type, UserControl>();
        private static readonly Dictionary<Type, Form> _innerForms = new Dictionary<Type, Form>();

        private static readonly object _lockObj = new object();

        #region ========== Form 独立弹窗 ==========
        public static T GetOrOpenForm<T>(Func<T> creator) where T : Form
        {
            Type formType = typeof(T);
            lock (_lockObj)
            {
                if (_popupForms.TryGetValue(formType, out Form existingForm))
                {
                    if (!existingForm.IsDisposed && existingForm.Visible)
                    {
                        existingForm.WindowState = FormWindowState.Normal;
                        existingForm.BringToFront();
                        existingForm.Activate();
                        return (T)existingForm;
                    }
                    _popupForms.Remove(formType);
                }

                T newForm = creator.Invoke();
                _popupForms[formType] = newForm;

                newForm.FormClosed += (s, e) =>
                {
                    lock (_lockObj)
                    {
                        if (_popupForms.ContainsKey(formType))
                            _popupForms.Remove(formType);
                    }
                };

                newForm.Show();
                return newForm;
            }
        }

        public static T GetOrOpenForm<T>() where T : Form, new()
        {
            return GetOrOpenForm(() => new T());
        }

        public static bool IsFormOpened<T>() where T : Form
        {
            Type formType = typeof(T);
            lock (_lockObj)
            {
                return _popupForms.TryGetValue(formType, out Form f)
                       && !f.IsDisposed && f.Visible;
            }
        }
        #endregion

        #region ========== UserControl 包装为弹窗 ==========
        public static Form GetOrOpenControl<TControl>(string title = "", int width = 800, int height = 600)
            where TControl : UserControl, new()
        {
            Type ctrlType = typeof(TControl);
            lock (_lockObj)
            {
                if (_popupForms.TryGetValue(ctrlType, out Form container))
                {
                    if (!container.IsDisposed && container.Visible)
                    {
                        container.WindowState = FormWindowState.Normal;
                        container.BringToFront();
                        container.Activate();
                        return container;
                    }
                    _popupForms.Remove(ctrlType);
                }

                container = new Form
                {
                    Text = title,
                    Size = new Size(width, height),
                    StartPosition = FormStartPosition.CenterScreen
                };
                var uc = new TControl();
                uc.Dock = DockStyle.Fill;
                container.Controls.Add(uc);

                _popupForms[ctrlType] = container;

                container.FormClosed += (s, e) =>
                {
                    lock (_lockObj)
                    {
                        if (_popupForms.ContainsKey(ctrlType))
                            _popupForms.Remove(ctrlType);
                    }
                };

                container.Show();
                return container;
            }
        }

        public static bool IsControlPopupOpened<TControl>() where TControl : UserControl
        {
            Type ctrlType = typeof(TControl);
            lock (_lockObj)
            {
                return _popupForms.TryGetValue(ctrlType, out Form f)
                       && !f.IsDisposed && f.Visible;
            }
        }
        #endregion

        #region ========== UserControl 内嵌到容器 ==========
        public static TControl GetOrCreateInnerControl<TControl>()
            where TControl : UserControl, new()
        {
            return (TControl)GetOrCreateControlCore(typeof(TControl));
        }

        /// <summary>
        /// UserControl 单例核心：按类型缓存，已释放的实例自动重建。
        /// 非泛型实现，供 GetInstance 统一入口复用。
        /// </summary>
        private static Control GetOrCreateControlCore(Type ctrlType)
        {
            if (ctrlType == null) throw new ArgumentNullException("ctrlType");

            lock (_lockObj)
            {
                if (_innerControls.TryGetValue(ctrlType, out UserControl uc))
                {
                    if (!uc.IsDisposed) return uc;
                    _innerControls.Remove(ctrlType);
                }

                UserControl created = (UserControl)Activator.CreateInstance(ctrlType);
                created.Dock = DockStyle.Fill;
                _innerControls[ctrlType] = created;
                return created;
            }
        }

        public static void ShowControlInContainer<TControl>(Control container)
            where TControl : UserControl, new()
        {
            if (container == null || container.IsDisposed)
                return;

            // 权限门：等级不够就不切换（容器里原来的页面原样保留），并给出统一提示
            if (!PermissionManager.CanOpenPage(typeof(TControl)))
            {
                PermissionManager.NotifyDenied(typeof(TControl));
                return;
            }

            container.SuspendLayout();
            container.Controls.Clear();

            var uc = GetOrCreateInnerControl<TControl>();
            uc.Dock = DockStyle.Fill;
            container.Controls.Add(uc);

            container.ResumeLayout();
        }

        /// <summary>
        /// 显示一个「已经创建好」的控件实例到容器里（不再按类型查缓存）。
        /// 适用于主窗体在初始化阶段就把所有页面实例化并持有字段引用的场景，
        /// 切换页面时直接复用该实例，零反射、零重复构造。
        /// </summary>
        /// <param name="container">容器，如 Panel</param>
        /// <param name="instance">由 GetOrCreateInnerControl 创建的页面实例</param>
        public static void ShowInstanceInContainer(Control container, Control instance)
        {
            if (container == null || container.IsDisposed)
                return;
            if (instance == null || instance.IsDisposed)
                return;

            // 权限门：已创建好的实例也要过一遍（主窗体 ShowPage 走的就是这个入口）
            if (!PermissionManager.CanOpenPage(instance.GetType()))
            {
                PermissionManager.NotifyDenied(instance.GetType());
                return;
            }

            container.SuspendLayout();
            container.Controls.Clear();

            instance.Dock = DockStyle.Fill;
            container.Controls.Add(instance);
            instance.BringToFront();

            container.ResumeLayout();
        }

        public static bool IsControlInContainer<TControl>() where TControl : UserControl
        {
            Type ctrlType = typeof(TControl);
            lock (_lockObj)
            {
                return _innerControls.TryGetValue(ctrlType, out var uc)
                       && !uc.IsDisposed
                       && uc.Parent != null;
            }
        }

        public static void DisposeInnerControl<TControl>() where TControl : UserControl
        {
            Type ctrlType = typeof(TControl);
            lock (_lockObj)
            {
                if (_innerControls.TryGetValue(ctrlType, out var uc))
                {
                    if (!uc.IsDisposed)
                        uc.Dispose();
                    _innerControls.Remove(ctrlType);
                }
            }
        }
        #endregion

        #region ========== Form 内嵌到容器（TopLevel=false） ==========
        public static TForm GetOrCreateInnerForm<TForm>()
            where TForm : Form, new()
        {
            return (TForm)GetOrCreateFormCore(typeof(TForm));
        }

        /// <summary>Form 单例核心：按类型缓存，已释放的实例自动重建。</summary>
        private static Control GetOrCreateFormCore(Type formType)
        {
            if (formType == null) throw new ArgumentNullException("formType");

            lock (_lockObj)
            {
                if (_innerForms.TryGetValue(formType, out Form frm))
                {
                    if (!frm.IsDisposed) return frm;
                    _innerForms.Remove(formType);
                }

                Form created = (Form)Activator.CreateInstance(formType);
                created.TopLevel = false;
                created.Dock = DockStyle.Fill;
                created.Visible = true;
                _innerForms[formType] = created;
                return created;
            }
        }

        public static void ShowFormInContainer<TForm>(Control container)
            where TForm : Form, new()
        {
            if (container == null || container.IsDisposed)
                return;

            // 权限门：与 UserControl 版一致
            if (!PermissionManager.CanOpenPage(typeof(TForm)))
            {
                PermissionManager.NotifyDenied(typeof(TForm));
                return;
            }

            container.SuspendLayout();
            container.Controls.Clear();

            var frm = GetOrCreateInnerForm<TForm>();
            container.Controls.Add(frm);

            container.ResumeLayout();
        }

        public static bool IsFormInContainer<TForm>() where TForm : Form
        {
            Type formType = typeof(TForm);
            lock (_lockObj)
            {
                return _innerForms.TryGetValue(formType, out var frm)
                       && !frm.IsDisposed
                       && frm.Parent != null;
            }
        }

        public static void DisposeInnerForm<TForm>() where TForm : Form
        {
            Type formType = typeof(TForm);
            lock (_lockObj)
            {
                if (_innerForms.TryGetValue(formType, out var frm))
                {
                    if (!frm.IsDisposed)
                        frm.Dispose();
                    _innerForms.Remove(formType);
                }
            }
        }
        #endregion

        #region ========== 统一单例入口：GetInstance ==========
        /// <summary>
        /// 统一单例入口：按类型返回全程序唯一的实例，UserControl / Form 都支持。
        ///
        /// 单例范围 = 进程级（静态字典）。同一个类型无论从主窗体、子页面还是哪里取，
        /// 拿到的都是同一个对象；只有显式 DisposeInstance 或实例被释放后才会重建。
        ///
        /// 注意：Form 走的是「内嵌」形态（TopLevel=false、Dock=Fill），
        /// 只用于放进 Panel 里显示；需要独立弹窗请用 GetOrOpenForm。
        /// </summary>
        /// <typeparam name="T">UserControl 或 Form，需有 public 无参构造</typeparam>
        public static T GetInstance<T>() where T : Control, new()
        {
            return (T)GetInstanceCore(typeof(T));
        }

        /// <summary>
        /// 非泛型版单例入口：类型来自运行时（例如主窗体用一张 Type[] 表批量预建页面，或页面用
        /// 按钮 Tag 里存的类型切换子页面）时用这个，不用写几十个泛型分支。
        /// 语义与 GetInstance&lt;T&gt;() 完全一致：同一类型永远返回同一个实例。
        /// </summary>
        /// <param name="pageType">UserControl 或 Form 类型</param>
        /// <returns>已缓存或新建的实例</returns>
        public static Control GetInstance(Type pageType)
        {
            return GetInstanceCore(pageType);
        }

        private static Control GetInstanceCore(Type type)
        {
            if (typeof(UserControl).IsAssignableFrom(type))
                return GetOrCreateControlCore(type);

            if (typeof(Form).IsAssignableFrom(type))
                return GetOrCreateFormCore(type);

            throw new ArgumentException($"类型 {type.Name} 不支持单例，仅支持 Form、UserControl");
        }

        /// <summary>该类型的单例是否已创建且未被释放。</summary>
        public static bool IsInstanceCreated<T>() where T : Control
        {
            Type type = typeof(T);
            lock (_lockObj)
            {
                if (_innerControls.TryGetValue(type, out UserControl uc)) return !uc.IsDisposed;
                if (_innerForms.TryGetValue(type, out Form frm)) return !frm.IsDisposed;
                return false;
            }
        }

        /// <summary>非泛型版：同上，类型在运行时给（主窗体按 Type[] 表批量预建时要先判断是否已存在）。</summary>
        public static bool IsInstanceCreated(Type pageType)
        {
            if (pageType == null) return false;

            lock (_lockObj)
            {
                if (_innerControls.TryGetValue(pageType, out UserControl uc)) return !uc.IsDisposed;
                if (_innerForms.TryGetValue(pageType, out Form frm)) return !frm.IsDisposed;
                return false;
            }
        }

        /// <summary>释放指定类型的单例；下次 GetInstance 会重新创建。</summary>
        public static void DisposeInstance<T>() where T : Control
        {
            Type type = typeof(T);
            lock (_lockObj)
            {
                if (_innerControls.TryGetValue(type, out UserControl uc))
                {
                    if (!uc.IsDisposed) uc.Dispose();
                    _innerControls.Remove(type);
                }

                if (_innerForms.TryGetValue(type, out Form frm))
                {
                    if (!frm.IsDisposed) frm.Dispose();
                    _innerForms.Remove(type);
                }
            }
        }
        #endregion

        #region ========== 统一入口：ShowInContainer 【修复版】 ==========
        /// <summary>
        /// 统一入口，自动区分是 UserControl 还是 Form
        /// </summary>
        /// <typeparam name="T">必须是 UserControl 或者 Form，且有无参构造</typeparam>
        /// <param name="container">容器，如 Panel</param>
        public static void ShowInContainer<T>(Control container) where T : Control, new()
        {
            var type = typeof(T);
            if (typeof(UserControl).IsAssignableFrom(type))
            {
                // 反射调用 ShowControlInContainer
                var method = typeof(FormFactory).GetMethod(nameof(ShowControlInContainer));
                var generic = method.MakeGenericMethod(type);
                generic.Invoke(null, new object[] { container });
            }
            else if (typeof(Form).IsAssignableFrom(type))
            {
                // 反射调用 ShowFormInContainer
                var method = typeof(FormFactory).GetMethod(nameof(ShowFormInContainer));
                var generic = method.MakeGenericMethod(type);
                generic.Invoke(null, new object[] { container });
            }
            else
            {
                throw new ArgumentException($"类型 {type.Name} 不支持内嵌，仅支持 Form、UserControl");
            }
        }

        /// <summary>
        /// 非泛型版的「取单例 + 放进容器」：与 ShowInContainer&lt;T&gt;(container) 等价，
        /// 但类型可以在运行时给（按钮 Tag、Type[] 表都可以）。
        ///
        /// 内部流程与泛型版一样，保证「不重复打开」：
        ///   1) GetInstanceCore 按类型查缓存，已有实例直接复用，没有才 new；
        ///   2) ShowInstanceInContainer 先清空容器再把实例 Dock 进去，
        ///      所以同一个页面反复切换不会在容器里堆出多份。
        /// </summary>
        /// <param name="container">宿主容器，如 splitContainer1.Panel2、panel1</param>
        /// <param name="pageType">页面类型，需继承 UserControl 或 Form 且有公开无参构造</param>
        /// <returns>真正显示出来的页面实例；容器或类型不合法时返回 null</returns>
        public static Control ShowInContainer(Control container, Type pageType)
        {
            if (container == null || container.IsDisposed) return null;
            if (pageType == null) return null;

            // 权限门：先判权限再取单例，权限不够直接返回 null（各页面已统一按 null 处理，不会 NRE）
            if (!PermissionManager.CanOpenPage(pageType))
            {
                PermissionManager.NotifyDenied(pageType);
                return null;
            }

            Control page = GetInstanceCore(pageType);
            if (page == null) return null;

            // Form 走内嵌形态，必须关掉 TopLevel 才能作为子控件加进容器
            Form form = page as Form;
            if (form != null)
            {
                form.TopLevel = false;
                form.Visible = true;
            }

            ShowInstanceInContainer(container, page);
            return page;
        }
        #endregion

        #region ========== 公共辅助、关闭、清理 ==========
        /// <summary>
        /// 清空容器显示内容（实例保留在缓存）
        /// </summary>
        public static void ClearContainer(Control container)
        {
            if (container == null || container.IsDisposed)
                return;
            container.Controls.Clear();
        }

        /// <summary>
        /// 关闭全部弹窗（内嵌不受影响）
        /// </summary>
        public static void CloseAllPopupForms()
        {
            lock (_lockObj)
            {
                var list = new List<Form>(_popupForms.Values);
                _popupForms.Clear();
                foreach (var f in list)
                {
                    if (!f.IsDisposed)
                        f.Close();
                }
            }
        }

        /// <summary>
        /// 释放所有内嵌 UserControl
        ///
        /// 【重要】不能直接 foreach 字典再 Dispose：
        /// 控件 Dispose 会触发它自己的 Disposed 事件，而页面类常常在 Disposed 里
        /// 回头调用 FormFactory.DisposeInstance/清理其它单例（例如 HomePageUC 会释放它托管的子页面），
        /// 这会改动 _innerControls，导致"集合已修改；可能无法执行枚举操作"。
        /// 所以先做一份快照并清空字典，再逐个释放——释放过程中谁再动字典都不会影响这次遍历。
        /// </summary>
        public static void DisposeAllInnerControls()
        {
            lock (_lockObj)
            {
                var snapshot = new List<UserControl>(_innerControls.Values);
                _innerControls.Clear();

                foreach (var uc in snapshot)
                {
                    if (!uc.IsDisposed)
                    {
                        try { uc.Dispose(); }
                        catch { /* 关闭阶段的异常不再向上抛，避免退出时报错 */ }
                    }
                }
            }
        }

        /// <summary>释放所有内嵌 Form（同样先快照再释放，理由见上）</summary>
        public static void DisposeAllInnerForms()
        {
            lock (_lockObj)
            {
                var snapshot = new List<Form>(_innerForms.Values);
                _innerForms.Clear();

                foreach (var frm in snapshot)
                {
                    if (!frm.IsDisposed)
                    {
                        try { frm.Dispose(); }
                        catch { }
                    }
                }
            }
        }

        /// <summary>
        /// 全部：关闭弹窗 + 释放所有内嵌
        /// </summary>
        public static void CloseAll()
        {
            CloseAllPopupForms();
            DisposeAllInnerControls();
            DisposeAllInnerForms();
        }
        #endregion
    }
}
