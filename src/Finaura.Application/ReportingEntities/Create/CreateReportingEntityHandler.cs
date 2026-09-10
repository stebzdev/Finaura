using Finaura.Application.Common.CQRS;
using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Domain.ReportingEntities;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.ReportingEntities.Create;

public sealed class CreateReportingEntityHandler(FinauraDbContext dbContext) : ICommandHandler<CreateReportingEntityCommand, CreateReportingEntityResult>
{
    public async Task<Result<CreateReportingEntityResult>> HandleAsync(CreateReportingEntityCommand command, CancellationToken cancellationToken)
    {
        var alreadyExists = await dbContext.ReportingEntities.AnyAsync(
            x => x.Code == command.Code,
            cancellationToken);

        if (alreadyExists)
        {
            return Result<CreateReportingEntityResult>.Failure(CreateReportingEntityErrors.AlreadyExists);
        }

        var reportingEntity = ReportingEntity.Create(command.Name, command.Code);

        dbContext.ReportingEntities.Add(reportingEntity);

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new CreateReportingEntityResult(reportingEntity.Id);

        return Result<CreateReportingEntityResult>.Success((CreateReportingEntityResult)response);
    }
}
