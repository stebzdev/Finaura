using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Submit;

internal sealed record SubmitReportingPeriodResponse(Guid Id, ReportingStatus Status);
