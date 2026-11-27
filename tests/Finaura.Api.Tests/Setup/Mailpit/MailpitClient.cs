using System.Net.Http.Json;

namespace Finaura.Api.Tests.Setup.Mailpit;

public sealed class MailpitClient(Uri baseAddress) : IDisposable
{
    private readonly HttpClient _client = new()
    {
        BaseAddress = baseAddress,
    };

    public async Task ClearAsync()
    {
        using var response = await _client.DeleteAsync(new Uri("/api/v1/messages", UriKind.Relative));
        response.EnsureSuccessStatusCode();
    }

    public async Task<int> GetMessageCountAsync()
    {
        var summary = await _client.GetFromJsonAsync<MailpitMessagesSummary>(new Uri("/api/v1/messages", UriKind.Relative));

        return summary?.Total ?? throw new InvalidOperationException("Mailpit returned an empty response.");
    }

    public async Task<MailpitMessage> GetLatestMessageAsync()
    {
        return await _client.GetFromJsonAsync<MailpitMessage>(
            new Uri("/api/v1/message/latest", UriKind.Relative))
            ?? throw new InvalidOperationException("Mailpit returned an empty response.");
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}
