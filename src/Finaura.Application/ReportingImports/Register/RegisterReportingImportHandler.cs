using System.Diagnostics.CodeAnalysis;
using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Storage;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Finaura.Application.ReportingImports.Register;

public sealed class RegisterReportingImportHandler(
    FinauraDbContext dbContext,
    IReportingImportStorage storage,
    TimeProvider timeProvider,
    ILogger<RegisterReportingImportHandler> logger)
{
    private readonly ILogger<RegisterReportingImportHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<Result<RegisterReportingImportResult>> HandleAsync(RegisterReportingImportCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var reportingPeriod = await dbContext.ReportingPeriods
            .Include(x => x.Imports)
            .SingleOrDefaultAsync(x => x.Id == command.ReportingPeriodId, cancellationToken);

        if (reportingPeriod is null)
        {
            RegisterReportingImportLogs.LogReportingPeriodNotFound(
                _logger,
                command.ReportingPeriodId.Value);

            return RegisterReportingImportErrors.ReportingPeriodNotFound;
        }

        var reportingImport = reportingPeriod.RegisterImport(
            command.OriginalFileName,
            timeProvider.GetUtcNow());

        await PersistImportAsync(
            reportingPeriod,
            reportingImport,
            command,
            cancellationToken);

        RegisterReportingImportLogs.LogReportingImportRegistered(
            _logger,
            reportingImport.Id.Value,
            reportingImport.Version,
            reportingPeriod.Id.Value);

        var response = new RegisterReportingImportResult(
            reportingImport.Id,
            reportingImport.Version);

        return Result<RegisterReportingImportResult>.Success(response);
    }

    private async Task PersistImportAsync(
        ReportingPeriod reportingPeriod,
        ReportingImport reportingImport,
        RegisterReportingImportCommand command,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var fileSaved = false;

        try
        {
            await storage.SaveAsync(
                reportingPeriod.Id,
                reportingImport.Id,
                reportingImport.OriginalFileName,
                command.Content,
                cancellationToken);

            fileSaved = true;

            await dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            await CompensateAsync(
                transaction,
                reportingPeriod,
                reportingImport,
                fileSaved);

            RegisterReportingImportLogs.LogReportingImportFailed(
                _logger,
                reportingImport.Id.Value,
                exception);

            throw;
        }
    }

    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "Compensation failures must be logged without hiding the original import failure.")]
    private async Task CompensateAsync(
        IDbContextTransaction transaction,
        ReportingPeriod reportingPeriod,
        ReportingImport reportingImport,
        bool fileSaved)
    {
        try
        {
            await transaction.RollbackAsync(CancellationToken.None);
        }
        catch (Exception exception)
        {
            RegisterReportingImportLogs.LogDatabaseRollbackFailed(_logger, reportingImport.Id.Value, exception);
        }

        if (!fileSaved)
        {
            return;
        }

        try
        {
            await storage.DeleteAsync(
                reportingPeriod.Id,
                reportingImport.Id,
                reportingImport.OriginalFileName,
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            RegisterReportingImportLogs.LogFileCleanupFailed(_logger, reportingImport.Id.Value, exception);
        }
    }
}
