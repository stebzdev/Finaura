using Finaura.Application.ReportingPeriods.Notifications;
using Finaura.Domain.ReportingPeriods;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Finaura.Infrastructure.ReportingPeriods.Notifications;

internal sealed class MailKitReportingSubmissionNotifier(
    IOptions<SmtpOptions> smtpOptions,
    IOptions<SubmissionNotificationOptions> notificationOptions)
    : IReportingSubmissionNotifier
{
    public async Task NotifyAsync(ReportingPeriodId reportingPeriodId, CancellationToken cancellationToken)
    {
        var settings = smtpOptions.Value;

        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(TimeSpan.FromSeconds(settings.TimeoutSeconds));

        var token = timeoutSource.Token;

        using var message = CreateMessage(reportingPeriodId);
        await using var client = new SmtpClient();

        await client.ConnectAsync(
            settings.Host,
            settings.Port,
            settings.Security,
            token);

        if (!string.IsNullOrWhiteSpace(settings.Username) && !string.IsNullOrWhiteSpace(settings.Password))
        {
            await client.AuthenticateAsync(settings.Username, settings.Password, token);
        }

        var result = await client.SendAsync(message, token);

        if (result.AcceptedRecipients.Count == 0)
        {
            throw new InvalidOperationException("The submission notification was rejected.");
        }

        await client.DisconnectAsync(quit: true, token);
    }

    private MimeMessage CreateMessage(ReportingPeriodId reportingPeriodId)
    {
        var message = new MimeMessage();

        message.From.Add(MailboxAddress.Parse(smtpOptions.Value.Sender));
        message.To.Add(MailboxAddress.Parse(notificationOptions.Value.Recipient));

        message.Subject = "Reporting period submitted";

        message.Body = new TextPart("plain")
        {
            Text = $"Reporting period {reportingPeriodId.Value} has been successfully submitted.",
        };

        return message;
    }
}
