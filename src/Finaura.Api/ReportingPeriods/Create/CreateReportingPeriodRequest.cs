namespace Finaura.Api.ReportingPeriods.Create;

internal sealed record CreateReportingPeriodRequest(
    Guid ReportingEntityId,
    int ReferenceYear,
    int ReferenceMonth);
