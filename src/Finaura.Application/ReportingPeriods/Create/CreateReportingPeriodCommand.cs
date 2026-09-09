using Finaura.Application.Common.CQRS;
using Finaura.Domain.ReportingEntities;

namespace Finaura.Application.ReportingPeriods.Create;

public sealed record CreateReportingPeriodCommand(
     ReportingEntityId ReportingEntityId,
    int ReferenceYear,
    int ReferenceMonth)
    : ICommand<CreateReportingPeriodResponse>;
