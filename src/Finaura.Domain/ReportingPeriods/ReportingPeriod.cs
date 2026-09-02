using Finaura.Domain.Common;
using Finaura.Domain.ReportingEntities;

namespace Finaura.Domain.ReportingPeriods;

public sealed class ReportingPeriod
{
    public ReportingPeriodId Id { get; private set; }

    public ReportingEntityId ReportingEntityId { get; private set; }

    public int ReferenceYear { get; private set; }

    public int ReferenceMonth { get; private set; }

    public ReportingStatus Status { get; private set; }

    private ReportingPeriod()
    {
    }

    private ReportingPeriod(
        ReportingPeriodId id,
        ReportingEntityId reportingEntityId,
        int referenceYear,
        int referenceMonth)
    {
        Id = id;
        ReportingEntityId = reportingEntityId;
        ReferenceYear = referenceYear;
        ReferenceMonth = referenceMonth;
        Status = ReportingStatus.Draft;
    }

    public static ReportingPeriod Create(
        ReportingEntityId reportingEntityId,
        int referenceYear,
        int referenceMonth)
    {
        if (reportingEntityId.Value == Guid.Empty)
        {
            throw new DomainException(
                "Reporting entity identifier cannot be empty.");
        }

        if (referenceMonth is < 1 or > 12)
        {
            throw new DomainException(
                "Reference month must be between 1 and 12.");
        }

        if (referenceYear <= 0)
        {
            throw new DomainException(
                "Reference year must be greater than zero.");
        }

        return new ReportingPeriod(
            ReportingPeriodId.New(),
            reportingEntityId,
            referenceYear,
            referenceMonth);
    }
}