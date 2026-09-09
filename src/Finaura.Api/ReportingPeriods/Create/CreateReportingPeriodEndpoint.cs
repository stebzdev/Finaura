using Finaura.Application.ReportingPeriods.Create;
using Finaura.Domain.ReportingEntities;
using Finaura.Api.Common.Results;

namespace Finaura.Api.ReportingPeriods.Create;

public static class CreateReportingPeriodEndpoint
{
    public static void MapCreateReportingPeriod(this IEndpointRouteBuilder app)
    {
        app.MapPost("api/reporting-periods", async (CreateReportingPeriodRequest request, CreateReportingPeriodHandler handler, CancellationToken cancellationToken) =>
        {
            var command = new CreateReportingPeriodCommand(
                new ReportingEntityId( request.ReportingEntityId),
                request.ReferenceYear,
                request.ReferenceMonth);

            var result = await handler.HandleAsync(command, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            return Results.Created($"api/reporting-periods/{result.Value.Id}", result.Value);
        })
        .WithName("CreateReportingPeriod")
        .WithTags("ReportingPeriods");}
}
