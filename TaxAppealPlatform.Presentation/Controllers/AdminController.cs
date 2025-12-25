using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Infrastructure.Data;
using TaxAppealPlatform.Infrastructure.Identity.Authorization;

namespace TaxAppealPlatform.Presentation.Controllers;

/// <summary>
/// Admin controller for database management operations.
/// </summary>
[Authorize(Policy = Policies.AdminOnly)]
[Route("Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        ApplicationDbContext context,
        ILogger<AdminController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET: Admin/Index
    /// Admin dashboard.
    /// </summary>
    [HttpGet("")]
    [HttpGet("Index")]
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Check database schema for shadow properties (foreign keys ending with "1").
    /// </summary>
    [HttpGet("CheckSchema")]
    public async Task<IActionResult> CheckSchema()
    {
        try
        {
            var schemaInfo = new
            {
                taxAppealsColumns = await GetTableColumns("TaxAppeals"),
                propertiesColumns = await GetTableColumns("Properties"),
                appealDocumentsColumns = await GetTableColumns("AppealDocuments"),
                hasShadowProperties = false,
                shadowProperties = new List<string>()
            };

            // Check for shadow properties (columns ending with "1")
            var allColumns = schemaInfo.taxAppealsColumns
                .Concat(schemaInfo.propertiesColumns)
                .Concat(schemaInfo.appealDocumentsColumns)
                .ToList();

            var shadowProps = allColumns.Where(c => c.EndsWith("Id1")).ToList();
            
            schemaInfo = new
            {
                taxAppealsColumns = schemaInfo.taxAppealsColumns,
                propertiesColumns = schemaInfo.propertiesColumns,
                appealDocumentsColumns = schemaInfo.appealDocumentsColumns,
                hasShadowProperties = shadowProps.Any(),
                shadowProperties = shadowProps
            };

            _logger.LogInformation("Schema check completed. Shadow properties found: {Count}", shadowProps.Count);
            
            return Json(schemaInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking database schema");
            return Json(new { error = ex.Message });
        }
    }

    private async Task<List<string>> GetTableColumns(string tableName)
    {
        var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();
        
        try
        {
            var command = connection.CreateCommand();
            command.CommandText = $"PRAGMA table_info({tableName})";
            
            var columns = new List<string>();
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var columnName = reader.GetString(1); // Column name is at index 1
                    columns.Add(columnName);
                }
            }
            
            return columns;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    /// <summary>
    /// Manually trigger database seeding.
    /// </summary>
    [HttpPost("SeedDatabase")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeedDatabase()
    {
        try
        {
            _logger.LogInformation("Manual database seeding requested by admin");
            
            // Check if database already has data
            var hasData = await _context.Agents.AnyAsync() || 
                        await _context.Customers.AnyAsync() || 
                        await _context.TaxAppeals.AnyAsync();

            if (hasData)
            {
                _logger.LogWarning("Database seeding skipped - database already contains data");
                return Json(new { 
                    success = false, 
                    message = "Database already contains data. Seeding skipped." 
                });
            }

            _logger.LogInformation("Starting database seeding process...");
            var seeder = new TaxAppealPlatform.Infrastructure.Data.DatabaseSeeder(_context);
            await seeder.SeedAsync();

            var stats = new
            {
                agents = await _context.Agents.CountAsync(),
                customers = await _context.Customers.CountAsync(),
                properties = await _context.Properties.CountAsync(),
                appeals = await _context.TaxAppeals.CountAsync(),
                documents = await _context.AppealDocuments.CountAsync(),
                auditLogs = await _context.AuditLogs.CountAsync()
            };

            _logger.LogInformation("Database seeded successfully. Stats: {@Stats}", stats);

            return Json(new { 
                success = true, 
                message = "Database seeded successfully!",
                data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding database: {Error}", ex.Message);
            return Json(new { 
                success = false, 
                message = $"Error seeding database: {ex.Message}",
                error = ex.ToString()
            });
        }
    }

    /// <summary>
    /// Drop and recreate database (DANGEROUS - use with caution).
    /// This will fix foreign key issues by recreating the schema correctly.
    /// </summary>
    [HttpPost("RecreateDatabase")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecreateDatabase()
    {
        try
        {
            _logger.LogWarning("Database recreation requested by admin");
            
            // Drop the database
            await _context.Database.EnsureDeletedAsync();
            _logger.LogInformation("Database deleted successfully");
            
            // Recreate it with migrations
            await _context.Database.MigrateAsync();
            _logger.LogInformation("Database recreated and migrations applied successfully");
            
            _logger.LogInformation("Database recreated successfully");
            
            return Json(new { 
                success = true, 
                message = "Database recreated successfully with correct schema. You can now seed it." 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recreating database: {Error}", ex.Message);
            return Json(new { 
                success = false, 
                message = $"Error recreating database: {ex.Message}",
                error = ex.ToString()
            });
        }
    }

    /// <summary>
    /// Get database statistics.
    /// </summary>
    [HttpGet("DatabaseStats")]
    public async Task<IActionResult> DatabaseStats()
    {
        try
        {
            var stats = new
            {
                agents = await _context.Agents.CountAsync(),
                customers = await _context.Customers.CountAsync(),
                properties = await _context.Properties.CountAsync(),
                appeals = await _context.TaxAppeals.CountAsync(),
                documents = await _context.AppealDocuments.CountAsync(),
                auditLogs = await _context.AuditLogs.CountAsync()
            };

            _logger.LogDebug("Database stats retrieved: {@Stats}", stats);
            return Json(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting database stats");
            return Json(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get detailed seeding status for all tables.
    /// </summary>
    [HttpGet("SeedingStatus")]
    public async Task<IActionResult> SeedingStatus()
    {
        try
        {
            var status = new
            {
                agents = new
                {
                    count = await _context.Agents.CountAsync(),
                    expected = 50,
                    status = await _context.Agents.CountAsync() >= 50 ? "Complete" : "Incomplete"
                },
                customers = new
                {
                    count = await _context.Customers.CountAsync(),
                    expected = 5000,
                    status = await _context.Customers.CountAsync() >= 5000 ? "Complete" : "Incomplete"
                },
                properties = new
                {
                    count = await _context.Properties.CountAsync(),
                    expected = 10000,
                    status = await _context.Properties.CountAsync() >= 10000 ? "Complete" : "Incomplete"
                },
                appeals = new
                {
                    count = await _context.TaxAppeals.CountAsync(),
                    expected = 8000,
                    status = await _context.TaxAppeals.CountAsync() >= 8000 ? "Complete" : "Incomplete"
                },
                documents = new
                {
                    count = await _context.AppealDocuments.CountAsync(),
                    expected = 2000,
                    status = await _context.AppealDocuments.CountAsync() >= 2000 ? "Complete" : "Incomplete"
                },
                auditLogs = new
                {
                    count = await _context.AuditLogs.CountAsync(),
                    expected = 5000,
                    status = await _context.AuditLogs.CountAsync() >= 5000 ? "Complete" : "Incomplete"
                }
            };

            return Json(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seeding status");
            return Json(new { error = ex.Message });
        }
    }
}
