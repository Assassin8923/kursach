using DigitalAssetManager.Models;

namespace DigitalAssetManager.Logic
{
    public class PurchaseRecommendation
    {
        public BrandAsset Asset { get; set; } = null!;
        public int CurrentQuantity { get; set; }
        public double DailySalesRate { get; set; }
        public int DaysUntilStockout { get; set; }
        public int RecommendedOrder { get; set; }
        public decimal EstimatedCost { get; set; }
        public string Urgency { get; set; } = "Normal";
    }

    public static class PurchaseCalculator
    {
        private static readonly Random _rng = new();

        public static List<PurchaseRecommendation> CalculateRecommendations(List<BrandAsset> assets, int targetDays = 14)
        {
            var recommendations = new List<PurchaseRecommendation>();

            foreach (var asset in assets)
            {
                var dailyRate = EstimateDailySalesRate(asset);
                var daysUntilStockout = dailyRate > 0
                    ? (int)(asset.Quantity / dailyRate)
                    : int.MaxValue;

                var neededForTarget = (int)Math.Ceiling(dailyRate * targetDays);
                var toOrder = Math.Max(0, neededForTarget - asset.Quantity);

                var urgency = daysUntilStockout switch
                {
                    <= 3 => "Critical",
                    <= 7 => "High",
                    <= 14 => "Medium",
                    _ => "Low"
                };

                recommendations.Add(new PurchaseRecommendation
                {
                    Asset = asset,
                    CurrentQuantity = asset.Quantity,
                    DailySalesRate = Math.Round(dailyRate, 1),
                    DaysUntilStockout = daysUntilStockout,
                    RecommendedOrder = toOrder,
                    EstimatedCost = toOrder * asset.Price,
                    Urgency = urgency
                });
            }

            return recommendations.OrderBy(r => r.DaysUntilStockout).ToList();
        }

        private static double EstimateDailySalesRate(BrandAsset asset)
        {
            int daysSincePurchase = (DateTime.Now - asset.PurchaseDate).Days;
            if (daysSincePurchase < 1) daysSincePurchase = 1;

            double salesRate = asset.Quantity / (double)daysSincePurchase;

            if (asset.IsFavorite)
                salesRate *= 1.3;

            salesRate += _rng.NextDouble() * 0.5;

            return Math.Max(0.1, salesRate);
        }

        public static string GetUrgencyColor(string urgency)
        {
            return urgency switch
            {
                "Critical" => "#FF0000",
                "High" => "#FF6600",
                "Medium" => "#FFCC00",
                _ => "#00AA00"
            };
        }
    }
}
