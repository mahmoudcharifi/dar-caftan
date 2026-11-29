
using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.ProductImages;

public class UploadProductImageDto
{
    [Required]
    public IFormFile Image { get; set; } = null!;

    [StringLength(255)]
    public string? AltText { get; set; }

    public bool IsPrimary { get; set; } = false;

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; } = 0;
}
