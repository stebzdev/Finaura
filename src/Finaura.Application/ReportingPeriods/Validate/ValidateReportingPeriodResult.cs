using Finaura.Application.ReportingImports.Validation;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingPeriods.Validate;

public sealed record ValidateReportingPeriodResult(ReportingStatus Status, IReadOnlyCollection<ReportingValidationIssue> Issues);
