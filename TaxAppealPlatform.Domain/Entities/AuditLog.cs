using TaxAppealPlatform.Domain.Common;

namespace TaxAppealPlatform.Domain.Entities;

/// <summary>
/// Represents an audit log entry for tracking changes and important actions in the system.
/// Audit logs provide a complete history of who did what and when.
/// 
/// Domain invariants:
/// - Audit log must have an action type and entity information
/// - User information (who performed the action) must be tracked
/// - Timestamp is automatically set
/// </summary>
public class AuditLog : EntityBase
{
    public string ActionType { get; private set; } // Created, Updated, Deleted, Filed, etc.
    public string EntityType { get; private set; } // TaxAppeal, Property, Customer, etc.
    public Guid EntityId { get; private set; }
    public string? UserId { get; private set; } // ASP.NET Identity user ID
    public string? UserName { get; private set; }
    public string? Changes { get; private set; } // JSON or description of what changed
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }

    // Private constructor for EF Core
    private AuditLog() { }

    public AuditLog(string actionType, string entityType, Guid entityId, string? userId = null, string? userName = null, string? changes = null, string? ipAddress = null, string? userAgent = null)
    {
        if (string.IsNullOrWhiteSpace(actionType))
            throw new ArgumentException("Action type is required.", nameof(actionType));
        if (string.IsNullOrWhiteSpace(entityType))
            throw new ArgumentException("Entity type is required.", nameof(entityType));
        if (entityId == Guid.Empty)
            throw new ArgumentException("Entity ID is required.", nameof(entityId));

        ActionType = actionType;
        EntityType = entityType;
        EntityId = entityId;
        UserId = userId;
        UserName = userName;
        Changes = changes;
        IpAddress = ipAddress;
        UserAgent = userAgent;
    }
}

