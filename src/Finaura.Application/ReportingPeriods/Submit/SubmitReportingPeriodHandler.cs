using System.Diagnostics.CodeAnalysis;
using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingPeriods.Notifications;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.Submit;

public sealed class SubmitReportingPeriodHandler(
    FinauraDbContext dbContext,
    IReportingSubmissionNotifier notifier,
    ILogger<SubmitReportingPeriodHandler> logger)
{
    public async Task<Result<SubmitReportingPeriodResult>> HandleAsync(
        SubmitReportingPeriodCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var reportingPeriod = await dbContext.ReportingPeriods
            .SingleOrDefaultAsync(
                x => x.Id == command.ReportingPeriodId,
                cancellationToken);

        if (reportingPeriod is null)
        {
            SubmitReportingPeriodLogs.NotFound(logger, command.ReportingPeriodId.Value);

            return SubmitReportingPeriodErrors.NotFound;
        }

        if (reportingPeriod.Status != ReportingStatus.Approved)
        {
            SubmitReportingPeriodLogs.InvalidStatus(logger, reportingPeriod.Id.Value, reportingPeriod.Status);

            return SubmitReportingPeriodErrors.InvalidStatus;
        }

        reportingPeriod.Submit();

        await dbContext.SaveChangesAsync(cancellationToken);

        SubmitReportingPeriodLogs.Submitted(logger, reportingPeriod.Id.Value);

        await NotifySubmissionAsync(reportingPeriod.Id, cancellationToken);

        return new SubmitReportingPeriodResult(reportingPeriod.Id, reportingPeriod.Status);
    }

    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "Submission notifications are best-effort and must not affect an already persisted submission.")]
    private async Task NotifySubmissionAsync(ReportingPeriodId reportingPeriodId, CancellationToken cancellationToken)
    {
        try
        {
            await notifier.NotifyAsync(reportingPeriodId, cancellationToken);
        }
        catch (Exception exception)
        {
            SubmitReportingPeriodLogs.NotificationFailed(logger, reportingPeriodId.Value, exception);
        }
    }
}
