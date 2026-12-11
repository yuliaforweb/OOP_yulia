using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab04_ProductGrid;

// Модель запису каталогу; INotifyPropertyChanged оновлює таблицю без ручного Refresh
public class BookItem : INotifyPropertyChanged
{
    private string title = "";
    private string genre = "Програмування";
    private decimal price;
    private int copies;

    public int Id { get; set; }

    public string Title { get => title; set => Set(ref title, value); }
    public string Genre { get => genre; set => Set(ref genre, value); }

    public decimal Price
    {
        get => price;
        set { if (Set(ref price, value)) OnChanged(nameof(Total)); }
    }

    public int Copies
    {
        get => copies;
        set
        {
            if (Set(ref copies, value))
            {
                OnChanged(nameof(Total));
                OnChanged(nameof(InStock));
            }
        }
    }

    public bool InStock => copies > 0;
    public decimal Total => price * copies;

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnChanged(name);
        return true;
    }

    private void OnChanged(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
