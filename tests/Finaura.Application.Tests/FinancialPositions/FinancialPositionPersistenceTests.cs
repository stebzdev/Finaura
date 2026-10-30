using Finaura.Application.Tests.Setup;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.FinancialPositions;

[Collection(IntegrationTestCollection.Name)]
public sealed class FinancialPositionPersistenceTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task FinancialPosition_ShouldBePersistedAndLoaded()
    {
        var reportingEntity = ReportingEntity.Create(
            "Aurora Financial Group",
            new ReportingEntityCode("AFG"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        var reportingImport = reportingPeriod.RegisterImport(
            "positions.xlsx",
            DateTimeOffset.UtcNow);

        var data = new FinancialPositionData
        {
            ReportingImportId = reportingImport.Id,
            Code = "REV-001",
            Description = "Product sales",
            Category = FinancialPositionCategory.Revenue,
            Amount = 125000.50m,
            Currency = "EUR",
        };

        var financialPosition = FinancialPosition.Create(data);

        DbContext.ReportingEntities.Add(reportingEntity);
        DbContext.ReportingPeriods.Add(reportingPeriod);
        DbContext.FinancialPositions.Add(financialPosition);

        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var persistedPosition = await DbContext.FinancialPositions.SingleAsync(x => x.Id == financialPosition.Id);

        Assert.Equal(financialPosition.Id, persistedPosition.Id);
        Assert.Equal(reportingImport.Id, persistedPosition.ReportingImportId);
        Assert.Equal(data.Code, persistedPosition.Code);
        Assert.Equal(data.Description, persistedPosition.Description);
        Assert.Equal(data.Category, persistedPosition.Category);
        Assert.Equal(data.Amount, persistedPosition.Amount);
        Assert.Equal(data.Currency, persistedPosition.Currency);
    }

    [Fact]
    public async Task FinancialPositions_WithSameCodeInSameImport_ShouldNotBePersisted()
    {
        var reportingEntity = ReportingEntity.Create(
            "Aurora Financial Group",
            new ReportingEntityCode("AFG"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        var reportingImport = reportingPeriod.RegisterImport(
            "positions.xlsx",
            DateTimeOffset.UtcNow);

        var firstPosition = FinancialPosition.Create(
            CreateFinancialPositionData(reportingImport.Id, "REV-001"));

        var secondPosition = FinancialPosition.Create(
            CreateFinancialPositionData(reportingImport.Id, "REV-001"));

        DbContext.ReportingEntities.Add(reportingEntity);
        DbContext.ReportingPeriods.Add(reportingPeriod);
        DbContext.FinancialPositions.AddRange(firstPosition, secondPosition);

        await Assert.ThrowsAsync<DbUpdateException>(() => DbContext.SaveChangesAsync());
    }

    private static FinancialPositionData CreateFinancialPositionData(
        ReportingImportId reportingImportId,
        string code)
    {
        return new FinancialPositionData
        {
            ReportingImportId = reportingImportId,
            Code = code,
            Description = "Product sales",
            Category = FinancialPositionCategory.Revenue,
            Amount = 125000.50m,
            Currency = "EUR",
        };
    }
}
