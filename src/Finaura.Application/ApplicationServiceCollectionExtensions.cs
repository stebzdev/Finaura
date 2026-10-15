using System.Text.Json;
using Finaura.Application.Common.Caching;
using Finaura.Application.Common.Persistence;
using Finaura.Application.ReportingEntities.Create;
using Finaura.Application.ReportingEntities.GetById;
using Finaura.Application.ReportingImports.Register;
using Finaura.Application.ReportingPeriods.Create;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FinauraDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("FinauraDb");
            options.UseNpgsql(connectionString);
        });

        var jsonSerializerOptions = new JsonSerializerOptions();
        jsonSerializerOptions.Converters.Add(new ReportingEntityCodeJsonConverter());
        services.AddKeyedSingleton<JsonSerializerOptions>(typeof(IHybridCacheSerializer<>), jsonSerializerOptions);

        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(30),
                LocalCacheExpiration = TimeSpan.FromMinutes(5)
            };
        });

        services.AddScoped<CreateReportingPeriodHandler>();
        services.AddScoped<CreateReportingEntityHandler>();
        services.AddScoped<GetReportingEntityHandler>();
        services.AddScoped<RegisterReportingImportHandler>();

        services.AddSingleton(TimeProvider.System);

        return services;
    }
}   
