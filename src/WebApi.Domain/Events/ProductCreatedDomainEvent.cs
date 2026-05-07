using WebApi.Domain.Common;

namespace WebApi.Domain.Events;

/// <summary>
/// Raised when a new <see cref="Entities.Product"/> is created.
/// </summary>
public sealed record ProductCreatedDomainEvent(Guid ProductId, string Name, DateTimeOffset OccurredOnUtc) : IDomainEvent;
