using System.Collections.ObjectModel;
using System.Linq;
using DigitalAssetManager.DataAccess;
using DigitalAssetManager.Logic;

namespace DigitalAssetManager.Models
{
    public static class DataStore
    {
        private static int _nextId = 1;
        private static string _currentUser = string.Empty;

        public static ObservableCollection<BrandAsset> Assets { get; } = new();
        public static ObservableCollection<AssetCategory> Categories { get; } = new();

        public static Dictionary<int, BrandAsset> AssetDict { get; } = new();
        public static Stack<int> ViewHistory { get; } = new();
        public static HashSet<string> UniqueCategoryNames { get; } = new();
        public static List<BrandAsset> AssetList { get; } = new();

        public static void InitializeForUser(string username)
        {
            ClearAll();
            _currentUser = username.ToLower();

            var loaded = JsonDataService.LoadForUser(_currentUser);
            if (loaded != null && loaded.Assets.Count > 0)
            {
                _nextId = loaded.NextId;
                foreach (var cat in loaded.Categories)
                {
                    Categories.Add(cat);
                    UniqueCategoryNames.Add(cat.Name);
                }
                foreach (var asset in loaded.Assets)
                {
                    Assets.Add(asset);
                    AssetList.Add(asset);
                    AssetDict[asset.Id] = asset;
                }
            }
            else
            {
                SeedCategories();
                SeedAssets();
                SaveData();
            }
        }

        private static void ClearAll()
        {
            Assets.Clear();
            Categories.Clear();
            AssetDict.Clear();
            ViewHistory.Clear();
            UniqueCategoryNames.Clear();
            AssetList.Clear();
            _nextId = 1;
            _currentUser = string.Empty;
        }

        private static void SeedCategories()
        {
            var cats = new List<AssetCategory>
            {
                new() { Id = 1, Name = "Smartphones", IconGlyph = "\uF10B", ColorHex = "#3498DB" },
                new() { Id = 2, Name = "Laptops", IconGlyph = "\uF109", ColorHex = "#27AE60" },
                new() { Id = 3, Name = "Tablets", IconGlyph = "\uF10A", ColorHex = "#E74C3C" },
                new() { Id = 4, Name = "Wearables", IconGlyph = "\uF2F1", ColorHex = "#F39C12" },
                new() { Id = 5, Name = "Audio", IconGlyph = "\uF025", ColorHex = "#8E44AD" },
                new() { Id = 6, Name = "TVs", IconGlyph = "\uF26C", ColorHex = "#2ECC71" }
            };
            foreach (var cat in cats)
            {
                Categories.Add(cat);
                UniqueCategoryNames.Add(cat.Name);
            }
        }

