using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Parsing;

namespace Finaura.Api.Tests.ReportingImports.Register;

internal sealed class FakeReportingImportParser : IReportingImportParser
{
    public Result<ParsedReportingImport> Parse(Stream content, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return new ParsedReportingImport([], []);
    }
}
