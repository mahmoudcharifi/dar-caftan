
using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.Products;

public class UpdateProductDto
{
    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le slug est obligatoire.")]
    [StringLength(220)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Format du slug invalide."
    )]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "La référence est obligatoire.")]
    [StringLength(100)]
    public string Reference { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 999999999.99)]
    public decimal Price { get; set; }

    public bool IsCustomizable { get; set; }

    public bool IsAvailable { get; set; }

    public bool IsPublished { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
