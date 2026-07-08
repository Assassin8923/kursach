using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.ViewModels
{
    public class AssetDetailViewModel : BaseViewModel, IDataErrorInfo
    {
        private BrandAsset _asset;
        private bool _isNew;
        private string _nameError = string.Empty;
        private readonly RelayCommand _saveCommand;

        public BrandAsset Asset
        {
            get => _asset;
            set => SetProperty(ref _asset, value);
        }

        public bool IsNew
        {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }

        public string NameError
        {
            get => _nameError;
            set => SetProperty(ref _nameError, value);
        }

        public ObservableCollection<AssetCategory> Categories => DataStore.Categories;

        public ICommand SaveCommand => _saveCommand;
        public ICommand CancelCommand { get; }

        public event EventHandler? Saved;
        public event EventHandler? Cancelled;

        public AssetDetailViewModel(BrandAsset asset, bool isNew = false)
        {
            _asset = asset;
            _isNew = isNew;

            _saveCommand = new RelayCommand(OnSave, _ => CanSave());
            CancelCommand = new RelayCommand(_ => Cancelled?.Invoke(this, EventArgs.Empty));

            _asset.PropertyChanged += (_, _) =>
            {
                _saveCommand.OnCanExecuteChanged();
                ValidateName();
            };
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(_asset.Name)
                && !string.IsNullOrWhiteSpace(_asset.Brand);
        }

        private void ValidateName()
        {
            if (string.IsNullOrWhiteSpace(_asset.Name))
                NameError = "Name is required";
            else if (_asset.Name.Length > 100)
                NameError = "Name must be 100 characters or less";
            else
                NameError = string.Empty;
        }

        private void OnSave(object? _)
        {
            ValidateName();
            if (!CanSave())
                return;

            int quantityToAdd = _isNew ? _asset.Quantity : 1;
            if (quantityToAdd <= 0) quantityToAdd = 1;

            var existing = DataStore.FindExistingAsset(_asset.Name, _asset.Brand);
            if (existing != null)
            {
                existing.Quantity += quantityToAdd;
                DataStore.SaveData();
            }
            else
            {
                if (_asset.Quantity <= 0) _asset.Quantity = 1;
                DataStore.AddAsset(_asset);
            }

            Saved?.Invoke(this, EventArgs.Empty);
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName is "Asset.Name" or "Name")
                    return _asset["Name"];
                if (columnName is "Asset.Brand" or "Brand")
                    return _asset["Brand"];
                return string.Empty;
            }
        }
    }
}
