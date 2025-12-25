using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Infrastructure.Data;

namespace TaxAppealPlatform.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Property entities.
/// </summary>
public class PropertyRepository : Repository<Property>, IPropertyRepository
{
    public PropertyRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Property>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.CustomerId == customerId)
            .OrderBy(p => p.PropertyAddress.City)
            .ThenBy(p => p.PropertyAddress.Street)
            .ToListAsync(cancellationToken);
    }

    public async Task<Property?> GetByParcelNumberAsync(string parcelNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ParcelNumber == parcelNumber, cancellationToken);
    }

    public async Task<(IEnumerable<Property> Properties, int TotalCount)> SearchByAddressAsync(
        string searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(p => p.PropertyAddress.Street.Contains(searchTerm) ||
                       p.PropertyAddress.City.Contains(searchTerm) ||
                       p.PropertyAddress.ZipCode.Contains(searchTerm));

        var totalCount = await query.CountAsync(cancellationToken);

        var properties = await query
            .OrderBy(p => p.PropertyAddress.City)
            .ThenBy(p => p.PropertyAddress.Street)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (properties, totalCount);
    }
}

