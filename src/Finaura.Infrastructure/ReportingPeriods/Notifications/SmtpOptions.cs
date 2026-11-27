using MailKit.Security;

namespace Finaura.Infrastructure.ReportingPeriods.Notifications;

internal sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public required string Host { get; init; }

    public int Port { get; init; } = 587;

    public string? Username { get; init; }

    public string? Password { get; init; }

    public required string Sender { get; init; }

    public int TimeoutSeconds { get; init; } = 10;
    public SecureSocketOptions Security { get; init; } = SecureSocketOptions.StartTls;
}
