using Finaura.Application.ReportingImports.Validation.Rules;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Application.Tests.ReportingImports.Validation.Rules;

public sealed class FinancialPositionDuplicateCodeRuleTests
{
    [Fact]
    public void Validate_WithUniqueCodes_ShouldReturnNoIssues()
    {
        FinancialPosition[] positions =
        [
            CreatePosition("REV-001", 2),
            CreatePosition("EXP-001", 3),
        ];

        var rule = new FinancialPositionDuplicateCodeRule();

        var issues = rule.Validate(positions);

        Assert.Empty(issues);
    }

    [Fact]
    public void Validate_WithDuplicateCodes_ShouldReturnIssueForEachPosition()
    {
        FinancialPosition[] positions =
        [
            CreatePosition("REV-001", 2),
            CreatePosition("REV-001", 5),
        ];

        var rule = new FinancialPositionDuplicateCodeRule();

        var issues = rule.Validate(positions);

        Assert.Equal(2, issues.Count);

        Assert.All(issues, issue =>
        {
            Assert.Equal(FinancialPositionDuplicateCodeRule.IssueCode, issue.Code);
            Assert.Equal(FinancialPositionDuplicateCodeRule.IssueMessage, issue.Message);
            Assert.Equal(ValidationSeverity.Error, issue.Severity);
            Assert.Equal(nameof(FinancialPosition.Code), issue.Field);
        });

        Assert.Contains(issues, issue => issue.SourceRowNumber == 2);
        Assert.Contains(issues, issue => issue.SourceRowNumber == 5);
    }

    [Fact]
    public void Validate_WithCodesDifferingOnlyByCase_ShouldReturnIssues()
    {
        FinancialPosition[] positions =
        [
            CreatePosition("REV-001", 2),
            CreatePosition("rev-001", 3),
        ];

        var rule = new FinancialPositionDuplicateCodeRule();

        var issues = rule.Validate(positions);

        Assert.Equal(2, issues.Count);
    }

    [Fact]
    public void Validate_WithEmptyCodes_ShouldNotReturnDuplicateIssues()
    {
        FinancialPosition[] positions =
        [
            CreatePosition(string.Empty, 2),
            CreatePosition(string.Empty, 3),
        ];

        var rule = new FinancialPositionDuplicateCodeRule();

        var issues = rule.Validate(positions);

        Assert.Empty(issues);
    }

    private static FinancialPosition CreatePosition(string code, int sourceRowNumber)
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
