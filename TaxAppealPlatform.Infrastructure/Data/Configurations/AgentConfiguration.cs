using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for Agent entity.
/// This entity has NO foreign key relationships configured here.
/// All relationships are configured from the dependent entities (TaxAppeal).
/// </summary>
public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("Agents");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(a => a.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.LicenseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(a => a.LicenseExpirationDate);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt);

        // NOTE: TaxAppeal relationship is configured in TaxAppealConfiguration
        // Do NOT configure relationships here to avoid shadow properties and conflicts
    }
}
