namespace TaxAppealPlatform.Domain.Common;

/// <summary>
/// Base class for domain events.
/// Domain events represent something important that happened in the domain.
/// They allow different parts of the system to react to domain changes without tight coupling.
/// 
/// In Clean Architecture, domain events are raised by entities and handled by application services
/// or infrastructure components (e.g., audit logging, cache invalidation).
/// </summary>
public abstract class DomainEvent
{
    /// <summary>
    /// When the event occurred (UTC).
    /// </summary>
    public DateTime OccurredOn { get; protected set; }

    /// <summary>
    /// Unique identifier for this event instance.
    /// Useful for deduplication and event sourcing scenarios.
    /// </summary>
    public Guid EventId { get; protected set; }

    protected DomainEvent()
    {
        OccurredOn = DateTime.UtcNow;
        EventId = Guid.NewGuid();
    }
}

