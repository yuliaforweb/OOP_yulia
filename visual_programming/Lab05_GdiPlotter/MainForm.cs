using System.Drawing.Imaging;

namespace Lab05_GdiPlotter;

public class MainForm : Form
{
    private readonly PlotCanvas canvas = new();
    private readonly ComboBox cmbFunc = new();
    private readonly NumericUpDown numFrom = new();
    private readonly NumericUpDown numTo = new();
    private readonly CheckBox chkGrid = new() { Text = "Сітка", Checked = true };
    private readonly CheckBox chkFill = new() { Text = "Заливка під кривою", Checked = true };
    private readonly RadioButton rbPlot = new() { Text = "Графік", Checked = true };
    private readonly RadioButton rbShapes = new() { Text = "Фігури" };
    private readonly TrackBar trkWidth = new();
    private readonly Button btnColor = new() { Text = "Колір лінії..." };
    private readonly Button btnSave = new() { Text = "Зберегти PNG..." };
    private readonly ToolStripStatusLabel lblPos = new();
    private readonly ToolStripStatusLabel lblInfo = new();
    private readonly string? demo;

    private static readonly (string Name, Func<double, double> F)[] Funcs =
    {
        ("sin(x) · cos(2x)", x => Math.Sin(x) * Math.Cos(2 * x)),
        ("x² / 4 − 3", x => x * x / 4 - 3),
        ("e^(−0.2x) · cos(3x)", x => Math.Exp(-0.2 * x) * Math.Cos(3 * x)),
        ("x · sin(x)", x => x * Math.Sin(x)),
        ("sin(x) / x", x => Math.Abs(x) < 1e-9 ? 1 : Math.Sin(x) / x),
        ("|x| − 3", x => Math.Abs(x) - 3)
    };

