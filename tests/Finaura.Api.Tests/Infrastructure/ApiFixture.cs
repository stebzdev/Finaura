namespace Finaura.Api.Tests.Infrastructure;

public sealed class ApiFixture : IAsyncLifetime
{
    private PostgreSqlFixture _postgres = null!;

    public FinauraApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        _postgres = new PostgreSqlFixture();

        await _postgres.InitializeAsync();

        Factory = new FinauraApiFactory(_postgres);
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
