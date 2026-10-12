using Finaura.Api.Common.Http;
using Finaura.Application.ReportingEntities.GetById;
using Finaura.Domain.ReportingEntities;

namespace Finaura.Api.ReportingEntities.GetById;

internal static class GetReportingEntityEndpoint
{
    public static void MapGetReportingEntity(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/api/reporting-entities/{id:guid}",
            async (
                Guid id,
                GetReportingEntityHandler handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetReportingEntityQuery(new ReportingEntityId(id));

                var result = await handler.HandleAsync(query, cancellationToken);

                if (result.IsFailure)
                {
                    return result.Error.ToProblem();
                }

                var response = new GetReportingEntityResponse(
                    result.Value.Id.Value,
                    result.Value.Name,
                    result.Value.Code.Value);

                return Results.Ok(response);
            })
            .WithName("GetReportingEntity")
            .WithTags("ReportingEntities")
            .RequireAuthorization();
    }
}
