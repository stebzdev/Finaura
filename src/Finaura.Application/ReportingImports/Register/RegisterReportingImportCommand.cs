using Finaura.Application.Common.CQRS;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Application.ReportingImports.Register;

public sealed record RegisterReportingImportCommand(
    ReportingPeriodId ReportingPeriodId,
    string OriginalFileName) : ICommand<RegisterReportingImportResult>;

