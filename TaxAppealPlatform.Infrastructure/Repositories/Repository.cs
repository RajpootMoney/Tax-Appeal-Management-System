using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Domain.Common;
using TaxAppealPlatform.Infrastructure.Data;

namespace TaxAppealPlatform.Infrastructure.Repositories;

/// <summary>
/// Generic repository implementation using EF Core.
/// This is the base repository that provides common CRUD operations.
/// 
/// Clean Architecture: This implementation lives in Infrastructure layer,
/// but implements interfaces defined in Application layer.
/// 
/// Performance considerations:
/// - Uses AsNoTracking() for read operations when appropriate (handled by specific repositories)
/// - Uses async/await for all I/O operations
/// - Implements proper cancellation token support
/// </summary>
public class Repository<T> : IRepository<T> where T : EntityBase
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
    }
}

