using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.Approve;

public sealed class ApproveReportingPeriodHandler(
    FinauraDbContext dbContext,
    ILogger<ApproveReportingPeriodHandler> logger)
{
    public async Task<Result<ApproveReportingPeriodResult>> HandleAsync(
        ApproveReportingPeriodCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var reportingPeriod = await dbContext.ReportingPeriods
            .SingleOrDefaultAsync(
                x => x.Id == command.ReportingPeriodId,
                cancellationToken);

        if (reportingPeriod is null)
        {
            ApproveReportingPeriodLogs.NotFound(logger, command.ReportingPeriodId.Value);

            return ApproveReportingPeriodErrors.NotFound;
        }

        if (reportingPeriod.Status != ReportingStatus.Validated)
        {
            ApproveReportingPeriodLogs.InvalidStatus(logger, reportingPeriod.Id.Value, reportingPeriod.Status);

            return ApproveReportingPeriodErrors.InvalidStatus;
        }

        reportingPeriod.Approve();

        await dbContext.SaveChangesAsync(cancellationToken);

        ApproveReportingPeriodLogs.Approved(logger, reportingPeriod.Id.Value);

        return new ApproveReportingPeriodResult(reportingPeriod.Id, reportingPeriod.Status);
    }
}
