using ClosedXML.Excel;

namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal sealed class FinancialPositionRowReader(
    IXLRow row,
    FinancialPositionColumnMap columns)
{
    public int RowNumber => row.RowNumber();

    public string PositionCode => ReadText(columns.PositionCode);

    public string Description => ReadText(columns.Description);

    public string Category => ReadText(columns.Category);

    public string Currency => ReadText(columns.Currency);

    public CellReadResult<decimal> ReadAmount() => ReadValue<decimal>(columns.Amount);

    public bool IsEmpty =>
        row.Cell(columns.PositionCode).IsEmpty()
        && row.Cell(columns.Description).IsEmpty()
        && row.Cell(columns.Category).IsEmpty()
        && row.Cell(columns.Amount).IsEmpty()
        && row.Cell(columns.Currency).IsEmpty();

    private string ReadText(int column)
    {
        return row.Cell(column).GetString().Trim();
    }

    private CellReadResult<T> ReadValue<T>(int column)
    {
        var cell = row.Cell(column);

        return cell.TryGetValue<T>(out var value)
            ? CellReadResult<T>.Success(value)
            : CellReadResult<T>.Failure(cell.GetString());
    }
}
