using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Lab09_ImagePaint;

// Створює навчальне зображення 640x420 (пейзаж), якщо файлу Images\sample.png ще немає
public static class SampleImage
{
    public static string EnsureFile()
    {
        string dir = Path.Combine(AppContext.BaseDirectory, "Images");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "sample.png");
        if (File.Exists(path)) return path;
        using var bmp = new Bitmap(640, 420);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var sky = new LinearGradientBrush(new Rectangle(0, 0, 640, 300), Color.FromArgb(70, 130, 220), Color.FromArgb(255, 226, 170), 90f))
                g.FillRectangle(sky, 0, 0, 640, 300);
            g.FillEllipse(Brushes.Gold, 470, 50, 90, 90);
            using (var hill = new SolidBrush(Color.FromArgb(70, 120, 90)))
                g.FillEllipse(hill, -100, 220, 560, 300);
            using (var hill2 = new SolidBrush(Color.FromArgb(45, 95, 65)))
                g.FillEllipse(hill2, 260, 250, 600, 300);
            g.FillRectangle(new SolidBrush(Color.FromArgb(110, 80, 50)), 130, 250, 16, 70);
            g.FillEllipse(new SolidBrush(Color.FromArgb(30, 110, 50)), 90, 180, 96, 96);
            using var pen = new Pen(Color.White, 3);
            for (int i = 0; i < 3; i++) g.DrawArc(pen, 280 + i * 60, 80 + i * 14, 40, 20, 200, 140);
            using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
            g.DrawString("sample.png  640 x 420", f, Brushes.White, 12, 380);
            using var grid = new Pen(Color.FromArgb(60, 255, 255, 255));
            for (int x = 0; x <= 640; x += 80) g.DrawLine(grid, x, 0, x, 420);
            for (int y = 0; y <= 420; y += 70) g.DrawLine(grid, 0, y, 640, y);
        }
        bmp.Save(path, ImageFormat.Png);
        return path;
    }
}
