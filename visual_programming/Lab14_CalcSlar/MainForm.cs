namespace Lab14_CalcSlar;

public class MainForm : Form
{
    private readonly DataGridView grid = new() { AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = true, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize, BackgroundColor = Color.White, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Button btnSolve = new() { Text = "Розв'язати (Calc)" };
    private readonly Button btnV1 = new() { Text = "Варіант 1" };
    private readonly Button btnSing = new() { Text = "Вироджена матриця" };
    private readonly TextBox txtOut = new() { Multiline = true, ReadOnly = true, Font = new Font("Consolas", 10.5f), BackColor = Color.White, ScrollBars = ScrollBars.Vertical };
    private readonly Label lblOffice = new() { AutoSize = true, ForeColor = Color.FromArgb(30, 110, 50) };
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "Введіть коефіцієнти системи" };
    private readonly string? demo;
    private string? lastFile;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Розв'язання СЛАР функціями табличного процесора";
        ClientSize = new Size(640, 470);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BuildUi();
        LoadVariant1();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        lblOffice.Text = "Табличний процесор: LibreOffice Calc (функції MDETERM, MINVERSE, MMULT)";
        lblOffice.Location = new Point(14, 10);
        Controls.Add(lblOffice);
        Controls.Add(new Label { Text = "Система A·X = B (кожен рядок: коефіцієнти при x1, x2, x3 і вільний член B):", Location = new Point(14, 38), AutoSize = true });
        grid.SetBounds(14, 62, 610, 130);
        for (int j = 1; j <= 3; j++) grid.Columns.Add("c" + j, $"x{j}");
        grid.Columns.Add("b", "B");
        grid.Rows.Add(3);
        for (int i = 0; i < 3; i++) grid.Rows[i].HeaderCell.Value = $"Рівняння {i + 1}";
        grid.RowHeadersWidth = 110;
        Controls.Add(grid);
        btnSolve.SetBounds(14, 204, 170, 34); btnV1.SetBounds(194, 204, 110, 34); btnSing.SetBounds(314, 204, 160, 34);
        Controls.AddRange(new Control[] { btnSolve, btnV1, btnSing });
        txtOut.SetBounds(14, 250, 610, 190);
        Controls.Add(txtOut);
        var st = new StatusStrip(); st.Items.Add(lblStatus); Controls.Add(st);
        btnSolve.Click += (_, _) => Solve();
        btnV1.Click += (_, _) => LoadVariant1();
        btnSing.Click += (_, _) => Load(new double[,] { { 1, 2, 3 }, { 2, 4, 6 }, { 1, 1, 1 } }, new double[] { 6, 12, 3 });
    }

    private void LoadVariant1() => Load(new double[,] { { 2, 3, 5 }, { 3, 7, 4 }, { 1, 2, 2 } }, new double[] { 10, 3, 3 });

    private void Load(double[,] a, double[] b)
    {
        for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) grid.Rows[i].Cells[j].Value = a[i, j]; grid.Rows[i].Cells[3].Value = b[i]; }
        txtOut.Clear();
    }

    private bool ReadInput(out double[,] a, out double[] b)
    {
        a = new double[3, 3]; b = new double[3];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j <= 3; j++)
            {
                string s = Convert.ToString(grid.Rows[i].Cells[j].Value)?.Replace(',', '.') ?? "";
                if (!double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v))
                {
                    MessageBox.Show(this, $"Клітинка (рівняння {i + 1}, стовпець {j + 1}) містить не число: «{s}».", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (j < 3) a[i, j] = v; else b[i] = v;
            }
        }
        return true;
    }

    private void Solve()
    {
        if (!ReadInput(out var a, out var b)) return;
        double det = Linear.Det(a);
        if (Math.Abs(det) < 1e-9)
        {
            txtOut.Text = $"det(A) = {det:0.####}\r\nМатриця вироджена: єдиного розв'язку немає.\r\nТаблицю не створено.";
            lblStatus.Text = "Визначник дорівнює нулю";
            MessageBox.Show(this, "Визначник матриці дорівнює нулю - система не має єдиного розв'язку.", "Вироджена матриця", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var x = Linear.Solve(a, b);
        string path = Path.Combine(AppContext.BaseDirectory, "slar_variant.xlsx");
        SheetBuilder.Build(path, a, b, "Розв'язання системи лінійних рівнянь матричним методом");
        lastFile = path;
        txtOut.Text = $"Розрахунок програми (для порівняння з таблицею):\r\n  det(A) = {det:0.####}\r\n" +
            string.Join("\r\n", x.Select((v, i) => $"  x{i + 1} = {v:0.####}")) +
            $"\r\nФайл для табличного процесора: {Path.GetFileName(path)}\r\nФункції в таблиці: MDETERM, MINVERSE, MMULT";
        lblStatus.Text = "Книгу створено, відкриваємо Calc";
        if (demo != "nolaunch") SheetBuilder.OpenInCalc(path, out _);
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "start") { Refresh(); return; }
        if (demo == "singular") { btnSing.PerformClick(); await Task.Delay(200); btnSolve.PerformClick(); return; }
        if (demo == "badinput") { grid.Rows[1].Cells[2].Value = "abc"; btnSolve.PerformClick(); return; }
        if (demo == "alt") { Load(new double[,] { { 4, 1, 2 }, { 3, 5, 1 }, { 1, 1, 3 } }, new double[] { 4, 7, 3 }); }
        btnSolve.PerformClick();
        Refresh();
    }
}
