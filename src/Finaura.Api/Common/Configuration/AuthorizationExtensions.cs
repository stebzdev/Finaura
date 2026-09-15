using Finaura.Api.Common.Authorization;

namespace Finaura.Api.Common.Configuration;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddFinauraAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                AuthorizationPolicies.CanManageReportingEntities,
                policy => policy.RequireRole(ApplicationRoles.Admin));

            options.AddPolicy(
                AuthorizationPolicies.CanCreateReportingPeriod,
                policy => policy.RequireRole(ApplicationRoles.User, ApplicationRoles.Admin));
        });

        return services;
    }
}
