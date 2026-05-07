using Microsoft.EntityFrameworkCore;
using WebApi.Domain.Entities;
using WebApi.Domain.ValueObjects;

namespace WebApi.Infrastructure.Persistence;

/// <summary>
/// Idempotent database seeder for development and integration tests.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        if (await db.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        db.Products.AddRange(
            Product.Create("Sample Widget", "An example widget for the catalog.", new Money(19.99m, "USD"), now),
            Product.Create("Sample Gadget", "An example gadget for the catalog.", new Money(49.50m, "USD"), now));

        await db.SaveChangesAsync(cancellationToken);
    }
}
