using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace pos_application;

public class CashierMenuItem
{
    public string Nama { get; set; } = string.Empty;
    public decimal Harga { get; set; }
    public string Kategori { get; set; } = string.Empty; // "Makanan" or "Minuman"
    public string Gambar { get; set; } = string.Empty;
}

public class CartItem : INotifyPropertyChanged
{
    private int _quantity;
    private CashierMenuItem _menuItem;

    public CashierMenuItem MenuItem
    {
        get => _menuItem;
        set
        {
            _menuItem = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SubTotalPrice));
        }
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity != value)
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SubTotalPrice));
            }
        }
    }

    public decimal SubTotalPrice => MenuItem?.Harga * Quantity ?? 0;

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
