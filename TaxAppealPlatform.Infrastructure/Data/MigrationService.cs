using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TaxAppealPlatform.Infrastructure.Data;

namespace TaxAppealPlatform.Infrastructure.Data;

/// <summary>
/// Service for automatically applying database migrations on application startup.
/// This ensures the database is always up-to-date without manual intervention.
/// </summary>
public class MigrationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MigrationService> _logger;
    private readonly IConfiguration _configuration;

    public MigrationService(
        ApplicationDbContext context,
        ILogger<MigrationService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Applies pending migrations to the database.
    /// </summary>
    public async Task ApplyMigrationsAsync()
    {
        try
        {
            _logger.LogInformation("Checking for pending database migrations...");
            
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
            var pendingMigrationsList = pendingMigrations.ToList();
            
            if (pendingMigrationsList.Any())
            {
                _logger.LogInformation($"Found {pendingMigrationsList.Count} pending migration(s): {string.Join(", ", pendingMigrationsList)}");
                _logger.LogInformation("Applying migrations...");
                
                await _context.Database.MigrateAsync();
                
                _logger.LogInformation("Database migrations applied successfully.");
            }
            else
            {
                _logger.LogInformation("Database is up-to-date. No pending migrations.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while applying database migrations.");
            
            // In production, you might want to throw here to prevent the app from starting
            // with an outdated database schema
            var shouldThrowOnMigrationError = _configuration.GetValue<bool>("Database:ThrowOnMigrationError", false);
            if (shouldThrowOnMigrationError)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Ensures the database is created (for initial setup).
    /// </summary>
    public async Task EnsureDatabaseCreatedAsync()
    {
        try
        {
            _logger.LogInformation("Ensuring database exists...");
            
            var canConnect = await _context.Database.CanConnectAsync();
            if (!canConnect)
            {
                _logger.LogInformation("Database does not exist. Creating database...");
                await _context.Database.EnsureCreatedAsync();
                _logger.LogInformation("Database created successfully.");
            }
            else
            {
                _logger.LogInformation("Database already exists.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while ensuring database exists.");
            throw;
        }
    }
}

