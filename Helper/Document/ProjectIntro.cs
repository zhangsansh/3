using System;
using System.Collections.Generic;
using System.Text;

namespace Helper
{
    /// <summary>
    /// 项目简介文本：页面点「项目简介」时显示的内容，集中在这里维护，
    /// 改版本号、改功能清单只动这一个文件。
    /// </summary>
    public static class ProjectIntro
    {
        /// <summary>程序版本号，改版本时同步修改这里。</summary>
        public const string Version = "1.0.0";

        public static string BuildText()
        {
            var builder = new StringBuilder();

            builder.AppendLine("焊接机上位机系统  V" + Version);
            builder.AppendLine("版本 v" + Version + "    构建日期 " + BuildDate + "    运行环境 Windows + .NET Framework 4.7.2 / WinForms");
            builder.AppendLine();

            builder.AppendLine("一、项目简介");
            builder.AppendLine("本系统是焊接机产线的上位机监控与管理软件，采用 C# WinForms + FreeSql（SQLite） + S7.Net 架构：");
            builder.AppendLine("向下通过西门子 S7 协议采集焊机运行参数、下发焊接工艺配方；向上提供产线概览、实时曲线、");
            builder.AppendLine("报警处理、焊接记录追溯与用户权限管理。界面按「主页面 + 功能页面」分区，各功能页以用户控件");
            builder.AppendLine("形式加载在主窗体内容区，同一页面在运行期间只创建一次，重复打开仅切换显示，来回切换不丢失状态。");
            builder.AppendLine();

            builder.AppendLine("二、功能模块");
            AppendModule(builder, "主页面（HomePage）", "产线概览：设备运行状态、关键指标与常用入口。");
            AppendModule(builder, "数据页面（DataPage）", "焊接数据查询、条件筛选与结果导出。");
            AppendModule(builder, "监控页面（MonitionPage）", "实时曲线、采样刷新与设备状态显示。");
            AppendModule(builder, "手动操作页面（OpenrationPage）", "单步 / 点动操作与现场调试。");
            AppendModule(builder, "设置页面（SettingPage）", "工艺配方、PLC 点位与系统参数配置。");
            AppendModule(builder, "报警页面（AlarmPage）", "报警记录、分级确认与历史查询。");
            AppendModule(builder, "用户管理页面（UserPage）", "账号、角色与操作权限。");
            AppendModule(builder, "资料中心（本页面）", "查看 File 目录下的文档与图片，支持打印、查找、导出。");
            builder.AppendLine();

            builder.AppendLine("三、版本记录");
            builder.AppendLine("  v" + Version + "（" + BuildDate + "）  首版：主界面框架、页面切换、资料中心、打印与文本处理。");
            builder.AppendLine();

            builder.AppendLine("四、支持的功能");
            builder.AppendLine("  · 文档查看：TXT / MD / LOG 等文本直接阅读，.docx 自动提取正文。");
            builder.AppendLine("  · 图片查看：自适应窗口、放大缩小、1:1 显示、拖动平移。");
            builder.AppendLine("  · PDF 查看：调用系统 PDF 预览组件直接显示页面。");
            builder.AppendLine("  · 打印：文本分页打印、图片等比打印，支持打印预览与页面设置。");
            builder.AppendLine("  · 文本处理：全文查找并高亮、复制选中内容、导出为 TXT。");
            builder.AppendLine("  · 资料管理：手动刷新目录、按名称搜索、双击用系统程序打开。");
            builder.AppendLine();

            builder.AppendLine("五、使用提示");
            builder.AppendLine("  1. 资料放在程序目录下的 File 文件夹，支持子目录，点「刷新」即可看到新文件。");
            builder.AppendLine("  2. 工具栏按钮依次为：打开、打印、预览、页面设置、放大、缩小、适应、1:1、上一项、下一项、查找、复制、导出、刷新。");
            builder.AppendLine("  3. 左右两栏的分隔条可以按住左右拖动，双击左侧标题区的「项目简介」按钮可随时回到本页。");

            return builder.ToString();
        }

        private static string BuildDate
        {
            get { return DateTime.Now.ToString("yyyy-MM-dd"); }
        }

        private static void AppendModule(StringBuilder builder, string name, string description)
        {
            builder.AppendLine("  · " + name + "  ——  " + description);
        }
    }
}