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

        _dbContext.ReportingEntities.Add(reportingEntity);
        await _dbContext.SaveChangesAsync();

        var referencePeriod = new ReferencePeriod(2026, 9);

        var firstReportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            referencePeriod);

        _dbContext.ReportingPeriods.Add(firstReportingPeriod);
        await _dbContext.SaveChangesAsync();

        var secondReportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            referencePeriod);

        _dbContext.ReportingPeriods.Add(secondReportingPeriod);

        Task action() => _dbContext.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateException>(action);
    }
}
