using Finaura.Api.Common.Authorization;

namespace Finaura.Api.Common.Configuration;

internal static class AuthorizationExtensions
{
    public static IServiceCollection AddFinauraAuthorization(
        this IServiceCollection services)
    {
        services
            .AddAuthorizationBuilder()
            .AddPolicy(
                AuthorizationPolicies.CanManageReportingEntities,
                policy => policy.RequireRole(ApplicationRoles.Admin))
            .AddPolicy(
                AuthorizationPolicies.CanCreateReportingPeriod,
                policy => policy.RequireRole(ApplicationRoles.User, ApplicationRoles.Admin))
            .AddPolicy(
                AuthorizationPolicies.CanRegisterReportingImports,
                policy => policy.RequireRole(ApplicationRoles.User, ApplicationRoles.Admin));

        return services;
    }
}
