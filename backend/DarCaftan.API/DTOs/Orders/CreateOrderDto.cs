using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.Orders;

public class CreateOrderDto
{
    [Required]
    public CustomerOrderDto Customer { get; set; } = new();

    [Required]
    public ShippingAddressDto ShippingAddress { get; set; } = new();

    [Required]
    [MinLength(1, ErrorMessage = "La commande doit contenir au moins un article.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();

    [MaxLength(1000)]
    public string? CustomerNotes { get; set; }
}
