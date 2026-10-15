using Finaura.Domain.ReportingEntities;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingEntities.Create;

internal static partial class CreateReportingEntityLogs
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Reporting entity with code {ReportingEntityCode} already exists")]
    internal static partial void AlreadyExists(ILogger logger, string reportingEntityCode);

    [LoggerMessage(Level = LogLevel.Information, Message = "Reporting entity {ReportingEntityId} created with code {ReportingEntityCode}")]
    internal static partial void Created(ILogger logger, Guid reportingEntityId, string reportingEntityCode);
}
