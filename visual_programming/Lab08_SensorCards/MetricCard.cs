using System.ComponentModel;

namespace Lab08_SensorCards;

public enum MetricState { Normal, Warning, Critical }

// Власний складений компонент (UserControl): картка показника датчика
public class MetricCard : UserControl
{
    private readonly Label lblTitle = new();
    private readonly Label lblValue = new();
    private readonly Label lblBadge = new();
    private readonly ProgressBar bar = new();
    private readonly Label lblLimits = new();
    private string title = "Датчик";
    private string unit = "";
    private double minLimit = 0, maxLimit = 100, current;

    [Category("Датчик"), Description("Назва показника")]
    public string Title { get => title; set { title = value; lblTitle.Text = value; } }

    [Category("Датчик"), Description("Одиниця виміру")]
    public string Unit { get => unit; set { unit = value; Redraw(); } }

    [Category("Пороги"), Description("Нижня межа норми")]
    public double MinLimit { get => minLimit; set { minLimit = value; Redraw(); } }

    [Category("Пороги"), Description("Верхня межа норми")]
    public double MaxLimit { get => maxLimit; set { maxLimit = value; Redraw(); } }

    [Browsable(false)]
    public double Value => current;

    [Browsable(false)]
    public MetricState State { get; private set; } = MetricState.Normal;

    [Category("Події"), Description("Виникає, коли значення виходить за межі норми")]
    public event EventHandler<double>? AlertRaised;

    public MetricCard()
    {
        Size = new Size(190, 150);
        BorderStyle = BorderStyle.FixedSingle;
        Font = new Font("Segoe UI", 9.5f);
        lblTitle.SetBounds(8, 6, 174, 20); lblTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        lblValue.SetBounds(8, 30, 174, 40); lblValue.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
        lblBadge.SetBounds(8, 74, 110, 22); lblBadge.TextAlign = ContentAlignment.MiddleCenter; lblBadge.ForeColor = Color.White;
        bar.SetBounds(8, 102, 172, 14);
        lblLimits.SetBounds(8, 124, 174, 20); lblLimits.ForeColor = Color.DimGray;
        Controls.AddRange(new Control[] { lblTitle, lblValue, lblBadge, bar, lblLimits });
        lblTitle.Text = title;
        Redraw();
    }

    // оцінка стану: поза межами - критично, ближче 15 % діапазону до верхньої межі - увага
    public void UpdateValue(double v)
    {
        current = v;
        double range = maxLimit - minLimit;
        if (v < minLimit || v > maxLimit) State = MetricState.Critical;
        else if (v > maxLimit - range * 0.15) State = MetricState.Warning;
        else State = MetricState.Normal;
        Redraw();
        if (State == MetricState.Critical) AlertRaised?.Invoke(this, v);
    }

    private void Redraw()
    {
        lblValue.Text = $"{current:0.#} {unit}";
        lblLimits.Text = $"норма: {minLimit:0.#} ... {maxLimit:0.#}";
        double range = maxLimit - minLimit;
        bar.Value = range <= 0 ? 0 : (int)Math.Clamp((current - minLimit) / range * 100, 0, 100);
        var (text, color, back) = State switch
        {
            MetricState.Critical => ("КРИТИЧНО", Color.FromArgb(200, 40, 40), Color.FromArgb(255, 235, 235)),
            MetricState.Warning => ("УВАГА", Color.FromArgb(214, 140, 0), Color.FromArgb(255, 247, 224)),
            _ => ("НОРМА", Color.FromArgb(40, 150, 70), Color.FromArgb(238, 250, 240))
        };
        lblBadge.Text = text; lblBadge.BackColor = color;
        BackColor = back;
        lblValue.ForeColor = color;
    }
}
