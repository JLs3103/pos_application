using System.Windows;

namespace pos_application;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // Tampilkan dashboard saat pertama kali dibuka
        MainFrame.Navigate(new DashboardPage());
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new DashboardPage());
    }

    private void Makanan_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new MakananPage());
    }

    private void Bahan_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new BahanPage());
    }

    private void Cashier_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new CashierPage());
    }
}