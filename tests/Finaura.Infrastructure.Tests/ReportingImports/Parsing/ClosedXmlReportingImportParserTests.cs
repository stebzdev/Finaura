using System.Globalization;
using ClosedXML.Excel;
using Finaura.Application.ReportingImports.Parsing;
using Finaura.Application.Common.Results;
using Finaura.Infrastructure.ReportingImports.Parsing;
using Finaura.Infrastructure.Tests.Common;

namespace Finaura.Infrastructure.Tests.ReportingImports.Parsing;

public sealed class ClosedXmlReportingImportParserTests
{
    [Fact]
    public void Parse_WithValidWorkbook_ShouldReturnPositions()
    {
        var testPositions = new[]
        {
            new TestPosition
            {
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = 125000.50m,
                Currency = "EUR",
            },
            new TestPosition
            {
                Code = "EXP-001",
                Description = "Personnel costs",
                Category = "Expense",
                Amount = -42000m,
                Currency = "EUR",
            },
        };

        using var content = CreateWorkbook(testPositions);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HasErrors);
        Assert.Empty(result.Value.Errors);

        var positions = result.Value.Positions.ToArray();

        Assert.Equal(testPositions.Length, positions.Length);

        Assert.Equal(2, positions[0].SourceRowNumber);
        Assert.Equal(testPositions[0].Code, positions[0].Code);
        Assert.Equal(testPositions[0].Description, positions[0].Description);
        Assert.Equal(testPositions[0].Category, positions[0].Category);
        Assert.Equal((decimal)testPositions[0].Amount, positions[0].Amount);
        Assert.Equal(testPositions[0].Currency, positions[0].Currency);

