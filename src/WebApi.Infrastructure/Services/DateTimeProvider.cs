using WebApi.Application.Common.Interfaces;

namespace WebApi.Infrastructure.Services;

/// <summary>
/// Production system clock implementation. Tests should provide a fixed-time fake instead.
/// </summary>
public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
