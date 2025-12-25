namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Query DTO for getting agent dashboard data.
/// Following CQRS pattern: queries are read-only operations that return data.
/// </summary>
public class GetAgentDashboardQuery
{
    public Guid AgentId { get; set; }
    public int? Year { get; set; } // Optional filter by year
}

/// <summary>
/// Response DTO for agent dashboard.
/// Contains aggregated statistics and recent appeals for the agent.
/// </summary>
public class AgentDashboardDto
{
    public AgentDto Agent { get; set; } = null!;
    public int TotalAppeals { get; set; }
    public int FiledAppeals { get; set; }
    public int ClosedAppeals { get; set; }
    public decimal TotalSavings { get; set; }
    public IEnumerable<TaxAppealDto> RecentAppeals { get; set; } = Enumerable.Empty<TaxAppealDto>();
    public IEnumerable<TaxAppealDto> UpcomingHearings { get; set; } = Enumerable.Empty<TaxAppealDto>();
}

