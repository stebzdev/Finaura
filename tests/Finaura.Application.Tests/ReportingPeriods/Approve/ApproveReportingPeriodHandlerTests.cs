using Finaura.Application.ReportingPeriods.Approve;
using Finaura.Application.ReportingPeriods.Validate;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finaura.Application.Tests.ReportingPeriods.Approve;

[Collection(IntegrationTestCollection.Name)]
public sealed class ApproveReportingPeriodHandlerTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task Handle_WhenReportingPeriodIsValidated_ShouldSetStatusToApproved()
    {
        var reportingPeriod = await CreateValidatedReportingPeriodAsync();

        var handler = new ApproveReportingPeriodHandler(DbContext, NullLogger<ApproveReportingPeriodHandler>.Instance);

        var command = new ApproveReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(reportingPeriod.Id, result.Value.Id);
        Assert.Equal(ReportingStatus.Approved, result.Value.Status);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods.SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Approved, persistedPeriod.Status);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        var handler = new ApproveReportingPeriodHandler(DbContext, NullLogger<ApproveReportingPeriodHandler>.Instance);

        var command = new ApproveReportingPeriodCommand(ReportingPeriodId.New());

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ApproveReportingPeriodErrors.NotFound, result.Error);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodIsNotValidated_ShouldReturnInvalidStatus()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var handler = new ApproveReportingPeriodHandler(DbContext, NullLogger<ApproveReportingPeriodHandler>.Instance);

        var command = new ApproveReportingPeriodCommand(reportingPeriod.Id);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ApproveReportingPeriodErrors.InvalidStatus, result.Error);
    }

    private async Task<ReportingPeriod> CreateValidatedReportingPeriodAsync()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        reportingPeriod.ApplyValidationResult(hasBlockingErrors: false);

        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        return reportingPeriod;
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        DbContext.ReportingEntities.Add(reportingEntity);

        return ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));
    }
}
