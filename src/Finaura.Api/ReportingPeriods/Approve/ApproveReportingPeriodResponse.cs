using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Approve;

internal sealed record ApproveReportingPeriodResponse(Guid Id, ReportingStatus Status);
