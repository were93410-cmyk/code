using Asp.Versioning;
using Microsoft.OpenApi.Models;

namespace WebApi.Api.Extensions;

/// <summary>
/// Registration helpers specific to the presentation layer.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddHttpContextAccessor();

        services.AddControllers()
            .ConfigureApiBehaviorOptions(o => o.SuppressMapClientErrors = false);

        services.AddProblemDetails();

        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "WebApi",
                Version = "v1",
                Description = "ASP.NET Core Web API scaffolded using Clean Architecture.",
            });
            options.EnableAnnotations();
        });

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy => policy
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowAnyOrigin());
        });

        return services;
    }
}
