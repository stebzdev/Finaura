namespace Finaura.Domain.ReportingImports;

public readonly record struct ReportingImportId(Guid Value)
{
    public static ReportingImportId New() => new(Guid.NewGuid());
}
