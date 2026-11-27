using Finaura.Application.ReportingPeriods.GetById;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finaura.Application.Tests.ReportingPeriods.GetById;

[Collection(IntegrationTestCollection.Name)]
public sealed class GetReportingPeriodByIdHandlerTests(PostgreSqlFixture fixture)
    : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task Handle_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        var query = new GetReportingPeriodByIdQuery(new ReportingPeriodId(Guid.NewGuid()));

        var handler = CreateHandler();

        var result = await handler.HandleAsync(query, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(GetReportingPeriodByIdErrors.NotFound, result.Error);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodIsDraft_ShouldReturnReportingPeriodWithoutImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var query = new GetReportingPeriodByIdQuery(reportingPeriod.Id);
        var handler = CreateHandler();

        var result = await handler.HandleAsync(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(reportingPeriod.Id, result.Value.Id);
        Assert.Equal(reportingPeriod.ReportingEntityId, result.Value.ReportingEntityId);
        Assert.Equal(reportingPeriod.ReferencePeriod, result.Value.ReferencePeriod);
        Assert.Equal(ReportingStatus.Draft, result.Value.Status);
        Assert.Null(result.Value.CurrentImport);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodHasImport_ShouldReturnCurrentImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var reportingImport = reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        await SaveAndClearAsync();

        var query = new GetReportingPeriodByIdQuery(reportingPeriod.Id);
        var handler = CreateHandler();

        var result = await handler.HandleAsync(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.Imported, result.Value.Status);

        var currentImport = result.Value.CurrentImport;

        Assert.NotNull(currentImport);
        Assert.Equal(reportingImport.Id, currentImport.Id);
        Assert.Equal(1, currentImport.Version);
        Assert.Equal("positions.xlsx", currentImport.OriginalFileName);
        Assert.Empty(currentImport.ValidationIssues);
    }

    [Fact]
    public async Task Handle_WhenCurrentImportHasValidationIssues_ShouldReturnValidationIssues()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var reportingImport = reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        var validationIssue = CreateValidationIssue(reportingImport.Id);

        DbContext.ReportingImportValidationIssues.Add(validationIssue);

        reportingPeriod.ApplyValidationResult(hasBlockingErrors: true);

        await SaveAndClearAsync();

        var query = new GetReportingPeriodByIdQuery(reportingPeriod.Id);
        var handler = CreateHandler();

        var result = await handler.HandleAsync(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.ValidationFailed, result.Value.Status);

        var currentImport = result.Value.CurrentImport;

        Assert.NotNull(currentImport);

        var issue = Assert.Single(currentImport.ValidationIssues);

        Assert.Equal(validationIssue.Code, issue.Code);
        Assert.Equal(validationIssue.Message, issue.Message);
        Assert.Equal(validationIssue.Severity, issue.Severity);
        Assert.Equal(validationIssue.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(validationIssue.Field, issue.Field);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodHasMultipleImports_ShouldReturnOnlyCurrentImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var previousImport = reportingPeriod.RegisterImport(
            "positions-v1.xlsx",
            TimeProvider.System.GetUtcNow());

        DbContext.ReportingImportValidationIssues.Add(CreateValidationIssue(previousImport.Id));

        reportingPeriod.ApplyValidationResult(hasBlockingErrors: true);

        var latestImport = reportingPeriod.RegisterImport(
            "positions-v2.xlsx",
            TimeProvider.System.GetUtcNow());

        await SaveAndClearAsync();

        var query = new GetReportingPeriodByIdQuery(reportingPeriod.Id);
        var handler = CreateHandler();

        var result = await handler.HandleAsync(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.Imported, result.Value.Status);

        var currentImport = result.Value.CurrentImport;

        Assert.NotNull(currentImport);
        Assert.Equal(latestImport.Id, currentImport.Id);
        Assert.Equal(2, currentImport.Version);
        Assert.Equal("positions-v2.xlsx", currentImport.OriginalFileName);
        Assert.Empty(currentImport.ValidationIssues);
    }

    private GetReportingPeriodByIdHandler CreateHandler()
    {
        return new GetReportingPeriodByIdHandler(
            DbContext,
            NullLogger<GetReportingPeriodByIdHandler>.Instance);
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        DbContext.ReportingEntities.Add(reportingEntity);
        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        return reportingPeriod;
    }

    private static ReportingImportValidationIssue CreateValidationIssue(ReportingImportId reportingImportId)
    {
        return ReportingImportValidationIssue.Create(
            new ReportingImportValidationIssueData
            {
                ReportingImportId = reportingImportId,
                Code = "FinancialPosition.CodeRequired",
                Message = "Financial position code is required.",
                Severity = ValidationSeverity.Error,
                SourceRowNumber = 2,
                Field = "Code",
            });
    }

    private async Task SaveAndClearAsync()
    {
        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();
    }
}
