
using DarCaftan.API.Entities.Orders;

namespace DarCaftan.API.Entities.Administration;

public class OrderStatusHistory
{
    public int Id { get; set; }

    public OrderStatus PreviousStatus { get; set; }

    public OrderStatus NewStatus { get; set; }

    public string? Comment { get; set; }

    public int? AdminUserId { get; set; }

    public AdminUser? AdminUser { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
