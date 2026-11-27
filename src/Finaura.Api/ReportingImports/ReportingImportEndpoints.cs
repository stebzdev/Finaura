using Finaura.Api.ReportingImports.Register;

namespace Finaura.Api.ReportingImports;

internal static class ReportingImportEndpoints
{
    internal static IEndpointRouteBuilder MapReportingImportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reporting-periods/{reportingPeriodId:guid}/imports")
            .WithTags("Reporting Imports")
            .RequireAuthorization();

        group.MapRegisterReportingImport();

        return app;
    }
}
