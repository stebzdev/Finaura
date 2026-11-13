using Finaura.Domain.FinancialPositions;
using Finaura.Domain.Validation;

namespace Finaura.Application.ReportingImports.Validation.Rules;

internal sealed class ReportingImportEmptyRule : IReportingValidationRule
{
    public const string IssueCode = "ReportingImport.Empty";
    public const string IssueMessage = "The reporting import does not contain financial positions.";

    public IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        if (positions.Count > 0)
        {
            return [];
        }

        return
        [
            new ReportingValidationIssue
            {
                Code = IssueCode,
                Message = IssueMessage,
                Severity = ValidationSeverity.Error,
            },
        ];
    }
}
