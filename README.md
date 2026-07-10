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

The Finaura workflow is based on a `ReportingPeriod`, which represents the reporting process for a specific reporting entity and reference period.

### 1. Create a reporting period

The client first creates a new reporting period:

```http
POST /api/reporting-periods
```

Example request:

```json
{
  "reportingEntityId": "2fac9769-13e7-4c19-9d57-07117130e9b5",
  "referenceYear": 2026,
  "referenceMonth": 6
}
```

The API creates the reporting period and returns its identifier:

```json
{
  "id": "54f8aac4-778f-41fd-9a91-f91321e664e4",
  "reportingEntityId": "2fac9769-13e7-4c19-9d57-07117130e9b5",
  "referenceYear": 2026,
  "referenceMonth": 6,
  "status": "Draft"
}
```

The returned GUID is used by the client for all subsequent operations on the reporting period.

A newly created reporting period always starts in the `Draft` state.

### 2. Upload the first Excel file

The client uploads an Excel file containing the financial positions:

```http
POST /api/reporting-periods/{reportingPeriodId}/imports
```

The system:

- stores the original Excel file;
- creates a new import record;
- reads the rows contained in the file;
- writes the imported financial positions to the database;
- marks the new import as the current version;
- moves the reporting period to the `Imported` state.

The first uploaded file creates import version `1`.

### 3. Validate the imported data

The client starts the validation process:

```http
POST /api/reporting-periods/{reportingPeriodId}/validate
```

The system executes the configured validation rules against the financial positions stored in the database.

If blocking errors are found, the reporting period moves to:

```text
ValidationFailed
```

If no blocking errors are found, it moves to:

```text
Validated
```

Warnings can be reported without preventing the reporting period from becoming valid.

### 4. Upload a corrected version

Before approval, the client can upload a corrected Excel file using the same reporting period identifier:

```http
POST /api/reporting-periods/{reportingPeriodId}/imports
```

The new file does not physically overwrite the previous file.

Instead, the system creates a new import version:

```text
Import version 1 -> Historical
Import version 2 -> Current
```

The previous file remains available for audit and traceability.

Uploading a new version:

- replaces the active financial positions;
- invalidates previous validation results;
- increments the import version;
- requires a new validation;
- moves the reporting period back to the `Imported` state.

A new Excel file can be uploaded while the reporting period is in one of the following states:

```text
Draft
Imported
ValidationFailed
ChangesRequested
Validated
```

If a new file is uploaded while the reporting period is already `Validated`, the successful validation is invalidated and must be executed again.

### 5. Approve the reporting period

A validated reporting period can be approved:

```http
POST /api/reporting-periods/{reportingPeriodId}/approve
```

Before approval, the system verifies that:

- the reporting period is in the `Validated` state;
- no blocking validation errors exist;
- the current import version is the same version that was successfully validated;
- the user has permission to approve the report;
- the user approving the report is not the same user who prepared it.

After approval, the reporting period moves to:

```text
Approved
```

New Excel uploads are no longer allowed after approval.

### 6. Submit the reporting period

An approved reporting period can be submitted:

```http
POST /api/reporting-periods/{reportingPeriodId}/submit
```

After submission, the reporting period moves to:

```text
Submitted
```

A submitted reporting period is considered complete and cannot be modified.

### Workflow overview

```text
Create reporting period
          |
          v
        Draft
          |
          | Upload Excel v1
          v
       Imported
          |
          | Validate
          v
  +------------------+
  |                  |
  v                  v
ValidationFailed   Validated
  |                  |
  | Upload Excel v2  | Upload Excel v2
  +------------------+
          |
          v
       Imported
          |
          | Validate again
          v
       Validated
          |
          | Approve
          v
       Approved
          |
          | Submit
          v
       Submitted
```

The same `ReportingPeriod` GUID is used throughout the entire workflow.

Each new Excel file creates a new import version within the same reporting period until the report is approved.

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
