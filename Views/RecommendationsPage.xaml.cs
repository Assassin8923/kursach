using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.Logic;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.Views
{
    public partial class RecommendationsPage : Page
    {
        public RecommendationsPage()
        {
            InitializeComponent();
            LoadRecommendations();
        }

        private void LoadRecommendations()
        {
            var assets = DataStore.Assets.ToList();
            var recs = PurchaseCalculator.CalculateRecommendations(assets, 14);

            RecommendationsList.ItemsSource = recs;

            var critical = recs.Count(r => r.Urgency == "Critical");
            var high = recs.Count(r => r.Urgency == "High");
            var totalOrder = recs.Sum(r => r.RecommendedOrder);
            var totalCost = recs.Sum(r => r.EstimatedCost);

            SummaryText.Text = $"Критичних: {critical} | Високих: {high} | " +
                $"Всього замовити: {totalOrder} од. | Орієнтовна вартість: {totalCost:N2} $";

            LogService.LogAction(AuthService.CurrentUser?.Username ?? "?",
                $"Переглянуто рекомендації щодо закупівлі: {recs.Count} активів, потрібно {totalOrder} од.");
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadRecommendations();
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при експорті: {ex.Message}",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
