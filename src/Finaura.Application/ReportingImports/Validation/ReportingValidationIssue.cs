using Finaura.Domain.Validation;

namespace Finaura.Application.ReportingImports.Validation;

public sealed record ReportingValidationIssue
{
    public required string Code { get; init; }

    public required string Message { get; init; }

    public required ValidationSeverity Severity { get; init; }

    public int? SourceRowNumber { get; init; }

    public string? Field { get; init; }
}
