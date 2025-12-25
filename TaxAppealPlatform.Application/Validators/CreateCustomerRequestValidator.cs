using FluentValidation;
using TaxAppealPlatform.Application.DTOs;

namespace TaxAppealPlatform.Application.Validators;

/// <summary>
/// FluentValidation validator for CreateCustomerRequest.
/// </summary>
public class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(255).WithMessage("Email cannot exceed 255 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters.");

        RuleFor(x => x.MailingAddress)
            .NotNull().WithMessage("Mailing address is required.");

        RuleFor(x => x.MailingAddress.Street)
            .NotEmpty().WithMessage("Street address is required.")
            .When(x => x.MailingAddress != null);

        RuleFor(x => x.MailingAddress.City)
            .NotEmpty().WithMessage("City is required.")
            .When(x => x.MailingAddress != null);

        RuleFor(x => x.MailingAddress.State)
            .NotEmpty().WithMessage("State is required.")
            .Length(2).WithMessage("State must be a 2-letter code.")
            .When(x => x.MailingAddress != null);

        RuleFor(x => x.MailingAddress.ZipCode)
            .NotEmpty().WithMessage("Zip code is required.")
            .Matches(@"^\d{5}(-\d{4})?$").WithMessage("Zip code must be in format 12345 or 12345-6789.")
            .When(x => x.MailingAddress != null);
    }
}

