using System.Data;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab12_ShopChart;

public class MainForm : Form
{
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly TabPage tabDb = new("База даних");
    private readonly TabPage tabChart = new("Діаграма");
    private readonly TextBox tbName = new() { Width = 150, Text = "Мишка Logic M1" };
    private readonly ComboBox cbCat = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDown };
    private readonly NumericUpDown nQty = new() { Width = 60, Maximum = 10000, Value = 25 };
    private readonly NumericUpDown nYear = new() { Width = 70, Minimum = 1990, Maximum = 2030, Value = 2025 };
    private readonly NumericUpDown nPrice = new() { Width = 80, Maximum = 1000000, DecimalPlaces = 2, Value = 799 };
    private readonly NumericUpDown nWeight = new() { Width = 60, Maximum = 1000, DecimalPlaces = 2, Value = 0.12m };
    private readonly TextBox tbSupplier = new() { Width = 120, Text = "ТОВ Техносвіт" };
    private readonly ComboBox cbQueryCat = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown nFrom = new() { Width = 70, Maximum = 1000000, Value = 5000 };
    private readonly NumericUpDown nTo = new() { Width = 70, Maximum = 1000000, Value = 20000 };
    private readonly TextBox tbLike = new() { Width = 90, Text = "%Alpha%" };
    private readonly NumericUpDown nDelQty = new() { Width = 55, Maximum = 10000, Value = 15 };
    private readonly Label lblSql = new() { AutoSize = false, Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(4), BackColor = Color.FromArgb(245, 247, 250), Font = new Font("Consolas", 9.5f) };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
    private readonly Chart chart = new() { Dock = DockStyle.Fill };
    private readonly RadioButton rbCol = new() { Text = "Стовпчаста (кількість за категоріями)", Checked = true, AutoSize = true };
    private readonly RadioButton rbPie = new() { Text = "Кругова (частка кількості)", AutoSize = true };
    private readonly RadioButton rbPrice = new() { Text = "Середня ціна за категоріями", AutoSize = true };
    private readonly Button btnChart = new() { Text = "Побудувати діаграму", Width = 170, Height = 28 };
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "Готово" };
    private readonly ShopDb db;
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "База даних, TabControl та діаграма Chart";
        ClientSize = new Size(960, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        db = new ShopDb(Path.Combine(AppContext.BaseDirectory, "shop12.db"));
        if (demo != null && db.FileExists) File.Delete(db.Path);   // чистий стан для зйомки
        if (!db.FileExists) db.CreateFile();
        db.CreateTable();
        BuildUi();
        Shown += (_, _) => { RefreshAll(); if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        FlowLayoutPanel Row(params Control[] cs)
        {
            var p = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(4, 2, 0, 0), WrapContents = false };
            p.Controls.AddRange(cs);
            return p;
        }
        Label L(string t) => new() { Text = t, AutoSize = true, Margin = new Padding(6, 7, 2, 0) };
        Button B(string t, int w, EventHandler h) { var b = new Button { Text = t, Width = w, Height = 28 }; b.Click += h; return b; }

        var gbAdd = new GroupBox { Text = "Додавання записів", Dock = DockStyle.Top, Height = 118 };
        var r1 = Row(L("Назва"), tbName, L("Категорія"), cbCat, L("К-сть"), nQty, L("Рік"), nYear);
        var r2 = Row(L("Ціна"), nPrice, L("Вага"), nWeight, L("Постачальник"), tbSupplier,
            B("Додати запис", 110, (_, _) => Safe(AddOne)), B("Додати 35 записів", 140, (_, _) => Safe(AddMany)));
        r1.Top = 20; r2.Top = 56;
        gbAdd.Controls.Add(r2); gbAdd.Controls.Add(r1);
        r1.Dock = DockStyle.Top; r2.Dock = DockStyle.Top;
        gbAdd.Controls.SetChildIndex(r1, 1); gbAdd.Controls.SetChildIndex(r2, 0);

        var gbQ = new GroupBox { Text = "Запити", Dock = DockStyle.Top, Height = 118 };
        var q1 = Row(L("Категорія"), cbQueryCat, B("SELECT за категорією", 160, (_, _) => Safe(QueryCat)),
            L("Ціна від"), nFrom, L("до"), nTo, B("SELECT за ціною", 130, (_, _) => Safe(QueryPrice)));
        var q2 = Row(L("Назва LIKE"), tbLike, B("SELECT за назвою", 130, (_, _) => Safe(QueryLike)),
            B("Показати всі", 110, (_, _) => Safe(ShowAll)), L("Кількість менша за"), nDelQty, B("DELETE", 80, (_, _) => Safe(DeleteLess)));
        gbQ.Controls.Add(q2); gbQ.Controls.Add(q1);
        gbQ.Controls.SetChildIndex(q1, 1); gbQ.Controls.SetChildIndex(q2, 0);

        tabDb.Controls.Add(grid); tabDb.Controls.Add(lblSql); tabDb.Controls.Add(gbQ); tabDb.Controls.Add(gbAdd);

        var top = Row(rbCol, rbPie, rbPrice, btnChart);
        top.Height = 40;
        tabChart.Controls.Add(chart); tabChart.Controls.Add(top);
        tabs.TabPages.Add(tabDb); tabs.TabPages.Add(tabChart);
        var st = new StatusStrip(); st.Items.Add(lblStatus);
        Controls.Add(tabs); Controls.Add(st);
        btnChart.Click += (_, _) => Safe(BuildChart);
        tabs.SelectedIndexChanged += (_, _) => { if (tabs.SelectedTab == tabChart) Safe(BuildChart); };
    }

    private void Safe(Action a)
    {
        try { a(); }
        catch (Exception ex)
        {
            lblStatus.Text = "Помилка: " + ex.Message;
            MessageBox.Show(this, ex.Message, "Помилка роботи з базою даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Show(string sql, string param, DataTable t)
    {
        grid.DataSource = t;
        lblSql.Text = $"{sql}   {param}\r\nУ вибірці записів: {t.Rows.Count}; усього в таблиці: {db.Count()}";
        lblStatus.Text = $"Вибірка: {t.Rows.Count} із {db.Count()}";
    }

    private void RefreshAll()
    {
        cbCat.Items.Clear(); cbQueryCat.Items.Clear();
        foreach (DataRow r in db.Query($"SELECT DISTINCT [Категорія] FROM [{ShopDb.Table}] ORDER BY [Категорія]").Rows)
        { cbCat.Items.Add(r[0]); cbQueryCat.Items.Add(r[0]); }
        if (cbQueryCat.Items.Count > 0 && cbQueryCat.SelectedIndex < 0) cbQueryCat.SelectedIndex = 0;
        if (cbCat.Text == "") cbCat.Text = "Миші";
        ShowAll();
    }

    private void ShowAll()
    {
        string sql = $"SELECT * FROM [{ShopDb.Table}] ORDER BY [Код]";
        Show(sql, "", db.Query(sql));
    }

    private void AddOne()
    {
        if (string.IsNullOrWhiteSpace(tbName.Text)) throw new InvalidOperationException("Введіть назву товару.");
        bool ok = db.TryInsert(tbName.Text.Trim(), cbCat.Text, (int)nQty.Value, (int)nYear.Value, (double)nPrice.Value, (double)nWeight.Value, tbSupplier.Text);
        if (!ok) { lblStatus.Text = "Запис із такою назвою вже існує - не додано"; MessageBox.Show(this, $"Товар «{tbName.Text}» уже є в таблиці.", "Дублікат", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        RefreshAll();
        lblStatus.Text = $"Запис «{tbName.Text}» додано";
    }

    private void AddMany()
    {
        int added = 0;
        foreach (var g in Generator.Make())
            if (db.TryInsert(g.N, g.C, g.Q, g.Y, g.P, g.W, g.S)) added++;
        RefreshAll();
        lblStatus.Text = $"Додано записів: {added}; усього {db.Count()}";
    }

    private void QueryCat()
    {
        string sql = $"SELECT * FROM [{ShopDb.Table}] WHERE [Категорія] = $c ORDER BY [Ціна]";
        Show(sql, $"[$c = '{cbQueryCat.Text}']", db.Query(sql, ("$c", cbQueryCat.Text)));
    }

    private void QueryPrice()
    {
        string sql = $"SELECT * FROM [{ShopDb.Table}] WHERE [Ціна] BETWEEN $a AND $b ORDER BY [Ціна]";
        Show(sql, $"[$a = {nFrom.Value}, $b = {nTo.Value}]", db.Query(sql, ("$a", (double)nFrom.Value), ("$b", (double)nTo.Value)));
    }

    private void QueryLike()
    {
        string sql = $"SELECT * FROM [{ShopDb.Table}] WHERE [Назва] LIKE $p ORDER BY [Назва]";
        Show(sql, $"[$p = '{tbLike.Text}']", db.Query(sql, ("$p", tbLike.Text)));
    }

    private void DeleteLess()
    {
        if (demo == null && MessageBox.Show(this, $"Видалити всі записи з кількістю менше {nDelQty.Value}?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        int n = db.Execute($"DELETE FROM [{ShopDb.Table}] WHERE [Кількість] < $q", ("$q", (int)nDelQty.Value));
        RefreshAll();
        lblStatus.Text = $"Видалено записів: {n}";
        lblSql.Text = $"DELETE FROM [{ShopDb.Table}] WHERE [Кількість] < {nDelQty.Value}   видалено: {n}\r\nЗалишилось записів: {db.Count()}";
    }

    private void BuildChart()
    {
        var t = db.Query($"SELECT [Категорія], SUM([Кількість]) AS Qty, AVG([Ціна]) AS Price FROM [{ShopDb.Table}] GROUP BY [Категорія] ORDER BY [Категорія]");
        chart.Series.Clear(); chart.Titles.Clear(); chart.ChartAreas.Clear(); chart.Legends.Clear();
        var area = new ChartArea("main");
        chart.ChartAreas.Add(area);
        bool pie = rbPie.Checked, price = rbPrice.Checked;
        var s = new Series(price ? "Середня ціна, грн" : "Одиниць") { ChartType = pie ? SeriesChartType.Pie : SeriesChartType.Column, IsValueShownAsLabel = true };
        foreach (DataRow r in t.Rows)
            s.Points.AddXY(r["Категорія"], price ? Math.Round(Convert.ToDouble(r["Price"]), 0) : Convert.ToDouble(r["Qty"]));
        if (pie) { s.Label = "#PERCENT{P0}"; s.LegendText = "#AXISLABEL"; chart.Legends.Add(new Legend("l")); }
        chart.Series.Add(s);
        chart.Titles.Add(pie ? "Частка кількості одиниць за категоріями" : price ? "Середня ціна за категоріями" : "Кількість одиниць товарів за категоріями");
        chart.Titles[0].Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        if (!pie)
        {
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.LabelStyle.Format = "0;-0;0";
            area.AxisY.Minimum = 0; // фіксований мінімум осі, щоб початок відліку підписувався як 0
            area.AxisX.Title = "Категорія"; area.AxisY.Title = price ? "Ціна, грн" : "Кількість, шт.";
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
        }
        lblStatus.Text = $"Діаграму побудовано за {t.Rows.Count} категоріями";
    }

    private async void RunDemo()
    {
        await Task.Delay(500);
        if (demo == "start") { Refresh(); return; }
        Safe(AddOne); await Task.Delay(150);
        if (demo == "dup") { tbName.Text = "Мишка Logic M1"; Safe(AddOne); return; }
        Safe(AddMany); await Task.Delay(200);
        if (demo == "many") return;
        if (demo == "cat") { cbQueryCat.SelectedItem = "Смартфони"; Safe(QueryCat); }
        if (demo == "price") { Safe(QueryPrice); }
        if (demo == "like") { Safe(QueryLike); }
        if (demo == "delete") { Safe(DeleteLess); }
        if (demo == "chart") { tabs.SelectedTab = tabChart; }
        if (demo == "pie") { rbPie.Checked = true; tabs.SelectedTab = tabChart; }
        if (demo == "price2") { rbPrice.Checked = true; tabs.SelectedTab = tabChart; }
    }
}
