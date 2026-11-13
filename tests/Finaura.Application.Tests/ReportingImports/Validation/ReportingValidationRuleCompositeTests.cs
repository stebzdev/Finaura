using Finaura.Application.ReportingImports.Validation;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.Validation;
using NSubstitute;

namespace Finaura.Application.Tests.ReportingImports.Validation;

public sealed class ReportingValidationRuleCompositeTests
{
    [Fact]
    public void Validate_ShouldAggregateIssuesFromAllRules()
    {
        var firstIssue = CreateIssue("Rule.First");
        var secondIssue = CreateIssue("Rule.Second");

        var firstRule = Substitute.For<IReportingValidationRule>();
        var secondRule = Substitute.For<IReportingValidationRule>();

        firstRule.Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>()).Returns([firstIssue]);
        secondRule.Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>()).Returns([secondIssue]);

        IReportingValidationRule[] rules =
        [
            firstRule,
            secondRule,
        ];

        var composite = new ReportingValidationRuleComposite(rules);

        var issues = composite.Validate([]);

        Assert.Equal(2, issues.Count);
        Assert.Contains(firstIssue, issues);
        Assert.Contains(secondIssue, issues);
    }

    [Fact]
    public void Validate_WhenRulesReturnNoIssues_ShouldReturnEmptyCollection()
    {
        var firstRule = Substitute.For<IReportingValidationRule>();
        var secondRule = Substitute.For<IReportingValidationRule>();

        firstRule.Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>()).Returns([]);
        secondRule.Validate(Arg.Any<IReadOnlyCollection<FinancialPosition>>()).Returns([]);

        IReportingValidationRule[] rules =
        [
            firstRule,
            secondRule,
        ];

        var composite = new ReportingValidationRuleComposite(rules);

        var issues = composite.Validate([]);

        Assert.Empty(issues);
    }

    private static ReportingValidationIssue CreateIssue(string code)
    {
        return new ReportingValidationIssue
        {
            Code = code,
            Message = "Validation issue.",
            Severity = ValidationSeverity.Error,
        };
    }
}
