using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Repository interface for Customer entities.
/// Provides domain-specific queries for customer operations.
/// </summary>
public interface ICustomerRepository : IRepository<Customer>
{
    /// <summary>
    /// Gets a customer by email address.
    /// </summary>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches customers by name (first or last name).
    /// Returns paginated results for performance.
    /// </summary>
    Task<(IEnumerable<Customer> Customers, int TotalCount)> SearchByNameAsync(
        string searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all customers with their properties loaded.
    /// Use with caution - prefer specific queries to avoid N+1 problems.
    /// </summary>
    Task<IEnumerable<Customer>> GetAllWithPropertiesAsync(CancellationToken cancellationToken = default);
}

