using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.Logic;
using DigitalAssetManager.Models;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class HomePage : Page
    {
        public HomeViewModel ViewModel { get; }

        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;

            if (!AuthService.IsAdmin)
                ExportReportBtn.IsEnabled = true;

            LoadRecommendationSummary();
        }

        private void LoadRecommendationSummary()
        {
            try
            {
                var assets = DataStore.Assets.ToList();
                var recs = PurchaseCalculator.CalculateRecommendations(assets, 14);
                var critical = recs.Count(r => r.Urgency == "Critical");
                var high = recs.Count(r => r.Urgency == "High");
                var totalOrder = recs.Sum(r => r.RecommendedOrder);
                var totalCost = recs.Sum(r => r.EstimatedCost);

                if (critical > 0 || high > 0)
                {
                    RecommendationSummary.Text = $"Увага! Виявлено {critical} критичних та {high} " +
                        $"високих потреб у закупівлі. Рекомендується замовити {totalOrder} од. " +
                        $"на суму {totalCost:N2} $. Перейдіть до розділу \"Рекомендації\" для деталей.";
                }
                else
                {
                    RecommendationSummary.Text = $"Запасів достатньо. Рекомендоване поповнення: {totalOrder} од. " +
                        $"на суму {totalCost:N2} $.";
                }
            }
            catch
            {
                RecommendationSummary.Text = "Не вдалося завантажити рекомендації.";
            }
        }

        private void ExportReportBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var assets = DataStore.Assets.ToList();
                var categories = DataStore.Categories.ToList();
                ExportService.ExportToReport(assets, categories, "report.txt");
                MessageBox.Show("Звіт успішно збережено у файл report.txt",
                    "Експорт", MessageBoxButton.OK, MessageBoxImage.Information);
                LogService.LogAction(AuthService.CurrentUser?.Username ?? "?",
                    "Експортовано звіт з головної сторінки");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при експорті: {ex.Message}",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
