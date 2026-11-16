using Finaura.Domain.Validation;

namespace Finaura.Domain.ReportingImports;

public sealed record ReportingImportValidationIssueData
{
    public required ReportingImportId ReportingImportId { get; init; }

    public required string Code { get; init; }

    public required string Message { get; init; }

    public required ValidationSeverity Severity { get; init; }

    public int? SourceRowNumber { get; init; }

    public string? Field { get; init; }
}
