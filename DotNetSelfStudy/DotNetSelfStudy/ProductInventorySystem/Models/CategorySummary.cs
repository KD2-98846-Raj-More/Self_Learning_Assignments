namespace ProductInventorySystem.Models;

public class CategorySummary
{
    public string Category { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalValue { get; set; }
}
