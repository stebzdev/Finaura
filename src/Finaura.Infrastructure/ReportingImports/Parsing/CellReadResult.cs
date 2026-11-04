namespace Finaura.Infrastructure.ReportingImports.Parsing;

internal readonly record struct CellReadResult<T>(
    bool IsSuccess,
    T Value,
    string RawValue)
{
    public static CellReadResult<T> Success(T value) =>
        new(IsSuccess: true, value, string.Empty);

    public static CellReadResult<T> Failure(string rawValue) =>
        new(IsSuccess: false, default!, rawValue);
}
