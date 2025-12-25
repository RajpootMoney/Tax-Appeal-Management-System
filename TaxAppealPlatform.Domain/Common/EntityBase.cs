namespace TaxAppealPlatform.Domain.Common;

/// <summary>
/// Base class for all domain entities.
/// Provides common identity and equality semantics following Domain-Driven Design principles.
/// Entities are identified by their Id, not by their attributes.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Unique identifier for the entity.
    /// In Clean Architecture, the Domain layer doesn't know about persistence details,
    /// so we use a simple Guid rather than database-generated IDs.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Timestamp when the entity was created.
    /// Useful for audit trails and debugging.
    /// </summary>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Timestamp when the entity was last modified.
    /// Updated by domain logic when entity state changes.
    /// </summary>
    public DateTime? UpdatedAt { get; protected set; }

    protected EntityBase()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    protected EntityBase(Guid id, DateTime createdAt, DateTime? updatedAt = null)
    {
        Id = id;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>
    /// Equality comparison based on entity identity (Id), not reference equality.
    /// This follows DDD principles where two entities with the same Id are considered equal.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not EntityBase other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(EntityBase? left, EntityBase? right)
    {
        if (left is null && right is null)
            return true;
        if (left is null || right is null)
            return false;
        return left.Equals(right);
    }

    public static bool operator !=(EntityBase? left, EntityBase? right) => !(left == right);
}

