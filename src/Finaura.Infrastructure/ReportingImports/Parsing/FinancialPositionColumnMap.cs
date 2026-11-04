namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal sealed record FinancialPositionColumnMap
{
    public required int PositionCode { get; init; }

    public required int Description { get; init; }

    public required int Category { get; init; }

    public required int Amount { get; init; }

    public required int Currency { get; init; }
}
