using CompanyName.Domain.Common;

namespace CompanyName.Application.Common.Behaviors;

/// <summary>Dispatches domain events to their handlers.</summary>
public interface IDomainEventDispatcher
{
    /// <summary>Dispatches a single event.</summary>
    Task DispatchAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default);
}
