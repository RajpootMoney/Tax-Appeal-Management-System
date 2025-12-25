using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TaxAppealPlatform.Infrastructure.Identity;

namespace TaxAppealPlatform.Infrastructure.Identity.Services;

/// <summary>
/// Service for seeding initial roles and admin user.
/// </summary>
public class RoleSeeder
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<RoleSeeder> _logger;
    private readonly IConfiguration _configuration;

    public RoleSeeder(
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager,
        ILogger<RoleSeeder> logger,
        IConfiguration configuration)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Seeds default roles if they don't exist.
    /// </summary>
    public async Task SeedRolesAsync()
    {
        var roles = new[] { "Admin", "Manager", "Agent", "Customer" };

        foreach (var roleName in roles)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var role = new ApplicationRole(roleName)
                {
                    Description = GetRoleDescription(roleName)
                };
                await _roleManager.CreateAsync(role);
                _logger.LogInformation($"Created role: {roleName}");
            }
        }
    }

    /// <summary>
    /// Seeds default admin user if it doesn't exist.
    /// </summary>
    public async Task SeedAdminUserAsync()
    {
        var adminEmail = _configuration["Admin:Email"] ?? "admin@taxappeal.com";
        var adminPassword = _configuration["Admin:Password"] ?? "Admin@123!";
        var adminFirstName = _configuration["Admin:FirstName"] ?? "Admin";
        var adminLastName = _configuration["Admin:LastName"] ?? "User";

        var adminUser = await _userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = adminFirstName,
                LastName = adminLastName,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "Admin");
                _logger.LogInformation($"Created admin user: {adminEmail}");
            }
            else
            {
                _logger.LogError($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }

    private string GetRoleDescription(string roleName)
    {
        return roleName switch
        {
            "Admin" => "Full system access and management capabilities",
            "Manager" => "Can manage agents, customers, and view all appeals",
            "Agent" => "Can file and manage tax appeals on behalf of customers",
            "Customer" => "Can view their own appeals and properties",
            _ => string.Empty
        };
    }
}

