namespace CompanyName.Domain.Common;

/// <summary>
/// Repository abstraction owned by the domain layer. The infrastructure layer implements it.
/// </summary>
/// <typeparam name="TAggregate">The aggregate type.</typeparam>
/// <typeparam name="TId">The identifier type.</typeparam>
public interface IRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    /// <summary>Finds an aggregate by identity.</summary>
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>Adds a new aggregate.</summary>
    Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

    /// <summary>Removes an aggregate.</summary>
    void Remove(TAggregate aggregate);
}
