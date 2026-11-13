using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Parsing;
using Finaura.Application.ReportingImports.Register;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finaura.Application.Tests.ReportingImports.Register;

[Collection(IntegrationTestCollection.Name)]
public sealed class RegisterReportingImportHandlerTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task HandleAsync_ShouldRegisterFirstImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var storage = new FakeReportingImportStorage();
        await using var content = new MemoryStream("fake excel content"u8.ToArray());

        var command = new RegisterReportingImportCommand(
            reportingPeriod.Id,
            "positions.xlsx",
            content);

        var handler = CreateHandler(storage);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Version);

        DbContext.ChangeTracker.Clear();

        var persistedReportingPeriod = await DbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleAsync(x => x.Id == reportingPeriod.Id);

        var reportingImport = Assert.Single(persistedReportingPeriod.Imports);

        Assert.Equal(result.Value.Id, reportingImport.Id);
        Assert.Equal(reportingPeriod.Id, reportingImport.ReportingPeriodId);
        Assert.Equal(1, reportingImport.Version);
        Assert.Equal("positions.xlsx", reportingImport.OriginalFileName);
        Assert.Equal("fake excel content"u8.ToArray(), storage.Content);
        Assert.Equal(ReportingStatus.Imported, persistedReportingPeriod.Status);

        Assert.Equal(1, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldIncrementImportVersion()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var storage = new FakeReportingImportStorage();
        var handler = CreateHandler(storage);

        await using var firstContent = new MemoryStream("first import"u8.ToArray());

        var firstResult = await handler.HandleAsync(
            new RegisterReportingImportCommand(
                reportingPeriod.Id,
                "positions-v1.xlsx",
                firstContent),
            CancellationToken.None);

        DbContext.ChangeTracker.Clear();

        await using var secondContent = new MemoryStream("second import"u8.ToArray());

        var secondResult = await handler.HandleAsync(
            new RegisterReportingImportCommand(
                reportingPeriod.Id,
                "positions-v2.xlsx",
                secondContent),
            CancellationToken.None);

        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsSuccess);

        Assert.Equal(1, firstResult.Value.Version);
        Assert.Equal(2, secondResult.Value.Version);

        DbContext.ChangeTracker.Clear();

        var imports = await DbContext.ReportingImports
            .Where(x => x.ReportingPeriodId == reportingPeriod.Id)
            .OrderBy(x => x.Version)
            .ToListAsync();

        Assert.Equal(2, imports.Count);

        Assert.Equal(firstResult.Value.Id, imports[0].Id);
        Assert.Equal(1, imports[0].Version);
        Assert.Equal("positions-v1.xlsx", imports[0].OriginalFileName);

        Assert.Equal(secondResult.Value.Id, imports[1].Id);
        Assert.Equal(2, imports[1].Version);
        Assert.Equal("positions-v2.xlsx", imports[1].OriginalFileName);

        Assert.Equal(2, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenReportingPeriodDoesNotExist_ShouldReturnFailure()
    {
        var storage = new FakeReportingImportStorage();

        await using var content = new MemoryStream();

        var command = new RegisterReportingImportCommand(
            ReportingPeriodId.New(),
            "positions.xlsx",
            content);

        var handler = CreateHandler(storage);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(RegisterReportingImportErrors.ReportingPeriodNotFound, result.Error);

        Assert.Equal(0, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);
    }

    private RegisterReportingImportHandler CreateHandler(FakeReportingImportStorage storage, IReportingImportParser? parser = null)
    {
        return new RegisterReportingImportHandler(
            DbContext,
            storage,
            TimeProvider.System,
            parser ?? new FakeReportingImportParser(),
            NullLogger<RegisterReportingImportHandler>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenFileSaveFails_ShouldNotPersistImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var storage = new FakeReportingImportStorage(throwOnSave: true);
        var handler = CreateHandler(storage);

        await using var content = new MemoryStream("fake content"u8.ToArray());

        var command = new RegisterReportingImportCommand(
            reportingPeriod.Id,
            "positions.xlsx",
            content);

        await Assert.ThrowsAsync<IOException>(
            () => handler.HandleAsync(command, CancellationToken.None));

        Assert.Equal(1, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);

        DbContext.ChangeTracker.Clear();

        var persistedReportingPeriod = await DbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Draft, persistedReportingPeriod.Status);
        Assert.Empty(persistedReportingPeriod.Imports);
    }

    [Fact]
    public async Task HandleAsync_WhenDatabaseSaveFails_ShouldDeleteSavedFile()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        using var cancellationTokenSource = new CancellationTokenSource();

        var storage = new FakeReportingImportStorage(cancelAfterSave: cancellationTokenSource);

        var handler = CreateHandler(storage);

        await using var content = new MemoryStream("fake content"u8.ToArray());

        var command = new RegisterReportingImportCommand(
            reportingPeriod.Id,
            "positions.xlsx",
            content);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => handler.HandleAsync(
                command,
                cancellationTokenSource.Token));

        Assert.Equal(1, storage.SaveCallCount);
        Assert.Equal(1, storage.DeleteCallCount);
        Assert.Null(storage.Content);

        DbContext.ChangeTracker.Clear();

        var persistedReportingPeriod = await DbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleAsync(x => x.Id == reportingPeriod.Id, CancellationToken.None);

        Assert.Equal(ReportingStatus.Draft, persistedReportingPeriod.Status);
        Assert.Empty(persistedReportingPeriod.Imports);
    }

    [Fact]
    public async Task Handle_WhenParsingFails_ShouldReturnFailure()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        await using var content = new MemoryStream("invalid content"u8.ToArray());

        var command = new RegisterReportingImportCommand(reportingPeriod.Id, "positions.xlsx", content);

        var storage = new FakeReportingImportStorage();

        var parser = new FakeReportingImportParser(ReportingImportParsingErrors.InvalidFile);

        var handler = CreateHandler(storage, parser);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReportingImportParsingErrors.InvalidFile, result.Error);

        Assert.Equal(0, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);
    }

    [Fact]
    public async Task Handle_WhenParsingSucceeds_ShouldRegisterImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        await using var content = new MemoryStream("file content"u8.ToArray());

        var command = new RegisterReportingImportCommand(reportingPeriod.Id, "positions.xlsx", content);

        var storage = new FakeReportingImportStorage();

        var parsedImport = new ParsedReportingImport(
            [
                new ParsedFinancialPosition
            {
                SourceRowNumber = 2,
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = 100m,
                Currency = "EUR",
            },
        ],
            []);

        var parser = new FakeReportingImportParser(parsedImport);

        var handler = CreateHandler(storage, parser);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);
    }

    [Fact]
    public async Task Handle_WhenParsedImportContainsErrors_ShouldReturnFailure()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        await using var content = new MemoryStream("file content"u8.ToArray());

        var command = new RegisterReportingImportCommand(reportingPeriod.Id, "positions.xlsx", content);

        var storage = new FakeReportingImportStorage();

        var parsedImport = new ParsedReportingImport(
            [],
            [
                new ReportingImportParseError(
                2,
                "Amount",
                "Value 'ABC' is not a valid amount."),
            ]);

        var parser = new FakeReportingImportParser(parsedImport);

        var handler = CreateHandler(storage, parser);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReportingImportParsingErrors.InvalidRows, result.Error);

        Assert.Equal(0, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);
    }

    [Fact]
    public async Task Handle_WhenParsingSucceeds_ShouldPersistFinancialPositions()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();
        await using var content = new MemoryStream("file content"u8.ToArray());

        var command = new RegisterReportingImportCommand(reportingPeriod.Id, "positions.xlsx", content);
        var parsedImport = CreateParsedImport();
        var storage = new FakeReportingImportStorage();
        var parser = new FakeReportingImportParser(Result<ParsedReportingImport>.Success(parsedImport));
        var handler = CreateHandler(storage, parser);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, storage.SaveCallCount);
        Assert.Equal(0, storage.DeleteCallCount);

        DbContext.ChangeTracker.Clear();

        var positions = await DbContext.FinancialPositions
            .Where(x => x.ReportingImportId == result.Value.Id)
            .OrderBy(x => x.SourceRowNumber)
            .ToListAsync();

        Assert.Equal(2, positions.Count);

        AssertEqualFinancialPosition(positions[0], parsedImport.Positions.ElementAt(0));
        AssertEqualFinancialPosition(positions[1], parsedImport.Positions.ElementAt(1));
    }

    [Fact]
    public async Task Handle_WithBusinessInvalidValues_ShouldPersistFinancialPosition()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();
        await using var content = new MemoryStream("file content"u8.ToArray());

        var command = new RegisterReportingImportCommand(reportingPeriod.Id, "positions.xlsx", content);

        var parsedImport = new ParsedReportingImport(
            [
                new ParsedFinancialPosition
            {
                SourceRowNumber = 2,
                Code = string.Empty,
                Description = string.Empty,
                Category = "UnknownCategory",
                Amount = -100m,
                Currency = "XYZ",
            },
        ],
            []);

        var storage = new FakeReportingImportStorage();
        var parser = new FakeReportingImportParser(Result<ParsedReportingImport>.Success(parsedImport));
        var handler = CreateHandler(storage, parser);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);

        DbContext.ChangeTracker.Clear();

        var position = await DbContext.FinancialPositions.SingleAsync(x => x.ReportingImportId == result.Value.Id);

        Assert.Equal(string.Empty, position.Code);
        Assert.Equal(string.Empty, position.Description);
        Assert.Equal("UnknownCategory", position.Category);
        Assert.Equal(-100m, position.Amount);
        Assert.Equal("XYZ", position.Currency);
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 10));

        DbContext.ReportingEntities.Add(reportingEntity);
        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        return reportingPeriod;
    }

    private static ParsedReportingImport CreateParsedImport()
    {
        return new ParsedReportingImport(
            [
                new ParsedFinancialPosition
            {
                SourceRowNumber = 2,
                Code = "REV-001",
                Description = "Product sales",
                Category = "Revenue",
                Amount = 125000.50m,
                Currency = "EUR",
            },
            new ParsedFinancialPosition
            {
                SourceRowNumber = 3,
                Code = "EXP-001",
                Description = "Operating costs",
                Category = "Expense",
                Amount = 50000m,
                Currency = "EUR",
            },
        ],
            []);
    }

    private static void AssertEqualFinancialPosition(FinancialPosition position, ParsedFinancialPosition expected)
    {
        Assert.Equal(expected.SourceRowNumber, position.SourceRowNumber);
        Assert.Equal(expected.Code, position.Code);
        Assert.Equal(expected.Description, position.Description);
        Assert.Equal(expected.Category, position.Category);
        Assert.Equal(expected.Amount, position.Amount);
        Assert.Equal(expected.Currency, position.Currency);
    }
}
