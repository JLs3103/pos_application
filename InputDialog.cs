using System.Windows;
using System.Windows.Controls;

namespace pos_application
{
    public static class InputDialog
    {
        public static string Show(string prompt, string title, string defaultValue = "")
        {
            var window = new Window
            {
                Title = title,
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                Owner = Application.Current.MainWindow
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            var label = new TextBlock { Text = prompt, Margin = new Thickness(0, 0, 0, 5) };
            var textBox = new TextBox { Text = defaultValue, Margin = new Thickness(0, 0, 0, 10) };
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            var okButton = new Button { Content = "OK", Width = 60, Margin = new Thickness(5) };
            var cancelButton = new Button { Content = "Batal", Width = 60, Margin = new Thickness(5) };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stack.Children.Add(label);
            stack.Children.Add(textBox);
            stack.Children.Add(buttonPanel);
            window.Content = stack;

            string result = null;
            okButton.Click += (s, e) => { result = textBox.Text; window.DialogResult = true; window.Close(); };
            cancelButton.Click += (s, e) => { window.DialogResult = false; window.Close(); };

            return window.ShowDialog() == true ? result : null;
        }
    }
}