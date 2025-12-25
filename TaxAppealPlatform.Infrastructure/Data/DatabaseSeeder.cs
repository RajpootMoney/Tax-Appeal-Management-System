using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;
using TaxAppealPlatform.Infrastructure.Data;

namespace TaxAppealPlatform.Infrastructure.Data;

/// <summary>
/// Database seeder for generating heavy realistic test data.
/// 
/// Requirements:
/// - 5,000+ Customers
/// - 10,000+ Properties
/// - 8,000+ TaxAppeals
/// - AppealDocuments & AuditLogs
/// 
/// Performance considerations:
/// - Uses bulk insert operations (AddRange) for efficiency
/// - Processes in batches to avoid memory issues
/// - Uses deterministic random seed for repeatable results
/// - Disables change tracking for bulk operations
/// 
/// This seeder is designed for local development and testing.
/// In production, use proper data migration scripts.
/// </summary>
public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly Random _random;
    private readonly string[] _firstNames;
    private readonly string[] _lastNames;
    private readonly string[] _cities;
    private readonly string[] _states;
    private readonly string[] _propertyTypes;
    private readonly string[] _streetNames;

    public DatabaseSeeder(ApplicationDbContext context)
    {
        _context = context;
        // Use deterministic seed for repeatable results
        _random = new Random(12345);

        // Realistic data arrays
        _firstNames = new[] { "John", "Jane", "Michael", "Sarah", "David", "Emily", "Robert", "Jessica", "William", "Ashley", "James", "Amanda", "Christopher", "Melissa", "Daniel", "Michelle", "Matthew", "Kimberly", "Anthony", "Amy" };
        _lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Lee" };
        _cities = new[] { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix", "Philadelphia", "San Antonio", "San Diego", "Dallas", "San Jose", "Austin", "Jacksonville", "Fort Worth", "Columbus", "Charlotte", "San Francisco", "Indianapolis", "Seattle", "Denver", "Washington" };
        _states = new[] { "NY", "CA", "IL", "TX", "AZ", "PA", "FL", "OH", "NC", "WA", "CO", "IN", "GA", "MI", "VA", "MA", "TN", "MO", "MD", "WI" };
        _propertyTypes = new[] { "Residential", "Commercial", "Industrial", "Mixed Use", "Agricultural" };
        _streetNames = new[] { "Main St", "Oak Ave", "Park Blvd", "Elm St", "Maple Dr", "Cedar Ln", "Pine Rd", "First St", "Second St", "Third Ave", "Washington St", "Lincoln Ave", "Jefferson Dr", "Madison Blvd", "Adams St" };
    }

    /// <summary>
    /// Seeds the database with heavy realistic data.
    /// This method should be called after migrations are applied.
    /// </summary>
    public async Task SeedAsync()
    {
        // Check if database is already seeded
        if (await _context.Agents.AnyAsync())
        {
            Console.WriteLine("Database already seeded. Skipping...");
            return;
        }

        Console.WriteLine("Starting database seeding...");

        // Step 1: Seed Agents (smaller set, ~50 agents)
        var agents = await SeedAgentsAsync(50);
        Console.WriteLine($"Seeded {agents.Count} agents");

        // Step 2: Seed Customers (5,000+)
        var customers = await SeedCustomersAsync(5000);
        Console.WriteLine($"Seeded {customers.Count} customers");

        // Step 3: Seed Properties (10,000+)
        var properties = await SeedPropertiesAsync(customers, 10000);
        Console.WriteLine($"Seeded {properties.Count} properties");

        // Step 4: Seed TaxAppeals (8,000+)
        var appeals = await SeedTaxAppealsAsync(properties, customers, agents, 8000);
        Console.WriteLine($"Seeded {appeals.Count} tax appeals");

        // Step 5: Seed AppealDocuments (for some appeals)
        var documents = await SeedAppealDocumentsAsync(appeals, 2000);
        Console.WriteLine($"Seeded {documents.Count} appeal documents");

        // Step 6: Seed AuditLogs
        var auditLogs = await SeedAuditLogsAsync(appeals, 5000);
        Console.WriteLine($"Seeded {auditLogs.Count} audit logs");

        Console.WriteLine("Database seeding completed!");
    }

    private async Task<List<Agent>> SeedAgentsAsync(int count)
    {
        var agents = new List<Agent>();
        var licenseNumbers = new HashSet<string>();

        for (int i = 0; i < count; i++)
        {
            var firstName = _firstNames[_random.Next(_firstNames.Length)];
            var lastName = _lastNames[_random.Next(_lastNames.Length)];
            var email = $"{firstName.ToLower()}.{lastName.ToLower()}{i}@taxappeal.com";
            var phone = GeneratePhoneNumber();
            var licenseNumber = GenerateLicenseNumber();
            
            // Ensure unique license numbers
            while (licenseNumbers.Contains(licenseNumber))
            {
                licenseNumber = GenerateLicenseNumber();
            }
            licenseNumbers.Add(licenseNumber);

            DateTime? expirationDate = _random.Next(2) == 0 
                ? DateTime.UtcNow.AddYears(_random.Next(1, 5)) 
                : null;

            var agent = new Agent(firstName, lastName, email, phone, licenseNumber, expirationDate);
            
            // Randomly deactivate some agents
            if (_random.Next(10) == 0)
            {
                agent.Deactivate();
            }

            agents.Add(agent);
        }

        // Bulk insert
        await _context.Agents.AddRangeAsync(agents);
        await _context.SaveChangesAsync();

        return agents;
    }

    private async Task<List<Customer>> SeedCustomersAsync(int count)
    {
        var customers = new List<Customer>();
        var batchSize = 500; // Process in batches to avoid memory issues

        for (int batch = 0; batch < count / batchSize; batch++)
        {
            var batchCustomers = new List<Customer>();

            for (int i = 0; i < batchSize; i++)
            {
                var firstName = _firstNames[_random.Next(_firstNames.Length)];
                var lastName = _lastNames[_random.Next(_lastNames.Length)];
                var email = $"{firstName.ToLower()}.{lastName.ToLower()}{batch * batchSize + i}@example.com";
                var phone = GeneratePhoneNumber();
                var address = GenerateAddress();
                DateTime? dateOfBirth = _random.Next(2) == 0 
                    ? DateTime.UtcNow.AddYears(-_random.Next(25, 80)) 
                    : null;
                var taxId = _random.Next(2) == 0 ? GenerateTaxId() : null;

                var customer = new Customer(firstName, lastName, email, phone, address, dateOfBirth, taxId);
                batchCustomers.Add(customer);
            }

            customers.AddRange(batchCustomers);
            await _context.Customers.AddRangeAsync(batchCustomers);
            await _context.SaveChangesAsync();

            Console.WriteLine($"  Processed customer batch {batch + 1}");
        }

        return customers;
    }

    private async Task<List<Property>> SeedPropertiesAsync(List<Customer> customers, int count)
    {
        var properties = new List<Property>();
        var batchSize = 500;
        var parcelNumbers = new HashSet<string>();

        for (int batch = 0; batch < count / batchSize; batch++)
        {
            var batchProperties = new List<Property>();

            for (int i = 0; i < batchSize; i++)
            {
                var customer = customers[_random.Next(customers.Count)];
                var address = GenerateAddress();
                var propertyType = _propertyTypes[_random.Next(_propertyTypes.Length)];
                
                // Realistic assessed values based on property type
                var assessedValue = propertyType switch
                {
                    "Residential" => _random.Next(100000, 2000000),
                    "Commercial" => _random.Next(500000, 10000000),
                    "Industrial" => _random.Next(1000000, 50000000),
                    _ => _random.Next(200000, 5000000)
                };

                var taxRate = (decimal)_random.NextDouble() * 0.03m + 0.01m; // 1-4% tax rate
                var currentTaxAmount = assessedValue * taxRate;

                int? yearBuilt = _random.Next(2) == 0 ? _random.Next(1950, 2024) : null;
                var squareFootage = _random.Next(2) == 0 ? (decimal?)_random.Next(800, 10000) : null;
                
                var parcelNumber = GenerateParcelNumber();
                while (parcelNumbers.Contains(parcelNumber))
                {
                    parcelNumber = GenerateParcelNumber();
                }
                parcelNumbers.Add(parcelNumber);

                var property = new Property(
                    customer.Id,
                    address,
                    propertyType,
                    new Money(assessedValue),
                    new Money(currentTaxAmount),
                    yearBuilt,
                    squareFootage,
                    parcelNumber);

                batchProperties.Add(property);
            }

            properties.AddRange(batchProperties);
            await _context.Properties.AddRangeAsync(batchProperties);
            await _context.SaveChangesAsync();

            Console.WriteLine($"  Processed property batch {batch + 1}");
        }

        return properties;
    }

    //private async Task<List<TaxAppeal>> SeedTaxAppealsAsync(
    //    List<Property> properties,
    //    List<Customer> customers,
    //    List<Agent> agents,
    //    int count)
    //{
    //    var appeals = new List<TaxAppeal>();
    //    var batchSize = 500;
    //    var statuses = Enum.GetValues<AppealStatus>();
    //    var currentYear = DateTime.UtcNow.Year;

    //    for (int batch = 0; batch < count / batchSize; batch++)
    //    {
    //        var batchAppeals = new List<TaxAppeal>();

    //        for (int i = 0; i < batchSize; i++)
    //        {
    //            var property = properties[_random.Next(properties.Count)];
    //            var customer = property.CustomerId != Guid.Empty 
    //                ? customers.FirstOrDefault(c => c.Id == property.CustomerId) ?? customers[_random.Next(customers.Count)]
    //                : customers[_random.Next(customers.Count)];
    //            var agent = agents[_random.Next(agents.Count)];

    //            // Ensure agent is active for most appeals
    //            if (!agent.IsActive && _random.Next(10) > 1)
    //            {
    //                agent = agents.FirstOrDefault(a => a.IsActive) ?? agents[_random.Next(agents.Count)];
    //            }

    //            var taxYear = _random.Next(currentYear - 5, currentYear + 1);
    //            var originalTaxAmount = property.CurrentTaxAmount;
    //            var status = statuses[_random.Next(statuses.Length)];
    //            var appealReason = _random.Next(2) == 0 ? GenerateAppealReason() : null;

    //            var appeal = new TaxAppeal(
    //                property.Id,
    //                customer.Id,
    //                agent.Id,
    //                taxYear,
    //                originalTaxAmount,
    //                appealReason);

    //            // Set appealed amount (typically 10-30% reduction)
    //            if (_random.Next(2) == 0)
    //            {
    //                var reduction = (decimal)_random.NextDouble() * 0.2m + 0.1m;
    //                var appealedAmount = originalTaxAmount * (1 - reduction);
    //                appeal.SetAppealedTaxAmount(new Money(appealedAmount.Amount));
    //            }

    //            // Set status and dates based on status
    //            SetAppealStatus(appeal, status);

    //            batchAppeals.Add(appeal);
    //        }

    //        appeals.AddRange(batchAppeals);
    //        await _context.TaxAppeals.AddRangeAsync(batchAppeals);
    //        await _context.SaveChangesAsync();

    //        Console.WriteLine($"  Processed appeal batch {batch + 1}");
    //    }

    //    return appeals;
    //}
    private async Task<List<TaxAppeal>> SeedTaxAppealsAsync(
    List<Property> properties,
    List<Customer> customers,
    List<Agent> agents,
    int count)
    {
        var appeals = new List<TaxAppeal>();
        var batchSize = 500;
        var statuses = Enum.GetValues<AppealStatus>();
        var currentYear = DateTime.UtcNow.Year;

        // Reload properties from database to ensure owned entities (Money value objects) are properly materialized
        // This is important because EF Core might not properly track owned entities after SaveChanges
        var propertyIds = properties.Select(p => p.Id).ToList();
        var propertiesFromDb = await _context.Properties
            .Where(p => propertyIds.Contains(p.Id))
            .ToListAsync();

        // Only use properties that actually have a CurrentTaxAmount set
        var propertiesWithAmount = propertiesFromDb.Where(p => p.CurrentTaxAmount != null).ToList();
        if (!propertiesWithAmount.Any())
            throw new InvalidOperationException("Seeder requires at least one Property with a non-null CurrentTaxAmount.");

        for (int batch = 0; batch < count / batchSize; batch++)
        {
            var batchAppeals = new List<TaxAppeal>();

            for (int i = 0; i < batchSize; i++)
            {
                // pick a property that has a tax amount
                var property = propertiesWithAmount[_random.Next(propertiesWithAmount.Count)];

                var customer = property.CustomerId != Guid.Empty
                    ? customers.FirstOrDefault(c => c.Id == property.CustomerId) ?? customers[_random.Next(customers.Count)]
                    : customers[_random.Next(customers.Count)];

                var agent = agents[_random.Next(agents.Count)];

                // Ensure agent is active for most appeals
                if (!agent.IsActive && _random.Next(10) > 1)
                {
                    agent = agents.FirstOrDefault(a => a.IsActive) ?? agents[_random.Next(agents.Count)];
                }

                var taxYear = _random.Next(currentYear - 5, currentYear + 1);

                // Ensure CurrentTaxAmount is not null before using it
                if (property.CurrentTaxAmount == null)
                {
                    throw new InvalidOperationException($"Property {property.Id} has null CurrentTaxAmount. This should not happen.");
                }

                // Create a new Money instance to avoid EF Core tracking warnings
                // This prevents the same Money instance from being tracked as different entity types
                var originalTaxAmount = new Money(property.CurrentTaxAmount.Amount, property.CurrentTaxAmount.Currency);

                var status = statuses[_random.Next(statuses.Length)];
                var appealReason = _random.Next(2) == 0 ? GenerateAppealReason() : null;

                var appeal = new TaxAppeal(
                    property.Id,
                    customer.Id,
                    agent.Id,
                    taxYear,
                    originalTaxAmount,
                    appealReason);

                // Set appealed amount (typically 10-30% reduction)
                if (_random.Next(2) == 0)
                {
                    var reduction = (decimal)_random.NextDouble() * 0.2m + 0.1m;
                    // use Money * decimal operator so currency is preserved
                    var appealedAmount = originalTaxAmount * (1 - reduction);
                    appeal.SetAppealedTaxAmount(appealedAmount);
                }

                // Set status and dates based on status
                SetAppealStatus(appeal, status);

                batchAppeals.Add(appeal);
            }

            appeals.AddRange(batchAppeals);

            // persist batch with helpful debugging if something goes wrong
            try
            {
                await _context.TaxAppeals.AddRangeAsync(batchAppeals);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // helpful debug output � inspect tracked TaxAppeal entities
                foreach (var entry in _context.ChangeTracker.Entries<TaxAppeal>().Where(e => e.State == EntityState.Added))
                {
                    Console.WriteLine($"[Debug] Appeal Id={entry.Entity.Id}, OriginalTaxAmount is null? {entry.Entity.OriginalTaxAmount == null}");
                    if (entry.Entity.OriginalTaxAmount == null)
                    {
                        Console.WriteLine($"[Debug] Appeal PropertyId={entry.Entity.PropertyId}");
                    }
                }

                // rethrow so the caller sees original exception
                throw;
            }

            Console.WriteLine($"  Processed appeal batch {batch + 1}");
        }

        return appeals;
    }


    private void SetAppealStatus(TaxAppeal appeal, AppealStatus status)
    {
        // Use domain methods to set status properly, respecting business rules
        // Appeals start as Draft, so we need to transition them through states
        try
        {
            switch (status)
            {
                case AppealStatus.Draft:
                    // Already in Draft status, no action needed
                    break;
                    
                case AppealStatus.Filed:
                    appeal.File(); // Transitions Draft -> Filed
                    break;
                    
                case AppealStatus.HearingScheduled:
                    appeal.File(); // First file it
                    var hearingDate = DateTime.UtcNow.AddDays(_random.Next(30, 180)); // 30-180 days in future
                    appeal.ScheduleHearing(hearingDate);
                    break;
                    
                case AppealStatus.UnderReview:
                    appeal.File(); // First file it
                    var reviewHearingDate = DateTime.UtcNow.AddDays(_random.Next(30, 120));
                    appeal.ScheduleHearing(reviewHearingDate);
                    // Note: UnderReview is typically set by the system, but for seeding we'll use reflection
                    // or just leave it as HearingScheduled - most appeals will be Filed anyway
                    break;
                    
                case AppealStatus.Closed:
                    appeal.File(); // First file it
                    var closedHearingDate = DateTime.UtcNow.AddDays(-_random.Next(1, 90)); // Past date
                    appeal.ScheduleHearing(closedHearingDate);
                    // Record a decision to close it
                    var finalAmount = appeal.OriginalTaxAmount.Amount * (decimal)(0.85 + _random.NextDouble() * 0.15); // 85-100% of original
                    appeal.RecordDecision(new Money(finalAmount), $"Decision recorded during seeding. Reduction: {appeal.OriginalTaxAmount.Amount - finalAmount:C}");
                    break;
                    
                case AppealStatus.Withdrawn:
                    appeal.File(); // First file it
                    appeal.Withdraw();
                    break;
            }
        }
        catch (Exception)
        {
            // If domain rules prevent the transition, leave it as Draft
            // This can happen if dates are invalid, etc.
        }
    }

    private async Task<List<AppealDocument>> SeedAppealDocumentsAsync(List<TaxAppeal> appeals, int count)
    {
        var documents = new List<AppealDocument>();
        var documentTypes = new[] { "Evidence", "Form", "Photo", "Assessment", "Correspondence" };
        var fileTypes = new[] { "application/pdf", "image/jpeg", "image/png", "application/msword" };

        var selectedAppeals = appeals.OrderBy(x => _random.Next()).Take(count).ToList();

        foreach (var appeal in selectedAppeals)
        {
            var docCount = _random.Next(1, 4); // 1-3 documents per appeal

            for (int i = 0; i < docCount; i++)
            {
                var fileName = $"document_{appeal.Id}_{i}.pdf";
                var fileType = fileTypes[_random.Next(fileTypes.Length)];
                var fileSize = _random.Next(10000, 5000000); // 10KB - 5MB
                var storagePath = $"/documents/{appeal.Id}/{fileName}";
                var documentType = documentTypes[_random.Next(documentTypes.Length)];
                var description = _random.Next(2) == 0 ? $"Document {i + 1} for appeal {appeal.Id}" : null;

                var document = new AppealDocument(
                    appeal.Id,
                    fileName,
                    fileType,
                    fileSize,
                    storagePath,
                    documentType,
                    description);

                documents.Add(document);
            }
        }

        await _context.AppealDocuments.AddRangeAsync(documents);
        await _context.SaveChangesAsync();

        return documents;
    }

    private async Task<List<AuditLog>> SeedAuditLogsAsync(List<TaxAppeal> appeals, int count)
    {
        var auditLogs = new List<AuditLog>();
        var actionTypes = new[] { "Created", "Updated", "Filed", "Decision", "Withdrawn" };
        var userIds = new[] { "user1", "user2", "user3", "admin1", "agent1" };
        var userNames = new[] { "John Admin", "Jane Agent", "Mike User", "Sarah Admin", "Tom Agent" };

        var selectedAppeals = appeals.OrderBy(x => _random.Next()).Take(count).ToList();

        foreach (var appeal in selectedAppeals)
        {
            var actionType = actionTypes[_random.Next(actionTypes.Length)];
            var userId = userIds[_random.Next(userIds.Length)];
            var userName = userNames[_random.Next(userNames.Length)];
            var changes = _random.Next(2) == 0 ? $"{{\"status\":\"{appeal.Status}\"}}" : null;
            var ipAddress = GenerateIpAddress();
            var userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";

            var auditLog = new AuditLog(
                actionType,
                "TaxAppeal",
                appeal.Id,
                userId,
                userName,
                changes,
                ipAddress,
                userAgent);

            auditLogs.Add(auditLog);
        }

        await _context.AuditLogs.AddRangeAsync(auditLogs);
        await _context.SaveChangesAsync();

        return auditLogs;
    }

    // Helper methods for generating realistic data
    private Address GenerateAddress()
    {
        var streetNumber = _random.Next(1, 9999);
        var streetName = _streetNames[_random.Next(_streetNames.Length)];
        var city = _cities[_random.Next(_cities.Length)];
        var state = _states[_random.Next(_states.Length)];
        var zipCode = _random.Next(10000, 99999).ToString();
        var unitNumber = _random.Next(5) == 0 ? $"Apt {_random.Next(1, 500)}" : null;

        return new Address($"{streetNumber} {streetName}", city, state, zipCode, unitNumber);
    }

    private string GeneratePhoneNumber() => $"{_random.Next(200, 999)}-{_random.Next(100, 999)}-{_random.Next(1000, 9999)}";

    private string GenerateLicenseNumber() => $"TA{_random.Next(100000, 999999)}";

    private string GenerateTaxId() => $"{_random.Next(100, 999)}-{_random.Next(10, 99)}-{_random.Next(1000, 9999)}";

    private string GenerateParcelNumber() => $"{_random.Next(10, 99)}-{_random.Next(100, 999)}-{_random.Next(100, 999)}-{_random.Next(100, 999)}";

    private string GenerateAppealReason() => "Property assessment is higher than market value.";

    private string GenerateIpAddress() => $"{_random.Next(1, 255)}.{_random.Next(1, 255)}.{_random.Next(1, 255)}.{_random.Next(1, 255)}";
}