    public MainForm(string? demo)
    {
        this.demo = demo;
        BuildUi();
        ApplyParams();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        Text = "Побудова графіків засобами GDI+";
        ClientSize = new Size(940, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        var panel = new Panel { Dock = DockStyle.Right, Width = 215, BackColor = Color.FromArgb(244, 246, 248), Padding = new Padding(10) };
        int y = 12;
        panel.Controls.Add(new Label { Text = "Функція y = f(x):", Location = new Point(10, y), AutoSize = true });
        cmbFunc.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFunc.SetBounds(10, y + 24, 192, 26);
        foreach (var f in Funcs) cmbFunc.Items.Add(f.Name);
        cmbFunc.SelectedIndex = 0;
        panel.Controls.Add(cmbFunc);

        y += 64;
        panel.Controls.Add(new Label { Text = "x від:", Location = new Point(10, y + 4), AutoSize = true });
        numFrom.SetBounds(62, y, 70, 26);
        numFrom.Minimum = -50; numFrom.Maximum = 0; numFrom.Value = -10;
        panel.Controls.Add(numFrom);
        panel.Controls.Add(new Label { Text = "до:", Location = new Point(10, y + 38), AutoSize = true });
        numTo.SetBounds(62, y + 34, 70, 26);
        numTo.Minimum = 1; numTo.Maximum = 50; numTo.Value = 10;
        panel.Controls.Add(numTo);

        y += 76;
        chkGrid.Location = new Point(10, y); chkGrid.AutoSize = true;
        chkFill.Location = new Point(10, y + 28); chkFill.AutoSize = true;
        panel.Controls.AddRange(new Control[] { chkGrid, chkFill });

        y += 66;
        panel.Controls.Add(new Label { Text = "Товщина лінії:", Location = new Point(10, y), AutoSize = true });
        trkWidth.SetBounds(6, y + 20, 200, 40);
        trkWidth.Minimum = 1; trkWidth.Maximum = 8; trkWidth.Value = 3;
        panel.Controls.Add(trkWidth);

        y += 66;
        btnColor.SetBounds(10, y, 192, 30);
        panel.Controls.Add(btnColor);

        y += 44;
        var grp = new GroupBox { Text = "Режим", Bounds = new Rectangle(10, y, 192, 82) };
        rbPlot.Location = new Point(12, 24); rbPlot.AutoSize = true;
        rbShapes.Location = new Point(12, 50); rbShapes.AutoSize = true;
        grp.Controls.AddRange(new Control[] { rbPlot, rbShapes });
        panel.Controls.Add(grp);

        y += 98;
        btnSave.SetBounds(10, y, 192, 30);
        panel.Controls.Add(btnSave);

        canvas.Dock = DockStyle.Fill;
        var status = new StatusStrip();
        lblInfo.Spring = true;
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        status.Items.AddRange(new ToolStripItem[] { lblInfo, lblPos });

        Controls.Add(canvas);
        Controls.Add(panel);
        Controls.Add(status);

        cmbFunc.SelectedIndexChanged += (_, _) => ApplyParams();
        numFrom.ValueChanged += (_, _) => ApplyParams();
        numTo.ValueChanged += (_, _) => ApplyParams();
        chkGrid.CheckedChanged += (_, _) => ApplyParams();
        chkFill.CheckedChanged += (_, _) => ApplyParams();
        rbShapes.CheckedChanged += (_, _) => ApplyParams();
        trkWidth.ValueChanged += (_, _) => ApplyParams();
        btnColor.Click += (_, _) => PickColor();
        btnSave.Click += (_, _) => SavePng();

        canvas.MouseMove += (_, e) => { canvas.Cursor_ = e.Location; canvas.Invalidate(); ShowPos(e.Location); };
        canvas.MouseLeave += (_, _) => { canvas.Cursor_ = null; canvas.Invalidate(); };
    }

    private void ApplyParams()
    {
        if (numTo.Value <= numFrom.Value) return;
        var f = Funcs[cmbFunc.SelectedIndex];
        canvas.F = f.F;
        canvas.FuncName = f.Name;
        canvas.XMin = (double)numFrom.Value;
        canvas.XMax = (double)numTo.Value;
        canvas.ShowGrid = chkGrid.Checked;
        canvas.FillArea = chkFill.Checked;
        canvas.ShowShapes = rbShapes.Checked;
        canvas.LineWidth = trkWidth.Value;
        canvas.Invalidate();
        lblInfo.Text = rbShapes.Checked ? "Режим: геометричні примітиви" : $"y = {f.Name},  x від {numFrom.Value} до {numTo.Value}";
    }

    private void ShowPos(Point p)
    {
        var (x, y) = canvas.ToWorld(p);
        lblPos.Text = $"x = {x:0.00}   f(x) = {y:0.00}   точок: {canvas.PointCount}";
    }

    private void PickColor()
    {
        using var dlg = new ColorDialog { Color = canvas.LineColor };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        canvas.LineColor = dlg.Color;
        canvas.Invalidate();
    }

    private void SavePng(string? path = null)
    {
        if (path == null)
        {
            using var dlg = new SaveFileDialog { Filter = "PNG (*.png)|*.png", FileName = "graph.png" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            path = dlg.FileName;
        }
        using var bmp = canvas.Render();
        bmp.Save(path, ImageFormat.Png);
        lblInfo.Text = $"Збережено: {Path.GetFileName(path)} ({bmp.Width}×{bmp.Height})";
    }

    // ---------- сценарії для автоматичної зйомки ----------
    private void RunDemo()
    {
        var t = new System.Windows.Forms.Timer { Interval = 800 };
        t.Tick += (_, _) =>
        {
            t.Stop();
            switch (demo)
            {
                case "cursor":
                    canvas.Cursor_ = new Point(canvas.Width / 2 + 60, 120);
                    ShowPos(canvas.Cursor_.Value);
                    canvas.Invalidate();
                    break;
                case "damped":
                    cmbFunc.SelectedIndex = 2; numFrom.Value = -5; numTo.Value = 15; trkWidth.Value = 4;
                    canvas.LineColor = Color.FromArgb(192, 57, 43);
                    break;
                case "shapes": rbShapes.Checked = true; break;
                case "color": PickColor(); break;
                case "export": SavePng(Path.Combine(AppContext.BaseDirectory, "graph.png")); break;
            }
        };
        t.Start();
    }
}
