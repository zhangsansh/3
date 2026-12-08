using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Helper
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct PreviewRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;

        public PreviewRect(int width, int height)
        {
            Left = 0;
            Top = 0;
            Right = width;
            Bottom = height;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct PreviewMsg
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public int x;
        public int y;
    }

    [ComImport]
    [Guid("8895b1c6-b41f-4c1c-a562-0d564250836f")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPreviewHandler
    {
        void SetWindow(IntPtr hwnd, ref PreviewRect rect);
        void SetRect(ref PreviewRect rect);
        void DoPreview();
        void Unload();
        void SetFocus();
        void QueryFocus(out IntPtr phwnd);
        [PreserveSig]
        int TranslateAccelerator(ref PreviewMsg pmsg);
    }

    [ComImport]
    [Guid("b7d14566-0509-4cce-a71f-0a554233bd9b")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IInitializeWithFile
    {
        void Initialize([MarshalAs(UnmanagedType.LPWStr)] string filePath, uint mode);
    }

    /// <summary>
    /// PDF 预览宿主：调用系统为 .pdf 注册的预览处理程序（资源管理器预览窗格用的那套 COM 组件），
    /// 把页面直接画到指定 Panel 里，不需要浏览器控件。
    /// </summary>
    public sealed class PdfPreviewHost
    {
        private const string PreviewHandlerShellExKey = "{8895b1c6-b41f-4c1c-a562-0d564250836f}";
        private const uint StgmRead = 0;

        private IPreviewHandler _handler;
        private object _comObject;

        public bool IsActive
        {
            get { return _handler != null; }
        }

        /// <summary>在指定窗口里预览一个 PDF，失败时返回原因。</summary>
        public bool Open(string filePath, IntPtr hostHandle, Size size, out string error)
        {
            error = null;
            Close();

            if (hostHandle == IntPtr.Zero)
            {
                error = "宿主窗口尚未创建";
                return false;
            }

            try
            {
                Guid clsid;
                if (!TryGetHandlerClsid(filePath, out clsid))
                {
                    error = "系统未注册 PDF 预览组件（请确认已安装 WPS 或 Adobe Reader）";
                    return false;
                }

                Type comType = Type.GetTypeFromCLSID(clsid, true);
                if (comType == null)
                {
                    error = "无法加载 PDF 预览组件";
                    return false;
                }

                _comObject = Activator.CreateInstance(comType);

                var initializer = _comObject as IInitializeWithFile;
                if (initializer == null)
                {
                    error = "预览组件不支持按文件初始化";
                    Close();
                    return false;
                }
                initializer.Initialize(filePath, StgmRead);

                _handler = _comObject as IPreviewHandler;
                if (_handler == null)
                {
                    error = "预览组件接口不匹配";
                    Close();
                    return false;
                }

                var rect = new PreviewRect(Math.Max(1, size.Width), Math.Max(1, size.Height));
                _handler.SetWindow(hostHandle, ref rect);
                _handler.SetRect(ref rect);
                _handler.DoPreview();
                return true;
            }
            catch (Exception ex)
            {
                error = DescribeError(ex);
                Close();
                return false;
            }
        }

        /// <summary>
        /// 把常见的 COM 失败翻译成能指导操作的中文提示。
        /// </summary>
        private static string DescribeError(Exception ex)
        {
            const int ClassNotRegistered = unchecked((int)0x80040154);
            const int BadImageFormat = unchecked((int)0x8007000B);

            var com = ex as COMException;
            if (com != null && (com.HResult == ClassNotRegistered || com.HResult == BadImageFormat))
            {
                return "PDF 预览组件与程序位数不一致（本进程 " + (IntPtr.Size == 8 ? "64 位" : "32 位") +
                       "，系统没有对应位数的预览组件）。请把程序改为 64 位重新生成，或用「打开」交给系统程序查看。";
            }

            return ex.Message;
        }

        /// <summary>宿主尺寸变化时同步给预览组件。</summary>
        public void SetRect(Size size)
        {
            if (_handler == null)
            {
                return;
            }
            try
            {
                var rect = new PreviewRect(Math.Max(1, size.Width), Math.Max(1, size.Height));
                _handler.SetRect(ref rect);
            }
            catch
            {
                // 缩放失败不影响预览
            }
        }

        /// <summary>卸载预览并释放 COM 对象。</summary>
        public void Close()
        {
            if (_handler != null)
            {
                try { _handler.Unload(); }
                catch { }
                _handler = null;
            }
            if (_comObject != null)
            {
                try { Marshal.FinalReleaseComObject(_comObject); }
                catch { }
                _comObject = null;
            }
        }

        private static bool TryGetHandlerClsid(string filePath, out Guid clsid)
        {
            clsid = Guid.Empty;
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension))
            {
                return false;
            }

            using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(
                extension + "\\ShellEx\\" + PreviewHandlerShellExKey))
            {
                if (key != null)
                {
                    string value = Convert.ToString(key.GetValue(null));
                    if (Guid.TryParse(value, out clsid))
                    {
                        return true;
                    }
                }
            }

            // 部分软件只在当前用户下注册预览处理程序
            using (RegistryKey user = Registry.CurrentUser.OpenSubKey(
                "Software\\Classes\\" + extension + "\\ShellEx\\" + PreviewHandlerShellExKey))
            {
                if (user == null)
                {
                    return false;
                }
                string value = Convert.ToString(user.GetValue(null));
                return Guid.TryParse(value, out clsid);
            }
        }
    }
}