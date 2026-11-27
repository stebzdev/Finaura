using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Notifications;

public interface IReportingSubmissionNotifier
{
    Task NotifyAsync(ReportingPeriodId reportingPeriodId, CancellationToken cancellationToken);
}
