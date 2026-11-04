namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal static class FinancialPositionImportSchema
{
    public const string WorksheetName = "Positions";

    public const string PositionCode = "PositionCode";
    public const string Description = "Description";
    public const string Category = "Category";
    public const string Amount = "Amount";
    public const string Currency = "Currency";

    public static IReadOnlyCollection<string> RequiredColumns { get; } =
    [
        PositionCode,
        Description,
        Category,
        Amount,
        Currency,
    ];
}
