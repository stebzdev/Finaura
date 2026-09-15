using Finaura.Application.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.Setup;
public abstract class ApplicationIntegrationTest : IAsyncLifetime
{
    private readonly PostgreSqlFixture _fixture;

    protected readonly FinauraDbContext _dbContext;

    protected ApplicationIntegrationTest(PostgreSqlFixture fixture)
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
}
