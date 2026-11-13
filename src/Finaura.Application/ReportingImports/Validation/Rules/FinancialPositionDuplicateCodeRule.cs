using Finaura.Domain.FinancialPositions;
using Finaura.Domain.Validation;

namespace Finaura.Application.ReportingImports.Validation.Rules;

internal sealed class FinancialPositionDuplicateCodeRule : IReportingValidationRule
{
    public const string IssueCode = "FinancialPosition.DuplicateCode";
    public const string IssueMessage = "Financial position code is duplicated.";

    public IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        return [.. positions
            .Where(position => !string.IsNullOrWhiteSpace(position.Code))
            .GroupBy(position => position.Code, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Skip(1).Any())
            .SelectMany(group => group)
            .Select(position => new ReportingValidationIssue
            {
                Code = IssueCode,
                Message = IssueMessage,
                Severity = ValidationSeverity.Error,
                SourceRowNumber = position.SourceRowNumber,
                Field = nameof(FinancialPosition.Code),
            })];
    }
}
