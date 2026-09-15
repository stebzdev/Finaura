using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Finaura.Api.Common.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddFinauraAuthentication(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var realm = configuration["Keycloak:Realm"] ?? throw new InvalidOperationException("Keycloak realm is not configured.");

        var audience = configuration["Keycloak:Audience"] ?? throw new InvalidOperationException("Keycloak audience is not configured.");

        services
             .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
             .AddKeycloakJwtBearer(
                 serviceName: "keycloak",
                 realm: realm,
                 options =>
                 {
                     options.Audience = audience;
                 
                     if (environment.IsDevelopment())
                     {
                         options.RequireHttpsMetadata = false;
                     }
                 });

        return services;
    }
}
