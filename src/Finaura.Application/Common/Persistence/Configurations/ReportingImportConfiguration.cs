using System.Diagnostics.CodeAnalysis;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finaura.Application.Common.Persistence.Configurations;

[SuppressMessage(
    "Performance",
    "CA1812:Avoid uninstantiated internal classes",
    Justification = "The configuration is discovered and instantiated by Entity Framework Core.")]
internal sealed class ReportingImportConfiguration : IEntityTypeConfiguration<ReportingImport>
{
    public void Configure(EntityTypeBuilder<ReportingImport> builder)
    {
        builder.ToTable("reporting_imports");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new ReportingImportId(value));

        builder.Property(x => x.ReportingPeriodId)
            .HasConversion(
                id => id.Value,
                value => new ReportingPeriodId(value));

        builder.Property(x => x.Version)
            .IsRequired();

        builder.Property(x => x.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.HasIndex(x => new { x.ReportingPeriodId, x.Version })
            .IsUnique();
    }
}
