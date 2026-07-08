using System.Linq;
using System.Windows.Input;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand? NavigateToAssetsCommand { get; set; }
        public ICommand RefreshCommand { get; }

        private int _totalAssets;
        private int _totalCategories;
        private int _favoriteCount;
        private int _totalQuantity;
        private decimal _totalValue;
        private string _totalValueFormatted = string.Empty;
        private int _uniqueBrands;

        public int TotalAssets
        {
            get => _totalAssets;
            set => SetProperty(ref _totalAssets, value);
        }

        public int TotalCategories
        {
            get => _totalCategories;
            set => SetProperty(ref _totalCategories, value);
        }

        public int FavoriteCount
        {
            get => _favoriteCount;
            set => SetProperty(ref _favoriteCount, value);
        }

        public int TotalQuantity
        {
            get => _totalQuantity;
            set => SetProperty(ref _totalQuantity, value);
        }

        public decimal TotalValue
        {
            get => _totalValue;
            set
            {
                SetProperty(ref _totalValue, value);
                TotalValueFormatted = $"{value:N2} $";
            }
        }

        public string TotalValueFormatted
        {
            get => _totalValueFormatted;
            set => SetProperty(ref _totalValueFormatted, value);
        }

        public int UniqueBrands
        {
            get => _uniqueBrands;
            set => SetProperty(ref _uniqueBrands, value);
        }

        public HomeViewModel()
        {
            RefreshCommand = new RelayCommand(_ => RefreshStats());
            RefreshStats();
            DataStore.Assets.CollectionChanged += (_, _) => RefreshStats();
        }

        public void RefreshStats()
        {
            TotalAssets = DataStore.Assets.Count;
            TotalCategories = DataStore.Categories.Count;
            FavoriteCount = DataStore.Assets.Count(a => a.IsFavorite);
            TotalQuantity = DataStore.Assets.Sum(a => a.Quantity);
            TotalValue = DataStore.Assets.Sum(a => a.Price * a.Quantity);
            UniqueBrands = DataStore.Assets.Select(a => a.Brand).Distinct().Count();
        }
    }
}
