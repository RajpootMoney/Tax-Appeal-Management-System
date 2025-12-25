using Microsoft.AspNetCore.Identity;

namespace TaxAppealPlatform.Infrastructure.Identity;

/// <summary>
/// Custom application user extending IdentityUser.
/// Adds additional properties for enterprise-grade authentication.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockoutEndDate { get; set; }
    public new bool TwoFactorEnabled { get; set; }
    public string? TwoFactorSecret { get; set; }
    
    // Link to Agent entity if user is an agent
    public Guid? AgentId { get; set; }
    
    // Link to Customer entity if user is a customer
    public Guid? CustomerId { get; set; }
}

