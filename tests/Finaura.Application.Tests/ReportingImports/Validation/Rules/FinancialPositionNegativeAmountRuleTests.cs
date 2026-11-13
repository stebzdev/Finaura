using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionNegativeAmountRuleTests
{
    [Fact]
    public void Validate_WithPositiveAmount_ShouldReturnNoIssues()
    {
        var position = CreatePosition(100m);
        var rule = new FinancialPositionNegativeAmountRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithZeroAmount_ShouldReturnNoIssues()
    {
        var position = CreatePosition(0m);
        var rule = new FinancialPositionNegativeAmountRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithNegativeAmount_ShouldReturnWarning()
    {
        var position = CreatePosition(-100m);
        var rule = new FinancialPositionNegativeAmountRule();

        var issues = rule.Validate([position]);

        var issue = Assert.Single(issues);

        Assert.Equal(FinancialPositionNegativeAmountRule.IssueCode, issue.Code);
        Assert.Equal(FinancialPositionNegativeAmountRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Warning, issue.Severity);
        Assert.Equal(position.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(nameof(FinancialPosition.Amount), issue.Field);
    }

    private static FinancialPosition CreatePosition(decimal amount)
    {
        return FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = ReportingImportId.New(),
                SourceRowNumber = 2,
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = amount,
                Currency = "EUR",
            });
    }
}
