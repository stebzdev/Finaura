using Finaura.Api.Common.Http;
using Finaura.Application.ReportingPeriods.Validate;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Validate;

internal static class ValidateReportingPeriodEndpoint
{
    public static RouteHandlerBuilder MapValidateReportingPeriod(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/api/reporting-periods/{reportingPeriodId:guid}/validate", HandleAsync)
            .RequireAuthorization(policy => policy.RequireRole("User", "Admin"))
            .WithName("ValidateReportingPeriod")
            .Produces<ValidateReportingPeriodResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> HandleAsync(
        Guid reportingPeriodId,
        ValidateReportingPeriodHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new ValidateReportingPeriodCommand(new ReportingPeriodId(reportingPeriodId));

        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        var response = new ValidateReportingPeriodResponse(
            result.Value.Status,
            [.. result.Value.Issues
                .Select(issue => new ValidationIssueResponse(
                    issue.Code,
                    issue.Message,
                    issue.Severity,
                    issue.SourceRowNumber,
                    issue.Field))]);

        return Results.Ok(response);
    }
}
