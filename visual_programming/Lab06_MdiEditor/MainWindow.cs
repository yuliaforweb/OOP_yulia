namespace Lab06_MdiEditor;

// Головне вікно-контейнер MDI: меню, панель інструментів, рядок стану, керування дочірніми вікнами
public class MainWindow : Form
{
    private readonly MenuStrip menu = new();
    private readonly ToolStrip tools = new();
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel lblInfo = new() { Text = "Готово", Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ToolStripStatusLabel lblPos = new() { Text = "Рядок 1, стовпець 1", BorderSides = ToolStripStatusLabelBorderSides.Left };
    private readonly ToolStripStatusLabel lblChars = new() { Text = "Символів: 0", BorderSides = ToolStripStatusLabelBorderSides.Left };
    private readonly ToolStripStatusLabel lblWins = new() { Text = "Вікон: 0", BorderSides = ToolStripStatusLabelBorderSides.Left };
    private readonly ToolStripStatusLabel lblClock = new() { BorderSides = ToolStripStatusLabelBorderSides.Left };
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };
    private ToolStripMenuItem miWindow = null!;
    private ToolStripMenuItem miFile = null!;
    private ToolStripMenuItem miEdit = null!;
    private readonly List<ToolStripItem> docOnly = new();
    private int counter = 0;
    private readonly string? demo;

