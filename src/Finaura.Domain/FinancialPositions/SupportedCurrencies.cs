namespace Finaura.Domain.FinancialPositions;

public static class SupportedCurrencies
{
    private static readonly HashSet<string> Values = new(StringComparer.OrdinalIgnoreCase)
    {
        "EUR",
        "USD",
        "GBP",
    };

    public static bool Contains(string currency)
    {
        ArgumentNullException.ThrowIfNull(currency);

        return Values.Contains(currency);
    }
}
