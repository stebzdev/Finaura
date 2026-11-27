using System.Globalization;
using DotNet.Testcontainers.Containers;
using Finaura.Api.Tests.ReportingImports.Register;
using Finaura.Application.ReportingImports.Parsing;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finaura.Api.Tests.Setup;

public sealed class FinauraApiFactory(PostgreSqlFixture postgresFixture, IContainer mailpit) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["ConnectionStrings:FinauraDb"] = postgresFixture.ConnectionString,

                    ["Smtp:Host"] = mailpit.Hostname,
                    ["Smtp:Port"] = mailpit.GetMappedPublicPort(1025).ToString(CultureInfo.InvariantCulture),
                    ["Smtp:Security"] = "None",
                    ["Smtp:Sender"] = "finaura@example.com",
                    ["Smtp:Username"] = string.Empty,
                    ["Smtp:Password"] = string.Empty,
                    ["Smtp:TimeoutSeconds"] = "10",
                    ["SubmissionNotification:Recipient"] = "reporting@example.com",
                });
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthDefaults.AuthenticationScheme;

                    options.DefaultChallengeScheme = TestAuthDefaults.AuthenticationScheme;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthDefaults.AuthenticationScheme,
                    _ => { });

            services.RemoveAll<IDistributedCache>();
            services.AddDistributedMemoryCache();

            services.RemoveAll<IReportingImportParser>();
            services.AddScoped<IReportingImportParser>(_ => new FakeReportingImportParser());
        });

    }
}
