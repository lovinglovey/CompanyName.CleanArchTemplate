namespace CompanyName.Domain.Common;

/// <summary>
/// Base class for domain entities. Identity is defined by <see cref="Id"/> and never by equality.
/// </summary>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    /// <summary>The entity identifier.</summary>
    public TId Id { get; protected set; } = default!;

    /// <summary>Entities are equal when they have the same non-default identity.</summary>
    public bool Equals(Entity<TId>? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (GetType() != other.GetType())
        {
            return false;
        }

        return EqualityComparer<TId>.Default.Equals(Id, other.Id) && !IsTransient();
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as Entity<TId>);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    /// <summary>Equality operator.</summary>
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);

    /// <summary>Whether the entity has not yet been persisted.</summary>
    public bool IsTransient() => Id is null || (Id is Guid guid && guid == Guid.Empty);
}
