using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WebApi.Application.Common.Exceptions;
using WebApi.Domain.Exceptions;

namespace WebApi.Api.Middleware;

/// <summary>
/// Converts unhandled exceptions into RFC 7807 ProblemDetails responses.
/// </summary>
public sealed partial class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, title) = exception switch
        {
            ValidationException => ((int)HttpStatusCode.BadRequest, "Validation failed"),
            NotFoundException => ((int)HttpStatusCode.NotFound, "Resource not found"),
            DomainException => ((int)HttpStatusCode.Conflict, "Domain rule violation"),
            UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, "Unauthorized"),
            _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred."),
        };

        if (status >= 500)
        {
            LogServerError(_logger, exception, exception.GetType().Name);
        }
        else
        {
            LogClientError(_logger, exception, status, exception.Message);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = exception.Message,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{status}",
        };

        if (exception is ValidationException validation)
        {
            problem.Extensions["errors"] = validation.Errors;
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, SerializerOptions));
    }

    [LoggerMessage(EventId = 5000, Level = LogLevel.Error, Message = "Unhandled {ExceptionType}")]
    private static partial void LogServerError(ILogger logger, Exception ex, string exceptionType);

    [LoggerMessage(EventId = 4000, Level = LogLevel.Warning, Message = "Client error {Status}: {Reason}")]
    private static partial void LogClientError(ILogger logger, Exception ex, int status, string reason);
}
