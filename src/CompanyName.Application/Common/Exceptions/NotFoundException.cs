namespace CompanyName.Application.Common.Exceptions;

/// <summary>Thrown when a requested resource does not exist.</summary>
public sealed class NotFoundException(string resource, object key)
    : Exception($"{resource} with key '{key}' was not found.")
{
    /// <summary>The resource type name.</summary>
    public string Resource { get; } = resource;

    /// <summary>The key that was not found.</summary>
    public object Key { get; } = key;
}
