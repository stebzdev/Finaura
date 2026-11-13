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
        Assert.Equal(data.SourceRowNumber, position.SourceRowNumber);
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
            Category = "  Revenue  ",
            Currency = " eur ",
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal("REV-001", position.Code);
        Assert.Equal("Product sales", position.Description);
        Assert.Equal("Revenue", position.Category);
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
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidSourceRowNumber_ShouldThrow(int sourceRowNumber)
    {
        var data = CreateValidData() with
        {
            SourceRowNumber = sourceRowNumber,
        };

        FinancialPosition act() => FinancialPosition.Create(data);

        var exception = Assert.Throws<DomainException>((Func<FinancialPosition>)act);

        Assert.Equal("Source row number must be greater than zero.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_WithEmptyCode_ShouldCreateFinancialPosition(string code)
    {
        var data = CreateValidData() with
        {
            Code = code,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(string.Empty, position.Code);
    }

    [Fact]
    public void Create_WithLongCode_ShouldCreateFinancialPosition()
    {
        var code = new string('A', 100);

        var data = CreateValidData() with
        {
            Code = code,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(code, position.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_WithEmptyDescription_ShouldCreateFinancialPosition(string description)
    {
        var data = CreateValidData() with
        {
            Description = description,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(string.Empty, position.Description);
    }

    [Fact]
    public void Create_WithLongDescription_ShouldCreateFinancialPosition()
    {
        var description = new string('A', 500);

        var data = CreateValidData() with
        {
            Description = description,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(description, position.Description);
    }

    [Fact]
    public void Create_WithUnknownCategory_ShouldCreateFinancialPosition()
    {
        var data = CreateValidData() with
        {
            Category = "UnknownCategory",
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal("UnknownCategory", position.Category);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_WithEmptyCurrency_ShouldCreateFinancialPosition(string currency)
    {
        var data = CreateValidData() with
        {
            Currency = currency,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(string.Empty, position.Currency);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    [InlineData("XYZ")]
    public void Create_WithBusinessInvalidCurrency_ShouldCreateFinancialPosition(string currency)
    {
        var data = CreateValidData() with
        {
            Currency = currency,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(currency, position.Currency);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldCreateFinancialPosition()
    {
        var data = CreateValidData() with
        {
            Amount = -100m,
        };

        var position = FinancialPosition.Create(data);

        Assert.Equal(-100m, position.Amount);
    }

    private static FinancialPositionData CreateValidData()
    {
        return new FinancialPositionData
        {
            ReportingImportId = ReportingImportId.New(),
            SourceRowNumber = 2,
            Code = "REV-001",
            Description = "Product sales",
            Category = "Revenue",
            Amount = 125000.50m,
            Currency = "EUR",
        };
    }
}
