namespace WebApi.Application.Features.Products.Dtos;

/// <summary>
/// Read-side product representation returned to clients.
/// </summary>
public sealed class ProductDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public decimal PriceAmount { get; init; }

    public string PriceCurrency { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; init; }
}
