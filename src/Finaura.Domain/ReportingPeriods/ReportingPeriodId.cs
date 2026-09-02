
namespace Finaura.Domain.ReportingPeriods;

public readonly record struct ReportingPeriodId(Guid Value)
{
    public static ReportingPeriodId New()
        => new(Guid.NewGuid());
}
