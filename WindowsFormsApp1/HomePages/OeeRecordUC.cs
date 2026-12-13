using System;
using System.Windows.Forms;
using WindowsFormsApp1.Framework;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// OEE记录：按班次 / 工单查询时间开动率、性能开动率与良品率。
    ///
    /// 代码分成两个文件：
    ///   - OEERecordUC.Designer.cs：设计代码，只有控件声明 / 位置 / 属性，可直接用 VS 设计器拖动；
    ///   - 本文件：逻辑代码，构造函数、事件处理、数据查询、校验都写在这里。
    /// 业务控件请加到 panelContent（基类 SubPageBase 的属性），加完把 labelPlaceholder 隐藏。
    /// </summary>
    public partial class OEERecordUC : SubPageBase
    {
        public OEERecordUC()
        {
            InitializeComponent();

        }

        /// <summary>首次显示：建表格列、读配置、订阅事件（全程序只执行一次）</summary>
        protected override void OnPageLoaded()
        {
            base.OnPageLoaded();

            // TODO: 在这里初始化本页的控件和数据
        }

        /// <summary>每次显示：刷新数据、恢复界面状态</summary>
        protected override void OnPageShown()
        {
            base.OnPageShown();

            // TODO: 在这里刷新界面数据
        }
    }
}
