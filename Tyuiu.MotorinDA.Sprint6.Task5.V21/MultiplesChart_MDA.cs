using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Tyuiu.MotorinDA.Sprint6.Task5.V21;

internal sealed class MultiplesChart_MDA : Control
{
    private decimal[] values = Array.Empty<decimal>();
    private bool loaded;

    public MultiplesChart_MDA()
    {
        BackColor = Color.White;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void SetValues(decimal[] multiples)
    {
        values = multiples;
        loaded = true;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!loaded || Width < 100 || Height < 70)
        {
            return;
        }

        Graphics graphics = e.Graphics;
        if (values.Length == 0)
        {
            graphics.DrawString("Кратных трём чисел нет.", Font, Brushes.DimGray, 12, 12);
            return;
        }

        var area = new RectangleF(54, 12, Width - 70, Height - 38);
        double minimum = Math.Min(0, (double)values.Min());
        double maximum = Math.Max(0, (double)values.Max());
        double range = Math.Max(1, maximum - minimum);
        float Y(double value) => area.Bottom - (float)((value - minimum) / range * area.Height);
        float baseline = Y(0);
        float slot = area.Width / values.Length;

        graphics.DrawLine(Pens.Gray, area.Left, baseline, area.Right, baseline);
        graphics.DrawString($"{maximum:0.##}", Font, Brushes.DimGray, 0, Y(maximum));
        if (minimum < 0)
        {
            graphics.DrawString($"{minimum:0.##}", Font, Brushes.DimGray, 0, area.Bottom - Font.Height);
        }

        for (int i = 0; i < values.Length; i++)
        {
            float y = Y((double)values[i]);
            float x = area.Left + (i + 0.125f) * slot;
            graphics.FillRectangle(Brushes.RoyalBlue, x, Math.Min(y, baseline),
                slot * 0.75f, Math.Max(1, Math.Abs(y - baseline)));
            if (slot >= 24)
            {
                graphics.DrawString($"{i + 1}", Font, Brushes.DimGray, x, area.Bottom + 3);
            }
        }
    }
}
