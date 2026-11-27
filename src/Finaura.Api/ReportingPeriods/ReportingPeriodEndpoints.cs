using Finaura.Api.ReportingImports.Register;
using Finaura.Api.ReportingPeriods.Approve;
using Finaura.Api.ReportingPeriods.Create;
using Finaura.Api.ReportingPeriods.GetById;
using Finaura.Api.ReportingPeriods.Submit;
using Finaura.Api.ReportingPeriods.Validate;

namespace Finaura.Api.ReportingPeriods;

internal static class ReportingPeriodEndpoints
{
    internal static IEndpointRouteBuilder MapReportingPeriodEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reporting-periods")
            .WithTags("Reporting Periods")
            .RequireAuthorization();

        group.MapCreateReportingPeriod();
        group.MapRegisterReportingImport();
        group.MapValidateReportingPeriod();
        group.MapApproveReportingPeriod();
        group.MapSubmitReportingPeriod();
        group.MapGetReportingPeriodById();

        return app;
    }
}
