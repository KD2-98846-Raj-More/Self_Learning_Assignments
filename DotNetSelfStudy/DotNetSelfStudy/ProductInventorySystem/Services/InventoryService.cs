using ProductInventorySystem.Models;

namespace ProductInventorySystem.Services;

public class InventoryService
{
    private readonly List<Product> _products;

    public InventoryService(List<Product> products)
    {
        _products = products;
    }

    // Question 2: Filter products by an inclusive price range.
    public List<Product> FilterByPrice(decimal minimumPrice, decimal maximumPrice)
    {
        return _products
            .Where(p => p.Price >= minimumPrice && p.Price <= maximumPrice)
            .ToList();
    }

    // Question 3: Group products by category.
    public IEnumerable<IGrouping<string, Product>> GroupByCategory()
    {
        return _products.GroupBy(p => p.Category);
    }

    // Question 4: Sort by multiple fields.
    public List<Product> OrderByMultipleFields()
    {
        return _products
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.Price)
            .ThenBy(p => p.Name)
            .ToList();
    }

    // Question 5: Calculate aggregate totals.
    public InventoryTotals GetAggregateTotals()
    {
        return new InventoryTotals
        {
            ProductCount = _products.Count,
            TotalQuantity = _products.Sum(p => p.Quantity),
            TotalInventoryValue = _products.Sum(p => p.Price * p.Quantity),
            AveragePrice = _products.Average(p => p.Price),
            MinimumPrice = _products.Min(p => p.Price),
            MaximumPrice = _products.Max(p => p.Price)
        };
    }

    // Question 6: SelectMany flattens each product's Tags collection.
    public List<string> GetAllTags()
    {
        return _products
            .SelectMany(p => p.Tags, (product, tag) => $"{product.Name}: {tag}")
            .ToList();
    }

    // Question 6: GroupBy with projection into a category summary.
    public List<CategorySummary> GetCategorySummaries()
    {
        return _products
            .GroupBy(p => p.Category)
            .Select(g => new CategorySummary
            {
                Category = g.Key,
                ProductCount = g.Count(),
                TotalQuantity = g.Sum(p => p.Quantity),
                TotalValue = g.Sum(p => p.StockValue)
            })
            .ToList();
    }

    // Question 6: ToDictionary creates a key-value lookup using Product ID.
    public Dictionary<int, Product> GetProductDictionary()
    {
        return _products.ToDictionary(p => p.Id);
    }

    public void Display(IEnumerable<Product> products)
    {
        foreach (var p in products)
        {
            Console.WriteLine(
                $"ID: {p.Id,-2} Name: {p.Name,-13} Category: {p.Category,-12} Price: {p.Price,10:C} Quantity: {p.Quantity,3} Stock Value: {p.StockValue,12:C}");
        }
    }
}
