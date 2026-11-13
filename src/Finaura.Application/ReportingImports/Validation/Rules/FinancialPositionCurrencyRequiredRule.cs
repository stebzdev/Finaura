using Finaura.Domain.FinancialPositions;
using Finaura.Domain.Validation;

namespace Finaura.Application.ReportingImports.Validation.Rules;

internal sealed class FinancialPositionCurrencyRequiredRule : IReportingValidationRule
{
    public const string IssueCode = "FinancialPosition.CurrencyRequired";
    public const string IssueMessage = "Financial position currency is required.";

    public IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        return [.. positions
            .Where(position => string.IsNullOrWhiteSpace(position.Currency))
            .Select(position => new ReportingValidationIssue
            {
                Code = IssueCode,
                Message = IssueMessage,
                Severity = ValidationSeverity.Error,
                SourceRowNumber = position.SourceRowNumber,
                Field = nameof(FinancialPosition.Currency),
            })];
    }
}
