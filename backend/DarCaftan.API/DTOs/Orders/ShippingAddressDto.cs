
using System.ComponentModel.DataAnnotations;

namespace DarCaftan.API.DTOs.Orders;

public class ShippingAddressDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string AddressLine { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(500)]
    public string? AdditionalInformation { get; set; }
}
