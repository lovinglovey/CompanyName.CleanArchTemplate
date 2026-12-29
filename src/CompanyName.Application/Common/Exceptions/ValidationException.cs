namespace CompanyName.Application.Common.Exceptions;

/// <summary>Thrown when input validation fails.</summary>
public sealed class ValidationException : Exception
{
    /// <summary>Creates a validation exception from a set of failures.</summary>
    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    /// <summary>The individual validation failures, keyed by field name.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
