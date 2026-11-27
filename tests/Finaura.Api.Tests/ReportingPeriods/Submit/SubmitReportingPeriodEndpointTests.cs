using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingPeriods.Submit;
using Finaura.Api.Tests.Setup;
using Finaura.Application.Common.Persistence;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Api.Tests.ReportingPeriods.Submit;

[Collection(ApiTestCollection.Name)]
public sealed class SubmitReportingPeriodEndpointTests(ApiFixture fixture)
    : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task Submit_WhenReportingPeriodIsApproved_ShouldReturnOkAndSendNotification()
    {
        await Mailpit.ClearAsync();

        var reportingPeriodId = await CreateReportingPeriodAsync(approved: true);

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/submit", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<SubmitReportingPeriodResponse>();

        Assert.NotNull(result);
        Assert.Equal(reportingPeriodId, result.Id);
        Assert.Equal(ReportingStatus.Submitted, result.Status);

        await AssertNotificationAsync(reportingPeriodId);
    }

    [Fact]
    public async Task Submit_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        await Mailpit.ClearAsync();

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{Guid.NewGuid()}/submit", UriKind.Relative));

        request.AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(0, await Mailpit.GetMessageCountAsync());
    }

    [Fact]
    public async Task Submit_WhenReportingPeriodIsNotApproved_ShouldReturnConflict()
    {
        await Mailpit.ClearAsync();

        var reportingPeriodId = await CreateReportingPeriodAsync(approved: false);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/submit", UriKind.Relative));

        request.AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(0, await Mailpit.GetMessageCountAsync());
    }

    [Fact]
    public async Task Submit_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{Guid.NewGuid()}/submit", UriKind.Relative));

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Submit_WhenUser_ShouldReturnForbidden()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{Guid.NewGuid()}/submit", UriKind.Relative));

        request.AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Submit_WhenIdIsNotValidGuid_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri("/api/reporting-periods/not-a-guid/submit", UriKind.Relative));

        request.AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task AssertNotificationAsync(Guid reportingPeriodId)
    {
        Assert.Equal(1, await Mailpit.GetMessageCountAsync());

        var message = await Mailpit.GetLatestMessageAsync();

        Assert.Equal("finaura@example.com", message.From.Address);
        Assert.Equal("reporting@example.com", Assert.Single(message.To).Address);
        Assert.Equal("Reporting period submitted", message.Subject);
        Assert.Contains(
            $"Reporting period {reportingPeriodId} has been successfully submitted.",
            message.Text,
            StringComparison.Ordinal);
    }

    private async Task<Guid> CreateReportingPeriodAsync(bool approved)
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<FinauraDbContext>();

        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        if (approved)
        {
            reportingPeriod.RegisterImport(
                "positions.xlsx",
                TimeProvider.System.GetUtcNow());

            reportingPeriod.ApplyValidationResult(hasBlockingErrors: false);
            reportingPeriod.Approve();
        }

        dbContext.ReportingEntities.Add(reportingEntity);
        dbContext.ReportingPeriods.Add(reportingPeriod);

        await dbContext.SaveChangesAsync();

        return reportingPeriod.Id.Value;
    }
}
