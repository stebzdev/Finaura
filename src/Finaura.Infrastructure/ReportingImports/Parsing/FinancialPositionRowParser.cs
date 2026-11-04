using ClosedXML.Excel;
using Finaura.Application.ReportingImports.Parsing;

namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal static class FinancialPositionRowParser
{
    public static FinancialPositionRowParseResult Parse(FinancialPositionRowReader reader)
    {
        var amountResult = reader.ReadAmount();

        if (!amountResult.IsSuccess)
        {
            return FinancialPositionRowParseResult.Failure(CreateInvalidAmountError(reader.RowNumber, amountResult.RawValue));
        }

        var position = new ParsedFinancialPosition
        {
            SourceRowNumber = reader.RowNumber,
            Code = reader.PositionCode,
            Description = reader.Description,
            Category = reader.Category,
            Amount = amountResult.Value,
            Currency = reader.Currency,
        };

        return FinancialPositionRowParseResult.Success(position);
    }

    private static ReportingImportParseError CreateInvalidAmountError(int rowNumber, string amount)
    {
        return new ReportingImportParseError(
            rowNumber,
            FinancialPositionImportSchema.Amount,
            $"Value '{amount}' is not a valid amount.");
    }
}
