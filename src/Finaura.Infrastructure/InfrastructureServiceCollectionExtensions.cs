using Finaura.Application.ReportingImports.Parsing;
using Finaura.Application.ReportingImports.Storage;
using Finaura.Application.ReportingPeriods.Notifications;
using Finaura.Infrastructure.ReportingImports.Parsing;
using Finaura.Infrastructure.ReportingImports.Storage;
using Finaura.Infrastructure.ReportingPeriods.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MimeKit;

namespace Finaura.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.AddRedisDistributedCache("cache");

        builder.Services.Configure<ReportingImportStorageOptions>(builder.Configuration.GetSection(ReportingImportStorageOptions.SectionName));

        builder.Services.AddScoped<IReportingImportStorage, FileSystemReportingImportStorage>();

        builder.Services.AddScoped<IReportingImportParser, ClosedXmlReportingImportParser>();

        builder.Services.AddReportingSubmissionNotifications(builder.Configuration);

        return builder;
    }

    private static void AddReportingSubmissionNotifications(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SmtpOptions>()
            .Bind(configuration.GetSection(SmtpOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Host), "SMTP host is required.")
            .Validate(options => options.Port is > 0 and <= 65535, "SMTP port must be valid.")
            .Validate(options => MailboxAddress.TryParse(options.Sender, out _), "SMTP sender must be a valid email address.")
            .Validate(options => options.TimeoutSeconds > 0, "SMTP timeout must be greater than zero.")
            .Validate(options => Enum.IsDefined(options.Security), "SMTP security option must be valid.")
            .Validate(options => string.IsNullOrWhiteSpace(options.Username) == string.IsNullOrWhiteSpace(options.Password),
                "SMTP username and password must both be provided or both omitted.")
            .ValidateOnStart();

        services.AddOptions<SubmissionNotificationOptions>()
            .Bind(configuration.GetSection(SubmissionNotificationOptions.SectionName))
            .Validate(options => MailboxAddress.TryParse(options.Recipient, out _),
                "Submission notification recipient must be a valid email address.")
            .ValidateOnStart();

        services.AddScoped<IReportingSubmissionNotifier, MailKitReportingSubmissionNotifier>();
    }
}
