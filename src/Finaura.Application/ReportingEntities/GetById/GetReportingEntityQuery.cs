using Finaura.Application.Common.CQRS;
using Finaura.Domain.ReportingEntities;

namespace Finaura.Application.ReportingEntities.GetById;

public sealed record GetReportingEntityQuery(ReportingEntityId Id) : IQuery<GetReportingEntityResult>;
