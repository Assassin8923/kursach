using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using DigitalAssetManager.Logic;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.ViewModels
{
    public class CategoryFilterItem
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }

    public class AssetListViewModel : BaseViewModel
    {
        private ObservableCollection<BrandAsset> _assets;
        private ObservableCollection<BrandAsset> _filteredAssets;
        private BrandAsset? _selectedAsset;
        private string _searchText = string.Empty;
        private CategoryFilterItem? _selectedCategoryFilter;
        private string? _sortColumn;
        private bool _sortAscending;
        private string _fuzzySuggestion = string.Empty;
        private string _minPrice = string.Empty;
        private string _maxPrice = string.Empty;
        private string _minQuantity = string.Empty;
        private string _maxQuantity = string.Empty;

        public ObservableCollection<AssetCategory> Categories => DataStore.Categories;
        public ObservableCollection<CategoryFilterItem> CategoryFilters { get; } = new();

        public ObservableCollection<BrandAsset> FilteredAssets
        {
            get => _filteredAssets;
            set => SetProperty(ref _filteredAssets, value);
        }

        public BrandAsset? SelectedAsset
        {
            get => _selectedAsset;
            set
            {
                SetProperty(ref _selectedAsset, value);
                ((RelayCommand)SellCommand).OnCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                ApplyFilters();
            }
        }

        public string FuzzySuggestion
        {
            get => _fuzzySuggestion;
            set => SetProperty(ref _fuzzySuggestion, value);
        }

        public CategoryFilterItem? SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                SetProperty(ref _selectedCategoryFilter, value);
                ApplyFilters();
            }
        }

        public string MinPrice
        {
            get => _minPrice;
            set
            {
                SetProperty(ref _minPrice, value);
                ApplyFilters();
            }
        }

        public string MaxPrice
        {
            get => _maxPrice;
            set
            {
                SetProperty(ref _maxPrice, value);
                ApplyFilters();
            }
        }

        public string MinQuantity
        {
            get => _minQuantity;
            set
            {
                SetProperty(ref _minQuantity, value);
                ApplyFilters();
            }
        }

        public string MaxQuantity
        {
            get => _maxQuantity;
            set
            {
                SetProperty(ref _maxQuantity, value);
                ApplyFilters();
            }
        }

        public ICommand BuyCommand { get; }
        public ICommand SellCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SortCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }

        public event EventHandler<BrandAsset>? BuyRequested;
        public event Action<BrandAsset>? SellRequested;

        public AssetListViewModel()
        {
            _assets = DataStore.Assets;
            _filteredAssets = new ObservableCollection<BrandAsset>(_assets);
            BuildCategoryFilters();

            BuyCommand = new RelayCommand(_ =>
            {
                var asset = new BrandAsset();
                BuyRequested?.Invoke(this, asset);
            });
            SellCommand = new RelayCommand(_ =>
            {
                if (_selectedAsset != null)
                    SellRequested?.Invoke(_selectedAsset);
            }, _ => _selectedAsset != null);
            RefreshCommand = new RelayCommand(_ => ApplyFilters());
            SortCommand = new RelayCommand(OnSort);
            ToggleFavoriteCommand = new RelayCommand(parameter =>
            {
                if (parameter is BrandAsset asset)
                {
                    asset.IsFavorite = !asset.IsFavorite;
                    LogService.LogAction(AuthService.CurrentUser?.Username ?? "?",
                        $"Змінено статус \"Обране\" для {asset.Name}");
                }
            });

            DataStore.Assets.CollectionChanged += (_, _) => ApplyFilters();
        }

        private void BuildCategoryFilters()
        {
            CategoryFilters.Clear();
            CategoryFilters.Add(new CategoryFilterItem { Id = 0, DisplayName = "Всі категорії" });
            foreach (var cat in DataStore.Categories)
                CategoryFilters.Add(new CategoryFilterItem { Id = cat.Id, DisplayName = cat.Name });
            _selectedCategoryFilter = CategoryFilters.FirstOrDefault();
        }

        public void ApplyFilters()
        {
            var filtered = _assets.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var search = _searchText.ToLower();
                filtered = filtered.Where(a =>
                    a.Name.ToLower().Contains(search) ||
                    a.Brand.ToLower().Contains(search) ||
                    (a.ModelName?.ToLower().Contains(search) ?? false));

                var suggestion = SearchService.SuggestCorrection(_assets.ToList(), _searchText);
                FuzzySuggestion = suggestion != null && !suggestion.ToLower().Equals(_searchText.ToLower())
                    ? $"Можливо, ви мали на увазі: {suggestion}?"
                    : string.Empty;
            }
            else
            {
                FuzzySuggestion = string.Empty;
            }

            if (_selectedCategoryFilter != null && _selectedCategoryFilter.Id > 0)
                filtered = filtered.Where(a => a.CategoryId == _selectedCategoryFilter.Id);

            if (decimal.TryParse(_minPrice, out var minP))
                filtered = filtered.Where(a => a.Price >= minP);
            if (decimal.TryParse(_maxPrice, out var maxP))
                filtered = filtered.Where(a => a.Price <= maxP);
            if (int.TryParse(_minQuantity, out var minQ))
                filtered = filtered.Where(a => a.Quantity >= minQ);
            if (int.TryParse(_maxQuantity, out var maxQ))
                filtered = filtered.Where(a => a.Quantity <= maxQ);

            if (!string.IsNullOrEmpty(_sortColumn))
            {
                var sorted = SortService.MergeSort(
                    filtered.ToList(),
                    _sortColumn, _sortAscending,
                    "Price", true);
                FilteredAssets = new ObservableCollection<BrandAsset>(sorted);
            }
            else
            {
                var sorted = SortService.MergeSort(
                    filtered.ToList(),
                    "PurchaseDate", false,
                    "Name", true);
                FilteredAssets = new ObservableCollection<BrandAsset>(sorted);
            }
        }

        private void OnSort(object? parameter)
        {
            if (parameter is string column)
            {
                if (_sortColumn == column)
                    _sortAscending = !_sortAscending;
                else
                {
                    _sortColumn = column;
                    _sortAscending = true;
                }
                ApplyFilters();
            }
        }
    }
}
