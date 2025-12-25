using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Repository interface for TaxAppeal entities.
/// Provides queries specific to tax appeal business logic.
/// </summary>
public interface ITaxAppealRepository : IRepository<TaxAppeal>
{
    /// <summary>
    /// Gets all appeals for a specific property.
    /// </summary>
    Task<IEnumerable<TaxAppeal>> GetByPropertyIdAsync(Guid propertyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all appeals for a specific customer.
    /// </summary>
    Task<IEnumerable<TaxAppeal>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all appeals handled by a specific agent.
    /// </summary>
    Task<IEnumerable<TaxAppeal>> GetByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets appeals by status with pagination.
    /// </summary>
    Task<(IEnumerable<TaxAppeal> Appeals, int TotalCount)> GetByStatusAsync(
        AppealStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all appeals with pagination (regardless of status).
    /// </summary>
    Task<(IEnumerable<TaxAppeal> Appeals, int TotalCount)> GetAllWithPaginationAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets appeals by tax year.
    /// </summary>
    Task<IEnumerable<TaxAppeal>> GetByTaxYearAsync(int taxYear, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets appeals with upcoming hearings.
    /// Useful for agent dashboards and notifications.
    /// </summary>
    Task<IEnumerable<TaxAppeal>> GetAppealsWithUpcomingHearingsAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default);
}

