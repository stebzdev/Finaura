using Finaura.Application.ReportingImports.Storage;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.Tests.Setup;

internal sealed class FakeReportingImportStorage(
    bool throwOnSave = false,
    CancellationTokenSource? cancelAfterSave = null) : IReportingImportStorage
{
    public ReportingPeriodId? ReportingPeriodId { get; private set; }

    public ReportingImportId? ReportingImportId { get; private set; }

    public string? OriginalFileName { get; private set; }

    public byte[]? Content { get; private set; }

    public int SaveCallCount { get; private set; }

    public int DeleteCallCount { get; private set; }

    public async Task SaveAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        Stream content,
        CancellationToken cancellationToken)
    {
        SaveCallCount++;

        if (throwOnSave)
        {
            throw new IOException("Simulated storage failure.");
        }

        ReportingPeriodId = reportingPeriodId;
        ReportingImportId = reportingImportId;
        OriginalFileName = originalFileName;

        await using var memoryStream = new MemoryStream();

        await content.CopyToAsync(memoryStream, cancellationToken);

        Content = memoryStream.ToArray();

        if (cancelAfterSave is not null)
        {
            await cancelAfterSave.CancelAsync();
        }
    }

    public Task DeleteAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        DeleteCallCount++;

        ReportingPeriodId = reportingPeriodId;
        ReportingImportId = reportingImportId;
        OriginalFileName = originalFileName;
        Content = null;

        return Task.CompletedTask;
    }
}
