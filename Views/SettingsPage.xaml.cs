using System.IO;
using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.Logic;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; }

        public SettingsPage(SettingsViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;
            LoadLog();
        }

        private void LoadLog()
        {
            try
            {
                if (File.Exists("log.txt"))
                    LogTextBox.Text = File.ReadAllText("log.txt");
                else
                    LogTextBox.Text = "Журнал порожній.";
            }
            catch (Exception ex)
            {
                LogTextBox.Text = $"Помилка читання журналу: {ex.Message}";
            }
        }

        private void RefreshLog_Click(object sender, RoutedEventArgs e)
        {
            LoadLog();
        }

        private void ClearLog_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Очистити журнал?", "Підтвердження",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                LogService.ClearLog();
                LogTextBox.Text = string.Empty;
                LogService.LogAction(AuthService.CurrentUser?.Username ?? "?", "Журнал очищено");
            }
        }
    }
}
