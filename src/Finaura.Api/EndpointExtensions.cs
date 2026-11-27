using Finaura.Api.ReportingEntities;
using Finaura.Api.ReportingImports;
using Finaura.Api.ReportingPeriods;

namespace Finaura.Api;

internal static class EndpointExtensions
{
    internal static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapReportingEntityEndpoints();
        app.MapReportingPeriodEndpoints();
        app.MapReportingImportEndpoints();

        return app;
    }
}
