using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Starting migrations...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    Console.WriteLine($"Using connection string: {connectionString}");

    if (string.IsNullOrEmpty(connectionString))
        throw new Exception("Connection string is missing in configuration");

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Console.WriteLine("Applying migrations...");
        await db.Database.MigrateAsync();
        Console.WriteLine("Migrations applied successfully");

        if (!db.Currencies.Any())
        {
            db.Currencies.Add(Currency.CreateForMigration(1, "USD", 75.5m));
            await db.SaveChangesAsync();
            Console.WriteLine("Added test currency: USD");
        }
    }

    Console.WriteLine("Migrations completed. Exiting...");
    return;
}
catch (Exception ex)
{
    Console.WriteLine($"Migration failed: {ex.Message}");
    throw;
}