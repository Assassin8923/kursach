using System.IO;
using System.Text.Json;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.DataAccess
{
    public static class JsonDataService
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public static string GetUserFilePath(string username)
        {
            return $"data_{username.ToLower()}.json";
        }

        public static void SaveForUser(string username, List<BrandAsset> assets, List<AssetCategory> categories, int nextId)
        {
            try
            {
                var path = GetUserFilePath(username);
                var data = new DataContainer
                {
                    Assets = assets,
                    Categories = categories,
                    NextId = nextId
                };
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Помилка збереження даних: {ex.Message}", "Помилка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        public static DataContainer? LoadForUser(string username)
        {
            try
            {
                var path = GetUserFilePath(username);
                if (!File.Exists(path))
                    return null;
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<DataContainer>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Помилка завантаження даних: {ex.Message}", "Помилка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return null;
            }
        }

        public static void CreateEmptyForUser(string username)
        {
            var path = GetUserFilePath(username);
            if (!File.Exists(path))
            {
                var data = new DataContainer
                {
                    Assets = new List<BrandAsset>(),
                    Categories = new List<AssetCategory>(),
                    NextId = 1
                };
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                File.WriteAllText(path, json);
            }
        }

        public class DataContainer
        {
            public List<BrandAsset> Assets { get; set; } = new();
            public List<AssetCategory> Categories { get; set; } = new();
            public int NextId { get; set; } = 1;
        }
    }
}
