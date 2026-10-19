using Finaura.Api.Common.Authorization;
using Finaura.Api.Common.Http;
using Finaura.Application.ReportingImports.Register;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.ReportingImports.Register;

internal static class RegisterReportingImportEndpoint
{
    private const long MaxFileSize = 10 * 1024 * 1024;

    public static void MapRegisterReportingImport(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/reporting-periods/{reportingPeriodId:guid}/imports", async (
            Guid reportingPeriodId,
            IFormFile file,
            RegisterReportingImportHandler handler,
            CancellationToken cancellationToken) =>
        {
            if (file.Length == 0)
            {
                return Results.BadRequest("The file cannot be empty.");
            }

            if (file.Length > MaxFileSize)
            {
                return Results.BadRequest("The file cannot exceed 10 MB.");
            }

            if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return Results.BadRequest("Only .xlsx files are supported.");
            }

            await using var content = file.OpenReadStream();

            var command = new RegisterReportingImportCommand(
                new ReportingPeriodId(reportingPeriodId),
                file.FileName,
                content);

            var result = await handler.HandleAsync(command, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            var response = new RegisterReportingImportResponse(
                result.Value.Id.Value,
                result.Value.Version);

            return Results.Created(
                $"/api/reporting-periods/{reportingPeriodId}/imports/{response.Id}",
                response);
        })
        .WithName("RegisterReportingImport")
        .WithTags("ReportingImports")
        .DisableAntiforgery()
        .RequireAuthorization(AuthorizationPolicies.CanRegisterReportingImports);
    }
}
