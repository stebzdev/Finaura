# Finaura
Financial reporting, validation and approval platform

Finaura is a sample financial reporting platform built with .NET.

The project simulates a workflow in which financial positions are imported, validated, reviewed and approved before submission.

Its main purpose is to demonstrate production-oriented .NET development practices through a realistic, non-trivial business domain.

Project goals

The project aims to demonstrate:

Domain modelling and business rule enforcement
Clean separation of responsibilities
Automated unit and integration testing
Reliable data validation
Error handling and observability
Continuous integration
Clear architectural documentation
Core workflow

The initial workflow will allow users to:

Create a financial reporting period
Import financial positions
Execute validation rules
Review errors and warnings
Approve a valid report
Track report status and changes
Domain example

A reporting period can move through the following states:

Draft
Imported
ValidationFailed
Validated
Approved
Submitted

State transitions are controlled by business rules.

For example:

A report cannot be approved if blocking validation errors exist
A submitted report cannot be modified
The user who prepares a report cannot approve it
Planned architecture

Finaura will initially be developed as a modular monolith.

The solution will be divided into the following main layers:

Finaura.Api
Finaura.Application
Finaura.Domain
Finaura.Infrastructure

The architecture will evolve incrementally as new requirements are implemented.

Planned technology stack
.NET
ASP.NET Core
Entity Framework Core
PostgreSQL
xUnit
Docker
GitHub Actions
OpenTelemetry

Initial roadmap
Phase 1 — Domain foundation
Create the solution structure
Model reporting periods
Implement report status transitions
Add unit tests for domain rules
Phase 2 — Data management
Add database persistence
Create reporting period APIs
Import financial positions from CSV
Add integration tests
Phase 3 — Validation workflow
Implement validation rules
Store validation results
Prevent invalid report approvals
Add audit tracking
Phase 4 — Production-oriented features
Authentication and authorization
Background processing
Optimistic concurrency
Outbox pattern
Structured logging
Metrics and distributed tracing
Docker-based local environment
Continuous integration pipeline
Project status

Finaura is currently under active development.

The first milestone focuses on modelling the core domain and implementing the reporting workflow through automated tests.

Disclaimer

Finaura is a personal portfolio project.

All companies, financial data, business rules and workflows used in the project are fictional and created exclusively for demonstration purposes.
