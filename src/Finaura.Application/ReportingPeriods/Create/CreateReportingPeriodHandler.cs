using Finaura.Application.Common.CQRS;
using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.ReportingPeriods.Create;

public sealed class CreateReportingPeriodHandler(FinauraDbContext dbContext) : ICommandHandler<CreateReportingPeriodCommand, CreateReportingPeriodResponse>
{

    public async Task<Result<CreateReportingPeriodResponse>> HandleAsync(CreateReportingPeriodCommand command, CancellationToken cancellationToken)
    {
        var alreadyExists = await dbContext.ReportingPeriods.AnyAsync(
            x => x.ReportingEntityId == command.ReportingEntityId &&
                    x.ReferenceYear == command.ReferenceYear &&
                    x.ReferenceMonth == command.ReferenceMonth,
            cancellationToken);

        if (alreadyExists)
        {
            return Result<CreateReportingPeriodResponse>.Failure(CreateReportingPeriodErrors.AlreadyExists);
        }

        var reportingPeriod = ReportingPeriod.Create(
            command.ReportingEntityId,
            command.ReferenceYear,
            command.ReferenceMonth);

        dbContext.ReportingPeriods.Add(reportingPeriod);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new CreateReportingPeriodResponse(reportingPeriod.Id.Value);
        return Result<CreateReportingPeriodResponse>.Success(response);
    }
}
