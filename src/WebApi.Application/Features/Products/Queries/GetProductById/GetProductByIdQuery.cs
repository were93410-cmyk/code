using MediatR;
using WebApi.Application.Features.Products.Dtos;

namespace WebApi.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
