using ClosedXML.Excel;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Parsing;

namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal static class FinancialPositionHeaderParser
{
    public static Result<FinancialPositionColumnMap> Parse(IXLRow headerRow)
    {
        var excelColumns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var cell in headerRow.CellsUsed())
        {
            var name = cell.GetString().Trim();

            if (string.IsNullOrEmpty(name))
            {
                continue;
            }

            if (!excelColumns.TryAdd(name, cell.Address.ColumnNumber))
            {
                return ReportingImportParsingErrors.DuplicateColumn(name);
            }
        }

        var missingColumn = FinancialPositionImportSchema.RequiredColumns.FirstOrDefault(column => !excelColumns.ContainsKey(column));

        if (missingColumn is not null)
        {
            return ReportingImportParsingErrors.RequiredColumnMissing(missingColumn);
        }

        return new FinancialPositionColumnMap
        {
            PositionCode = excelColumns[FinancialPositionImportSchema.PositionCode],
            Description = excelColumns[FinancialPositionImportSchema.Description],
            Category = excelColumns[FinancialPositionImportSchema.Category],
            Amount = excelColumns[FinancialPositionImportSchema.Amount],
            Currency = excelColumns[FinancialPositionImportSchema.Currency],
        };
    }
}
