using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.ReportingPeriods;

[Collection(IntegrationTestCollection.Name)]
public sealed class ReportingPeriodPersistenceTests(PostgreSqlFixture fixture)
    : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task Save_WithDuplicateReferencePeriod_ShouldThrowDbUpdateException()
    {
        var reportingEntity = ReportingEntity.Create(
            "Aurora Financial Group",
            new ReportingEntityCode("AFG"));

        DbContext.ReportingEntities.Add(reportingEntity);
        await DbContext.SaveChangesAsync();

        var referencePeriod = new ReferencePeriod(2026, 9);

        var firstReportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            referencePeriod);

        DbContext.ReportingPeriods.Add(firstReportingPeriod);
        await DbContext.SaveChangesAsync();

        var secondReportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            referencePeriod);

        DbContext.ReportingPeriods.Add(secondReportingPeriod);

        Task action() => DbContext.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateException>(action);
    }

    [Fact]
    public async Task ReportingPeriod_ShouldBeMaterializedFromDatabase()
    {
        var entity = ReportingEntity.Create(
            "Test Entity",
            new ReportingEntityCode("TEST"));

        DbContext.ReportingEntities.Add(entity);

        var period = ReportingPeriod.Create(
            entity.Id,
            new ReferencePeriod(2026, 9));

        DbContext.ReportingPeriods.Add(period);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods.SingleAsync(x => x.Id == period.Id);

        Assert.Equal(period.Id, persistedPeriod.Id);
        Assert.Equal(entity.Id, persistedPeriod.ReportingEntityId);
        Assert.Equal(new ReferencePeriod(2026, 9), persistedPeriod.ReferencePeriod);
        Assert.Equal(ReportingStatus.Draft, persistedPeriod.Status);
    }
}
