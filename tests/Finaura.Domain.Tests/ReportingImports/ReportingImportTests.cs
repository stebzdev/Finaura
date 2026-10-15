using Finaura.Domain.Common;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Domain.Tests.ReportingImports;

public sealed class ReportingImportTests
{
    [Fact]
    public void Create_ShouldCreateReportingImport()
    {
        var reportingPeriodId = new ReportingPeriodId(Guid.NewGuid());
        var createdAtUtc = DateTimeOffset.UtcNow;

        var reportingImport = ReportingImport.Create(
            reportingPeriodId,
            1,
            "positions.xlsx",
            createdAtUtc);

        Assert.NotEqual(Guid.Empty, reportingImport.Id.Value);
        Assert.Equal(reportingPeriodId, reportingImport.ReportingPeriodId);
        Assert.Equal(1, reportingImport.Version);
        Assert.Equal("positions.xlsx", reportingImport.OriginalFileName);
        Assert.Equal(createdAtUtc, reportingImport.CreatedAtUtc);
    }

    [Fact]
    public void Create_ShouldTrimOriginalFileName()
    {
        var reportingImport = ReportingImport.Create(
            new ReportingPeriodId(Guid.NewGuid()),
            1,
            "  positions.xlsx  ",
            DateTimeOffset.UtcNow);

        Assert.Equal("positions.xlsx", reportingImport.OriginalFileName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_ShouldThrow_WhenOriginalFileNameIsEmpty(string? originalFileName)
    {
        var act = () => ReportingImport.Create(
            new ReportingPeriodId(Guid.NewGuid()),
            1,
            originalFileName!,
            DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DomainException>(act);

        Assert.Equal("Original file name cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_ShouldThrow_WhenVersionIsNotPositive(int version)
    {
        var act = () => ReportingImport.Create(
            new ReportingPeriodId(Guid.NewGuid()),
            version,
            "positions.xlsx",
            DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DomainException>(act);

        Assert.Equal("Import version must be greater than zero.", exception.Message);
    }
}

