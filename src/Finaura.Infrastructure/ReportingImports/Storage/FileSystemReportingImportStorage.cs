using System.Diagnostics.CodeAnalysis;
using Finaura.Application.ReportingImports.Storage;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.Options;

namespace Finaura.Infrastructure.ReportingImports.Storage;

[SuppressMessage(
    "Performance",
    "CA1812:Avoid uninstantiated internal classes",
    Justification = "The class is instantiated by dependency injection.")]
internal sealed class FileSystemReportingImportStorage(
    IOptions<ReportingImportStorageOptions> options) : IReportingImportStorage
{
    private readonly string _basePath = options.Value.BasePath;

    public async Task SaveAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        Stream content,
        CancellationToken cancellationToken)
    {
        var directoryPath = Path.Combine(
            _basePath,
            reportingPeriodId.Value.ToString(),
            reportingImportId.Value.ToString());

        Directory.CreateDirectory(directoryPath);

        var fileName = Path.GetFileName(originalFileName);

        var filePath = Path.Combine(directoryPath, fileName);

        await using var fileStream = File.Create(filePath);

        await content.CopyToAsync(fileStream, cancellationToken);
    }

    public Task DeleteAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var directoryPath = Path.Combine(
            _basePath,
            reportingPeriodId.Value.ToString(),
            reportingImportId.Value.ToString());

        var fileName = Path.GetFileName(originalFileName);
        var filePath = Path.Combine(directoryPath, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        if (Directory.Exists(directoryPath) && !Directory.EnumerateFileSystemEntries(directoryPath).Any())
        {
            Directory.Delete(directoryPath);
        }

        var reportingPeriodDirectory = Path.GetDirectoryName(directoryPath);

        if (reportingPeriodDirectory is not null &&
            Directory.Exists(reportingPeriodDirectory) &&
            !Directory.EnumerateFileSystemEntries(reportingPeriodDirectory).Any())
        {
            Directory.Delete(reportingPeriodDirectory);
        }

        return Task.CompletedTask;
    }
}