        Assert.Equal(3, positions[1].SourceRowNumber);
        Assert.Equal(testPositions[1].Code, positions[1].Code);
        Assert.Equal(testPositions[1].Description, positions[1].Description);
        Assert.Equal(testPositions[1].Category, positions[1].Category);
        Assert.Equal((decimal)testPositions[1].Amount, positions[1].Amount);
        Assert.Equal(testPositions[1].Currency, positions[1].Currency);
    }

    [Fact]
    public void Parse_WithInvalidAmounts_ShouldReturnAllRowErrors()
    {
        var testPositions = new[]
        {
            new TestPosition
            {
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = "ABC",
                Currency = "EUR",
            },
            new TestPosition
            {
                Code = "EXP-001",
                Description = "Personnel costs",
                Category = "Expense",
                Amount = "XYZ",
                Currency = "EUR",
            },
        };

        using var content = CreateWorkbook(testPositions);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.HasErrors);
        Assert.Empty(result.Value.Positions);

        var errors = result.Value.Errors.ToArray();

        Assert.Equal(2, errors.Length);

        Assert.Equal(2, errors[0].SourceRowNumber);
        Assert.Equal(FinancialPositionImportSchema.Amount, errors[0].Column);
        Assert.Equal($"Value '{testPositions[0].Amount}' is not a valid amount.", errors[0].Message);

        Assert.Equal(3, errors[1].SourceRowNumber);
        Assert.Equal(FinancialPositionImportSchema.Amount, errors[1].Column);
        Assert.Equal("Amount", errors[1].Column);
        Assert.Equal($"Value '{testPositions[1].Amount}' is not a valid amount.", errors[1].Message);
    }

    [Fact]
    public void Parse_WithValidAndInvalidRows_ShouldReturnPositionsAndErrors()
    {
        var testPositions = new[]
        {
            new TestPosition
            {
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = 125000.50m,
                Currency = "EUR",
            },
            new TestPosition
            {
                Code = "EXP-001",
                Description = "Personnel costs",
                Category = "Expense",
                Amount = "ABC",
                Currency = "EUR",
            },
            new TestPosition
            {
                Code = "AST-001",
                Description = "Cash and cash equivalents",
                Category = "Asset",
                Amount = 78500m,
                Currency = "EUR",
            },
        };

        using var content = CreateWorkbook(testPositions);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.HasErrors);

        var positions = result.Value.Positions.ToArray();
        var errors = result.Value.Errors.ToArray();

        Assert.Equal(2, positions.Length);
        var item = Assert.Single(errors);

        Assert.Equal(testPositions[0].Code, positions[0].Code);
        Assert.Equal((decimal)testPositions[0].Amount, positions[0].Amount);

        Assert.Equal(testPositions[2].Code, positions[1].Code);
        Assert.Equal((decimal)testPositions[2].Amount, positions[1].Amount);

        Assert.Equal(3, item.SourceRowNumber);
        Assert.Equal("Amount", item.Column);
        Assert.Equal($"Value '{testPositions[1].Amount}' is not a valid amount.", item.Message);
    }

    [Fact]
    public void Parse_WithoutPositionsWorksheet_ShouldReturnFailure()
    {
        using var content = CreateWorkbook("OtherSheet");

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReportingImportParsingErrors.WorksheetNotFound, result.Error);
    }

    [Fact]
    public void Parse_WithMissingRequiredColumn_ShouldReturnFailure()
    {
        string[] headers_withMissingRequiredColumn = ["PositionCode", "Description", "Category", "Currency",];

        using var content = CreateWorkbook(headers_withMissingRequiredColumn);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReportingImportParsingErrors.RequiredColumnMissing("Amount"), result.Error);
    }

    [Fact]
    public void Parse_WithDuplicateColumn_ShouldReturnFailure()
    {
        string[] headers_withDuplicateColumn = ["PositionCode", "Description", "Category", "Amount", "Amount", "Currency,",];

        using var content = CreateWorkbook(headers_withDuplicateColumn);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReportingImportParsingErrors.DuplicateColumn("Amount"), result.Error);
    }

    [Fact]
    public void Parse_WithHeadersOnly_ShouldReturnEmptyResult()
    {
        using var content = CreateWorkbook();

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HasErrors);
        Assert.Empty(result.Value.Positions);
        Assert.Empty(result.Value.Errors);
    }

    [Fact]
    public void Parse_WithInvalidWorkbook_ShouldReturnFailure()
    {
        using var content = new MemoryStream("not an xlsx file"u8.ToArray());

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReportingImportParsingErrors.InvalidFile, result.Error);
    }

    [Fact]
    public void Parse_WhenCancellationIsRequested_ShouldThrowOperationCanceledException()
    {
        using var content = CreateWorkbook();

        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        var parser = new ClosedXmlReportingImportParser();

        Result<ParsedReportingImport> act() => parser.Parse(content, cancellationTokenSource.Token);

        Assert.Throws<OperationCanceledException>((Func<Result<ParsedReportingImport>>)act);
    }

    [Fact]
    public void Parse_WithDifferentColumnOrder_ShouldReturnPosition()
    {
        var testPosition = new TestPosition
        {
            Code = "REV-001",
            Description = "Product sales",
            Category = "Revenue",
            Amount = 125000.50m,
            Currency = "EUR",
        };

        string[] headers_withDifferentColumnOrder = ["Amount", "Currency", "PositionCode", "Category", "Description",];

        using var content = CreateWorkbook(headers_withDifferentColumnOrder, testPosition);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HasErrors);

        var position = Assert.Single(result.Value.Positions);

        Assert.Equal(testPosition.Code, position.Code);
        Assert.Equal(testPosition.Description, position.Description);
        Assert.Equal(testPosition.Category, position.Category);
        Assert.Equal((decimal)testPosition.Amount, position.Amount);
        Assert.Equal(testPosition.Currency, position.Currency);
    }

    [Fact]
    public void Parse_WithDifferentHeaderCasing_ShouldReturnPosition()
    {
        var testPosition = new TestPosition
        {
            Code = "REV-001",
            Description = "Product sales",
            Category = "Revenue",
            Amount = 125000.50m,
            Currency = "EUR",
        };

        string[] headers_withDifferentHeaderCasing = ["positioncode", "DESCRIPTION", "category", "AMOUNT", "currency",];

        using var content = CreateWorkbook(headers_withDifferentHeaderCasing, testPosition);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HasErrors);

        var position = Assert.Single(result.Value.Positions);

        Assert.Equal(testPosition.Code, position.Code);
        Assert.Equal(testPosition.Description, position.Description);
        Assert.Equal(testPosition.Category, position.Category);
        Assert.Equal((decimal)testPosition.Amount, position.Amount);
        Assert.Equal(testPosition.Currency, position.Currency);
    }

    [Fact]
    public void Parse_WithWhitespaceInHeaders_ShouldReturnPosition()
    {
        var testPosition = new TestPosition
        {
            Code = "REV-001",
            Description = "Product sales",
            Category = "Revenue",
            Amount = 125000.50m,
            Currency = "EUR",
        };

        string[] headers_withWhitespaceInHeaders = [" PositionCode ", " Description ", " Category ", " Amount ", " Currency ",];

        using var content = CreateWorkbook(headers_withWhitespaceInHeaders, testPosition);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HasErrors);

        var position = Assert.Single(result.Value.Positions);

        Assert.Equal(testPosition.Code, position.Code);
        Assert.Equal(testPosition.Description, position.Description);
        Assert.Equal(testPosition.Category, position.Category);
        Assert.Equal((decimal)testPosition.Amount, position.Amount);
        Assert.Equal(testPosition.Currency, position.Currency);
    }

    [Fact]
    public void Parse_WithWhitespaceInTextValues_ShouldTrimValues()
    {
        var testPosition = new TestPosition
        {
            Code = "  REV-001  ",
            Description = "  Product sales  ",
            Category = "  Revenue  ",
            Amount = 125000.50m,
            Currency = "  EUR  ",
        };

        using var content = CreateWorkbook(testPosition);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);

        var position = Assert.Single(result.Value.Positions);

        Assert.Equal(testPosition.Code.Trim(), position.Code);
        Assert.Equal(testPosition.Description.Trim(), position.Description);
        Assert.Equal(testPosition.Category.Trim(), position.Category);
        Assert.Equal((decimal)testPosition.Amount, position.Amount);
        Assert.Equal(testPosition.Currency.Trim(), position.Currency);
    }

    [Fact]
    public void Parse_WithBusinessInvalidValues_ShouldStillParsePosition()
    {
        var testPosition = new TestPosition
        {
            Code = "",
            Description = "",
            Category = "UnknownCategory",
            Amount = -100m,
            Currency = "XYZ",
        };

        using var content = CreateWorkbook(testPosition);

        var parser = new ClosedXmlReportingImportParser();

        var result = parser.Parse(content, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HasErrors);

        var position = Assert.Single(result.Value.Positions);

        Assert.Equal(testPosition.Code, position.Code);
        Assert.Equal(testPosition.Description, position.Description);
        Assert.Equal(testPosition.Category, position.Category);
        Assert.Equal((decimal)testPosition.Amount, position.Amount);
        Assert.Equal(testPosition.Currency, position.Currency);
    }

    [Fact]
    public void Position_WhenResultIsFailure_ShouldThrow()
    {
        var error = new ReportingImportParseError(
            2,
            "Amount",
            "Amount is not valid.");

        var result = FinancialPositionRowParseResult.Failure(error);

        var exception = Assert.Throws<InvalidOperationException>(() => result.Position);

        Assert.Equal("A failed parse result does not contain a position.", exception.Message);
    }

    [Fact]
    public void Error_WhenResultIsSuccess_ShouldThrow()
    {
        var position = new ParsedFinancialPosition
        {
            SourceRowNumber = 2,
            Code = "REV-001",
            Description = "Product sales",
            Category = "Revenue",
            Amount = 100m,
            Currency = "EUR",
        };

        var result = FinancialPositionRowParseResult.Success(position);

        var exception = Assert.Throws<InvalidOperationException>(() => result.Error);

        Assert.Equal("A successful parse result does not contain an error.", exception.Message);
    }

    private static readonly string[] headers = ["PositionCode", "Description", "Category", "Amount", "Currency",];

    private static MemoryStream CreateWorkbook(string worksheetName, string[] headers, params TestPosition[] positions)
    {
        using var workbook = new XLWorkbook();

        var worksheet = workbook.AddWorksheet(worksheetName);

        for (var columnIndex = 0; columnIndex < headers.Length; columnIndex++)
        {
            worksheet.Cell(1, columnIndex + 1).Value = headers[columnIndex];
        }

        for (var rowIndex = 0; rowIndex < positions.Length; rowIndex++)
        {
            var rowNumber = rowIndex + 2;
            var position = positions[rowIndex];

            for (var columnIndex = 0; columnIndex < headers.Length; columnIndex++)
            {
                var columnNumber = columnIndex + 1;

                worksheet.Cell(rowNumber, columnNumber).Value = GetCellValue(position, headers[columnIndex]);
            }
        }

        var stream = new MemoryStream();

        workbook.SaveAs(stream);
        stream.Position = 0;

        return stream;
    }

    private static MemoryStream CreateWorkbook(params TestPosition[] positions)
    {
        return CreateWorkbook(
            "Positions",
            headers,
            positions);
    }

    private static MemoryStream CreateWorkbook(string worksheetName)
    {
        return CreateWorkbook(
            worksheetName,
            headers
        );
    }

    private static MemoryStream CreateWorkbook(string[] headers)
    {
        return CreateWorkbook(
            "Positions",
            headers
        );
    }

    private static MemoryStream CreateWorkbook(string[] headers, params TestPosition[] positions)
    {
        return CreateWorkbook(
            "Positions",
            headers,
            positions
        );
    }

    private static XLCellValue GetCellValue(TestPosition position, string column)
    {
        if (IsColumn(column, FinancialPositionImportSchema.PositionCode))
        {
            return position.Code;
        }

        if (IsColumn(column, FinancialPositionImportSchema.Description))
        {
            return position.Description;
        }

        if (IsColumn(column, FinancialPositionImportSchema.Category))
        {
            return position.Category;
        }

        if (IsColumn(column, FinancialPositionImportSchema.Amount))
        {
            return XLCellValue.FromObject(position.Amount, CultureInfo.InvariantCulture);
        }

        if (IsColumn(column, FinancialPositionImportSchema.Currency))
        {
            return position.Currency;
        }

        return string.Empty;
    }

    private static bool IsColumn(string actualColumn, string expectedColumn)
    {
        return string.Equals(actualColumn.Trim(), expectedColumn, StringComparison.OrdinalIgnoreCase);
    }
}
