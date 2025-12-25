using Microsoft.AspNetCore.Identity;

namespace TaxAppealPlatform.Infrastructure.Identity;

/// <summary>
/// Custom application role extending IdentityRole.
/// Can be extended with additional properties if needed.
/// </summary>
public class ApplicationRole : IdentityRole
{
    public ApplicationRole() : base() { }
    
    public ApplicationRole(string roleName) : base(roleName) { }
    
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

