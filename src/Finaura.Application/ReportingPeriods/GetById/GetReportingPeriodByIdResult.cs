using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.GetById;

public sealed record GetReportingPeriodByIdResult(
    ReportingPeriodId Id,
    ReportingEntityId ReportingEntityId,
    ReferencePeriod ReferencePeriod,
    ReportingStatus Status,
    CurrentReportingImportResult? CurrentImport);
