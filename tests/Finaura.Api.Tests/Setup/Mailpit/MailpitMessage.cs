namespace Finaura.Api.Tests.Setup.Mailpit;

public sealed record MailpitMessage(
    MailpitAddress From,
    IReadOnlyList<MailpitAddress> To,
    string Subject,
    string Text);
