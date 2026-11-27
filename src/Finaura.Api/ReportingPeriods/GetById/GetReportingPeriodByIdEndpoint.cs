using Finaura.Api.Common.Http;
using Finaura.Api.ReportingPeriods.Validate;
using Finaura.Application.ReportingPeriods.GetById;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.GetById;

internal static class GetReportingPeriodByIdEndpoint
{
    internal static RouteHandlerBuilder MapGetReportingPeriodById(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapGet("/{reportingPeriodId:guid}", HandleAsync)
            .WithName("GetReportingPeriodById")
            .Produces<GetReportingPeriodByIdResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        Guid reportingPeriodId,
        GetReportingPeriodByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new GetReportingPeriodByIdQuery(new ReportingPeriodId(reportingPeriodId));

        var result = await handler.HandleAsync(query, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        var reportingPeriod = result.Value;

        var response = new GetReportingPeriodByIdResponse(
            reportingPeriod.Id.Value,
            reportingPeriod.ReportingEntityId.Value,
            reportingPeriod.ReferencePeriod.Year,
            reportingPeriod.ReferencePeriod.Month,
            reportingPeriod.Status,
            MapCurrentImport(reportingPeriod.CurrentImport));

        return Results.Ok(response);
    }

    private static CurrentReportingImportResponse? MapCurrentImport(CurrentReportingImportResult? currentImport)
    {
        if (currentImport is null)
        {
            return null;
        }

        var issues = currentImport.ValidationIssues
            .Select(issue => new ValidationIssueResponse(
                issue.Code,
                issue.Message,
                issue.Severity,
                issue.SourceRowNumber,
                issue.Field))
            .ToArray();

        return new CurrentReportingImportResponse(
            currentImport.Id.Value,
            currentImport.Version,
            currentImport.OriginalFileName,
            issues);
    }
}
