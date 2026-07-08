using System.Windows;
using DigitalAssetManager.UI;

namespace DigitalAssetManager
{
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += (_, e) =>
            {
                MessageBox.Show(
                    $"Unhandled exception:\n{e.Exception.GetType().Name}\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                e.Handled = true;
            };
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var themeDict = new ResourceDictionary
            {
                Source = new Uri("Resources/LightTheme.xaml", UriKind.Relative)
            };
            Resources.MergedDictionaries.Add(themeDict);

            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
