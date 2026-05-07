using Microsoft.EntityFrameworkCore;
using WebApi.Domain.Entities;

namespace WebApi.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction owned by the Application layer.
/// Infrastructure provides the EF Core implementation.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
