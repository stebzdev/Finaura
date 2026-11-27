using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.GetById;

internal sealed record GetReportingPeriodByIdResponse(
    Guid Id,
    Guid ReportingEntityId,
    int ReferenceYear,
    int ReferenceMonth,
    ReportingStatus Status,
    CurrentReportingImportResponse? CurrentImport);
