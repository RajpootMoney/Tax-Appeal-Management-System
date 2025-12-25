using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Infrastructure.Data;

namespace TaxAppealPlatform.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Agent entities.
/// Provides domain-specific queries using EF Core.
/// 
/// Performance: Uses AsNoTracking() for read-only queries to improve performance.
/// </summary>
public class AgentRepository : Repository<Agent>, IAgentRepository
{
    public AgentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Agent?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.LicenseNumber == licenseNumber, cancellationToken);
    }

    public async Task<IEnumerable<Agent>> GetActiveAgentsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Agent>> GetAgentsWithExpiredLicensesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.LicenseExpirationDate.HasValue && a.LicenseExpirationDate.Value < now)
            .ToListAsync(cancellationToken);
    }

    public async Task<Agent?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Email == email, cancellationToken);
    }
}

