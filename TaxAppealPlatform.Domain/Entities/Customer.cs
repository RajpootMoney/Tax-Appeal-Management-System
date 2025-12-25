using TaxAppealPlatform.Domain.Common;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Domain.Entities;

/// <summary>
/// Represents a customer who owns properties and files tax appeals.
/// Customers have contact information, addresses, and a relationship with properties.
/// 
/// Domain invariants:
/// - Customer must have valid contact information
/// - Customer can own multiple properties
/// - Customer can file multiple appeals across their properties
/// </summary>
public class Customer : EntityBase
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public Address MailingAddress { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    public string? TaxId { get; private set; } // SSN or EIN

    // Navigation properties - only used by EF Core in Infrastructure layer
    private readonly List<Property> _properties = new();
    public IReadOnlyCollection<Property> Properties => _properties.AsReadOnly();

    private readonly List<TaxAppeal> _appeals = new();
    public IReadOnlyCollection<TaxAppeal> Appeals => _appeals.AsReadOnly();

    // Private constructor for EF Core
    private Customer() { }

    public Customer(string firstName, string lastName, string email, string phoneNumber, Address mailingAddress, DateTime? dateOfBirth = null, string? taxId = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Valid email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required.", nameof(phoneNumber));
        if (mailingAddress == null)
            throw new ArgumentNullException(nameof(mailingAddress));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MailingAddress = mailingAddress;
        DateOfBirth = dateOfBirth;
        TaxId = taxId;
    }

    /// <summary>
    /// Updates customer's contact information.
    /// Encapsulates business rule: contact info can be updated but must remain valid.
    /// </summary>
    public void UpdateContactInfo(string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Valid email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required.", nameof(phoneNumber));

        Email = email;
        PhoneNumber = phoneNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates customer's mailing address.
    /// Business rule: address must be valid (enforced by Address value object).
    /// </summary>
    public void UpdateMailingAddress(Address newAddress)
    {
        if (newAddress == null)
            throw new ArgumentNullException(nameof(newAddress));

        MailingAddress = newAddress;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the customer's full name.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Gets the total number of properties owned by this customer.
    /// </summary>
    public int TotalPropertiesCount => _properties.Count;

    /// <summary>
    /// Gets the total number of appeals filed by this customer.
    /// </summary>
    public int TotalAppealsCount => _appeals.Count;
}

