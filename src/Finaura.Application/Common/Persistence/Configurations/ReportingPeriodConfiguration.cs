using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finaura.Application.Common.Persistence.Configurations;

public sealed class ReportingPeriodConfiguration : IEntityTypeConfiguration<ReportingPeriod>
{
    public void Configure(EntityTypeBuilder<ReportingPeriod> builder)
    {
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

        builder.Property(x => x.ReferenceYear)
            .IsRequired();

        builder.Property(x => x.ReferenceMonth)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.HasOne<ReportingEntity>()
            .WithMany()
            .HasForeignKey(x => x.ReportingEntityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ReportingEntityId,
            x.ReferenceYear,
            x.ReferenceMonth
        })
        .IsUnique();
    }
}
