using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Helper.Config;
using WindowsFormsApp1.SettingPages;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 系统设置页容器：左侧按钮切换右侧设置控件，底部统一“保存 / 重置”。
    /// 页面实例与切换统一交给 FormFactory（内嵌 UserControl 单实例），
    /// 各设置控件只负责自己那一个分节的读写，配置文件访问由 Helper.Config.SettingsConfigHelper 完成。
    ///
    /// 交互约定：
    /// 1) 初始化时 7 个分节全部从 SettingsConfig.json 读取并填入控件，页面处于只读（锁定）状态；
    /// 2) 点击“重置”重新读盘并解锁，此后才能修改各页面参数；
    /// 3) 点击“保存”把各页面控件内容写回 SettingsConfig.json，写成功后再锁回只读。
    /// </summary>
    public partial class SettingPageUC : UserControl
    {
        /// <summary>7 个分节的显示顺序，初始化与保存都按这个顺序处理。</summary>
        private static readonly Type[] SectionTypes =
        {
            typeof(PositionSpeedUC),
            typeof(TimeSettingsUC),
            typeof(CommunicationSettingsUC),
            typeof(UploadSettingsUC),
            typeof(FilmNumberSettingsUC),
            typeof(ProcessParametersUC),
            typeof(CloudAIJudgmentUC)
        };

        private readonly List<ISettingsSection> _created = new List<ISettingsSection>();
        private ISettingsSection _current;
        private Type _currentType;
        private bool _editing;

        public SettingPageUC()
        {
            InitializeComponent();
        }
    }
}