using Finaura.Application.ReportingImports.Register;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finaura.Application.Tests.ReportingImports.Register;

[Collection(IntegrationTestCollection.Name)]
public sealed class RegisterReportingImportHandlerTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task HandleAsync_ShouldRegisterFirstImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var command = new RegisterReportingImportCommand(
            reportingPeriod.Id,
            "positions.xlsx");

        var handler = CreateHandler();

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Version);

        DbContext.ChangeTracker.Clear();

        var persistedReportingPeriod = await DbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleAsync(x => x.Id == reportingPeriod.Id);

        var reportingImport = Assert.Single(persistedReportingPeriod.Imports);

        Assert.Equal(result.Value.Id, reportingImport.Id);
        Assert.Equal(reportingPeriod.Id, reportingImport.ReportingPeriodId);
        Assert.Equal(1, reportingImport.Version);
        Assert.Equal("positions.xlsx", reportingImport.OriginalFileName);
        Assert.Equal(ReportingStatus.Imported, persistedReportingPeriod.Status);
    }

    [Fact]
    public async Task HandleAsync_ShouldIncrementImportVersion()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var handler = CreateHandler();

        var firstResult = await handler.HandleAsync(
            new RegisterReportingImportCommand(
                reportingPeriod.Id,
                "positions-v1.xlsx"),
            CancellationToken.None);

        DbContext.ChangeTracker.Clear();

        var secondResult = await handler.HandleAsync(
            new RegisterReportingImportCommand(
                reportingPeriod.Id,
                "positions-v2.xlsx"),
            CancellationToken.None);

        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsSuccess);

        Assert.Equal(1, firstResult.Value.Version);
        Assert.Equal(2, secondResult.Value.Version);

        DbContext.ChangeTracker.Clear();

        var imports = await DbContext.ReportingImports
            .Where(x => x.ReportingPeriodId == reportingPeriod.Id)
            .OrderBy(x => x.Version)
            .ToListAsync();

        Assert.Equal(2, imports.Count);
        Assert.Equal("positions-v1.xlsx", imports[0].OriginalFileName);
        Assert.Equal("positions-v2.xlsx", imports[1].OriginalFileName);
    }

    [Fact]
    public async Task HandleAsync_WhenReportingPeriodDoesNotExist_ShouldReturnFailure()
    {
        var command = new RegisterReportingImportCommand(
            ReportingPeriodId.New(),
            "positions.xlsx");

        var handler = CreateHandler();

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(RegisterReportingImportErrors.ReportingPeriodNotFound, result.Error);
    }

    private RegisterReportingImportHandler CreateHandler()
    {
        return new RegisterReportingImportHandler(
            DbContext,
            TimeProvider.System,
            NullLogger<RegisterReportingImportHandler>.Instance);
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 10));

        DbContext.ReportingEntities.Add(reportingEntity);
        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        return reportingPeriod;
    }
}
