using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionCategoryRequiredRuleTests
{
    [Fact]
    public void Validate_WithValidCategory_ShouldReturnNoIssues()
    {
        var position = CreatePosition("Revenue");
        var rule = new FinancialPositionCategoryRequiredRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Validate_WithEmptyCategory_ShouldReturnError(string category)
    {
        var position = CreatePosition(category);
        var rule = new FinancialPositionCategoryRequiredRule();

        var issues = rule.Validate([position]);

        var issue = Assert.Single(issues);

        Assert.Equal(FinancialPositionCategoryRequiredRule.IssueCode, issue.Code);
        Assert.Equal(FinancialPositionCategoryRequiredRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal(position.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(nameof(FinancialPosition.Category), issue.Field);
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
