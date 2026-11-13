using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class ReportingImportEmptyRuleTests
{
    [Fact]
    public void Validate_WithPositions_ShouldReturnNoIssues()
    {
        var position = CreatePosition();
        var rule = new ReportingImportEmptyRule();

        var issues = rule.Validate([position]);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithoutPositions_ShouldReturnError()
    {
        var rule = new ReportingImportEmptyRule();

        var issues = rule.Validate([]);

        var issue = Assert.Single(issues);

        Assert.Equal(ReportingImportEmptyRule.IssueCode, issue.Code);
        Assert.Equal(ReportingImportEmptyRule.IssueMessage, issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Null(issue.SourceRowNumber);
        Assert.Null(issue.Field);
    }

    private static FinancialPosition CreatePosition()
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
                Currency = "EUR",
            });
    }
}
