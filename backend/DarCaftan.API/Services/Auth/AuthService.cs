
using DarCaftan.API.Data;
using DarCaftan.API.DTOs.Auth;
using DarCaftan.API.Entities.Administration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Services.Auth;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;
    private readonly IPasswordHasher<AdminUser> _passwordHasher;

    public AuthService(
        AppDbContext context,
        JwtService jwtService,
        IPasswordHasher<AdminUser> passwordHasher)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AdminLoginResponseDto?> LoginAsync(
        AdminLoginDto dto,
        CancellationToken cancellationToken)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var admin = await _context.AdminUsers
            .FirstOrDefaultAsync(
                a => a.Email.ToLower() == email,
                cancellationToken);

        if (admin is null || !admin.IsActive)
            return null;

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            admin,
            admin.PasswordHash,
            dto.Password
        );

        if (verificationResult == PasswordVerificationResult.Failed)
            return null;

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.PasswordHash = _passwordHasher.HashPassword(
                admin,
                dto.Password
            );
        }

        admin.LastLoginAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new AdminLoginResponseDto
        {
            Token = _jwtService.GenerateToken(admin),
            TokenType = "Bearer",
            ExpiresAt = DateTime.UtcNow.AddHours(2),
            AdminId = admin.Id,
            FirstName = admin.FirstName,
            LastName = admin.LastName,
            Email = admin.Email,
            Role = "Admin"
        };
    }
}
