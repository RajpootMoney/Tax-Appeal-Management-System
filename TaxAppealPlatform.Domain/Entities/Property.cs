using TaxAppealPlatform.Domain.Common;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Domain.Entities;

/// <summary>
/// Represents a real estate property that can be subject to tax appeals.
/// Properties have assessed values, current tax amounts, and can have multiple appeals over time.
/// 
/// Domain invariants:
/// - Property must have a valid address
/// - Property must have an owner (Customer)
/// - Assessed value and current tax must be non-negative
/// - Property can have multiple appeals (one per tax year typically)
/// </summary>
public class Property : EntityBase
{
    public Guid CustomerId { get; private set; }
    public Address PropertyAddress { get; private set; }
    public string PropertyType { get; private set; } // Residential, Commercial, Industrial, etc.
    public Money AssessedValue { get; private set; }
    public Money CurrentTaxAmount { get; private set; }
    public int? YearBuilt { get; private set; }
    public decimal? SquareFootage { get; private set; }
    public string? ParcelNumber { get; private set; }

    // Navigation properties
    public Customer Customer { get; private set; } = null!; // EF Core navigation

    private readonly List<TaxAppeal> _appeals = new();
    public IReadOnlyCollection<TaxAppeal> Appeals => _appeals.AsReadOnly();

    // Private constructor for EF Core
    private Property() { }

    public Property(Guid customerId, Address propertyAddress, string propertyType, Money assessedValue, Money currentTaxAmount, int? yearBuilt = null, decimal? squareFootage = null, string? parcelNumber = null)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.", nameof(customerId));
        if (propertyAddress == null)
            throw new ArgumentNullException(nameof(propertyAddress));
        if (string.IsNullOrWhiteSpace(propertyType))
            throw new ArgumentException("Property type is required.", nameof(propertyType));
        if (assessedValue == null)
            throw new ArgumentNullException(nameof(assessedValue));
        if (currentTaxAmount == null)
            throw new ArgumentNullException(nameof(currentTaxAmount));

        CustomerId = customerId;
        PropertyAddress = propertyAddress;
        PropertyType = propertyType;
        AssessedValue = assessedValue;
        CurrentTaxAmount = currentTaxAmount;
        YearBuilt = yearBuilt;
        SquareFootage = squareFootage;
        ParcelNumber = parcelNumber;
    }

    /// <summary>
    /// Changes the owner of the property.
    /// Business rule: When ownership changes, existing appeals remain with the property,
    /// but new appeals must be filed by the new owner.
    /// This method encapsulates the domain logic for ownership transfer.
    /// </summary>
    public void ChangeOwner(Guid newCustomerId)
    {
        if (newCustomerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.", nameof(newCustomerId));
        if (newCustomerId == CustomerId)
            throw new InvalidOperationException("Property is already owned by this customer.");

        CustomerId = newCustomerId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the assessed value of the property.
    /// Business rule: Assessed value changes may trigger re-evaluation of active appeals.
    /// </summary>
    public void UpdateAssessedValue(Money newAssessedValue)
    {
        if (newAssessedValue == null)
            throw new ArgumentNullException(nameof(newAssessedValue));

        AssessedValue = newAssessedValue;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the current tax amount.
    /// This reflects the most recent tax assessment.
    /// </summary>
    public void UpdateCurrentTaxAmount(Money newTaxAmount)
    {
        if (newTaxAmount == null)
            throw new ArgumentNullException(nameof(newTaxAmount));

        CurrentTaxAmount = newTaxAmount;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Calculates the effective tax rate as a percentage.
    /// Domain logic: tax rate = (current tax / assessed value) * 100
    /// </summary>
    public decimal CalculateTaxRate()
    {
        if (AssessedValue.Amount == 0)
            return 0;
        return (CurrentTaxAmount.Amount / AssessedValue.Amount) * 100;
    }

    /// <summary>
    /// Gets the total number of appeals filed for this property.
    /// </summary>
    public int TotalAppealsCount => _appeals.Count;
}

