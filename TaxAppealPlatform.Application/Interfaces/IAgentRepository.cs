using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Repository interface for Agent entities.
/// Extends IRepository with domain-specific queries for agents.
/// 
/// In Clean Architecture, this interface is defined in Application layer,
/// but the implementation (using EF Core) lives in Infrastructure.
/// This separation allows Application to remain independent of persistence details.
/// </summary>
public interface IAgentRepository : IRepository<Agent>
{
    /// <summary>
    /// Gets an agent by their license number.
    /// Business rule: License numbers must be unique (enforced by repository implementation).
    /// </summary>
    Task<Agent?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active agents.
    /// Useful for dropdowns and agent selection in UI.
    /// </summary>
    Task<IEnumerable<Agent>> GetActiveAgentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets agents with expired licenses.
    /// Useful for administrative notifications.
    /// </summary>
    Task<IEnumerable<Agent>> GetAgentsWithExpiredLicensesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets agents by email address.
    /// </summary>
    Task<Agent?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}

