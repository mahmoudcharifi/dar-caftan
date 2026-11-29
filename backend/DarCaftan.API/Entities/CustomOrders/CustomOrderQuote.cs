
namespace DarCaftan.API.Entities.CustomOrders;

public class CustomOrderQuote
{
    public int Id { get; set; }

    public decimal ProposedPrice { get; set; }

    public string? AdminNotes { get; set; }

    public DateTime ValidUntil { get; set; }

    public bool IsAccepted { get; set; } = false;

    public DateTime? RespondedAt { get; set; }

    public int CustomOrderRequestId { get; set; }

    public CustomOrderRequest CustomOrderRequest { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
