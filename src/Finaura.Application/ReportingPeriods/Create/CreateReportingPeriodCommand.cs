namespace Finaura.Application.ReportingPeriods.Create;

public sealed record CreateReportingPeriodCommand(
    Guid ReportingEntityId,
    int ReferenceYear,
    int ReferenceMonth);