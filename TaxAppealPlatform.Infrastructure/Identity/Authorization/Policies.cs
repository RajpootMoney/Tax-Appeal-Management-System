using Microsoft.AspNetCore.Authorization;

namespace TaxAppealPlatform.Infrastructure.Identity.Authorization;

/// <summary>
/// Centralized authorization policy definitions.
/// This follows the enterprise pattern of defining policies in one place.
/// </summary>
public static class Policies
{
    // Role-based policies
    public const string AdminOnly = "AdminOnly";
    public const string AgentOnly = "AgentOnly";
    public const string CustomerOnly = "CustomerOnly";
    public const string ManagerOrAdmin = "ManagerOrAdmin";
    public const string AgentOrAdmin = "AgentOrAdmin";
    
    // Action-based policies
    public const string CanCreateAppeal = "CanCreateAppeal";
    public const string CanEditAppeal = "CanEditAppeal";
    public const string CanDeleteAppeal = "CanDeleteAppeal";
    public const string CanViewAllAppeals = "CanViewAllAppeals";
    public const string CanManageAgents = "CanManageAgents";
    public const string CanManageCustomers = "CanManageCustomers";
    
    /// <summary>
    /// Configures all authorization policies.
    /// </summary>
    public static void ConfigurePolicies(AuthorizationOptions options)
    {
        // Role-based policies
        options.AddPolicy(AdminOnly, policy => policy.RequireRole("Admin"));
        options.AddPolicy(AgentOnly, policy => policy.RequireRole("Agent"));
        options.AddPolicy(CustomerOnly, policy => policy.RequireRole("Customer"));
        options.AddPolicy(ManagerOrAdmin, policy => policy.RequireRole("Manager", "Admin"));
        options.AddPolicy(AgentOrAdmin, policy => policy.RequireRole("Agent", "Admin"));
        
        // Action-based policies
        options.AddPolicy(CanCreateAppeal, policy => 
            policy.RequireRole("Agent", "Admin", "Manager"));
        
        options.AddPolicy(CanEditAppeal, policy => 
            policy.RequireRole("Agent", "Admin", "Manager"));
        
        options.AddPolicy(CanDeleteAppeal, policy => 
            policy.RequireRole("Admin", "Manager"));
        
        options.AddPolicy(CanViewAllAppeals, policy => 
            policy.RequireRole("Admin", "Manager", "Agent"));
        
        options.AddPolicy(CanManageAgents, policy => 
            policy.RequireRole("Admin", "Manager"));
        
        options.AddPolicy(CanManageCustomers, policy => 
            policy.RequireRole("Admin", "Manager", "Agent"));
    }
}

