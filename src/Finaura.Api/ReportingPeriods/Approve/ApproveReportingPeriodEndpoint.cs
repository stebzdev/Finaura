using Finaura.Api.Common.Http;
using Finaura.Application.ReportingPeriods.Approve;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Approve;

internal static class ApproveReportingPeriodEndpoint
{
    public static void MapApproveReportingPeriod(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/reporting-periods/{reportingPeriodId:guid}/approve", HandleAsync)
            .RequireAuthorization(policy => policy.RequireRole("Reviewer", "Admin"))
            .WithName("ApproveReportingPeriod")
            .Produces<ApproveReportingPeriodResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> HandleAsync(
        Guid reportingPeriodId,
        ApproveReportingPeriodHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new ApproveReportingPeriodCommand(new ReportingPeriodId(reportingPeriodId));

        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        var response = new ApproveReportingPeriodResponse(
            result.Value.Id.Value,
            result.Value.Status);

        return Results.Ok(response);
    }
}
