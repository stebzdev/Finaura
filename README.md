# Finaura

Finaura is a portfolio project built with .NET 11 that simulates a
financial reporting platform.

The platform is designed around a reporting workflow where users manage
reporting entities and reporting periods, import financial positions,
validate data, review errors, approve reports and submit them.

The project is developed as a production-oriented backend application,
with a strong focus on domain modelling, architecture, automated
testing, security, caching, observability and maintainability.

> All companies, financial data, business rules and workflows used in
> this project are fictional.

Want to try Finaura without building the source code? See the
[Quick start with Docker Compose](#quick-start-with-docker-compose) guide.

## Project goals

Finaura aims to demonstrate:

-   Domain-driven modelling with entities and value objects
-   Clean Architecture combined with Vertical Slice Architecture
-   ASP.NET Core Minimal API development
-   Entity Framework Core with PostgreSQL
-   Authentication and policy-based authorization
-   OAuth 2.0 and OpenID Connect integration with Keycloak
-   Distributed and in-memory caching
-   Automated unit, integration and architecture testing
-   Consistent error handling using Problem Details
-   Local development orchestration with .NET Aspire
-   Containerized environments with Docker and Docker Compose
-   Versioned container images published to GitHub Container Registry
-   External service integration
-   Continuous integration and production-oriented development practices
-   Shared build configuration through `Directory.Build.props`
-   Central Package Management through `Directory.Packages.props`
-   Consistent repository-wide code style and formatting through `.editorconfig`

The project is developed incrementally, introducing new technologies and
architectural patterns only when they provide a concrete benefit.

## Current status

The complete reporting workflow is implemented, from reporting entity and
period creation through Excel import, validation, approval, submission and
email notification. The automated test suite, including both end-to-end
workflow scenarios, passes.

The application currently includes:

-   Clean Architecture combined with Vertical Slice Architecture
-   `ReportingEntity`, `ReportingPeriod`, `ReportingImport`,
    `FinancialPosition` and persisted reporting validation issue domain models
-   Strongly typed identifiers and domain value objects, including
    `ReferencePeriod`
-   Versioned reporting imports within a reporting period
-   Multipart `.xlsx` upload through
    `POST /api/reporting-periods/{reportingPeriodId}/imports`
-   Basic upload validation for empty files, file extension and maximum size
-   Filesystem-backed storage for original imported files
-   Database transaction handling with filesystem compensation when an import
    operation fails
-   Persistent Docker volume for reporting import files in the containerized
    environment
-   Excel workbook parsing with ClosedXML
-   Dynamic Excel header mapping independent from physical column order
-   Row-level parsing with recoverable parse errors
-   Separation between structural parsing errors and business validation rules
-   Integration of Excel parsing into the reporting import registration workflow
-   Financial position creation and persistence from successfully parsed rows
-   Source-row tracking for imported financial positions
-   Persistence of business-invalid but structurally readable values so that
    validation can report them explicitly
-   Corrected-import handling with version preservation and historical
    financial positions and validation issues
-   PostgreSQL persistence with Entity Framework Core
-   Database migrations
-   Reporting entity creation and retrieval
-   Reporting period creation and retrieval, including the current import
    and its validation issues
-   Reporting period validation through
    `POST /api/reporting-periods/{reportingPeriodId}/validate`
-   Persisted validation issues associated with the validated import version
-   Reporting period approval through
    `POST /api/reporting-periods/{reportingPeriodId}/approve`
-   Reporting period submission through
    `POST /api/reporting-periods/{reportingPeriodId}/submit`
-   Workflow transitions through `Draft`, `Imported`, `ValidationFailed`,
    `Validated`, `Approved` and `Submitted`
-   Best-effort SMTP submission notifications with MailKit
-   Mailpit for local email inspection in Aspire and Docker Compose
-   Configuration-driven SMTP settings and startup options validation
-   API route groups organized by feature using `MapGroup`
-   End-to-end API workflow tests with real Excel parsing, PostgreSQL and
    Mailpit
-   Duplicate reporting entity and reporting period protection
-   Consistent application errors using a Result pattern
-   Problem Details HTTP error responses
-   Global exception handling
-   Keycloak authentication using OAuth 2.0 and OpenID Connect
-   JWT Bearer authentication for the API
-   Role-based and policy-based authorization
-   `Admin`, `Reviewer` and `User` application roles
-   HybridCache with local in-memory caching and Redis distributed caching
-   Cache-aside retrieval of reporting entities
-   Reporting validation rules for required and supported values, duplicate
    codes, negative amounts and empty imports
-   Composite-based validation rule orchestration through
    `IReportingValidationRule`
-   Keyed dependency injection for composing leaf validation rules without
    coupling consumers to individual rule implementations
-   Local development orchestration with .NET Aspire
-   PostgreSQL, Redis, Keycloak and Mailpit resources managed through Aspire
-   Automated Entity Framework Core database migrations
-   OpenAPI documentation
-   Scalar API documentation
-   Central Package Management
-   Shared MSBuild configuration through `Directory.Build.props`
-   Repository-wide code style rules through `.editorconfig`
-   Extensive automated tests across Domain, Application, Infrastructure,
    API and Architecture test projects
-   Test doubles and NSubstitute where appropriate
-   Repository-wide static analysis with .NET SDK analyzers,
    Meziantou.Analyzer, Roslynator.Analyzers and SonarAnalyzer.CSharp
-   Analyzer severity and code-quality rules configured centrally through
    `.editorconfig`
-   Static code analysis, coverage reporting and Quality Gate enforcement
    with SonarQube Cloud
-   GitHub Actions continuous integration
-   Automated test coverage collection
-   SonarQube Cloud analysis integrated into the CI pipeline
-   SonarQube Quality Gate enforcement in CI
-   Docker Compose environment with PostgreSQL, Redis, Keycloak, database
    migrations, Seq, Mailpit and the Finaura API
-   Dedicated container images for the API, database migrations and Keycloak
-   Automated container image publication to GitHub Container Registry
-   Custom Keycloak image with automatic realm bootstrap
-   Structured application logging using `ILogger<T>`
-   OpenTelemetry observability for logs, traces and metrics
-   ASP.NET Core, `HttpClient` and Entity Framework Core tracing
-   Seq integration for structured logs and distributed traces

All endpoints and workflow transitions in the original implementation scope
are complete and covered by automated tests.

## API endpoints

All endpoints in the original reporting workflow are implemented.

| Method | Route | Authorization |
| --- | --- | --- |
| POST | `/api/reporting-entities` | Admin |
| GET | `/api/reporting-entities/{id}` | Authenticated |
| POST | `/api/reporting-periods` | User, Admin |
| GET | `/api/reporting-periods/{reportingPeriodId}` | Authenticated |
| POST | `/api/reporting-periods/{reportingPeriodId}/imports` | User, Admin |
| POST | `/api/reporting-periods/{reportingPeriodId}/validate` | User, Admin |
| POST | `/api/reporting-periods/{reportingPeriodId}/approve` | Reviewer, Admin |
| POST | `/api/reporting-periods/{reportingPeriodId}/submit` | Reviewer, Admin |

Import history, import detail and original-file download endpoints are outside
the completed scope. The API uses consistent Problem Details responses for
application and domain errors.

## Core workflow

The following workflow describes the implemented business process for
Finaura.

The Finaura workflow is based on a `ReportingPeriod`, which represents
the reporting process for a specific reporting entity and reference
period.

### 1. Create a reporting period

The client first creates a new reporting period:

``` http
POST /api/reporting-periods
```

Example request:

``` json
{
  "reportingEntityId": "2fac9769-13e7-4c19-9d57-07117130e9b5",
  "referenceYear": 2026,
  "referenceMonth": 6
}
```

The API creates the reporting period and returns its identifier.

A newly created reporting period always starts in the `Draft` state.

The same reporting period identifier is used for all subsequent
operations.

### 2. Upload the first Excel file

The client uploads an Excel file containing the financial positions:

``` http
POST /api/reporting-periods/{reportingPeriodId}/imports
```

The current upload workflow:

-   validates the uploaded file at the HTTP boundary;
-   buffers the uploaded content so parsing and storage can consume independent
    streams;
-   parses the Excel workbook before database/file persistence;
-   rejects structurally invalid workbooks and rows containing parse errors;
-   creates a versioned `ReportingImport` record;
-   creates `FinancialPosition` records from successfully parsed rows;
-   stores the original Excel file;
-   persists the import, financial positions and reporting period changes to
    PostgreSQL;
-   compensates filesystem changes if the database operation fails;
-   moves the reporting period to the `Imported` state.

The first uploaded file creates import version `1`.

Business-invalid but structurally readable values are intentionally persisted.
This keeps parsing separate from business validation and allows the validation
workflow to report issues against the original Excel source row.

#### Sample data

A sample Excel file is available in the repository to demonstrate the expected
file format and test the reporting data import functionality:

-   [Reporting import sample](samples/reporting-import-sample.xlsx)

The workbook is intended to contain valid synthetic financial positions that
can be used to test the import and validation endpoints through the Scalar API
interface and continue through the successful reporting workflow.

To use the sample, create a reporting period and upload the workbook through
`POST /api/reporting-periods/{reportingPeriodId}/imports`.

### 3. Validate the imported data

The client starts the validation process:

``` http
POST /api/reporting-periods/{reportingPeriodId}/validate
```

The system executes the configured validation rules against the
financial positions associated with the current import. Validation issues are
persisted against that import version and returned by the validation endpoint.

If blocking errors are found, the reporting period moves to:

``` text
ValidationFailed
```

If no blocking errors are found, it moves to:

``` text
Validated
```

Warnings can be reported without preventing the reporting period from
becoming valid.

### 4. Upload a corrected version

Before approval, the client can upload a corrected Excel file using the
same reporting period identifier:

``` http
POST /api/reporting-periods/{reportingPeriodId}/imports
```

The new file does not physically overwrite the previous file.

Instead, the system creates a new import version:

``` text
Import version 1 -> Historical
Import version 2 -> Current
```

The previous file remains stored for auditability and traceability, while the
new import receives the next sequential version and moves the reporting period
back to the `Imported` state.

A new Excel file can be uploaded while the reporting period is in one of
the following states:

``` text
Draft
Imported
ValidationFailed
Validated
```

A corrected upload preserves the previous import, its financial positions and
its validation issues as historical data. The new import becomes current,
receives its own financial positions, contains no validation issues until it is
validated and moves the reporting period back to `Imported`.

Validation always operates on the current import version, so a corrected upload
must be validated again before approval.

### 5. Approve the reporting period

A validated reporting period can be approved:

``` http
POST /api/reporting-periods/{reportingPeriodId}/approve
```

Approval requires the `Validated` state and an authorized `Reviewer` or
`Admin`. Since a corrected import resets the reporting period to `Imported`,
a successful validation of the current import is required before approval.

After approval, the reporting period moves to:

``` text
Approved
```

New Excel uploads are no longer allowed after approval.

### 6. Submit the reporting period

An approved reporting period can be submitted:

``` http
POST /api/reporting-periods/{reportingPeriodId}/submit
```

After submission, the reporting period moves to:

``` text
Submitted
```

Submission requires the `Approved` state and an authorized `Reviewer` or
`Admin`. Once the status has been persisted, the application attempts to send
a notification email to a configured recipient using SMTP. Email delivery is
best-effort: a failure or timeout is logged but does not invalidate the
already committed submission.

A submitted reporting period is considered complete and cannot be modified.

### 7. Retrieve the reporting period

An authenticated client can inspect the current workflow state at any time:

``` http
GET /api/reporting-periods/{reportingPeriodId}
```

The response contains the reporting period identifier, reporting entity
identifier, reference year and month, status, and the current import (if any),
including its identifier, version, original filename and validation issues.
Historical imports and their validation issues remain stored but are not
included in this response.

### Workflow overview

```mermaid
flowchart TD
    A[Create reporting period] --> B[Draft]
    B -->|Upload Excel v1| C[Imported]
    C --> D{Validate}
    D -->|Blocking errors| E[ValidationFailed]
    D -->|No blocking errors| F[Validated]
    E -->|Upload corrected Excel| C
    F -->|Upload replacement Excel| C
    F -->|Approve| G[Approved]
    G -->|Submit| H[Submitted]
    H --> I[Best-effort email notification]
    classDef success fill:#dcfce7,stroke:#15803d,color:#14532d
    classDef failure fill:#fee2e2,stroke:#b91c1c,color:#7f1d1d
    class E failure
    class F,G,H success
```

The same `ReportingPeriod` identifier is used throughout the entire workflow.
Each new Excel file creates a new import version within the same reporting
period until the report is approved. The notification is an ancillary action
after submission, not a workflow state or a prerequisite for submission.

## Reporting status

A reporting period can move through the following states:

``` text
Draft
Imported
ValidationFailed
Validated
Approved
Submitted
```

Some example business rules are:

-   A new report starts in the `Draft` state
-   A report cannot be validated before data has been imported
-   A report cannot be approved if blocking validation errors exist
-   A report must be approved before it can be submitted
-   A submitted report cannot be modified

## Quick start with Docker Compose

Finaura can be run as a standalone demo environment using Docker Compose
and prebuilt container images published to GitHub Container Registry
(GHCR).

No repository clone, .NET SDK, Visual Studio or .NET Aspire installation
is required.

### Prerequisites

-   Docker with Docker Compose v2 support (for example, Docker Desktop)
-   Internet access to download the container images
-   The following two files from this repository:
    -   [docker-compose.yml](docker-compose.yml)
    -   [Reporting import sample](samples/reporting-import-sample.xlsx)

Download both files into a local directory, for example `FinauraDemo`.
Make sure that Docker is running and that the required host ports are
available. Do not run the Aspire and Docker Compose environments at the
same time, as their published ports may conflict.

### 1. Start the application

Open a terminal in the directory containing the downloaded files and run:

``` bash
docker compose pull
docker compose up -d
```

Docker Compose creates the network and named volumes, starts the
infrastructure services, initializes the Keycloak realm on first startup
and applies the database migrations before starting the API.

Check the status of the containers:

``` bash
docker compose ps -a
```

The `finaura-migrations` container is expected to exit with code `0`
after successfully applying the migrations. Allow Keycloak to finish
initializing before attempting to authenticate.

#### Run a specific release

Select a published version from the
[GitHub Releases](https://github.com/stebzdev/Finaura/releases) page.
Use the Compose file and Excel sample from the corresponding Git tag.
For a release-specific demo, all three Finaura images should resolve to
the selected numeric version tag (without the `v` prefix), rather than
`latest`. If necessary, set the release tag in your local Compose
configuration.

For example, the original `v1.0.0` release uses:

``` text
ghcr.io/stebzdev/finaura-api:1.0.0
ghcr.io/stebzdev/finaura-migrations:1.0.0
ghcr.io/stebzdev/finaura-keycloak:1.0.0
```

Verify the resolved image references before pulling and starting them:

``` bash
docker compose config --images
docker compose pull
docker compose up -d
```

Use a new demo environment or fresh volumes when switching between
incompatible releases. Existing database migrations are not automatically
rolled back when moving to an older application version.

### 2. Access the application

| Service | URL |
| --- | --- |
| Scalar API documentation | [http://localhost:8081/scalar/v1](http://localhost:8081/scalar/v1) |
| OpenAPI document | [http://localhost:8081/openapi/v1.json](http://localhost:8081/openapi/v1.json) |
| Keycloak Admin Console | [http://localhost:8080/admin/](http://localhost:8080/admin/) |
| Seq | [http://localhost:5341](http://localhost:5341) |
| Mailpit | [http://localhost:8025](http://localhost:8025) |

PostgreSQL and Redis are also accessible from the host at
`localhost:5432` and `localhost:6379`, respectively.

All published service ports are bound to the local loopback interface.

### 3. Authenticate through Scalar

Open [Scalar](http://localhost:8081/scalar/v1) and follow these steps:

1. Open the authentication section and select the `authorizationCode` tab.
2. Enter `finaura-api` as the client ID, if requested.
3. Start the authorization flow and sign in through the Keycloak login
   page in the `finaura` realm using one of the demo accounts below.

The realm includes three demo accounts:

| Username | Password | Application role |
| --- | --- | --- |
| `finaura.admin` | `finaura.admin` | Admin |
| `finaura.user` | `finaura.user` | User |
| `finaura.reviewer` | `finaura.reviewer` | Reviewer |

For the simplest demonstration, use `finaura.admin` throughout the
entire workflow. The `Admin` role can perform all the reporting
operations described below.

To demonstrate role-based authorization, use the `User` role for
reporting period creation, import and validation, and the `Reviewer`
role for approval and submission.

To switch between demo users:

1. Remove the current authorization in Scalar.
2. [Sign out of the Keycloak session](http://localhost:8080/realms/finaura/protocol/openid-connect/logout)
   and confirm the logout if prompted.
3. Return to Scalar, select the `authorizationCode` tab and authenticate
   using another demo account.

This prevents Keycloak from automatically reusing the previous Single
Sign-On (SSO) session. Alternatively, use separate browser profiles to
maintain independent sessions for different users.

The Keycloak Admin Console uses separate bootstrap administrator
credentials (`admin` / `admin`). It is not necessary to access the
Admin Console to complete the reporting workflow.

All these credentials are intended exclusively for local development
and demonstration.

### 4. Test the reporting workflow

All the following operations can be executed directly from Scalar.
Use the same reporting period identifier for each step after creation.

#### Create a reporting entity

Authorized role: `Admin`.

``` http
POST /api/reporting-entities
```

Example request:

``` json
{
  "name": "Demo Reporting Entity",
  "code": "DEMO-001"
}
```

Save the returned reporting entity identifier. If repeating the demo
without resetting the database, use a unique entity code or retrieve
the identifier of an existing entity.

#### Create a reporting period

Authorized roles: `User`, `Admin`.

``` http
POST /api/reporting-periods
```

Example request:

``` json
{
  "reportingEntityId": "<reporting-entity-id>",
  "referenceYear": 2026,
  "referenceMonth": 6
}
```

Replace `<reporting-entity-id>` with the actual identifier returned by
the previous operation.

Save the returned reporting period identifier. The initial reporting
status is `Draft`. When reusing an existing reporting entity, select
a reference period that has not already been created for that entity.

#### Import financial positions

Authorized roles: `User`, `Admin`.

``` http
POST /api/reporting-periods/{reportingPeriodId}/imports
```

Enter the reporting period identifier and select
`reporting-import-sample.xlsx` in Scalar's multipart file upload field.
Execute the request to upload the sample workbook.

Expected reporting status: `Imported`.

#### Validate the reporting period

Authorized roles: `User`, `Admin`.

``` http
POST /api/reporting-periods/{reportingPeriodId}/validate
```

The API executes the business validation rules against the imported
financial positions.

Expected reporting status with the valid sample: `Validated`.

#### Approve the reporting period

Authorized roles: `Reviewer`, `Admin`.

``` http
POST /api/reporting-periods/{reportingPeriodId}/approve
```

Expected reporting status: `Approved`.

#### Submit the reporting period

Authorized roles: `Reviewer`, `Admin`.

``` http
POST /api/reporting-periods/{reportingPeriodId}/submit
```

Expected reporting status: `Submitted`.

After persisting the submission, the application attempts to send an
email notification through Mailpit.

#### Retrieve the reporting period

Any authenticated user can execute:

``` http
GET /api/reporting-periods/{reportingPeriodId}
```

Verify that the response contains the `Submitted` status, the current
import (version `1` for the first upload) and its validation issues.

For more details about the business process, including the corrected
import scenario, see [Core workflow](#core-workflow).

### 5. Verify email notifications and observability

Open [Mailpit](http://localhost:8025) and inspect the submission
notification email sent from `finaura@example.com` to
`reporting@example.com`. The message contains the reporting period
identifier. Mailpit captures the email locally without delivering it
to a real recipient.

Open [Seq](http://localhost:5341) to explore structured application logs
and distributed traces, including API requests and database operations.

Container logs can also be inspected directly:

``` bash
docker compose logs -f finaura-api
```

Use `Ctrl+C` to stop following the logs without stopping the application.

### 6. Stop and restart the application

To stop and remove the containers while keeping the named volumes:

``` bash
docker compose down
```

PostgreSQL data, Keycloak runtime configuration, original reporting
import files and Seq events are retained. Redis cache entries and
Mailpit messages are not guaranteed to survive container recreation,
as these services do not use named persistent volumes in this setup.

To restart the environment with the existing data:

``` bash
docker compose up -d
```

To update the environment to the latest published container images,
download the latest Compose file and run:

``` bash
docker compose pull
docker compose up -d
```

An existing Keycloak realm is not automatically overwritten by the
bootstrap import when the Keycloak image is updated.

### 7. Reset the demo environment

To repeat the demonstration with a completely fresh environment, run
the following commands from the demo directory:

``` bash
docker compose down -v
docker compose up -d
```

> **Warning:** `docker compose down -v` permanently removes the named
> volumes belonging to the current Compose project, including reporting
> data, imported files, Keycloak configuration and Seq events. Use it
> only when the existing demo data is no longer needed.

The Docker Compose environment is designed for local development, testing
and demonstration. It is not intended for production use. See
[Docker and containerized environment](#docker-and-containerized-environment)
for additional technical details.

## Architecture

Finaura is structured as a modular monolith using Clean Architecture
principles combined with Vertical Slice Architecture.

The solution is organized into the following projects:

``` text
src/
├── Finaura.Api
├── Finaura.Application
├── Finaura.Domain
├── Finaura.Infrastructure
├── Finaura.AppHost
└── Finaura.ServiceDefaults

tests/
├── Finaura.Domain.Tests
├── Finaura.Application.Tests
├── Finaura.Infrastructure.Tests
├── Finaura.Architecture.Tests
└── Finaura.Api.Tests
```

Clean Architecture defines the dependency boundaries between the main
application layers, while Vertical Slice Architecture is used inside the
Application layer to organize code around individual use cases.

For example:

``` text
Finaura.Application/
├── Common/
│   ├── CQRS/
│   ├── Caching/
│   └── Persistence/
│
├── ReportingEntities/
│   ├── Create/
│   └── GetById/
│
├── ReportingPeriods/
│   ├── Create/
│   ├── GetById/
│   ├── Validate/
│   ├── Approve/
│   ├── Submit/
│   └── Notifications/
│
└── ReportingImports/
    ├── Parsing/
    ├── Register/
    ├── Storage/
    └── Validation/
        └── Rules/
```

Each feature contains the application code required to implement a
specific use case rather than being organized globally by technical
responsibility.

Finaura intentionally does not use MediatR. Commands, queries and their
handlers are implemented directly in the Application layer and invoked
explicitly by the API.

Entity Framework Core is also used directly by application handlers
rather than being hidden behind generic repository or unit of work
abstractions.

### Finaura.Domain

The Domain project contains the core business model and business rules.

It includes:

-   Entities
-   Value objects
-   Strongly typed identifiers
-   Domain exceptions
-   Domain business rules
-   Domain events when required by implemented features

The current domain includes concepts such as `ReportingEntity`,
`ReportingPeriod`, `ReportingImport` and `ReferencePeriod`.

The Domain project has no dependency on Entity Framework Core, ASP.NET
Core or infrastructure technologies.

### Finaura.Application

The Application project contains the application use cases and database
persistence logic.

Features are organized as vertical slices. Each slice contains the
commands, queries, handlers and result models required by a specific use
case.

The project also contains:

-   Entity Framework Core
-   `FinauraDbContext`
-   Entity configurations
-   Database migrations
-   Query logic
-   HybridCache integration
-   Cache serialization configuration
-   Transaction management when required
-   Shared application abstractions such as reporting import storage
-   Reporting import parsing contracts and parser result models
-   Financial position persistence and database mappings
-   Business validation rules for imported financial positions
-   Persisted validation issues associated with reporting import versions
-   Composite-based validation rule orchestration
-   Keyed dependency injection for composing validation rules
-   Reporting period validation, approval, submission and retrieval use cases
-   `IReportingSubmissionNotifier` as an abstraction for submission
    notifications
-   Structured, feature-specific logging with source-generated `LoggerMessage`
    methods

Entity Framework Core is used directly inside application handlers.

This avoids unnecessary repository abstractions and allows use cases to
take advantage of LINQ queries, projections, change tracking and
transactions directly.

The `DbContext` is confined to the Application layer and is not accessed
directly by API endpoints.

HybridCache is also used directly by application handlers when caching
provides a concrete benefit, without introducing a generic cache
abstraction that would merely wrap the framework API.

### Reporting validation

Business validation is intentionally separated from Excel parsing.

Parsing answers whether workbook content can be read and converted into the
expected technical types. Business validation determines whether successfully
parsed values are acceptable according to reporting rules.

Validation rules implement a common `IReportingValidationRule` contract.
Individual rules are composed through `ReportingValidationRuleComposite`,
which implements the same interface and applies the Composite pattern.

Leaf validation rules are registered as keyed services, while the Composite is
registered as the unkeyed `IReportingValidationRule`. Consumers therefore
depend on a single abstraction and do not need to know which individual rules
are currently configured.

The initial implemented rules cover:

-   required financial position codes;
-   duplicate financial position codes;
-   required financial position categories;
-   supported financial position categories;
-   required currencies;
-   supported currencies;
-   negative amounts as warnings;
-   empty imports.

Validation issues include a stable issue code, human-readable message,
severity, source row number when applicable and the affected field when the
issue belongs to a specific financial position property.

### Finaura.Infrastructure

The Infrastructure project contains implementations for external systems
and technical services outside the core database persistence.

It currently provides:

-   Redis as the distributed cache implementation used by HybridCache
-   Filesystem-backed storage for original reporting import files
-   ClosedXML-based parsing for imported Excel workbooks
-   SMTP submission notifications using MailKit behind the Application-layer
    `IReportingSubmissionNotifier` abstraction

The reporting import storage and parsing abstractions are defined in
`Finaura.Application`, while the filesystem-specific storage implementation
and the ClosedXML-specific parser live in `Finaura.Infrastructure`. The same
dependency direction applies to the MailKit submission notifier.

The Excel parser dynamically maps required worksheet headers, reads financial
position rows without depending on a fixed physical column order and
distinguishes fatal workbook or schema errors from recoverable row-level
parsing errors. Business validation remains a separate application concern.

Database persistence is intentionally not implemented in this project.
Entity Framework Core and `FinauraDbContext` belong to
`Finaura.Application`, where they can be used directly by application
handlers.

### Submission notifications

`MailKitReportingSubmissionNotifier` sends a plain-text email containing the
submitted reporting period identifier. SMTP settings and the fixed recipient
are supplied through configuration and bound to `SmtpOptions` and
`SubmissionNotificationOptions`, with validation at application startup.
Credentials are optional for local Mailpit usage and can be supplied through
external configuration or secrets for authenticated SMTP servers.

The submission handler persists the new status before invoking the notifier.
The notifier uses a bounded timeout for SMTP operations. Notification failures
are logged as warnings and do not roll back or change the successful business
operation. No background worker, durable notification queue or automatic retry
is implemented in the current version.

Mailpit captures development and test emails without delivering them to real
recipients. The same notifier implementation is used in Aspire, Docker
Compose and API integration tests; only its configuration changes.

### Finaura.Api

The API project is the HTTP entry point of the application.

It includes:

-   ASP.NET Core Minimal API endpoints
-   Request and response contracts
-   Multipart file upload handling
-   Dependency injection composition
-   JWT Bearer authentication
-   Policy-based authorization
-   OpenAPI documentation
-   Scalar API documentation
-   Problem Details error responses
-   Global exception handling

API endpoints remain thin and delegate business operations to handlers
in the Application layer.

Endpoint registration is organized by feature using ASP.NET Core `MapGroup`.
Reporting entities, reporting periods and reporting imports have dedicated
route groups with common prefixes, OpenAPI tags and authentication requirements.
Individual endpoints retain their use-case-specific authorization policies.
`Program.cs` delegates endpoint registration to a single `MapEndpoints()`
extension method.

External request and response models use transport-friendly primitive
types, while API endpoints map them to the corresponding domain and
application types.

### Finaura.AppHost

The AppHost project uses Aspire 17 to orchestrate the local development
environment. It uses `Microsoft.NET.Sdk` with explicit
`Aspire.Hosting.AppHost` and `Aspire.Hosting.Dotnet` package references.
The API and EF Core migration projects are registered by project path,
rather than through generated project resource types. The Aspire CLI
bundle provides the Dashboard and Developer Control Plane (DCP).

It currently coordinates:

-   Finaura API
-   PostgreSQL
-   pgAdmin
-   Redis
-   Keycloak
-   Seq
-   Mailpit through the Aspire Community Toolkit
-   Entity Framework Core database migrations

Aspire manages service discovery, connection strings and startup
dependencies between application resources.

Database migrations are automatically applied during application startup
before the API begins handling requests.

### Finaura.ServiceDefaults

The ServiceDefaults project contains shared .NET Aspire service
configuration used by application projects.

It provides common defaults for cross-cutting concerns such as service
discovery, resilience, health checks and telemetry configuration.

OpenTelemetry is configured centrally in this project, including structured
logging, ASP.NET Core tracing, `HttpClient` tracing, Entity Framework Core
database tracing and application/runtime metrics.

## Project dependencies

The core application follows the dependency direction defined by Clean
Architecture:

``` text
Finaura.Api ------------> Finaura.Application
Finaura.Api ------------> Finaura.Infrastructure

Finaura.Infrastructure -> Finaura.Application
Finaura.Application ----> Finaura.Domain
```

The following dependencies are not allowed:

``` text
Finaura.Domain ---------> Finaura.Application
Finaura.Domain ---------> Finaura.Infrastructure
Finaura.Application ----> Finaura.Infrastructure
```

This keeps the Domain independent and ensures that application use cases
do not depend on infrastructure implementations.

`Finaura.AppHost` is responsible for local orchestration and registers
the projects and resources required to compose the application by path
and through Aspire hosting integrations.

`Finaura.ServiceDefaults` provides shared Aspire configuration and is
not part of the core Clean Architecture dependency flow.

Architecture tests automatically verify important dependency and
structural rules.

## Persistence approach

Finaura uses Entity Framework Core directly inside the Application layer
and does not introduce generic repository or unit of work abstractions.

Entity Framework Core already provides the main persistence capabilities
required by the application:

-   Change tracking
-   Identity map
-   LINQ query composition
-   Transaction support
-   Unit of work behaviour through `DbContext`
-   Entity collection access through `DbSet<T>`

Application handlers therefore use `FinauraDbContext` directly.

Commands can load and modify domain entities through the `DbContext`,
while queries can use `AsNoTracking()` when change tracking is not
required.

PostgreSQL is used as the relational database, with Entity Framework
Core migrations managing schema evolution.

Integration tests run against real PostgreSQL instances using
Testcontainers rather than mocking Entity Framework Core.

## Caching

Finaura uses `HybridCache` for use cases where cached reads provide a
concrete benefit.

The current implementation applies a cache-aside strategy when
retrieving a reporting entity:

``` text
GET /api/reporting-entities/{id}
              |
              v
         HybridCache
          /       \
         /         \
 L1 Memory       L2 Redis
         \         /
          \       /
          PostgreSQL
```

The cache currently uses:

-   **L1 local memory cache:** 5 minutes
-   **L2 Redis distributed cache:** 30 minutes

The local cache provides fast access within an individual API instance,
while Redis provides a shared cache that can be reused across multiple
application instances.

Application handlers depend on `HybridCache` rather than Redis directly.
Redis is registered by the Infrastructure layer as the distributed cache
implementation.

This keeps the Application layer independent from the specific
distributed cache technology.

Domain value objects used in cached application models are explicitly
serialized so that their invariants and strongly typed representation
can be preserved across cache serialization boundaries.

Cache entries are considered disposable and can always be rebuilt from
PostgreSQL.

The reporting-period retrieval query intentionally bypasses the cache because
its status, current import and validation issues change during the workflow.
Future update operations on cached reporting entities would explicitly
invalidate affected cache entries.

## Local development with .NET Aspire

Finaura uses Aspire 17 to compose and run the complete local
development environment.

### Prerequisites and startup

-   .NET 11 SDK
-   Docker running locally (for example, Docker Desktop)
-   A compatible Aspire 17 CLI for explicit CLI or IDE-based orchestration
-   An optional IDE or code editor that supports .NET 11

Verify the installed SDK and Aspire CLI:

``` bash
dotnet --version
aspire --version
```

See the [Aspire CLI installation guide](https://aspire.dev/get-started/install-cli/)
for installation options. On Windows, the CLI can be installed from a
non-elevated terminal:

``` powershell
winget install --id Microsoft.Aspire --exact
```

If using Visual Studio, restart the IDE after installing the CLI and rebuild
the solution so the AppHost can resolve the orchestration binaries.

From the repository root, start the AppHost:

``` bash
dotnet run --project src/Finaura.AppHost
```

Alternatively, set `Finaura.AppHost` as the startup project in a compatible
IDE and run it from there. The SDK and Aspire CLI are not required when
using the prebuilt images described in
[Quick start with Docker Compose](#quick-start-with-docker-compose).

The AppHost currently starts and coordinates:

``` text
Finaura API
    |
    +---- PostgreSQL
    |        |
    |        +---- FinauraDb
    |        +---- pgAdmin
    |
    +---- Redis
    |
    +---- Keycloak
    |
    +---- Seq
    |
    +---- Mailpit (SMTP / Web UI)
    |
    +---- EF Core migrations
```

The API receives resource connection information through Aspire
references rather than requiring local infrastructure addresses to be
hard-coded in application configuration.

For example, Redis is exposed to the application using the logical
connection string name:

``` text
cache
```

The same logical configuration can be supplied through environment
variables or secrets when running outside Aspire.

The Keycloak instances used by Aspire and Docker Compose have independent
runtime state. When both environments expose Keycloak on `localhost:8080`,
they should not be run at the same time because the shared host port can cause
endpoint conflicts and inconsistent HTTP/HTTPS behaviour.

Database migrations run as part of the Aspire startup orchestration and
complete before the API begins handling requests.

Mailpit is registered using `CommunityToolkit.Aspire.Hosting.MailPit`.
Aspire supplies the SMTP host and dynamically allocated port to the API
through environment variables. The Mailpit web interface is available from
the Aspire dashboard, and development email delivery does not require SMTP
credentials or TLS.

### Aspire dashboard

The Aspire dashboard provides a single view of the resources that
compose the local environment, including their status, endpoints, logs,
traces, metrics and health information.

![Finaura local development environment orchestrated with .NET Aspire](docs/images/aspire-dashboard.png)

## Docker and containerized environment

Finaura also provides a Docker Compose environment that can run the
application stack without requiring .NET Aspire. For step-by-step
instructions, see [Quick start with Docker Compose](#quick-start-with-docker-compose).

The Compose environment coordinates:

``` text
PostgreSQL
    |
    +---- Finaura migrations
              |
              v
          Finaura API
              |
              +---- Redis
              |
              +---- Keycloak
              |
              +---- Mailpit (SMTP)
              |
              +---- Seq (OpenTelemetry)
              |
              +---- Reporting import volume
```

Seq receives structured logs and distributed traces through OpenTelemetry
using OTLP over HTTP/protobuf. The API exports telemetry to
`http://seq:5341/ingest/otlp` on the internal Compose network. The Seq
web interface is published at `http://localhost:5341`, mapping the
host port to port `80` in the Seq container. Seq events are stored in the
`finaura-seq-data` named volume.

Seq is initialized without authentication for the local demo. All
published service ports are bound to `127.0.0.1`.

Database migrations run in a dedicated one-shot container. The API starts
only after the migration container completes successfully.

Original reporting import files are written to `/app/imports` inside the API
container. Docker Compose mounts that path to a named volume, so uploaded
files survive API container recreation. The storage path is supplied through
environment configuration and overrides the relative local development
default. The API image creates `/app/imports` with ownership assigned to
the non-root `app` user so a newly initialized named volume is writable
without running the API as root.

Mailpit runs as a dedicated service using `axllent/mailpit:v1.31.5`. The API
connects to `mailpit:1025` on the internal Compose network and waits for
Mailpit's readiness health check. The web interface is exposed only on
`http://localhost:8025`; the SMTP port is not published to the host. No
persistent Mailpit volume is required for the development environment.

SMTP host, port, security mode, sender, timeout and notification recipient
are supplied through environment variables. The local configuration is
unauthenticated and does not use TLS; a real deployment would require
appropriate SMTP security and secret management.

Keycloak is packaged in a Finaura-specific image that extends the official
Keycloak image. The realm bootstrap configuration is included in the image
and copied into the persistent Keycloak data volume when the container
starts. The realm is imported on first initialization; an existing realm
is not overwritten by subsequent startup imports. The `finaura-api`
client allows the Scalar redirect URIs and web origins for both Aspire
and Docker Compose.

Generated Keycloak signing and encryption key material is intentionally not
stored in the repository. Keycloak creates its runtime keys when a fresh
realm is initialized.

The current container images are published to GitHub Container Registry:

``` text
ghcr.io/stebzdev/finaura-api
ghcr.io/stebzdev/finaura-migrations
ghcr.io/stebzdev/finaura-keycloak
```

CI on `main` publishes each image with both a `latest` tag and a
commit-specific `sha-<git-sha>` tag. Published releases also have
version-specific image tags. The original `v1.0.0` release is the .NET 10
baseline; newer releases can be selected independently of the latest
development images.

The Docker Compose configuration is intended for local development, testing
and reproducible demo environments. Production deployments would require
environment-specific hardening such as external secret management, TLS,
production Keycloak settings and infrastructure-specific persistence. A
production deployment could also replace local filesystem storage with an
external object storage implementation behind the same application
abstraction.

## Error handling

Expected application failures are represented using a Result pattern
rather than exceptions.

Application errors distinguish categories such as:

-   Validation
-   Not found
-   Conflict

The API translates these errors into consistent Problem Details HTTP
responses.

For example:

``` text
Application Result
       |
       +---- Validation ----> 400 Bad Request
       |
       +---- NotFound ------> 404 Not Found
       |
       +---- Conflict ------> 409 Conflict
```

Domain exceptions represent violations of domain invariants and are
handled centrally by the API.

Unexpected exceptions are converted into generic
`500 Internal Server Error` Problem Details responses without exposing
implementation details.

## Security

Finaura uses Keycloak as its external identity provider.

Authentication is based on OAuth 2.0 / OpenID Connect and JWT Bearer
tokens.

The application currently defines the following roles:

``` text
Admin
Reviewer
User
```

For the containerized environment, the Keycloak realm configuration is
packaged as bootstrap data in the custom Keycloak image. Generated private
keys and provider secrets are not committed to the repository.

Authentication is required at the route-group level, with authorization
policies applied to individual operations:

| Operation | Authorized users |
| --- | --- |
| Create reporting entity | Admin |
| Retrieve reporting entity or reporting period | Any authenticated user |
| Create reporting period, upload import, validate | User, Admin |
| Approve and submit reporting period | Reviewer, Admin |

This separates authentication concerns from application authorization
rules and keeps identity management outside the core application.

## Observability

Finaura uses OpenTelemetry for application observability.

Telemetry is configured centrally in `Finaura.ServiceDefaults` and currently
includes:

-   Structured application logging through `ILogger<T>`
-   ASP.NET Core request tracing
-   `HttpClient` tracing
-   Entity Framework Core / PostgreSQL tracing
-   Redis tracing
-   ASP.NET Core metrics
-   `HttpClient` metrics
-   .NET runtime metrics

Structured message templates are used instead of string interpolation so that
business properties remain independently searchable in observability backends.

For example:

``` csharp
logger.LogWarning(
    "Reporting entity with code {Code} already exists",
    code.Value);
```

The rendered message remains human-readable while `Code` is also exported as a
structured property. Feature-specific log classes use source-generated
`LoggerMessage` methods. Validation completion, approval, submission and
notification failures are logged with relevant reporting identifiers. A failed
notification is distinct from a failed business operation.

Distributed traces correlate incoming HTTP requests with downstream operations,
including database commands executed by Entity Framework Core against
PostgreSQL and distributed cache operations executed against Redis.

Database query parameter values are not collected by default because they may
contain sensitive data. They can be enabled explicitly for local Development
diagnostics when required.

### Aspire dashboard

When Finaura runs through .NET Aspire, the Aspire dashboard provides the local
view for structured logs, distributed traces and metrics.

### Seq

Seq is integrated as an additional local OpenTelemetry backend for:

-   Structured logs
-   Distributed traces

Seq is useful for querying structured log properties and correlating application
events with traces. Metrics remain available through the Aspire dashboard.

Finaura keeps the standard `Microsoft.Extensions.Logging` abstractions and does
not require Serilog for the current observability setup.

## API documentation

Finaura exposes OpenAPI metadata for its HTTP API.

Scalar provides an interactive interface for exploring and testing the
available endpoints during development.

API documentation is generated from the application's actual endpoint
definitions rather than maintained as a separate manual API
specification.

## Shared build, package and code style configuration

Finaura centralizes common build settings, NuGet package versions and code style
rules at repository level.

### Directory.Build.props

`Directory.Build.props` defines shared MSBuild configuration that is applied
automatically to projects in the solution.

It defines the common target framework (`net11.0`) and cross-project
build conventions such as compiler settings, nullable reference types,
implicit usings, warnings treated as errors and common analysis rules.

This keeps build behaviour consistent and avoids duplicating the same settings
across individual project files.

### Directory.Packages.props

NuGet package versions are managed centrally using
`Directory.Packages.props` and NuGet Central Package Management.

Individual project files declare their package dependencies without
repeating package versions, while the repository-level configuration defines
the versions used across the solution.

This keeps dependency versions consistent and makes package upgrades easier to
review and maintain.

### .editorconfig

The repository includes an `.editorconfig` file to keep formatting and code
style rules consistent across editors and IDEs.

It defines shared conventions for areas such as indentation, whitespace,
language style and analyzer preferences, helping keep the codebase consistent
independently of individual developer environment settings.

## Technology stack

Finaura currently uses:

-   .NET 11
-   ASP.NET Core Minimal APIs (.NET 11)
-   Entity Framework Core 11
-   PostgreSQL
-   ClosedXML
-   MailKit
-   Mailpit
-   HybridCache
-   Redis
-   Aspire 17
-   Aspire Community Toolkit 17 (Mailpit hosting integration)
-   Keycloak
-   OAuth 2.0 and OpenID Connect
-   JWT Bearer authentication
-   OpenAPI
-   Scalar
-   xUnit
-   NSubstitute
-   Testcontainers
-   Respawn
-   NetArchTest
-   .NET SDK analyzers
-   Meziantou.Analyzer
-   Roslynator.Analyzers
-   SonarAnalyzer.CSharp
-   SonarQube Cloud
-   GitHub Actions
-   Docker
-   Docker Compose
-   GitHub Container Registry
-   OpenTelemetry
-   Seq
-   NuGet Central Package Management
-   Shared MSBuild configuration
-   EditorConfig

The implemented baseline targets .NET 11. Additional technologies and
architectural extensions are documented separately under
[Possible future evolutions](#possible-future-evolutions).

## Validation rules

The business validation rules are implemented and exercised through a
common rule abstraction.

The current rules include:

| Rule | Severity |
| --- | --- |
| Financial position code is missing | Error |
| Financial position code is duplicated | Error |
| Financial position category is missing | Error |
| Financial position category is not supported | Error |
| Currency is missing | Error |
| Currency is not supported | Error |
| Financial position amount is negative | Warning |
| Reporting import contains no financial positions | Error |

Validation uses the following severities:

```csharp
public enum ValidationSeverity
{
    Information,
    Warning,
    Error,
}
```

Warnings do not prevent a reporting period from becoming valid, while
`Error` issues are blocking.

Validation rules are composed using the Composite pattern. Both individual
rules and `ReportingValidationRuleComposite` implement
`IReportingValidationRule`, allowing the validation handler to depend on one
abstraction while executing the complete rule set.

Validation issues are persisted against the current `ReportingImport`. If at
least one `Error` issue is produced, the reporting period moves to
`ValidationFailed`; otherwise it moves to `Validated`. Warnings are persisted
but do not block validation.

## Testing strategy

Automated testing is a core part of Finaura. The project intentionally uses
an extensive test suite rather than concentrating verification in a small
number of broad end-to-end tests. Tests are divided into separate projects
according to responsibility so that domain rules, application workflows,
infrastructure behaviour, HTTP behaviour and architectural constraints can be
verified independently.

### Domain tests

`Finaura.Domain.Tests` contains fast unit tests for domain behaviour and
invariants.

These tests do not access the database or external infrastructure.

Examples include:

-   A new reporting period starts in the `Draft` state
-   Invalid reference periods cannot be created
-   Reporting entity codes cannot be empty
-   Reporting imports are versioned within the reporting period aggregate
-   Domain objects enforce their own invariants

### Application integration tests

`Finaura.Application.Tests` verifies application use cases and
persistence against a real PostgreSQL database.

The tests use:

-   Testcontainers to create an isolated PostgreSQL instance
-   Entity Framework Core migrations to create the database schema
-   Respawn to reset database state between tests
-   HybridCache test configuration for cached application queries
-   Test storage implementations for reporting import workflows

Entity Framework Core is not mocked.

These tests cover application handlers, database mappings, persistence
rules, cache-aside behaviour, reporting import compensation when file or
database operations fail, import parsing integration, financial position
persistence, business validation rules, approval, submission and reporting
period retrieval. Submission tests use NSubstitute to verify notification
invocation and confirm that the submitted state survives a notification
failure or cancellation.

Validation rules have focused test classes that verify both valid and invalid
cases, including duplicate detection, supported values, warnings and
collection-level rules. The validation Composite is tested independently to
verify that issues from all configured rules are aggregated correctly.

NSubstitute is used where lightweight interface substitution improves test
clarity, while dedicated fake implementations are retained for richer test
behaviour such as reporting import storage and parser scenarios.

Caching tests also verify that strongly typed domain values survive the
HybridCache serialization boundary correctly.

### Infrastructure integration tests

`Finaura.Infrastructure.Tests` verifies infrastructure-specific
implementations without mocking the underlying filesystem or Excel parsing
library.

Reporting import storage tests use isolated temporary directories and verify:

-   file creation and exact content;
-   file and empty-directory cleanup;
-   filename sanitization against path traversal attempts.

Excel parser tests build workbooks in memory with ClosedXML and verify:

-   valid financial position rows;
-   multiple recoverable row-level parsing errors;
-   mixed valid and invalid rows;
-   missing and duplicate required columns;
-   missing worksheets and invalid workbook content;
-   empty worksheets containing only headers;
-   physical column reordering;
-   case-insensitive and whitespace-tolerant headers;
-   text value trimming;
-   cancellation;
-   separation between parsing concerns and business-invalid values.

The tests also cover the row parse result contract, including attempts to read
a successful position from a failed result or an error from a successful
result.

### API integration tests

`Finaura.Api.Tests` verifies the application through its HTTP boundary.

The tests run the ASP.NET Core application using a test host and cover:

-   HTTP endpoints
-   Request and response contracts
-   Multipart reporting import uploads
-   Upload validation
-   Problem Details error responses
-   Authentication
-   Authorization policies
-   Persistence through the complete API flow

Authentication is replaced by a dedicated test authentication scheme,
allowing authorization behaviour to be tested independently from
Keycloak.

PostgreSQL and Mailpit run as real Testcontainers services. The API tests use
the actual ClosedXML parser and MailKit notifier rather than replacing these
services with fakes. A shared `ReportingImportWorkbookFactory` in
`Setup/Factories` generates valid Excel workbooks for import and workflow
tests. Mailpit is queried through its HTTP API to verify the number of
messages, sender, recipient, subject and body. SMTP authentication and TLS
are not exercised by this local Mailpit configuration.

Redis is replaced by an in-memory distributed cache for API integration
tests, keeping the tests focused on Finaura's HTTP behaviour without
requiring an additional external cache container.

### End-to-end workflow tests

Two end-to-end API workflow tests in `Finaura.Api.Tests/Workflows` exercise the
complete business process. `ReportingWorkflowClient` encapsulates the HTTP
calls, while `ReportingWorkflowTests` expresses the business scenarios and
assertions. All business state is created and modified through the API, rather
than seeded directly through the database context.

The tests reuse the ASP.NET Core test host, real PostgreSQL and Mailpit
containers, real ClosedXML parsing and MailKit SMTP delivery. Respawn provides
database isolation, and the mailbox is cleared before each workflow. Test
authentication and an in-memory distributed cache are used in place of Keycloak
and Redis. These are end-to-end tests of the API workflow, not tests of a fully
deployed production stack or browser UI.

#### Successful reporting workflow

`Workflow_WhenImportIsValid_ShouldCompleteSuccessfully`

A valid Excel import (version 1, currency EUR) proceeds through validation,
approval and submission. The final GET confirms the submitted state and the
current import, and Mailpit confirms receipt of the notification.

```mermaid
flowchart TD
    A[Create reporting entity and period] --> B[Draft]
    B --> C[Upload Excel v1 - EUR]
    C --> D[Imported]
    D --> E[Validate]
    E --> F[Validated - no issues]
    F --> G[Approve]
    G --> H[Approved]
    H --> I[Submit]
    I --> J[Submitted]
    J --> K[GET reporting period - version 1]
    K --> L[Verify one email in Mailpit]
    classDef success fill:#dcfce7,stroke:#15803d,color:#14532d
    class F,H,J,K,L success
```

#### Reporting workflow with corrected import

`Workflow_WhenImportRequiresCorrection_ShouldCompleteSuccessfully`

The first import contains the unsupported currency JPY. Parsing succeeds,
but business validation fails and approval returns `409 Conflict`. Uploading
version 2 with EUR resets the period to `Imported`, allowing validation and
the remaining workflow to complete. The final GET confirms version 2 without
historical validation issues, and Mailpit confirms receipt of the notification.

```mermaid
flowchart TD
    A[Create reporting entity and period] --> B[Draft]
    B --> C[Upload Excel v1 - JPY]
    C --> D[Imported]
    D --> E[Validate]
    E --> F[ValidationFailed - unsupported currency]
    F --> G[Attempt approval - 409 Conflict]
    G --> H[Upload corrected Excel v2 - EUR]
    H --> I[Imported]
    I --> J[Validate again]
    J --> K[Validated - no issues]
    K --> L[Approve]
    L --> M[Approved]
    M --> N[Submit]
    N --> O[Submitted]
    O --> P[GET reporting period - version 2]
    P --> Q[Verify one email in Mailpit]
    classDef success fill:#dcfce7,stroke:#15803d,color:#14532d
    classDef failure fill:#fee2e2,stroke:#b91c1c,color:#7f1d1d
    classDef correction fill:#fef3c7,stroke:#b45309,color:#78350f
    class F,G failure
    class H,I correction
    class K,M,O,P,Q success
```

Both scenarios pass as part of the automated API test suite. Focused tests in
the other test projects cover individual invariants, parsing errors,
persistence, authorization and notification failure paths without repeating
every case across the full workflow.

### Architecture tests

`Finaura.Architecture.Tests` verifies architectural and structural rules
automatically.

These tests help enforce constraints such as:

-   Allowed project dependencies
-   Domain independence
-   Namespace conventions
-   Type and naming conventions
-   Structural rules

This makes architectural boundaries executable rather than relying only
on documentation and developer discipline.

### Test coverage

Test coverage is collected automatically as part of the CI pipeline and
reported to SonarQube Cloud.

Coverage is used as a diagnostic tool to identify untested behaviour and
unnecessary code rather than as a target metric by itself. The project
deliberately maintains a high number of focused tests so that individual
business rules, edge cases and failure paths remain explicit and easy to
diagnose when they regress.

Generated and orchestration-focused code, such as Entity Framework Core
migrations, the Aspire AppHost and ServiceDefaults, is excluded from
coverage metrics. These exclusions keep the metric focused on
application behaviour that provides meaningful value when tested.

## Code quality

Finaura combines several layers of static analysis rather than relying on
a single analyzer.

The repository currently uses:

-   .NET SDK analyzers for built-in `CAxxxx` code quality and design rules
-   Meziantou.Analyzer for additional `MAxxxx` diagnostics
-   Roslynator.Analyzers for `RCSxxxx` code quality and style diagnostics
-   SonarAnalyzer.CSharp for `Sxxxx` reliability, maintainability, security
    and code-quality diagnostics during development and build
-   SonarQube Cloud for centralized static analysis, coverage reporting and
    Quality Gate enforcement

Analyzer severities and repository-specific exceptions are configured
centrally through `.editorconfig`, while compiler and build-wide settings
are shared through `Directory.Build.props`. Compiler and analyzer warnings
are treated as errors where appropriate so that local builds and CI enforce
the same quality baseline.

Deprecated analyzer rules can be disabled when an equivalent supported rule
already exists, and narrow suppressions are used when framework-driven code
patterns would otherwise produce false positives.

Finaura also uses SonarQube Cloud for continuous static analysis of
reliability, maintainability and security issues.

A GitHub Actions CI pipeline uses the .NET 11 SDK, builds the API and
migrations images on .NET 11 base images, and automatically:

-   restores dependencies;
-   builds the solution in Release configuration;
-   runs the complete automated test suite;
-   collects test coverage;
-   submits static analysis and coverage results to SonarQube Cloud;
-   waits for the SonarQube Quality Gate result;
-   blocks downstream image publication when the Quality Gate fails;
-   builds the API, migrations and Keycloak container images;
-   publishes container images to GitHub Container Registry on pushes to
    `main`.

Pull request runs build and test the application and its container images
without publishing them. SonarQube Cloud reports pull request analysis
separately from the analysis of the `main` branch.

The solution is built before SonarQube analysis with compiler warnings
treated as errors, ensuring that CI preserves the repository's build
quality rules independently from static analysis.

Static analysis, compiler diagnostics, automated tests, architecture
tests and coverage provide complementary feedback on different aspects
of code quality.

## Roadmap

The original implementation roadmap is complete. Optional extensions and
architectural improvements are listed separately from these completed
milestones.

### Phase 1 --- Project foundation

-   [x] Create the GitHub repository
-   [x] Create the .NET solution
-   [x] Define the project structure
-   [x] Configure Clean Architecture dependencies
-   [x] Add shared build configuration
-   [x] Add Central Package Management
-   [x] Add EditorConfig code style rules
-   [x] Add architecture tests
-   [x] Add .NET Aspire for local orchestration

### Phase 2 --- Core domain model

-   [x] Model `ReportingEntity`
-   [x] Model `ReportingPeriod`
-   [x] Model `ReportingStatus`
-   [x] Introduce strongly typed identifiers
-   [x] Introduce domain value objects
-   [x] Model `ReferencePeriod`
-   [x] Add domain exceptions
-   [x] Add domain unit tests
-   [x] Complete the final `Approved` -> `Submitted` status transition

### Phase 3 --- Persistence

-   [x] Add Entity Framework Core
-   [x] Create `FinauraDbContext`
-   [x] Configure PostgreSQL
-   [x] Add entity configurations
-   [x] Add database migrations
-   [x] Add application integration tests
-   [x] Use Testcontainers for PostgreSQL integration tests
-   [x] Use Respawn for database isolation

### Phase 4 --- API, security and caching

-   [x] Create reporting entity endpoint
-   [x] Create reporting entity query endpoint
-   [x] Create reporting period endpoint
-   [x] Add Problem Details error handling
-   [x] Add global exception handling
-   [x] Add OpenAPI documentation
-   [x] Add Scalar API documentation
-   [x] Integrate Keycloak
-   [x] Add JWT Bearer authentication
-   [x] Add role-based and policy-based authorization
-   [x] Add HybridCache
-   [x] Add Redis distributed caching
-   [x] Implement cache-aside reporting entity retrieval
-   [x] Add API integration tests
-   [x] Add authentication and authorization tests
-   [x] Add reporting period retrieval endpoint
-   [x] Organize Minimal API endpoints using route groups

### Phase 5 --- Import and validation

-   [x] Add versioned reporting imports
-   [x] Store original imported files
-   [x] Add multipart reporting import upload endpoint
-   [x] Add database/filesystem compensation for failed imports
-   [x] Persist reporting import files through a Docker volume
-   [x] Add Excel import parser with ClosedXML
-   [x] Model financial positions
-   [x] Persist financial positions with Entity Framework Core
-   [x] Integrate Excel parsing and financial position persistence into the
    import workflow
-   [x] Preserve source row numbers for imported financial positions
-   [x] Separate parsing from business validation
-   [x] Implement the initial validation rule set
-   [x] Compose validation rules using the Composite pattern
-   [x] Register validation leaf rules through keyed dependency injection
-   [x] Add focused automated tests for parsing, persistence and validation
-   [x] Store validation results
-   [x] Add reporting period validation endpoint
-   [x] Complete corrected import handling while preserving previous import data
-   [x] Prevent invalid report approvals

### Phase 6 --- Approval and submission

-   [x] Implement report approval
-   [x] Implement report submission
-   [x] Add best-effort submission email notification with MailKit
-   [x] Complete workflow authorization for submission
-   [x] Integrate Mailpit with Aspire and Docker Compose
-   [x] Verify real SMTP delivery using Mailpit and Testcontainers

### Phase 7 --- Completion

-   [x] Add .NET SDK, Meziantou, Roslynator and Sonar C# analyzers
-   [x] Add static code analysis with SonarQube Cloud
-   [x] Add structured logging
-   [x] Add application observability with OpenTelemetry
-   [x] Add Entity Framework Core tracing
-   [x] Integrate Seq for structured logs and distributed traces
-   [x] Containerize the Finaura API
-   [x] Add dedicated database migration image
-   [x] Add custom Keycloak image with realm bootstrap
-   [x] Add Docker Compose environment
-   [x] Publish container images to GitHub Container Registry
-   [x] Add GitHub Actions CI
-   [x] Add automated test coverage reporting
-   [x] Integrate SonarQube analysis into CI
-   [x] Enforce the SonarQube Quality Gate in CI
-   [x] Complete end-to-end workflow tests for valid and corrected imports
-   [x] Upgrade the solution to .NET 11, EF Core 11 and Aspire 17

## Project status

The original functional and architectural scope of Finaura is complete.
The application has been migrated to .NET 11, EF Core 11 and Aspire 17.
All planned API endpoints, reporting workflow transitions, Excel import and
validation capabilities, reporting period retrieval and submission email
notifications are implemented.

The application demonstrates Clean Architecture combined with Vertical Slice
Architecture, PostgreSQL persistence, versioned file imports, deterministic
business validation, role-based authorization, caching, structured logging
and observability. Submission notifications provide a concrete external
integration through an Application-layer abstraction and MailKit.

The automated test suite passes, including both end-to-end API workflow tests.
The application can be orchestrated through Aspire or Docker Compose, with
Mailpit available for inspecting development emails. Container images are
published through the existing GitHub Actions and SonarQube Quality Gate
pipeline.

Future enhancements are independent of the completed implementation scope.

## Possible future evolutions

The following enhancements are planned as possible next steps beyond the
completed .NET 11 baseline. They are not required to complete the original
reporting workflow.

### Reliable submission notifications

The current submission notification is implemented as a simple best-effort
SMTP integration using MailKit. Submission remains the business
operation, while email delivery is treated as an ancillary notification.

If stronger delivery guarantees become necessary, the notification flow could
evolve toward a transactional Outbox pattern combined with background
processing:

``` text
Submit reporting period
        |
        v
Persist status = Submitted
Persist OutboxMessage
        |
        v
Commit transaction
        |
        v
BackgroundService
        |
        v
Send email
        |
        v
Mark outbox message as processed
```

The reporting status and outbox record would be persisted in the same database
transaction. A background worker would process pending records, retry transient
failures and mark successful attempts as processed. This would make notification
intent durable and remove the SMTP round trip from the submission request.
Delivery would still require an explicit retry and duplicate-handling strategy:
a worker may retry a message if SMTP accepts it before the processed marker
is committed. The outbox alone does not guarantee exactly-once email delivery.

The Outbox and background-processing approach is intentionally not part of the
completed baseline because durable asynchronous notification processing is
not required by the current project.

### Union-based application results

The current application uses a custom `Result<T>` pattern to represent expected
application outcomes without relying on exceptions for normal control flow.

A possible future evolution would be to replace this custom result abstraction
with union-based result types, where each use case explicitly declares the
possible outcomes it can return.

For example, an approval use case could conceptually return a union of:

``` text
Approved
| ReportingPeriodNotFound
| InvalidReportingPeriodStatus
```

This would make the set of expected outcomes part of the handler contract,
reduce reliance on a generic error container and allow consumers to handle
individual cases through pattern matching, with exhaustiveness checks where
supported by the selected union implementation.

The current `Result<T>` implementation is intentionally retained for now
because it is simple, consistent across the application and already integrated
with the API Problem Details mapping. Moving to union-based results would be an
architectural refinement rather than a requirement for completing the current
reporting workflow.

### AI-powered natural language search

Introduce a reporting period search capability powered by a language model
through `Microsoft.Extensions.AI` and the `IChatClient` abstraction. A possible
new endpoint is:

``` http
POST /api/reporting-periods/search
```

Example request:

``` json
{
  "query": "Find all reporting periods for Aurora Financial Group that failed validation in 2026"
}
```

The model would interpret the user's intent and return structured search
criteria rather than generate SQL. For example:

``` json
{
  "reportingEntityName": "Aurora Financial Group",
  "referenceYear": 2026,
  "referenceMonth": null,
  "status": "ValidationFailed"
}
```

```mermaid
flowchart TD
    A[Natural language search] --> B[Microsoft.Extensions.AI - IChatClient]
    B --> C[Structured search filters]
    C --> D[Application - validate filters and enforce authorization]
    D --> E[EF Core - parameterized LINQ query]
    E --> F[PostgreSQL - matching reporting periods]
    classDef ai fill:#e0e7ff,stroke:#4338ca,color:#312e81
    class B,C ai
```

The application would validate the model output against an allowlist of
supported filters, handle ambiguous or unsupported requests, enforce access
rules and limit the number of results. Model output would be treated as
untrusted input; the model would not have direct database access or the
ability to execute arbitrary SQL. Search would remain read-only and would not
alter reporting workflow states or deterministic validation rules.

The initial implementation would use a single model call and structured
output, without agents, RAG, embeddings or a vector database. Provider choice
and configuration would remain separate from the core business model, and
model responses could be substituted in automated tests.

## Disclaimer

Finaura is a personal portfolio and educational project.

It is not intended for real financial reporting, regulatory compliance,
investment decisions or production financial operations.
