using Finaura.Domain.ReportingImports;

namespace Finaura.Domain.FinancialPositions;

public sealed record FinancialPositionData
{
    public required ReportingImportId ReportingImportId { get; init; }
    public required string Code { get; init; }
    public required string Description { get; init; }
    public required FinancialPositionCategory Category { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
}
