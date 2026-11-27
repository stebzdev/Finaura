using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingPeriods.Submit;

internal static class SubmitReportingPeriodErrors
{
    public static readonly Error NotFound = new(
        "ReportingPeriod.NotFound",
        "The specified reporting period does not exist.",
        ErrorType.NotFound);

    public static readonly Error InvalidStatus = new(
        "ReportingPeriod.InvalidStatusForSubmission",
        "The reporting period cannot be submitted in its current status.",
        ErrorType.Conflict);
}
