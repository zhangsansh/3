using System.ComponentModel;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 主页面与所有子页面共享的会话数据（全局单例）。
    /// 主页面、任意页面都能直接读写；属性变更会触发 PropertyChanged，界面可实时响应。
    /// </summary>
    public sealed class AppSession : INotifyPropertyChanged
    {
        /// <summary>全局唯一实例。</summary>
        public static readonly AppSession Current = new AppSession();

        private string _deviceName = "焊接机-01";
        private string _lineName = "一号产线";
        private string _userName = "admin";
        private Entity.User _currentUser;

        private AppSession()
        {
        }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>当前设备名称。</summary>
        public string DeviceName
        {
            get { return _deviceName; }
            set { Set(ref _deviceName, value, "DeviceName"); }
        }

        /// <summary>当前产线名称。</summary>
        public string LineName
        {
            get { return _lineName; }
            set { Set(ref _lineName, value, "LineName"); }
        }

        /// <summary>当前登录用户名。</summary>
        public string UserName
        {
            get { return _userName; }
            set { Set(ref _userName, value, "UserName"); }
        }

        /// <summary>当前登录用户实体（可为空）。</summary>
        public Entity.User CurrentUser
        {
            get { return _currentUser; }
            set { Set(ref _currentUser, value, "CurrentUser"); }
        }

        private void Set<T>(ref T field, T value, string propertyName)
        {
            if (object.Equals(field, value)) return;
            field = value;
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}