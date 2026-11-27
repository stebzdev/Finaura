using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Validation;
using Finaura.Domain.ReportingImports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingPeriods.GetById;

public sealed class GetReportingPeriodByIdHandler(
    FinauraDbContext dbContext,
    ILogger<GetReportingPeriodByIdHandler> logger)
{
    public async Task<Result<GetReportingPeriodByIdResult>> HandleAsync(
        GetReportingPeriodByIdQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var reportingPeriod = await dbContext.ReportingPeriods
            .AsNoTracking()
            .Where(x => x.Id == query.ReportingPeriodId)
            .Select(x => new
            {
                x.Id,
                x.ReportingEntityId,
                x.ReferencePeriod,
                x.Status,
                CurrentImport = x.Imports
                    .OrderByDescending(i => i.Version)
                    .Select(i => new
                    {
                        i.Id,
                        i.Version,
                        i.OriginalFileName,
                    })
                    .FirstOrDefault(),
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (reportingPeriod is null)
        {
            GetReportingPeriodByIdLogs.NotFound(logger, query.ReportingPeriodId.Value);

            return GetReportingPeriodByIdErrors.NotFound;
        }

        CurrentReportingImportResult? currentImport = null;

        if (reportingPeriod.CurrentImport is not null)
        {
            var issues = await GetValidationIssuesAsync(reportingPeriod.CurrentImport.Id, cancellationToken);

            currentImport = new CurrentReportingImportResult(
                reportingPeriod.CurrentImport.Id,
                reportingPeriod.CurrentImport.Version,
                reportingPeriod.CurrentImport.OriginalFileName,
                issues);
        }

        return new GetReportingPeriodByIdResult(
            reportingPeriod.Id,
            reportingPeriod.ReportingEntityId,
            reportingPeriod.ReferencePeriod,
            reportingPeriod.Status,
            currentImport);
    }

    private async Task<ReportingValidationIssue[]> GetValidationIssuesAsync(
        ReportingImportId reportingImportId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ReportingImportValidationIssues
            .AsNoTracking()
            .Where(x => x.ReportingImportId == reportingImportId)
            .OrderBy(x => x.SourceRowNumber)
            .ThenBy(x => x.Code)
            .Select(x => new ReportingValidationIssue
            {
                Code = x.Code,
                Message = x.Message,
                Severity = x.Severity,
                SourceRowNumber = x.SourceRowNumber,
                Field = x.Field,
            })
            .ToArrayAsync(cancellationToken);
    }
}
