using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Repository interface for AuditLog entities.
/// Audit logs provide a complete history of system changes for compliance and debugging.
/// </summary>
public interface IAuditLogRepository : IRepository<AuditLog>
{
    /// <summary>
    /// Gets audit logs for a specific entity.
    /// </summary>
    Task<IEnumerable<AuditLog>> GetByEntityIdAsync(Guid entityId, string entityType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets audit logs for a specific user.
    /// </summary>
    Task<IEnumerable<AuditLog>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets audit logs within a date range with pagination.
    /// </summary>
    Task<(IEnumerable<AuditLog> Logs, int TotalCount)> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}

