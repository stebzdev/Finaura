namespace Finaura.Infrastructure.ReportingImports;

public sealed class ReportingImportStorageOptions
{
    public const string SectionName = "ReportingImportStorage";

    public string BasePath { get; init; } = "imports";
}
