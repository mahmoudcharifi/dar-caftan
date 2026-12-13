
using DarCaftan.API.Entities.Administration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Data;

public static class DatabaseInitializer
{
    public static async Task CheckConnectionAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        try
        {
            var canConnect = await dbContext.Database.CanConnectAsync();

            Console.WriteLine(
                canConnect
                    ? "Connexion PostgreSQL réussie !"
                    : "Connexion PostgreSQL impossible."
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur PostgreSQL : {ex.Message}");
        }
    }

    public static async Task CreateInitialAdminAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var passwordHasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<AdminUser>>();

        if (await dbContext.AdminUsers.AnyAsync())
        {
            Console.WriteLine("Un compte administrateur existe déjà.");
            return;
        }

        var firstName = configuration["Admin:FirstName"];
        var lastName = configuration["Admin:LastName"];
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:InitialPassword"];

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Les paramètres du premier administrateur sont incomplets."
            );
        }

        var admin = new AdminUser
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            password
        );

        dbContext.AdminUsers.Add(admin);

        await dbContext.SaveChangesAsync();

        Console.WriteLine("Premier compte administrateur créé avec succès.");
    }

}
