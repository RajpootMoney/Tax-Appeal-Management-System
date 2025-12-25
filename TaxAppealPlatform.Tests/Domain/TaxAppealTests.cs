using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;
using Xunit;

namespace TaxAppealPlatform.Tests.Domain;

/// <summary>
/// Unit tests for TaxAppeal domain entity.
/// Tests domain invariants and business logic.
/// 
/// These tests verify that domain entities enforce business rules correctly.
/// </summary>
public class TaxAppealTests
{
    [Fact]
    public void File_WhenInDraftStatus_ShouldChangeToFiled()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var originalTax = new Money(10000m);
        var appeal = new TaxAppeal(propertyId, customerId, agentId, 2023, originalTax);

        // Act
        appeal.File();

        // Assert
        Assert.Equal(AppealStatus.Filed, appeal.Status);
        Assert.NotNull(appeal.FiledDate);
        Assert.Single(appeal.DomainEvents);
    }

    [Fact]
    public void File_WhenNotInDraftStatus_ShouldThrowException()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var originalTax = new Money(10000m);
        var appeal = new TaxAppeal(propertyId, customerId, agentId, 2023, originalTax);
        appeal.File(); // File it once

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => appeal.File());
    }

    [Fact]
    public void CalculateEstimatedSavings_WhenAppealedAmountIsSet_ShouldReturnSavings()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var originalTax = new Money(10000m);
        var appealedTax = new Money(8000m);
        var appeal = new TaxAppeal(propertyId, customerId, agentId, 2023, originalTax);
        appeal.SetAppealedTaxAmount(appealedTax);

        // Act
        var savings = appeal.CalculateEstimatedSavings();

        // Assert
        Assert.NotNull(savings);
        Assert.Equal(2000m, savings!.Amount);
    }

    [Fact]
    public void CalculateEstimatedSavings_WhenAppealedAmountNotSet_ShouldReturnNull()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var originalTax = new Money(10000m);
        var appeal = new TaxAppeal(propertyId, customerId, agentId, 2023, originalTax);

        // Act
        var savings = appeal.CalculateEstimatedSavings();

        // Assert
        Assert.Null(savings);
    }

    [Fact]
    public void SetAppealedTaxAmount_WhenAppealIsClosed_ShouldThrowException()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var originalTax = new Money(10000m);
        var appeal = new TaxAppeal(propertyId, customerId, agentId, 2023, originalTax);
        appeal.File();
        appeal.ScheduleHearing(DateTime.UtcNow.AddDays(30));
        appeal.RecordDecision(new Money(9000m), "Approved");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => appeal.SetAppealedTaxAmount(new Money(8000m)));
    }
}

