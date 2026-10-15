using Finaura.Domain.ReportingImports;

namespace Finaura.Application.ReportingImports.Register;

public sealed record RegisterReportingImportResult(
    ReportingImportId Id,
    int Version);
