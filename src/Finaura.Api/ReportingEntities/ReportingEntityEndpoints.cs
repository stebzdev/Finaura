using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.ReportingEntities.GetById;

namespace Finaura.Api.ReportingEntities;

internal static class ReportingEntityEndpoints
{
    internal static IEndpointRouteBuilder MapReportingEntityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reporting-entities")
            .WithTags("Reporting Entities")
            .RequireAuthorization();

        group.MapCreateReportingEntity();
        group.MapGetReportingEntity();

        return app;
    }
}
