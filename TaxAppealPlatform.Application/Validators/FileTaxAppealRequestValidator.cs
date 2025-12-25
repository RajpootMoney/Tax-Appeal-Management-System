using FluentValidation;
using TaxAppealPlatform.Application.DTOs;

namespace TaxAppealPlatform.Application.Validators;

/// <summary>
/// FluentValidation validator for FileTaxAppealRequest.
/// Validation logic lives in Application layer, not in Domain entities or Presentation.
/// This follows Single Responsibility Principle: validators handle input validation,
/// while domain entities handle business rule validation.
/// </summary>
public class FileTaxAppealRequestValidator : AbstractValidator<FileTaxAppealRequest>
{
    public FileTaxAppealRequestValidator()
    {
        RuleFor(x => x.PropertyId)
            .NotEmpty().WithMessage("Property ID is required.");

        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Customer ID is required.");

        RuleFor(x => x.AgentId)
            .NotEmpty().WithMessage("Agent ID is required.");

        RuleFor(x => x.TaxYear)
            .GreaterThan(2000).WithMessage("Tax year must be after 2000.")
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 1).WithMessage("Tax year cannot be in the far future.");

        RuleFor(x => x.OriginalTaxAmount)
            .GreaterThan(0).WithMessage("Original tax amount must be greater than zero.");

        RuleFor(x => x.AppealedTaxAmount)
            .GreaterThan(0).WithMessage("Appealed tax amount must be greater than zero.")
            .When(x => x.AppealedTaxAmount.HasValue);

        // Business rule: Appealed amount should typically be less than original
        RuleFor(x => x.AppealedTaxAmount)
            .LessThan(x => x.OriginalTaxAmount)
            .WithMessage("Appealed tax amount should be less than original tax amount.")
            .When(x => x.AppealedTaxAmount.HasValue);
    }
}

