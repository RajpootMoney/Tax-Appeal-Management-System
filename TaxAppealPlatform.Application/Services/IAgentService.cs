using TaxAppealPlatform.Application.DTOs;

namespace TaxAppealPlatform.Application.Services;

/// <summary>
/// Service interface for agent operations.
/// </summary>
public interface IAgentService
{
    /// <summary>
    /// Gets agent dashboard data with statistics and recent appeals.
    /// This is a read-only query operation following CQRS pattern.
    /// </summary>
    Task<AgentDashboardDto> GetAgentDashboardAsync(GetAgentDashboardQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an agent by ID.
    /// </summary>
    Task<AgentDto?> GetAgentByIdAsync(Guid agentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active agents.
    /// Useful for dropdowns in UI.
    /// </summary>
    Task<IEnumerable<AgentDto>> GetActiveAgentsAsync(CancellationToken cancellationToken = default);
}

