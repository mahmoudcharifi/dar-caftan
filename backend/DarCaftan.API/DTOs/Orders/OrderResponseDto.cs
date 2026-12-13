
namespace DarCaftan.API.DTOs.Orders;

public class OrderResponseDto
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal? DeliveryFee { get; set; }

    public bool IsDeliveryFeeConfirmed { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }
}
