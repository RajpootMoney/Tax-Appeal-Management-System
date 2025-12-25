namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Request DTO for filing a tax appeal.
/// Contains all data needed to create and file a new tax appeal.
/// Validation rules are enforced by FluentValidation validators.
/// </summary>
public class FileTaxAppealRequest
{
    public Guid PropertyId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AgentId { get; set; }
    public int TaxYear { get; set; }
    public decimal OriginalTaxAmount { get; set; }
    public decimal? AppealedTaxAmount { get; set; }
    public string? AppealReason { get; set; }
}

