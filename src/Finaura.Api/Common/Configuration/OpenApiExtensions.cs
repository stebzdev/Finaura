using Finaura.Api.Common.OpenApi;
using Scalar.AspNetCore;

namespace Finaura.Api.Common.Extensions;

internal static class OpenApiExtensions
{
    public static IServiceCollection AddFinauraOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<KeycloakSecuritySchemeTransformer>();
        });

        return services;
    }

    public static WebApplication UseFinauraOpenApi(this WebApplication app)
    {
        app.MapOpenApi();

        app.MapScalarApiReference(options =>
            options.AddPreferredSecuritySchemes(KeycloakSecuritySchemeTransformer.SchemeName));

        return app;
    }
}
