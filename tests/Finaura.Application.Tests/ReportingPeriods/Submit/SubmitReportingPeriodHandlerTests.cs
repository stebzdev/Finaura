using Finaura.Application.ReportingPeriods.Approve;
using Finaura.Application.ReportingPeriods.Notifications;
using Finaura.Application.ReportingPeriods.Submit;
using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Finaura.Application.Tests.ReportingPeriods.Submit;

[Collection(IntegrationTestCollection.Name)]
public sealed class SubmitReportingPeriodHandlerTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task Handle_WhenReportingPeriodIsApproved_ShouldSubmitReportingPeriod()
    {
        var reportingPeriod = await CreateApprovedReportingPeriodAsync();

        var command = new SubmitReportingPeriodCommand(reportingPeriod.Id);

        var notifier = Substitute.For<IReportingSubmissionNotifier>();
        var handler = CreateHandler(notifier);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(reportingPeriod.Id, result.Value.Id);
        Assert.Equal(ReportingStatus.Submitted, result.Value.Status);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods.SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Submitted, persistedPeriod.Status);

        await notifier.Received(1)
              .NotifyAsync(reportingPeriod.Id, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        var command = new SubmitReportingPeriodCommand(
            new ReportingPeriodId(Guid.NewGuid()));

        var notifier = Substitute.For<IReportingSubmissionNotifier>();
        var handler = CreateHandler(notifier);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(SubmitReportingPeriodErrors.NotFound, result.Error);

        await notifier.DidNotReceive()
              .NotifyAsync(Arg.Any<ReportingPeriodId>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenReportingPeriodIsNotApproved_ShouldReturnInvalidStatus()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        var command = new SubmitReportingPeriodCommand(reportingPeriod.Id);

        var notifier = Substitute.For<IReportingSubmissionNotifier>();
        var handler = CreateHandler(notifier);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(SubmitReportingPeriodErrors.InvalidStatus, result.Error);

        await notifier.DidNotReceive()
              .NotifyAsync(Arg.Any<ReportingPeriodId>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenNotificationFails_ShouldStillSubmitReportingPeriod()
    {
        var reportingPeriod = await CreateApprovedReportingPeriodAsync();

        var notifier = Substitute.For<IReportingSubmissionNotifier>();

        notifier.NotifyAsync(reportingPeriod.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("Notification failed.")));

        var command = new SubmitReportingPeriodCommand(reportingPeriod.Id);
        var handler = CreateHandler(notifier);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.Submitted, result.Value.Status);

        await notifier.Received(1)
                      .NotifyAsync(reportingPeriod.Id, CancellationToken.None);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods
            .SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Submitted, persistedPeriod.Status);

        await notifier.Received(1)
              .NotifyAsync(reportingPeriod.Id, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_WhenNotificationIsCancelled_ShouldStillSubmitReportingPeriod()
    {
        var reportingPeriod = await CreateApprovedReportingPeriodAsync();

        var notifier = Substitute.For<IReportingSubmissionNotifier>();

        notifier.NotifyAsync(reportingPeriod.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromCanceled(new CancellationToken(canceled: true)));

        var command = new SubmitReportingPeriodCommand(reportingPeriod.Id);
        var handler = CreateHandler(notifier);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ReportingStatus.Submitted, result.Value.Status);

        await notifier.Received(1)
                      .NotifyAsync(reportingPeriod.Id, CancellationToken.None);

        DbContext.ChangeTracker.Clear();

        var persistedPeriod = await DbContext.ReportingPeriods
            .SingleAsync(x => x.Id == reportingPeriod.Id);

        Assert.Equal(ReportingStatus.Submitted, persistedPeriod.Status);
    }

    private async Task<ReportingPeriod> CreateApprovedReportingPeriodAsync()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        reportingPeriod.ApplyValidationResult(hasBlockingErrors: false);
        reportingPeriod.Approve();

        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        return reportingPeriod;
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync()
    {
        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        DbContext.ReportingEntities.Add(reportingEntity);
        DbContext.ReportingPeriods.Add(reportingPeriod);

        await DbContext.SaveChangesAsync();

        return reportingPeriod;
    }

    private SubmitReportingPeriodHandler CreateHandler(IReportingSubmissionNotifier notifier)
    {
        return new SubmitReportingPeriodHandler(
            DbContext,
            notifier,
            NullLogger<SubmitReportingPeriodHandler>.Instance);
    }
}
