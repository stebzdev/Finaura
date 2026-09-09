using Finaura.Application.Common.Persistence;
using Finaura.Application.ReportingPeriods.Create;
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

    [Fact]
    public async Task HandleAsync_ShouldPersistReportingPeriod()   
    {
        var command = new CreateReportingPeriodCommand(
            new ReportingEntityId(Guid.NewGuid()),
            2026,
            9);

        var handler = new CreateReportingPeriodHandler(_dbContext);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);

        var reportingPeriod = await _dbContext.ReportingPeriods.SingleAsync(x => x.Id == new ReportingPeriodId(result.Value.Id));

        Assert.Equal(command.ReportingEntityId, reportingPeriod.ReportingEntityId);
        Assert.Equal(command.ReferenceYear, reportingPeriod.ReferenceYear);
        Assert.Equal(command.ReferenceMonth, reportingPeriod.ReferenceMonth);
        Assert.Equal(ReportingStatus.Draft, reportingPeriod.Status);
    }

    [Fact]
    public async Task HandleAsync_WhenPeriodAlreadyExists_ShouldFail()
    {
        var command = new CreateReportingPeriodCommand(
            new ReportingEntityId(Guid.NewGuid()),
            2026,
            9);

        var handler = new CreateReportingPeriodHandler(_dbContext);

        var firstResult = await handler.HandleAsync(command, CancellationToken.None);
        var secondResult = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsFailure);
        Assert.Equal(CreateReportingPeriodErrors.AlreadyExists, secondResult.Error);
    }
}
