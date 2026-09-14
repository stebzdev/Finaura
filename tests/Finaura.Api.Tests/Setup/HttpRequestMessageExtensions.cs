namespace Finaura.Api.Tests.Setup;

internal static class HttpRequestMessageExtensions
{
    internal static HttpRequestMessage AuthenticateAsTestUser(this HttpRequestMessage request)
    {
        request.Headers.Add(TestAuthDefaults.UserHeader, TestAuthDefaults.UserName);

        return request;
    }
}
