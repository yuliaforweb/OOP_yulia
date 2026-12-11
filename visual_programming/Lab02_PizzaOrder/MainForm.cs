using System.Globalization;
using System.Text;

namespace Lab02_PizzaOrder;

public class MainForm : Form
{
    // ---------- довідник цін ----------
    private static readonly (string Name, decimal Price)[] Pizzas =
    {
        ("Класична Маргарита", 190m), ("Пепероні", 230m), ("Чотири сири", 260m), ("Вегетаріанська", 210m)
    };
    private static readonly (string Name, decimal Price)[] Deliveries =
    {
        ("Самовивіз", 0m), ("Кур'єр (до 60 хв)", 60m), ("Експрес (до 30 хв)", 120m)
    };
    private static readonly (string Name, decimal Price)[] Extras =
    {
        ("Подвійний сир", 35m), ("Печериці", 25m), ("Гострий соус", 15m),
        ("Бортик із сиром", 40m), ("Напій 0,5 л", 30m)
    };

    private readonly ComboBox cmbPizza = new();
    private readonly NumericUpDown numQty = new();
    private readonly List<RadioButton> rbDelivery = new();
    private readonly List<CheckBox> chkExtras = new();
    private readonly ListBox lstWishes = new();
    private readonly TextBox txtWish = new();
    private readonly RichTextBox rtbReceipt = new();
    private readonly MenuStrip menu = new();
    private readonly ToolStripMenuItem miFile = new("Файл");
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel lblAction = new();
    private readonly ToolStripStatusLabel lblSum = new();
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        BuildUi();
        ResetOrder();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    // ---------- інтерфейс ----------
    private void BuildUi()
    {
        Text = "Замовлення піци";
        ClientSize = new Size(780, 520);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9.5f);

        BuildMenu();

        Controls.Add(new Label { Text = "Піца:", Location = new Point(15, 42), AutoSize = true });
        cmbPizza.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPizza.SetBounds(70, 38, 210, 26);
        foreach (var p in Pizzas) cmbPizza.Items.Add($"{p.Name} — {p.Price:0} грн");
        cmbPizza.SelectedIndexChanged += (_, _) => Recount();
        Controls.Add(cmbPizza);

        Controls.Add(new Label { Text = "Кількість:", Location = new Point(300, 42), AutoSize = true });
        numQty.SetBounds(378, 38, 60, 26);
        numQty.Minimum = 1;
        numQty.Maximum = 20;
        numQty.ValueChanged += (_, _) => Recount();
        Controls.Add(numQty);

        var grpDelivery = new GroupBox { Text = "Доставка", Bounds = new Rectangle(15, 78, 265, 120) };
        int y = 26;
        foreach (var d in Deliveries)
        {
            var rb = new RadioButton { Text = d.Price == 0 ? d.Name : $"{d.Name} +{d.Price:0} грн", Location = new Point(14, y), AutoSize = true };
            rb.CheckedChanged += (_, _) => Recount();
            rbDelivery.Add(rb);
            grpDelivery.Controls.Add(rb);
            y += 30;
        }
        Controls.Add(grpDelivery);

        var grpExtra = new GroupBox { Text = "Додатки", Bounds = new Rectangle(295, 78, 255, 190) };
        y = 26;
        foreach (var x in Extras)
        {
            var cb = new CheckBox { Text = $"{x.Name} +{x.Price:0} грн", Location = new Point(14, y), AutoSize = true };
            cb.CheckedChanged += (_, _) => Recount();
            chkExtras.Add(cb);
            grpExtra.Controls.Add(cb);
            y += 30;
        }
        Controls.Add(grpExtra);

        var grpWish = new GroupBox { Text = "Побажання до замовлення", Bounds = new Rectangle(15, 205, 265, 215) };
        txtWish.SetBounds(12, 26, 240, 26);
        var btnAdd = new Button { Text = "Додати", Bounds = new Rectangle(12, 58, 115, 28) };
        var btnDel = new Button { Text = "Видалити", Bounds = new Rectangle(137, 58, 115, 28) };
        lstWishes.SetBounds(12, 94, 240, 108);
        btnAdd.Click += AddWish;
        btnDel.Click += DeleteWish;
        grpWish.Controls.AddRange(new Control[] { txtWish, btnAdd, btnDel, lstWishes });
        Controls.Add(grpWish);

        var btnCalc = new Button { Text = "Сформувати чек", Bounds = new Rectangle(295, 280, 255, 34) };
        var btnReset = new Button { Text = "Скинути", Bounds = new Rectangle(295, 322, 255, 34) };
        btnCalc.Click += (_, _) => BuildReceipt();
        btnReset.Click += (_, _) => ResetOrder();
        Controls.AddRange(new Control[] { btnCalc, btnReset });

        rtbReceipt.SetBounds(565, 38, 200, 380);
        rtbReceipt.ReadOnly = true;
        rtbReceipt.Font = new Font("Consolas", 9f);
        rtbReceipt.BackColor = Color.White;
        Controls.Add(rtbReceipt);

