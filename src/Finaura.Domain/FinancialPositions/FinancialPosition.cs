using Finaura.Domain.Common;
using Finaura.Domain.ReportingImports;

namespace Finaura.Domain.FinancialPositions;

public sealed class FinancialPosition
{
    public const int CodeMaxLength = 50;
    public const int DescriptionMaxLength = 200;
    public const int CurrencyLength = 3;

    public FinancialPositionId Id { get; private set; }
    public ReportingImportId ReportingImportId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public FinancialPositionCategory Category { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;

    private FinancialPosition()
    {
    }

    public static FinancialPosition Create(FinancialPositionData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        return new FinancialPosition
        {
            Id = FinancialPositionId.New(),
            ReportingImportId = ValidateReportingImportId(data.ReportingImportId),
            Code = NormalizeCode(data.Code),
            Description = NormalizeDescription(data.Description),
            Category = ValidateCategory(data.Category),
            Amount = data.Amount,
            Currency = NormalizeCurrency(data.Currency),
        };
    }

    private static ReportingImportId ValidateReportingImportId(ReportingImportId reportingImportId)
    {
        if (reportingImportId.Value == Guid.Empty)
        {
            throw new DomainException("Reporting import id cannot be empty.");
        }

        return reportingImportId;
    }

    private static string NormalizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Financial position code cannot be empty.");
        }

        var normalizedCode = code.Trim();

        if (normalizedCode.Length > CodeMaxLength)
        {
            throw new DomainException($"Financial position code cannot exceed {CodeMaxLength} characters.");
        }

        return normalizedCode;
    }

    private static string NormalizeDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("Financial position description cannot be empty.");
        }

        var normalizedDescription = description.Trim();

        if (normalizedDescription.Length > DescriptionMaxLength)
        {
            throw new DomainException( $"Financial position description cannot exceed {DescriptionMaxLength} characters.");
        }

        return normalizedDescription;
    }

    private static FinancialPositionCategory ValidateCategory(FinancialPositionCategory category)
    {
        if (!Enum.IsDefined(category))
        {
            throw new DomainException("Financial position category is not valid.");
        }

        return category;
    }

    private static string NormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException("Currency cannot be empty.");
        }

        var normalizedCurrency = currency.Trim().ToUpperInvariant();

        if (normalizedCurrency.Length != CurrencyLength)
        {
            throw new DomainException(
                $"Currency must contain exactly {CurrencyLength} characters.");
        }

        return normalizedCurrency;
    }
}
