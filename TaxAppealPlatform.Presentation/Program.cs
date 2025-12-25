using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Serilog;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Application.Services;
using TaxAppealPlatform.Application.Validators;
using TaxAppealPlatform.Infrastructure.Caching;
using TaxAppealPlatform.Infrastructure.Data;
using TaxAppealPlatform.Infrastructure.Mapping;
using TaxAppealPlatform.Infrastructure.Repositories;
using TaxAppealPlatform.Infrastructure.Identity;
using TaxAppealPlatform.Infrastructure.Identity.Services;
using TaxAppealPlatform.Infrastructure.Identity.Authorization;
using TaxAppealPlatform.Infrastructure.Identity.Authorization.Handlers;
using TaxAppealPlatform.Presentation.Middleware;
using TaxAppealPlatform.Presentation.Filters;
using TaxAppealPlatform.Domain.Entities;

// Configure Serilog for file logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile("appsettings.Development.json", optional: true)
        .Build())
    .CreateLogger();

try
{
    Log.Information("Starting Tax Appeal Platform application...");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog for logging
    builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Add global filters
    options.Filters.Add<ValidationActionFilter>();
    options.Filters.Add<ExceptionFilter>();
});

// Add Razor Pages support for Identity UI
builder.Services.AddRazorPages();

// Configure EF Core with SQLite
// Connection string is read from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=taxappeal.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Configure ASP.NET Identity with custom ApplicationUser and ApplicationRole
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    // Password settings - Enterprise grade security
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Sign-in settings
    options.SignIn.RequireConfirmedEmail = false; // Set to true in production with email service
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure authentication cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Configure authorization policies
builder.Services.AddAuthorization(options =>
{
    Policies.ConfigurePolicies(options);
});

// Register authorization handlers
builder.Services.AddScoped<IAuthorizationHandler, ResourceOwnerHandler>();

// Register JWT token service
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// Register role seeder
builder.Services.AddScoped<RoleSeeder>();

// Register migration service
builder.Services.AddScoped<MigrationService>();

// Register repositories (Infrastructure layer)
// These implement interfaces defined in Application layer
builder.Services.AddScoped<IAgentRepository, AgentRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<ITaxAppealRepository, TaxAppealRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();

// Register Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register application services
builder.Services.AddScoped<ITaxAppealService, TaxAppealService>();
builder.Services.AddScoped<IAgentService, AgentService>();

// Register FluentValidation validators
builder.Services.AddValidatorsFromAssemblyContaining<FileTaxAppealRequestValidator>();

// Register AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Register caching
builder.Services.AddMemoryCache();
builder.Services.AddScoped<ICacheService, MemoryCacheService>();

// Configure output caching
builder.Services.AddOutputCache(options =>
{
    options.AddBasePolicy(builder => builder.Expire(TimeSpan.FromMinutes(5)));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

// Automatically apply migrations and seed database on startup
// This works in all environments (configurable via appsettings)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        var context = services.GetRequiredService<ApplicationDbContext>();
        var migrationService = services.GetRequiredService<MigrationService>();
        var roleSeeder = services.GetRequiredService<RoleSeeder>();
        
        // Check if auto-migration is enabled (default: true)
        var autoMigrate = builder.Configuration.GetValue<bool>("Database:AutoMigrate", true);
        
        if (autoMigrate)
        {
            logger.LogInformation("Auto-migration is enabled. Applying migrations...");
            await migrationService.ApplyMigrationsAsync();
        }
        else
        {
            logger.LogInformation("Auto-migration is disabled. Skipping migrations.");
        }

        // Seed roles and admin user
        logger.LogInformation("Seeding roles and admin user...");
        await roleSeeder.SeedRolesAsync();
        await roleSeeder.SeedAdminUserAsync();

        // Seed database with heavy data (only if enabled and database is empty)
        var autoSeed = builder.Configuration.GetValue<bool>("Database:AutoSeed", app.Environment.IsDevelopment());
        var needsSeeding = !await context.Agents.AnyAsync();
        
        if (autoSeed && needsSeeding)
        {
            logger.LogInformation("Database is empty. Starting database seeding...");
            logger.LogInformation("This may take 2-5 minutes for large dataset (5,000+ customers, 10,000+ properties, 8,000+ appeals)...");
            
            var seeder = new TaxAppealPlatform.Infrastructure.Data.DatabaseSeeder(context);
            await seeder.SeedAsync();
            
            logger.LogInformation("Database seeding completed successfully!");
            logger.LogInformation("Seeded data: 50 Agents, 5,000+ Customers, 10,000+ Properties, 8,000+ Tax Appeals");
        }
        else if (needsSeeding && !autoSeed)
        {
            logger.LogInformation("Database is empty but auto-seeding is disabled. Skipping data seeding.");
        }
        else
        {
            var agentCount = await context.Agents.CountAsync();
            var customerCount = await context.Customers.CountAsync();
            var propertyCount = await context.Properties.CountAsync();
            var appealCount = await context.TaxAppeals.CountAsync();
            
            logger.LogInformation($"Database already contains data. Skipping seeding.");
            logger.LogInformation($"Current data: {agentCount} Agents, {customerCount} Customers, {propertyCount} Properties, {appealCount} Tax Appeals");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        
        // In production, you might want to throw here to prevent the app from starting
        // with an incorrect database state
        var shouldThrowOnError = builder.Configuration.GetValue<bool>("Database:ThrowOnError", false);
        if (shouldThrowOnError)
        {
            throw;
        }
    }
}

// Add custom middleware (order matters!)
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication & Authorization must come after UseRouting
app.UseAuthentication();
app.UseAuthorization();

// Output caching
app.UseOutputCache();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Map Identity UI routes (if using Identity UI)
// Note: This requires Razor Pages to be added to services
try
{
    app.MapRazorPages();
}
catch
{
    // If Razor Pages aren't configured, continue without them
    // Identity will work but login pages need to be created manually
}

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
