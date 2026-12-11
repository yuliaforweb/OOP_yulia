using System.Data;

namespace Lab11_SqliteSchema;

public class MainForm : Form
{
    private readonly Button btnDb = new() { Text = "1. Створити базу даних" };
    private readonly Button btnTable = new() { Text = "2. Створити таблицю" };
    private readonly Button btnAdd = new() { Text = "3. Додати запис" };
    private readonly Button btnShow = new() { Text = "4. Показати записи" };
    private readonly Button btnEdit = new() { Text = "5. Змінити ціну" };
    private readonly Button btnDel = new() { Text = "6. Видалити запис" };
    private readonly TextBox log = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 9.5f), BackColor = Color.White };
    private readonly DataGridView gridStruct = new() { ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
    private readonly DataGridView gridData = new() { ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "База даних не створена" };
    private readonly ShopDb db;
    private readonly string? demo;
    private int sample = 0;

    private static readonly (string N, string C, int Q, int Y, double P, double W, string S)[] Samples =
    {
        ("Ноутбук Nova 15", "Ноутбуки", 12, 2024, 32990, 1.8, "ТОВ Техносвіт"),
        ("Смартфон Alpha X", "Смартфони", 40, 2025, 18499.5, 0.19, "ПП Мобайл-Центр"),
        ("Навушники Delta Pro", "Навушники", 75, 2023, 2390, 0.25, "ТОВ Аудіосфера"),
        ("Монітор Sigma 27\"", "Монітори", 18, 2024, 9750, 4.6, "ТОВ Техносвіт"),
        ("Клавіатура Omega K2", "Клавіатури", 60, 2022, 1890.9, 0.9, "ФОП Левченко")
    };

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Підключення до бази даних (ADO.NET, SQLite)";
        ClientSize = new Size(940, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        db = new ShopDb(Path.Combine(AppContext.BaseDirectory, "shop11.db"));
        BuildUi();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        var bs = new[] { btnDb, btnTable, btnAdd, btnShow, btnEdit, btnDel };
        int x = 12;
        foreach (var b in bs) { b.SetBounds(x, 10, 150, 34); Controls.Add(b); x += 154; }
        log.SetBounds(12, 52, 916, 100);
        Controls.Add(log);
        Controls.Add(new Label { Text = "Структура таблиці (прочитана з бази):", Location = new Point(12, 158), AutoSize = true });
        gridStruct.SetBounds(12, 180, 916, 215);
        Controls.Add(gridStruct);
        Controls.Add(new Label { Text = "Записи таблиці:", Location = new Point(12, 402), AutoSize = true });
        gridData.SetBounds(12, 424, 916, 200);
        Controls.Add(gridData);
        var st = new StatusStrip(); st.Items.Add(lblStatus); Controls.Add(st);

        btnDb.Click += (_, _) => Safe(CreateDb);
        btnTable.Click += (_, _) => Safe(CreateTable);
        btnAdd.Click += (_, _) => Safe(AddRecord);
        btnShow.Click += (_, _) => Safe(ShowAll);
        btnEdit.Click += (_, _) => Safe(EditPrice);
        btnDel.Click += (_, _) => Safe(DeleteRecord);
    }

    private void Say(string s) { log.AppendText($"[{DateTime.Now:HH:mm:ss}] {s}\r\n"); }

    // усі операції з БД обгорнуті в try-catch: помилка показується користувачу
    private void Safe(Action a)
    {
        try { a(); }
        catch (Exception ex)
        {
            Say("ПОМИЛКА: " + ex.Message);
            lblStatus.Text = "Помилка: " + ex.Message;
            MessageBox.Show(this, ex.Message, "Помилка роботи з базою даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CreateDb()
    {
        db.CreateFile();
        Say($"Створено файл бази даних: {Path.GetFileName(db.Path)}");
        Say("Підключення виконано: Data Source=" + Path.GetFileName(db.Path));
        lblStatus.Text = "Базу даних створено";
    }

    private void CreateTable()
    {
        if (!db.FileExists) throw new InvalidOperationException("Спочатку створіть базу даних (кнопка 1).");
        string sql = db.CreateTable();
        Say("Виконано запит:");
        Say(sql);
        gridStruct.DataSource = db.ReadStructure();
        lblStatus.Text = $"Таблицю «{ShopDb.Table}» створено, полів: {ShopDb.Fields.Length}";
    }

    private void AddRecord()
    {
        var s = Samples[sample % Samples.Length]; sample++;
        int id = db.Insert(s.N, s.C, s.Q, s.Y, s.P, s.W, s.S);
        Say($"INSERT: додано запис Код={id} «{s.N}»");
        ShowAll();
    }

    private void ShowAll()
    {
        gridData.DataSource = db.SelectAll();
        lblStatus.Text = $"Записів у таблиці: {db.Count()}";
    }

    private void EditPrice()
    {
        if (gridData.CurrentRow == null) throw new InvalidOperationException("Виберіть запис у таблиці.");
        int id = Convert.ToInt32(gridData.CurrentRow.Cells["Код"].Value);
        int n = db.Execute($"UPDATE [{ShopDb.Table}] SET [Ціна] = ROUND([Ціна] * 1.1, 2) WHERE [Код] = $id", ("$id", id));
        Say($"UPDATE: ціну запису Код={id} збільшено на 10 % (змінено рядків: {n})");
        ShowAll();
    }

    private void DeleteRecord()
    {
        if (gridData.CurrentRow == null) throw new InvalidOperationException("Виберіть запис у таблиці.");
        int id = Convert.ToInt32(gridData.CurrentRow.Cells["Код"].Value);
        string name = Convert.ToString(gridData.CurrentRow.Cells["Назва"].Value) ?? "";
        if (demo == null && MessageBox.Show(this, $"Видалити запис «{name}»?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        db.Execute($"DELETE FROM [{ShopDb.Table}] WHERE [Код] = $id", ("$id", id));
        Say($"DELETE: видалено запис Код={id} «{name}»");
        ShowAll();
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "start") { Refresh(); return; }
        if (demo == "noTable") { if (File.Exists(db.Path)) File.Delete(db.Path); Safe(CreateTable); return; }    // таблиця без бази: помилка
        btnDb.PerformClick(); await Task.Delay(200);
        if (demo == "db") return;
        btnTable.PerformClick(); await Task.Delay(200);
        if (demo == "table") return;
        for (int i = 0; i < 5; i++) { btnAdd.PerformClick(); await Task.Delay(100); }
        if (demo == "records") return;
        gridData.CurrentCell = gridData.Rows[1].Cells[1];
        btnEdit.PerformClick(); await Task.Delay(200);
        if (demo == "edit") return;
        gridData.CurrentCell = gridData.Rows[3].Cells[1];
        btnDel.PerformClick(); await Task.Delay(200);
    }
}
