using DarCaftan.API.Data;
using Microsoft.EntityFrameworkCore;
using CloudinaryDotNet;
using DarCaftan.API.Configurations;
using Microsoft.Extensions.Options;
using DarCaftan.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// PostgreSQL + Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// OpenAPI
builder.Services.AddOpenApi();

builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings")
);

builder.Services.AddSingleton<Cloudinary>(serviceProvider =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<CloudinarySettings>>()
        .Value;

    var account = new Account(
        settings.CloudName,
        settings.ApiKey,
        settings.ApiSecret
    );

    return new Cloudinary(account);
});


builder.Services.AddScoped<CloudinaryService>();

var app = builder.Build();




// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await DatabaseInitializer.CheckConnectionAsync(app.Services);

app.Run();


