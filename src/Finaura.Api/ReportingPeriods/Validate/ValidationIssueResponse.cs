using Finaura.Domain.Validation;

namespace Finaura.Api.ReportingPeriods.Validate;

internal sealed record ValidationIssueResponse(
    string Code,
    string Message,
    ValidationSeverity Severity,
    int? SourceRowNumber,
    string? Field);
