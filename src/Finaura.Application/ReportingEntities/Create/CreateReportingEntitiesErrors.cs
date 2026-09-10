using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingEntities.Create;

public static class CreateReportingEntityErrors
{
    public static readonly Error AlreadyExists = new(
        "ReportingEntity.AlreadyExists",
        "A reporting entity with the specified code already exists.",
        ErrorType.Conflict);
}
