# Tax Appeal Platform - Enterprise ASP.NET MVC Application

A production-quality ASP.NET MVC application built following **Clean Architecture** principles (Uncle Bob style). This project demonstrates enterprise-level code quality, architecture patterns, comprehensive commenting, and real-world concerns including performance optimization, caching strategies, and heavy data seeding.

## 🏗️ Architecture Overview

This solution follows **Clean Architecture** with strict dependency rules:

```
Presentation (Web.MVC)
    ↓
Application (Use Cases, DTOs, Interfaces)
    ↓
Domain (Entities, Value Objects, Domain Logic)
    ↑
Infrastructure (EF Core, Repositories, Caching)
```

**Key Principle**: Dependencies point inward. Outer layers depend on inner layers, never the reverse.

## 📁 Solution Structure

```
TaxAppealPlatform/
├── TaxAppealPlatform.Domain/          # Core domain entities, value objects, domain events
├── TaxAppealPlatform.Application/      # Use cases, DTOs, service interfaces, validators
├── TaxAppealPlatform.Infrastructure/   # EF Core, repositories, caching, database seeder
├── TaxAppealPlatform.Presentation/     # Controllers, views, middleware, filters
└── TaxAppealPlatform.Tests/            # Unit and integration tests
```

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQLite (included with .NET)
- Visual Studio 2022 or VS Code with C# extension

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TaxAppealPlatform
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Install EF Core tools** (if not already installed)
   ```bash
   dotnet tool install --global dotnet-ef
   ```

4. **Create and apply migrations**
   ```bash
   dotnet ef migrations add InitialCreate --project TaxAppealPlatform.Infrastructure --startup-project TaxAppealPlatform.Presentation
   dotnet ef database update --project TaxAppealPlatform.Infrastructure --startup-project TaxAppealPlatform.Presentation
   ```

5. **Run the application**
   ```bash
   dotnet run --project TaxAppealPlatform.Presentation
   ```

6. **Seed the database** (automatic in Development mode)
   - The database is automatically seeded on first run in Development mode
   - Seeding creates:
     - 50 Agents
     - 5,000+ Customers
     - 10,000+ Properties
     - 8,000+ Tax Appeals
     - Appeal Documents & Audit Logs

### Manual Seeding

To re-seed the database:

```bash
# Delete the database file
rm taxappeal.db

# Run the application (seeding happens automatically in Development)
dotnet run --project TaxAppealPlatform.Presentation
```

## 🏛️ Architecture Details

### Domain Layer

**Purpose**: Contains business entities and domain logic. No framework dependencies.

**Key Components**:
- **Entities**: `Agent`, `Customer`, `Property`, `TaxAppeal`, `AppealDocument`, `AuditLog`
- **Value Objects**: `Address`, `Money`
- **Domain Events**: `TaxAppealFiledEvent`, `TaxAppealDecidedEvent`
- **Domain Exceptions**: Base exception class for domain errors

**Design Principles**:
- Entities encapsulate business logic (e.g., `Property.ChangeOwner()`, `TaxAppeal.CalculateEstimatedSavings()`)
- No EF Core attributes or framework concerns
- Invariants enforced at construction time

### Application Layer

**Purpose**: Contains use cases, DTOs, and application services. Orchestrates domain logic.

**Key Components**:
- **Use Cases**: `FileTaxAppealUseCase`, `GetAgentDashboardQuery`
- **DTOs**: Request/Response objects for data transfer
- **Repository Interfaces**: Defined here, implemented in Infrastructure
- **Validators**: FluentValidation validators for input validation
- **Services**: `ITaxAppealService`, `IAgentService`

**Design Principles**:
- No EF Core types in DTOs
- Use cases coordinate repositories and domain logic
- Validation happens here (FluentValidation)

### Infrastructure Layer

**Purpose**: Implements persistence, caching, and external services.

**Key Components**:
- **EF Core DbContext**: `ApplicationDbContext` with entity configurations
- **Repositories**: Implementations of Application layer interfaces
- **Unit of Work**: Transaction management
- **Caching**: `ICacheService` with in-memory implementation
- **Database Seeder**: Heavy realistic data generation

**Design Principles**:
- All EF Core mapping in separate configuration classes
- Repository pattern with async/await
- Bulk operations for performance

### Presentation Layer

**Purpose**: Handles HTTP requests, views, and user interaction.

**Key Components**:
- **Controllers**: Thin controllers that delegate to Application services
- **Views**: Razor views with ViewModels
- **Middleware**: Correlation ID, request logging, global exception handling
- **Filters**: Validation, exception handling
- **ASP.NET Identity**: Authentication and authorization

