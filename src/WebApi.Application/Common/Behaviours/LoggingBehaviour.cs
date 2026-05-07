using MediatR;
using Microsoft.Extensions.Logging;

namespace WebApi.Application.Common.Behaviours;

/// <summary>
/// MediatR pipeline behaviour that logs the start and end of every request
/// using high-performance source-generated logger messages.
/// </summary>
public sealed partial class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        var requestName = typeof(TRequest).Name;
        LogHandling(_logger, requestName);
        try
        {
            var response = await next();
            LogHandled(_logger, requestName);
            return response;
        }
        catch (Exception ex)
        {
            LogUnhandled(_logger, ex, requestName);
            throw;
        }
    }

    [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "Handling {RequestName}")]
    private static partial void LogHandling(ILogger logger, string requestName);

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Handled {RequestName}")]
    private static partial void LogHandled(ILogger logger, string requestName);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Error, Message = "Unhandled exception in {RequestName}")]
    private static partial void LogUnhandled(ILogger logger, Exception ex, string requestName);
}
