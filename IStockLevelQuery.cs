using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryCheckerInterface
{
    public interface IStockLevelQuery
    {
        int GetCurrentStockLevel(string productId);
    }
}
