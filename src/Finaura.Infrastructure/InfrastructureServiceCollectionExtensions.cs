using Finaura.Application.ReportingImports.Storage;
using Finaura.Infrastructure.ReportingImports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Finaura.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.AddRedisDistributedCache("cache");

        builder.Services.Configure<ReportingImportStorageOptions>(builder.Configuration.GetSection(ReportingImportStorageOptions.SectionName));

        builder.Services.AddScoped<IReportingImportStorage, FileSystemReportingImportStorage>();

        return builder;
    }
}
