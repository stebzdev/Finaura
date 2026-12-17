using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", secret: true);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithDataVolume()
    .WithPgAdmin();

var finauraDb = postgres.AddDatabase("FinauraDb", "finaura");

var keyclock = builder.AddKeycloak("keycloak", port: 8080)
    .WithImage("keycloak/keycloak")
    .WithImageRegistry("quay.io")
    .WithImageTag("26.8.0")
    .WithRealmImport("../../keycloak/import")
    .WithDataVolume();

var redis = builder.AddRedis("cache");

var seq = builder.AddSeq("seq")
    .WithDataVolume()
    .ExcludeFromManifest()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithEnvironment("ACCEPT_EULA", "Y");

var mailpit = builder.AddMailPit("mailpit");
var smtpEndpoint = mailpit.GetEndpoint("smtp");

var api = builder.AddDotnetProject("api", "../Finaura.Api/Finaura.Api.csproj")
    .WithReference(finauraDb)
    .WithReference(keyclock)
    .WithReference(redis)
    .WithReference(seq)
    .WithEnvironment("Smtp__Host", smtpEndpoint.Property(EndpointProperty.Host))
    .WithEnvironment("Smtp__Port", smtpEndpoint.Property(EndpointProperty.Port))
    .WithEnvironment("Smtp__Security", "None")
    .WaitFor(finauraDb)
    .WaitFor(keyclock)
    .WaitFor(redis)
    .WaitFor(seq)
    .WaitFor(mailpit);

if (builder.Environment.IsDevelopment())
{
    api.WithEnvironment("OTEL_DOTNET_EXPERIMENTAL_EFCORE_ENABLE_TRACE_DB_QUERY_PARAMETERS", "true");
    api.WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database");
}

var migrations = api.AddEFMigrations("finaura-migrations")
    .WithMigrationsProject("../Finaura.Application/Finaura.Application.csproj")
    .WithReference(finauraDb)
    .WaitFor(finauraDb)
    .RunDatabaseUpdateOnStart();

api.WaitForCompletion(migrations);

await builder.Build().RunAsync();
