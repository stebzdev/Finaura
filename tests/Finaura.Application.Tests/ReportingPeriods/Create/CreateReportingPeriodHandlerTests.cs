using Finaura.Application.Common.Persistence;
using Finaura.Application.ReportingPeriods.Create;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.ReportingPeriods.Create;

[Collection(IntegrationTestCollection.Name)]
public sealed class CreateReportingPeriodHandlerTests : IAsyncLifetime
{
    private readonly FinauraDbContext _dbContext;
    private readonly PostgreSqlFixture _fixture;

    public CreateReportingPeriodHandlerTests(PostgreSqlFixture fixture)
    {
        _fixture = fixture;

        var options = new DbContextOptionsBuilder<FinauraDbContext>()
            .UseNpgsql(fixture.ConnectionString)
            .Options;

        _dbContext = new FinauraDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
    }

    [Theory]
    [InlineData("Acme Bank", "ACME", 2026, 9)]
    [InlineData("Global Finance", "GLOBAL", 2025, 12)]
    public async Task HandleAsync_ShouldPersistReportingPeriod(string entityName,  string entityCode, int referenceYear, int referenceMonth)
    {
        var reportingEntity = ReportingEntity.Create(entityName, new ReportingEntityCode(entityCode));

        _dbContext.ReportingEntities.Add(reportingEntity);
        await _dbContext.SaveChangesAsync();

        var command = new CreateReportingPeriodCommand(reportingEntity.Id, referenceYear, referenceMonth);

        var handler = new CreateReportingPeriodHandler(_dbContext);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);

        var reportingPeriod = await _dbContext.ReportingPeriods.SingleAsync(x => x.Id == new ReportingPeriodId(result.Value.Id.Value));

        Assert.Equal(command.ReportingEntityId, reportingPeriod.ReportingEntityId);
        Assert.Equal(command.ReferenceYear, reportingPeriod.ReferenceYear);
        Assert.Equal(command.ReferenceMonth, reportingPeriod.ReferenceMonth);
        Assert.Equal(ReportingStatus.Draft, reportingPeriod.Status);
    }

    [Theory]
    [InlineData("Acme Bank", "ACME", 2026, 9)]
    [InlineData("Global Finance", "GLOBAL", 2025, 12)]
    public async Task HandleAsync_WhenPeriodAlreadyExists_ShouldReturnFailure(string entityName, string entityCode, int referenceYear, int referenceMonth)
    {
        var reportingEntity = ReportingEntity.Create(entityName, new ReportingEntityCode(entityCode));

        _dbContext.ReportingEntities.Add(reportingEntity);
        await _dbContext.SaveChangesAsync();

        var command = new CreateReportingPeriodCommand(reportingEntity.Id, referenceYear, referenceMonth);

        var handler = new CreateReportingPeriodHandler(_dbContext);

        var firstResult = await handler.HandleAsync(command, CancellationToken.None);
        var secondResult = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsFailure);
        Assert.Equal(CreateReportingPeriodErrors.AlreadyExists, secondResult.Error);
    }

    [Fact]
    public async Task HandleAsync_WhenReportingEntityDoesNotExist_ShouldReturnFailure()
    {
        var command = new CreateReportingPeriodCommand(ReportingEntityId.New(), 2026, 9);

        var handler = new CreateReportingPeriodHandler(_dbContext);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(CreateReportingPeriodErrors.ReportingEntityNotFound, result.Error);
    }
}
