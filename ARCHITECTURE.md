# Architecture Documentation

## Overview

This document explains the architecture of the Tax Appeal Platform, focusing on Clean Architecture principles, layer responsibilities, and design decisions.

## Clean Architecture Principles

### Dependency Rule

**The fundamental rule of Clean Architecture**: Source code dependencies must point inward.

```
┌─────────────────────────────────────┐
│     Presentation (Web.MVC)          │
│  - Controllers, Views, Middleware   │
└──────────────┬──────────────────────┘
               │ depends on
               ↓
┌─────────────────────────────────────┐
│        Application Layer           │
│  - Use Cases, DTOs, Interfaces     │
└──────────────┬──────────────────────┘
               │ depends on
               ↓
┌─────────────────────────────────────┐
│          Domain Layer               │
│  - Entities, Value Objects, Events  │
└─────────────────────────────────────┘
               ↑
               │ implemented by
┌─────────────────────────────────────┐
│      Infrastructure Layer           │
│  - EF Core, Repositories, Caching   │
└─────────────────────────────────────┘
```

**Key Points**:
- Domain has **zero dependencies** on other layers
- Application depends only on Domain
- Infrastructure implements interfaces from Application/Domain
- Presentation depends on Application and Infrastructure (via interfaces)

## Layer Responsibilities

### Domain Layer (`TaxAppealPlatform.Domain`)

**Purpose**: Core business logic and entities. Framework-agnostic.

**Contains**:
- **Entities**: `Agent`, `Customer`, `Property`, `TaxAppeal`, etc.
- **Value Objects**: `Address`, `Money`
- **Domain Events**: `TaxAppealFiledEvent`, `TaxAppealDecidedEvent`
- **Domain Exceptions**: Business rule violations

**Design Decisions**:
1. **No Framework Dependencies**: Domain entities have no EF Core attributes
2. **Encapsulation**: Entities contain business logic (e.g., `Property.ChangeOwner()`)
3. **Invariants**: Enforced at construction time
4. **Immutable Value Objects**: `Address` and `Money` are immutable

**Example**:
```csharp
// Domain entity with business logic
public class TaxAppeal : EntityBase
{
    public void File()
    {
        if (Status != AppealStatus.Draft)
            throw new InvalidOperationException("Only Draft appeals can be filed.");
        
        Status = AppealStatus.Filed;
        FiledDate = DateTime.UtcNow;
        // Raise domain event
    }
    
    public Money? CalculateEstimatedSavings()
    {
        // Domain logic for calculating savings
    }
}
```

### Application Layer (`TaxAppealPlatform.Application`)

**Purpose**: Use cases, orchestration, and application-specific logic.

**Contains**:
- **Use Cases**: `FileTaxAppealUseCase`, `GetAgentDashboardQuery`
- **DTOs**: Request/Response objects
- **Service Interfaces**: `ITaxAppealService`, `IAgentService`
- **Repository Interfaces**: `IAgentRepository`, `ITaxAppealRepository`
- **Validators**: FluentValidation validators

**Design Decisions**:
1. **No EF Core Types**: DTOs don't reference `DbContext` or `DbSet`
2. **Interface-Based**: Defines contracts, not implementations
3. **Validation**: FluentValidation for input validation
4. **Orchestration**: Coordinates repositories and domain logic

**Example**:
```csharp
// Application service orchestrating use case
public class TaxAppealService : ITaxAppealService
{
    public async Task<TaxAppealDto> FileTaxAppealAsync(FileTaxAppealRequest request)
    {
        // 1. Validate input
        await _validator.ValidateAsync(request);
        
        // 2. Load entities
        var property = await _propertyRepository.GetByIdAsync(request.PropertyId);
        
        // 3. Create domain entity
        var appeal = new TaxAppeal(...);
        
        // 4. Execute domain logic
        appeal.File();
        
        // 5. Persist
        await _appealRepository.AddAsync(appeal);
        await _unitOfWork.SaveChangesAsync();
        
        // 6. Map to DTO
        return _mapper.Map<TaxAppealDto>(appeal);
    }
}
```

### Infrastructure Layer (`TaxAppealPlatform.Infrastructure`)

**Purpose**: Implements persistence, caching, and external services.

**Contains**:
- **EF Core DbContext**: `ApplicationDbContext`
- **Entity Configurations**: Fluent API mappings
- **Repository Implementations**: `AgentRepository`, `TaxAppealRepository`
- **Unit of Work**: Transaction management
- **Caching**: `MemoryCacheService`
- **Database Seeder**: Heavy data generation

**Design Decisions**:
1. **EF Core Mapping**: All mapping in separate configuration classes
2. **Repository Pattern**: Abstracts persistence details
3. **Performance**: Uses `AsNoTracking()`, bulk operations
4. **Caching**: Infrastructure concern, but controlled by Application

**Example**:
```csharp
// Repository implementation
public class TaxAppealRepository : Repository<TaxAppeal>, ITaxAppealRepository
{
    public async Task<IEnumerable<TaxAppeal>> GetByAgentIdAsync(Guid agentId)
    {
        return await _dbSet
            .AsNoTracking()  // Performance optimization
            .Where(a => a.AgentId == agentId)
            .ToListAsync();
    }
}
```

### Presentation Layer (`TaxAppealPlatform.Presentation`)

**Purpose**: Handles HTTP requests, views, and user interaction.

**Contains**:
- **Controllers**: Thin controllers delegating to Application services
- **Views**: Razor views with ViewModels
- **Middleware**: Correlation ID, logging, exception handling
- **Filters**: Validation, exception handling
- **ASP.NET Identity**: Authentication/authorization

**Design Decisions**:
1. **Thin Controllers**: No business logic
2. **ViewModels**: Separate from DTOs (if needed)
3. **Output Caching**: For dashboard pages
4. **Global Exception Handling**: Middleware catches all exceptions

