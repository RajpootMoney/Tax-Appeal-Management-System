namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Data Transfer Object for Agent.
/// </summary>
public class AgentDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsLicenseValid { get; set; }
    public DateTime? LicenseExpirationDate { get; set; }
    public int TotalAppealsCount { get; set; }
}

