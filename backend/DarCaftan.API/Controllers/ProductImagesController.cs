
using DarCaftan.API.Data;
using DarCaftan.API.DTOs.ProductImages;
using DarCaftan.API.Entities.Catalog;
using DarCaftan.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Controllers;

[ApiController]
[Route("api/products/{productId:int}/images")]
public class ProductImagesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly CloudinaryService _cloudinaryService;

    public ProductImagesController(
        AppDbContext context,
        CloudinaryService cloudinaryService)
    {
        _context = context;
        _cloudinaryService = cloudinaryService;
    }

    // POST: api/products/{productId}/images
    // Admin uniquement
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<ProductImageResponseDto>> UploadImage(
        int productId,
        [FromForm] UploadProductImageDto dto)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            return NotFound("Produit introuvable.");

        if (dto.Image == null || dto.Image.Length == 0)
            return BadRequest("Veuillez sélectionner une image.");

        var allowedTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedTypes.Contains(dto.Image.ContentType))
            return BadRequest("Format accepté : JPG, PNG ou WEBP.");

        if (dto.Image.Length > 5 * 1024 * 1024)
            return BadRequest("La taille maximale est de 5 Mo.");

        var uploaded = await _cloudinaryService.UploadImageAsync(
            dto.Image,
            "dar-caftan/products"
        );

        if (dto.IsPrimary)
        {
            var existingImages = await _context.ProductImages
                .Where(i => i.ProductId == productId)
                .ToListAsync();

            foreach (var existingImage in existingImages)
                existingImage.IsPrimary = false;
        }

        var productImage = new ProductImage
        {
            ImageUrl = uploaded.ImageUrl,
            PublicId = uploaded.PublicId,
            AltText = dto.AltText,
            IsPrimary = dto.IsPrimary,
            DisplayOrder = dto.DisplayOrder,
            ProductId = productId,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductImages.Add(productImage);

        await _context.SaveChangesAsync();

        var response = new ProductImageResponseDto
        {
            Id = productImage.Id,
            ImageUrl = productImage.ImageUrl,
            AltText = productImage.AltText,
            IsPrimary = productImage.IsPrimary,
            DisplayOrder = productImage.DisplayOrder,
            ProductId = productImage.ProductId
        };

        return CreatedAtAction(
            nameof(GetProductImages),
            new { productId },
            response
        );
    }

    // GET: api/products/{productId}/images
    // Public
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductImageResponseDto>>>
        GetProductImages(int productId)
    {
        var productExists = await _context.Products
            .AnyAsync(p => p.Id == productId);

        if (!productExists)
            return NotFound("Produit introuvable.");

        var images = await _context.ProductImages
            .AsNoTracking()
            .Where(i => i.ProductId == productId)
            .OrderBy(i => i.DisplayOrder)
            .ToListAsync();

        var response = images.Select(image => new ProductImageResponseDto
        {
            Id = image.Id,
            ImageUrl = image.ImageUrl,
            AltText = image.AltText,
            IsPrimary = image.IsPrimary,
            DisplayOrder = image.DisplayOrder,
            ProductId = image.ProductId
        });

        return Ok(response);
    }
}
