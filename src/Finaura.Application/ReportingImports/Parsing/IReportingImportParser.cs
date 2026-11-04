using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingImports.Parsing;

public interface IReportingImportParser
{
    Result<ParsedReportingImport> Parse(
        Stream content,
        CancellationToken cancellationToken);
}
