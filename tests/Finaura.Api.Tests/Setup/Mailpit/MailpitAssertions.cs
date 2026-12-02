namespace Finaura.Api.Tests.Setup.Mailpit;

internal static class MailpitAssertions
{
    internal static async Task AssertNotificationAsync(MailpitClient MailPit, Guid reportingPeriodId)
    {
        Assert.Equal(1, await MailPit.GetMessageCountAsync());

        var message = await MailPit.GetLatestMessageAsync();

        Assert.Equal("finaura@example.com", message.From.Address);
        Assert.Equal("reporting@example.com", Assert.Single(message.To).Address);
        Assert.Equal("Reporting period submitted", message.Subject);

        Assert.Contains(
            $"Reporting period {reportingPeriodId} has been successfully submitted.",
            message.Text,
            StringComparison.Ordinal);
    }
}
