using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingPeriods.Validate;

internal static class ValidateReportingPeriodErrors
{
    public static readonly Error NotFound = new(
        "ReportingPeriod.NotFound",
        "The specified reporting period does not exist.",
        ErrorType.NotFound);

    public static readonly Error InvalidStatus = new(
        "ReportingPeriod.InvalidStatusForValidation",
        "The reporting period cannot be validated in its current status.",
        ErrorType.Conflict);
}
