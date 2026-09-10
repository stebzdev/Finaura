using Finaura.Application.Common.CQRS;
using Finaura.Domain.ReportingEntities;

namespace Finaura.Application.ReportingEntities.Create;

public sealed record CreateReportingEntityCommand(
    string Name,
    ReportingEntityCode Code)
    : ICommand<CreateReportingEntityResult>;
