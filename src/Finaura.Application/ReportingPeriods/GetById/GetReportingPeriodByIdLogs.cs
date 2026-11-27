using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.GetById;

internal static partial class GetReportingPeriodByIdLogs
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period {ReportingPeriodId} was not found")]
    internal static partial void NotFound(ILogger logger, Guid reportingPeriodId);
}
