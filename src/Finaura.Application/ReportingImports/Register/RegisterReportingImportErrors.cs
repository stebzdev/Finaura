using Finaura.Application.Common.Results;

namespace Finaura.Application.ReportingImports.Register;

internal static class RegisterReportingImportErrors
{
    public static readonly Error ReportingPeriodNotFound = new(
        "ReportingImport.ReportingPeriodNotFound",
        "The reporting period was not found.",
        ErrorType.NotFound);
}
