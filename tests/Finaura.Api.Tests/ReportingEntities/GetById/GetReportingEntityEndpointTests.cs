using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.ReportingEntities.GetById;
using Finaura.Api.Tests.Setup;

namespace Finaura.Api.Tests.ReportingEntities.GetById;

[Collection(ApiTestCollection.Name)]
public sealed class GetReportingEntityEndpointTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    [Theory]
    [InlineData("AFG", "Aurora Financial Group")]
    public async Task Get_WithExistingEntity_ShouldReturnOk(string code, string name)
    {
        using var createRequest = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-entities", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        createRequest.Content = JsonContent.Create(new
        {
            Name = name,
            Code = code,
        });

        using var createResponse = await Client.SendAsync(createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdEntity = await createResponse.Content.ReadFromJsonAsync<CreateReportingEntityResponse>();

        Assert.NotNull(createdEntity);

        using var getRequest = new HttpRequestMessage(
                HttpMethod.Get,
                new Uri($"/api/reporting-entities/{createdEntity.Id}", UriKind.Relative))
            .AuthenticateAsTestUser();

        using var response = await Client.SendAsync(getRequest);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<GetReportingEntityResponse>();

        Assert.NotNull(result);
        Assert.Equal(createdEntity.Id, result.Id);
        Assert.Equal(name, result.Name);
        Assert.Equal(code, result.Code);
    }

    [Fact]
    public async Task Get_WithNonExistingEntity_ShouldReturnNotFound()
    {
        var id = Guid.NewGuid();

        using var request = new HttpRequestMessage(
                HttpMethod.Get,
                new Uri($"/api/reporting-entities/{id}", UriKind.Relative))
            .AuthenticateAsTestUser();

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        var id = Guid.NewGuid();

        var response = await Client.GetAsync(new Uri($"/api/reporting-entities/{id}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
