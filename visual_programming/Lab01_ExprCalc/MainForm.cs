using System.Globalization;

namespace Lab01_ExprCalc;

public class MainForm : Form
{
    private readonly TextBox txtA = new();
    private readonly TextBox txtB = new();
    private readonly RadioButton rbSum = new();
    private readonly RadioButton rbLog = new();
    private readonly RadioButton rbAtan = new();
    private readonly Button btnRun = new();
    private readonly Button btnReset = new();
    private readonly Label lblOut = new();
    private readonly StatusStrip statusBar = new();
    private readonly ToolStripStatusLabel lblState = new();
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        BuildUi();
        Shown += (_, _) => { if (demo != null) RunDemo(); };
    }

    // ---------- побудова інтерфейсу ----------
    private void BuildUi()
    {
        Text = "Обчислення виразів двох змінних";
        ClientSize = new Size(470, 340);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10f);

        AddLabel("Значення a:", 20, 22);
        AddLabel("Значення b:", 20, 62);
        txtA.SetBounds(130, 18, 150, 27);
        txtB.SetBounds(130, 58, 150, 27);
        Controls.Add(txtA);
        Controls.Add(txtB);

        var grp = new GroupBox { Text = "Оберіть вираз", Bounds = new Rectangle(20, 100, 430, 125) };
        rbSum.Text = "Ф1(a; b) = (a³ − b) / (a + b)";
        rbLog.Text = "Ф2(a; b) = ln(a) + b · cos(b)";
        rbAtan.Text = "Ф3(a; b) = arctg(a / b) + 2^b";
        rbSum.Checked = true;
        int y = 26;
        foreach (var rb in new[] { rbSum, rbLog, rbAtan })
        {
            rb.SetBounds(16, y, 390, 27);
            grp.Controls.Add(rb);
            y += 31;
        }
        Controls.Add(grp);

        btnRun.Text = "Обчислити";
        btnRun.SetBounds(20, 240, 140, 34);
        btnRun.Click += BtnRun_Click;
        btnReset.Text = "Очистити";
        btnReset.SetBounds(175, 240, 140, 34);
        btnReset.Click += BtnReset_Click;
        Controls.Add(btnRun);
        Controls.Add(btnReset);

        lblOut.SetBounds(20, 285, 430, 28);
        lblOut.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        lblOut.Text = "Результат: —";
        Controls.Add(lblOut);

        lblState.Text = "Готово до введення";
        statusBar.Items.Add(lblState);
        Controls.Add(statusBar);
        AcceptButton = btnRun;
    }

    private void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
    }

    // ---------- розрахунок ----------
    private static bool TryReadNumber(string raw, out double value) =>
        double.TryParse(raw.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private void BtnRun_Click(object? sender, EventArgs e)
    {
        if (!TryReadNumber(txtA.Text, out double a))
        {
            Warn("Значення a має бути числом.", txtA);
            return;
        }
        if (!TryReadNumber(txtB.Text, out double b))
        {
            Warn("Значення b має бути числом.", txtB);
            return;
        }

        string name;
        double res;
        if (rbSum.Checked)
        {
            name = "Ф1";
            if (Math.Abs(a + b) < 1e-12) { Warn("Ф1 не визначена при a + b = 0.", txtB); return; }
            res = (Math.Pow(a, 3) - b) / (a + b);
        }
        else if (rbLog.Checked)
        {
            name = "Ф2";
            if (a <= 0) { Warn("Ф2 визначена лише при a > 0 (логарифм).", txtA); return; }
            res = Math.Log(a) + b * Math.Cos(b);
        }
        else
        {
            name = "Ф3";
            if (b == 0) { Warn("Ф3 не визначена при b = 0 (ділення a / b).", txtB); return; }
            res = Math.Atan(a / b) + Math.Pow(2, b);
        }

        lblOut.Text = $"Результат: {name} = {res.ToString("F6", CultureInfo.InvariantCulture)}";
        lblState.Text = "Обчислення виконано";
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        txtA.Clear();
        txtB.Clear();
        rbSum.Checked = true;
        lblOut.Text = "Результат: —";
        lblState.Text = "Поля очищено";
        txtA.Focus();
    }

    private void Warn(string text, Control field)
    {
        lblState.Text = "Помилка введення";
        MessageBox.Show(this, text, "Некоректні дані", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        field.Focus();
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
                case "input": txtA.Text = "5.6"; txtB.Text = "2.4"; break;
                case "result": txtA.Text = "5.6"; txtB.Text = "2.4"; btnRun.PerformClick(); break;
                case "log": txtA.Text = "5.6"; txtB.Text = "2.4"; rbLog.Checked = true; btnRun.PerformClick(); break;
                case "error": txtA.Text = "abc"; txtB.Text = "2.4"; btnRun.PerformClick(); break;
            }
        };
        t.Start();
    }
}
