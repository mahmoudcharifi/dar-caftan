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
}
