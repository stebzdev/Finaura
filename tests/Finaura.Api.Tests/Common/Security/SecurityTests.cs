using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.Tests.Setup;

namespace Finaura.Api.Tests.Common.Security;

[Collection(ApiTestCollection.Name)]
public sealed class SecurityTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task ProtectedEndpoint_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/reporting-periods",
            new
            {
                ReportingEntityId = Guid.NewGuid(),
                ReferenceYear = 2026,
                ReferenceMonth = 9,
            });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithRequiredRole_ShouldBeAccessible()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-entities", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        request.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = "AUTH-TEST",
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_WithoutRequiredRole_ShouldReturnForbidden()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri("/api/reporting-entities", UriKind.Relative))
            .AuthenticateAsTestUser();

        request.Content = JsonContent.Create(new
        {
            // ...
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateReportingPeriod_WithUserRole_ShouldBeAccessible()
    {
        using var createEntityRequest = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-entities", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        createEntityRequest.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = "AUTH-PERIOD",
        });

        using var createEntityResponse = await Client.SendAsync(createEntityRequest);

        Assert.Equal(HttpStatusCode.Created, createEntityResponse.StatusCode);

        var entity = await createEntityResponse.Content.ReadFromJsonAsync<CreateReportingEntityResponse>();

        Assert.NotNull(entity);

        using var createPeriodRequest = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        createPeriodRequest.Content = JsonContent.Create(new
        {
            ReportingEntityId = entity.Id,
            ReferenceYear = 2026,
            ReferenceMonth = 9,
        });

        using var response = await Client.SendAsync(createPeriodRequest);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateReportingPeriod_WithReviewerRole_ShouldReturnForbidden()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        request.Content = JsonContent.Create(new
        {
            ReportingEntityId = Guid.NewGuid(),
            ReferenceYear = 2026,
            ReferenceMonth = 9,
        });

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
