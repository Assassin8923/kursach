using DigitalAssetManager.Models;

namespace DigitalAssetManager.Logic
{
    public static class SearchService
    {
        public static int BinarySearchById(List<BrandAsset> sortedList, int id)
        {
            int left = 0, right = sortedList.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (sortedList[mid].Id == id)
                    return mid;
                if (sortedList[mid].Id < id)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        public static int LevenshteinDistance(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return string.IsNullOrEmpty(b) ? 0 : b.Length;
            if (string.IsNullOrEmpty(b)) return a.Length;

            var aLen = a.Length;
            var bLen = b.Length;
            var prevRow = new int[bLen + 1];
            var currRow = new int[bLen + 1];

            for (int j = 0; j <= bLen; j++)
                prevRow[j] = j;

            for (int i = 1; i <= aLen; i++)
            {
                currRow[0] = i;
                for (int j = 1; j <= bLen; j++)
                {
                    int cost = (a[i - 1] == b[j - 1]) ? 0 : 1;
                    currRow[j] = Math.Min(
                        Math.Min(currRow[j - 1] + 1, prevRow[j] + 1),
                        prevRow[j - 1] + cost);
                }
                var temp = prevRow;
                prevRow = currRow;
                currRow = temp;
            }
            return prevRow[bLen];
        }

        public static List<BrandAsset> FuzzySearch(List<BrandAsset> assets, string query, int maxDistance = 3)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<BrandAsset>();

            var results = new List<(BrandAsset Asset, int Distance)>();
            var lowerQuery = query.ToLower();

            foreach (var asset in assets)
            {
                int dist = LevenshteinDistance(lowerQuery, asset.Name.ToLower());
                if (dist <= maxDistance)
                    results.Add((asset, dist));
            }

            return results.OrderBy(r => r.Distance).Select(r => r.Asset).ToList();
        }

        public static string? SuggestCorrection(List<BrandAsset> assets, string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            string? bestMatch = null;
            int bestDist = int.MaxValue;

            foreach (var asset in assets)
            {
                int dist = LevenshteinDistance(query.ToLower(), asset.Name.ToLower());
                if (dist < bestDist && dist <= 3)
                {
                    bestDist = dist;
                    bestMatch = asset.Name;
                }
            }
            return bestMatch;
        }
    }
}
