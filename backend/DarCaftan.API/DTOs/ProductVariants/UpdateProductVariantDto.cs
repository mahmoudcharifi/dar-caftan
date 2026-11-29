
using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.ProductVariants;

public class UpdateProductVariantDto
{
    [Required]
    [StringLength(20)]
    public string Size { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Color { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Sku { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsAvailable { get; set; }
}
