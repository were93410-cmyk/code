using MediatR;
using WebApi.Application.Common.Models;
using WebApi.Application.Features.Products.Dtos;

namespace WebApi.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<PaginatedList<ProductDto>>;
