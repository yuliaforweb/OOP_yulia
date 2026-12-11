using System.Drawing.Drawing2D;

namespace Lab05_GdiPlotter;

// Полотно, яке саме малює графік у OnPaint (подвійна буферизація увімкнена)
public class PlotCanvas : Control
{
    public Func<double, double> F { get; set; } = Math.Sin;
    public string FuncName { get; set; } = "sin(x)";
    public double XMin { get; set; } = -10;
    public double XMax { get; set; } = 10;
    public bool ShowGrid { get; set; } = true;
    public bool FillArea { get; set; } = true;
    public bool ShowShapes { get; set; }
    public Color LineColor { get; set; } = Color.FromArgb(31, 97, 189);
    public float LineWidth { get; set; } = 2.5f;
    public Point? Cursor_ { get; set; }
    public int PointCount { get; private set; }

    private double yMin, yMax;
    private const int Pad = 40;

    public PlotCanvas()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        BackColor = Color.White;
    }

    // ---- перетворення координат: світ -> екран ----
    private PointF ToScreen(double x, double y)
    {
        float sx = (float)(Pad + (x - XMin) / (XMax - XMin) * (Width - 2 * Pad));
        float sy = (float)(Height - Pad - (y - yMin) / (yMax - yMin) * (Height - 2 * Pad));
        return new PointF(sx, sy);
    }

    public (double X, double Y) ToWorld(Point p)
    {
        double x = XMin + (p.X - Pad) / (double)(Width - 2 * Pad) * (XMax - XMin);
        return (x, F(x));
    }

    private static double NiceStep(double range)
    {
        double raw = range / 8;
        double pow = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        double f = raw / pow;
        return (f < 1.5 ? 1 : f < 3.5 ? 2 : f < 7.5 ? 5 : 10) * pow;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);
        if (ShowShapes) { DrawShapes(g); return; }

        // 1. таблиця значень і діапазон по Y
        int n = Math.Max(2, Width - 2 * Pad);
        var xs = new double[n];
        var ys = new double[n];
        double lo = double.MaxValue, hi = double.MinValue;
        for (int i = 0; i < n; i++)
        {
            xs[i] = XMin + (XMax - XMin) * i / (n - 1);
            ys[i] = F(xs[i]);
            if (double.IsFinite(ys[i])) { lo = Math.Min(lo, ys[i]); hi = Math.Max(hi, ys[i]); }
        }
        double margin = Math.Max((hi - lo) * 0.15, 0.5);
        yMin = lo - margin;
        yMax = hi + margin;
        PointCount = n;

        // 2. сітка та осі
        double stepX = NiceStep(XMax - XMin), stepY = NiceStep(yMax - yMin);
        using var gridPen = new Pen(Color.Gainsboro) { DashStyle = DashStyle.Dash };
        using var txtBrush = new SolidBrush(Color.DimGray);
        using var small = new Font("Segoe UI", 8f);
        for (double x = Math.Ceiling(XMin / stepX) * stepX; x <= XMax; x += stepX)
        {
            var p = ToScreen(x, yMin);
            if (ShowGrid) g.DrawLine(gridPen, p.X, Pad, p.X, Height - Pad);
            g.DrawString(x.ToString("0.#"), small, txtBrush, p.X - 8, Height - Pad + 4);
        }
        for (double y = Math.Ceiling(yMin / stepY) * stepY; y <= yMax; y += stepY)
        {
            var p = ToScreen(XMin, y);
            if (ShowGrid) g.DrawLine(gridPen, Pad, p.Y, Width - Pad, p.Y);
            g.DrawString(y.ToString("0.#"), small, txtBrush, 2, p.Y - 7);
        }
        using var axisPen = new Pen(Color.Black, 1.6f) { CustomEndCap = new AdjustableArrowCap(4, 6, true) };
        var ox = ToScreen(Math.Clamp(0, XMin, XMax), Math.Clamp(0, yMin, yMax));
        g.DrawLine(axisPen, Pad - 10, ox.Y, Width - Pad + 12, ox.Y);
        g.DrawLine(axisPen, ox.X, Height - Pad + 10, ox.X, Pad - 12);
        g.DrawString("x", new Font("Segoe UI", 9f, FontStyle.Italic), Brushes.Black, Width - Pad + 6, ox.Y + 4);
        g.DrawString("y", new Font("Segoe UI", 9f, FontStyle.Italic), Brushes.Black, ox.X + 6, Pad - 24);

        // 3. крива
        var pts = new List<PointF>();
        for (int i = 0; i < n; i++)
            if (double.IsFinite(ys[i])) pts.Add(ToScreen(xs[i], ys[i]));
        if (FillArea && pts.Count > 1)
        {
            using var path = new GraphicsPath();
            float baseY = ToScreen(0, Math.Clamp(0, yMin, yMax)).Y;
            path.AddLine(pts[0].X, baseY, pts[0].X, pts[0].Y);
            path.AddLines(pts.ToArray());
            path.AddLine(pts[^1].X, pts[^1].Y, pts[^1].X, baseY);
            path.CloseFigure();
            using var br = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), Color.FromArgb(90, LineColor), Color.FromArgb(10, LineColor), 90f);
            g.FillPath(br, path);
        }
        using var pen = new Pen(LineColor, LineWidth) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
        if (pts.Count > 1) g.DrawLines(pen, pts.ToArray());

        // 4. локальні екстремуми (зміна знака різниці сусідніх значень)
        using var maxBrush = new SolidBrush(Color.SeaGreen);
        using var minBrush = new SolidBrush(Color.Crimson);
        int shown = 0;
        for (int i = 1; i < n - 1 && shown < 12; i++)
        {
            bool isMax = ys[i] > ys[i - 1] && ys[i] > ys[i + 1];
            bool isMin = ys[i] < ys[i - 1] && ys[i] < ys[i + 1];
            if (!isMax && !isMin) continue;
            var p = ToScreen(xs[i], ys[i]);
            g.FillEllipse(isMax ? maxBrush : minBrush, p.X - 4, p.Y - 4, 8, 8);
            g.DrawString(isMax ? "max" : "min", small, isMax ? maxBrush : minBrush, p.X + 5, p.Y + (isMax ? -17 : 3));
            shown++;
        }

        // 5. приціл і підказка
        if (Cursor_ is Point c && c.X > Pad && c.X < Width - Pad)
        {
            var (wx, wy) = ToWorld(c);
            var sp = ToScreen(wx, wy);
            using var cross = new Pen(Color.Gray) { DashStyle = DashStyle.Dot };
            g.DrawLine(cross, sp.X, Pad, sp.X, Height - Pad);
            g.DrawLine(cross, Pad, sp.Y, Width - Pad, sp.Y);
            g.FillEllipse(Brushes.Orange, sp.X - 5, sp.Y - 5, 10, 10);
            g.DrawEllipse(Pens.Black, sp.X - 5, sp.Y - 5, 10, 10);
            string tip = $"x = {wx:0.00}\nf(x) = {wy:0.00}";
            var size = g.MeasureString(tip, small);
            float tx = Math.Min(sp.X + 12, Width - size.Width - 8), ty = Math.Max(sp.Y - size.Height - 10, 4);
            g.FillRectangle(Brushes.LightYellow, tx, ty, size.Width + 6, size.Height + 4);
            g.DrawRectangle(Pens.Gray, tx, ty, size.Width + 6, size.Height + 4);
            g.DrawString(tip, small, Brushes.Black, tx + 3, ty + 2);
        }
    }

    // ---- вітрина примітивів ----
    private void DrawShapes(Graphics g)
    {
        using var title = new Font("Segoe UI", 11f, FontStyle.Bold);
        g.DrawString("Графічні примітиви GDI+", title, Brushes.Black, 14, 10);

        var rect = new Rectangle(40, 60, 190, 120);
        using (var lg = new LinearGradientBrush(rect, Color.CornflowerBlue, Color.MediumPurple, LinearGradientMode.ForwardDiagonal))
            g.FillRectangle(lg, rect);
        g.DrawRectangle(new Pen(Color.Navy, 2), rect);
        g.DrawString("Прямокутник + градієнт", Font, Brushes.Black, 40, 188);

        var ell = new Rectangle(280, 60, 170, 120);
        using (var hb = new HatchBrush(HatchStyle.DiagonalCross, Color.DarkOrange, Color.LightYellow))
            g.FillEllipse(hb, ell);
        g.DrawEllipse(new Pen(Color.Chocolate, 2.5f), ell);
        g.DrawString("Еліпс + штрихування", Font, Brushes.Black, 290, 188);

        var star = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            double a = -Math.PI / 2 + i * Math.PI / 5;
            double r = i % 2 == 0 ? 62 : 26;
            star[i] = new PointF((float)(120 + r * Math.Cos(a)), (float)(320 + r * Math.Sin(a)));
        }
        g.FillPolygon(Brushes.Gold, star);
        g.DrawPolygon(new Pen(Color.DarkGoldenrod, 2), star);
        g.DrawString("Зірка (FillPolygon)", Font, Brushes.Black, 50, 392);

        var pie = new Rectangle(290, 250, 150, 150);
        g.FillPie(Brushes.SeaGreen, pie, 20, 230);
        g.FillPie(Brushes.Tomato, pie, 250, 130);
        g.DrawPie(new Pen(Color.White, 2), pie, 20, 230);
        g.DrawString("Сектори (FillPie)", Font, Brushes.Black, 300, 408);

        using var curve = new Pen(Color.Teal, 3) { DashStyle = DashStyle.DashDot };
        g.DrawBezier(curve, 490, 120, 540, 20, 610, 220, 680, 100);
        g.DrawString("Крива Безьє", Font, Brushes.Black, 520, 190);
        using var txt = new Font("Georgia", 22f, FontStyle.Italic | FontStyle.Bold);
        using var tb = new LinearGradientBrush(new Rectangle(480, 260, 220, 60), Color.Crimson, Color.DarkBlue, 0f);
        g.DrawString("GDI+ 2D", txt, tb, 490, 270);
    }

    // Експорт: малюємо елемент у растр Bitmap через Graphics.FromImage (усередині DrawToBitmap)
    public Bitmap Render()
    {
        var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
        return bmp;
    }
}
