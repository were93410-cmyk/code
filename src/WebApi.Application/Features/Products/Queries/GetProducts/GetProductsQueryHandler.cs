using MediatR;
using Microsoft.EntityFrameworkCore;
using WebApi.Application.Common.Interfaces;
using WebApi.Application.Common.Mappings;
using WebApi.Application.Common.Models;
using WebApi.Application.Features.Products.Dtos;

namespace WebApi.Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PaginatedList<ProductDto>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetProductsQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PaginatedList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 200);

        var baseQuery = _dbContext.Products.AsNoTracking().OrderByDescending(p => p.CreatedAtUtc);
        var total = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ProductMappings.ToDtoProjection)
            .ToListAsync(cancellationToken);

        return new PaginatedList<ProductDto>(items, total, pageNumber, pageSize);
    }
}
