using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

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
            Type ctrlType = typeof(TControl);
            lock (_lockObj)
            {
                if (_innerControls.TryGetValue(ctrlType, out var uc))
                {
                    if (!uc.IsDisposed)
                        return (TControl)uc;
                    _innerControls.Remove(ctrlType);
                }

                var newUc = new TControl();
                _innerControls[ctrlType] = newUc;
                return newUc;
            }
        }

        public static void ShowControlInContainer<TControl>(Control container)
            where TControl : UserControl, new()
        {
            if (container == null || container.IsDisposed)
                return;

            container.SuspendLayout();
            container.Controls.Clear();

            var uc = GetOrCreateInnerControl<TControl>();
            uc.Dock = DockStyle.Fill;
            container.Controls.Add(uc);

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
            Type formType = typeof(TForm);
            lock (_lockObj)
            {
                if (_innerForms.TryGetValue(formType, out var frm))
                {
                    if (!frm.IsDisposed)
                        return (TForm)frm;
                    _innerForms.Remove(formType);
                }

                var newForm = new TForm
                {
                    TopLevel = false,
                    Dock = DockStyle.Fill,
                    Visible = true
                };
                _innerForms[formType] = newForm;
                return newForm;
            }
        }

        public static void ShowFormInContainer<TForm>(Control container)
            where TForm : Form, new()
        {
            if (container == null || container.IsDisposed)
                return;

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
        /// </summary>
        public static void DisposeAllInnerControls()
        {
            lock (_lockObj)
            {
                foreach (var kv in _innerControls)
                {
                    if (!kv.Value.IsDisposed)
                        kv.Value.Dispose();
                }
                _innerControls.Clear();
            }
        }

        /// <summary>
        /// 释放所有内嵌 Form
        /// </summary>
        public static void DisposeAllInnerForms()
        {
            lock (_lockObj)
            {
                foreach (var kv in _innerForms)
                {
                    if (!kv.Value.IsDisposed)
                        kv.Value.Dispose();
                }
                _innerForms.Clear();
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
