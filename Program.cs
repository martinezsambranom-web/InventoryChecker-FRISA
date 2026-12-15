using InventoryCheckerApp;
using InventoryCheckerInterface;

var stock = new Dictionary<string, int>
{
    ["A12B3"] = 100,
    ["C4D56"] = 45,
    ["E789F"] = 60
};

IStockLevelQuery query = new DictionaryStockLevelQuery(stock);
var checker = new InventoryChecker(query);

var lowStock = checker.FindProductsBelowThreshold(
    new List<string> { "A12B3", "C4D56", "E789F" },
    threshold: 50);

Console.WriteLine("Productos por debajo del umbral: " + string.Join(", ", lowStock));
