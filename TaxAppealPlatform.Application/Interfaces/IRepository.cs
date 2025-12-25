using TaxAppealPlatform.Domain.Common;

namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Generic repository interface following Repository pattern.
/// In Clean Architecture, repository interfaces are defined in the Application layer,
/// but implementations live in Infrastructure. This allows Application to depend on
/// abstractions, not concrete implementations.
/// 
/// The generic repository provides basic CRUD operations. Specific repositories
/// (IAgentRepository, ITaxAppealRepository) extend this with domain-specific queries.
/// </summary>
public interface IRepository<T> where T : EntityBase
{
    /// <summary>
    /// Gets an entity by its ID.
    /// Returns null if not found (following nullable reference type patterns).
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all entities (use with caution - prefer paginated queries).
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new entity to the repository.
    /// Note: In EF Core, this doesn't save to database until SaveChangesAsync is called.
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity.
    /// In EF Core, this marks the entity as modified.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Removes an entity from the repository.
    /// </summary>
    void Remove(T entity);

    /// <summary>
    /// Checks if an entity with the given ID exists.
    /// Useful for validation before operations.
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

