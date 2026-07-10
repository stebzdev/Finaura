# Finaura

Finaura is a portfolio project built with .NET.

The project simulates a financial reporting platform where users can import financial positions, validate data, review errors and approve a report before submission.

The main goal is to demonstrate practical, production-oriented .NET development through a realistic business scenario.

> All companies, financial data, business rules and workflows used in this project are fictional.

## Project goals

Finaura aims to demonstrate:

- Domain modelling
- Business rule validation
- ASP.NET Core API development
- Entity Framework Core
- Automated testing
- Clear separation of responsibilities
- Error handling
- External service integration
- Continuous integration

The project will be developed incrementally, introducing new technologies only when they provide a concrete benefit.

## Core workflow

The application will allow users to:

1. Create a reporting period
2. Import financial positions
3. Execute validation rules
4. Review errors and warnings
5. Correct invalid data
6. Approve a valid report
7. Submit the report

## Reporting status

A reporting period can move through the following states:

```text
Draft
Imported
ValidationFailed
Validated
Approved
Submitted
```

Example workflow:

```text
Draft
  |
  v
Imported
  |
  v
ValidationFailed
  |
  v
Validated
  |
  v
Approved
  |
  v
Submitted
```

Some example business rules are:

- A new report starts in the `Draft` state
- A report cannot be validated before data has been imported
- A report cannot be approved if blocking validation errors exist
- A report must be approved before it can be submitted
- A submitted report cannot be modified
- The user who prepares a report cannot approve the same report

## Architecture

Finaura will initially be developed as a modular monolith divided into four main projects:

```text
src/
├── Finaura.Api
├── Finaura.Application
├── Finaura.Domain
└── Finaura.Infrastructure

tests/
├── Finaura.Domain.Tests
└── Finaura.IntegrationTests
```

### Finaura.Domain

The Domain project contains the core business model.

It includes:

- Entities
- Value objects
- Business rules
- Domain exceptions
- Domain events

The Domain project does not depend on Entity Framework Core or other infrastructure technologies.

### Finaura.Application

The Application project contains the application use cases and persistence logic.

It includes:

- Commands and queries
- Application services
- Use case handlers
- Entity Framework Core
- `FinauraDbContext`
- Entity configurations
- Database migrations
- Transaction management
- Query projections

Entity Framework Core is used directly inside the Application project.

This decision avoids unnecessary repository abstractions and allows application use cases to use LINQ queries, projections, change tracking and transactions directly.

Example structure:

```text
Finaura.Application/
├── Common/
│   └── Persistence/
│       ├── FinauraDbContext.cs
│       ├── Configurations/
│       └── Migrations/
│
└── ReportingPeriods/
    ├── Create/
    ├── GetById/
    ├── Validate/
    ├── Approve/
    └── Submit/
```

The `DbContext` must only be used inside the Application layer and must not be accessed directly by API controllers.

### Finaura.Infrastructure

The Infrastructure project contains implementations for external systems and technical services that are not part of the core database access.

It may include:

- File storage
- Email services
- External APIs
- Authentication providers
- Background processing
- Message queues
- Document generation
- System clock implementation

Interfaces required by the application are defined in `Finaura.Application`, while their implementations are placed in `Finaura.Infrastructure`.

Example:

```text
Finaura.Application
└── Abstractions/
    └── IFileStorage.cs

Finaura.Infrastructure
└── FileStorage/
    └── LocalFileStorage.cs
```

### Finaura.Api

The API project is the application entry point.

It includes:

- HTTP endpoints
- Controllers
- Request and response models
- Dependency injection configuration
- Authentication configuration
- OpenAPI documentation
- Error response mapping

API controllers should remain thin and delegate business operations to the Application layer.

## Project dependencies

The intended dependency direction is:

```text
Finaura.Api ------------> Finaura.Application
Finaura.Api ------------> Finaura.Infrastructure

Finaura.Infrastructure -> Finaura.Application
Finaura.Application ----> Finaura.Domain
```

The following dependencies are not allowed:

```text
Finaura.Domain ---------> Finaura.Application
Finaura.Domain ---------> Finaura.Infrastructure
Finaura.Application ----> Finaura.Infrastructure
```

This keeps the Domain independent and prevents circular dependencies.

## Persistence approach

Finaura does not initially use generic repository or unit of work abstractions.

Entity Framework Core already provides:

- Change tracking
- Identity map
- Query composition
- Transaction support
- Unit of work behaviour through `DbContext`
- Collection access through `DbSet<T>`

Application handlers can therefore use `FinauraDbContext` directly.

Example:

