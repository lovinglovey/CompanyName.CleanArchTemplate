namespace CompanyName.Domain.Common;

/// <summary>
/// Coordinates persistence across repositories so that a use case commits exactly once.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Persists all pending changes.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
