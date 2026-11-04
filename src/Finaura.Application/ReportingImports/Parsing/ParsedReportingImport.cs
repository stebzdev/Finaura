namespace Finaura.Application.ReportingImports.Parsing;

public sealed record ParsedReportingImport(
    IReadOnlyCollection<ParsedFinancialPosition> Positions,
    IReadOnlyCollection<ReportingImportParseError> Errors)
{
    public bool HasErrors => Errors.Count > 0;
}
