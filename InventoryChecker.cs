using InventoryCheckerInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryCheckerApp
{
    public class DictionaryStockLevelQuery : IStockLevelQuery
    {
        private readonly Dictionary<string, int> _stockLevels;

        public DictionaryStockLevelQuery(Dictionary<string, int> stockLevels)
        {
            _stockLevels = stockLevels ?? throw new ArgumentNullException(nameof(stockLevels));
        }

        public int GetCurrentStockLevel(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                return 0;
            }

            return _stockLevels.TryGetValue(productId, out int stock) ? stock : 0;
        }
    }
    public class InventoryChecker
    {
        private readonly IStockLevelQuery _stockLevelQuery;

        public InventoryChecker(IStockLevelQuery stockLevelQuery)
        {
            _stockLevelQuery = stockLevelQuery ?? throw new ArgumentNullException(nameof(stockLevelQuery));
        }

        public List<string> FindProductsBelowThreshold(List<string> productIds, int threshold)
        {
            if (productIds == null || productIds.Count == 0)
            {
                return new List<string>();
            }

            var belowThreshold = new List<string>();

            foreach (var productId in productIds)
            {
                int currentStock = _stockLevelQuery.GetCurrentStockLevel(productId);
                if (currentStock < threshold)
                {
                    belowThreshold.Add(productId);
                }
            }

            return belowThreshold;
        }
    }
}
