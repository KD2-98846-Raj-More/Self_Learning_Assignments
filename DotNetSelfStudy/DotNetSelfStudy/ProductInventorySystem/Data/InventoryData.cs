using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public static class InventoryData
{
    public static List<Product> GetProducts()
    {
        return new List<Product>
        {
            new() { Id = 1, Name = "Laptop", Category = "Electronics", Price = 55000m, Quantity = 8, Tags = new() { "Computer", "Work", "Portable" } },
            new() { Id = 2, Name = "Mouse", Category = "Electronics", Price = 750m, Quantity = 40, Tags = new() { "Accessory", "Wireless" } },
            new() { Id = 3, Name = "Office Chair", Category = "Furniture", Price = 4500m, Quantity = 12, Tags = new() { "Office", "Ergonomic" } },
            new() { Id = 4, Name = "Notebook", Category = "Stationery", Price = 80m, Quantity = 100, Tags = new() { "Paper", "School" } },
            new() { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 1500m, Quantity = 25, Tags = new() { "Accessory", "Computer" } },
            new() { Id = 6, Name = "Desk", Category = "Furniture", Price = 7000m, Quantity = 5, Tags = new() { "Office", "Wood" } },
            new() { Id = 7, Name = "Pen Pack", Category = "Stationery", Price = 120m, Quantity = 60, Tags = new() { "Writing", "School" } },
            new() { Id = 8, Name = "Monitor", Category = "Electronics", Price = 12000m, Quantity = 10, Tags = new() { "Computer", "Display" } }
        };
    }
}
