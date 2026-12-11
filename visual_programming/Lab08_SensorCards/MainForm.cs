namespace Lab08_SensorCards;

public class MainForm : Form
{
    private readonly MetricCard[] cards =
    {
        new() { Title = "Температура", Unit = "°C", MinLimit = 10, MaxLimit = 30, Left = 12, Top = 12 },
        new() { Title = "Вологість", Unit = "%", MinLimit = 30, MaxLimit = 70, Left = 212, Top = 12 },
        new() { Title = "Тиск", Unit = "гПа", MinLimit = 980, MaxLimit = 1040, Left = 412, Top = 12 },
        new() { Title = "Рівень CO2", Unit = "ppm", MinLimit = 350, MaxLimit = 1000, Left = 612, Top = 12 }
    };
    private readonly TrendStrip trend = new() { Bounds = new Rectangle(12, 172, 790, 64), LineColor = Color.SteelBlue };
    private readonly NumberBox txtManual = new() { Width = 70 };
    private readonly ComboBox cmbSensor = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly DataGridView grid = new() { ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
    private readonly Label lblStats = new() { AutoSize = true };
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "Готово" };
    private readonly ReadingsDb db;
    private readonly Random rnd = new(2026);
    private readonly string? demo;
    private int trendIndex = 0;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Картки датчиків і база даних";
        ClientSize = new Size(820, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        string dir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dir);
        db = new ReadingsDb(Path.Combine(dir, demo == null ? "sensors.db" : $"sensors_{demo}.db"));
        db.Clear();
        BuildUi();
        foreach (var c in cards) c.AlertRaised += (s, v) => lblStatus.Text = $"УВАГА: {((MetricCard)s!).Title} = {v:0.#} {((MetricCard)s!).Unit} - поза нормою";
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        foreach (var c in cards) { c.Size = new Size(190, 150); Controls.Add(c); cmbSensor.Items.Add(c.Title); }
        cmbSensor.Items.Insert(0, "Усі датчики");
        cmbSensor.SelectedIndex = 0;
        Controls.Add(trend);

        var bar = new Panel { Bounds = new Rectangle(12, 246, 796, 40) };
        var btnRead = new Button { Text = "Зняти показники", Bounds = new Rectangle(0, 4, 130, 30) };
        var lblM = new Label { Text = "Температура вручну:", Location = new Point(144, 10), AutoSize = true };
        txtManual.Location = new Point(290, 7);
        var btnManual = new Button { Text = "Задати", Bounds = new Rectangle(368, 4, 70, 30) };
        cmbSensor.Location = new Point(470, 7);
        var btnFilter = new Button { Text = "Показати", Bounds = new Rectangle(608, 4, 80, 30) };
        var btnClear = new Button { Text = "Очистити БД", Bounds = new Rectangle(694, 4, 100, 30) };
        bar.Controls.AddRange(new Control[] { btnRead, lblM, txtManual, btnManual, cmbSensor, btnFilter, btnClear });
        Controls.Add(bar);

        grid.Bounds = new Rectangle(12, 292, 796, 240);
        grid.Columns.Add("id", "№"); grid.Columns.Add("sensor", "Датчик"); grid.Columns.Add("value", "Значення");
        grid.Columns.Add("status", "Стан"); grid.Columns.Add("time", "Час");
        grid.Columns[0].FillWeight = 20;
        Controls.Add(grid);
        lblStats.Location = new Point(12, 538);
        Controls.Add(lblStats);
        var st = new StatusStrip(); st.Items.Add(lblStatus); Controls.Add(st);

        btnRead.Click += (_, _) => TakeReadings();
        btnManual.Click += (_, _) => SetManual();
        btnFilter.Click += (_, _) => Reload();
        btnClear.Click += (_, _) => { db.Clear(); Reload(); lblStatus.Text = "Історію очищено"; };
    }

    private static string StateText(MetricState s) => s switch { MetricState.Critical => "КРИТИЧНО", MetricState.Warning => "УВАГА", _ => "НОРМА" };

    private void Apply(MetricCard c, double v)
    {
        c.UpdateValue(v);
        db.Insert(c.Title, v, StateText(c.State), DateTime.Now.AddSeconds(trendIndex));
    }

    private void TakeReadings()
    {
        trendIndex++;
        double t = 18 + rnd.NextDouble() * 10;
        Apply(cards[0], Math.Round(t, 1));
        Apply(cards[1], Math.Round(40 + rnd.NextDouble() * 25, 1));
        Apply(cards[2], Math.Round(1000 + rnd.NextDouble() * 30, 1));
        Apply(cards[3], Math.Round(450 + rnd.NextDouble() * 520, 0));
        trend.Add(cards[0].Value);
        lblStatus.Text = "Показники зчитано та збережено в БД";
        Reload();
    }

    private void SetManual()
    {
        if (!txtManual.TryGetValue(out double v)) { MessageBox.Show(this, "Введіть число", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        trendIndex++;
        Apply(cards[0], v);
        trend.Add(v);
        Reload();
    }

    private void Reload()
    {
        string? sensor = cmbSensor.SelectedIndex <= 0 ? null : (string)cmbSensor.SelectedItem!;
        grid.Rows.Clear();
        foreach (var r in db.Select(sensor))
        {
            int i = grid.Rows.Add(r.Id, r.Sensor, r.Value.ToString("0.#"), r.Status, r.Time);
            if (r.Status == "КРИТИЧНО") grid.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 215, 215);
            else if (r.Status == "УВАГА") grid.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
        }
        if (sensor != null)
        {
            var s = db.Stats(sensor);
            lblStats.Text = $"{sensor}: записів {s.Count}, середнє {s.Avg:0.0}, мін {s.Min:0.#}, макс {s.Max:0.#}";
        }
        else lblStats.Text = $"Усього записів у таблиці Readings: {grid.Rows.Count}";
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "start") { Refresh(); return; }
        for (int i = 0; i < 8; i++) TakeReadings();
        if (demo == "alert") { txtManual.Text = "34,5"; SetManual(); }
        if (demo == "filter") { cmbSensor.SelectedIndex = 1; Reload(); }
        if (demo == "invalid") { txtManual.Text = "-"; SetManual(); }
    }
}
