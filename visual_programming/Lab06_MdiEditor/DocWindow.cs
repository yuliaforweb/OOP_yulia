namespace Lab06_MdiEditor;

// Дочірнє MDI-вікно: один документ із текстовим полем та контекстним меню
public class DocWindow : Form
{
    public readonly TextBox Editor = new();
    public string? FilePath { get; set; }
    public bool IsModified { get; private set; }
    private string baseTitle;
    public event EventHandler? StateChanged;

    public DocWindow(string title)
    {
        baseTitle = title;
        Text = title;
        Size = new Size(460, 300);
        Editor.Multiline = true;
        Editor.ScrollBars = ScrollBars.Vertical;
        Editor.Dock = DockStyle.Fill;
        Editor.Font = new Font("Consolas", 11f);
        Editor.AcceptsTab = true;
        Editor.HideSelection = false;
        Controls.Add(Editor);

        var ctx = new ContextMenuStrip();
        ctx.Items.Add("Вирізати", null, (_, _) => Editor.Cut());
        ctx.Items.Add("Копіювати", null, (_, _) => Editor.Copy());
        ctx.Items.Add("Вставити", null, (_, _) => Editor.Paste());
        ctx.Items.Add(new ToolStripSeparator());
        ctx.Items.Add("Виділити все", null, (_, _) => Editor.SelectAll());
        ctx.Items.Add("Верхній регістр", null, (_, _) => Editor.SelectedText = Editor.SelectedText.ToUpper());
        Editor.ContextMenuStrip = ctx;

        Editor.TextChanged += (_, _) => { SetModified(true); StateChanged?.Invoke(this, EventArgs.Empty); };
        Editor.KeyUp += (_, _) => StateChanged?.Invoke(this, EventArgs.Empty);
        Editor.MouseUp += (_, _) => StateChanged?.Invoke(this, EventArgs.Empty);
        Activated += (_, _) => StateChanged?.Invoke(this, EventArgs.Empty);
        FormClosing += OnDocClosing;
        Shown += (_, _) => BeginInvoke(new Action(() => Editor.Select(Editor.TextLength, 0)));
    }

    public void SetModified(bool value)
    {
        IsModified = value;
        Text = value ? baseTitle + " *" : baseTitle;
    }

    public (int Line, int Col) Caret()
    {
        int idx = Editor.SelectionStart;
        int line = Editor.GetLineFromCharIndex(idx);
        int col = idx - Editor.GetFirstCharIndexFromLine(line);
        return (line + 1, col + 1);
    }

    public bool Save(bool saveAs)
    {
        string? path = FilePath;
        if (saveAs || path == null)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
                FileName = Path.GetFileName(baseTitle)
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return false;
            path = dlg.FileName;
        }
        try
        {
            File.WriteAllText(path, Editor.Text, new System.Text.UTF8Encoding(false));
            FilePath = path;
            baseTitle = Path.GetFileName(path);
            IsModified = false;
            Text = baseTitle;
            StateChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void OnDocClosing(object? sender, FormClosingEventArgs e)
    {
        if (!IsModified || SuppressPrompt) return;
        var r = MessageBox.Show(this, $"Зберегти зміни у документі «{Text.TrimEnd('*', ' ')}»?",
            "Незбережені зміни", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (r == DialogResult.Cancel) e.Cancel = true;
        else if (r == DialogResult.Yes && !Save(false)) e.Cancel = true;
    }

    public static bool SuppressPrompt = false;
}
