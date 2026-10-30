
namespace Finaura.Domain.FinancialPositions;

public readonly record struct FinancialPositionId(Guid Value)
{
    public static FinancialPositionId New() => new(Guid.NewGuid());
}
