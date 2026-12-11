using System.Drawing.Drawing2D;

namespace Lab08_SensorCards;

// Повністю власний елемент (Control + OnPaint): міні-графік останніх вимірювань
public class TrendStrip : Control
{
    private readonly List<double> points = new();
    public int Capacity { get; set; } = 30;
    public Color LineColor { get; set; } = Color.SteelBlue;

    public TrendStrip()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void Add(double v)
    {
        points.Add(v);
        if (points.Count > Capacity) points.RemoveAt(0);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.DrawRectangle(Pens.Silver, 0, 0, Width - 1, Height - 1);
        if (points.Count < 2) { g.DrawString("немає даних", Font, Brushes.Gray, 8, 8); return; }
        double min = points.Min(), max = points.Max();
        if (max - min < 1e-9) max = min + 1;
        var pts = new PointF[points.Count];
        for (int i = 0; i < points.Count; i++)
        {
            float x = 6 + i * (Width - 12f) / (Capacity - 1);
            float y = Height - 8 - (float)((points[i] - min) / (max - min)) * (Height - 16);
            pts[i] = new PointF(x, y);
        }
        using var pen = new Pen(LineColor, 2f);
        g.DrawLines(pen, pts);
        g.FillEllipse(Brushes.Firebrick, pts[^1].X - 3, pts[^1].Y - 3, 6, 6);
        g.DrawString($"{points[^1]:0.#}", Font, Brushes.Black, 6, 2);
    }
}
