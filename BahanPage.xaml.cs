using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace pos_application;

public partial class BahanPage : Page
{
    public BahanPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        var bahanList = new List<Bahan>
        {
            new Bahan { Nama = "Beras", Gambar = "Images/beras.png", Jumlah = 5000, Satuan = "gram" },
            new Bahan { Nama = "Minyak", Gambar = "Images/minyak.png", Jumlah = 2, Satuan = "liter" },
            new Bahan { Nama = "Gula", Gambar = "Images/gula.png", Jumlah = 1000, Satuan = "gram" },
            new Bahan { Nama = "Telur", Gambar = "Images/telur.png", Jumlah = 30, Satuan = "butir" }
        };
        BahanList.ItemsSource = bahanList;
    }

    private void IncrementBahan_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var bahan = button?.Tag as Bahan;
        if (bahan == null) return;

        string input = InputDialog.Show("Masukkan jumlah penambahan:", "Tambah Bahan", "0");
        if (input == null) return; // user batal

        if (double.TryParse(input, out double amount) && amount > 0)
        {
            bahan.Jumlah += amount;
            BahanList.Items.Refresh();
        }
        else
        {
            MessageBox.Show("Masukkan angka positif yang valid.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DecrementBahan_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var bahan = button?.Tag as Bahan;
        if (bahan == null) return;

        string input = InputDialog.Show("Masukkan jumlah pengurangan:", "Kurang Bahan", "0");
        if (input == null) return;

        if (double.TryParse(input, out double amount) && amount > 0)
        {
            if (bahan.Jumlah >= amount)
            {
                bahan.Jumlah -= amount;
                BahanList.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Jumlah tidak mencukupi.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        else
        {
            MessageBox.Show("Masukkan angka positif yang valid.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}