**Example**:
```csharp
// Thin controller
[Authorize]
public class TaxAppealsController : Controller
{
    public async Task<IActionResult> Create(FileTaxAppealRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);
        
        var appeal = await _taxAppealService.FileTaxAppealAsync(request);
        return RedirectToAction(nameof(Details), new { id = appeal.Id });
    }
}
```

## Request Flow

### Typical Request Flow

```
1. HTTP Request
   ↓
2. Middleware (CorrelationIdMiddleware, RequestLoggingMiddleware)
   ↓
3. Controller Action
   ↓
4. Model Binding & Validation (FluentValidation)
   ↓
5. Application Service (Use Case)
   ↓
6. Repository (Infrastructure)
   ↓
7. EF Core DbContext
   ↓
8. Database (SQLite)
   ↓
9. Domain Entity (Business Logic)
   ↓
10. DTO Mapping (AutoMapper)
   ↓
11. ViewModel (if needed)
   ↓
12. View (Razor)
   ↓
13. HTTP Response
```

### Exception Flow

```
Exception Thrown
   ↓
GlobalExceptionMiddleware (catches all)
   ↓
Logs Exception (with Correlation ID)
   ↓
Returns User-Friendly Error Response
   ↓
Technical Details (logged, not exposed)
```

## Caching Strategy

### Application-Level Caching

**Purpose**: Cache frequently accessed data to reduce database load.

**Implementation**: `ICacheService` in Infrastructure, used by Application services.

**Cache Keys**:
- `agent:list:active` - Active agents list
- `agent:dashboard:{agentId}` - Agent dashboard data
- `property:{propertyId}` - Property details

**Expiration Strategies**:
- **Absolute Expiration**: Data expires after fixed time (e.g., 1 hour)
  - Use for: Reference data that changes infrequently
- **Sliding Expiration**: Data expires after period of inactivity (e.g., 15 minutes)
  - Use for: Frequently accessed data that can become stale

**Cache Invalidation**:
- Manual invalidation when data changes
- Pattern-based invalidation (e.g., all appeals for a property)

### Output Caching

**Purpose**: Cache entire HTTP responses.

**Implementation**: ASP.NET Core `OutputCache` attribute.

**Example**:
```csharp
[OutputCache(Duration = 300, VaryByQueryKeys = new[] { "status", "page" })]
public async Task<IActionResult> Index(string? status, int page = 1)
{
    // Cached for 5 minutes, varies by status and page
}
```

## Transaction Management

### Unit of Work Pattern

**Purpose**: Ensure atomicity of multiple repository operations.

**Implementation**: `IUnitOfWork` wraps EF Core `DbContext`.

**Transaction Boundaries**:
- Application use cases control when to save
- Infrastructure handles actual transaction management
- Single transaction per use case (typically)

**Example**:
```csharp
// Application service
public async Task FileTaxAppealAsync(...)
{
    // Multiple repository operations
    await _appealRepository.AddAsync(appeal);
    await _auditLogRepository.AddAsync(log);
    
    // Single transaction commits all changes
    await _unitOfWork.SaveChangesAsync();
}
```

## Domain Events

### Purpose

Domain events allow decoupled handling of side effects (notifications, audit logs, cache invalidation).

### Flow

```
1. Domain Entity raises event (e.g., TaxAppeal.File())
   ↓
2. Event stored in entity's DomainEvents collection
   ↓
3. After SaveChanges, Infrastructure processes events
   ↓
4. Event handlers execute (e.g., create audit log, invalidate cache)
   ↓
5. Events cleared from entity
```

### Example

```csharp
// Domain entity
public void File()
{
    Status = AppealStatus.Filed;
    _domainEvents.Add(new TaxAppealFiledEvent(...));
}

// Infrastructure event handler (simplified)
public async Task Handle(TaxAppealFiledEvent @event)
{
    await _auditLogRepository.AddAsync(new AuditLog(...));
    await _cacheService.RemoveAsync($"appeal:{@event.AppealId}");
}
```

## Performance Optimizations

### Database

1. **Indexes**: On frequently queried columns
2. **AsNoTracking()**: For read-only queries
3. **Pagination**: All list queries support pagination
4. **Projection**: DTOs instead of full entities

### Caching

1. **Application-Level**: Frequently accessed data
2. **Output Caching**: Dashboard pages
3. **Cache Invalidation**: On data changes

### Bulk Operations

1. **Batch Processing**: Seeder processes in batches
2. **AddRange**: Bulk inserts
3. **SaveChanges**: Once per batch

## Testing Strategy

### Unit Tests

- **Domain**: Test entity invariants and business logic
- **Application**: Test use cases with mocked repositories

### Integration Tests

- **Infrastructure**: Test EF Core repositories with in-memory database
- **End-to-End**: Test complete request flows

## Design Patterns Used

1. **Repository Pattern**: Abstraction over persistence
2. **Unit of Work**: Transaction management
3. **Dependency Injection**: Loose coupling
4. **CQRS**: Separate read/write operations (simplified)
5. **Domain Events**: Decoupled side effects
6. **Value Objects**: Immutable domain concepts

## SOLID Principles

1. **Single Responsibility**: Each class has one reason to change
2. **Open/Closed**: Open for extension, closed for modification
3. **Liskov Substitution**: Interfaces can be substituted
4. **Interface Segregation**: Small, focused interfaces
5. **Dependency Inversion**: Depend on abstractions, not concretions

## Summary

This architecture provides:
- **Testability**: Easy to test each layer independently
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Easy to swap implementations (e.g., SQL Server for SQLite)
- **Scalability**: Caching and performance optimizations
- **Clarity**: Well-documented with comprehensive comments

