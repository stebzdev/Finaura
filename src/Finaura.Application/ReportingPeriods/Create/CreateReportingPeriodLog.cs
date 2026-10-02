using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.Create;

internal static partial class CreateReportingPeriodLog
{
    [LoggerMessage( Level = LogLevel.Warning, Message = "Reporting entity {ReportingEntityId} was not found while creating a reporting period")]
    public static partial void ReportingEntityNotFound(ILogger logger, ReportingEntityId reportingEntityId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting period already exists for reporting entity {ReportingEntityId} and reference period {ReferencePeriod}")]
    public static partial void AlreadyExists(ILogger logger, ReportingEntityId reportingEntityId, ReferencePeriod referencePeriod);

    [LoggerMessage(Level = LogLevel.Information, Message = "Reporting period {ReportingPeriodId} created for reporting entity {ReportingEntityId} and reference period {ReferencePeriod}")]
    public static partial void Created(ILogger logger, ReportingPeriodId reportingPeriodId, ReportingEntityId reportingEntityId, ReferencePeriod referencePeriod);
}
