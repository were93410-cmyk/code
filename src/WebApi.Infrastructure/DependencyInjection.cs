using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebApi.Application.Common.Interfaces;
using WebApi.Infrastructure.Persistence;
using WebApi.Infrastructure.Services;

namespace WebApi.Infrastructure;

/// <summary>
/// Composition root extensions for the Infrastructure layer.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        // Default to in-memory for the starter scaffold so the API runs out of the box.
        // Replace with UseSqlServer / UseNpgsql / etc. when wiring a real database.
        var connectionString = configuration.GetConnectionString("Default");
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseInMemoryDatabase("WebApi.Dev");
            }
            else
            {
                options.UseInMemoryDatabase(connectionString);
            }
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        return services;
    }
}
