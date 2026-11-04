namespace Finaura.Application.ReportingImports.Parsing;

public sealed record ParsedFinancialPosition
{
    public required int SourceRowNumber { get; init; }

    public required string Code { get; init; }

    public required string Description { get; init; }

    public required string Category { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }
}
