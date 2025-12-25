using TaxAppealPlatform.Infrastructure.Identity;

namespace TaxAppealPlatform.Infrastructure.Identity.Services;

/// <summary>
/// Service for generating and validating JWT tokens.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generates a JWT token for the user.
    /// </summary>
    string GenerateToken(ApplicationUser user, IList<string> roles);
    
    /// <summary>
    /// Generates a refresh token.
    /// </summary>
    string GenerateRefreshToken();
    
    /// <summary>
    /// Validates a JWT token.
    /// </summary>
    bool ValidateToken(string token);
    
    /// <summary>
    /// Gets the user ID from a token.
    /// </summary>
    string? GetUserIdFromToken(string token);
}

