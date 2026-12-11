namespace Lab08_SensorCards;

// Успадкований елемент: TextBox, що приймає лише цифри, кому/крапку та мінус
public class NumberBox : TextBox
{
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',' && e.KeyChar != '-')
            e.Handled = true;
        base.OnKeyPress(e);
    }

    public bool TryGetValue(out double v) =>
        double.TryParse(Text.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v);
}
