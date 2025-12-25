using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Infrastructure.Data;

namespace TaxAppealPlatform.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for TaxAppeal entities.
/// </summary>
public class TaxAppealRepository : Repository<TaxAppeal>, ITaxAppealRepository
{
    public TaxAppealRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TaxAppeal>> GetByPropertyIdAsync(Guid propertyId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.PropertyId == propertyId)
            .OrderByDescending(a => a.TaxYear)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaxAppeal>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.TaxYear)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaxAppeal>> GetByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.AgentId == agentId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<TaxAppeal> Appeals, int TotalCount)> GetByStatusAsync(
        AppealStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(a => a.Status == status);

        var totalCount = await query.CountAsync(cancellationToken);

        var appeals = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (appeals, totalCount);
    }

    public async Task<(IEnumerable<TaxAppeal> Appeals, int TotalCount)> GetAllWithPaginationAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);

        var appeals = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (appeals, totalCount);
    }

    public async Task<IEnumerable<TaxAppeal>> GetByTaxYearAsync(int taxYear, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.TaxYear == taxYear)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaxAppeal>> GetAppealsWithUpcomingHearingsAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.HearingDate.HasValue &&
                       a.HearingDate.Value >= fromDate &&
                       a.HearingDate.Value <= toDate)
            .OrderBy(a => a.HearingDate)
            .ToListAsync(cancellationToken);
    }
}

