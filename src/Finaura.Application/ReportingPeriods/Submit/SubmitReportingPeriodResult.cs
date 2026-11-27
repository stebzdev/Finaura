using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Submit;

public sealed record SubmitReportingPeriodResult(ReportingPeriodId Id, ReportingStatus Status);
