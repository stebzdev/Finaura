using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingPeriods.GetById;

internal static class GetReportingPeriodByIdErrors
{
    public static readonly Error NotFound = new(
        "ReportingPeriod.NotFound",
        "The specified reporting period does not exist.",
        ErrorType.NotFound);
}
