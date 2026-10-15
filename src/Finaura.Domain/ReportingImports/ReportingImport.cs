using Finaura.Domain.Common;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Domain.ReportingImports;

public sealed class ReportingImport
{
    public ReportingImportId Id { get; private set; }

    public ReportingPeriodId ReportingPeriodId { get; private set; }

    public int Version { get; private set; }

    public string OriginalFileName { get; private set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private ReportingImport()
    {
    }

    private ReportingImport(
        ReportingImportId id,
        ReportingPeriodId reportingPeriodId,
        int version,
        string originalFileName,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        ReportingPeriodId = reportingPeriodId;
        Version = version;
        OriginalFileName = originalFileName;
        CreatedAtUtc = createdAtUtc;
    }

    internal static ReportingImport Create(
        ReportingPeriodId reportingPeriodId,
        int version,
        string originalFileName,
        DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(originalFileName))
        {
            throw new DomainException("Original file name cannot be empty.");
        }

        if (version <= 0)
        {
            throw new DomainException("Import version must be greater than zero.");
        }

        return new ReportingImport(
            ReportingImportId.New(),
            reportingPeriodId,
            version,
            originalFileName.Trim(),
            createdAtUtc);
    }
}
