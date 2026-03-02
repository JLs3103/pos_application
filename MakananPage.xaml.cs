using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace pos_application;

public partial class MakananPage : Page
{
    public MakananPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        var makananList = new List<Makanan>
    {
        new Makanan { Nama = "Nasi Goreng", Gambar = "Images/nasi_goreng.png", Stok = 20, Harga = 25000 },
        new Makanan { Nama = "Mie Goreng", Gambar = "Images/mie_goreng.jpg", Stok = 15, Harga = 20000 },
        new Makanan { Nama = "Ayam Bakar", Gambar = "Images/ayam_bakar.jpg", Stok = 10, Harga = 35000 },
        new Makanan { Nama = "Sate", Gambar = "Images/sate.jpg", Stok = 25, Harga = 30000 }
    };
        MakananList.ItemsSource = makananList;
    }

    private void IncrementMakanan_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var makanan = button?.Tag as Makanan;
        if (makanan == null) return;

        string input = InputDialog.Show("Masukkan jumlah penambahan stok:", "Tambah Stok", "0");
        if (input == null) return;

        if (int.TryParse(input, out int amount) && amount > 0)
        {
            makanan.Stok += amount;
            MakananList.Items.Refresh();
        }
        else
        {
            MessageBox.Show("Masukkan angka positif yang valid.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DecrementMakanan_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var makanan = button?.Tag as Makanan;
        if (makanan == null) return;

        string input = InputDialog.Show("Masukkan jumlah pengurangan stok:", "Kurang Stok", "0");
        if (input == null) return;

        if (int.TryParse(input, out int amount) && amount > 0)
        {
            if (makanan.Stok >= amount)
            {
                makanan.Stok -= amount;
                MakananList.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Stok tidak mencukupi.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        else
        {
            MessageBox.Show("Masukkan angka positif yang valid.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}