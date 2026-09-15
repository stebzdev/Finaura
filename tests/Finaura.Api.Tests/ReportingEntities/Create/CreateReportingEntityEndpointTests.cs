using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.Tests.Setup;

namespace Finaura.Api.Tests.ReportingEntities.Create;

[Collection(ApiTestCollection.Name)]
public sealed class CreateReportingEntityEndpointTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task Create_WithValidRequest_ShouldReturnCreated()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/reporting-entities")
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        request.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = "AFG"
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CreateReportingEntityResponse>();

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Fact]
    public async Task Create_WithDuplicateCode_ShouldReturnConflict()
    {
        var firstRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/reporting-entities")
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        firstRequest.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = "AFG"
        });

        var firstResponse = await _client.SendAsync(firstRequest);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/reporting-entities")
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        secondRequest.Content = JsonContent.Create(new
        {
            Name = "Another Financial Group",
            Code = "AFG"
        });

        var response = await _client.SendAsync(secondRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithInvalidCode_ShouldReturnBadRequest()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/reporting-entities")
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        request.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = " "
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

}
