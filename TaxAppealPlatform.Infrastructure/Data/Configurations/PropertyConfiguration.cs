using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for Property entity.
/// This is the ONLY place where Property relationships are configured.
/// </summary>
public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("Properties");

        builder.HasKey(p => p.Id);

        // Configure all NON-foreign-key properties first
        builder.Property(p => p.PropertyType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.YearBuilt);

        builder.Property(p => p.SquareFootage)
            .HasPrecision(18, 2);

        builder.Property(p => p.ParcelNumber)
            .HasMaxLength(50);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        // Configure Address value object
        builder.OwnsOne(p => p.PropertyAddress, address =>
        {
            address.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("PropertyStreet");

            address.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("PropertyCity");

            address.Property(a => a.State)
                .IsRequired()
                .HasMaxLength(2)
                .HasColumnName("PropertyState");

            address.Property(a => a.ZipCode)
                .IsRequired()
                .HasMaxLength(10)
                .HasColumnName("PropertyZipCode");

            address.Property(a => a.UnitNumber)
                .HasMaxLength(20)
                .HasColumnName("PropertyUnitNumber");
        });

        // Configure Money value objects
        builder.OwnsOne(p => p.AssessedValue, money =>
        {
            money.Property(m => m.Amount)
                .IsRequired()
                .HasPrecision(18, 2)
                .HasColumnName("AssessedValue");

            money.Property(m => m.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("AssessedValueCurrency");
        });

        builder.Navigation(p => p.AssessedValue).IsRequired();

        builder.OwnsOne(p => p.CurrentTaxAmount, money =>
        {
            money.Property(m => m.Amount)
                .IsRequired()
                .HasPrecision(18, 2)
                .HasColumnName("CurrentTaxAmount");

            money.Property(m => m.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD")
                .HasColumnName("CurrentTaxAmountCurrency");
        });

        builder.Navigation(p => p.CurrentTaxAmount).IsRequired();

        // Configure relationship to Customer - configure foreign key as part of relationship
        // DO NOT configure CustomerId as a separate property
        //builder.HasOne<Customer>()
        //    .WithMany()
        //    .HasForeignKey(p => p.CustomerId)
        //    .OnDelete(DeleteBehavior.Restrict)
        //    .IsRequired();
        builder.HasOne(p => p.Customer)           // explicitly use navigation
       .WithMany(c => c.Properties)       // use inverse navigation (best to add on Customer)
       .HasForeignKey(p => p.CustomerId)  // explicitly map FK property
       .OnDelete(DeleteBehavior.Restrict)
       .IsRequired();

        // NOTE: TaxAppeal relationship is configured in TaxAppealConfiguration
        // Do NOT configure it here to avoid conflicts
    }
}
