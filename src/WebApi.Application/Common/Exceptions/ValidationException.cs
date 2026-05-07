using FluentValidation.Results;

namespace WebApi.Application.Common.Exceptions;

/// <summary>
/// Aggregates FluentValidation failures into a single exception that the API layer
/// translates into an RFC 7807 ProblemDetails response.
/// </summary>
public sealed class ValidationException : Exception
{
    public ValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        ArgumentNullException.ThrowIfNull(failures);

        Errors = failures
            .GroupBy(e => e.PropertyName, StringComparer.Ordinal)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.ErrorMessage).ToArray(),
                StringComparer.Ordinal);
    }

    public ValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
    }

    public ValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
    }

    public IDictionary<string, string[]> Errors { get; }
}