```csharp
public sealed class CreateReportingPeriodHandler
{
    private readonly FinauraDbContext _dbContext;

    public CreateReportingPeriodHandler(
        FinauraDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(
        CreateReportingPeriodCommand command,
        CancellationToken cancellationToken)
    {
        var reportingPeriod = ReportingPeriod.Create(
            command.CompanyName,
            command.ReferenceDate);

        _dbContext.ReportingPeriods.Add(reportingPeriod);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return reportingPeriod.Id;
    }
}
```

Queries can use direct projections without loading complete domain entities when they are not required:

```csharp
var result = await _dbContext.ReportingPeriods
    .AsNoTracking()
    .Where(report => report.Id == request.Id)
    .Select(report => new ReportingPeriodResponse(
        report.Id,
        report.CompanyName,
        report.ReferenceDate,
        report.Status))
    .SingleOrDefaultAsync(cancellationToken);
```

## Planned technology stack

- .NET
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- OpenAPI
- xUnit
- Testcontainers
- Docker
- GitHub Actions

Additional technologies may be introduced later:

- OpenTelemetry
- .NET Aspire
- Background workers
- Message queues
- Authentication and authorization

Technologies will be added only when required by an implemented feature.

## Initial validation rules

The first validation rules may include:

| Rule                                    | Severity |
| --------------------------------------- | -------- |
| Position identifier is missing          | Error    |
| Position identifier is duplicated       | Error    |
| Currency is not supported               | Error    |
| Counterparty is missing                 | Error    |
| Exposure amount is negative             | Warning  |
| Exposure exceeds a configured threshold | Warning  |

Validation results may use the following severities:

```csharp
public enum ValidationSeverity
{
    Information,
    Warning,
    Error
}
```

A report cannot be approved while validation results contain blocking errors.

## Testing strategy

Finaura will include different types of automated tests.

### Domain tests

Domain tests verify business behaviour without accessing the database.

Examples:

- A new reporting period starts in the `Draft` state
- A report cannot be approved when blocking errors exist
- A submitted report cannot be modified
- A report cannot be submitted before approval

### Integration tests

Integration tests verify the complete application flow using a real PostgreSQL database.

They will cover:

- API endpoints
- Entity Framework Core mappings
- Database persistence
- Transactions
- Validation workflows
- Concurrency conflicts
- Error responses

Entity Framework Core should not be mocked. Integration tests will use a real database instance through Testcontainers.

## Planned API endpoints

The first API endpoints may include:

```http
POST /api/reporting-periods
GET  /api/reporting-periods/{id}

POST /api/reporting-periods/{id}/imports
POST /api/reporting-periods/{id}/validate
POST /api/reporting-periods/{id}/approve
POST /api/reporting-periods/{id}/submit
```

The API will return consistent error responses using the Problem Details format.

## Initial roadmap

### Phase 1 — Project foundation

- [x] Create the GitHub repository
- [x] Add the initial README
- [ ] Create the .NET solution
- [ ] Create the initial project structure
- [ ] Configure project dependencies
- [ ] Add shared build configuration

### Phase 2 — Domain model

- [ ] Model `ReportingPeriod`
- [ ] Model `ReportingStatus`
- [ ] Implement status transitions
- [ ] Add domain exceptions
- [ ] Add the first domain unit tests

### Phase 3 — Persistence

- [ ] Add Entity Framework Core to `Finaura.Application`
- [ ] Create `FinauraDbContext`
- [ ] Configure PostgreSQL
- [ ] Add entity configurations
- [ ] Create the first database migration
- [ ] Add integration tests

### Phase 4 — API

- [ ] Create reporting period endpoints
- [ ] Add request validation
- [ ] Add Problem Details error handling
- [ ] Add OpenAPI documentation

### Phase 5 — Import and validation

- [ ] Implement CSV import
- [ ] Model financial positions
- [ ] Implement validation rules
- [ ] Store validation results
- [ ] Prevent invalid report approvals

### Phase 6 — Approval workflow

- [ ] Add report approval
- [ ] Add report submission
- [ ] Add user roles
- [ ] Enforce separation of duties
- [ ] Add authorization tests

### Phase 7 — Production-oriented features

- [ ] Add optimistic concurrency
- [ ] Add audit tracking
- [ ] Add structured logging
- [ ] Add background processing
- [ ] Add Docker support
- [ ] Add GitHub Actions
- [ ] Publish the first release

## Project status

Finaura is currently under development.

The first milestone focuses on creating the solution structure and modelling the core reporting domain through automated tests.

## Disclaimer

Finaura is a personal portfolio and educational project.

It is not intended for real financial reporting, regulatory compliance, investment decisions or production financial operations.
