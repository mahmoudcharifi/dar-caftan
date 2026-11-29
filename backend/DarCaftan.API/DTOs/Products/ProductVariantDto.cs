
namespace DarCaftan.API.DTOs.Products;

public class ProductVariantDto
{
    public int Id { get; set; }

    public string Size { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string? Sku { get; set; }

    public int StockQuantity { get; set; }

    public bool IsAvailable { get; set; }
}
