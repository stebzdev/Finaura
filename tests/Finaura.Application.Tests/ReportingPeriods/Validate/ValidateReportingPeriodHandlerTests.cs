using Finaura.Application.ReportingImports.Validation;
using Finaura.Application.ReportingPeriods.Submit;
using Finaura.Application.ReportingPeriods.Validate;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Finaura.Application.Tests.ReportingPeriods.Validate;

[Collection(IntegrationTestCollection.Name)]
public sealed class ValidateReportingPeriodHandlerTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task Handle_WhenNoErrorsExist_ShouldSetStatusToValidated()
    {
        var (reportingPeriod, _) = await CreateImportedReportingPeriodAsync();

        var validationRule = Substitute.For<IReportingValidationRule>();

        validationRule
            .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>())
            .Returns([]);

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.Validated, result.Value.Status);
        Assert.Empty(result.Value.Issues);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods.SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Validated, persistedPeriod.Status);

        validationRule.Received(1)
                        .Validate(Arg.Is<IReadOnlyCollection<FinancialPosition>>(positions => positions.Count == 1));
    }

    [Fact]
    public async Task Handle_WhenErrorExists_ShouldSetStatusToValidationFailedAndPersistIssue()
    {
        var (reportingPeriod, reportingImport) = await CreateImportedReportingPeriodAsync();

        var validationIssue = new ReportingValidationIssue
        {
            Code = "FinancialPosition.CodeRequired",
            Message = "Financial position code is required.",
            Severity = ValidationSeverity.Error,
            SourceRowNumber = 2,
            Field = nameof(FinancialPosition.Code),
        };

        var validationRule = Substitute.For<IReportingValidationRule>();

        validationRule
            .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>())
            .Returns([validationIssue]);

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.ValidationFailed, result.Value.Status);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods.SingleAsync(x => x.Id == reportingPeriod.Id);

        var persistedIssue = await DbContext.ReportingImportValidationIssues.SingleAsync(x => x.ReportingImportId == reportingImport.Id);

        Assert.Equal(ReportingStatus.ValidationFailed, persistedPeriod.Status);

        Assert.Equal(validationIssue.Code, persistedIssue.Code);
        Assert.Equal(validationIssue.Message, persistedIssue.Message);
        Assert.Equal(validationIssue.Severity, persistedIssue.Severity);
        Assert.Equal(validationIssue.SourceRowNumber, persistedIssue.SourceRowNumber);
        Assert.Equal(validationIssue.Field, persistedIssue.Field);
    }

    [Fact]
    public async Task Handle_WhenOnlyWarningExists_ShouldSetStatusToValidatedAndPersistWarning()
    {
        var (reportingPeriod, reportingImport) = await CreateImportedReportingPeriodAsync();

        var validationIssue = new ReportingValidationIssue
        {
            Code = "FinancialPosition.NegativeAmount",
            Message = "Financial position amount is negative.",
            Severity = ValidationSeverity.Warning,
            SourceRowNumber = 2,
            Field = nameof(FinancialPosition.Amount),
        };

        var validationRule = Substitute.For<IReportingValidationRule>();

        validationRule
            .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>())
            .Returns([validationIssue]);

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.Validated, result.Value.Status);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods.SingleAsync(x => x.Id == reportingPeriod.Id);

        var persistedIssue = await DbContext.ReportingImportValidationIssues.SingleAsync(x => x.ReportingImportId == reportingImport.Id);

        Assert.Equal(ReportingStatus.Validated, persistedPeriod.Status);
        Assert.Equal(ValidationSeverity.Warning, persistedIssue.Severity);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        var validationRule = Substitute.For<IReportingValidationRule>();

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(ReportingPeriodId.New());

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ValidateReportingPeriodErrors.NotFound, result.Error);

        validationRule.DidNotReceive()
                      .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>());
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodIsNotImported_ShouldReturnInvalidStatus()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var validationRule = Substitute.For<IReportingValidationRule>();

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ValidateReportingPeriodErrors.InvalidStatus, result.Error);

        validationRule.DidNotReceive()
                      .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>());
    }

    [Fact]
    public async Task Handle_WithMultipleImports_ShouldValidateOnlyCurrentImportPositions()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var firstImport = reportingPeriod.RegisterImport("positions-v1.xlsx", TimeProvider.System.GetUtcNow());

        var firstPosition = FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = firstImport.Id,
                SourceRowNumber = 2,
                Code = "OLD001",
                Description = "Previous financial position",
                Category = "TestCategory",
                Amount = 100m,
                Currency = "EUR",
            });

        var currentImport = reportingPeriod.RegisterImport("positions-v2.xlsx", TimeProvider.System.GetUtcNow());

        var currentPosition = FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = currentImport.Id,
                SourceRowNumber = 2,
                Code = "CURRENT001",
                Description = "Current financial position",
                Category = "TestCategory",
                Amount = 200m,
                Currency = "EUR",
            });

        DbContext.ReportingPeriods.Add(reportingPeriod);
        DbContext.FinancialPositions.AddRange(firstPosition, currentPosition);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var validationRule = Substitute.For<IReportingValidationRule>();

        validationRule
            .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>())
            .Returns([]);

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);

        validationRule.Received(1)
                      .Validate(
                          Arg.Is<IReadOnlyCollection<FinancialPosition>>(
                              positions => positions.Count == 1
                                  && positions.Single().ReportingImportId == currentImport.Id
                                  && positions.Single().Code == currentPosition.Code));
    }

    [Fact]
    public async Task Handle_WhenMultipleIssuesExist_ShouldPersistAllIssues()
    {
        var (reportingPeriod, reportingImport) = await CreateImportedReportingPeriodAsync();

        var firstIssue = new ReportingValidationIssue
        {
            Code = "FinancialPosition.CodeRequired",
            Message = "Financial position code is required.",
            Severity = ValidationSeverity.Error,
            SourceRowNumber = 2,
            Field = nameof(FinancialPosition.Code),
        };

        var secondIssue = new ReportingValidationIssue
        {
            Code = "FinancialPosition.NegativeAmount",
            Message = "Financial position amount is negative.",
            Severity = ValidationSeverity.Warning,
            SourceRowNumber = 3,
            Field = nameof(FinancialPosition.Amount),
        };

        var validationRule = Substitute.For<IReportingValidationRule>();

        validationRule
            .Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>())
            .Returns([firstIssue, secondIssue]);

        var handler = new ValidateReportingPeriodHandler(DbContext, validationRule, NullLogger<ValidateReportingPeriodHandler>.Instance);

        var command = new ValidateReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.ValidationFailed, result.Value.Status);
        Assert.Equal(2, result.Value.Issues.Count);

        DbContext.ChangeTracker.Clear();

        var persistedIssues = await DbContext.ReportingImportValidationIssues
            .Where(x => x.ReportingImportId == reportingImport.Id)
            .ToArrayAsync();

        Assert.Equal(2, persistedIssues.Length);

        Assert.Contains(persistedIssues,
                            issue => string.Equals(issue.Code, firstIssue.Code, StringComparison.Ordinal)
                                && issue.Severity == ValidationSeverity.Error);

        Assert.Contains(persistedIssues,
                        issue => string.Equals(issue.Code, secondIssue.Code, StringComparison.Ordinal)
                            && issue.Severity == ValidationSeverity.Warning);
    }

    private async Task<(ReportingPeriod Period, ReportingImport Import)> CreateImportedReportingPeriodAsync()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var reportingImport = reportingPeriod.RegisterImport("positions.xlsx", TimeProvider.System.GetUtcNow());

        var financialPosition = FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = reportingImport.Id,
                SourceRowNumber = 2,
                Code = "FP001",
                Description = "Test financial position",
                Category = "TestCategory",
                Amount = 100m,
                Currency = "EUR",
            });

        DbContext.ReportingPeriods.Add(reportingPeriod);
        DbContext.FinancialPositions.Add(financialPosition);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        return (reportingPeriod, reportingImport);
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        DbContext.ReportingEntities.Add(reportingEntity);

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        return reportingPeriod;
    }
}
