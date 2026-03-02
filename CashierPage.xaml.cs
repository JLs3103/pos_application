using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pos_application;

public partial class CashierPage : Page
{
    private ObservableCollection<CartItem> _cartItems;
    private List<CashierMenuItem> _allMenuItems;

    public CashierPage()
    {
        InitializeComponent();
        
        _cartItems = new ObservableCollection<CartItem>();
        CartItemsControl.ItemsSource = _cartItems;
        _cartItems.CollectionChanged += (s, e) => UpdateTotals();

        LoadDummyData();
    }

    private void LoadDummyData()
    {
        _allMenuItems = new List<CashierMenuItem>
        {
            new CashierMenuItem { Nama = "Nasi Goreng Spesial", Harga = 30000, Kategori = "Makanan" },
            new CashierMenuItem { Nama = "Mie Goreng Jawa", Harga = 25000, Kategori = "Makanan" },
            new CashierMenuItem { Nama = "Ayam Bakar Madu", Harga = 35000, Kategori = "Makanan" },
            new CashierMenuItem { Nama = "Sate Ayam Madura", Harga = 30000, Kategori = "Makanan" },
            new CashierMenuItem { Nama = "Burger Sapi", Harga = 40000, Kategori = "Makanan" },
            new CashierMenuItem { Nama = "Kentang Goreng", Harga = 15000, Kategori = "Makanan" },
            
            new CashierMenuItem { Nama = "Es Teh Manis", Harga = 8000, Kategori = "Minuman" },
            new CashierMenuItem { Nama = "Es Jeruk", Harga = 12000, Kategori = "Minuman" },
            new CashierMenuItem { Nama = "Kopi Hitam", Harga = 15000, Kategori = "Minuman" },
            new CashierMenuItem { Nama = "Cappuccino", Harga = 25000, Kategori = "Minuman" },
            new CashierMenuItem { Nama = "Jus Alpukat", Harga = 20000, Kategori = "Minuman" },
            new CashierMenuItem { Nama = "Air Mineral", Harga = 5000, Kategori = "Minuman" }
        };

        MakananItemsControl.ItemsSource = _allMenuItems.Where(m => m.Kategori == "Makanan").ToList();
        MinumanItemsControl.ItemsSource = _allMenuItems.Where(m => m.Kategori == "Minuman").ToList();
    }

    private void MenuItem_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var menuItem = button?.Tag as CashierMenuItem;

        if (menuItem != null)
        {
            var existingItem = _cartItems.FirstOrDefault(c => c.MenuItem.Nama == menuItem.Nama);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                _cartItems.Add(new CartItem { MenuItem = menuItem, Quantity = 1 });
            }
            UpdateTotals();
        }
    }

    private void IncrementQty_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var cartItem = button?.Tag as CartItem;
        if (cartItem != null)
        {
            cartItem.Quantity++;
            UpdateTotals();
        }
    }

    private void DecrementQty_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var cartItem = button?.Tag as CartItem;
        if (cartItem != null)
        {
            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
            }
            else
            {
                _cartItems.Remove(cartItem);
            }
            UpdateTotals();
        }
    }

    private void DeleteCartItem_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var cartItem = button?.Tag as CartItem;
        if (cartItem != null)
        {
            _cartItems.Remove(cartItem);
            UpdateTotals();
        }
    }

    private void UpdateTotals()
    {
        decimal subTotal = _cartItems.Sum(c => c.SubTotalPrice);
        decimal tax = Math.Round(subTotal * 0.01m, 0); // 1% Tax
        decimal total = subTotal + tax;

        // Update TextBlocks
        SubTotalText.Text = subTotal.ToString("C0", new System.Globalization.CultureInfo("id-ID"));
        TaxText.Text = tax.ToString("C0", new System.Globalization.CultureInfo("id-ID"));
        TotalText.Text = total.ToString("C0", new System.Globalization.CultureInfo("id-ID"));
        ConfirmTotalText.Text = $"({total.ToString("C0", new System.Globalization.CultureInfo("id-ID"))})";
    }

    private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            MessageBox.Show("Keranjang kosong. Silakan pilih menu terlebih dahulu.", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        decimal subTotal = _cartItems.Sum(c => c.SubTotalPrice);
        decimal tax = Math.Round(subTotal * 0.01m, 0); // 1% Tax
        decimal total = subTotal + tax;
        string formattedTotal = total.ToString("C0", new System.Globalization.CultureInfo("id-ID"));
        
        MessageBoxResult result = MessageBox.Show($"Apakah Anda yakin ingin menyelesaikan pesanan dengan total {formattedTotal}?", "Konfirmasi Pesanan", MessageBoxButton.YesNo, MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            try
            {
                using (var context = new pos_application.Data.AppDbContext())
                {
                    var order = new pos_application.Models.Order
                    {
                        OrderDate = DateTime.Now,
                        SubTotal = subTotal,
                        Tax = tax,
                        TotalAmount = total
                    };

                    foreach (var cartItem in _cartItems)
                    {
                        order.OrderItems.Add(new pos_application.Models.OrderItem
                        {
                            ItemName = cartItem.MenuItem.Nama,
                            Quantity = cartItem.Quantity,
                            Price = cartItem.MenuItem.Harga,
                            SubTotal = cartItem.SubTotalPrice
                        });
                    }

                    context.Orders.Add(order);
                    context.SaveChanges();
                }

                // Clear cart only after successful database save
                _cartItems.Clear();
                UpdateTotals();
                MessageBox.Show("Pesanan berhasil diproses dan disimpan ke database!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan saat menyimpan pesanan: {ex.Message}{(ex.InnerException != null ? " - " + ex.InnerException.Message : "")}", "Error Database", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
