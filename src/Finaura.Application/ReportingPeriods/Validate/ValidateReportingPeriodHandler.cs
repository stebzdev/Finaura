using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Validation;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.ReportingPeriods.Validate;

internal sealed class ValidateReportingPeriodHandler(FinauraDbContext dbContext, IReportingValidationRule validationRule)
{
    public async Task<Result<ValidateReportingPeriodResult>> HandleAsync(
        ValidateReportingPeriodCommand command,
        CancellationToken cancellationToken)
    {
        var reportingPeriod = await dbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleOrDefaultAsync(x => x.Id == command.ReportingPeriodId, cancellationToken);

        if (reportingPeriod is null)
        {
            return ValidateReportingPeriodErrors.NotFound;
        }

        if (reportingPeriod.Status != ReportingStatus.Imported)
        {
            return ValidateReportingPeriodErrors.InvalidStatus;
        }

        var reportingImport = reportingPeriod.CurrentImport
            ?? throw new InvalidOperationException(
                "An imported reporting period must contain a reporting import.");

        var financialPositions = await dbContext.FinancialPositions
            .AsNoTracking()
            .Where(x => x.ReportingImportId == reportingImport.Id)
            .ToArrayAsync(cancellationToken);

        var issues = validationRule.Validate(financialPositions);

        var persistedIssues = CreateValidationIssues(
            reportingImport.Id,
            issues);

        dbContext.ReportingImportValidationIssues.AddRange(persistedIssues);

        var hasBlockingErrors = issues.Any(x => x.Severity == ValidationSeverity.Error);

        reportingPeriod.ApplyValidationResult(hasBlockingErrors);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new ValidateReportingPeriodResult(
            reportingPeriod.Status,
            issues);
    }

    private static ReportingImportValidationIssue[] CreateValidationIssues(
        ReportingImportId reportingImportId,
        IReadOnlyCollection<ReportingValidationIssue> issues)
    {
        return [.. issues
            .Select(issue => ReportingImportValidationIssue.Create(
                new ReportingImportValidationIssueData
                {
                    ReportingImportId = reportingImportId,
                    Code = issue.Code,
                    Message = issue.Message,
                    Severity = issue.Severity,
                    SourceRowNumber = issue.SourceRowNumber,
                    Field = issue.Field,
                }))];
    }
}
