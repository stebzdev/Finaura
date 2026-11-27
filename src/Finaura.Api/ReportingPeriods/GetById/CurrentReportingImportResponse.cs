namespace Finaura.Api.ReportingPeriods.GetById;

internal sealed record CurrentReportingImportResponse(
    Guid Id,
    int Version,
    string OriginalFileName,
    IReadOnlyCollection<ValidationIssueResponse> ValidationIssues);