    public MainWindow(string? demo)
    {
        this.demo = demo;
        Text = "Редактор документів — MDI";
        ClientSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        IsMdiContainer = true;
        BuildMenu();
        BuildTools();
        BuildStatus();
        MainMenuStrip = menu;
        Controls.Add(menu);
        MdiChildActivate += (_, _) => RefreshState();
        clock.Tick += (_, _) => lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
        clock.Start();
        lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
        FormClosing += OnMainClosing;
        RefreshState();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    private ToolStripMenuItem Item(string text, Keys keys, EventHandler click, bool needsDoc = false)
    {
        var it = new ToolStripMenuItem(text) { ShortcutKeys = keys };
        it.Click += click;
        if (needsDoc) docOnly.Add(it);
        return it;
    }

    // ---------- меню ----------
    private void BuildMenu()
    {
        miFile = new ToolStripMenuItem("&Файл");
        miFile.DropDownItems.AddRange(new ToolStripItem[]
        {
            Item("Створити", Keys.Control | Keys.N, (_, _) => NewDoc()),
            Item("Відкрити...", Keys.Control | Keys.O, (_, _) => OpenDoc()),
            Item("Зберегти", Keys.Control | Keys.S, (_, _) => Active()?.Save(false), true),
            Item("Зберегти як...", Keys.None, (_, _) => Active()?.Save(true), true),
            Item("Закрити документ", Keys.Control | Keys.W, (_, _) => Active()?.Close(), true),
            Item("Закрити всі", Keys.None, (_, _) => CloseAll(), true),
            new ToolStripSeparator(),
            Item("Вихід", Keys.Alt | Keys.F4, (_, _) => Close())
        });

        miEdit = new ToolStripMenuItem("&Правка");
        miEdit.DropDownItems.AddRange(new ToolStripItem[]
        {
            Item("Скасувати", Keys.Control | Keys.Z, (_, _) => Active()?.Editor.Undo(), true),
            new ToolStripSeparator(),
            Item("Вирізати", Keys.Control | Keys.X, (_, _) => Active()?.Editor.Cut(), true),
            Item("Копіювати", Keys.Control | Keys.C, (_, _) => Active()?.Editor.Copy(), true),
            Item("Вставити", Keys.Control | Keys.V, (_, _) => Active()?.Editor.Paste(), true),
            new ToolStripSeparator(),
            Item("Виділити все", Keys.Control | Keys.A, (_, _) => Active()?.Editor.SelectAll(), true)
        });

        var miView = new ToolStripMenuItem("&Вигляд");
        var miFont = Item("Шрифт...", Keys.None, (_, _) => ChooseFont(), true);
        var miColor = Item("Колір тексту...", Keys.None, (_, _) => ChooseColor(false), true);
        var miBack = Item("Колір тла...", Keys.None, (_, _) => ChooseColor(true), true);
        var miTools = new ToolStripMenuItem("Панель інструментів") { CheckOnClick = true, Checked = true };
        miTools.CheckedChanged += (_, _) => tools.Visible = miTools.Checked;
        var miStatus = new ToolStripMenuItem("Рядок стану") { CheckOnClick = true, Checked = true };
        miStatus.CheckedChanged += (_, _) => status.Visible = miStatus.Checked;
        miView.DropDownItems.AddRange(new ToolStripItem[] { miFont, miColor, miBack, new ToolStripSeparator(), miTools, miStatus });

        miWindow = new ToolStripMenuItem("Ві&кно");
        miWindow.DropDownItems.AddRange(new ToolStripItem[]
        {
            Item("Каскадом", Keys.None, (_, _) => Arrange(MdiLayout.Cascade)),
            Item("Зверху вниз", Keys.None, (_, _) => Arrange(MdiLayout.TileHorizontal)),
            Item("Зліва направо", Keys.None, (_, _) => Arrange(MdiLayout.TileVertical)),
            Item("Впорядкувати значки", Keys.None, (_, _) => Arrange(MdiLayout.ArrangeIcons)),
            new ToolStripSeparator()
        });
        menu.MdiWindowListItem = miWindow;

        var miHelp = new ToolStripMenuItem("&Довідка");
        miHelp.DropDownItems.Add(Item("Про програму", Keys.F1, (_, _) => { using var a = new AboutWindow(); a.ShowDialog(this); }));

        menu.Items.AddRange(new ToolStripItem[] { miFile, miEdit, miView, miWindow, miHelp });
    }

    private void BuildTools()
    {
        ToolStripButton Btn(string text, string tip, EventHandler click, bool needsDoc = false)
        {
            var b = new ToolStripButton(text) { ToolTipText = tip, DisplayStyle = ToolStripItemDisplayStyle.Text };
            b.Click += click;
            if (needsDoc) docOnly.Add(b);
            return b;
        }
        tools.Items.AddRange(new ToolStripItem[]
        {
            Btn("Створити", "Новий документ (Ctrl+N)", (_, _) => NewDoc()),
            Btn("Відкрити", "Відкрити файл (Ctrl+O)", (_, _) => OpenDoc()),
            Btn("Зберегти", "Зберегти документ (Ctrl+S)", (_, _) => Active()?.Save(false), true),
            new ToolStripSeparator(),
            Btn("Вирізати", "Вирізати (Ctrl+X)", (_, _) => Active()?.Editor.Cut(), true),
            Btn("Копіювати", "Копіювати (Ctrl+C)", (_, _) => Active()?.Editor.Copy(), true),
            Btn("Вставити", "Вставити (Ctrl+V)", (_, _) => Active()?.Editor.Paste(), true),
            new ToolStripSeparator(),
            Btn("Каскадом", "Розташувати вікна каскадом", (_, _) => Arrange(MdiLayout.Cascade)),
            Btn("Поряд", "Розташувати вікна поряд", (_, _) => Arrange(MdiLayout.TileVertical))
        });
        Controls.Add(tools);
    }

    private void BuildStatus()
    {
        status.Items.AddRange(new ToolStripItem[] { lblInfo, lblPos, lblChars, lblWins, lblClock });
        Controls.Add(status);
    }

    // Стандартний LayoutMdi, а якщо система його не виконала (під Wine розташування не змінюється) — власний розрахунок
    private void Arrange(MdiLayout mode)
    {
        var kids = MdiChildren.Where(k => k.WindowState != FormWindowState.Minimized).ToArray();
        var before = kids.Select(k => k.Bounds).ToArray();
        LayoutMdi(mode);
        if (kids.Length == 0 || mode == MdiLayout.ArrangeIcons) return;
        if (!kids.Select(k => k.Bounds).SequenceEqual(before)) return;
        var area = Controls.OfType<MdiClient>().First().ClientRectangle;
        int n = kids.Length;
        for (int i = 0; i < n; i++)
        {
            switch (mode)
            {
                case MdiLayout.Cascade:
                    kids[i].Bounds = new Rectangle(i * 30, i * 30, Math.Min(460, area.Width - i * 30), Math.Min(300, area.Height - i * 30));
                    break;
                case MdiLayout.TileVertical:
                    kids[i].Bounds = new Rectangle(i * area.Width / n, 0, area.Width / n, area.Height);
                    break;
                case MdiLayout.TileHorizontal:
                    kids[i].Bounds = new Rectangle(0, i * area.Height / n, area.Width, area.Height / n);
                    break;
            }
        }
    }

    // ---------- дії над документами ----------
    private DocWindow? Active() => ActiveMdiChild as DocWindow;

    public DocWindow NewDoc(string? title = null, string? text = null)
    {
        counter++;
        var d = new DocWindow(title ?? $"Документ {counter}") { MdiParent = this };
        d.StateChanged += (_, _) => RefreshState();
        d.FormClosed += (_, _) => RefreshState();
        if (text != null) { d.Editor.Text = text; d.SetModified(false); }
        d.Show();
        lblInfo.Text = $"Створено: {d.Text}";
        return d;
    }

    private void OpenDoc()
    {
        using var dlg = new OpenFileDialog { Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*", Title = "Відкрити документ" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var d = NewDoc(Path.GetFileName(dlg.FileName), File.ReadAllText(dlg.FileName));
            d.FilePath = dlg.FileName;
            lblInfo.Text = $"Відкрито: {dlg.FileName}";
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, ex.Message, "Помилка відкриття", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CloseAll()
    {
        foreach (var f in MdiChildren.ToArray()) f.Close();
    }

    private void ChooseFont()
    {
        var d = Active(); if (d == null) return;
        using var dlg = new FontDialog { Font = d.Editor.Font };
        if (dlg.ShowDialog(this) == DialogResult.OK) d.Editor.Font = dlg.Font;
    }

    private void ChooseColor(bool back)
    {
        var d = Active(); if (d == null) return;
        using var dlg = new ColorDialog { Color = back ? d.Editor.BackColor : d.Editor.ForeColor };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        if (back) d.Editor.BackColor = dlg.Color; else d.Editor.ForeColor = dlg.Color;
    }

    // синхронізація доступності пунктів меню та рядка стану з активним документом
    private void RefreshState()
    {
        var d = Active();
        foreach (var it in docOnly) it.Enabled = d != null;
        lblWins.Text = $"Вікон: {MdiChildren.Length}";
        if (d == null)
        {
            Text = "Редактор документів — MDI";
            lblPos.Text = "Рядок -, стовпець -";
            lblChars.Text = "Символів: 0";
            return;
        }
        Text = $"Редактор документів — {d.Text}";
        var (l, c) = d.Caret();
        lblPos.Text = $"Рядок {l}, стовпець {c}";
        lblChars.Text = $"Символів: {d.Editor.TextLength}";
    }

    private void OnMainClosing(object? sender, FormClosingEventArgs e)
    {
        int unsaved = MdiChildren.OfType<DocWindow>().Count(x => x.IsModified);
        if (unsaved == 0) return;
        // дочірні вікна запитають збереження самі; тут лише підсумок
        lblInfo.Text = $"Незбережених документів: {unsaved}";
    }

    // ---------- сценарії для зйомки ----------
    private async void RunDemo()
    {
        await Task.Delay(700);
        if (demo == "empty") return;
        var a = NewDoc("Конспект.txt", "Лекція 6. MDI-інтерфейс.\r\n\r\nIsMdiContainer = true робить форму\r\nконтейнером для дочірніх вікон.");
        var b = NewDoc("Список справ.txt", "1. Закінчити практичну\r\n2. Здати звіт\r\n3. Підготуватися до заліку");
        var c = NewDoc("Нотатки.txt", "Нові нотатки до практичної роботи № 6.");
        c.Editor.AppendText("\r\nДругий рядок тексту.");
        c.Editor.SelectionStart = c.Editor.TextLength;
        a.Location = new Point(10, 10); b.Location = new Point(60, 60); c.Location = new Point(110, 110);
        c.Activate();
        await Task.Delay(300);
        RefreshState();
        if (demo == "cascade") { Arrange(MdiLayout.Cascade); }
        else if (demo == "tile") { Arrange(MdiLayout.TileVertical); lblInfo.Text = "Вікна розташовано поруч (TileVertical)"; b.Editor.BackColor = Color.FromArgb(255, 250, 220); }
        else if (demo == "tileh") { Arrange(MdiLayout.TileHorizontal); lblInfo.Text = "Вікна розташовано зверху вниз (TileHorizontal)"; }
        else if (demo == "menu") { Arrange(MdiLayout.Cascade); miFile.ShowDropDown(); }
        else if (demo == "windowmenu") { Arrange(MdiLayout.Cascade); miWindow.ShowDropDown(); }
        else if (demo == "context") { Arrange(MdiLayout.Cascade); await Task.Delay(300); c.Editor.SelectAll(); c.Editor.ContextMenuStrip!.Show(c.Editor, new Point(60, 40)); }
        else if (demo == "about") { Arrange(MdiLayout.Cascade); using var ab = new AboutWindow(); ab.ShowDialog(this); }
        else if (demo == "unsaved") { Arrange(MdiLayout.Cascade); c.Close(); }
        else if (demo == "tooltip") { Arrange(MdiLayout.Cascade); }
    }
}
