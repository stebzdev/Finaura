using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Parsing;

namespace Finaura.Application.Tests.Setup;

internal sealed class FakeReportingImportParser(Result<ParsedReportingImport> result) : IReportingImportParser
{
    private readonly Result<ParsedReportingImport> _result = result;

    public FakeReportingImportParser() : this(new ParsedReportingImport([], []))
    {
    }

    public Result<ParsedReportingImport> Parse(Stream content, CancellationToken cancellationToken)
    {
        return _result;
    }
}
