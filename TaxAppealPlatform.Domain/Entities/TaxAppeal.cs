using TaxAppealPlatform.Domain.Common;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Domain.Entities;

/// <summary>
/// Represents a tax appeal filed for a property.
/// Tax appeals go through various statuses and can result in tax savings.
/// 
/// Domain invariants:
/// - Appeal must be associated with a property and an agent
/// - Appeal must have a tax year
/// - Appeal status transitions must follow business rules
/// - Estimated savings must be calculated based on domain logic
/// </summary>
public class TaxAppeal : EntityBase
{
    public Guid PropertyId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid AgentId { get; private set; }
    public int TaxYear { get; private set; }
    public AppealStatus Status { get; private set; }
    public Money OriginalTaxAmount { get; private set; }
    public Money? AppealedTaxAmount { get; private set; }
    public Money? FinalTaxAmount { get; private set; }
    public DateTime? FiledDate { get; private set; }
    public DateTime? HearingDate { get; private set; }
    public DateTime? DecisionDate { get; private set; }
    public string? DecisionNotes { get; private set; }
    public string? AppealReason { get; private set; }

    // Navigation properties
    public Property Property { get; private set; } = null!; // EF Core navigation
    public Customer Customer { get; private set; } = null!; // EF Core navigation
    public Agent Agent { get; private set; } = null!; // EF Core navigation

    private readonly List<AppealDocument> _documents = new();
    public IReadOnlyCollection<AppealDocument> Documents => _documents.AsReadOnly();

    // Domain events - raised when important things happen
    private readonly List<DomainEvent> _domainEvents = new();
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // Private constructor for EF Core
    private TaxAppeal() { }

    public TaxAppeal(Guid propertyId, Guid customerId, Guid agentId, int taxYear, Money originalTaxAmount, string? appealReason = null)
    {
        if (propertyId == Guid.Empty)
            throw new ArgumentException("Property ID is required.", nameof(propertyId));
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.", nameof(customerId));
        if (agentId == Guid.Empty)
            throw new ArgumentException("Agent ID is required.", nameof(agentId));
        if (taxYear < 2000 || taxYear > DateTime.UtcNow.Year + 1)
            throw new ArgumentException("Tax year must be valid.", nameof(taxYear));
        if (originalTaxAmount == null)
            throw new ArgumentNullException(nameof(originalTaxAmount));

        PropertyId = propertyId;
        CustomerId = customerId;
        AgentId = agentId;
        TaxYear = taxYear;
        Status = AppealStatus.Draft;
        OriginalTaxAmount = originalTaxAmount;
        AppealReason = appealReason;
    }

    /// <summary>
    /// Files the appeal, transitioning it from Draft to Filed status.
    /// Business rule: Only Draft appeals can be filed.
    /// This method encapsulates the state transition logic.
    /// </summary>
    public void File()
    {
        if (Status != AppealStatus.Draft)
            throw new InvalidOperationException($"Cannot file appeal in {Status} status. Only Draft appeals can be filed.");

        Status = AppealStatus.Filed;
        FiledDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        // Raise domain event - other parts of the system can react (e.g., send notification, create audit log)
        _domainEvents.Add(new TaxAppealFiledEvent(Id, PropertyId, CustomerId, AgentId, TaxYear));
    }

