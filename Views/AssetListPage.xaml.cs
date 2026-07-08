using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.Logic;
using DigitalAssetManager.Models;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class AssetListPage : Page
    {
        public AssetListViewModel ViewModel { get; }

        public AssetListPage(AssetListViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;

            var exportBtn = new Button
            {
                Content = "Експорт",
                Style = (Style)FindResource("SecondaryButtonStyle"),
                Width = 100,
                FontSize = 12,
                Padding = new Thickness(8, 6, 8, 6),
                Margin = new Thickness(8, 0, 0, 0)
            };
            exportBtn.Click += ExportBtn_Click;

            var parentPanel = BuyBtn.Parent as WrapPanel;
            if (parentPanel != null)
            {
                var idx = parentPanel.Children.IndexOf(SellBtn);
                parentPanel.Children.Insert(idx + 1, exportBtn);
            }
        }

        private void ExportBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var assets = DataStore.Assets.ToList();
                var categories = DataStore.Categories.ToList();
                ExportService.ExportToReport(assets, categories, "report.txt");
                MessageBox.Show("Звіт успішно збережено у файл report.txt",
                    "Експорт", MessageBoxButton.OK, MessageBoxImage.Information);
                LogService.LogAction(AuthService.CurrentUser?.Username ?? "?",
                    "Експортовано звіт зі сторінки активів");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при експорті: {ex.Message}",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
