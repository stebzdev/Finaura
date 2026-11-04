namespace Finaura.Infrastructure.ReportingImports.Storage;

public sealed class ReportingImportStorageOptions
{
    public const string SectionName = "ReportingImportStorage";

    public string BasePath { get; init; } = "imports";
}
