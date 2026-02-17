namespace ModularMonolith.Modules.Catalog.Domain;

public sealed class Product
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required string Category { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
