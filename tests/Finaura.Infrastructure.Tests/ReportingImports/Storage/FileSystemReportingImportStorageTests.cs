using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Finaura.Infrastructure.ReportingImports.Storage;
using Finaura.Infrastructure.Tests.Setup;
using Microsoft.Extensions.Options;

namespace Finaura.Infrastructure.Tests.ReportingImports.Storage;

public class FileSystemReportingImportStorageTests
{
    [Fact]
    public async Task SaveAsync_ShouldCreateFileWithExpectedContent()
    {
        using var temporaryDirectory = new TemporaryDirectory();

        var options = Options.Create(
            new ReportingImportStorageOptions
            {
                BasePath = temporaryDirectory.Path,
            });

        var storage = new FileSystemReportingImportStorage(options);

        var reportingPeriodId = ReportingPeriodId.New();
        var reportingImportId = ReportingImportId.New();

        await using var content = new MemoryStream("fake excel content"u8.ToArray());

        await storage.SaveAsync(
            reportingPeriodId,
            reportingImportId,
            "positions.xlsx",
            content,
            CancellationToken.None);

        var expectedPath = Path.Combine(
            temporaryDirectory.Path,
            reportingPeriodId.Value.ToString(),
            reportingImportId.Value.ToString(),
            "positions.xlsx");

        Assert.True(File.Exists(expectedPath));

        var persistedContent = await File.ReadAllTextAsync(expectedPath);

        Assert.Equal("fake excel content", persistedContent);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteFileAndEmptyDirectories()
    {
        using var temporaryDirectory = new TemporaryDirectory();

        var options = Options.Create(
            new ReportingImportStorageOptions
            {
                BasePath = temporaryDirectory.Path,
            });

        var storage = new FileSystemReportingImportStorage(options);

        var reportingPeriodId = ReportingPeriodId.New();
        var reportingImportId = ReportingImportId.New();

        await using var content = new MemoryStream("fake excel content"u8.ToArray());

        await storage.SaveAsync(
            reportingPeriodId,
            reportingImportId,
            "positions.xlsx",
            content,
            CancellationToken.None);

        await storage.DeleteAsync(
            reportingPeriodId,
            reportingImportId,
            "positions.xlsx",
            CancellationToken.None);

        var reportingPeriodDirectory = Path.Combine(
            temporaryDirectory.Path,
            reportingPeriodId.Value.ToString());

        Assert.False(Directory.Exists(reportingPeriodDirectory));
    }

    [Fact]
    public async Task SaveAsync_ShouldUseOnlyFileName_WhenPathIsProvided()
    {
        using var temporaryDirectory = new TemporaryDirectory();

        var options = Options.Create(
            new ReportingImportStorageOptions
            {
                BasePath = temporaryDirectory.Path,
            });

        var storage = new FileSystemReportingImportStorage(options);

        var reportingPeriodId = ReportingPeriodId.New();
        var reportingImportId = ReportingImportId.New();

        await using var content = new MemoryStream("fake excel content"u8.ToArray());

        await storage.SaveAsync(
            reportingPeriodId,
            reportingImportId,
            "../../positions.xlsx",
            content,
            CancellationToken.None);

        var expectedPath = Path.Combine(
            temporaryDirectory.Path,
            reportingPeriodId.Value.ToString(),
            reportingImportId.Value.ToString(),
            "positions.xlsx");

        Assert.True(File.Exists(expectedPath));
    }
}
