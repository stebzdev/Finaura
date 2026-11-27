using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Finaura.Api.Tests.Setup.Mailpit;
using Finaura.Application.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Api.Tests.Setup;

public sealed class ApiFixture : IAsyncLifetime
{
    private PostgreSqlFixture _postgres = null!;

    private const ushort SmtpPort = 1025;
    private const ushort MailpitHttpPort = 8025;

    private readonly IContainer _mailpitContainer =
        new ContainerBuilder("axllent/mailpit:v1.31.5")
            .WithPortBinding(SmtpPort, assignRandomHostPort: true)
            .WithPortBinding(MailpitHttpPort, assignRandomHostPort: true)
            .WithWaitStrategy(
                Wait.ForUnixContainer()
                    .UntilHttpRequestIsSucceeded(request => request
                        .ForPort(MailpitHttpPort)
                        .ForPath("/readyz")))
            .Build();

    private Uri MailpitBaseAddress => new UriBuilder(
    Uri.UriSchemeHttp,
    _mailpitContainer.Hostname,
    _mailpitContainer.GetMappedPublicPort(MailpitHttpPort)).Uri;

    public MailpitClient Mailpit { get; private set; } = null!;

    public FinauraApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        _postgres = new PostgreSqlFixture();

        await _postgres.InitializeAsync();

        await _mailpitContainer.StartAsync();

        Factory = new FinauraApiFactory(_postgres, _mailpitContainer);

        await using var scope = Factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<FinauraDbContext>();

        await dbContext.Database.MigrateAsync();

        await _postgres.InitializeRespawnerAsync();
        Mailpit = new MailpitClient(MailpitBaseAddress);
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();

        await _postgres.DisposeAsync();

        Mailpit?.Dispose();
        await _mailpitContainer.DisposeAsync();
    }

    public Task ResetDatabaseAsync()
    {
        return _postgres.ResetDatabaseAsync();
    }
}
