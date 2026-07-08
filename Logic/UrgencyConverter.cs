using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DigitalAssetManager.Logic
{
    public class UrgencyBgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var urgency = value as string;
            return urgency switch
            {
                "Critical" => new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00)),
                "High" => new SolidColorBrush(Color.FromRgb(0xFF, 0x66, 0x00)),
                "Medium" => new SolidColorBrush(Color.FromRgb(0xFF, 0xCC, 0x00)),
                _ => new SolidColorBrush(Color.FromRgb(0x00, 0xAA, 0x00))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
