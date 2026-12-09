using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Entity;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 单条焊接记录的电流/电压曲线查看窗口。
    ///
    /// 双 Y 轴：左轴电流（A），右轴电压（V），横轴为焊接过程时间（ms）。
    /// 现场主要看三件事：起弧段电流是否爬升到位、焊接中段是否平稳、收弧段有没有掉流。
    /// 所以这里不做平滑处理，原始采样点直接连线——任何一次抖动都要看得见。
    /// </summary>
    public class CurveViewForm : Form
    {
        public CurveViewForm(VWeldRecord record, List<WeldCurve> curves)
        {
            Text = "焊接曲线 - " + (record == null ? "" : record.RecordNo);
            Size = new Size(980, 580);
            MinimumSize = new Size(640, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("微软雅黑", 9F);

            // ---------- 顶部信息 ----------
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 66;
            header.Padding = new Padding(16, 10, 16, 6);
            header.BackColor = Color.FromArgb(249, 251, 253);

            Label line1 = new Label();
            line1.Dock = DockStyle.Top;
            line1.Height = 24;
            line1.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            line1.ForeColor = PageUi.TextColor;
            line1.Text = record == null
                ? "--"
                : string.Format("{0}   产品：{1}   配方：{2}   操作员：{3}",
                    record.RecordNo,
                    string.IsNullOrEmpty(record.ProductName) ? "-" : record.ProductName,
                    string.IsNullOrEmpty(record.RecipeName) ? "-" : record.RecipeName,
                    string.IsNullOrEmpty(record.OperatorName) ? "-" : record.OperatorName);

            Label line2 = new Label();
            line2.Dock = DockStyle.Top;
            line2.Height = 22;
            line2.ForeColor = PageUi.SubColor;
            line2.Text = record == null
                ? "--"
                : string.Format("开始 {0}   时长 {1:0.0} s   平均电流 {2:0.0} A（最大 {3:0.0} / 最小 {4:0.0}）   平均电压 {5:0.0} V   结果：{6}   采样点 {7}",
                    record.StartTime,
                    record.DurationMs / 1000.0,
                    record.AvgCurrent, record.MaxCurrent, record.MinCurrent,
                    record.AvgVoltage,
                    record.Result.ToText(),
                    curves == null ? 0 : curves.Count);

            header.Controls.Add(line2);
            header.Controls.Add(line1);

            // ---------- 底部说明 ----------
            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = 30;
            footer.Padding = new Padding(16, 0, 16, 0);

            Label hint = new Label();
            hint.Dock = DockStyle.Fill;
            hint.TextAlign = ContentAlignment.MiddleLeft;
            hint.ForeColor = PageUi.SubColor;
            hint.Text = "左轴：焊接电流（A，蓝线）　右轴：电弧电压（V，橙线）　横轴：焊接过程时间（ms）";
            footer.Controls.Add(hint);

            // ---------- 曲线 ----------
            CurvePanel panel = new CurvePanel(curves);
            panel.Dock = DockStyle.Fill;

            Controls.Add(panel);
            Controls.Add(header);
            Controls.Add(footer);
        }

        /// <summary>曲线绘制面板（只在本窗口内使用）</summary>
        private class CurvePanel : Panel
        {
            private readonly List<WeldCurve> _points;

            public CurvePanel(List<WeldCurve> points)
            {
                _points = (points ?? new List<WeldCurve>()).OrderBy(p => p.SampleTime).ToList();
                DoubleBuffered = true;
                BackColor = Color.White;
                ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                Rectangle area = new Rectangle(64, 26, Width - 64 - 68, Height - 26 - 46);
                if (area.Width <= 30 || area.Height <= 30) return;

                using (Font font = new Font("微软雅黑", 8F))
                using (SolidBrush textBrush = new SolidBrush(PageUi.SubColor))
                using (Pen gridPen = new Pen(PageUi.LineColor))
                using (Pen axisPen = new Pen(Color.FromArgb(210, 218, 228)))
                {
                    if (_points.Count < 2)
                    {
                        string empty = "该记录没有采样点";
                        SizeF size = g.MeasureString(empty, font);
                        g.DrawString(empty, font, textBrush,
                            area.Left + (area.Width - size.Width) / 2, area.Top + (area.Height - size.Height) / 2);
                        return;
                    }

                    double maxCurrent = Math.Max(1, _points.Max(p => p.WeldCurrent));
                    double maxVoltage = Math.Max(1, _points.Max(p => p.WeldVoltage));
                    int maxTime = Math.Max(1, _points.Max(p => p.SampleTime));

                    // 刻度取整，避免出现 187.3 A 这种刻度值
                    maxCurrent = Math.Ceiling(maxCurrent * 1.1 / 10.0) * 10.0;
                    maxVoltage = Math.Ceiling(maxVoltage * 1.1 / 5.0) * 5.0;

                    const int lines = 5;
                    for (int i = 0; i <= lines; i++)
                    {
                        int y = area.Bottom - area.Height * i / lines;
                        g.DrawLine(gridPen, area.Left, y, area.Right, y);

                        string left = (maxCurrent * i / lines).ToString("0");
                        g.DrawString(left, font, textBrush,
                            area.Left - 8 - g.MeasureString(left, font).Width, y - 8);

                        string right = (maxVoltage * i / lines).ToString("0");
                        g.DrawString(right, font, textBrush, area.Right + 8, y - 8);

                        string timeLabel = (maxTime * i / lines / 1000.0).ToString("0.0") + "s";
                        g.DrawString(timeLabel, font, textBrush,
                            area.Left + area.Width * i / lines - 12, area.Bottom + 8);
                    }

                    g.DrawLine(axisPen, area.Left, area.Top, area.Left, area.Bottom);
                    g.DrawLine(axisPen, area.Right, area.Top, area.Right, area.Bottom);

                    // 电流折线
                    PointF[] currentPoints = new PointF[_points.Count];
                    PointF[] voltagePoints = new PointF[_points.Count];
                    for (int i = 0; i < _points.Count; i++)
                    {
                        WeldCurve p = _points[i];
                        float x = area.Left + (float)area.Width * p.SampleTime / maxTime;
                        currentPoints[i] = new PointF(x,
                            area.Bottom - (float)(area.Height * p.WeldCurrent / maxCurrent));
                        voltagePoints[i] = new PointF(x,
                            area.Bottom - (float)(area.Height * p.WeldVoltage / maxVoltage));
                    }

                    using (Pen currentPen = new Pen(PageUi.Accent, 1.8F))
                        g.DrawLines(currentPen, currentPoints);

                    using (Pen voltagePen = new Pen(PageUi.WarnColor, 1.5F))
                        g.DrawLines(voltagePen, voltagePoints);

                    // 图例
                    using (Font legendFont = new Font("微软雅黑", 8.5F))
                    using (Pen currentPen = new Pen(PageUi.Accent, 2F))
                    using (Pen voltagePen = new Pen(PageUi.WarnColor, 2F))
                    {
                        float x = area.Left;
                        float y = 8;
                        g.DrawLine(currentPen, x, y + 7, x + 20, y + 7);
                        g.DrawString("焊接电流 (A)", legendFont, textBrush, x + 24, y);
                        x += 110;
                        g.DrawLine(voltagePen, x, y + 7, x + 20, y + 7);
                        g.DrawString("电弧电压 (V)", legendFont, textBrush, x + 24, y);
                    }
                }
            }
        }
    }
}