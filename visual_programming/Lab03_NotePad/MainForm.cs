using System.Text;

namespace Lab03_NotePad;

public class MainForm : Form
{
    private readonly TextBox txt = new();
    private readonly MenuStrip menu = new();
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel lblPath = new();
    private readonly ToolStripStatusLabel lblStat = new();
    private readonly ToolStripStatusLabel lblPos = new();
    private readonly ToolStripStatusLabel lblEnc = new() { Text = "UTF-8" };
    private readonly ToolStripMenuItem miFormat = new("Формат");
    private readonly ToolStripMenuItem miFile = new("Файл");
    private readonly ToolStripMenuItem miWrap = new("Переносити рядки") { Checked = true, CheckOnClick = true };

    private string? currentFile;
    private bool modified;
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        BuildUi();
        UpdateStatus();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    // ---------- інтерфейс ----------
    private void BuildUi()
    {
        Text = "Нотатник — без назви";
        ClientSize = new Size(800, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        txt.Multiline = true;
        txt.ScrollBars = ScrollBars.Both;
        txt.AcceptsTab = true;
        txt.WordWrap = true;
        txt.Dock = DockStyle.Fill;
        txt.Font = new Font("Consolas", 11f);
        txt.TextChanged += (_, _) => { modified = true; UpdateStatus(); };
        txt.KeyUp += (_, _) => UpdateStatus();
        txt.MouseUp += (_, _) => UpdateStatus();

        var miNew = Item("Створити", Keys.Control | Keys.N, (_, _) => NewFile());
        var miOpen = Item("Відкрити...", Keys.Control | Keys.O, (_, _) => OpenFile());
        var miSave = Item("Зберегти", Keys.Control | Keys.S, (_, _) => SaveFile(false));
        var miSaveAs = Item("Зберегти як...", Keys.None, (_, _) => SaveFile(true));
        var miFolder = Item("Переглянути папку...", Keys.None, (_, _) => BrowseFolder());
        var miExit = Item("Вихід", Keys.None, (_, _) => Close());
        miFile.DropDownItems.AddRange(new ToolStripItem[] { miNew, miOpen, miSave, miSaveAs, new ToolStripSeparator(), miFolder, new ToolStripSeparator(), miExit });

        var miEdit = new ToolStripMenuItem("Правка");
        miEdit.DropDownItems.AddRange(new ToolStripItem[]
        {
            Item("Виділити все", Keys.Control | Keys.A, (_, _) => txt.SelectAll()),
            Item("Очистити поле", Keys.None, (_, _) => txt.Clear()),
            miWrap
        });
        miWrap.CheckedChanged += (_, _) => txt.WordWrap = miWrap.Checked;

        miFormat.DropDownItems.AddRange(new ToolStripItem[]
        {
            Item("Шрифт...", Keys.None, (_, _) => PickFont()),
            Item("Колір тексту...", Keys.None, (_, _) => PickColor(true)),
            Item("Колір тла...", Keys.None, (_, _) => PickColor(false))
        });

        var miHelp = new ToolStripMenuItem("Довідка");
        miHelp.DropDownItems.Add(Item("Про програму", Keys.None, (_, _) =>
            MessageBox.Show(this, "Нотатник\nПрактична робота № 3\nАвтор: Кобзева Юлія, група аІк-43",
                "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information)));

        menu.Items.AddRange(new ToolStripItem[] { miFile, miEdit, miFormat, miHelp });
        MainMenuStrip = menu;

        lblPath.Spring = true;
        lblPath.TextAlign = ContentAlignment.MiddleLeft;
        status.Items.AddRange(new ToolStripItem[] { lblPath, lblStat, lblPos, lblEnc });

        Controls.Add(txt);
        Controls.Add(status);
        Controls.Add(menu);
        FormClosing += (_, e) => { if (!AskSave()) e.Cancel = true; };
    }

    private static ToolStripMenuItem Item(string text, Keys keys, EventHandler h)
    {
        var it = new ToolStripMenuItem(text);
        if (keys != Keys.None) it.ShortcutKeys = keys;
        it.Click += h;
        return it;
    }

    private void UpdateStatus()
    {
        int line = txt.GetLineFromCharIndex(txt.SelectionStart) + 1;
        int col = txt.SelectionStart - txt.GetFirstCharIndexOfCurrentLine() + 1;
        lblPath.Text = currentFile ?? "(файл ще не збережено)";
        lblStat.Text = $"Символів: {txt.TextLength}   Рядків: {txt.Lines.Length}";
        lblPos.Text = $"Рядок {line}, стовпець {col}";
        Text = "Нотатник — " + (currentFile == null ? "без назви" : Path.GetFileName(currentFile)) + (modified ? " *" : "");
    }

    // ---------- файли ----------
    // Повертає false, якщо користувач натиснув «Скасувати»
    private bool AskSave()
    {
        if (!modified) return true;
        var r = MessageBox.Show(this, "Текст змінено. Зберегти зміни перед продовженням?", "Незбережені зміни",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (r == DialogResult.Cancel) return false;
        if (r == DialogResult.Yes) return SaveFile(false);
        return true;
    }

    private void NewFile()
    {
        if (!AskSave()) return;
        txt.Clear();
        currentFile = null;
        modified = false;
        UpdateStatus();
    }

    private void OpenFile(string? forcedPath = null)
    {
        if (!AskSave()) return;
        string? path = forcedPath;
        if (path == null)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Відкрити файл",
                Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
                InitialDirectory = DemoFolder()
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            path = dlg.FileName;
        }

        StreamReader? reader = null;
        try
        {
            reader = new StreamReader(path, Encoding.UTF8);
            txt.Text = reader.ReadToEnd();
            currentFile = path;
            modified = false;
        }
        catch (FileNotFoundException)
        {
            MessageBox.Show(this, "Файл не знайдено.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Немає доступу до файлу.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, "Помилка читання: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            reader?.Dispose();
        }
        UpdateStatus();
    }

    private bool SaveFile(bool saveAs)
    {
        string? path = currentFile;
        if (path == null || saveAs)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Зберегти файл",
                Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
                DefaultExt = "txt",
                InitialDirectory = DemoFolder()
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return false;
            path = dlg.FileName;
        }

        StreamWriter? writer = null;
        try
        {
            writer = new StreamWriter(path, false, new UTF8Encoding(false));
            writer.Write(txt.Text);
            writer.Flush();
            currentFile = path;
            modified = false;
            UpdateStatus();
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Немає прав на запис у цей файл.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, "Помилка запису: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            writer?.Close();
        }
        return false;
    }

    private void BrowseFolder()
    {
        using var dlg = new FolderBrowserDialog { Description = "Оберіть папку для перегляду" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var files = Directory.GetFiles(dlg.SelectedPath, "*.txt");
        MessageBox.Show(this, $"У папці «{Path.GetFileName(dlg.SelectedPath)}» знайдено файлів .txt: {files.Length}",
            "Огляд папки", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------- формат ----------
    private void PickFont()
    {
        using var dlg = new FontDialog { Font = txt.Font, ShowColor = false };
        if (dlg.ShowDialog(this) == DialogResult.OK) txt.Font = dlg.Font;
    }

    private void PickColor(bool foreground)
    {
        using var dlg = new ColorDialog { Color = foreground ? txt.ForeColor : txt.BackColor, FullOpen = false };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        if (foreground) txt.ForeColor = dlg.Color; else txt.BackColor = dlg.Color;
    }

    // ---------- сценарії для автоматичної зйомки ----------
    private static string DemoFolder()
    {
        string d = Path.Combine(AppContext.BaseDirectory, "demo_files");
        Directory.CreateDirectory(d);
        return d;
    }

    private void RunDemo()
    {
        string sample = Path.Combine(DemoFolder(), "plan_sesii.txt");
        File.WriteAllText(sample, "План підготовки до сесії\r\n1. Повторити теми з C#\r\n2. Зробити практичні роботи\r\n3. Здати звіти\r\n\r\nЗавжди зберігай роботу перед виходом.", new UTF8Encoding(false));
        File.WriteAllText(Path.Combine(DemoFolder(), "список_покупок.txt"), "хліб\r\nмолоко", new UTF8Encoding(false));

        var t = new System.Windows.Forms.Timer { Interval = 800 };
        t.Tick += (_, _) =>
        {
            t.Stop();
            switch (demo)
            {
                case "open": OpenFile(); break;
                case "loaded": OpenFile(sample); txt.SelectionStart = 30; UpdateStatus(); break;
                case "font": OpenFile(sample); PickFont(); break;
                case "color": OpenFile(sample); PickColor(true); break;
                case "menu": OpenFile(sample); miFile.ShowDropDown(); break;
                case "unsaved":
                    OpenFile(sample);
                    txt.AppendText("\r\n4. Відпочити.");
                    NewFile();
                    break;
                case "saveas": OpenFile(sample); SaveFile(true); break;
                case "folder": BrowseFolder(); break;
            }
        };
        t.Start();
    }
}