        private static void SeedAssets()
        {
            var seed = new List<BrandAsset>
            {
                new() { Name = "iPhone 15 Pro Max", Brand = "Apple", CategoryId = 1, ModelName = "A3106", Price = 1199, Quantity = 15, PurchaseDate = new DateTime(2024, 9, 20), IsFavorite = true },
                new() { Name = "iPhone 15", Brand = "Apple", CategoryId = 1, ModelName = "A3090", Price = 799, Quantity = 23, PurchaseDate = new DateTime(2024, 9, 20) },
                new() { Name = "MacBook Pro 16\"", Brand = "Apple", CategoryId = 2, ModelName = "M3 Max", Price = 2499, Quantity = 8, PurchaseDate = new DateTime(2024, 1, 15), IsFavorite = true },
                new() { Name = "MacBook Air M3", Brand = "Apple", CategoryId = 2, ModelName = "A3112", Price = 1299, Quantity = 12, PurchaseDate = new DateTime(2024, 3, 8) },
                new() { Name = "iPad Pro M4", Brand = "Apple", CategoryId = 3, ModelName = "A2836", Price = 1099, Quantity = 10, PurchaseDate = new DateTime(2024, 5, 15) },
                new() { Name = "Apple Watch Ultra 2", Brand = "Apple", CategoryId = 4, ModelName = "A2982", Price = 799, Quantity = 7, PurchaseDate = new DateTime(2024, 9, 22), IsFavorite = true },
                new() { Name = "AirPods Pro 2", Brand = "Apple", CategoryId = 5, ModelName = "A2931", Price = 249, Quantity = 30, PurchaseDate = new DateTime(2024, 9, 22) },
                new() { Name = "Galaxy S24 Ultra", Brand = "Samsung", CategoryId = 1, ModelName = "SM-S928B", Price = 1299, Quantity = 20, PurchaseDate = new DateTime(2024, 1, 31), IsFavorite = true },
                new() { Name = "Galaxy S24", Brand = "Samsung", CategoryId = 1, ModelName = "SM-S921B", Price = 799, Quantity = 18, PurchaseDate = new DateTime(2024, 1, 31) },
                new() { Name = "Galaxy Book4 Ultra", Brand = "Samsung", CategoryId = 2, ModelName = "NP961XEH", Price = 2199, Quantity = 5, PurchaseDate = new DateTime(2024, 2, 15), IsFavorite = true },
                new() { Name = "Galaxy Tab S9 Ultra", Brand = "Samsung", CategoryId = 3, ModelName = "SM-X910", Price = 1199, Quantity = 11, PurchaseDate = new DateTime(2024, 8, 11) },
                new() { Name = "Galaxy Watch6 Classic", Brand = "Samsung", CategoryId = 4, ModelName = "SM-R960", Price = 399, Quantity = 14, PurchaseDate = new DateTime(2024, 7, 26) },
                new() { Name = "Galaxy Buds2 Pro", Brand = "Samsung", CategoryId = 5, ModelName = "SM-R510", Price = 229, Quantity = 25, PurchaseDate = new DateTime(2024, 8, 11) },
                new() { Name = "Neo QLED 8K 85\"", Brand = "Samsung", CategoryId = 6, ModelName = "QN900C", Price = 5999, Quantity = 3, PurchaseDate = new DateTime(2024, 3, 1), IsFavorite = true },
                new() { Name = "Pixel 8 Pro", Brand = "Google", CategoryId = 1, ModelName = "GC3VE", Price = 999, Quantity = 9, PurchaseDate = new DateTime(2024, 10, 12), IsFavorite = true },
                new() { Name = "Pixel Watch 2", Brand = "Google", CategoryId = 4, ModelName = "G4TSL", Price = 349, Quantity = 6, PurchaseDate = new DateTime(2024, 10, 12) },
                new() { Name = "Pixel Buds Pro", Brand = "Google", CategoryId = 5, ModelName = "GP6V", Price = 199, Quantity = 8, PurchaseDate = new DateTime(2024, 10, 12) },
                new() { Name = "Xiaomi 14 Pro", Brand = "Xiaomi", CategoryId = 1, ModelName = "23116PN5BC", Price = 899, Quantity = 13, PurchaseDate = new DateTime(2024, 2, 25) },
                new() { Name = "Xiaomi Pad 6 Pro", Brand = "Xiaomi", CategoryId = 3, ModelName = "L81A", Price = 499, Quantity = 7, PurchaseDate = new DateTime(2024, 4, 15) },
                new() { Name = "Xiaomi TV Q2 65\"", Brand = "Xiaomi", CategoryId = 6, ModelName = "L65M7-Q2", Price = 799, Quantity = 4, PurchaseDate = new DateTime(2024, 6, 1) },
                new() { Name = "Huawei P60 Pro", Brand = "Huawei", CategoryId = 1, ModelName = "LNA-AL00", Price = 1099, Quantity = 5, PurchaseDate = new DateTime(2024, 3, 30) },
                new() { Name = "Huawei MateBook X Pro", Brand = "Huawei", CategoryId = 2, ModelName = "VGHH-XX", Price = 1699, Quantity = 4, PurchaseDate = new DateTime(2024, 5, 15) },
                new() { Name = "Huawei Watch GT 4", Brand = "Huawei", CategoryId = 4, ModelName = "ANA-B19", Price = 249, Quantity = 10, PurchaseDate = new DateTime(2024, 9, 14) }
            };
            foreach (var asset in seed)
            {
                asset.Id = _nextId++;
                Assets.Add(asset);
                AssetList.Add(asset);
                AssetDict[asset.Id] = asset;
            }
        }

        public static void AddAsset(BrandAsset asset)
        {
            asset.Id = _nextId++;
            Assets.Add(asset);
            AssetList.Add(asset);
            AssetDict[asset.Id] = asset;
            SaveData();
        }

        public static void RemoveAsset(BrandAsset asset)
        {
            Assets.Remove(asset);
            AssetList.Remove(asset);
            AssetDict.Remove(asset.Id);
            SaveData();
        }

        public static BrandAsset? FindExistingAsset(string name, string brand)
        {
            return Assets.FirstOrDefault(a =>
                a.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                a.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));
        }

        public static void SellAsset(BrandAsset asset, int quantityToSell)
        {
            asset.Quantity -= quantityToSell;
            if (asset.Quantity <= 0)
                RemoveAsset(asset);
            else
                SaveData();
        }

        public static BrandAsset? GetAssetById(int id)
        {
            AssetDict.TryGetValue(id, out var asset);
            return asset;
        }

        public static AssetCategory? GetCategoryById(int id)
        {
            return Categories.FirstOrDefault(c => c.Id == id);
        }

        public static void PushViewHistory(int assetId)
        {
            ViewHistory.Push(assetId);
        }

        public static int? PopViewHistory()
        {
            if (ViewHistory.Count > 0)
                return ViewHistory.Pop();
            return null;
        }

        public static void SaveData()
        {
            if (string.IsNullOrEmpty(_currentUser))
            {
                _currentUser = AuthService.CurrentUser?.Username ?? "admin";
            }
            JsonDataService.SaveForUser(_currentUser, Assets.ToList(), Categories.ToList(), _nextId);
            LogService.LogAction(_currentUser, "Дані збережено у файл");
        }
    }
}
