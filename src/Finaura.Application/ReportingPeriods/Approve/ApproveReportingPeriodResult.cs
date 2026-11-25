using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Approve;

public sealed record ApproveReportingPeriodResult(ReportingPeriodId Id, ReportingStatus Status);
