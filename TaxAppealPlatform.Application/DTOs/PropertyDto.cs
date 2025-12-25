namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Data Transfer Object for Property.
/// </summary>
public class PropertyDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public AddressDto PropertyAddress { get; set; } = null!;
    public string PropertyType { get; set; } = string.Empty;
    public decimal AssessedValue { get; set; }
    public decimal CurrentTaxAmount { get; set; }
    public decimal TaxRate { get; set; }
    public int? YearBuilt { get; set; }
    public decimal? SquareFootage { get; set; }
    public string? ParcelNumber { get; set; }
    public int TotalAppealsCount { get; set; }
}

