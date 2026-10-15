using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Common.Persistence;

public sealed class FinauraDbContext(DbContextOptions<FinauraDbContext> options) : DbContext(options)
{
    public DbSet<ReportingPeriod> ReportingPeriods => Set<ReportingPeriod>();
    public DbSet<ReportingEntity> ReportingEntities => Set<ReportingEntity>();
    public DbSet<ReportingImport> ReportingImports => Set<ReportingImport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinauraDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
