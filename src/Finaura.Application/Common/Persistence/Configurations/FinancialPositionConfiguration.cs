using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingImports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finaura.Application.Common.Persistence.Configurations;

internal sealed class FinancialPositionConfiguration : IEntityTypeConfiguration<FinancialPosition>
{
    public void Configure(EntityTypeBuilder<FinancialPosition> builder)
    {
        builder.ToTable("financial_positions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new FinancialPositionId(value));

        builder.Property(x => x.ReportingImportId)
            .HasConversion(
                id => id.Value,
                value => new ReportingImportId(value))
            .IsRequired();

        builder.Property(x => x.SourceRowNumber)
            .IsRequired();

        builder.Property(x => x.Code)
            .IsRequired();

        builder.Property(x => x.Description)
            .IsRequired();

        builder.Property(x => x.Category)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Currency)
            .IsRequired();

        builder.HasOne<ReportingImport>()
            .WithMany()
            .HasForeignKey(x => x.ReportingImportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
