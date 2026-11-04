using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Parsing;

namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal sealed class ClosedXmlReportingImportParser : IReportingImportParser
{
    public Result<ParsedReportingImport> Parse(
        Stream content,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            using var workbook = new XLWorkbook(content);

            cancellationToken.ThrowIfCancellationRequested();

            return ParseWorkbook(workbook, cancellationToken);
        }
        catch (Exception exception)
            when (IsInvalidWorkbookException(exception))
        {
            return ReportingImportParsingErrors.InvalidFile;
        }
    }

    private static Result<ParsedReportingImport> ParseWorkbook(
        XLWorkbook workbook,
        CancellationToken cancellationToken)
    {
        if (!workbook.TryGetWorksheet(
                FinancialPositionImportSchema.WorksheetName,
                out var worksheet))
        {
            return ReportingImportParsingErrors.WorksheetNotFound;
        }

        var columnMapResult = FinancialPositionHeaderParser.Parse(worksheet.FirstRow());

        if (columnMapResult.IsFailure)
        {
            return columnMapResult.Error;
        }

        return ParseRows(
            worksheet,
            columnMapResult.Value,
            cancellationToken);
    }

    private static ParsedReportingImport ParseRows(
        IXLWorksheet worksheet,
        FinancialPositionColumnMap columnMap,
        CancellationToken cancellationToken)
    {
        var positions = new List<ParsedFinancialPosition>();
        var errors = new List<ReportingImportParseError>();

        foreach (var row in worksheet.RowsUsed().Skip(1))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var reader = new FinancialPositionRowReader(row, columnMap);

            if (reader.IsEmpty)
            {
                continue;
            }

            var result = FinancialPositionRowParser.Parse(reader);

            if (result.IsSuccess)
            {
                positions.Add(result.Position);
            }
            else
            {
                errors.Add(result.Error);
            }
        }

        return new ParsedReportingImport(positions, errors);
    }

    private static bool IsInvalidWorkbookException(Exception exception)
    {
        return exception is IOException
            or InvalidDataException
            or OpenXmlPackageException;
    }
}
