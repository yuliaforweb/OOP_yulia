using System.Data;

namespace Lab13_DocxTable;

public class MainForm : Form
{
    private readonly NumericUpDown nRows = new() { Minimum = 1, Maximum = 50, Value = 6, Width = 70 };
    private readonly NumericUpDown nCols = new() { Minimum = 1, Maximum = 15, Value = 5, Width = 70 };
    private readonly TextBox tbTitle = new() { Text = "Автоматично згенерована таблиця", Width = 330 };
    private readonly ComboBox cbFill = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly Label lblFolder = new() { AutoSize = true };
    private readonly Button btnCreate = new() { Text = "Створити документ", Width = 170, Height = 32 };
    private readonly Button btnOpen = new() { Text = "Відкрити в Writer", Width = 170, Height = 32, Enabled = false };
    private readonly Button btnFolder = new() { Text = "Папка...", Width = 90, Height = 28 };
    private readonly DataGridView preview = new() { ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
    private readonly Label lblOffice = new() { AutoSize = true };
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "Готово" };
    private string folder = AppContext.BaseDirectory;
    private string? lastFile;
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Створення таблиці в документі";
        ClientSize = new Size(720, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BuildUi();
        Preview();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        lblOffice.Text = "Текстовий процесор: LibreOffice Writer (формат .docx)";
        lblOffice.Location = new Point(14, 12); lblOffice.ForeColor = Color.FromArgb(30, 110, 50);
        Controls.Add(lblOffice);
        Controls.Add(new Label { Text = "Кількість рядків N:", Location = new Point(14, 46), AutoSize = true }); nRows.Location = new Point(160, 42);
        Controls.Add(new Label { Text = "Кількість стовпців M:", Location = new Point(250, 46), AutoSize = true }); nCols.Location = new Point(410, 42);
        Controls.Add(new Label { Text = "Заголовок:", Location = new Point(14, 82), AutoSize = true }); tbTitle.Location = new Point(100, 78);
        Controls.Add(new Label { Text = "Заповнення:", Location = new Point(14, 118), AutoSize = true }); cbFill.Location = new Point(100, 114);
        cbFill.Items.AddRange(new object[] { "Індекси (Р1С1)", "Добуток індексів", "Випадкові числа" });
        cbFill.SelectedIndex = 0;
        btnFolder.Location = new Point(320, 112);
        lblFolder.Location = new Point(14, 152); lblFolder.Text = "Папка: " + folder;
        btnCreate.Location = new Point(14, 180); btnOpen.Location = new Point(194, 180);
        Controls.AddRange(new Control[] { nRows, nCols, tbTitle, cbFill, btnFolder, lblFolder, btnCreate, btnOpen });
        Controls.Add(new Label { Text = "Попередній перегляд даних таблиці:", Location = new Point(14, 224), AutoSize = true });
        preview.SetBounds(14, 246, 692, 240);
        Controls.Add(preview);
        var st = new StatusStrip(); st.Items.Add(lblStatus); Controls.Add(st);

        foreach (var n in new[] { nRows, nCols }) n.ValueChanged += (_, _) => Preview();
        cbFill.SelectedIndexChanged += (_, _) => Preview();
        btnFolder.Click += (_, _) =>
        {
            using var d = new FolderBrowserDialog { SelectedPath = folder, Description = "Папка для збереження документа" };
            if (d.ShowDialog(this) == DialogResult.OK) { folder = d.SelectedPath; lblFolder.Text = "Папка: " + folder; }
        };
        btnCreate.Click += (_, _) => Create(false);
        btnOpen.Click += (_, _) => OpenLast();
    }

    private string[,] Data() => DocxBuilder.MakeData((int)nRows.Value, (int)nCols.Value, cbFill.Text);

    private void Preview()
    {
        var d = Data();
        var t = new DataTable();
        for (int j = 0; j < d.GetLength(1); j++) t.Columns.Add(d[0, j]);
        for (int i = 1; i < d.GetLength(0); i++)
        {
            var r = t.NewRow();
            for (int j = 0; j < d.GetLength(1); j++) r[j] = d[i, j];
            t.Rows.Add(r);
        }
        preview.DataSource = t;
        foreach (DataGridViewColumn c in preview.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
    }

    private void Create(bool open)
    {
        try
        {
            string name = $"table_{nRows.Value}x{nCols.Value}.docx";
            string path = Path.Combine(folder, name);
            DocxBuilder.Build(path, tbTitle.Text, Data());
            lastFile = path;
            btnOpen.Enabled = true;
            lblStatus.Text = $"Створено: {name} ({nRows.Value} рядків x {nCols.Value} стовпців)";
            if (open) OpenLast();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Помилка: " + ex.Message;
            MessageBox.Show(this, ex.Message, "Не вдалося створити документ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenLast()
    {
        if (lastFile == null) return;
        if (DocxBuilder.OpenInWriter(lastFile, out var how)) lblStatus.Text = $"Документ відкрито: {how}";
        else MessageBox.Show(this, how, "Не вдалося відкрити документ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "start") { Refresh(); return; }
        if (demo == "random") { cbFill.SelectedIndex = 2; nRows.Value = 8; nCols.Value = 4; tbTitle.Text = "Таблиця випадкових чисел"; }
        if (demo == "wide") { cbFill.SelectedIndex = 1; nRows.Value = 6; nCols.Value = 9; tbTitle.Text = "Таблиця добутків"; }
        if (demo == "open" || demo == "openrandom" || demo == "openwide")
        {
            if (demo == "openrandom") { cbFill.SelectedIndex = 2; nRows.Value = 8; nCols.Value = 4; tbTitle.Text = "Таблиця випадкових чисел"; }
            if (demo == "openwide") { cbFill.SelectedIndex = 1; nRows.Value = 6; nCols.Value = 9; tbTitle.Text = "Таблиця добутків"; }
            Create(true); return;
        }
        btnCreate.PerformClick();
        Refresh();
    }
}
