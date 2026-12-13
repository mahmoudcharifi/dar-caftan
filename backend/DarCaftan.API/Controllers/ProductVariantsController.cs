
using DarCaftan.API.Data;
using DarCaftan.API.DTOs.ProductVariants;
using DarCaftan.API.Entities.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Controllers;

[ApiController]
[Route("api")]
public class ProductVariantsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductVariantsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/products/1/variants
    // Public
    [AllowAnonymous]
    [HttpGet("products/{productId:int}/variants")]
    public async Task<ActionResult<IEnumerable<ProductVariantResponseDto>>>
        GetProductVariants(int productId)
    {
        var productExists = await _context.Products
            .AnyAsync(p => p.Id == productId);

        if (!productExists)
            return NotFound(new { message = "Produit introuvable." });

        var variants = await _context.ProductVariants
            .AsNoTracking()
            .Where(v => v.ProductId == productId)
            .OrderBy(v => v.Size)
            .ThenBy(v => v.Color)
            .Select(v => MapToDto(v))
            .ToListAsync();

        return Ok(variants);
    }

    // GET: api/product-variants/1
    // Public
    [AllowAnonymous]
    [HttpGet("product-variants/{id:int}")]
    public async Task<ActionResult<ProductVariantResponseDto>>
        GetProductVariant(int id)
    {
        var variant = await _context.ProductVariants
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
            return NotFound(new { message = "Variante introuvable." });

        return Ok(MapToDto(variant));
    }

    // POST: api/products/1/variants
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpPost("products/{productId:int}/variants")]
    public async Task<ActionResult<ProductVariantResponseDto>>
        CreateProductVariant(
            int productId,
            [FromBody] CreateProductVariantDto dto)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            return NotFound(new { message = "Produit introuvable." });

        var size = dto.Size.Trim();
        var color = dto.Color.Trim();

        var duplicateExists = await _context.ProductVariants
            .AnyAsync(v =>
                v.ProductId == productId &&
                v.Size.ToLower() == size.ToLower() &&
                v.Color.ToLower() == color.ToLower());

        if (duplicateExists)
            return Conflict(new
            {
                message = "Cette combinaison de taille et de couleur existe déjà."
            });

        if (!string.IsNullOrWhiteSpace(dto.Sku))
        {
            var sku = dto.Sku.Trim();

            var skuExists = await _context.ProductVariants
                .AnyAsync(v => v.Sku == sku);

            if (skuExists)
                return Conflict(new { message = "Ce SKU existe déjà." });
        }

        var variant = new ProductVariant
        {
            Size = size,
            Color = color,
            Sku = string.IsNullOrWhiteSpace(dto.Sku)
                ? null
                : dto.Sku.Trim(),
            StockQuantity = dto.StockQuantity,
            IsAvailable = dto.IsAvailable,
            ProductId = productId,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductVariants.Add(variant);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetProductVariant),
            new { id = variant.Id },
            MapToDto(variant)
        );
    }

    // PUT: api/product-variants/1
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpPut("product-variants/{id:int}")]
    public async Task<IActionResult> UpdateProductVariant(
        int id,
        [FromBody] UpdateProductVariantDto dto)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
            return NotFound(new { message = "Variante introuvable." });

        var size = dto.Size.Trim();
        var color = dto.Color.Trim();

        var duplicateExists = await _context.ProductVariants
            .AnyAsync(v =>
                v.Id != id &&
                v.ProductId == variant.ProductId &&
                v.Size.ToLower() == size.ToLower() &&
                v.Color.ToLower() == color.ToLower());

        if (duplicateExists)
            return Conflict(new
            {
                message = "Cette combinaison de taille et de couleur existe déjà."
            });

        if (!string.IsNullOrWhiteSpace(dto.Sku))
        {
            var sku = dto.Sku.Trim();

            var skuExists = await _context.ProductVariants
                .AnyAsync(v => v.Id != id && v.Sku == sku);

            if (skuExists)
                return Conflict(new { message = "Ce SKU existe déjà." });
        }

        variant.Size = size;
        variant.Color = color;
        variant.Sku = string.IsNullOrWhiteSpace(dto.Sku)
            ? null
            : dto.Sku.Trim();
        variant.StockQuantity = dto.StockQuantity;
        variant.IsAvailable = dto.IsAvailable;
        variant.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/product-variants/1
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpDelete("product-variants/{id:int}")]
    public async Task<IActionResult> DeleteProductVariant(int id)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
            return NotFound(new { message = "Variante introuvable." });

        _context.ProductVariants.Remove(variant);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ProductVariantResponseDto MapToDto(
        ProductVariant variant)
    {
        return new ProductVariantResponseDto
        {
            Id = variant.Id,
            Size = variant.Size,
            Color = variant.Color,
            Sku = variant.Sku,
            StockQuantity = variant.StockQuantity,
            IsAvailable = variant.IsAvailable,
            ProductId = variant.ProductId,
            CreatedAt = variant.CreatedAt,
            UpdatedAt = variant.UpdatedAt
        };
    }
}
