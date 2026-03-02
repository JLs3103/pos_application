using System.Windows;
using System.Windows.Controls;

namespace pos_application;

public partial class DashboardPage : Page
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    private void Makanan_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new MakananPage());
    }

    private void Bahan_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new BahanPage());
    }
}