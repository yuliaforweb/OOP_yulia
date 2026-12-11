using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Lab10_SalesGraph;

public class MainForm : Form
{
    // вихідні дані з умови: продажі по місяцях
    private static readonly string[] Months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
    private static readonly int[] Sales = { 335, 414, 572, 629, 750, 931, 753, 599, 422, 301, 245, 155 };

    private const int LeftShift = 60, RightShift = 24, TopShift = 40, BottomShift = 46;

    private readonly PictureBox pic = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly RadioButton rbLine = new() { Text = "Лінія", Checked = true, AutoSize = true };
    private readonly RadioButton rbBars = new() { Text = "Стовпці", AutoSize = true };
    private readonly RadioButton rbArea = new() { Text = "Площа", AutoSize = true };
    private readonly CheckBox chkGrid = new() { Text = "Сітка", Checked = true, AutoSize = true };
    private readonly CheckBox chkValues = new() { Text = "Підписи значень", Checked = true, AutoSize = true };
    private readonly CheckBox chkAvg = new() { Text = "Середнє", AutoSize = true };
    private readonly Button btnColor = new() { Text = "Колір..." };
    private readonly Button btnSave = new() { Text = "Зберегти PNG" };
    private readonly ToolStripStatusLabel lblInfo = new();
    private Color color = Color.FromArgb(31, 119, 180);
    private Bitmap? raster;
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Побудова графіка методами класу Graphics";
        ClientSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        var top = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(240, 242, 245) };
        rbLine.Location = new Point(10, 12); rbBars.Location = new Point(70, 12); rbArea.Location = new Point(150, 12);
        chkGrid.Location = new Point(230, 12); chkValues.Location = new Point(300, 12); chkAvg.Location = new Point(440, 12);
        btnColor.SetBounds(530, 7, 80, 30); btnSave.SetBounds(618, 7, 110, 30);
        top.Controls.AddRange(new Control[] { rbLine, rbBars, rbArea, chkGrid, chkValues, chkAvg, btnColor, btnSave });
        var st = new StatusStrip(); st.Items.Add(lblInfo);
        Controls.Add(pic); Controls.Add(top); Controls.Add(st);
        pic.Resize += (_, _) => Redraw();
        foreach (var c in new Control[] { rbLine, rbBars, rbArea, chkGrid, chkValues, chkAvg })
            if (c is RadioButton rb) rb.CheckedChanged += (_, _) => Redraw(); else ((CheckBox)c).CheckedChanged += (_, _) => Redraw();
        btnColor.Click += (_, _) => { using var d = new ColorDialog { Color = color }; if (d.ShowDialog(this) == DialogResult.OK) { color = d.Color; Redraw(); } };
        btnSave.Click += (_, _) => Save();
        Shown += (_, _) => { Redraw(); if (demo != null) RunDemo(); };
    }

    // будує графік у Bitmap розміром з PictureBox і показує його
    private void Redraw()
    {
        if (pic.Width < 100 || pic.Height < 100) return;
        raster?.Dispose();
        raster = new Bitmap(pic.Width, pic.Height);
        using (var g = Graphics.FromImage(raster)) DrawChart(g, raster.Width, raster.Height);
        pic.Image = raster;
        lblInfo.Text = $"Побудовано: {Sales.Length} точок, максимум {Sales.Max()} ({Months[Array.IndexOf(Sales, Sales.Max())]}), мінімум {Sales.Min()} ({Months[Array.IndexOf(Sales, Sales.Min())]}), середнє {Sales.Average():0.0}";
    }

    private void DrawChart(Graphics g, int w, int h)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(Color.White);
        int yAxis = h - BottomShift, xMax = w - RightShift;
        int lenX = xMax - LeftShift, lenY = yAxis - TopShift;
        int maxVal = 1000;                       // шкала 0..1000
        float step = (float)lenX / Months.Length;
        float Y(double v) => yAxis - (float)(v / maxVal * lenY);
        float X(int i) => LeftShift + step * (i + 0.5f);

        using var fText = new Font("Segoe UI", 9f);
        using var fTitle = new Font("Segoe UI", 13f, FontStyle.Bold);
        g.DrawString("Обсяги продажів по місяцях, тис. грн", fTitle, Brushes.Black, LeftShift, 8);

        // сітка й підписи осі Y
        using var gridPen = new Pen(Color.Gainsboro) { DashStyle = DashStyle.Dash };
        for (int v = 0; v <= maxVal; v += 100)
        {
            float y = Y(v);
            if (chkGrid.Checked && v > 0) g.DrawLine(gridPen, LeftShift, y, xMax, y);
            g.DrawLine(Pens.Black, LeftShift - 4, y, LeftShift, y);
            var s = v.ToString();
            g.DrawString(s, fText, Brushes.Black, LeftShift - 8 - g.MeasureString(s, fText).Width, y - 8);
        }
        // осі зі стрілками
        using var axis = new Pen(Color.Black, 2) { CustomEndCap = new AdjustableArrowCap(4, 6) };
        g.DrawLine(axis, LeftShift, yAxis, xMax + 12, yAxis);
        g.DrawLine(axis, LeftShift, yAxis, LeftShift, TopShift - 12);

        // підписи місяців
        for (int i = 0; i < Months.Length; i++)
        {
            float x = X(i);
            g.DrawLine(Pens.Black, x, yAxis, x, yAxis + 4);
            var sz = g.MeasureString(Months[i], fText);
            g.DrawString(Months[i], fText, Brushes.Black, x - sz.Width / 2, yAxis + 6);
            if (chkGrid.Checked) g.DrawLine(gridPen, x, yAxis, x, TopShift);
        }

        var pts = Sales.Select((v, i) => new PointF(X(i), Y(v))).ToArray();
        using var brush = new SolidBrush(Color.FromArgb(160, color));
        using var pen = new Pen(color, 3);
        if (rbBars.Checked)
        {
            for (int i = 0; i < pts.Length; i++)
            {
                var r = new RectangleF(pts[i].X - step * 0.3f, pts[i].Y, step * 0.6f, yAxis - pts[i].Y);
                g.FillRectangle(brush, r);
                g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
            }
        }
        else
        {
            if (rbArea.Checked)
            {
                var poly = new List<PointF> { new(pts[0].X, yAxis) };
                poly.AddRange(pts); poly.Add(new PointF(pts[^1].X, yAxis));
                g.FillPolygon(brush, poly.ToArray());
            }
            g.DrawCurve(pen, pts, 0.3f);
            foreach (var p in pts) { g.FillEllipse(Brushes.White, p.X - 5, p.Y - 5, 10, 10); g.DrawEllipse(pen, p.X - 5, p.Y - 5, 10, 10); }
        }

        if (chkAvg.Checked)
        {
            float ya = Y(Sales.Average());
            using var avgPen = new Pen(Color.Firebrick, 2) { DashStyle = DashStyle.DashDot };
            g.DrawLine(avgPen, LeftShift, ya, xMax, ya);
            g.DrawString($"середнє {Sales.Average():0.0}", fText, Brushes.Firebrick, xMax - 110, ya - 18);
        }
        if (chkValues.Checked)
            for (int i = 0; i < pts.Length; i++)
            {
                var s = Sales[i].ToString();
                var sz = g.MeasureString(s, fText);
                g.DrawString(s, fText, Brushes.Black, pts[i].X - sz.Width / 2, pts[i].Y - 24);
            }
        // позначка максимуму
        int im = Array.IndexOf(Sales, Sales.Max());
        g.DrawEllipse(new Pen(Color.Green, 2), pts[im].X - 9, pts[im].Y - 9, 18, 18);
        float xMark = rbBars.Checked ? pts[im].X + step * 0.3f + 4 : pts[im].X + 10; // у режимі стовпців підпис праворуч від стовпця, щоб його не перекривав
        g.DrawString("МАКС", fText, Brushes.Green, xMark, pts[im].Y - 4);
    }

    private void Save()
    {
        if (raster == null) return;
        string path = Path.Combine(AppContext.BaseDirectory, "graph.png");
        raster.Save(path, ImageFormat.Png);
        lblInfo.Text = $"Збережено: graph.png ({raster.Width}x{raster.Height})";
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "bars") rbBars.Checked = true;
        if (demo == "area") { rbArea.Checked = true; chkAvg.Checked = true; }
        if (demo == "avg") { chkAvg.Checked = true; chkGrid.Checked = false; }
        if (demo == "color") { color = Color.FromArgb(214, 39, 40); rbBars.Checked = true; chkValues.Checked = true; Redraw(); }
        if (demo == "save") { Save(); }
        if (demo == "dialog") { using var d = new ColorDialog { Color = color }; d.ShowDialog(this); }
        if (demo == "small") { ClientSize = new Size(560, 400); }
    }
}
