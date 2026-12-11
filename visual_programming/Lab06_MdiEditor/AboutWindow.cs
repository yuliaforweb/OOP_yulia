namespace Lab06_MdiEditor;

// Модальне вікно «Про програму»
public class AboutWindow : Form
{
    public AboutWindow()
    {
        Text = "Про програму";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 190);
        Font = new Font("Segoe UI", 9.5f);
        Controls.Add(new Label { Text = "Редактор документів (MDI)", Font = new Font("Segoe UI", 13f, FontStyle.Bold), Location = new Point(20, 18), AutoSize = true });
        Controls.Add(new Label
        {
            Text = "Практична робота № 6\nБагатовіконний інтерфейс (MDI), меню, панель\nінструментів і рядок стану.\n\nАвтор: Кобзева Юлія, група аІк-43",
            Location = new Point(20, 56), AutoSize = true
        });
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(285, 145), Size = new Size(80, 30) };
        Controls.Add(ok);
        AcceptButton = ok;
    }
}
