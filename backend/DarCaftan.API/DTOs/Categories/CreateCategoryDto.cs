using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.Categories;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le slug est obligatoire.")]
    [StringLength(180)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Le slug doit contenir uniquement des lettres minuscules, des chiffres et des tirets."
    )]
    public string Slug { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}

