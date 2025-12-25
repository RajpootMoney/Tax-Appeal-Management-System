using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;
using Xunit;

namespace TaxAppealPlatform.Tests.Domain;

/// <summary>
/// Unit tests for Property domain entity.
/// </summary>
public class PropertyTests
{
    [Fact]
    public void ChangeOwner_WhenValidCustomerId_ShouldUpdateCustomerId()
    {
        // Arrange
        var originalCustomerId = Guid.NewGuid();
        var newCustomerId = Guid.NewGuid();
        var address = new Address("123 Main St", "New York", "NY", "10001");
        var property = new Property(
            originalCustomerId,
            address,
            "Residential",
            new Money(200000m),
            new Money(5000m));

        // Act
        property.ChangeOwner(newCustomerId);

        // Assert
        Assert.Equal(newCustomerId, property.CustomerId);
    }

    [Fact]
    public void ChangeOwner_WhenSameCustomerId_ShouldThrowException()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var address = new Address("123 Main St", "New York", "NY", "10001");
        var property = new Property(
            customerId,
            address,
            "Residential",
            new Money(200000m),
            new Money(5000m));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => property.ChangeOwner(customerId));
    }

    [Fact]
    public void CalculateTaxRate_WhenAssessedValueIsZero_ShouldReturnZero()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var address = new Address("123 Main St", "New York", "NY", "10001");
        var property = new Property(
            customerId,
            address,
            "Residential",
            new Money(0m),
            new Money(0m));

        // Act
        var taxRate = property.CalculateTaxRate();

        // Assert
        Assert.Equal(0m, taxRate);
    }

    [Fact]
    public void CalculateTaxRate_WhenValidValues_ShouldReturnCorrectRate()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var address = new Address("123 Main St", "New York", "NY", "10001");
        var assessedValue = 200000m;
        var taxAmount = 5000m;
        var property = new Property(
            customerId,
            address,
            "Residential",
            new Money(assessedValue),
            new Money(taxAmount));

        // Act
        var taxRate = property.CalculateTaxRate();

        // Assert
        var expectedRate = (taxAmount / assessedValue) * 100;
        Assert.Equal(expectedRate, taxRate);
    }
}

