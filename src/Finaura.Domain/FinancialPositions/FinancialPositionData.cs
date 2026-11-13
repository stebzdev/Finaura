using Finaura.Domain.ReportingImports;

namespace Finaura.Domain.FinancialPositions;

public sealed record FinancialPositionData
{
    public required ReportingImportId ReportingImportId { get; init; }

    public required int SourceRowNumber { get; init; }

    public required string Code { get; init; }

    public required string Description { get; init; }

    public required string Category { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }
}
