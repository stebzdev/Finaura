using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingImports;

internal static partial class RegisterReportingImportLogs
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period with id {ReportingPeriodId} was not found")]
    internal static partial void LogReportingPeriodNotFound(ILogger logger, Guid reportingPeriodId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Registered reporting import {ReportingImportId} version {Version} for reporting period {ReportingPeriodId}")]
    internal static partial void LogReportingImportRegistered(
        ILogger logger,
        Guid reportingImportId,
        int version,
        Guid reportingPeriodId);
}
