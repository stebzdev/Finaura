using Finaura.Domain.FinancialPositions;

namespace Finaura.Application.ReportingImports.Validation;

public interface IReportingValidationRule
{
    IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions);
}
