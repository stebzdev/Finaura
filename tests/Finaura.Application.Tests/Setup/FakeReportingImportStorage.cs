using Finaura.Application.ReportingImports.Storage;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.Tests.Setup;

internal sealed class FakeReportingImportStorage : IReportingImportStorage
{
    public ReportingPeriodId? ReportingPeriodId { get; private set; }

    public ReportingImportId? ReportingImportId { get; private set; }

    public string? OriginalFileName { get; private set; }

    public byte[]? Content { get; private set; }

    public async Task SaveAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        Stream content,
        CancellationToken cancellationToken)
    {
        ReportingPeriodId = reportingPeriodId;
        ReportingImportId = reportingImportId;
        OriginalFileName = originalFileName;

        await using var memoryStream = new MemoryStream();

        await content.CopyToAsync(memoryStream, cancellationToken);

        Content = memoryStream.ToArray();
    }
}
