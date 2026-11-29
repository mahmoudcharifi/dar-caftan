
namespace DarCaftan.API.Entities.Orders;

public class OrderItem
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductReference { get; set; } = string.Empty;

    public string? ProductImageUrl { get; set; }

    public string Size { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;
}
