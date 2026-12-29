namespace CompanyName.Domain.Common;

/// <summary>
/// An entity that is the consistency boundary of a cluster of other entities.
/// </summary>
/// <typeparam name="TId">The entity identifier type.</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>
    where TId : notnull
{
    private readonly List<DomainEvent> _domainEvents = [];

    /// <summary>Domain events raised but not yet dispatched.</summary>
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>Raises a domain event.</summary>
    protected void Raise(DomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    /// <summary>Clears the raised events once they have been dispatched.</summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
}
