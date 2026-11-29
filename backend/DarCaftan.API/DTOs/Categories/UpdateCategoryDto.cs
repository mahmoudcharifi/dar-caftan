
using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.Categories;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le slug est obligatoire.")]
    [StringLength(180)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Format du slug invalide."
    )]
    public string Slug { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
