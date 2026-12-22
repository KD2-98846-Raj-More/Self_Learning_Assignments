# Product Inventory System using LINQ

A beginner-friendly .NET 8 console application that answers all six implementation questions.

## Folder structure

```text
ProductInventorySystem/
├── ProductInventorySystem.csproj
├── Program.cs
├── Models/
│   ├── Product.cs
│   ├── InventoryTotals.cs
│   └── CategorySummary.cs
├── Data/
│   └── InventoryData.cs
└── Services/
    └── InventoryService.cs
```

## How to run

1. Open the folder in Visual Studio or VS Code.
2. Ensure the .NET 8 SDK is installed.
3. Open a terminal in this folder.
4. Run:

```bash
dotnet restore
dotnet run
```

## Answers covered

1. **Product Inventory System:** `Product` model, sample inventory data, and `InventoryService`.
2. **Filter products by price:** `Where()` in `FilterByPrice()`.
3. **Group products by category:** `GroupBy()` in `GroupByCategory()`.
4. **Order by multiple fields:** `OrderBy()`, `ThenByDescending()`, and `ThenBy()`.
5. **Aggregate totals:** `Count()`, `Sum()`, `Average()`, `Min()`, and `Max()`.
6. **SelectMany(), GroupBy(), ToDictionary():**
   - `SelectMany()` flattens all product tags into one sequence.
   - `GroupBy()` creates category-wise summaries.
   - `ToDictionary()` creates a dictionary keyed by product ID.

## Important notes

- The price filter uses an inclusive range: `>= minimumPrice` and `<= maximumPrice`.
- Inventory value is calculated as `Price * Quantity` for each product, then summed.
- `ToDictionary()` requires unique product IDs. Duplicate IDs cause an exception.
- The sample data is in memory; no database is required for this LINQ exercise.
