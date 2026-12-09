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
            InitializeEvents();
            InitializeSections();
        }

        /// <summary>当前是否处于编辑状态（点过“重置”且尚未保存）。</summary>
        public bool IsEditing
        {
            get { return _editing; }
        }

        private void InitializeEvents()
        {
            PositionSpeedUCbutton.Click += delegate { ShowSection(typeof(PositionSpeedUC)); };
            TimeSettingsUCbutton.Click += delegate { ShowSection(typeof(TimeSettingsUC)); };
            CommunicationSettingsUCbutton.Click += delegate { ShowSection(typeof(CommunicationSettingsUC)); };
            UploadSettingsUCbutton.Click += delegate { ShowSection(typeof(UploadSettingsUC)); };
            FilmNumberSettingsUCbutton.Click += delegate { ShowSection(typeof(FilmNumberSettingsUC)); };
            ProcessParametersUCbutton.Click += delegate { ShowSection(typeof(ProcessParametersUC)); };
            CloudAIJudgmentUCbutton.Click += delegate { ShowSection(typeof(CloudAIJudgmentUC)); };

            SaveSettingsbutton.Click += OnSaveSettings;
            ResetSettingsbutton.Click += OnResetSettings;
        }

        /// <summary>
        /// 初始化：预建 7 个分节控件，逐个把 SettingsConfig.json 的字段读进控件，
        /// 然后锁定为只读，最后显示第一节。
        /// </summary>
        private void InitializeSections()
        {
            SettingsConfigHelper.Reload();

            for (int i = 0; i < SectionTypes.Length; i++)
            {
                ISettingsSection section = ShowInPanel(SectionTypes[i]);
                if (section == null) continue;

                section.LoadFromConfig();
                if (!_created.Contains(section)) _created.Add(section);
            }

            ShowSection(typeof(PositionSpeedUC));
            SetEditing(false);
        }

        /// <summary>切换到指定设置页；实例由 FormFactory 缓存，重复切换不会重建，已填内容不丢失。</summary>
        private void ShowSection(Type sectionType)
        {
            if (sectionType == null) return;
            if (_currentType == sectionType) return;

            ISettingsSection section = ShowInPanel(sectionType);
            if (section == null) return;

            if (!_created.Contains(section)) _created.Add(section);

            _current = section;
            _currentType = sectionType;

            SetControlsEditable(section as Control, _editing);
        }

        /// <summary>
        /// 用 FormFactory 把页面放进右侧容器，再回取容器里的实例。
        /// 保持显式分支，避免用反射创建实例。
        /// </summary>
        private ISettingsSection ShowInPanel(Type sectionType)
        {
            if (sectionType == typeof(PositionSpeedUC))
                FormFactory.ShowControlInContainer<PositionSpeedUC>(panel2);
            else if (sectionType == typeof(TimeSettingsUC))
                FormFactory.ShowControlInContainer<TimeSettingsUC>(panel2);
            else if (sectionType == typeof(CommunicationSettingsUC))
                FormFactory.ShowControlInContainer<CommunicationSettingsUC>(panel2);
            else if (sectionType == typeof(UploadSettingsUC))
                FormFactory.ShowControlInContainer<UploadSettingsUC>(panel2);
            else if (sectionType == typeof(FilmNumberSettingsUC))
                FormFactory.ShowControlInContainer<FilmNumberSettingsUC>(panel2);
            else if (sectionType == typeof(ProcessParametersUC))
                FormFactory.ShowControlInContainer<ProcessParametersUC>(panel2);
            else if (sectionType == typeof(CloudAIJudgmentUC))
                FormFactory.ShowControlInContainer<CloudAIJudgmentUC>(panel2);
            else
                return null;

            return panel2.Controls.Count > 0 ? panel2.Controls[0] as ISettingsSection : null;
        }

        /// <summary>只读 / 可编辑切换：编辑态下全部输入控件可用，“保存”按钮也只在编辑态可用。</summary>
        private void SetEditing(bool editing)
        {
            _editing = editing;
            SaveSettingsbutton.Enabled = editing;

            for (int i = 0; i < _created.Count; i++)
            {
                SetControlsEditable(_created[i] as Control, editing);
            }
        }
        /// <summary>递归设置页面内所有输入控件的可用状态；只作用于输入控件，标签保持原样。</summary>
        private static void SetControlsEditable(Control root, bool editing)
        {
            if (root == null) return;

            foreach (Control child in root.Controls)
            {
                DataGridView grid = child as DataGridView;
                if (grid != null)
                {
                    // 表格用只读解锁，保持可滚动、可查看，只是不能改单元格
                    grid.ReadOnly = !editing;
                }
                else if (child is Button)
                {
                    // 「测试连接」这类纯读操作按钮用 Tag 标记，只读状态也允许点击
                    child.Enabled = editing || object.Equals(child.Tag, "AlwaysEnabled");
                }
                else if (child is TextBox || child is ComboBox || child is NumericUpDown ||
                         child is CheckBox || child is RadioButton ||
                         child is ListBox || child is DateTimePicker)
                {
                    child.Enabled = editing;
                }

                SetControlsEditable(child, editing);
            }
        }

        /// <summary>保存：把各分节控件里的内容写回 SettingsConfig.json，成功后锁回只读。</summary>
        private void OnSaveSettings(object sender, EventArgs e)
        {
            if (!_editing)
            {
                MessageBox.Show(this,
                    "当前为只读状态，请先点击“重置”读取配置并进入编辑状态。",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_current == null) return;

            // 提交控件里正在编辑的单元格，避免表格最后一行没写进配置
            DataGridView grid = FindEditingGrid(_current as Control);
            if (grid != null) CommitGridEdit(grid);

            bool saved;
            SettingsConfigHelper.BeginBatch();
            try
            {
                saved = SaveAllSections();
            }
            finally
            {
                // 计数归零时统一落盘，并触发一次 Saved，主窗体据此刷新运行参数
                SettingsConfigHelper.EndBatch();
            }

            if (!saved)
            {
                string reason = SettingsConfigHelper.LastError;
                MessageBox.Show(this,
                    "保存失败：" + Environment.NewLine +
                    (string.IsNullOrEmpty(reason) ? "请检查配置文件是否只读。" : reason),
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetEditing(false);

            // 落盘后按文件内容重新回填一次：文件里被自动补齐的键、被规范化的数值，
            // 页面上立刻就能看到，不用重开程序
            RefreshFromFile();

            MessageBox.Show(this,
                "设置已保存到：" + Environment.NewLine + SettingsConfigHelper.FilePath,
                "保存成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>重新读盘并把各分节控件回填（保存成功后、以及外部改动配置文件后调用）。</summary>
        public void RefreshFromFile()
        {
            SettingsConfigHelper.Reload();

            for (int i = 0; i < _created.Count; i++)
            {
                _created[i].LoadFromConfig();
            }

            SetControlsEditable(_current as Control, _editing);
        }

        /// <summary>把 7 个分节的控件内容全部写回配置（落盘由 EndBatch 统一完成）。</summary>
        private bool SaveAllSections()
        {
            for (int i = 0; i < _created.Count; i++)
            {
                if (!_created[i].SaveToConfig()) return false;
            }

            return true;
        }

        /// <summary>重置：重新读盘回填控件，并进入编辑状态，此后才能修改参数。</summary>
        private void OnResetSettings(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(this,
                "将重新读取配置文件并进入编辑状态，控件中未保存的修改会被覆盖，确定重置？",
                "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            SettingsConfigHelper.Reload();

            for (int i = 0; i < _created.Count; i++)
            {
                _created[i].LoadFromConfig();
            }

            SetEditing(true);
        }

        private static DataGridView FindEditingGrid(Control root)
        {
            if (root == null) return null;

            foreach (Control child in root.Controls)
            {
                DataGridView grid = child as DataGridView;
                if (grid != null && grid.IsCurrentCellInEditMode) return grid;

                DataGridView inner = FindEditingGrid(child);
                if (inner != null) return inner;
            }
            return null;
        }

        private static void CommitGridEdit(DataGridView grid)
        {
            try
            {
                grid.EndEdit();
            }
            catch (NullReferenceException)
            {
                // 页面尚无窗口句柄时 EndEdit 会抛 NRE，忽略即可，保存前会重新取值
            }
        }
    }
}