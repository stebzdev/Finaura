using Finaura.Application.ReportingImports.Validation;
using Finaura.Domain.FinancialPositions;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Application.ReportingImports.Validation;

internal sealed class ReportingValidationRuleComposite(
    [FromKeyedServices(ReportingValidationRuleComposite.RuleKey)] IReadOnlyCollection<IReportingValidationRule> rules)
    : IReportingValidationRule
{
    internal const string RuleKey = "ReportingValidationRule";

    public IReadOnlyCollection<ReportingValidationIssue> Validate(IReadOnlyCollection<FinancialPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        return [.. rules.SelectMany(rule => rule.Validate(positions))];
    }
}
