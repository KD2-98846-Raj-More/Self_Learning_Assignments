namespace ProductInventorySystem.Models;

public class InventoryTotals
{
    public int ProductCount { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal MinimumPrice { get; set; }
    public decimal MaximumPrice { get; set; }
}
