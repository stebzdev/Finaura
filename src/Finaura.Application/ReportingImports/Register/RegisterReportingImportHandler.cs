using Finaura.Application.Common.Persistence;
using Finaura.Application.Common.Results;
using Finaura.Application.ReportingImports.Storage;
using Finaura.Application.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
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
            .AsAggregate()
            .SingleOrDefaultAsync(x => x.Id == command.ReportingPeriodId, cancellationToken);

        if (reportingPeriod is null)
        {
            RegisterReportingImportLogs.LogReportingPeriodNotFound(_logger, command.ReportingPeriodId.Value);

            return RegisterReportingImportErrors.ReportingPeriodNotFound;
        }

        var reportingImport = reportingPeriod.RegisterImport(command.OriginalFileName, timeProvider.GetUtcNow());

        await storage.SaveAsync(
            reportingPeriod.Id,
            reportingImport.Id,
            reportingImport.OriginalFileName,
            command.Content,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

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
}
