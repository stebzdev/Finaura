using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingImports.Storage;

public interface IReportingImportStorage
{
    Task SaveAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        Stream content,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        ReportingPeriodId reportingPeriodId,
        ReportingImportId reportingImportId,
        string originalFileName,
        CancellationToken cancellationToken);
}
