using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Tests.Setup;

namespace Finaura.Api.Tests.Common.Authentication;

[Collection(ApiTestCollection.Name)]
public sealed class AuthenticationTests(ApiFixture fixture)
{
    private readonly HttpClient _client = fixture.Factory.CreateClient();

    [Fact]
    public async Task ProtectedEndpoint_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/reporting-periods",
            new
            {
                ReportingEntityId = Guid.NewGuid(),
                ReferenceYear = 2026,
                ReferenceMonth = 9
            });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithAuthentication_ShouldBeAccessible()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/reporting-entities")
            .AuthenticateAsTestUser();

        request.Content = JsonContent.Create(new
        {
            Name = "Aurora Financial Group",
            Code = "AFG"
        });

        var response = await _client.SendAsync(request);

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
