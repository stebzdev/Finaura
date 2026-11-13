using Finaura.Domain.FinancialPositions;
using Finaura.Domain.Validation;

namespace Finaura.Application.ReportingImports.Validation.Rules;

internal sealed class FinancialPositionCategorySupportedRule : IReportingValidationRule
{
    public const string IssueCode = "FinancialPosition.CategoryNotSupported";
    public const string IssueMessage = "Financial position category is not supported.";

    public IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        return [.. positions
            .Where(position => !string.IsNullOrWhiteSpace(position.Category) &&
                                !Enum.TryParse<FinancialPositionCategory>(position.Category, ignoreCase: true, out _))
            .Select(position => new ReportingValidationIssue
            {
                Code = IssueCode,
                Message = IssueMessage,
                Severity = ValidationSeverity.Error,
                SourceRowNumber = position.SourceRowNumber,
                Field = nameof(FinancialPosition.Category),
            })];
    }
}
