namespace Finaura.Api.ReportingEntities.GetById;

internal sealed record GetReportingEntityResponse(
    Guid Id,
    string Name,
    string Code);
