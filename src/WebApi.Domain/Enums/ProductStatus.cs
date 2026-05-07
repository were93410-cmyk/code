namespace WebApi.Domain.Enums;

/// <summary>
/// Lifecycle status for a <see cref="Entities.Product"/>.
/// </summary>
public enum ProductStatus
{
    Draft = 0,
    Active = 1,
    Archived = 2,
}
