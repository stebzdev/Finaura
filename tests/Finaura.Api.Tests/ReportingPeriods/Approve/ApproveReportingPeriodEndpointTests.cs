using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingPeriods.Approve;
using Finaura.Api.Tests.Setup;
using Finaura.Application.Common.Persistence;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Api.Tests.ReportingPeriods.Approve;

[Collection(ApiTestCollection.Name)]
public sealed class ApproveReportingPeriodEndpointTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task Approve_WhenReportingPeriodIsValidated_ShouldReturnOkAndApprovedStatus()
    {
        var reportingPeriodId = await CreateValidatedReportingPeriodAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/approve", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApproveReportingPeriodResponse>();

        Assert.NotNull(result);
        Assert.Equal(reportingPeriodId, result.Id);
        Assert.Equal(ReportingStatus.Approved, result.Status);
    }

    [Fact]
    public async Task Approve_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{Guid.NewGuid()}/approve", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Approve_WhenReportingPeriodIsNotValidated_ShouldReturnConflict()
    {
        var reportingPeriodId = await CreateDraftReportingPeriodAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/approve", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Approve_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{Guid.NewGuid()}/approve", UriKind.Relative));

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Approve_WhenUser_ShouldReturnForbidden()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{Guid.NewGuid()}/approve", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Approve_WhenIdIsNotValidGuid_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods/not-a-guid/approve", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<Guid> CreateValidatedReportingPeriodAsync()
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<FinauraDbContext>();

        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        reportingPeriod.ApplyValidationResult(hasBlockingErrors: false);

        dbContext.ReportingEntities.Add(reportingEntity);
        dbContext.ReportingPeriods.Add(reportingPeriod);

        await dbContext.SaveChangesAsync();

        return reportingPeriod.Id.Value;
    }

    private async Task<Guid> CreateDraftReportingPeriodAsync()
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<FinauraDbContext>();

        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        dbContext.ReportingEntities.Add(reportingEntity);
        dbContext.ReportingPeriods.Add(reportingPeriod);

        await dbContext.SaveChangesAsync();

        return reportingPeriod.Id.Value;
    }
}
