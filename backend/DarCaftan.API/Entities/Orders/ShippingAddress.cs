
namespace DarCaftan.API.Entities.Orders;

public class ShippingAddress
{
    public int Id { get; set; }

    public string City { get; set; } = string.Empty;

    public string AddressLine { get; set; } = string.Empty;

    public string? PostalCode { get; set; }

    public string? AdditionalInformation { get; set; }

    public string Country { get; set; } = "Maroc";

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
