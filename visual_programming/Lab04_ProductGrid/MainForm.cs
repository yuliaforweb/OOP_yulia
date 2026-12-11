using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Lab04_ProductGrid;

public class MainForm : Form
{
    private static readonly string[] Genres = { "Програмування", "Бази даних", "Алгоритми", "Мережі", "Дизайн" };

    private readonly BindingList<BookItem> all = new();
    private readonly BindingSource source = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtSearch = new();
    private readonly ToolStripStatusLabel lblCount = new();
    private readonly ToolStripStatusLabel lblSum = new();
    private readonly ToolStripStatusLabel lblInfo = new();
    private readonly string? demo;
    private int nextId = 1;

    public MainForm(string? demo)
    {
        this.demo = demo;
        BuildUi();
        Seed();
        source.DataSource = all;
        grid.DataSource = source;
        all.ListChanged += (_, _) => UpdateStatus();
        UpdateStatus();
        lblInfo.Text = "Каталог завантажено";
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    // ---------- інтерфейс ----------
    private void BuildUi()
    {
        Text = "Каталог книг бібліотеки";
        ClientSize = new Size(900, 470);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        var top = new Panel { Dock = DockStyle.Top, Height = 48 };
        txtSearch.SetBounds(12, 12, 190, 26);
        var btnFind = new Button { Text = "Знайти", Bounds = new Rectangle(210, 10, 80, 30) };
        var btnAll = new Button { Text = "Усі", Bounds = new Rectangle(296, 10, 60, 30) };
        var btnAdd = new Button { Text = "Додати книгу", Bounds = new Rectangle(400, 10, 120, 30) };
        var btnDel = new Button { Text = "Видалити", Bounds = new Rectangle(526, 10, 90, 30) };
        var btnCsv = new Button { Text = "Експорт CSV", Bounds = new Rectangle(660, 10, 100, 30) };
        var btnJson = new Button { Text = "Експорт JSON", Bounds = new Rectangle(766, 10, 112, 30) };
        btnFind.Click += (_, _) => ApplyFilter();
        btnAll.Click += (_, _) => { txtSearch.Clear(); ApplyFilter(); };
        btnAdd.Click += (_, _) => AddBook();
        btnDel.Click += (_, _) => DeleteSelected();
        btnCsv.Click += (_, _) => ExportCsv();
        btnJson.Click += (_, _) => ExportJson();
        top.Controls.AddRange(new Control[] { txtSearch, btnFind, btnAll, btnAdd, btnDel, btnCsv, btnJson });

        grid.Dock = DockStyle.Fill;
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.BackgroundColor = Color.White;
        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 248);

        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "№", Width = 40, ReadOnly = true });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Назва книги", Width = 250 });
        var genreCol = new DataGridViewComboBoxColumn { DataPropertyName = "Genre", HeaderText = "Жанр", Width = 130, FlatStyle = FlatStyle.Flat };
        genreCol.Items.AddRange(Genres);
        grid.Columns.Add(genreCol);
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Price", HeaderText = "Ціна, грн", Width = 90,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Copies", HeaderText = "Примірників", Width = 90 });
        grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "InStock", HeaderText = "В наявності", Width = 85, ReadOnly = true });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Total", HeaderText = "Вартість, грн", Width = 105, ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "colIssue", HeaderText = "Дія", Text = "Видати 1 шт.", UseColumnTextForButtonValue = true, Width = 95 });

        grid.CellValidating += Grid_CellValidating;
        grid.CellContentClick += Grid_CellContentClick;
        grid.DataError += (_, e) => { e.ThrowException = false; };

        var status = new StatusStrip();
        lblInfo.Spring = true;
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        status.Items.AddRange(new ToolStripItem[] { lblInfo, lblCount, lblSum });

        Controls.Add(grid);
        Controls.Add(top);
        Controls.Add(status);
    }

    private void Seed()
    {
        Add("Основи C# та .NET", "Програмування", 520m, 8);
        Add("Windows Forms на практиці", "Програмування", 480m, 5);
        Add("SQL для початківців", "Бази даних", 390m, 12);
        Add("Алгоритми та структури даних", "Алгоритми", 640m, 3);
        Add("Комп'ютерні мережі", "Мережі", 710m, 1);
        Add("UX-дизайн інтерфейсів", "Дизайн", 450m, 0);
    }

    private BookItem Add(string title, string genre, decimal price, int copies)
    {
        var b = new BookItem { Id = nextId++, Title = title, Genre = genre, Price = price, Copies = copies };
        all.Add(b);
        return b;
    }

    // ---------- обробники ----------
    private void UpdateStatus()
    {
        var rows = source.List.Cast<BookItem>().ToList();
        lblCount.Text = $"Записів: {rows.Count}";
        lblSum.Text = $"Загальна вартість: {rows.Sum(r => r.Total).ToString("N2")} грн";
    }

    private void Grid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        string col = grid.Columns[e.ColumnIndex].DataPropertyName;
        string text = e.FormattedValue?.ToString() ?? "";
        string? error = null;

        if (col == "Title" && string.IsNullOrWhiteSpace(text))
            error = "Назва книги не може бути порожньою.";
        else if (col == "Price" && (!decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal p) || p <= 0))
            error = "Ціна має бути додатним числом.";
        else if (col == "Copies" && (!int.TryParse(text, out int n) || n < 0))
            error = "Кількість має бути цілим числом не менше 0.";

        if (error != null)
        {
            e.Cancel = true;
            grid.Rows[e.RowIndex].ErrorText = error;
            lblInfo.Text = "Помилка: " + error;
            MessageBox.Show(this, error, "Некоректне значення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            grid.Rows[e.RowIndex].ErrorText = "";
        }
    }

    private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colIssue") return;
        var b = (BookItem)grid.Rows[e.RowIndex].DataBoundItem;
        if (b.Copies == 0)
        {
            lblInfo.Text = $"«{b.Title}» — примірників немає";
            return;
        }
        b.Copies--;
        lblInfo.Text = $"Видано 1 шт.: «{b.Title}», залишилось {b.Copies}";
        UpdateStatus();
    }

    private void AddBook()
    {
        var b = Add($"Нова книга #{nextId}", "Програмування", 100m, 1);
        source.Position = source.IndexOf(b);
        lblInfo.Text = $"Додано запис №{b.Id}";
    }

    private void DeleteSelected()
    {
        if (source.Current is not BookItem b) return;
        var r = MessageBox.Show(this, $"Видалити запис «{b.Title}»?", "Підтвердження видалення",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;
        all.Remove(b);
        lblInfo.Text = $"Запис №{b.Id} видалено";
    }

    private void ApplyFilter()
    {
        string q = txtSearch.Text.Trim();
        source.DataSource = q.Length == 0
            ? all
            : new BindingList<BookItem>(all.Where(b => b.Title.Contains(q, StringComparison.CurrentCultureIgnoreCase)
                                                    || b.Genre.Contains(q, StringComparison.CurrentCultureIgnoreCase)).ToList());
        UpdateStatus();
        lblInfo.Text = q.Length == 0 ? "Фільтр скинуто" : $"Фільтр «{q}»: знайдено {source.Count}";
    }

    private void ExportCsv()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "books.csv");
        var sb = new StringBuilder("Id;Title;Genre;Price;Copies\n");
        foreach (var b in all)
            sb.AppendLine($"{b.Id};{b.Title};{b.Genre};{b.Price.ToString(CultureInfo.InvariantCulture)};{b.Copies}");
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        lblInfo.Text = "CSV збережено: " + Path.GetFileName(path);
    }

    private void ExportJson()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "books.json");
        File.WriteAllText(path, JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        lblInfo.Text = "JSON збережено: " + Path.GetFileName(path);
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
                case "add": AddBook(); break;
                case "issue":
                    all[1].Copies = 6; all[3].Copies = 3;
                    grid.CurrentCell = grid.Rows[3].Cells[4];
                    Grid_CellContentClick(null, new DataGridViewCellEventArgs(grid.Columns["colIssue"].Index, 3));
                    break;
                case "filter": txtSearch.Text = "програм"; ApplyFilter(); break;
                case "delete": grid.CurrentCell = grid.Rows[4].Cells[1]; DeleteSelected(); break;
                case "invalid":
                    grid.CurrentCell = grid.Rows[0].Cells[3];
                    grid.BeginEdit(true);
                    var t2 = new System.Windows.Forms.Timer { Interval = 700 };
                    t2.Tick += (_, _) =>
                    {
                        t2.Stop();
                        if (grid.EditingControl is TextBox tb) tb.Text = "-500";
                        grid.CurrentCell = grid.Rows[1].Cells[1];   // вихід із комірки запускає CellValidating
                    };
                    t2.Start();
                    break;
                case "export": ExportCsv(); ExportJson(); break;
            }
        };
        t.Start();
    }
}
