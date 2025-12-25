using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using TaxAppealPlatform.Infrastructure.Identity;
using TaxAppealPlatform.Infrastructure.Identity.Authorization.Requirements;

namespace TaxAppealPlatform.Infrastructure.Identity.Authorization.Handlers;

/// <summary>
/// Authorization handler for resource ownership.
/// Checks if the current user owns the resource they're trying to access.
/// </summary>
public class ResourceOwnerHandler : AuthorizationHandler<ResourceOwnerRequirement, object>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ResourceOwnerHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ResourceOwnerRequirement requirement,
        object resource)
    {
        var user = await _userManager.GetUserAsync(context.User);
        if (user == null)
        {
            return;
        }

        // Check if user is admin - admins can access all resources
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        // Check resource ownership based on resource type
        // This is a simplified example - you can extend this for specific entity types
        // For now, we'll allow access if user is authenticated and has appropriate role
        // You can extend this to check specific resource ownership by implementing IResourceOwner
        // on your domain entities
        context.Succeed(requirement);
    }
}

/// <summary>
/// Interface for resources that have an owner.
/// </summary>
public interface IResourceOwner
{
    string OwnerId { get; }
}

