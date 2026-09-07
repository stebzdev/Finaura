using Finaura.Domain.Common;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Domain.Tests.ReportingPeriods;

public sealed class ReportingPeriodTests
{
    [Fact]
    public void Create_ShouldSetStatusToDraft()
    {
        var reportingEntityId =
            new ReportingEntityId(Guid.NewGuid());

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntityId,
            2026,
            6);

        Assert.Equal(ReportingStatus.Draft, reportingPeriod.Status);
    }

    [Fact]
    public void Create_ShouldGenerateId()
    {
        var reportingPeriod = ReportingPeriod.Create(
            new ReportingEntityId(Guid.NewGuid()),
            2026,
            6);

        Assert.NotEqual(Guid.Empty, reportingPeriod.Id.Value);
    }

    [Fact]
    public void Create_ShouldStoreReferencePeriod()
    {
        var reportingEntityId =
            new ReportingEntityId(Guid.NewGuid());

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntityId,
            2026,
            6);

        Assert.Equal(reportingEntityId, reportingPeriod.ReportingEntityId);
        Assert.Equal(2026, reportingPeriod.ReferenceYear);
        Assert.Equal(6, reportingPeriod.ReferenceMonth);
    }

    [Fact]
    public void Create_WithEmptyReportingEntityId_ShouldThrow()
    {
        void Action() => ReportingPeriod.Create(
            new ReportingEntityId(Guid.Empty),
            2026,
            6);

        Assert.Throws<DomainException>(Action);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Create_WithInvalidMonth_ShouldThrow(int month)
    {
        void Action() => ReportingPeriod.Create(
            new ReportingEntityId(Guid.NewGuid()),
            2026,
            month);

        Assert.Throws<DomainException>(Action);
    }

    [Fact]
    public void Create_WithInvalidYear_ShouldThrow()
    {
        void Action() => ReportingPeriod.Create(
            new ReportingEntityId(Guid.NewGuid()),
            0,
            6);

        Assert.Throws<DomainException>(Action);
    }
}
