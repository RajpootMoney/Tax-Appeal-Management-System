namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Data Transfer Object for Customer.
/// Used when returning customer data to the presentation layer.
/// </summary>
public class CustomerDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public AddressDto MailingAddress { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public int TotalPropertiesCount { get; set; }
    public int TotalAppealsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

