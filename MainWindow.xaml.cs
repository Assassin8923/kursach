using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.Logic;
using DigitalAssetManager.Models;
using DigitalAssetManager.ViewModels;
using DigitalAssetManager.Views;
using NavService = DigitalAssetManager.Services.NavigationService;

namespace DigitalAssetManager
{
    public partial class MainWindow : Window
    {
        private readonly NavService _navigationService;
        private readonly Services.LocalizationService _localizationService;
        private readonly Services.ThemeService _themeService;
        private bool _isUkrainian = true;

        private HomeViewModel HomeVM { get; }
        private AssetListViewModel AssetListVM { get; }
        private SettingsViewModel SettingsVM { get; }

        public MainWindow()
        {
            InitializeComponent();

            HomeVM = new HomeViewModel();
            AssetListVM = new AssetListViewModel();
            SettingsVM = new SettingsViewModel();
            _themeService = new Services.ThemeService();

            _localizationService = new DigitalAssetManager.Services.LocalizationService();
            _localizationService.SetCulture("uk-UA");

            _navigationService = new NavService(MainFrame);
            RegisterPages();

            if (AuthService.CurrentUser != null)
                UserInfoText.Text = $"{AuthService.CurrentUser.Username} ({AuthService.CurrentUser.Role})";

            HomeVM.NavigateToAssetsCommand = new RelayCommand(_ => NavAssets_Click(this, new RoutedEventArgs()));

            AssetListVM.BuyRequested += (_, asset) => NavigateToBuyForm(asset);
            AssetListVM.SellRequested += asset =>
            {
                var dialog = new UI.SellDialog(asset);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    LogService.LogAction(AuthService.CurrentUser?.Username ?? "?",
                        $"Продано {dialog.SoldQuantity} од. активу: {asset.Name}");
                    AssetListVM.ApplyFilters();
                }
            };

            SettingsVM.LanguageChanged += (_, culture) =>
            {
                _isUkrainian = culture == "uk-UA";
                _localizationService.SetCulture(culture);
                LogService.LogAction(AuthService.CurrentUser?.Username ?? "?", $"Змінено мову на {culture}");
            };
            SettingsVM.ThemeChanged += (_, isDark) =>
            {
                _themeService.IsDarkTheme = isDark;
                LogService.LogAction(AuthService.CurrentUser?.Username ?? "?", $"Змінено тему на {(isDark ? "темну" : "світлу")}");
            };

            NavHome_Click(this, new RoutedEventArgs());
            LogService.LogAction(AuthService.CurrentUser?.Username ?? "?", "Відкрито головну панель");
        }

        private void RegisterPages()
        {
            _navigationService.RegisterPage("Home", _ =>
            {
                HomeVM.RefreshStats();
                return new HomePage(HomeVM);
            });
            _navigationService.RegisterPage("Assets", _ =>
            {
                AssetListVM.ApplyFilters();
                return new AssetListPage(AssetListVM);
            });
            _navigationService.RegisterPage("Settings", _ => new SettingsPage(SettingsVM));
            _navigationService.RegisterPage("Recommendations", _ => new Views.RecommendationsPage());
        }

        private void NavigateToBuyForm(BrandAsset asset)
        {
            var detailVM = new AssetDetailViewModel(asset, true);
            detailVM.Saved += (_, _) =>
            {
                if (MainFrame.CanGoBack)
                    MainFrame.GoBack();
                AssetListVM.ApplyFilters();
                LogService.LogAction(AuthService.CurrentUser?.Username ?? "?",
                    $"Куплено актив: {asset.Name}");
            };
            detailVM.Cancelled += (_, _) =>
            {
                if (MainFrame.CanGoBack)
                    MainFrame.GoBack();
            };
            var detailPage = new AssetDetailPage(detailVM);
            MainFrame.Navigate(detailPage);
        }

        private void NavHome_Click(object sender, RoutedEventArgs e)
        {
            HomeVM.RefreshStats();
            _navigationService.NavigateTo("Home");
        }

        private void NavAssets_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo("Assets");
        }

        private void NavSettings_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo("Settings");
        }

        private void NavRecommendations_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo("Recommendations");
        }

        private void LangSwitchBtn_Click(object sender, RoutedEventArgs e)
        {
            _isUkrainian = !_isUkrainian;
            _localizationService.SetCulture(_isUkrainian ? "uk-UA" : "en-US");
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            LogService.LogAction(AuthService.CurrentUser?.Username ?? "?", "Вихід із системи");
            AuthService.Logout();
            var login = new UI.LoginWindow();
            login.Show();
            Close();
        }
    }
}
