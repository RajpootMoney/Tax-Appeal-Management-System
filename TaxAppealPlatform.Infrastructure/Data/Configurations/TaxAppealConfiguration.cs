using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for TaxAppeal entity.
/// This is the ONLY place where TaxAppeal relationships are configured.
/// </summary>
public class TaxAppealConfiguration : IEntityTypeConfiguration<TaxAppeal>
{
    public void Configure(EntityTypeBuilder<TaxAppeal> builder)
    {
        builder.ToTable("TaxAppeals");

        builder.HasKey(a => a.Id);

        // Configure all NON-foreign-key properties first
        builder.Property(a => a.TaxYear)
            .IsRequired();

        // Configure enum conversion
        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion(new EnumToStringConverter<AppealStatus>())
            .HasMaxLength(50);

        builder.Property(a => a.AppealReason)
            .HasMaxLength(1000);

        builder.Property(a => a.DecisionNotes)
            .HasMaxLength(2000);

        builder.Property(a => a.FiledDate);
        builder.Property(a => a.HearingDate);
        builder.Property(a => a.DecisionDate);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt);

        // Configure Money value objects
        builder.OwnsOne(a => a.OriginalTaxAmount, money =>
        {
            money.Property(m => m.Amount)
                .IsRequired()
                .HasPrecision(18, 2)
                .HasColumnName("OriginalTaxAmount");

            money.Property(m => m.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("OriginalTaxAmountCurrency");
        });

        builder.Navigation(a => a.OriginalTaxAmount).IsRequired();

        builder.OwnsOne(a => a.AppealedTaxAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasPrecision(18, 2)
                .HasColumnName("AppealedTaxAmount");

            money.Property(m => m.Currency)
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("AppealedTaxAmountCurrency");
        });

        builder.OwnsOne(a => a.FinalTaxAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasPrecision(18, 2)
                .HasColumnName("FinalTaxAmount");

            money.Property(m => m.Currency)
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("FinalTaxAmountCurrency");
        });

        // Configure relationships - configure foreign keys as part of relationships
        // DO NOT configure PropertyId, CustomerId, AgentId as separate properties
        // They will be created automatically by the relationship configuration

        // -------- relationships (explicit) --------

        // Property relationship
        builder.HasOne(a => a.Property)              // use navigation
               .WithMany(p => p.Appeals)         // inverse collection on Property
               .HasForeignKey(a => a.PropertyId)    // explicit FK property
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired();

        // Customer relationship
        builder.HasOne(a => a.Customer)
               .WithMany(c => c.Appeals)
               .HasForeignKey(a => a.CustomerId)
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired();

        // Agent relationship
        builder.HasOne(a => a.Agent)
               .WithMany(ar => ar.Appeals)
               .HasForeignKey(a => a.AgentId)
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired();

        // Documents
        builder.HasMany(a => a.Documents)
               .WithOne(d => d.Appeal)           // make sure AppealDocument has `public TaxAppeal? TaxAppeal { get; set; }`
               .HasForeignKey(d => d.AppealId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
