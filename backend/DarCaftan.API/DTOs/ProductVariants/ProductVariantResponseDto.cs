
namespace DarCaftan.API.DTOs.ProductVariants;

public class ProductVariantResponseDto
{
    public int Id { get; set; }

    public string Size { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string? Sku { get; set; }

    public int StockQuantity { get; set; }

    public bool IsAvailable { get; set; }

    public int ProductId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
