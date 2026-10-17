using System.Diagnostics.CodeAnalysis;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finaura.Application.Common.Persistence.Configurations;

[SuppressMessage(
    "Performance",
    "CA1812:Avoid uninstantiated internal classes",
    Justification = "The configuration is discovered and instantiated by Entity Framework Core.")]
public sealed class ReportingPeriodConfiguration : IEntityTypeConfiguration<ReportingPeriod>
{
    public void Configure(EntityTypeBuilder<ReportingPeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("reporting_periods");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new ReportingPeriodId(value));

        builder.Property(x => x.ReportingEntityId)
            .HasConversion(
                id => id.Value,
                value => new ReportingEntityId(value));

        builder.ComplexProperty(x => x.ReferencePeriod,
            referencePeriod =>
            {
                referencePeriod.Property(x => x.Year)
                    .HasColumnName("ReferenceYear");

                referencePeriod.Property(x => x.Month)
                    .HasColumnName("ReferenceMonth");
            });

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.HasOne<ReportingEntity>()
            .WithMany()
            .HasForeignKey(x => x.ReportingEntityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Imports)
            .WithOne()
            .HasForeignKey("ReportingPeriodId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Imports)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // The unique index on ReportingEntityId, ReferenceYear and ReferenceMonth
        // is preserved in the database by the existing migration.
        // EF Core 10 cannot define an index over ReferencePeriod complex type properties.
    }
}
