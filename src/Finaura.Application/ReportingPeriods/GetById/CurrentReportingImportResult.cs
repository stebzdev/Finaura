using Finaura.Application.ReportingImports.Validation;
using Finaura.Domain.ReportingImports;

namespace Finaura.Application.ReportingPeriods.GetById;

public sealed record CurrentReportingImportResult(
    ReportingImportId Id,
    int Version,
    string OriginalFileName,
    IReadOnlyCollection<ReportingValidationIssue> ValidationIssues);