    /// <summary>
    /// Sets the appealed tax amount (what the customer/agent believes the tax should be).
    /// Business rule: Can only be set when appeal is in Draft or Filed status.
    /// </summary>
    public void SetAppealedTaxAmount(Money appealedAmount)
    {
        if (appealedAmount == null)
            throw new ArgumentNullException(nameof(appealedAmount));
        if (Status == AppealStatus.Closed || Status == AppealStatus.Withdrawn)
            throw new InvalidOperationException($"Cannot modify appealed amount when appeal is {Status}.");

        AppealedTaxAmount = appealedAmount;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Schedules a hearing for the appeal.
    /// Business rule: Only Filed appeals can have hearings scheduled.
    /// </summary>
    public void ScheduleHearing(DateTime hearingDate)
    {
        if (Status != AppealStatus.Filed)
            throw new InvalidOperationException($"Cannot schedule hearing for appeal in {Status} status.");
        if (hearingDate <= DateTime.UtcNow)
            throw new ArgumentException("Hearing date must be in the future.", nameof(hearingDate));

        HearingDate = hearingDate;
        Status = AppealStatus.HearingScheduled;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Records the decision on the appeal.
    /// Business rule: Only appeals with scheduled hearings can have decisions.
    /// </summary>
    public void RecordDecision(Money finalTaxAmount, string? decisionNotes = null)
    {
        if (Status != AppealStatus.HearingScheduled && Status != AppealStatus.UnderReview)
            throw new InvalidOperationException($"Cannot record decision for appeal in {Status} status.");
        if (finalTaxAmount == null)
            throw new ArgumentNullException(nameof(finalTaxAmount));

        FinalTaxAmount = finalTaxAmount;
        DecisionNotes = decisionNotes;
        DecisionDate = DateTime.UtcNow;
        Status = AppealStatus.Closed;
        UpdatedAt = DateTime.UtcNow;

        // Raise domain event - e.g., notify customer, update cache, create audit log
        _domainEvents.Add(new TaxAppealDecidedEvent(Id, PropertyId, CustomerId, OriginalTaxAmount, FinalTaxAmount));
    }

    /// <summary>
    /// Withdraws the appeal.
    /// Business rule: Can only withdraw appeals that haven't been closed.
    /// </summary>
    public void Withdraw()
    {
        if (Status == AppealStatus.Closed)
            throw new InvalidOperationException("Cannot withdraw a closed appeal.");

        Status = AppealStatus.Withdrawn;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Calculates the estimated savings if the appeal is successful.
    /// Domain logic: savings = original tax - appealed tax (if appealed amount is set).
    /// This is a key business calculation that belongs in the domain.
    /// </summary>
    public Money? CalculateEstimatedSavings()
    {
        if (AppealedTaxAmount == null)
            return null;

        if (AppealedTaxAmount.Amount >= OriginalTaxAmount.Amount)
            return new Money(0, OriginalTaxAmount.Currency); // No savings if appealed amount is higher

        return OriginalTaxAmount - AppealedTaxAmount;
    }

    /// <summary>
    /// Calculates the actual savings after a decision has been made.
    /// Domain logic: actual savings = original tax - final tax.
    /// </summary>
    public Money? CalculateActualSavings()
    {
        if (FinalTaxAmount == null)
            return null;

        if (FinalTaxAmount.Amount >= OriginalTaxAmount.Amount)
            return new Money(0, OriginalTaxAmount.Currency);

        return OriginalTaxAmount - FinalTaxAmount;
    }

    /// <summary>
    /// Clears domain events after they've been processed.
    /// Called by infrastructure after event handlers execute.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

/// <summary>
/// Represents the status of a tax appeal.
/// Using an enum for simplicity, but in a more complex domain, this could be a state machine.
/// </summary>
public enum AppealStatus
{
    Draft = 0,
    Filed = 1,
    UnderReview = 2,
    HearingScheduled = 3,
    Closed = 4,
    Withdrawn = 5
}

/// <summary>
/// Domain event raised when a tax appeal is filed.
/// Domain events allow decoupled handling of side effects (notifications, audit logs, cache invalidation).
/// </summary>
public class TaxAppealFiledEvent : DomainEvent
{
    public Guid AppealId { get; }
    public Guid PropertyId { get; }
    public Guid CustomerId { get; }
    public Guid AgentId { get; }
    public int TaxYear { get; }

    public TaxAppealFiledEvent(Guid appealId, Guid propertyId, Guid customerId, Guid agentId, int taxYear)
    {
        AppealId = appealId;
        PropertyId = propertyId;
        CustomerId = customerId;
        AgentId = agentId;
        TaxYear = taxYear;
    }
}

/// <summary>
/// Domain event raised when a tax appeal decision is made.
/// </summary>
public class TaxAppealDecidedEvent : DomainEvent
{
    public Guid AppealId { get; }
    public Guid PropertyId { get; }
    public Guid CustomerId { get; }
    public Money OriginalTaxAmount { get; }
    public Money FinalTaxAmount { get; }

    public TaxAppealDecidedEvent(Guid appealId, Guid propertyId, Guid customerId, Money originalTaxAmount, Money finalTaxAmount)
    {
        AppealId = appealId;
        PropertyId = propertyId;
        CustomerId = customerId;
        OriginalTaxAmount = originalTaxAmount;
        FinalTaxAmount = finalTaxAmount;
    }
}

