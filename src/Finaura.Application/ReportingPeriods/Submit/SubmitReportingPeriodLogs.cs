using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.Submit;

internal static partial class SubmitReportingPeriodLogs
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} was not found while submitting")]
    internal static partial void NotFound(ILogger logger, Guid reportingPeriodId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} cannot be submitted in status {Status}")]
    internal static partial void InvalidStatus(ILogger logger, Guid reportingPeriodId, ReportingStatus status);

    [LoggerMessage(Level = LogLevel.Information, Message = "Reporting period {ReportingPeriodId} submitted successfully")]
    internal static partial void Submitted(ILogger logger, Guid reportingPeriodId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Failed to send submission notification for reporting period {ReportingPeriodId}")]
    internal static partial void NotificationFailed(ILogger logger, Guid reportingPeriodId, Exception exception);
}
