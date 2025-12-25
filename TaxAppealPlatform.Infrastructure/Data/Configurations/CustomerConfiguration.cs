using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for Customer entity.
/// This entity has NO foreign key relationships configured here.
/// All relationships are configured from the dependent entities (Property, TaxAppeal).
/// </summary>
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.TaxId)
            .HasMaxLength(20);

        builder.Property(c => c.DateOfBirth);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt);

        // Configure Address value object as owned entity
        builder.OwnsOne(c => c.MailingAddress, address =>
        {
            address.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("MailingStreet");

            address.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("MailingCity");

            address.Property(a => a.State)
                .IsRequired()
                .HasMaxLength(2)
                .HasColumnName("MailingState");

            address.Property(a => a.ZipCode)
                .IsRequired()
                .HasMaxLength(10)
                .HasColumnName("MailingZipCode");

            address.Property(a => a.UnitNumber)
                .HasMaxLength(20)
                .HasColumnName("MailingUnitNumber");
        });

        // NOTE: All relationships (Property, TaxAppeal) are configured in their respective configurations
        // Do NOT configure relationships here to avoid shadow properties and conflicts
    }
}
