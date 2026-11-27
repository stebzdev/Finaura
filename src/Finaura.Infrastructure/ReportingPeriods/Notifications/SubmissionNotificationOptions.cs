namespace Finaura.Infrastructure.ReportingPeriods.Notifications;

internal sealed class SubmissionNotificationOptions
{
    public const string SectionName = "SubmissionNotification";

    public required string Recipient { get; init; }
}
