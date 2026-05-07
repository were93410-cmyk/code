using System.Linq.Expressions;
using WebApi.Application.Features.Products.Dtos;
using WebApi.Domain.Entities;

namespace WebApi.Application.Common.Mappings;

/// <summary>
/// Manual mapping for the Product aggregate. We avoid reflection-based mappers
/// to keep the application AOT-friendly, fast, and free of third-party licensing.
/// </summary>
public static class ProductMappings
{
    /// <summary>Projects a queryable of <see cref="Product"/> directly into <see cref="ProductDto"/> at the database level.</summary>
    public static readonly Expression<Func<Product, ProductDto>> ToDtoProjection = p => new ProductDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        PriceAmount = p.Price.Amount,
        PriceCurrency = p.Price.Currency,
        Status = p.Status.ToString(),
        CreatedAtUtc = p.CreatedAtUtc,
    };

    public static ProductDto ToDto(this Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            PriceAmount = product.Price.Amount,
            PriceCurrency = product.Price.Currency,
            Status = product.Status.ToString(),
            CreatedAtUtc = product.CreatedAtUtc,
        };
    }
}
