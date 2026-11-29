
namespace DarCaftan.API.Entities.CustomOrders;

public enum CustomOrderStatus
{
    Pending,
    UnderReview,
    QuoteSent,
    Accepted,
    Rejected,
    InProduction,
    Completed,
    Cancelled
}

public class CustomOrderRequest
{
    public int Id { get; set; }

    public string RequestNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string Description { get; set; } = string.Empty;

    public string? DesiredColor { get; set; }

    public string? DesiredSize { get; set; }

    public string? ReferenceImageUrl { get; set; }

    public CustomOrderStatus Status { get; set; } =
        CustomOrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
