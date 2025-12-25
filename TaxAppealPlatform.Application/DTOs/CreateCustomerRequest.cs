namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Request DTO for creating a new customer.
/// </summary>
public class CreateCustomerRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public AddressDto MailingAddress { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string? TaxId { get; set; }
}

