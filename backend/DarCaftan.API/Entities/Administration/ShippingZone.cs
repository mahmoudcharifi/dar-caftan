
namespace DarCaftan.API.Entities.Administration;

public class ShippingZone
{
    public int Id { get; set; }

    public string City { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public decimal DeliveryFee { get; set; }

    public int EstimatedDeliveryDays { get; set; } = 3;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
