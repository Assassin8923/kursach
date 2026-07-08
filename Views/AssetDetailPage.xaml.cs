using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DigitalAssetManager.Logic;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class AssetDetailPage : Page
    {
        public AssetDetailViewModel ViewModel { get; }

        public AssetDetailPage(AssetDetailViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;

            DetailTitle.Text = "Купівля активу";
            SaveBtn.Content = "Купити";
        }

        private void SetControlsReadOnly(bool readOnly)
        {
            foreach (var child in FindVisualChildren<TextBox>(this))
                child.IsReadOnly = readOnly;

            foreach (var child in FindVisualChildren<ComboBox>(this))
                child.IsEnabled = !readOnly;

            foreach (var child in FindVisualChildren<DatePicker>(this))
                child.IsEnabled = !readOnly;

            foreach (var child in FindVisualChildren<CheckBox>(this))
                child.IsEnabled = !readOnly;
        }

        private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject parent)
            where T : DependencyObject
        {
            if (parent == null) yield break;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T tChild)
                    yield return tChild;

                foreach (var descendant in FindVisualChildren<T>(child))
                    yield return descendant;
            }
        }
    }
}
