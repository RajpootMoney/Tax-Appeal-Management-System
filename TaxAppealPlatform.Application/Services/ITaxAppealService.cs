using TaxAppealPlatform.Application.DTOs;

namespace TaxAppealPlatform.Application.Services;

/// <summary>
/// Service interface for tax appeal operations.
/// In Clean Architecture, service interfaces are defined in Application layer.
/// Implementations can live in Application (for simple cases) or Infrastructure (for complex cases).
/// 
/// This interface defines the contract for tax appeal use cases.
/// Controllers depend on this interface, not concrete implementations.
/// </summary>
public interface ITaxAppealService
{
    /// <summary>
    /// Files a new tax appeal.
    /// This is a use case that coordinates domain logic and persistence.
    /// </summary>
    Task<TaxAppealDto> FileTaxAppealAsync(FileTaxAppealRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a tax appeal by ID.
    /// </summary>
    Task<TaxAppealDto?> GetTaxAppealByIdAsync(Guid appealId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all appeals for a specific property.
    /// </summary>
    Task<IEnumerable<TaxAppealDto>> GetAppealsByPropertyIdAsync(Guid propertyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets appeals by status with pagination.
    /// </summary>
    Task<PagedResult<TaxAppealDto>> GetAppealsByStatusAsync(
        string status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all appeals with pagination (regardless of status).
    /// </summary>
    Task<PagedResult<TaxAppealDto>> GetAllAppealsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Records a decision on an appeal.
    /// </summary>
    Task<TaxAppealDto> RecordDecisionAsync(
        Guid appealId,
        decimal finalTaxAmount,
        string? decisionNotes,
        CancellationToken cancellationToken = default);
}

