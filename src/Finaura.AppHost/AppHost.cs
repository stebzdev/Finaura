using Projects;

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

var api = builder.AddProject<Finaura_Api>("api")
    .WithReference(finauraDb)
    .WithReference(keyclock)
    .WithReference(redis)
    .WaitFor(finauraDb)
    .WaitFor(keyclock)
    .WaitFor(redis);

var migrations = api.AddEFMigrations("finaura-migrations")
    .WithMigrationsProject<Finaura_Application>()
    .WithReference(finauraDb)
    .WaitFor(finauraDb)
    .RunDatabaseUpdateOnStart();

api.WaitForCompletion(migrations);
 

await builder.Build().RunAsync();
