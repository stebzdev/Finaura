using Finaura.Application.ReportingImports.Parsing;
using Finaura.Application.ReportingImports.Storage;
using Finaura.Infrastructure.ReportingImports.Parsing;
using Finaura.Infrastructure.ReportingImports.Storage;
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

        builder.Services.AddScoped<IReportingImportParser, ClosedXmlReportingImportParser>();

        return builder;
    }
}