**Design Principles**:
- Controllers contain no business logic
- ViewModels for views (not domain entities)
- Output caching for performance

## 🎯 Key Features

### 1. Clean Architecture

- **Strict Dependency Rule**: Outer layers depend on inner layers only
- **Domain Independence**: Domain layer has zero framework dependencies
- **Interface-Based Design**: Application defines interfaces, Infrastructure implements

### 2. Heavy Data Seeding

- **5,000+ Customers** with realistic names and addresses
- **10,000+ Properties** with varied types and values
- **8,000+ Tax Appeals** in various states
- **Efficient Bulk Operations**: Uses batch processing for performance

### 3. Multi-Level Caching

- **Application-Level Caching**: `ICacheService` for frequently accessed data
- **Output Caching**: ASP.NET Core output caching for dashboard pages
- **Cache Invalidation**: Manual invalidation when data changes
- **Caching Strategies**: Absolute vs. sliding expiration with comments

### 4. Performance Optimization

- **AsNoTracking()**: Used in read-only queries
- **Pagination**: All list queries support pagination
- **Indexes**: Database indexes on frequently queried columns
- **Projection**: DTOs used instead of full entities

### 5. Comprehensive Documentation

- **Inline Comments**: Every file, class, and method has comments explaining **why**, not just **what**
- **Architecture Documentation**: See `ARCHITECTURE.md`
- **Interview Cheat Sheet**: See `INTERVIEW_CHEATSHEET.md`

## 🔧 Configuration

### Connection String

Edit `TaxAppealPlatform.Presentation/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taxappeal.db"
  }
}
```

### Cache Settings

```json
{
  "CacheSettings": {
    "DefaultAbsoluteExpirationMinutes": 60,
    "DefaultSlidingExpirationMinutes": 15,
    "AgentListCacheMinutes": 30,
    "DashboardCacheMinutes": 5
  }
}
```

## 🧪 Testing

### Run Unit Tests

```bash
dotnet test TaxAppealPlatform.Tests
```

### Run Integration Tests

```bash
dotnet test TaxAppealPlatform.Tests --filter Category=Integration
```

## 🐳 Docker Support

### Build Docker Image

```bash
docker build -t taxappeal-platform .
```

### Run with Docker Compose

```bash
docker-compose up
```

This starts:
- The application
- Optional Redis cache (if configured)

## 📊 Request Flow

1. **HTTP Request** → Middleware (Correlation ID, Logging)
2. **Controller** → Validates input, calls Application service
3. **Application Service** → Validates with FluentValidation, coordinates repositories
4. **Repository** → Queries database using EF Core
5. **Domain Entity** → Executes business logic
6. **Response** → DTO mapped to ViewModel, returned as view or JSON

## 🔐 Authentication & Authorization

- **ASP.NET Identity** configured in Infrastructure
- **Roles**: Admin, Agent
- **Authorization**: Role-based access control

## 📝 Code Quality

- **SOLID Principles**: Applied throughout
- **DRY**: No code duplication
- **Separation of Concerns**: Each layer has a single responsibility
- **Comprehensive Comments**: Explains design decisions, not just code

## 🚦 Performance Considerations

### Database

- Indexes on frequently queried columns
- Pagination for all list queries
- `AsNoTracking()` for read-only operations

### Caching

- **Absolute Expiration**: For data that changes infrequently (e.g., agent list)
- **Sliding Expiration**: For frequently accessed data (e.g., dashboard)
- **Cache Invalidation**: Manual invalidation on data changes

### Query Optimization

- Project to DTOs (not full entities)
- Use `Include()` sparingly (avoid N+1 problems)
- Batch operations for bulk inserts

## 📚 Additional Documentation

- **[ARCHITECTURE.md](ARCHITECTURE.md)**: Detailed architecture explanation
- **[INTERVIEW_CHEATSHEET.md](INTERVIEW_CHEATSHEET.md)**: Interview preparation guide

## 🤝 Contributing

This is an interview preparation project. Key areas to understand:

1. **Clean Architecture**: How layers interact
2. **Domain-Driven Design**: Entities and value objects
3. **Repository Pattern**: Abstraction over persistence
4. **Caching Strategies**: When and how to cache
5. **Performance**: Query optimization, bulk operations

## 📄 License

This project is for educational and interview preparation purposes.

## 🙏 Acknowledgments

Built following Clean Architecture principles by Robert C. Martin (Uncle Bob).

