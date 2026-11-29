
namespace DarCaftan.API.Entities.Catalog;

public class ProductVariant
{
    public int Id { get; set; }

    public string Size { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string? Sku { get; set; }

    public int StockQuantity { get; set; } = 0;

    public bool IsAvailable { get; set; } = true;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
