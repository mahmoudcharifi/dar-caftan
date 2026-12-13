using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.Orders;

public class CreateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    public int? ProductVariantId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}