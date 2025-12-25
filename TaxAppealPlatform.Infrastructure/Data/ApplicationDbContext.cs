using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.Common;
using TaxAppealPlatform.Infrastructure.Data.Configurations;
using TaxAppealPlatform.Infrastructure.Identity;

namespace TaxAppealPlatform.Infrastructure.Data;

/// <summary>
/// EF Core DbContext for the application.
/// This is the only place in the codebase where EF Core is used.
/// 
/// Clean Architecture principle: Infrastructure layer implements persistence,
/// but Application and Domain layers don't know about EF Core.
/// 
/// The DbContext is registered in the composition root (Presentation/Program.cs)
/// and injected into repositories via dependency injection.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // DbSets - these are used by repositories to query entities
    public DbSet<Agent> Agents { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<TaxAppeal> TaxAppeals { get; set; } = null!;
    public DbSet<AppealDocument> AppealDocuments { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ignore domain events - they are not entities, just domain concepts
        // Domain events are handled in-memory and don't need to be persisted
        modelBuilder.Ignore<DomainEvent>();

        // Apply entity configurations from separate configuration classes
        // This keeps the DbContext clean and follows Single Responsibility Principle
        modelBuilder.ApplyConfiguration(new AgentConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new PropertyConfiguration());
        modelBuilder.ApplyConfiguration(new TaxAppealConfiguration());
        modelBuilder.ApplyConfiguration(new AppealDocumentConfiguration());
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());

        // Configure indexes for performance
        // Indexes are infrastructure concerns, not domain concerns
        modelBuilder.Entity<Agent>()
            .HasIndex(a => a.LicenseNumber)
            .IsUnique();

        modelBuilder.Entity<Agent>()
            .HasIndex(a => a.Email);

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email);

        modelBuilder.Entity<Property>()
            .HasIndex(p => p.CustomerId);

        modelBuilder.Entity<Property>()
            .HasIndex(p => p.ParcelNumber)
            .IsUnique()
            .HasFilter("[ParcelNumber] IS NOT NULL");

        modelBuilder.Entity<TaxAppeal>()
            .HasIndex(a => a.PropertyId);

        modelBuilder.Entity<TaxAppeal>()
            .HasIndex(a => a.CustomerId);

        modelBuilder.Entity<TaxAppeal>()
            .HasIndex(a => a.AgentId);

        modelBuilder.Entity<TaxAppeal>()
            .HasIndex(a => new { a.TaxYear, a.Status });

        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => new { a.EntityType, a.EntityId });

        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => a.CreatedAt);
    }
}

