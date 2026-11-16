using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.Validation;

namespace Finaura.Domain.Tests.ReportingImports;

public sealed class ReportingImportValidationIssueTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateIssue()
    {
        var data = new ReportingImportValidationIssueData
        {
            ReportingImportId = ReportingImportId.New(),
            Code = "FinancialPosition.CurrencyNotSupported",
            Message = "Financial position currency is not supported.",
            Severity = ValidationSeverity.Error,
            SourceRowNumber = 4,
            Field = nameof(FinancialPosition.Currency),
        };

        var issue = ReportingImportValidationIssue.Create(data);

        Assert.NotEqual(default, issue.Id);
        Assert.Equal(data.ReportingImportId, issue.ReportingImportId);
        Assert.Equal(data.Code, issue.Code);
        Assert.Equal(data.Message, issue.Message);
        Assert.Equal(data.Severity, issue.Severity);
        Assert.Equal(data.SourceRowNumber, issue.SourceRowNumber);
        Assert.Equal(data.Field, issue.Field);
    }

    [Fact]
    public void Create_WithoutSourceRowAndField_ShouldCreateImportLevelIssue()
    {
        var data = CreateData();

        data = data with
        {
            SourceRowNumber = null,
            Field = null,
        };

        var issue = ReportingImportValidationIssue.Create(data);

        Assert.Null(issue.SourceRowNumber);
        Assert.Null(issue.Field);
    }

    [Fact]
    public void Create_ShouldNormalizeTextValues()
    {
        var data = CreateData() with
        {
            Code = "  ReportingImport.Empty  ",
            Message = "  The reporting import does not contain financial positions.  ",
            Field = "  Currency  ",
        };

        var issue = ReportingImportValidationIssue.Create(data);

        Assert.Equal("ReportingImport.Empty", issue.Code);
        Assert.Equal("The reporting import does not contain financial positions.", issue.Message);
        Assert.Equal("Currency", issue.Field);
    }

    [Fact]
    public void Create_WithWhitespaceField_ShouldNormalizeFieldToNull()
    {
        var data = CreateData() with
        {
            Field = "   ",
        };

        var issue = ReportingImportValidationIssue.Create(data);

        Assert.Null(issue.Field);
    }

    [Fact]
    public void Create_WithEmptyReportingImportId_ShouldThrow()
    {
        var data = CreateData() with
        {
            ReportingImportId = default,
        };

        Assert.Throws<ArgumentException>(() => ReportingImportValidationIssue.Create(data));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCode_ShouldThrow(string code)
    {
        var data = CreateData() with
        {
            Code = code,
        };

        Assert.Throws<ArgumentException>(() => ReportingImportValidationIssue.Create(data));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidMessage_ShouldThrow(string message)
    {
        var data = CreateData() with
        {
            Message = message,
        };

        Assert.Throws<ArgumentException>(() => ReportingImportValidationIssue.Create(data));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidSourceRowNumber_ShouldThrow(int sourceRowNumber)
    {
        var data = CreateData() with
        {
            SourceRowNumber = sourceRowNumber,
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => ReportingImportValidationIssue.Create(data));
    }

    private static ReportingImportValidationIssueData CreateData()
    {
        return new ReportingImportValidationIssueData
        {
            ReportingImportId = ReportingImportId.New(),
            Code = "FinancialPosition.CodeRequired",
            Message = "Financial position code is required.",
            Severity = ValidationSeverity.Error,
            SourceRowNumber = 2,
            Field = nameof(FinancialPosition.Code),
        };
    }
}
