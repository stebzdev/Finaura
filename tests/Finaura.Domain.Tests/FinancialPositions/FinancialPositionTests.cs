using Finaura.Domain.Common;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;

namespace Finaura.Domain.Tests.FinancialPositions;

public sealed class FinancialPositionTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateFinancialPosition()
    {
        var data = CreateValidData();

        var position = FinancialPosition.Create(data);

        Assert.NotEqual(Guid.Empty, position.Id.Value);
        Assert.Equal(data.ReportingImportId, position.ReportingImportId);
        Assert.Equal(data.Code, position.Code);
        Assert.Equal(data.Description, position.Description);
        Assert.Equal(data.Category, position.Category);
        Assert.Equal(data.Amount, position.Amount);
        Assert.Equal(data.Currency, position.Currency);
    }

    [Fact]
    public void Create_ShouldNormalizeValues()
    {
        var data = CreateValidData() with
        {
            Code = "  REV-001  ",
            Description = "  Product sales  ",
            Currency = " eur ",
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal("REV-001", position.Code);
        Assert.Equal("Product sales", position.Description);
        Assert.Equal("EUR", position.Currency);
    }

    [Fact]
    public void Create_WithEmptyReportingImportId_ShouldThrow()
    {
        var data = CreateValidData() with
        {
            ReportingImportId = new ReportingImportId(Guid.Empty),
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal("Reporting import id cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_WithInvalidCode_ShouldThrow(string code)
    {
        var data = CreateValidData() with
        {
            Code = code,
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal("Financial position code cannot be empty.", exception.Message);
    }

    [Fact]
    public void Create_WithCodeExceedingMaximumLength_ShouldThrow()
    {
        var data = CreateValidData() with
        {
            Code = new string('A', FinancialPosition.CodeMaxLength + 1),
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal($"Financial position code cannot exceed {FinancialPosition.CodeMaxLength} characters.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_WithInvalidDescription_ShouldThrow(string description)
    {
        var data = CreateValidData() with
        {
            Description = description,
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal(
            "Financial position description cannot be empty.",
            exception.Message);
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaximumLength_ShouldThrow()
    {
        var data = CreateValidData() with
        {
            Description = new string('A', FinancialPosition.DescriptionMaxLength + 1),
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal($"Financial position description cannot exceed {FinancialPosition.DescriptionMaxLength} characters.", exception.Message);
    }

    [Fact]
    public void Create_WithInvalidCategory_ShouldThrow()
    {
        var data = CreateValidData() with
        {
            Category = (FinancialPositionCategory)999,
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal("Financial position category is not valid.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_WithInvalidCurrency_ShouldThrow(string currency)
    {
        var data = CreateValidData() with
        {
            Currency = currency,
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal("Currency cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void Create_WithCurrencyHavingInvalidLength_ShouldThrow(string currency)
    {
        var data = CreateValidData() with
        {
            Currency = currency,
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal($"Currency must contain exactly {FinancialPosition.CurrencyLength} characters.", exception.Message);
    }

    private static FinancialPositionData CreateValidData()
    {
        return new FinancialPositionData
        {
            ReportingImportId = ReportingImportId.New(),
            Code = "REV-001",
            Description = "Product sales",
            Category = FinancialPositionCategory.Revenue,
            Amount = 125000.50m,
            Currency = "EUR",
        };
    }
}
