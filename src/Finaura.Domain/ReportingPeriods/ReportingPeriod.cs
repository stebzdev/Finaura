using Finaura.Domain.Common;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;

namespace Finaura.Domain.ReportingPeriods;

public sealed class ReportingPeriod
{
    private readonly List<ReportingImport> _imports = [];

    public ReportingPeriodId Id { get; private set; }

    public ReportingEntityId ReportingEntityId { get; private set; }

    public ReferencePeriod ReferencePeriod { get; private set; }

    public ReportingStatus Status { get; private set; }

    public IReadOnlyCollection<ReportingImport> Imports => _imports;

    private ReportingPeriod()
    {
    }

    private ReportingPeriod(ReportingPeriodId id, ReportingEntityId reportingEntityId, ReferencePeriod referencePeriod)
    {
        Id = id;
        ReportingEntityId = reportingEntityId;
        ReferencePeriod = referencePeriod;
        Status = ReportingStatus.Draft;
    }

    public static ReportingPeriod Create(ReportingEntityId reportingEntityId, ReferencePeriod referencePeriod)
    {
        if (reportingEntityId.Value == Guid.Empty)
        {
            throw new DomainException("Reporting entity identifier cannot be empty.");
        }

        return new ReportingPeriod(ReportingPeriodId.New(), reportingEntityId, referencePeriod);
    }

    public ReportingImport RegisterImport(string originalFileName, DateTimeOffset createdAtUtc)
    {
        if (Status is ReportingStatus.Approved or ReportingStatus.Submitted)
        {
            throw new DomainException($"Cannot import data when reporting period is in '{Status}' status.");
        }

        var version = _imports.Count == 0 ? 1 : _imports.Max(x => x.Version) + 1;

        var reportingImport = ReportingImport.Create(
            Id,
            version,
            originalFileName,
            createdAtUtc);

        _imports.Add(reportingImport);

        Status = ReportingStatus.Imported;

        return reportingImport;
    }
}
