using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingPeriods.Create;

public static class CreateReportingPeriodErrors
{
    public static readonly Error AlreadyExists = new(
        "ReportingPeriod.AlreadyExists",
        "A reporting period already exists for the specified entity and period.",
        ErrorType.Conflict);
}
