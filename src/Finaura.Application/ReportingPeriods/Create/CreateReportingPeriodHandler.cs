using Finaura.Application.Common;
using Finaura.Application.Common.Persistence;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Create;

public sealed class CreateReportingPeriodHandler(FinauraDbContext dbContext) : ICommandHandler<CreateReportingPeriodCommand, CreateReportingPeriodResponse>
{

    public async Task<CreateReportingPeriodResponse> HandleAsync(CreateReportingPeriodCommand command, CancellationToken cancellationToken)
    {
        var reportingPeriod = ReportingPeriod.Create(
            command.ReportingEntityId,
            command.ReferenceYear,
            command.ReferenceMonth);

        dbContext.ReportingPeriods.Add(reportingPeriod);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreateReportingPeriodResponse(reportingPeriod.Id.Value);
    }
}
