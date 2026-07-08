using DigitalAssetManager.Models;

namespace DigitalAssetManager.Logic
{
    public static class SortService
    {
        public static List<BrandAsset> MergeSort(List<BrandAsset> items, string primaryField, bool primaryAscending, string secondaryField, bool secondaryAscending)
        {
            if (items.Count <= 1) return items;

            var mid = items.Count / 2;
            var left = MergeSort(items.Take(mid).ToList(), primaryField, primaryAscending, secondaryField, secondaryAscending);
            var right = MergeSort(items.Skip(mid).ToList(), primaryField, primaryAscending, secondaryField, secondaryAscending);

            return Merge(left, right, primaryField, primaryAscending, secondaryField, secondaryAscending);
        }

        private static List<BrandAsset> Merge(List<BrandAsset> left, List<BrandAsset> right,
            string primaryField, bool primaryAscending, string secondaryField, bool secondaryAscending)
        {
            var result = new List<BrandAsset>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                int cmp = Compare(left[i], right[j], primaryField, primaryAscending);
                if (cmp == 0)
                    cmp = Compare(left[i], right[j], secondaryField, secondaryAscending);

                if (cmp <= 0)
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }

            while (i < left.Count) result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);

            return result;
        }

        private static int Compare(BrandAsset a, BrandAsset b, string field, bool ascending)
        {
            int result = field switch
            {
                "Name" => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
                "Brand" => string.Compare(a.Brand, b.Brand, StringComparison.OrdinalIgnoreCase),
                "Price" => a.Price.CompareTo(b.Price),
                "Quantity" => a.Quantity.CompareTo(b.Quantity),
                "ModelName" => string.Compare(a.ModelName, b.ModelName, StringComparison.OrdinalIgnoreCase),
                _ => a.PurchaseDate.CompareTo(b.PurchaseDate)
            };
            return ascending ? result : -result;
        }
    }
}
