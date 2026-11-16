namespace Finaura.Domain.ReportingImports;

public readonly record struct ReportingImportValidationIssueId(Guid Value)
{
    public static ReportingImportValidationIssueId New() => new(Guid.NewGuid());
}
