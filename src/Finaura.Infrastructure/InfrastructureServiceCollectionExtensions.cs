using Microsoft.Extensions.Hosting;

namespace Finaura.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddRedisDistributedCache("cache");

        return builder;
    }
}
