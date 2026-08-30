using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Noctalia.Preview
{
    public partial class MainWindow : Noctalia.UI.Controls.NoctaliaWindow
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
    }
}
