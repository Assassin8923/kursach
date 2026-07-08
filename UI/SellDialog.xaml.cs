using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.UI
{
    public partial class SellDialog : Window
    {
        private readonly BrandAsset _asset;
        private int _maxQuantity;

        public int SoldQuantity { get; private set; }

        public SellDialog(BrandAsset asset)
        {
            InitializeComponent();
            _asset = asset;
            _maxQuantity = asset.Quantity;
            AssetNameText.Text = $"{asset.Name} ({asset.Brand})";
            StockText.Text = $"Поточна кількість: {asset.Quantity}";
        }

        private void QuantityBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(QuantityBox.Text, out var qty) && qty > 0 && qty <= _maxQuantity)
            {
                SellBtn.IsEnabled = true;
                ErrorText.Visibility = Visibility.Collapsed;
            }
            else
            {
                SellBtn.IsEnabled = false;
                if (!string.IsNullOrEmpty(QuantityBox.Text))
                {
                    ErrorText.Text = qty > _maxQuantity
                        ? $"Недостатньо на складі. Доступно: {_maxQuantity}"
                        : "Введіть коректну кількість";
                    ErrorText.Visibility = Visibility.Visible;
                }
                else
                {
                    ErrorText.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void SellBtn_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(QuantityBox.Text, out var qty) && qty > 0 && qty <= _maxQuantity)
            {
                SoldQuantity = qty;
                DataStore.SellAsset(_asset, qty);
                DialogResult = true;
                Close();
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
