using Finaura.Application.Common.Persistence;
using Finaura.Application.ReportingEntities.Create;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.ReportingEntities.Create;

[Collection(IntegrationTestCollection.Name)]
public sealed class CreateReportingEntityHandlerTests : IAsyncLifetime
{
    private readonly PostgreSqlFixture _fixture;
    private readonly FinauraDbContext _dbContext;

    public CreateReportingEntityHandlerTests(PostgreSqlFixture fixture)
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
    [InlineData("Acme Bank", "ACME")]
    [InlineData("Global Finance", "GLOBAL")]
    public async Task HandleAsync_ShouldPersistReportingEntity(string name, string codeValue)
    {
        var command = new CreateReportingEntityCommand(name, new ReportingEntityCode(codeValue));

        var handler = new CreateReportingEntityHandler(_dbContext);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);

        var reportingEntity = await _dbContext.ReportingEntities.SingleAsync(x => x.Id == result.Value.Id);

        Assert.Equal(name, reportingEntity.Name);
        Assert.Equal(command.Code, reportingEntity.Code);
    }

    [Theory]
    [InlineData("Acme Bank", "ACME")]
    [InlineData("Global Finance", "GLOBAL")]
    public async Task HandleAsync_WhenCodeAlreadyExists_ShouldReturnFailure(string name, string codeValue)
    {
        var command = new CreateReportingEntityCommand(name, new ReportingEntityCode(codeValue));

        var handler = new CreateReportingEntityHandler(_dbContext);

        var firstResult = await handler.HandleAsync(command, CancellationToken.None);
        var secondResult = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsFailure);
        Assert.Equal(CreateReportingEntityErrors.AlreadyExists, secondResult.Error);
    }
}
