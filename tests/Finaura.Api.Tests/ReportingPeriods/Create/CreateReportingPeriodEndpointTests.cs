using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.ReportingPeriods.Create;
using Finaura.Api.Tests.Setup;

namespace Finaura.Api.Tests.ReportingPeriods.Create;

[Collection(ApiTestCollection.Name)]
public sealed class CreateReportingPeriodEndpointTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task Create_WithValidRequest_ShouldReturnCreated()
    {
        var reportingEntityId = await CreateReportingEntityAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = JsonContent.Create(new
        {
            ReportingEntityId = reportingEntityId,
            ReferenceYear = 2026,
            ReferenceMonth = 9,
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CreateReportingPeriodResponse>();

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Fact]
    public async Task Create_WithNonExistingReportingEntity_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = JsonContent.Create(new
        {
            ReportingEntityId = Guid.NewGuid(),
            ReferenceYear = 2026,
            ReferenceMonth = 9,
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithDuplicatePeriod_ShouldReturnConflict()
    {
        var reportingEntityId = await CreateReportingEntityAsync();
        using var firstRequest = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        firstRequest.Content = JsonContent.Create(new
        {
            ReportingEntityId = reportingEntityId,
            ReferenceYear = 2026,
            ReferenceMonth = 9,
        });

        using var firstResponse = await Client.SendAsync(firstRequest);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        using var secondRequest = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        secondRequest.Content = JsonContent.Create(new
        {
            ReportingEntityId = reportingEntityId,
            ReferenceYear = 2026,
            ReferenceMonth = 9,
        });

        using var response = await Client.SendAsync(secondRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task<Guid> CreateReportingEntityAsync()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-entities", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        request.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = "AFG",
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var entity = await response.Content.ReadFromJsonAsync<CreateReportingEntityResponse>();

        Assert.NotNull(entity);

        return entity.Id;
    }

    [Fact]
    public async Task Create_WithInvalidReferenceMonth_ShouldReturnBadRequest()
    {
        var reportingEntityId = await CreateReportingEntityAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = JsonContent.Create(new
        {
            ReportingEntityId = reportingEntityId,
            ReferenceYear = 2026,
            ReferenceMonth = 13,
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
