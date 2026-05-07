namespace WebApi.Domain.Common;

/// <summary>
/// Marker interface for domain events. Implementations should be immutable records.
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredOnUtc { get; }
}
