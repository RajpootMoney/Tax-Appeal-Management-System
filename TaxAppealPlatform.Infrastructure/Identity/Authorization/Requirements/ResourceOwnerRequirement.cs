using Microsoft.AspNetCore.Authorization;

namespace TaxAppealPlatform.Infrastructure.Identity.Authorization.Requirements;

/// <summary>
/// Authorization requirement for resource ownership.
/// Used to check if a user owns a specific resource.
/// </summary>
public class ResourceOwnerRequirement : IAuthorizationRequirement
{
}

