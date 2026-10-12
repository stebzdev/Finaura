using Finaura.Application.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.Setup;
public abstract class ApplicationIntegrationTest : IAsyncLifetime
{
    private readonly PostgreSqlFixture _fixture;

    protected FinauraDbContext DbContext { get; }

    protected ApplicationIntegrationTest(PostgreSqlFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(fixture);

        _fixture = fixture;

        var options = new DbContextOptionsBuilder<FinauraDbContext>()
            .UseNpgsql(fixture.ConnectionString)
            .Options;

        DbContext = new FinauraDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        await DbContext.DisposeAsync();
    }
}
