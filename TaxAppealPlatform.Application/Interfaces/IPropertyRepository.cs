using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Repository interface for Property entities.
/// </summary>
public interface IPropertyRepository : IRepository<Property>
{
    /// <summary>
    /// Gets all properties owned by a specific customer.
    /// </summary>
    Task<IEnumerable<Property>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets properties by parcel number.
    /// </summary>
    Task<Property?> GetByParcelNumberAsync(string parcelNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches properties by address.
    /// Useful for property lookup in UI.
    /// </summary>
    Task<(IEnumerable<Property> Properties, int TotalCount)> SearchByAddressAsync(
        string searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}

