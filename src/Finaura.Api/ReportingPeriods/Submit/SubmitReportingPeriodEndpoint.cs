using Finaura.Api.Common.Http;
using Finaura.Application.ReportingPeriods.Submit;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Submit;

internal static class SubmitReportingPeriodEndpoint
{
    public static void MapSubmitReportingPeriod(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/{reportingPeriodId:guid}/submit", HandleAsync)
            .RequireAuthorization(policy => policy.RequireRole("Reviewer", "Admin"))
            .Produces<SubmitReportingPeriodResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> HandleAsync(
        Guid reportingPeriodId,
        SubmitReportingPeriodHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new SubmitReportingPeriodCommand(new ReportingPeriodId(reportingPeriodId));

        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        var response = new SubmitReportingPeriodResponse(
            result.Value.Id.Value,
            result.Value.Status);

        return Results.Ok(response);
    }
}
