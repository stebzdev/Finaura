using Finaura.Domain.Validation;

namespace Finaura.Domain.ReportingImports;

public sealed class ReportingImportValidationIssue
{
    private ReportingImportValidationIssue()
    {
    }

    public ReportingImportValidationIssueId Id { get; private set; }

    public ReportingImportId ReportingImportId { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public ValidationSeverity Severity { get; private set; }

    public int? SourceRowNumber { get; private set; }

    public string? Field { get; private set; }

    public static ReportingImportValidationIssue Create(ReportingImportValidationIssueData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        ValidateReportingImportId(data.ReportingImportId);
        ArgumentException.ThrowIfNullOrWhiteSpace(data.Code);
        ArgumentException.ThrowIfNullOrWhiteSpace(data.Message);

        if (data.SourceRowNumber is <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(data),
                "Source row number must be greater than zero.");
        }

        return new ReportingImportValidationIssue
        {
            Id = ReportingImportValidationIssueId.New(),
            ReportingImportId = data.ReportingImportId,
            Code = data.Code.Trim(),
            Message = data.Message.Trim(),
            Severity = data.Severity,
            SourceRowNumber = data.SourceRowNumber,
            Field = NormalizeOptionalText(data.Field),
        };
    }

    private static void ValidateReportingImportId(ReportingImportId reportingImportId)
    {
        if (reportingImportId == default)
        {
            throw new ArgumentException(
                "Reporting import identifier cannot be empty.",
                nameof(reportingImportId));
        }
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
