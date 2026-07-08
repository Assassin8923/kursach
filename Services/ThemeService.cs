using System.Linq;
using System.Windows;

namespace DigitalAssetManager.Services
{
    public class ThemeService
    {
        private bool _isDarkTheme;

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (_isDarkTheme == value) return;
                _isDarkTheme = value;
                ApplyTheme();
            }
        }

        private void ApplyTheme()
        {
            var themeName = _isDarkTheme ? "DarkTheme.xaml" : "LightTheme.xaml";
            var oldDict = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null &&
                    (d.Source.OriginalString.Contains("LightTheme") ||
                     d.Source.OriginalString.Contains("DarkTheme")));

            if (oldDict != null)
                Application.Current.Resources.MergedDictionaries.Remove(oldDict);

            var newDict = new ResourceDictionary
            {
                Source = new Uri($"Resources/{themeName}", UriKind.Relative)
            };
            Application.Current.Resources.MergedDictionaries.Add(newDict);
        }
    }
}
