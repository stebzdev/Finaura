namespace Finaura.Api.ReportingEntities.GetById;

public sealed record GetReportingEntityResponse(
    Guid Id,
    string Name,
    string Code);
