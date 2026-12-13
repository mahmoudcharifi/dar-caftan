
using System.Data;
using DarCaftan.API.Data;
using DarCaftan.API.DTOs.Orders;
using DarCaftan.API.Entities.Catalog;
using DarCaftan.API.Entities.Orders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> CreateOrder(
        [FromBody] CreateOrderDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.Items.Count == 0)
            return BadRequest("La commande doit contenir au moins un article.");

        if (dto.Items.GroupBy(i => new { i.ProductId, i.ProductVariantId })
            .Any(g => g.Count() > 1))
        {
            return BadRequest("Un même article ne doit pas être envoyé plusieurs fois.");
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        try
        {
            var customer = new Customer
            {
                FirstName = dto.Customer.FirstName.Trim(),
                LastName = dto.Customer.LastName.Trim(),
                Phone = dto.Customer.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(dto.Customer.Email)
                    ? null
                    : dto.Customer.Email.Trim()
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync(cancellationToken);

            var address = new ShippingAddress
            {
                City = dto.ShippingAddress.City.Trim(),
                AddressLine = dto.ShippingAddress.AddressLine.Trim(),
                PostalCode = dto.ShippingAddress.PostalCode,
                AdditionalInformation = dto.ShippingAddress.AdditionalInformation,
                Country = "Maroc",
                CustomerId = customer.Id
            };

            _context.ShippingAddresses.Add(address);
            await _context.SaveChangesAsync(cancellationToken);

            var order = new Order
            {
                OrderNumber = $"DC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..28],
                Status = OrderStatus.Pending,
                PaymentMethod = PaymentMethod.CashOnDelivery,
                PaymentStatus = PaymentStatus.Pending,
                CustomerNotes = dto.CustomerNotes,
                CustomerId = customer.Id,
                ShippingAddressId = address.Id,
                DeliveryFee = null,
                IsDeliveryFeeConfirmed = false,
                TotalAmount = null
            };

            decimal subtotal = 0;

            foreach (var requestedItem in dto.Items)
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(
                        p => p.Id == requestedItem.ProductId,
                        cancellationToken);

                if (product is null || !product.IsPublished || !product.IsAvailable)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return BadRequest($"Le produit {requestedItem.ProductId} est indisponible.");
                }

                string size = string.Empty;
                string color = string.Empty;
                int availableStock;

                if (requestedItem.ProductVariantId.HasValue)
                {
                    var variant = await _context.ProductVariants
                        .FirstOrDefaultAsync(
                            v => v.Id == requestedItem.ProductVariantId.Value
                                 && v.ProductId == product.Id,
                            cancellationToken);

                    if (variant is null || !variant.IsAvailable)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return BadRequest("Une variante sélectionnée est indisponible.");
                    }

                    availableStock = variant.StockQuantity;
                    size = variant.Size;
                    color = variant.Color;

                    if (availableStock < requestedItem.Quantity)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return BadRequest($"Stock insuffisant pour {product.Name} ({size}, {color}).");
                    }

                    variant.StockQuantity -= requestedItem.Quantity;
                    variant.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    if (await _context.ProductVariants.AnyAsync(
                        v => v.ProductId == product.Id,
                        cancellationToken))
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return BadRequest($"Une variante doit être sélectionnée pour {product.Name}.");
                    }

                    availableStock = product.StockQuantity;

                    if (availableStock < requestedItem.Quantity)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return BadRequest($"Stock insuffisant pour {product.Name}.");
                    }

                    product.StockQuantity -= requestedItem.Quantity;
                    product.UpdatedAt = DateTime.UtcNow;
                }

                var unitPrice = product.Price;
                var lineTotal = unitPrice * requestedItem.Quantity;

                var primaryImage = product.Images
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.DisplayOrder)
                    .FirstOrDefault();

                order.OrderItems.Add(new OrderItem
                {
                    ProductName = product.Name,
                    ProductReference = product.Reference,
                    ProductImageUrl = primaryImage?.ImageUrl,
                    Size = size,
                    Color = color,
                    UnitPrice = unitPrice,
                    Quantity = requestedItem.Quantity,
                    TotalPrice = lineTotal
                });

                subtotal += lineTotal;
            }

            order.Subtotal = subtotal;

            _context.Orders.Add(order);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = order.Id },
                MapOrder(order));
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponseDto>> GetOrderById(
        int id,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return NotFound();

        return Ok(MapOrder(order));
    }

    private static OrderResponseDto MapOrder(Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            PaymentMethod = order.PaymentMethod.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            Subtotal = order.Subtotal,
            DeliveryFee = order.DeliveryFee,
            IsDeliveryFeeConfirmed = order.IsDeliveryFeeConfirmed,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt
        };
    }
}
