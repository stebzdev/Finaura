using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.ReportingPeriods.Approve;

public sealed class ApproveReportingPeriodHandler(FinauraDbContext dbContext)
{
    public async Task<Result<ApproveReportingPeriodResult>> HandleAsync(
        ApproveReportingPeriodCommand command,
        CancellationToken cancellationToken)
    {
        var reportingPeriod = await dbContext.ReportingPeriods
            .SingleOrDefaultAsync(
                x => x.Id == command.ReportingPeriodId,
                cancellationToken);

        if (reportingPeriod is null)
        {
            return ApproveReportingPeriodErrors.NotFound;
        }

        if (reportingPeriod.Status != ReportingStatus.Validated)
        {
            return ApproveReportingPeriodErrors.InvalidStatus;
        }

        reportingPeriod.Approve();

        await dbContext.SaveChangesAsync(cancellationToken);

        return new ApproveReportingPeriodResult(
            reportingPeriod.Id,
            reportingPeriod.Status);
    }
}
