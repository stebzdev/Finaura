using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionCodeRequiredRuleTests
{
    [Fact]
    public void Validate_WithValidCode_ShouldReturnNoIssues()
    {
        var position = CreatePosition("REV-001");
        var rule = new FinancialPositionCodeRequiredRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithEmptyCode_ShouldReturnError()
    {
        var position = CreatePosition(string.Empty);
        var rule = new FinancialPositionCodeRequiredRule();

        var issues = rule.Validate([position]);

        var issue = Assert.Single(issues);

        Assert.Equal(FinancialPositionCodeRequiredRule.IssueCode, issue.Code);
        Assert.Equal(FinancialPositionCodeRequiredRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal(position.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(nameof(FinancialPosition.Code), issue.Field);
    }

    [Fact]
    public void Validate_WithMultipleInvalidPositions_ShouldReturnAllIssues()
    {
        var firstPosition = CreatePosition(string.Empty, 2);
        var secondPosition = CreatePosition(string.Empty, 5);
        var rule = new FinancialPositionCodeRequiredRule();

        var issues = rule.Validate([firstPosition, secondPosition]);

        Assert.Equal(2, issues.Count);
        Assert.Contains(issues, issue => issue.SourceRowNumber == 2);
        Assert.Contains(issues, issue => issue.SourceRowNumber == 5);
    }

    private static FinancialPosition CreatePosition(string code, int sourceRowNumber = 2)
    {
        return FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = ReportingImportId.New(),
                SourceRowNumber = sourceRowNumber,
                Code = code,
                Description = "Product sales",
                Category = "Revenue",
                Amount = 100m,
                Currency = "EUR",
            });
    }
}
