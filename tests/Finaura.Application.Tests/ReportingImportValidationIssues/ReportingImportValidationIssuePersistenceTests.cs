using Finaura.Application.Tests.Setup;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.ReportingImportValidationIssues;

[Collection(IntegrationTestCollection.Name)]
public sealed class ReportingImportValidationIssuePersistenceTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task ReportingImportValidationIssue_ShouldPersistAndLoad()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var reportingImport = reportingPeriod.RegisterImport("positions.xlsx", TimeProvider.System.GetUtcNow());

        DbContext.ReportingPeriods.Add(reportingPeriod);

        var issue = ReportingImportValidationIssue.Create(
            new ReportingImportValidationIssueData
            {
                ReportingImportId = reportingImport.Id,
                Code = "FinancialPosition.CurrencyNotSupported",
                Message = "Financial position currency is not supported.",
                Severity = ValidationSeverity.Error,
                SourceRowNumber = 4,
                Field = nameof(FinancialPosition.Currency),
            });

        DbContext.ReportingImportValidationIssues.Add(issue);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var loadedIssue = await DbContext.ReportingImportValidationIssues.SingleAsync(x => x.Id == issue.Id);

        Assert.Equal(issue.ReportingImportId, loadedIssue.ReportingImportId);
        Assert.Equal(issue.Code, loadedIssue.Code);
        Assert.Equal(issue.Message, loadedIssue.Message);
        Assert.Equal(issue.Severity, loadedIssue.Severity);
        Assert.Equal(issue.SourceRowNumber, loadedIssue.SourceRowNumber);
        Assert.Equal(issue.Field, loadedIssue.Field);
    }

    [Fact]
    public async Task ReportingImportValidationIssue_WithoutSourceRowAndField_ShouldPersist()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var reportingImport = reportingPeriod.RegisterImport("positions.xlsx", TimeProvider.System.GetUtcNow());

        DbContext.ReportingPeriods.Add(reportingPeriod);

        var issue = ReportingImportValidationIssue.Create(
            new ReportingImportValidationIssueData
            {
                ReportingImportId = reportingImport.Id,
                Code = "ReportingImport.Empty",
                Message = "The reporting import does not contain financial positions.",
                Severity = ValidationSeverity.Error,
            });

        DbContext.ReportingImportValidationIssues.Add(issue);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var loadedIssue = await DbContext.ReportingImportValidationIssues.SingleAsync(x => x.Id == issue.Id);

        Assert.Null(loadedIssue.SourceRowNumber);
        Assert.Null(loadedIssue.Field);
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
