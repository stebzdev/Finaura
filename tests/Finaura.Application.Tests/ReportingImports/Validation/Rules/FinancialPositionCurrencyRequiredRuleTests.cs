using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionCurrencyRequiredRuleTests
{
    [Fact]
    public void Validate_WithValidCurrency_ShouldReturnNoIssues()
    {
        var position = CreatePosition("EUR");
        var rule = new FinancialPositionCurrencyRequiredRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Validate_WithEmptyCurrency_ShouldReturnError(string currency)
    {
        var position = CreatePosition(currency);
        var rule = new FinancialPositionCurrencyRequiredRule();

        var issues = rule.Validate([position]);

        var issue = Assert.Single(issues);

        Assert.Equal(FinancialPositionCurrencyRequiredRule.IssueCode, issue.Code);
        Assert.Equal(FinancialPositionCurrencyRequiredRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal(position.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(nameof(FinancialPosition.Currency), issue.Field);
    }

    private static FinancialPosition CreatePosition(string currency)
    {
        return FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = ReportingImportId.New(),
                SourceRowNumber = 2,
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = 100m,
                Currency = currency,
            });
    }
}
