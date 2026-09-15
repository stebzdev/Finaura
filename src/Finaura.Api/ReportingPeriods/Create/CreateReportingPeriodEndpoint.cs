using Finaura.Api.Common.Authorization;
using Finaura.Api.Common.Results;
using Finaura.Application.ReportingPeriods.Create;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingPeriods.Create;

public static class CreateReportingPeriodEndpoint
{
    public static void MapCreateReportingPeriod(this IEndpointRouteBuilder app)
    {
        app.MapPost("api/reporting-periods", async (CreateReportingPeriodRequest request, CreateReportingPeriodHandler handler, CancellationToken cancellationToken) =>
        {
            var command = new CreateReportingPeriodCommand(
                new ReportingEntityId(request.ReportingEntityId),
                new ReferencePeriod(request.ReferenceYear, request.ReferenceMonth));

            var result = await handler.HandleAsync(command, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            var response = new CreateReportingPeriodResponse(result.Value.Id.Value);

            return Results.Created($"api/reporting-periods/{response.Id}", response);
        })
        .WithName("CreateReportingPeriod")
        .WithTags("ReportingPeriods")
        .RequireAuthorization(AuthorizationPolicies.CanCreateReportingPeriod);
    }
}
