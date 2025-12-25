using AutoMapper;
using TaxAppealPlatform.Application.DTOs;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Application.Services;

/// <summary>
/// Implementation of IAgentService.
/// This service handles agent-related queries and use cases.
/// 
/// Note: For read-only queries, we typically don't need Unit of Work
/// since we're not modifying data. However, if we need to ensure consistency
/// across multiple reads, we might use a read transaction.
/// </summary>
public class AgentService : IAgentService
{
    private readonly IAgentRepository _agentRepository;
    private readonly ITaxAppealRepository _appealRepository;
    private readonly IMapper? _mapper;

    public AgentService(
        IAgentRepository agentRepository,
        ITaxAppealRepository appealRepository,
        IMapper? mapper = null)
    {
        _agentRepository = agentRepository;
        _appealRepository = appealRepository;
        _mapper = mapper;
    }

    public async Task<AgentDashboardDto> GetAgentDashboardAsync(GetAgentDashboardQuery query, CancellationToken cancellationToken = default)
    {
        var agent = await _agentRepository.GetByIdAsync(query.AgentId, cancellationToken);
        if (agent == null)
            throw new KeyNotFoundException($"Agent with ID {query.AgentId} not found.");

        // Get all appeals for this agent (may be empty)
        IEnumerable<TaxAppeal> allAppeals;
        try
        {
            allAppeals = await _appealRepository.GetByAgentIdAsync(query.AgentId, cancellationToken);
        }
        catch
        {
            allAppeals = Enumerable.Empty<TaxAppeal>();
        }

        // Filter by year if specified
        var appeals = query.Year.HasValue
            ? allAppeals.Where(a => a.TaxYear == query.Year.Value)
            : allAppeals;

        // Calculate statistics
        var totalAppeals = appeals.Count();
        var filedAppeals = appeals.Count(a => a.Status == AppealStatus.Filed || a.Status == AppealStatus.UnderReview || a.Status == AppealStatus.HearingScheduled);
        var closedAppeals = appeals.Count(a => a.Status == AppealStatus.Closed);

        // Calculate total savings (only from closed appeals with actual savings)
        var totalSavings = appeals
            .Where(a => a.Status == AppealStatus.Closed && a.FinalTaxAmount != null)
            .Select(a => a.CalculateActualSavings())
            .Where(savings => savings != null)
            .Sum(savings => savings!.Amount);

        // Get recent appeals (last 10)
        var recentAppeals = appeals
            .OrderByDescending(a => a.CreatedAt)
            .Take(10)
            .ToList();

        // Get upcoming hearings (next 30 days)
        var upcomingHearings = appeals
            .Where(a => a.HearingDate.HasValue && a.HearingDate.Value >= DateTime.UtcNow && a.HearingDate.Value <= DateTime.UtcNow.AddDays(30))
            .OrderBy(a => a.HearingDate)
            .ToList();

        // Map to DTOs
        AgentDto agentDto;
        if (_mapper != null)
        {
            agentDto = _mapper.Map<AgentDto>(agent);
        }
        else
        {
            agentDto = new AgentDto
            {
                Id = agent.Id,
                FirstName = agent.FirstName,
                LastName = agent.LastName,
                FullName = agent.FullName,
                Email = agent.Email,
                PhoneNumber = agent.PhoneNumber,
                LicenseNumber = agent.LicenseNumber,
                IsActive = agent.IsActive,
                IsLicenseValid = agent.IsLicenseValid(),
                LicenseExpirationDate = agent.LicenseExpirationDate,
                TotalAppealsCount = agent.TotalAppealsCount
            };
        }
        var recentAppealsDto = new List<TaxAppealDto>();
        var upcomingHearingsDto = new List<TaxAppealDto>();

        // Note: In a real implementation, we'd use AutoMapper with custom resolvers
        // For now, we'll create basic DTOs
        foreach (var appeal in recentAppeals)
        {
            recentAppealsDto.Add(new TaxAppealDto
            {
                Id = appeal.Id,
                TaxYear = appeal.TaxYear,
                Status = appeal.Status.ToString(),
                OriginalTaxAmount = appeal.OriginalTaxAmount.Amount,
                CreatedAt = appeal.CreatedAt
            });
        }

        foreach (var appeal in upcomingHearings)
        {
            upcomingHearingsDto.Add(new TaxAppealDto
            {
                Id = appeal.Id,
                TaxYear = appeal.TaxYear,
                Status = appeal.Status.ToString(),
                HearingDate = appeal.HearingDate,
                CreatedAt = appeal.CreatedAt
            });
        }

        return new AgentDashboardDto
        {
            Agent = agentDto,
            TotalAppeals = totalAppeals,
            FiledAppeals = filedAppeals,
            ClosedAppeals = closedAppeals,
            TotalSavings = totalSavings,
            RecentAppeals = recentAppealsDto,
            UpcomingHearings = upcomingHearingsDto
        };
    }

    public async Task<AgentDto?> GetAgentByIdAsync(Guid agentId, CancellationToken cancellationToken = default)
    {
        var agent = await _agentRepository.GetByIdAsync(agentId, cancellationToken);
        if (agent == null)
            return null;

        // Manual mapping if AutoMapper is not configured
        if (_mapper == null)
        {
            return new AgentDto
            {
                Id = agent.Id,
                FirstName = agent.FirstName,
                LastName = agent.LastName,
                FullName = agent.FullName,
                Email = agent.Email,
                PhoneNumber = agent.PhoneNumber,
                LicenseNumber = agent.LicenseNumber,
                IsActive = agent.IsActive,
                IsLicenseValid = agent.IsLicenseValid(),
                LicenseExpirationDate = agent.LicenseExpirationDate,
                TotalAppealsCount = agent.TotalAppealsCount
            };
        }

        return _mapper.Map<AgentDto>(agent);
    }

    public async Task<IEnumerable<AgentDto>> GetActiveAgentsAsync(CancellationToken cancellationToken = default)
    {
        var agents = await _agentRepository.GetActiveAgentsAsync(cancellationToken);
        
        // Manual mapping if AutoMapper is not configured
        if (_mapper == null)
        {
            return agents.Select(agent => new AgentDto
            {
                Id = agent.Id,
                FirstName = agent.FirstName,
                LastName = agent.LastName,
                FullName = agent.FullName,
                Email = agent.Email,
                PhoneNumber = agent.PhoneNumber,
                LicenseNumber = agent.LicenseNumber,
                IsActive = agent.IsActive,
                IsLicenseValid = agent.IsLicenseValid(),
                LicenseExpirationDate = agent.LicenseExpirationDate,
                TotalAppealsCount = agent.TotalAppealsCount
            });
        }

        return _mapper.Map<IEnumerable<AgentDto>>(agents);
    }
}

