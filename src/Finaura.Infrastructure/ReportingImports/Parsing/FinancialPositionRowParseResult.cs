using Finaura.Application.ReportingImports.Parsing;

namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal sealed record FinancialPositionRowParseResult
{
    private readonly ParsedFinancialPosition? _position;
    private readonly ReportingImportParseError? _error;

    private FinancialPositionRowParseResult(
        ParsedFinancialPosition? position,
        ReportingImportParseError? error)
    {
        _position = position;
        _error = error;
    }

    public ParsedFinancialPosition Position => _position ?? throw new InvalidOperationException("A failed parse result does not contain a position.");

    public ReportingImportParseError Error => _error ?? throw new InvalidOperationException("A successful parse result does not contain an error.");

    public bool IsSuccess => _position is not null;

    public static FinancialPositionRowParseResult Success(ParsedFinancialPosition position)
    {
        return new FinancialPositionRowParseResult(position, error: null);
    }

    public static FinancialPositionRowParseResult Failure(ReportingImportParseError error)
    {
        return new FinancialPositionRowParseResult(position: null, error);
    }
}
