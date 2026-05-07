using MediatR;

namespace WebApi.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Creates a new product and returns the generated identifier.
/// </summary>
public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal PriceAmount,
    string PriceCurrency) : IRequest<Guid>;
