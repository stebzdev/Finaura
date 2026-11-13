using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingImports.Parsing;

public static class ReportingImportParsingErrors
{
    public static readonly Error InvalidFile = new(
        "ReportingImport.InvalidFile",
        "The uploaded file is not a valid Excel workbook.",
        ErrorType.Validation);

    public static readonly Error WorksheetNotFound = new(
        "ReportingImport.WorksheetNotFound",
        "Worksheet 'Positions' was not found.",
        ErrorType.Validation);

    public static Error RequiredColumnMissing(string column) => new(
        "ReportingImport.RequiredColumnMissing",
        $"Required column '{column}' was not found.",
        ErrorType.Validation);

    public static Error DuplicateColumn(string column) => new(
        "ReportingImport.DuplicateColumn",
        $"Column '{column}' is duplicated.",
        ErrorType.Validation);

    public static Error InvalidRows => new(
        "ReportingImport.InvalidRows",
        "The imported file contains invalid row values.",
        ErrorType.Validation);
}
