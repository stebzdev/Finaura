using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Validate;

internal sealed record ValidateReportingPeriodResponse(ReportingStatus Status, IReadOnlyCollection<ValidationIssueResponse> Issues);
