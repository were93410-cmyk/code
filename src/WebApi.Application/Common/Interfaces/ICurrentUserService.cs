namespace WebApi.Application.Common.Interfaces;

/// <summary>
/// Abstraction exposing identity information for the current request.
/// Implemented in the API/Infrastructure layer using <c>IHttpContextAccessor</c>.
/// </summary>
public interface ICurrentUserService
{
    string? UserId { get; }

    bool IsAuthenticated { get; }
}
