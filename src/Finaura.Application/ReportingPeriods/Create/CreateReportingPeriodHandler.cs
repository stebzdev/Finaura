using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Create;

public sealed class CreateReportingPeriodHandler
{
    public CreateReportingPeriodResponse Handle(
        CreateReportingPeriodCommand command)
    {
        var reportingEntityId =
            new ReportingEntityId(command.ReportingEntityId);

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntityId,
            command.ReferenceYear,
            command.ReferenceMonth);

        return new CreateReportingPeriodResponse(
            reportingPeriod.Id.Value);
    }
}