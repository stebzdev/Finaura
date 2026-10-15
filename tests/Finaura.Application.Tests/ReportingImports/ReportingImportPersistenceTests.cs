using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.ReportingImports;

[Collection(IntegrationTestCollection.Name)]
public sealed class ReportingImportPersistenceTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task SaveChangesAsync_ShouldPersistReportingImports()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        DbContext.ReportingEntities.Add(reportingEntity);

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        var firstCreatedAtUtc = DateTimeOffset.UtcNow;
        var secondCreatedAtUtc = firstCreatedAtUtc.AddMinutes(1);

        var firstImport = reportingPeriod.RegisterImport(
            "positions-v1.xlsx",
            firstCreatedAtUtc);

        var secondImport = reportingPeriod.RegisterImport(
            "positions-v2.xlsx",
            secondCreatedAtUtc);

        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var persistedReportingPeriod = await DbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Imported, persistedReportingPeriod.Status);
        Assert.Equal(2, persistedReportingPeriod.Imports.Count);

        var imports = persistedReportingPeriod.Imports
            .OrderBy(x => x.Version)
            .ToArray();

        Assert.Equal(firstImport.Id, imports[0].Id);
        Assert.Equal(reportingPeriod.Id, imports[0].ReportingPeriodId);
        Assert.Equal(1, imports[0].Version);
        Assert.Equal("positions-v1.xlsx", imports[0].OriginalFileName);
        Assert.Equal(firstCreatedAtUtc, imports[0].CreatedAtUtc, TimeSpan.FromMicroseconds(1));

        Assert.Equal(secondImport.Id, imports[1].Id);
        Assert.Equal(reportingPeriod.Id, imports[1].ReportingPeriodId);
        Assert.Equal(2, imports[1].Version);
        Assert.Equal("positions-v2.xlsx", imports[1].OriginalFileName);
        Assert.Equal(secondCreatedAtUtc, imports[1].CreatedAtUtc, TimeSpan.FromMicroseconds(1));
    }
}
