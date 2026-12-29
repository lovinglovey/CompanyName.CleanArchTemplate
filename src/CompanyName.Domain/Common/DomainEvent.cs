namespace CompanyName.Domain.Common;

/// <summary>
/// Something that happened in the domain that other parts of the system may react to.
/// </summary>
public abstract record DomainEvent
{
    /// <summary>When the event occurred.</summary>
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
