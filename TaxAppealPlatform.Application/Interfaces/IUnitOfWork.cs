namespace TaxAppealPlatform.Application.Interfaces;

/// <summary>
/// Unit of Work pattern interface.
/// Ensures that all repository operations within a single business transaction
/// are committed atomically. This is critical for maintaining data consistency.
/// 
/// In Clean Architecture, the Unit of Work interface is defined in Application,
/// but the implementation (typically wrapping EF Core DbContext) lives in Infrastructure.
/// 
/// Transaction boundaries: Application use cases control when to begin/commit transactions,
/// but the actual transaction management is handled by Infrastructure (EF Core).
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Saves all changes made in this unit of work to the database.
    /// This is where the actual database transaction is committed.
    /// Returns the number of entities written to the database.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a database transaction explicitly.
    /// Useful when you need explicit transaction control (e.g., distributed transactions).
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

