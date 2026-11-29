
namespace DarCaftan.API.DTOs.ProductImages;

public class ProductImageResponseDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public int ProductId { get; set; }
}
