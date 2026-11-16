using Finaura.Domain.ReportingImports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finaura.Application.Common.Persistence.Configurations;

internal sealed class ReportingImportValidationIssueConfiguration
    : IEntityTypeConfiguration<ReportingImportValidationIssue>
{
    public void Configure(EntityTypeBuilder<ReportingImportValidationIssue> builder)
    {
        builder.ToTable("reporting_import_validation_issues");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new ReportingImportValidationIssueId(value));

        builder.Property(x => x.ReportingImportId)
            .HasConversion(
                id => id.Value,
                value => new ReportingImportId(value))
            .IsRequired();

        builder.Property(x => x.Code)
            .IsRequired();

        builder.Property(x => x.Message)
            .IsRequired();

        builder.Property(x => x.Severity)
            .IsRequired();

        builder.Property(x => x.SourceRowNumber);

        builder.Property(x => x.Field);

        builder.HasOne<ReportingImport>()
            .WithMany()
            .HasForeignKey(x => x.ReportingImportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ReportingImportId);
    }
}
