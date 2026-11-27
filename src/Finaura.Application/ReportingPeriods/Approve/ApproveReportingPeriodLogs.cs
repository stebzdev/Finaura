using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.Approve;

internal static partial class ApproveReportingPeriodLogs
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} was not found while approving")]
    internal static partial void NotFound(ILogger logger, Guid reportingPeriodId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} cannot be approved in status {Status}")]
    internal static partial void InvalidStatus(ILogger logger, Guid reportingPeriodId, ReportingStatus status);

    [LoggerMessage(Level = LogLevel.Information, Message = "Reporting period {ReportingPeriodId} approved successfully")]
    internal static partial void Approved(ILogger logger, Guid reportingPeriodId);
}
