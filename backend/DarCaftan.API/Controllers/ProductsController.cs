
using DarCaftan.API.Data;
using DarCaftan.API.DTOs.Products;
using DarCaftan.API.Entities.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/products
    // Public: consulter les produits publiés
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts()
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .Include(p => p.Images)
            .Where(p => p.IsPublished)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return Ok(products.Select(MapToDto));
    }

    // GET: api/products/5
    // Public: consulter un produit publié
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponseDto>> GetProduct(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsPublished);

        if (product == null)
        {
            return NotFound(new
            {
                message = "Produit introuvable."
            });
        }

        return Ok(MapToDto(product));
    }

    // POST: api/products
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> CreateProduct(
        [FromBody] CreateProductDto dto)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId && c.IsActive);

        if (!categoryExists)
        {
            return BadRequest(new
            {
                message = "Catégorie invalide ou inactive."
            });
        }

        if (await _context.Products.AnyAsync(p => p.Slug == dto.Slug))
        {
            return Conflict(new
            {
                message = "Ce slug existe déjà."
            });
        }

        if (await _context.Products.AnyAsync(p => p.Reference == dto.Reference))
        {
            return Conflict(new
            {
                message = "Cette référence existe déjà."
            });
        }

        var product = new Product
        {
            Name = dto.Name,
            Slug = dto.Slug,
            Reference = dto.Reference,
            Description = dto.Description,
            Price = dto.Price,
            IsCustomizable = dto.IsCustomizable,
            IsAvailable = dto.IsAvailable,
            IsPublished = false,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        await _context.Entry(product)
            .Reference(p => p.Category)
            .LoadAsync();

        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.Id },
            MapToDto(product)
        );
    }

    // PUT: api/products/5
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        [FromBody] UpdateProductDto dto)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound(new
            {
                message = "Produit introuvable."
            });
        }

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId && c.IsActive);

        if (!categoryExists)
        {
            return BadRequest(new
            {
                message = "Catégorie invalide ou inactive."
            });
        }

        if (await _context.Products.AnyAsync(
            p => p.Slug == dto.Slug && p.Id != id))
        {
            return Conflict(new
            {
                message = "Ce slug existe déjà."
            });
        }

        if (await _context.Products.AnyAsync(
            p => p.Reference == dto.Reference && p.Id != id))
        {
            return Conflict(new
            {
                message = "Cette référence existe déjà."
            });
        }

        product.Name = dto.Name;
        product.Slug = dto.Slug;
        product.Reference = dto.Reference;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.IsCustomizable = dto.IsCustomizable;
        product.IsAvailable = dto.IsAvailable;
        product.IsPublished = dto.IsPublished;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/products/5
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound(new
            {
                message = "Produit introuvable."
            });
        }

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Mapping Entity -> DTO
    private static ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Reference = product.Reference,
            Description = product.Description,
            Price = product.Price,
            IsCustomizable = product.IsCustomizable,
            IsAvailable = product.IsAvailable,
            IsPublished = product.IsPublished,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,

            Variants = product.Variants
                .Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    Size = v.Size,
                    Color = v.Color,
                    Sku = v.Sku,
                    StockQuantity = v.StockQuantity,
                    IsAvailable = v.IsAvailable
                })
                .ToList(),

            Images = product.Images
                .OrderBy(i => i.DisplayOrder)
                .Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    IsPrimary = i.IsPrimary,
                    DisplayOrder = i.DisplayOrder
                })
                .ToList()
        };
    }
}
