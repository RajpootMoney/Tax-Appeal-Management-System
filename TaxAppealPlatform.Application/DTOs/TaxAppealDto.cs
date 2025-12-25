namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Data Transfer Object for TaxAppeal.
/// </summary>
public class TaxAppealDto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public string PropertyAddress { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int TaxYear { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal OriginalTaxAmount { get; set; }
    public decimal? AppealedTaxAmount { get; set; }
    public decimal? FinalTaxAmount { get; set; }
    public decimal? EstimatedSavings { get; set; }
    public decimal? ActualSavings { get; set; }
    public DateTime? FiledDate { get; set; }
    public DateTime? HearingDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string? DecisionNotes { get; set; }
    public string? AppealReason { get; set; }
    public DateTime CreatedAt { get; set; }
}

