using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Common.Persistence;

public sealed class FinauraDbContext(DbContextOptions<FinauraDbContext> options) : DbContext(options)
{
    public DbSet<ReportingPeriod> ReportingPeriods => Set<ReportingPeriod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinauraDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
