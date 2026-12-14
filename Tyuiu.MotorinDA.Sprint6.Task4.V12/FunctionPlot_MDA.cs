using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task4.V12;

internal sealed class FunctionPlot_MDA : Control
{
    private double[] values = Array.Empty<double>();
    private int start;

    public FunctionPlot_MDA()
    {
        BackColor = Color.White;
        DoubleBuffered = true;
        ResizeRedraw = true;
        AccessibleName = "График функции";
    }

    public void SetValues(int startValue, double[] functionValues)
    {
        start = startValue;
        values = functionValues;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (values.Length == 0 || Width < 100 || Height < 80)
        {
            return;
        }

        var area = new RectangleF(48, 16, Width - 70, Height - 48);
        double minimum = Math.Min(0, values.Min());
        double maximum = Math.Max(0, values.Max());
        double range = Math.Max(1, maximum - minimum);
        int steps = Math.Max(1, values.Length - 1);
        PointF Point(double index, double value) => new(
            area.Left + (float)(index / steps * area.Width),
            area.Bottom - (float)((value - minimum) / range * area.Height));

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.DrawRectangle(Pens.LightGray, area.X, area.Y, area.Width, area.Height);
        graphics.DrawLine(Pens.Gray, Point(0, 0), Point(steps, 0));
        if (start <= 0 && (long)start + values.Length - 1 >= 0)
        {
            graphics.DrawLine(Pens.Gray, Point(-(double)start, minimum), Point(-(double)start, minimum + range));
        }

        graphics.DrawString($"{minimum:0.##}", Font, Brushes.DimGray, 0, area.Bottom - Font.Height);
        graphics.DrawString($"{minimum + range:0.##}", Font, Brushes.DimGray, 0, area.Top);
        graphics.DrawString($"{start}", Font, Brushes.DimGray, area.Left, area.Bottom + 3);
        if (values.Length > 1)
        {
            graphics.DrawString($"{(long)start + values.Length - 1}", Font, Brushes.DimGray,
                area.Right - 16, area.Bottom + 3);
        }

        var points = new PointF[values.Length];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = Point(i, values[i]);
        }

        using var line = new Pen(Color.RoyalBlue, 2);
        if (points.Length > 1)
        {
            graphics.DrawLines(line, points);
        }

        foreach (PointF point in points)
        {
            graphics.FillEllipse(Brushes.RoyalBlue, point.X - 3, point.Y - 3, 6, 6);
        }
    }
}
