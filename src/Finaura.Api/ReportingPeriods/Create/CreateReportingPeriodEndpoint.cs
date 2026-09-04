using Finaura.Application.ReportingPeriods.Create;
using Finaura.Domain.ReportingEntities;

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

            var response = await handler.HandleAsync(command, cancellationToken);

            return Results.Created($"api/reporting-periods/{response.Id}", response);
        })
        .WithName("CreateReportingPeriod")
        .WithTags("ReportingPeriods");}
}
