using System.IO;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.Logic
{
    public static class ExportService
    {
        public static void ExportToReport(List<BrandAsset> assets, List<AssetCategory> categories, string filePath = "report.txt")
        {
            try
            {
                using var writer = new StreamWriter(filePath, false);
                writer.WriteLine("========================================");
                writer.WriteLine("   ЗВІТ ПРО АКТИВИ БРЕНДІВ");
                writer.WriteLine($"   Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine("========================================");
                writer.WriteLine();

                var categoryDict = categories.ToDictionary(c => c.Id, c => c.Name);

                writer.WriteLine($"Всього активів: {assets.Count}");
                writer.WriteLine($"Всього категорій: {categories.Count}");
                writer.WriteLine($"Загальна кількість одиниць: {assets.Sum(a => a.Quantity)}");
                writer.WriteLine($"Загальна вартість: {assets.Sum(a => a.Price * a.Quantity):N2} $");
                writer.WriteLine($"Унікальних брендів: {assets.Select(a => a.Brand).Distinct().Count()}");
                writer.WriteLine();

                writer.WriteLine("--- ПЕРЕЛІК АКТИВІВ ---");
                writer.WriteLine();
                writer.WriteLine($"{"Назва",-25} {"Бренд",-15} {"Категорія",-15} {"Ціна",-10} {"К-сть",-6} {"Вартість",-12}");
                writer.WriteLine(new string('-', 83));

                foreach (var asset in assets.OrderBy(a => a.Brand).ThenBy(a => a.Name))
                {
                    var catName = categoryDict.TryGetValue(asset.CategoryId, out var cn) ? cn : "?";
                    var total = asset.Price * asset.Quantity;
                    writer.WriteLine($"{asset.Name,-25} {asset.Brand,-15} {catName,-15} {asset.Price,8:N2}$ {asset.Quantity,5} {total,10:N2}$");
                }

                writer.WriteLine();
                writer.WriteLine("========================================");
                writer.WriteLine("   КІНЕЦЬ ЗВІТУ");
                writer.WriteLine("========================================");

                LogService.LogAction("System", $"Експортовано звіт у файл {filePath}");
            }
            catch (Exception ex)
            {
                LogService.LogAction("System", $"Помилка експорту звіту: {ex.Message}");
                throw;
            }
        }

        public static string GenerateSummaryReport(List<BrandAsset> assets, List<AssetCategory> categories)
        {
            var sw = new System.Text.StringBuilder();
            var categoryDict = categories.ToDictionary(c => c.Id, c => c.Name);

            sw.AppendLine("=== ЗВЕДЕНИЙ ЗВІТ ПО КАТЕГОРІЯХ ===");
            sw.AppendLine();

            var grouped = assets.GroupBy(a => a.CategoryId);
            foreach (var group in grouped.OrderBy(g => g.Key))
            {
                var catName = categoryDict.TryGetValue(group.Key, out var cn) ? cn : "?";
                var count = group.Count();
                var totalQty = group.Sum(a => a.Quantity);
                var totalVal = group.Sum(a => a.Price * a.Quantity);
                sw.AppendLine($"{catName}: {count} активів, {totalQty} од., на суму {totalVal:N2} $");
            }

            sw.AppendLine();
            sw.AppendLine($"Разом: {assets.Count} активів, {assets.Sum(a => a.Quantity)} од., {assets.Sum(a => a.Price * a.Quantity):N2} $");

            return sw.ToString();
        }
    }
}
