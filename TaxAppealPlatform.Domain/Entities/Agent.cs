using TaxAppealPlatform.Domain.Common;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Domain.Entities;

/// <summary>
/// Represents a tax appeal agent who files appeals on behalf of customers.
/// Agents have credentials, contact information, and track their performance.
/// 
/// Domain invariants:
/// - Agent must have a valid email and license number
/// - License number must be unique (enforced by repository)
/// - Active agents can handle appeals; inactive agents cannot
/// </summary>
public class Agent : EntityBase
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string LicenseNumber { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LicenseExpirationDate { get; private set; }

    // Navigation property - only used by EF Core in Infrastructure layer
    private readonly List<TaxAppeal> _appeals = new();
    public IReadOnlyCollection<TaxAppeal> Appeals => _appeals.AsReadOnly();

    // Private constructor for EF Core
    private Agent() { }

    public Agent(string firstName, string lastName, string email, string phoneNumber, string licenseNumber, DateTime? licenseExpirationDate = null)
    {
        // Domain validation - entities enforce their own invariants
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Valid email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required.", nameof(phoneNumber));
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("License number is required.", nameof(licenseNumber));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        LicenseNumber = licenseNumber;
        IsActive = true;
        LicenseExpirationDate = licenseExpirationDate;
    }

    /// <summary>
    /// Updates agent's contact information.
    /// Encapsulates the business rule that contact info can be updated.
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
    /// Deactivates the agent.
    /// Business rule: Inactive agents cannot file new appeals.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates the agent.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Checks if the agent's license is currently valid.
    /// Domain logic: license must exist and not be expired.
    /// </summary>
    public bool IsLicenseValid()
    {
        if (LicenseExpirationDate == null)
            return true; // No expiration means perpetual license
        return LicenseExpirationDate.Value > DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the agent's full name.
    /// Simple computed property following DDD patterns.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Gets the total number of appeals handled by this agent.
    /// This is a domain concept, not just a count.
    /// </summary>
    public int TotalAppealsCount => _appeals.Count;
}

