using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionCategorySupportedRuleTests
{
    [Fact]
    public void Validate_WithSupportedCategory_ShouldReturnNoIssues()
    {
        var position = CreatePosition("Revenue");
        var rule = new FinancialPositionCategorySupportedRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithSupportedCategoryUsingDifferentCase_ShouldReturnNoIssues()
    {
        var position = CreatePosition("revenue");
        var rule = new FinancialPositionCategorySupportedRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithUnsupportedCategory_ShouldReturnError()
    {
        var position = CreatePosition("UnknownCategory");
        var rule = new FinancialPositionCategorySupportedRule();

        var issues = rule.Validate([position]);

        var issue = Assert.Single(issues);

        Assert.Equal(FinancialPositionCategorySupportedRule.IssueCode, issue.Code);
        Assert.Equal(FinancialPositionCategorySupportedRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal(position.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(nameof(FinancialPosition.Category), issue.Field);
    }

    [Fact]
    public void Validate_WithEmptyCategory_ShouldReturnNoIssues()
    {
        var position = CreatePosition(string.Empty);
        var rule = new FinancialPositionCategorySupportedRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    private static FinancialPosition CreatePosition(string category)
    {
        return FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = ReportingImportId.New(),
                SourceRowNumber = 2,
                Code = "REV-001",
                Description = "Product sales",
                Category = category,
                Amount = 100m,
                Currency = "EUR",
            });
    }
}
