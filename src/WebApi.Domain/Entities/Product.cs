using WebApi.Domain.Common;
using WebApi.Domain.Enums;
using WebApi.Domain.Events;
using WebApi.Domain.Exceptions;
using WebApi.Domain.ValueObjects;

namespace WebApi.Domain.Entities;

/// <summary>
/// Aggregate root representing a sellable product in the catalog.
/// </summary>
public sealed class Product : Entity<Guid>, IAggregateRoot
{
    private Product(Guid id, string name, string description, Money price, ProductStatus status, DateTimeOffset createdAtUtc)
        : base(id)
    {
        Name = name;
        Description = description;
        Price = price;
        Status = status;
        CreatedAtUtc = createdAtUtc;
    }

    // EF Core requires a parameterless constructor; keep private.
    private Product()
        : base(Guid.Empty)
    {
        Name = string.Empty;
        Description = string.Empty;
        Price = Money.Zero("USD");
        Status = ProductStatus.Draft;
    }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public Money Price { get; private set; }

    public ProductStatus Status { get; private set; }

    public static Product Create(string name, string description, Money price, DateTimeOffset nowUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name is required.");
        }

        ArgumentNullException.ThrowIfNull(price);

        var product = new Product(
            id: Guid.NewGuid(),
            name: name.Trim(),
            description: description?.Trim() ?? string.Empty,
            price: price,
            status: ProductStatus.Draft,
            createdAtUtc: nowUtc);

        product.RaiseDomainEvent(new ProductCreatedDomainEvent(product.Id, product.Name, nowUtc));
        return product;
    }

    public void Activate(DateTimeOffset nowUtc)
    {
        if (Status == ProductStatus.Archived)
        {
            throw new DomainException("Cannot activate an archived product.");
        }

        Status = ProductStatus.Active;
        UpdatedAtUtc = nowUtc;
    }

    public void Archive(DateTimeOffset nowUtc)
    {
        Status = ProductStatus.Archived;
        UpdatedAtUtc = nowUtc;
    }

    public void Reprice(Money newPrice, DateTimeOffset nowUtc)
    {
        ArgumentNullException.ThrowIfNull(newPrice);
        Price = newPrice;
        UpdatedAtUtc = nowUtc;
    }
}
