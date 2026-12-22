using ProductInventorySystem.Data;
using ProductInventorySystem.Services;

var products = InventoryData.GetProducts();
var inventory = new InventoryService(products);

Console.WriteLine("===== PRODUCT INVENTORY SYSTEM USING LINQ =====");

Console.WriteLine("\n1. ALL PRODUCTS");
inventory.Display(products);

Console.WriteLine("\n2. FILTER PRODUCTS BY PRICE (Price between 500 and 2000)");
var filtered = inventory.FilterByPrice(500, 2000);
inventory.Display(filtered);

Console.WriteLine("\n3. GROUP PRODUCTS BY CATEGORY");
foreach (var group in inventory.GroupByCategory())
{
    Console.WriteLine($"Category: {group.Key}");
    inventory.Display(group);
}

Console.WriteLine("\n4. ORDER PRODUCTS BY CATEGORY, THEN PRICE (DESCENDING), THEN NAME");
inventory.Display(inventory.OrderByMultipleFields());

Console.WriteLine("\n5. AGGREGATE TOTALS");
var totals = inventory.GetAggregateTotals();
Console.WriteLine($"Product count       : {totals.ProductCount}");
Console.WriteLine($"Total stock quantity: {totals.TotalQuantity}");
Console.WriteLine($"Total inventory value (Price * Quantity): {totals.TotalInventoryValue:C}");
Console.WriteLine($"Average product price: {totals.AveragePrice:C}");
Console.WriteLine($"Minimum product price: {totals.MinimumPrice:C}");
Console.WriteLine($"Maximum product price: {totals.MaximumPrice:C}");

Console.WriteLine("\n6A. SelectMany() - FLATTEN PRODUCT TAGS");
foreach (var tag in inventory.GetAllTags())
{
    Console.WriteLine(tag);
}

Console.WriteLine("\n6B. GroupBy() - CATEGORY SUMMARY");
foreach (var summary in inventory.GetCategorySummaries())
{
    Console.WriteLine($"{summary.Category,-15} Products: {summary.ProductCount}, Units: {summary.TotalQuantity}, Value: {summary.TotalValue:C}");
}

Console.WriteLine("\n6C. ToDictionary() - LOOK UP PRODUCT BY ID");
var productDictionary = inventory.GetProductDictionary();
int searchId = 3;
if (productDictionary.TryGetValue(searchId, out var foundProduct))
{
    Console.WriteLine($"Found ID {searchId}: {foundProduct.Name}, {foundProduct.Category}, {foundProduct.Price:C}");
}
else
{
    Console.WriteLine($"Product ID {searchId} was not found.");
}

Console.WriteLine("\nDemo completed.");
