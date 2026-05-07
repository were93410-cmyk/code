using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Api.Controllers;

/// <summary>
/// Base type for API controllers. Centralises MediatR resolution so individual controllers
/// stay small and focused on HTTP concerns.
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator =>
        _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}
