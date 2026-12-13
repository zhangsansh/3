using System;
using System.Windows.Forms;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.DataPages
{
    /// <summary>
    /// 节能统计（节能统计：待机断电、气电消耗与节能措施成效。页的“节能统计”按钮）：
    /// 数据统计
    ///
    /// 代码分成两个文件：
    ///   - EnergySavingStatisticsUC.Designer.cs：设计代码，只有控件声明 / 位置 / 属性，可直接用 VS 设计器拖动；
    ///   - 本文件：逻辑代码，构造函数、事件处理、数据查询、校验都写在这里。
    /// 业务控件请加到 panelContent（基类 SubPageBase 的属性），加完把 labelPlaceholder 隐藏。
    ///
    /// 生命周期：实例由 FormFactory 单例缓存，父页面切换只是显示/隐藏，
    /// 所以「只做一次」的初始化放 OnPageLoaded()，「每次进来要刷新」的放 OnPageShown()。
    /// </summary>
    public partial class EnergySavingStatisticsUC : SubPageBase
    {
        public EnergySavingStatisticsUC()
        {
            InitializeComponent();

            // 标题栏文字已经写在 Designer 里，这里再赋一次值，保证用代码改标题时也一致
        }

        /// <summary>首次显示：建表格列、读配置、订阅事件（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            // TODO: 在这里初始化本页的控件和数据（例如给 DataGridView 建列、加载下拉框选项）
        }

        /// <summary>每次显示：刷新数据、恢复界面状态</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            // TODO: 在这里刷新界面数据（例如重新查询一次、恢复上次的筛选条件）
        }
    }
}