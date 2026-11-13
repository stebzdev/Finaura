using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionCurrencySupportedRuleTests
{
    [Theory]
    [InlineData("EUR")]
    [InlineData("USD")]
    [InlineData("GBP")]
    public void Validate_WithSupportedCurrency_ShouldReturnNoIssues(string currency)
    {
        var position = CreatePosition(currency);
        var rule = new FinancialPositionCurrencySupportedRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithUnsupportedCurrency_ShouldReturnError()
    {
        var position = CreatePosition("XYZ");
        var rule = new FinancialPositionCurrencySupportedRule();

        var issues = rule.Validate([position]);

        var issue = Assert.Single(issues);

        Assert.Equal(FinancialPositionCurrencySupportedRule.IssueCode, issue.Code);
        Assert.Equal(FinancialPositionCurrencySupportedRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal(position.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(nameof(FinancialPosition.Currency), issue.Field);
    }

    [Fact]
    public void Validate_WithEmptyCurrency_ShouldReturnNoIssues()
    {
        var position = CreatePosition(string.Empty);
        var rule = new FinancialPositionCurrencySupportedRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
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
