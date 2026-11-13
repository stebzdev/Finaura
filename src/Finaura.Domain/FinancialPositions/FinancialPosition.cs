using Finaura.Domain.Common;
using Finaura.Domain.ReportingImports;

namespace Finaura.Domain.FinancialPositions;

public sealed class FinancialPosition
{
    private FinancialPosition()
    {
    }

    public FinancialPositionId Id { get; private set; }

    public ReportingImportId ReportingImportId { get; private set; }

    public int SourceRowNumber { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public static FinancialPosition Create(FinancialPositionData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        ValidateReportingImportId(data.ReportingImportId);
        ValidateSourceRowNumber(data.SourceRowNumber);

        return new FinancialPosition
        {
            Id = FinancialPositionId.New(),
            ReportingImportId = data.ReportingImportId,
            SourceRowNumber = data.SourceRowNumber,
            Code = NormalizeText(data.Code),
            Description = NormalizeText(data.Description),
            Category = NormalizeText(data.Category),
            Amount = data.Amount,
            Currency = NormalizeCurrency(data.Currency),
        };
    }

    private static void ValidateReportingImportId(
        ReportingImportId reportingImportId)
    {
        if (reportingImportId.Value == Guid.Empty)
        {
            throw new DomainException("Reporting import id cannot be empty.");
        }
    }

    private static void ValidateSourceRowNumber(int sourceRowNumber)
    {
        if (sourceRowNumber <= 0)
        {
            throw new DomainException("Source row number must be greater than zero.");
        }
    }

    private static string NormalizeText(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return value.Trim();
    }

    private static string NormalizeCurrency(string value)
    {
        return NormalizeText(value).ToUpperInvariant();
    }
}
