using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxAppealPlatform.Domain.Entities;

namespace TaxAppealPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for AppealDocument entity.
/// The relationship to TaxAppeal is configured in TaxAppealConfiguration.
/// </summary>
public class AppealDocumentConfiguration : IEntityTypeConfiguration<AppealDocument>
{
    public void Configure(EntityTypeBuilder<AppealDocument> builder)
    {
        builder.ToTable("AppealDocuments");

        builder.HasKey(d => d.Id);

        // Configure all NON-foreign-key properties
        // DO NOT configure AppealId as a property - it's configured in TaxAppealConfiguration
        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.FileType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.FileSizeBytes)
            .IsRequired();

        builder.Property(d => d.StoragePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.DocumentType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.Description)
            .HasMaxLength(1000);

        builder.Property(d => d.CreatedAt)
            .IsRequired();

        builder.Property(d => d.UpdatedAt);

        // NOTE: TaxAppeal relationship is configured in TaxAppealConfiguration
        // Do NOT configure relationships here to avoid shadow properties and conflicts
    }
}
