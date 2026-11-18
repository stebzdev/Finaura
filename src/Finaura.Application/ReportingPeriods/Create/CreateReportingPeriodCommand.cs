using Finaura.Application.Common.CQRS;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Create;

public sealed record CreateReportingPeriodCommand(ReportingEntityId ReportingEntityId, ReferencePeriod ReferencePeriod)
    : ICommand<CreateReportingPeriodResult>;
