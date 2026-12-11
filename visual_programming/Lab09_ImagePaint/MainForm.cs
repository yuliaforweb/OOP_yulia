namespace Lab09_ImagePaint;

public enum DrawMode { Natural, Fit, Proportional, Fragment }

public class MainForm : Form
{
    private Bitmap? image;
    private string? imagePath;
    private DrawMode mode = DrawMode.Natural;
    private readonly Panel top = new() { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(240, 242, 245) };
    private readonly Button btnOpen = new() { Text = "Відкрити файл..." };
    private readonly Button btnNatural = new() { Text = "Власний розмір" };
    private readonly Button btnFit = new() { Text = "На все вікно" };
    private readonly Button btnProp = new() { Text = "З пропорціями" };
    private readonly Button btnFrag = new() { Text = "Фрагмент" };
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel lblInfo = new() { Text = "Зображення не завантажено", Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ToolStripStatusLabel lblMode = new();
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Виведення зображення у форму (OnPaint)";
        ClientSize = new Size(760, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        DoubleBuffered = true;
        ResizeRedraw = true;     // при зміні розміру форма перемальовується
        BuildUi();
        LoadImage(SampleImage.EnsureFile());
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        btnOpen.SetBounds(10, 8, 130, 30); btnNatural.SetBounds(160, 8, 120, 30);
        btnFit.SetBounds(286, 8, 110, 30); btnProp.SetBounds(402, 8, 120, 30); btnFrag.SetBounds(528, 8, 90, 30);
        top.Controls.AddRange(new Control[] { btnOpen, btnNatural, btnFit, btnProp, btnFrag });
        status.Items.AddRange(new ToolStripItem[] { lblInfo, lblMode });
        Controls.Add(status);
        Controls.Add(top);
        btnOpen.Click += (_, _) => OpenFile();
        btnNatural.Click += (_, _) => SetMode(DrawMode.Natural);
        btnFit.Click += (_, _) => SetMode(DrawMode.Fit);
        btnProp.Click += (_, _) => SetMode(DrawMode.Proportional);
        btnFrag.Click += (_, _) => SetMode(DrawMode.Fragment);
    }

    private void SetMode(DrawMode m)
    {
        mode = m;
        lblMode.Text = "Режим: " + m switch
        {
            DrawMode.Natural => "DrawImage(img, x, y, w, h) - натуральний розмір",
            DrawMode.Fit => "DrawImage(img, прямокутник) - розтягнуто на вікно",
            DrawMode.Proportional => "DrawImage - масштаб зі збереженням пропорцій",
            _ => "DrawImage(img, dest, src, GraphicsUnit.Pixel) - фрагмент"
        };
        Invalidate();   // запит на перемальовування -> OnPaint
    }

    private void OpenFile()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Відкрити зображення",
            Filter = "Зображення (*.bmp;*.jpg;*.jpeg;*.png;*.gif)|*.bmp;*.jpg;*.jpeg;*.png;*.gif|Усі файли (*.*)|*.*",
            InitialDirectory = Path.Combine(AppContext.BaseDirectory, "Images")
        };
        if (dlg.ShowDialog(this) == DialogResult.OK) LoadImage(dlg.FileName);
    }

    private void LoadImage(string path)
    {
        try
        {
            using var loaded = Image.FromFile(path);
            image?.Dispose();
            image = new Bitmap(loaded);        // незалежна копія, файл не блокується
            imagePath = path;
            lblInfo.Text = $"{Path.GetFileName(path)}: {image.Width} x {image.Height} пікселів";
            SetMode(mode);
        }
        catch (Exception ex)   // FileNotFoundException, OutOfMemoryException, ArgumentException, ExternalException (GDI+)
        {
            MessageBox.Show(this, $"Не вдалося завантажити зображення:\n{Path.GetFileName(path)}\n\n{ex.Message}", "Помилка завантаження",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (image == null) return;
        var g = e.Graphics;
        int topY = top.Height;
        int availW = ClientSize.Width;
        int availH = ClientSize.Height - top.Height - status.Height;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        switch (mode)
        {
            case DrawMode.Natural:
                g.DrawImage(image, 0, topY, image.Width, image.Height);
                break;
            case DrawMode.Fit:
                g.DrawImage(image, new Rectangle(0, topY, availW, availH));
                break;
            case DrawMode.Proportional:
                float k = Math.Min((float)availW / image.Width, (float)availH / image.Height);
                int w = (int)(image.Width * k), h = (int)(image.Height * k);
                g.DrawImage(image, (availW - w) / 2, topY + (availH - h) / 2, w, h);
                break;
            case DrawMode.Fragment:
                var src = new Rectangle(image.Width / 2, 0, image.Width / 2, image.Height / 2);   // права верхня чверть
                var dest = new Rectangle(0, topY, availW, availH);
                g.DrawImage(image, dest, src, GraphicsUnit.Pixel);
                break;
        }
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "natural") { SetMode(DrawMode.Natural); Refresh(); }
        if (demo == "fit") { SetMode(DrawMode.Fit); }
        if (demo == "prop") { SetMode(DrawMode.Proportional); }
        if (demo == "frag") { SetMode(DrawMode.Fragment); }
        if (demo == "resize") { ClientSize = new Size(900, 480); SetMode(DrawMode.Proportional); await Task.Delay(500); Refresh(); }
        if (demo == "open") OpenFile();
        if (demo == "bad")
        {
            string bad = Path.Combine(AppContext.BaseDirectory, "Images", "broken.png");
            File.WriteAllText(bad, "це не зображення");
            LoadImage(bad);
        }
    }
}
