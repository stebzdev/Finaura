using Finaura.Application.Common.Persistence;
using Finaura.Application.ReportingPeriods.Create;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FinauraDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("FinauraDb");
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<CreateReportingPeriodHandler>();

        return services;
    }
}   
