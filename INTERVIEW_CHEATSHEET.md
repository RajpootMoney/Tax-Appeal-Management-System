# Interview Cheat Sheet - Tax Appeal Platform

Quick reference for explaining design decisions in interviews.

## 🏗️ Architecture Decisions

### Why Clean Architecture?

**Answer**: Clean Architecture provides:
- **Testability**: Each layer can be tested independently
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Easy to swap implementations (e.g., SQL Server for SQLite)
- **Independence**: Domain logic doesn't depend on frameworks

**Key Point**: Domain layer has zero dependencies - it's pure business logic.

### Why Separate Projects?

**Answer**: 
- **Enforces Dependency Rule**: Compiler prevents wrong dependencies
- **Clear Boundaries**: Each project has a single responsibility
- **Team Collaboration**: Different teams can work on different layers
- **Reusability**: Domain/Application can be reused in different UIs (Web, API, Console)

## 📦 Layer Responsibilities

### Domain Layer

**What it contains**: Entities, Value Objects, Domain Events, Domain Exceptions

**Why no EF Core attributes?**
- Domain should be framework-agnostic
- Mapping is an infrastructure concern
- Allows testing without database

**Example**: `TaxAppeal.File()` - business logic in entity, not service

### Application Layer

**What it contains**: Use Cases, DTOs, Service Interfaces, Validators

**Why DTOs instead of entities?**
- Prevents exposing domain internals
- Allows versioning API contracts
- Optimizes data transfer (only needed fields)

**Why repository interfaces here?**
- Application defines what it needs
- Infrastructure provides implementation
- Dependency Inversion Principle

### Infrastructure Layer

**What it contains**: EF Core, Repositories, Caching, Database Seeder

**Why EF Core here?**
- Persistence is an infrastructure concern
- Domain/Application don't know about SQL
- Easy to swap (e.g., MongoDB, Cosmos DB)

### Presentation Layer

**What it contains**: Controllers, Views, Middleware, Filters

**Why thin controllers?**
- Controllers handle HTTP, not business logic
- Business logic belongs in Application layer
- Easier to test and maintain

## 🔄 Design Patterns

### Repository Pattern

**Why?**
- Abstracts persistence details
- Makes code testable (can mock repositories)
- Allows swapping data stores

**Implementation**: Interface in Application, implementation in Infrastructure

### Unit of Work Pattern

**Why?**
- Ensures atomicity (all or nothing)
- Manages transactions
- Coordinates multiple repositories

**Example**: Filing an appeal creates appeal + audit log in one transaction

### Domain Events

**Why?**
- Decouples side effects (notifications, audit logs)
- Entities don't know about infrastructure
- Easy to add new handlers

**Flow**: Entity raises event → Infrastructure handles → Cache invalidation, audit logs

## 🚀 Performance Optimizations

### Caching Strategy

**Application-Level Caching**:
- Cache frequently accessed data (agent list, property details)
- Absolute expiration for stable data
- Sliding expiration for frequently accessed data

**Output Caching**:
- Cache entire HTTP responses (dashboard pages)
- Reduces database load
- Improves response time

**Cache Invalidation**:
- Manual invalidation on data changes
- Pattern-based invalidation for related data

### Database Optimizations

**AsNoTracking()**:
- EF Core doesn't track entities
- Faster queries (no change tracking overhead)
- Use for read-only operations

**Indexes**:
- On frequently queried columns (CustomerId, PropertyId, Status)
- Improves query performance

**Pagination**:
- All list queries support pagination
- Prevents loading too much data
- Better user experience

## 🔐 Security

### Authentication & Authorization

**ASP.NET Identity**:
- Handles user authentication
- Role-based authorization (Admin, Agent)
- Password hashing, token generation

**Why in Infrastructure?**
- Identity is an infrastructure concern
- But interfaces can be in Application

## 📊 Data Seeding

### Why Heavy Seeding?

**Answer**:
- Demonstrates performance with real-world data volumes
- Tests pagination, caching, query optimization
- Realistic development environment

**How it works**:
- Batch processing (500 records at a time)
- Bulk inserts (AddRange)
- Deterministic seed for repeatable results

## 🧪 Testing Strategy

### Unit Tests

**Domain**: Test entity invariants and business logic
- Example: `TaxAppeal.File()` throws if not in Draft status

**Application**: Test use cases with mocked repositories
- Example: `FileTaxAppealUseCase` with mocked `ITaxAppealRepository`

### Integration Tests

**Infrastructure**: Test repositories with in-memory database
- Example: `TaxAppealRepository.GetByAgentIdAsync()` returns correct appeals

## 🎯 SOLID Principles

### Single Responsibility

**Example**: `TaxAppealService` only handles tax appeal operations, not customer management

### Open/Closed

**Example**: Add new appeal status without modifying existing code (enum extension)

### Liskov Substitution

**Example**: Any `IRepository<T>` implementation can be substituted

### Interface Segregation

**Example**: `IAgentRepository` extends `IRepository<Agent>` with agent-specific methods

### Dependency Inversion

**Example**: Controllers depend on `ITaxAppealService` (interface), not `TaxAppealService` (concrete)

## 🔧 Common Interview Questions

### Q: Why not use MediatR?

**A**: MediatR is optional. This project demonstrates Clean Architecture without it. MediatR would add another layer (handlers) but the principles remain the same.

### Q: Why SQLite instead of SQL Server?

**A**: SQLite is perfect for development and demos. The architecture allows easy swapping - just change the connection string and provider. The repository pattern abstracts the database.

### Q: How do you handle transactions?

**A**: Unit of Work pattern. `IUnitOfWork.SaveChangesAsync()` wraps all repository operations in a single transaction. EF Core handles the actual transaction management.

### Q: How do you handle cache invalidation?

**A**: 
1. Manual invalidation when data changes
2. Pattern-based invalidation (e.g., all appeals for a property)
3. Domain events can trigger cache invalidation

### Q: What about N+1 queries?

**A**: 
- Use `Include()` for eager loading when needed
- Project to DTOs (only load needed data)
- Use `AsNoTracking()` for read-only queries
- Consider separate queries if data is large

### Q: How do you ensure data consistency?

**A**: 
- Domain entities enforce invariants
- Unit of Work ensures atomicity
- Database constraints (unique indexes, foreign keys)
- Validation at multiple levels (FluentValidation, domain rules)

## 📝 Key Takeaways

1. **Clean Architecture** = Testable, maintainable, flexible
2. **Dependency Rule** = Dependencies point inward
3. **Domain Logic** = In entities, not services
4. **Repository Pattern** = Abstraction over persistence
5. **Caching** = Multiple levels, with invalidation strategy
6. **Performance** = Indexes, pagination, AsNoTracking(), bulk operations
7. **SOLID** = Applied throughout the codebase

## 🎤 Elevator Pitch

"This is an enterprise ASP.NET MVC application built with Clean Architecture. It demonstrates:
- Strict dependency rules (Domain has zero dependencies)
- Repository pattern for testability
- Multi-level caching with invalidation strategies
- Heavy data seeding (5,000+ customers, 10,000+ properties)
- Performance optimizations (indexes, pagination, bulk operations)
- Comprehensive documentation and comments explaining design decisions

The architecture is production-ready, testable, and maintainable."