        status.Items.Add(lblAction);
        lblAction.Spring = true;
        lblAction.TextAlign = ContentAlignment.MiddleLeft;
        status.Items.Add(lblSum);
        Controls.Add(status);
    }

    private void BuildMenu()
    {
        var miNew = new ToolStripMenuItem("Нове замовлення") { ShortcutKeys = Keys.Control | Keys.N };
        var miSave = new ToolStripMenuItem("Зберегти чек...") { ShortcutKeys = Keys.Control | Keys.S };
        var miExit = new ToolStripMenuItem("Вихід");
        miNew.Click += (_, _) => ResetOrder();
        miSave.Click += (_, _) => SaveReceipt();
        miExit.Click += (_, _) => Close();
        miFile.DropDownItems.AddRange(new ToolStripItem[] { miNew, miSave, new ToolStripSeparator(), miExit });

        var miEdit = new ToolStripMenuItem("Правка");
        var miClear = new ToolStripMenuItem("Скинути вибір");
        miClear.Click += (_, _) => ResetOrder();
        miEdit.DropDownItems.Add(miClear);

        var miHelp = new ToolStripMenuItem("Довідка");
        var miAbout = new ToolStripMenuItem("Про програму");
        miAbout.Click += (_, _) => MessageBox.Show(this,
            "Замовлення піци\nПрактична робота № 2\nАвтор: Кобзева Юлія, група аІк-43",
            "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
        miHelp.DropDownItems.Add(miAbout);

        menu.Items.AddRange(new ToolStripItem[] { miFile, miEdit, miHelp });
        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    // ---------- логіка ----------
    private decimal CurrentSum()
    {
        if (cmbPizza.SelectedIndex < 0) return 0;
        decimal one = Pizzas[cmbPizza.SelectedIndex].Price;
        for (int i = 0; i < chkExtras.Count; i++)
            if (chkExtras[i].Checked) one += Extras[i].Price;
        decimal delivery = 0;
        for (int i = 0; i < rbDelivery.Count; i++)
            if (rbDelivery[i].Checked) delivery = Deliveries[i].Price;
        return one * numQty.Value + delivery;
    }

    private void Recount()
    {
        lblSum.Text = $"Орієнтовно: {CurrentSum():0.00} грн";
    }

    private void AddWish(object? sender, EventArgs e)
    {
        string w = txtWish.Text.Trim();
        if (w.Length == 0)
        {
            lblAction.Text = "Введіть текст побажання";
            return;
        }
        if (lstWishes.Items.Contains(w))
        {
            lblAction.Text = "Таке побажання вже є у списку";
            return;
        }
        lstWishes.Items.Add(w);
        txtWish.Clear();
        lblAction.Text = $"Додано побажання: {w}";
    }

    private void DeleteWish(object? sender, EventArgs e)
    {
        if (lstWishes.SelectedIndex < 0)
        {
            lblAction.Text = "Спочатку виберіть побажання у списку";
            return;
        }
        lstWishes.Items.RemoveAt(lstWishes.SelectedIndex);
        lblAction.Text = "Побажання видалено";
    }

    private void ResetOrder()
    {
        cmbPizza.SelectedIndex = 0;
        numQty.Value = 1;
        rbDelivery[0].Checked = true;
        foreach (var c in chkExtras) c.Checked = false;
        lstWishes.Items.Clear();
        txtWish.Clear();
        rtbReceipt.Clear();
        lblAction.Text = "Нове замовлення";
        Recount();
    }

    private string ReceiptText()
    {
        var sb = new StringBuilder();
        var p = Pizzas[cmbPizza.SelectedIndex];
        sb.AppendLine("ЧЕК ЗАМОВЛЕННЯ");
        sb.AppendLine(new string('=', 20));
        sb.AppendLine($"{p.Name}");
        sb.AppendLine($"  {p.Price:0} x {numQty.Value} шт.");
        for (int i = 0; i < chkExtras.Count; i++)
            if (chkExtras[i].Checked)
                sb.AppendLine($"+ {Extras[i].Name} ({Extras[i].Price:0})");
        for (int i = 0; i < rbDelivery.Count; i++)
            if (rbDelivery[i].Checked)
                sb.AppendLine($"Доставка: {Deliveries[i].Name}");
        if (lstWishes.Items.Count > 0)
        {
            sb.AppendLine("Побажання:");
            foreach (var w in lstWishes.Items) sb.AppendLine($" - {w}");
        }
        sb.AppendLine(new string('-', 20));
        sb.AppendLine($"РАЗОМ: {CurrentSum():0.00} грн");
        return sb.ToString();
    }

    private void BuildReceipt()
    {
        rtbReceipt.Text = ReceiptText();
        lblAction.Text = "Чек сформовано";
    }

    private void SaveReceipt()
    {
        BuildReceipt();
        using var dlg = new SaveFileDialog
        {
            Title = "Збереження чека",
            Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
            FileName = "check.txt"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(dlg.FileName, rtbReceipt.Text, Encoding.UTF8);
            lblAction.Text = "Чек збережено: " + Path.GetFileName(dlg.FileName);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, ex.Message, "Помилка запису", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------- сценарії для автоматичної зйомки ----------
    private void RunDemo()
    {
        var t = new System.Windows.Forms.Timer { Interval = 800 };
        t.Tick += (_, _) =>
        {
            t.Stop();
            if (demo == "start") return;
            cmbPizza.SelectedIndex = 1;
            numQty.Value = 2;
            rbDelivery[1].Checked = true;
            chkExtras[0].Checked = true;
            chkExtras[4].Checked = true;
            txtWish.Text = "Без цибулі"; AddWish(null, EventArgs.Empty);
            txtWish.Text = "Нарізати на 8 шматків"; AddWish(null, EventArgs.Empty);
            txtWish.Text = "Без цибулі"; AddWish(null, EventArgs.Empty);   // дублікат
            if (demo == "dup") return;
            lstWishes.SelectedIndex = 0;
            if (demo == "filled") return;
            BuildReceipt();
            if (demo == "menu") miFile.ShowDropDown();
            if (demo == "about") MessageBox.Show(this,
                "Замовлення піци\nПрактична робота № 2\nАвтор: Кобзева Юлія, група аІк-43",
                "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (demo == "save") SaveReceipt();
        };
        t.Start();
    }
}
