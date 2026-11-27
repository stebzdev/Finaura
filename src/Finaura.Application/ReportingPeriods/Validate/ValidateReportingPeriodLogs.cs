using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.Validate;

internal static partial class ValidateReportingPeriodLogs
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} was not found while validating")]
    internal static partial void NotFound(ILogger logger, Guid reportingPeriodId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} cannot be validated in status {Status}")]
    internal static partial void InvalidStatus(ILogger logger, Guid reportingPeriodId, ReportingStatus status);

    [LoggerMessage(Level = LogLevel.Information, Message = "Validation completed for reporting period {ReportingPeriodId}, import version {ImportVersion}, with status {Status} and {IssueCount} issues")]
    internal static partial void ValidationCompleted(
        ILogger logger,
        Guid reportingPeriodId,
        int importVersion,
        ReportingStatus status,
        int issueCount);
}
