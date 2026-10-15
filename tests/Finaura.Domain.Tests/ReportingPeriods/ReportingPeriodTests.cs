using Finaura.Domain.Common;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Domain.Tests.ReportingPeriods;

public sealed class ReportingPeriodTests
{
    [Fact]
    public void Create_ShouldSetStatusToDraft()
    {
        var reportingEntityId = new ReportingEntityId(Guid.NewGuid());
        var referencePeriod = new ReferencePeriod(2026, 6);

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntityId,
            referencePeriod);

        Assert.Equal(ReportingStatus.Draft, reportingPeriod.Status);
    }

    [Fact]
    public void Create_ShouldGenerateId()
    {
        var reportingPeriod = ReportingPeriod.Create(
            new ReportingEntityId(Guid.NewGuid()),
            new ReferencePeriod(2026, 6));

        Assert.NotEqual(Guid.Empty, reportingPeriod.Id.Value);
    }

    [Fact]
    public void Create_ShouldStoreReferencePeriod()
    {
        var reportingEntityId = new ReportingEntityId(Guid.NewGuid());
        var referencePeriod = new ReferencePeriod(2026, 6);

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntityId,
            referencePeriod);

        Assert.Equal(reportingEntityId, reportingPeriod.ReportingEntityId);
        Assert.Equal(referencePeriod, reportingPeriod.ReferencePeriod);
    }

    [Fact]
    public void Create_WithEmptyReportingEntityId_ShouldThrow()
    {
        var referencePeriod = new ReferencePeriod(2026, 6);

        Action action = () => ReportingPeriod.Create(
            new ReportingEntityId(Guid.Empty),
            referencePeriod);

        Assert.Throws<DomainException>(action);
    }

    [Fact]
    public void RegisterImport_ShouldCreateFirstImportWithVersionOne()
    {
        var reportingPeriod = CreateReportingPeriod();
        var createdAtUtc = DateTimeOffset.UtcNow;

        var reportingImport = reportingPeriod.RegisterImport("positions.xlsx", createdAtUtc);

        Assert.Equal(1, reportingImport.Version);
        Assert.Equal(reportingPeriod.Id, reportingImport.ReportingPeriodId);
        Assert.Equal("positions.xlsx", reportingImport.OriginalFileName);
        Assert.Equal(createdAtUtc, reportingImport.CreatedAtUtc);
        Assert.Equal(ReportingStatus.Imported, reportingPeriod.Status);
        Assert.Single(reportingPeriod.Imports);
    }

    [Fact]
    public void RegisterImport_ShouldIncrementVersion()
    {
        var reportingPeriod = CreateReportingPeriod();

        var firstImport = reportingPeriod.RegisterImport("positions-v1.xlsx", DateTimeOffset.UtcNow);
        var secondImport = reportingPeriod.RegisterImport("positions-v2.xlsx", DateTimeOffset.UtcNow);

        Assert.Equal(1, firstImport.Version);
        Assert.Equal(2, secondImport.Version);
        Assert.Equal(2, reportingPeriod.Imports.Count);
    }

    [Fact]
    public void RegisterImport_ShouldTrimOriginalFileName()
    {
        var reportingPeriod = CreateReportingPeriod();

        var reportingImport = reportingPeriod.RegisterImport("  positions.xlsx  ", DateTimeOffset.UtcNow);

        Assert.Equal("positions.xlsx", reportingImport.OriginalFileName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void RegisterImport_ShouldThrow_WhenOriginalFileNameIsEmpty(string originalFileName)
    {
        var reportingPeriod = CreateReportingPeriod();

        var act = () => reportingPeriod.RegisterImport(originalFileName, DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DomainException>(act);
        Assert.Equal("Original file name cannot be empty.", exception.Message);
    }

    private static ReportingPeriod CreateReportingPeriod()
    {
        return ReportingPeriod.Create(
            new ReportingEntityId(Guid.NewGuid()),
            new ReferencePeriod(2026, 10));
    }
}
