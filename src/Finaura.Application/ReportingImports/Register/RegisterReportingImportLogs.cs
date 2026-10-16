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

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to register reporting import {ReportingImportId}")]
    internal static partial void LogReportingImportFailed(
        ILogger logger,
        Guid reportingImportId,
        Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to clean up file for reporting import {ReportingImportId}")]
    internal static partial void LogFileCleanupFailed(
        ILogger logger,
        Guid reportingImportId,
        Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to rollback database transaction for reporting import {ReportingImportId}")]
    internal static partial void LogDatabaseRollbackFailed(
        ILogger logger,
        Guid reportingImportId,
        Exception exception);
}
