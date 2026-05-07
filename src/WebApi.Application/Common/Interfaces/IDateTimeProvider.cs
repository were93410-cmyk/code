namespace WebApi.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the system clock to enable deterministic testing.
/// </summary>
public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}
