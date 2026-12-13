namespace DarCaftan.API.Entities.Orders;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    Shipped,
    Delivered,
    Cancelled
}

public enum PaymentMethod
{
    CashOnDelivery
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed
}

public class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public PaymentMethod PaymentMethod { get; set; } =
        PaymentMethod.CashOnDelivery;

    public PaymentStatus PaymentStatus { get; set; } =
        PaymentStatus.Pending;

    public decimal Subtotal { get; set; }

    public decimal? DeliveryFee { get; set; }

    public bool IsDeliveryFeeConfirmed { get; set; } = false;

    public decimal? TotalAmount { get; set; }

    public string? CustomerNotes { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public int ShippingAddressId { get; set; }

    public ShippingAddress ShippingAddress { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
