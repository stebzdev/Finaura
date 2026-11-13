using Finaura.Domain.FinancialPositions;
using Finaura.Domain.Validation;

namespace Finaura.Application.ReportingImports.Validation.Rules;

internal sealed class FinancialPositionNegativeAmountRule : IReportingValidationRule
{
    public const string IssueCode = "FinancialPosition.NegativeAmount";
    public const string IssueMessage = "Financial position amount is negative.";

    public IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        return [.. positions
            .Where(position => position.Amount < 0)
            .Select(position => new ReportingValidationIssue
            {
                Code = IssueCode,
                Message = IssueMessage,
                Severity = ValidationSeverity.Warning,
                SourceRowNumber = position.SourceRowNumber,
                Field = nameof(FinancialPosition.Amount),
            })];
    }
}
