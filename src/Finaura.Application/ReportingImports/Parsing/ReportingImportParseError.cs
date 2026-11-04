namespace Finaura.Application.ReportingImports.Parsing;

public sealed record ReportingImportParseError(
    int SourceRowNumber,
    string Column,
    string Message);
